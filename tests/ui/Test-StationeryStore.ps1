. "$PSScriptRoot\UiHelpers.ps1"
$p = Start-App "$PSScriptRoot\..\..\src\StationeryStore\bin\Debug\Week-6_Lab-2.exe"
try {
    $w = Wait-Window $p.Id 'Stationery'
    Click-Async $w 'btnAdd'; [void](Answer-InputBox $p.Id '2.50MYR pen'); Start-Sleep -Milliseconds 400
    Check 'Add item stored in upper case' ((Get-Items $w 'lstStationery') -join ';') '*2.50MYR PEN'
    $n = (Get-Items $w 'lstStationery').Count
    Click-Async $w 'btnAdd'; [void](Answer-InputBox $p.Id 'abc')
    Check 'Add without price rejected' (Close-MsgBox $p.Id) '*Start the item with its price*'
    Check 'Store list unchanged' ([string](Get-Items $w 'lstStationery').Count) "$n"

    Click-Async $w 'btnBuy'
    Check 'Buy with nothing selected' (Close-MsgBox $p.Id) '*Select an item*'

    $idx = (Get-Items $w 'lstStationery').Count - 1
    Select-Item $w 'lstStationery' $idx
    foreach ($bad in 'x', '2.7', '0') {
        Click-Async $w 'btnBuy'; [void](Answer-InputBox $p.Id $bad)
        Check "Quantity $bad rejected" (Close-MsgBox $p.Id) '*whole number*'
    }
    Check 'Nothing bought after rejects' ([string](Get-Items $w 'lstPrice').Count) '0'
    Click-Async $w 'btnBuy'; [void](Answer-InputBox $p.Id '3'); Start-Sleep -Milliseconds 400
    Check 'Bought row' ((Get-Items $w 'lstStationeryBuy') -join ';') '2.50MYR PEN'
    Check 'Price column' ((Get-Items $w 'lstPrice') -join ';') '2.50'
    Check 'Quantity column' ((Get-Items $w 'lstQuantity') -join ';') '3'
    Click $w 'btnCalculate'
    Check 'Total' (Get-Text $w 'lblTotal') '*7.50'
    Click $w 'btnClear'
    Check 'Clear empties purchase lists' ("$((Get-Items $w 'lstStationeryBuy').Count)$((Get-Items $w 'lstPrice').Count)$((Get-Items $w 'lstQuantity').Count)|$(Get-Text $w 'lblTotal')") '000|'
    Click-Async $w 'btnExit'; Start-Sleep 1
    Check 'Exit closes app' ([string]$p.HasExited) 'True'
} catch { Check 'Script error' $_.Exception.Message 'none' }
finally { if (-not $p.HasExited) { $p.Kill() } }
Show-Results
