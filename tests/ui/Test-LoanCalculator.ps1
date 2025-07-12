. "$PSScriptRoot\UiHelpers.ps1"
$root = "$PSScriptRoot\..\..\src"
$p = Start-App "$root\LoanCalculator\bin\Debug\week4(1).exe"
try {
    Check 'Welcome message on load' (Close-MsgBox $p.Id) '*WELCOME TO LOAN PAYMENT CALCULATOR*'
    $w = Wait-Window $p.Id 'Loan Payment Calculator'
    Check 'Date label' (Get-Text $w 'lblDate') "Today is *$((Get-Date).Year)*"

    Set-Text $w 'txtPrinciple' '10000'; Set-Text $w "cboRate" "3.50"; Set-Text $w "cboTerm" "5"
    Click $w 'btnCalculate'
    Check '10000/3.50/5 payment' (Get-Text $w 'lblPaymentResult') '*181.92'
    Check '10000/3.50/5 fee' (Get-Text $w 'lblFeeResult') '*250.00'

    foreach ($bad in '0.4', '2.5') {
        Set-Text $w "cboTerm" $bad; Click $w 'btnCalculate'
        Check "Term $bad rejected" (Close-MsgBox $p.Id) '*whole years*'
    }
    Set-Text $w "cboTerm" "5"; Set-Text $w 'txtPrinciple' ''; Click $w 'btnCalculate'
    Check 'Empty amount rejected' (Close-MsgBox $p.Id) '*positive amount*'

    # Input-box path
    Click $w 'btnCalculateInputBox'
    [void](Answer-InputBox $p.Id '20000'); [void](Answer-InputBox $p.Id '4.00'); [void](Answer-InputBox $p.Id '3')
    Start-Sleep -Milliseconds 500
    Check 'InputBox copies amount back' (Get-Text $w 'txtPrinciple') '20000'
    Check 'InputBox 20000/4.00/3 payment' (Get-Text $w 'lblPaymentResult') '*590.48'
    Check 'InputBox fee' (Get-Text $w 'lblFeeResult') '*300.00'

    Click $w 'btnExit'
    Check 'Exit thank-you message' (Close-MsgBox $p.Id) '*Thank you*'
    Start-Sleep -Milliseconds 800
    Check 'App closed after Exit' ([string]$p.HasExited) 'True'
} catch { Check 'Script error' $_.Exception.Message 'none' }
finally { if (-not $p.HasExited) { $p.Kill() } }
Show-Results
