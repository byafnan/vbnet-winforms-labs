. "$PSScriptRoot\UiHelpers.ps1"
$p = Start-App "$PSScriptRoot\..\..\src\SalesReport\bin\Debug\Week_10-Lab_1.exe"
try {
    $w = Wait-Window $p.Id 'Sales'
    Click $w 'btnRetrieve'
    Check 'Rows listed' ([string](Get-Items $w 'lstSales').Count) '9'
    $r = (Get-Text $w 'lblResult') -replace "`r?`n", ' / '
    Check 'Total' $r '*total sales is *15,780.00*'
    Check 'Average' $r '*average sales is *1,753.33*'
    Click $w 'btnRetrieve'
    Check 'Retrieve again: still 9 rows' ([string](Get-Items $w 'lstSales').Count) '9'
} catch { Check 'Script error' $_.Exception.Message 'none' }
finally { if (-not $p.HasExited) { $p.Kill() } }
Show-Results
