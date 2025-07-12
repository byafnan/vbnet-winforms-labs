. "$PSScriptRoot\UiHelpers.ps1"
$dir = "$PSScriptRoot\..\..\src\WeatherFileIO\bin\Debug"
$data = Join-Path $dir 'weather.txt'
# Keep any real data aside. If a .bak is left from a crashed run, it already holds the real data.
if (Test-Path "$data.bak") { Remove-Item $data -ErrorAction SilentlyContinue }
elseif (Test-Path $data) { Move-Item $data "$data.bak" }
$p = Start-App "$dir\VBtoFile.exe"
try {
    $m = Wait-Window $p.Id 'Form3'
    Click-Async $m 'Button2'
    $f2 = Wait-Window $p.Id 'Form2'
    Click-Async $f2 'btnAdd'
    Check 'Add with empty fields' (Close-MsgBox $p.Id) '*complete input*'
    Set-Text $f2 'txtlocation' 'Ipoh'; Set-Text $f2 'txtwindspeed' 'abc'; Click-Async $f2 'btnAdd'
    Check 'Wind speed abc rejected' (Close-MsgBox $p.Id) '*wind speed in number*'
    Check 'Wind box cleared' (Get-Text $f2 'txtwindspeed') ''
    Set-Text $f2 'txtlocation' 'Ipoh'; Set-Text $f2 'txtwindspeed' '12'; Click $f2 'btnAdd'
    Set-Text $f2 'txtlocation' 'Melaka'; Set-Text $f2 'txtwindspeed' '8.5'; Click $f2 'btnAdd'
    Check 'Two rows listed' ([string](Get-Items $f2 'lstweather').Count) '2'
    Check 'Boxes cleared after Add' "$(Get-Text $f2 'txtlocation')|$(Get-Text $f2 'txtwindspeed')" '|'

    Click-Async $f2 'btnSave'
    Check 'Save message' (Close-MsgBox $p.Id) '*2 DATA IS SAVED*'
    Check 'List emptied after Save' ([string](Get-Items $f2 'lstweather').Count) '0'
    Click-Async $f2 'btnSave'
    Check 'Second Save: nothing to save' (Close-MsgBox $p.Id) '*Nothing to save*'
    Check 'File has 2 rows' ([string](Get-Content $data).Count) '2'

    Set-Text $f2 'txtlocation' 'Lumut'; Set-Text $f2 'txtwindspeed' '5'; Click $f2 'btnAdd'
    Click $f2 'btnClear'
    Check 'Clear empties list' ([string](Get-Items $f2 'lstweather').Count) '0'
    Set-Text $f2 'txtlocation' 'X'; Set-Text $f2 'txtwindspeed' '1'; Click $f2 'btnReset'
    Check 'Reset empties boxes' "$(Get-Text $f2 'txtlocation')|$(Get-Text $f2 'txtwindspeed')" '|'

    # Windows 11 Notepad may open the file as a tab in a window that is already running,
    # so look for a Notepad window showing weather.txt rather than a new process.
    function Get-NotepadWindows {
        foreach ($w in $AE::RootElement.FindAll($TS::Children, [System.Windows.Automation.Condition]::TrueCondition)) {
            $proc = Get-Process -Id $w.Current.ProcessId -ErrorAction SilentlyContinue
            if ($proc.ProcessName -eq 'notepad') { $w }
        }
    }
    $before = @(Get-NotepadWindows | ForEach-Object { $_.Current.NativeWindowHandle })
    Click $f2 'btnOpen'; Start-Sleep 2
    $np = Get-NotepadWindows | Where-Object { $_.Current.Name -like '*weather*' } | Select-Object -First 1
    Check 'Open shows weather.txt in Notepad' ([string]($null -ne $np)) 'True'
    # Close it only if this test opened the window; never close a Notepad window you already had open.
    if ($np -and $before -notcontains $np.Current.NativeWindowHandle) {
        [void][W]::PostMessage([IntPtr]$np.Current.NativeWindowHandle, 0x0010, [IntPtr]::Zero, [IntPtr]::Zero)
    }

    Click-Async $m 'Button1'
    $f1 = Wait-Window $p.Id 'Form1'
    Click $f1 'btnretrieve'; Click $f1 'btnretrieve'
    $rows = Get-Items $f1 'ListBox1'
    Check 'Activity 1 reads 2 rows (twice, no duplicates)' ([string]$rows.Count) '2'
    Check 'Row text' ($rows -join ' / ') "Ipoh*12 / Melaka*8.5"
    Close-Win $m; Start-Sleep 1
    Check 'Closing menu ends the app' ([string]$p.HasExited) 'True'
} catch { Check 'Script error' $_.Exception.Message 'none' }
finally {
    if (-not $p.HasExited) { $p.Kill() }
    Remove-Item $data -ErrorAction SilentlyContinue
    if (Test-Path "$data.bak") { Move-Item "$data.bak" $data }
}
Show-Results
