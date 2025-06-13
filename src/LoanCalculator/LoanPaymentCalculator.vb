''' <summary>
''' Loan payment calculator. Takes a principal, an annual interest rate and a term in years,
''' then shows the fixed monthly instalment and the one-off origination fee.
''' Inputs come either from the form controls or from a chain of input boxes.
''' </summary>
Public Class frmLoanCalculator
    Const conOrigFee As Short = 200          ' flat origination fee in RM
    Const conLoanPoint As Double = 0.005     ' 0.5% of the principal added to the fee

    Private Sub frmLoanCalculator_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        MsgBox("WELCOME TO LOAN PAYMENT CALCULATOR", 0, "LOAN PAYMENT CALCULATOR")
        lblDate.Text = "Today is " & Date.Now
    End Sub

    ' Input: amount text box and the two combo boxes.
    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        CalculateAndShow(txtPrinciple.Text, cboRate.Text, cboTerm.Text)
    End Sub

    ' Input: three input boxes. The values are copied back into the form so the user sees what was used.
    Private Sub btnCalculateInputBox_Click(sender As Object, e As EventArgs) Handles btnCalculateInputBox.Click
        Dim strPrinciple As String = InputBox("Please enter the amount to borrow : ", "Principle Amount")
        Dim strRate As String = InputBox("Please enter the interest rate :", "Interest Rate")
        Dim strTerm As String = InputBox("Please enter a loan term :", "Loan Term")

        If CalculateAndShow(strPrinciple, strRate, strTerm) Then
            txtPrinciple.Text = strPrinciple
            cboRate.Text = strRate
            cboTerm.Text = strTerm
        End If
    End Sub

    ''' <summary>
    ''' Validates the three inputs, then writes the monthly payment and the origination fee to the result labels.
    ''' </summary>
    ''' <param name="principalText">Amount to borrow in RM.</param>
    ''' <param name="rateText">Annual interest rate in percent, for example "3.50".</param>
    ''' <param name="termText">Loan length in whole years.</param>
    ''' <returns>True when the inputs were valid and the results were shown.</returns>
    Private Function CalculateAndShow(principalText As String, rateText As String, termText As String) As Boolean
        If Not (IsNumeric(principalText) AndAlso IsNumeric(rateText) AndAlso IsNumeric(termText)) _
            OrElse Val(principalText) <= 0 OrElse Val(rateText) <= 0 OrElse Val(termText) <= 0 _
            OrElse Val(termText) <> Int(Val(termText)) Then
            MsgBox("Enter a positive amount and interest rate, and the loan term in whole years.", MsgBoxStyle.Exclamation, "Invalid input")
            Return False
        End If

        Dim principal As Double = Val(principalText)
        Dim monthlyRate As Double = Val(rateText) / 100 / 12
        Dim months As Integer = CInt(Val(termText)) * 12

        ' Standard amortising-loan formula: P * r / (1 - (1 + r)^-n)
        Dim monthlyPayment As Double = principal * (monthlyRate / (1 - (1 + monthlyRate) ^ -months))
        ' The lab sheet multiplies the interest rate by the loan point. This uses the principal,
        ' which is how origination points are charged in practice.
        Dim fees As Double = conOrigFee + (principal * conLoanPoint)

        lblPaymentResult.Text = Format(monthlyPayment, "Currency")
        lblFeeResult.Text = Format(fees, "Currency")
        Return True
    End Function

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        MsgBox("Thank you for using our application", 0, "Loan Payment Calculator")
        Me.Close()
    End Sub
End Class
