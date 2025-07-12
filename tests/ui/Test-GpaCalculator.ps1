. "$PSScriptRoot\UiHelpers.ps1"
$p = Start-App "$PSScriptRoot\..\..\src\GpaCalculator\bin\Debug\Week_5_Lab-1.exe"
try {
    $w = Wait-Window $p.Id 'Examination Result'
    function Enter-Mark($id, $mark, $next) { Focus-Ctl $w $id; Set-Text $w $id $mark; Focus-Ctl $w $next }
    Enter-Mark 'txtFoP2' '85' 'txtIBIS'
    Enter-Mark 'txtIBIS' '47' 'txtCalculus'
    Enter-Mark 'txtCalculus' '30' 'txtFoP2'
    Check 'FoP2 85 grade' (Get-Text $w 'lblGradeFoP2') 'A'
    Check 'FoP2 total point' (Get-Text $w 'lblTotPointFoP2') '20.00'
    Check 'IBIS 47 grade (D+ band)' (Get-Text $w 'lblGradeIBIS') 'D+'
    Check 'IBIS total point' (Get-Text $w 'lblTotPointIBIS') '7.50'
    Check 'Calculus 30 grade' (Get-Text $w 'lblGradeCalc') 'F'
    Click $w 'btnCalculate'
    Check 'GPA' (Get-Text $w 'lblGPAResult') '1.83'
    Check 'Standing' (Get-Text $w 'lblStandingResult') 'PROBATION'

    foreach ($bad in '150', 'abc') {
        Focus-Ctl $w 'txtIBIS'; Set-Text $w 'txtIBIS' $bad
        Tab-From $w 'txtIBIS'   # Tab out; Leave opens a message box
        Check "Mark $bad rejected" (Close-MsgBox $p.Id) '*0 to 100*'
        Start-Sleep -Milliseconds 300
        Check "Mark $bad box cleared" (Get-Text $w 'txtIBIS') ''
    }
    Click-Async $w 'btnCalculate'
    Check 'Calculate with a missing mark' (Close-MsgBox $p.Id) '*all three marks*'

    Click $w 'btnClear'
    $left = @('txtFoP2','txtCalculus','lblGradeFoP2','lblGradeCalc','lblTotPointFoP2','lblGPAResult','lblStandingResult') |
        Where-Object { (Get-Text $w $_) -ne '' }
    Check 'Clear empties everything' ($left -join ',') ''

    Click-Async $w 'btnExit'; Start-Sleep 1
    Check 'Exit closes app' ([string]$p.HasExited) 'True'
} catch { Check 'Script error' $_.Exception.Message 'none' }
finally { if (-not $p.HasExited) { $p.Kill() } }
Show-Results
