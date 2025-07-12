. "$PSScriptRoot\UiHelpers.ps1"
$p = Start-App "$PSScriptRoot\..\..\src\StudentSalesArrays\bin\Debug\w7-lab1.exe"
try {
    $w = Wait-Window $p.Id 'Student List'
    Click-Async $w 'btnAdd'
    for ($i = 1; $i -le 10; $i++) { [void](Answer-InputBox $p.Id "Student$i"); Start-Sleep -Milliseconds 300 }
    Click $w 'btnDisplay'; Click $w 'btnDisplay'
    $names = Get-Items $w 'lstName'
    Check 'Display twice: 10 rows, no duplicates' ([string]$names.Count) '10'
    Check 'First and last name' "$($names[0]) / $($names[9])" '1: Student1 / 10: Student10'

    Click-Async $w 'Button1'
    $s = Wait-Window $p.Id 'Sales'
    Check 'Next hides the names form' ([string]((Get-Windows $p.Id | Where-Object { $_.Current.Name -eq 'Student List' }).Count)) '0'
    Click-Async $s 'btnAdd'
    for ($e = 1; $e -le 4; $e++) {
        [void](Close-MsgBox $p.Id)
        foreach ($v in '100', '200', '300') { [void](Answer-InputBox $p.Id $v); Start-Sleep -Milliseconds 300 }
    }
    Click $s 'btnCalculate'; Click $s 'btnCalculate'
    $rows = Get-Items $s 'lstSales'
    Check 'Calculate twice: header + 4 rows' ([string]$rows.Count) '5'
    Check 'Employee 1 average' $rows[1] "1*200.00"
    Check 'Employee 4 average' $rows[4] "4*200.00"
    Check 'Overall average' (Get-Text $s 'lblDisplay') '*200.00'

    Click-Async $s 'Button1'
    $w = Wait-Window $p.Id 'Student List'
    Check 'Previous shows the names form again' $w.Current.Name 'Student List'
    Click-Async $w 'Button1'
    $s = Wait-Window $p.Id 'Sales'
    Close-Win $s; Start-Sleep 1
    Check 'Closing sales form ends the app' ([string]$p.HasExited) 'True'
} catch { Check 'Script error' $_.Exception.Message 'none' }
finally { if (-not $p.HasExited) { $p.Kill() } }
Show-Results
