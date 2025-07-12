# Shared helpers for the UI tests in this folder.
# The forms are driven from outside the process: Windows UI Automation finds the windows,
# WM_GETCONTROLNAME maps each WinForms control to its designer name (for example btnCalculate),
# and plain window messages set text, click buttons, read list boxes and close dialogs.
# Requires Windows PowerShell 5.1 and a Debug build of the solution.

Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes
Add-Type @"
using System; using System.Runtime.InteropServices;
public static class W {
  [DllImport("user32.dll")] public static extern bool PostMessage(IntPtr h, uint m, IntPtr w, IntPtr l);
  [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
  [DllImport("user32.dll")] static extern uint RegisterWindowMessage(string s);
  [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr h, uint m, IntPtr w, IntPtr l);
  [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
  [DllImport("kernel32.dll")] static extern IntPtr OpenProcess(uint a, bool i, uint pid);
  [DllImport("kernel32.dll")] static extern IntPtr VirtualAllocEx(IntPtr p, IntPtr a, uint s, uint t, uint pr);
  [DllImport("kernel32.dll")] static extern bool VirtualFreeEx(IntPtr p, IntPtr a, uint s, uint t);
  [DllImport("kernel32.dll")] static extern bool ReadProcessMemory(IntPtr p, IntPtr a, byte[] b, uint s, out IntPtr r);
  [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr h);
  [DllImport("user32.dll", CharSet=CharSet.Unicode)] static extern IntPtr SendMessage(IntPtr h, uint m, IntPtr w, string l);
  [DllImport("user32.dll", CharSet=CharSet.Unicode)] static extern IntPtr SendMessage(IntPtr h, uint m, IntPtr w, System.Text.StringBuilder l);
  public static void SetText(IntPtr h, string t) { SendMessage(h, 0x000C, IntPtr.Zero, t); }
  public static string GetText(IntPtr h) { var sb = new System.Text.StringBuilder(4096); SendMessage(h, 0x000D, (IntPtr)4096, sb); return sb.ToString(); }
  [DllImport("user32.dll")] static extern bool AttachThreadInput(uint a, uint b, bool f);
  [DllImport("user32.dll")] static extern IntPtr SetFocus(IntPtr h);
  [DllImport("kernel32.dll")] static extern uint GetCurrentThreadId();
  public static void Focus(IntPtr h) {
    uint pid; uint t = GetWindowThreadProcessId(h, out pid); uint me = GetCurrentThreadId();
    AttachThreadInput(me, t, true); SetFocus(h); AttachThreadInput(me, t, false);
  }
  public static string[] ListItems(IntPtr lb) {
    int n = (int)SendMessage(lb, 0x018B, IntPtr.Zero, IntPtr.Zero);   // LB_GETCOUNT
    var res = new string[Math.Max(n, 0)];
    for (int i = 0; i < n; i++) {
      int len = (int)SendMessage(lb, 0x018A, (IntPtr)i, IntPtr.Zero);  // LB_GETTEXTLEN
      var sb = new System.Text.StringBuilder(Math.Max(len, 0) + 16);
      SendMessage(lb, 0x0189, (IntPtr)i, sb);                          // LB_GETTEXT (marshalled by Windows)
      res[i] = sb.ToString();
    }
    return res;
  }
  public static void Tab(IntPtr h) { PostMessage(h, 0x0100, (IntPtr)0x09, IntPtr.Zero); PostMessage(h, 0x0101, (IntPtr)0x09, IntPtr.Zero); }
  public static void SelectIndex(IntPtr lb, int i) { SendMessage(lb, 0x0186, (IntPtr)i, IntPtr.Zero); } // LB_SETCURSEL
  [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
  [DllImport("user32.dll")] static extern IntPtr GetAncestor(IntPtr h, uint f);
  [DllImport("user32.dll")] static extern bool BringWindowToTop(IntPtr h);
  public static void Activate(IntPtr h) {
    IntPtr top = GetAncestor(h, 2); uint pid; IntPtr fg = GetForegroundWindow();
    uint fgT = GetWindowThreadProcessId(fg, out pid); uint me = GetCurrentThreadId();
    AttachThreadInput(me, fgT, true); BringWindowToTop(top); SetForegroundWindow(top); AttachThreadInput(me, fgT, false);
  }
  public delegate bool EnumProc(IntPtr h, IntPtr l);
  [DllImport("user32.dll")] static extern bool EnumChildWindows(IntPtr p, EnumProc f, IntPtr l);
  public static IntPtr FindByName(IntPtr parent, string name) {
    IntPtr found = IntPtr.Zero;
    EnumChildWindows(parent, (h, l) => { if (string.Equals(ControlName(h), name, StringComparison.OrdinalIgnoreCase)) { found = h; return false; } return true; }, IntPtr.Zero);
    return found;
  }
  // Asks a WinForms control for its designer Name (the WM_GETCONTROLNAME message WinForms answers).
  public static string ControlName(IntPtr hwnd) {
    uint msg = RegisterWindowMessage("WM_GETCONTROLNAME"); uint pid; GetWindowThreadProcessId(hwnd, out pid);
    IntPtr proc = OpenProcess(0x0008 | 0x0010 | 0x0020 | 0x0400, false, pid);
    if (proc == IntPtr.Zero) return null;
    IntPtr mem = VirtualAllocEx(proc, IntPtr.Zero, 1024, 0x1000 | 0x2000, 0x04);
    try {
      SendMessage(hwnd, msg, (IntPtr)1024, mem);
      byte[] b = new byte[1024]; IntPtr r; ReadProcessMemory(proc, mem, b, 1024, out r);
      string s = System.Text.Encoding.Unicode.GetString(b); int z = s.IndexOf('\0'); return z >= 0 ? s.Substring(0, z) : s;
    } finally { VirtualFreeEx(proc, mem, 0, 0x8000); CloseHandle(proc); }
  }
}
"@
$script:AE = [System.Windows.Automation.AutomationElement]
$script:TS = [System.Windows.Automation.TreeScope]
$script:results = New-Object System.Collections.ArrayList

function Cond($prop, $val) { New-Object System.Windows.Automation.PropertyCondition($prop, $val) }

function Start-App($exe) {
    $p = Start-Process -FilePath $exe -WorkingDirectory (Split-Path $exe) -PassThru
    Start-Sleep -Milliseconds 1500
    return $p
}

# All top-level windows of the process (and windows nested one level, for owned dialogs).
function Get-Windows($procId) {
    $list = @()
    $tops = $AE::RootElement.FindAll($TS::Children, (Cond $AE::ProcessIdProperty $procId))
    foreach ($t in $tops) {
        $list += $t
        $kids = $t.FindAll($TS::Children, (Cond $AE::ControlTypeProperty ([System.Windows.Automation.ControlType]::Window)))
        foreach ($k in $kids) { $list += $k }
    }
    return $list
}

function Wait-Window($procId, $title, $timeout = 6) {
    $end = (Get-Date).AddSeconds($timeout)
    while ((Get-Date) -lt $end) {
        foreach ($w in (Get-Windows $procId)) {
            if ($w.Current.ClassName -like 'WindowsForms10.Window*' -and $w.Current.Name -like $title -and
                $w.FindFirst($TS::Children, [System.Windows.Automation.Condition]::TrueCondition)) { return $w }
        }
        Start-Sleep -Milliseconds 200
    }
    throw "Window '$title' not found"
}

function El($win, $id) {
    $h = [W]::FindByName([IntPtr]$win.Current.NativeWindowHandle, $id)
    if ($h -eq [IntPtr]::Zero) { throw "Control $id not found" }
    return $AE::FromHandle($h)
}

function Set-Text($win, $id, $text) {
    $e = El $win $id
    $h = [IntPtr]$e.Current.NativeWindowHandle
    if ($e.Current.ControlType -eq [System.Windows.Automation.ControlType]::ComboBox) {
        $h = [IntPtr]$e.FindFirst($TS::Children, (Cond $AE::ClassNameProperty 'Edit')).Current.NativeWindowHandle
    }
    [W]::SetText($h, $text)
}

function Click-El($e) {
    [W]::Activate([IntPtr]$e.Current.NativeWindowHandle)
    [void][W]::PostMessage([IntPtr]$e.Current.NativeWindowHandle, 0x00F5, [IntPtr]::Zero, [IntPtr]::Zero)
    Start-Sleep -Milliseconds 600
}
function Click($win, $id) { Click-El (El $win $id) }

function Get-Text($win, $id) { [W]::GetText([IntPtr](El $win $id).Current.NativeWindowHandle) }

function Get-Items($win, $id) { return ,@([W]::ListItems([IntPtr](El $win $id).Current.NativeWindowHandle)) }

# Finds a message box (#32770) of the process, returns its text, and presses OK.
function Close-MsgBox($procId, $timeout = 6) {
    $end = (Get-Date).AddSeconds($timeout)
    while ((Get-Date) -lt $end) {
        foreach ($w in (Get-Windows $procId)) {
            if ($w.Current.ClassName -eq '#32770') {
                $all = $w.FindAll($TS::Descendants, [System.Windows.Automation.Condition]::TrueCondition)
                $msg = ($all | Where-Object { $_.Current.AutomationId -eq '65535' } | ForEach-Object { $_.Current.Name }) -join ' | '
                $ok = $all | Where-Object { $_.Current.Name -eq 'OK' } | Select-Object -First 1
                Click-El $ok
                return "[$($w.Current.Name)] $msg"
            }
        }
        Start-Sleep -Milliseconds 200
    }
    return $null
}

# Answers a VB InputBox: types text and presses OK (or Cancel when $text is $null).
function Answer-InputBox($procId, $text, $timeout = 6) {
    $end = (Get-Date).AddSeconds($timeout)
    while ((Get-Date) -lt $end) {
        foreach ($w in (Get-Windows $procId)) {
            if ($w.Current.ClassName -notlike 'WindowsForms10*') { continue }
            $tb = $null; $ok = $null; $cancel = $null
            foreach ($e in $w.FindAll($TS::Descendants, [System.Windows.Automation.Condition]::TrueCondition)) {
                $h = $e.Current.NativeWindowHandle; if ($h -eq 0) { continue }
                switch ([W]::ControlName([IntPtr]$h)) { 'TextBox' { $tb = $e } 'OKButton' { $ok = $e } 'MyCancelButton' { $cancel = $e } }
            }
            if ($tb -and $ok) {
                $prompt = $w.Current.Name
                if ($null -eq $text) { Click-El $cancel }
                else {
                    [W]::SetText([IntPtr]$tb.Current.NativeWindowHandle, $text)
                    Click-El $ok
                }
                return $prompt
            }
        }
        Start-Sleep -Milliseconds 200
    }
    throw "InputBox not found"
}

function Check($name, $actual, $expected) {
    $pass = ($actual -like $expected)
    [void]$script:results.Add([pscustomobject]@{ Test = $name; Pass = $pass; Actual = $actual; Expected = $expected })
}

function Show-Results {
    $script:results | Format-Table -AutoSize -Wrap Pass, Test, Expected, Actual | Out-String -Width 250
    $fail = @($script:results | Where-Object { -not $_.Pass }).Count
    "RESULT pass=$($script:results.Count - $fail) fail=$fail"
}

function Focus-Ctl($win, $id) { [W]::Focus([IntPtr](El $win $id).Current.NativeWindowHandle); Start-Sleep -Milliseconds 300 }
function Select-Item($win, $id, $index) {
    [W]::SelectIndex([IntPtr](El $win $id).Current.NativeWindowHandle, $index)
    Start-Sleep -Milliseconds 200
}
function Close-Win($w) { [void][W]::PostMessage([IntPtr]$w.Current.NativeWindowHandle, 0x0112, [IntPtr]0xF060, [IntPtr]::Zero); Start-Sleep -Milliseconds 800 }
function Click-Async($win, $id) {   # post the click and return at once (the handler opens dialogs)
    $e = El $win $id
    [W]::Activate([IntPtr]$e.Current.NativeWindowHandle)
    [void][W]::PostMessage([IntPtr]$e.Current.NativeWindowHandle, 0x00F5, [IntPtr]::Zero, [IntPtr]::Zero)
}

function Tab-From($win, $id) { [W]::Tab([IntPtr](El $win $id).Current.NativeWindowHandle) }
