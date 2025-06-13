<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLoanCalculator
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblInfo = New System.Windows.Forms.Label()
        Me.lblPrinciple = New System.Windows.Forms.Label()
        Me.lblRate = New System.Windows.Forms.Label()
        Me.lblTerm = New System.Windows.Forms.Label()
        Me.lblPayment = New System.Windows.Forms.Label()
        Me.lblFees = New System.Windows.Forms.Label()
        Me.txtPrinciple = New System.Windows.Forms.TextBox()
        Me.cboRate = New System.Windows.Forms.ComboBox()
        Me.cboTerm = New System.Windows.Forms.ComboBox()
        Me.lblPaymentResult = New System.Windows.Forms.Label()
        Me.lblFeeResult = New System.Windows.Forms.Label()
        Me.btnCalculate = New System.Windows.Forms.Button()
        Me.lblCopyRight = New System.Windows.Forms.Label()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.btnCalculateInputBox = New System.Windows.Forms.Button()
        Me.lbldate = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'lblInfo
        '
        Me.lblInfo.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblInfo.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInfo.Location = New System.Drawing.Point(56, 97)
        Me.lblInfo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblInfo.Name = "lblInfo"
        Me.lblInfo.Size = New System.Drawing.Size(552, 78)
        Me.lblInfo.TabIndex = 0
        Me.lblInfo.Text = "Enter the amount to borrow, and then select or enter a rate and a term. To calcul" &
    "ate the monthly payment and fees, click the calculation button."
        '
        'lblPrinciple
        '
        Me.lblPrinciple.AutoSize = True
        Me.lblPrinciple.Location = New System.Drawing.Point(96, 208)
        Me.lblPrinciple.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblPrinciple.Name = "lblPrinciple"
        Me.lblPrinciple.Size = New System.Drawing.Size(143, 20)
        Me.lblPrinciple.TabIndex = 1
        Me.lblPrinciple.Text = "Amount to borrow :"
        Me.lblPrinciple.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblRate
        '
        Me.lblRate.AutoSize = True
        Me.lblRate.Location = New System.Drawing.Point(96, 252)
        Me.lblRate.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblRate.Name = "lblRate"
        Me.lblRate.Size = New System.Drawing.Size(165, 20)
        Me.lblRate.TabIndex = 2
        Me.lblRate.Text = "Annual Interest Rate :"
        Me.lblRate.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblTerm
        '
        Me.lblTerm.AutoSize = True
        Me.lblTerm.Location = New System.Drawing.Point(96, 297)
        Me.lblTerm.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblTerm.Name = "lblTerm"
        Me.lblTerm.Size = New System.Drawing.Size(177, 20)
        Me.lblTerm.TabIndex = 3
        Me.lblTerm.Text = "Length of Loan(Years) :"
        Me.lblTerm.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblPayment
        '
        Me.lblPayment.AutoSize = True
        Me.lblPayment.Location = New System.Drawing.Point(96, 342)
        Me.lblPayment.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblPayment.Name = "lblPayment"
        Me.lblPayment.Size = New System.Drawing.Size(138, 20)
        Me.lblPayment.TabIndex = 4
        Me.lblPayment.Text = "Monthly Payment :"
        Me.lblPayment.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblFees
        '
        Me.lblFees.AutoSize = True
        Me.lblFees.Location = New System.Drawing.Point(96, 386)
        Me.lblFees.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblFees.Name = "lblFees"
        Me.lblFees.Size = New System.Drawing.Size(133, 20)
        Me.lblFees.TabIndex = 5
        Me.lblFees.Text = "Origination Fees :"
        '
        'txtPrinciple
        '
        Me.txtPrinciple.Location = New System.Drawing.Point(354, 203)
        Me.txtPrinciple.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtPrinciple.Name = "txtPrinciple"
        Me.txtPrinciple.Size = New System.Drawing.Size(180, 26)
        Me.txtPrinciple.TabIndex = 0
        '
        'cboRate
        '
        Me.cboRate.FormattingEnabled = True
        Me.cboRate.Items.AddRange(New Object() {"2.50", "2.75", "3.00", "3.25", "3.50", "3.75", "4.00", "4.25", "4.50", "4.75", "5.00", "5.25", "5.50", "5.75", "6.00"})
        Me.cboRate.Location = New System.Drawing.Point(354, 243)
        Me.cboRate.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.cboRate.Name = "cboRate"
        Me.cboRate.Size = New System.Drawing.Size(180, 28)
        Me.cboRate.TabIndex = 1
        Me.cboRate.Text = "2.50"
        '
        'cboTerm
        '
        Me.cboTerm.FormattingEnabled = True
        Me.cboTerm.Items.AddRange(New Object() {"1", "2", "3", "4", "5"})
        Me.cboTerm.Location = New System.Drawing.Point(354, 285)
        Me.cboTerm.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.cboTerm.Name = "cboTerm"
        Me.cboTerm.Size = New System.Drawing.Size(180, 28)
        Me.cboTerm.TabIndex = 2
        Me.cboTerm.Text = "1"
        '
        'lblPaymentResult
        '
        Me.lblPaymentResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblPaymentResult.Location = New System.Drawing.Point(354, 334)
        Me.lblPaymentResult.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblPaymentResult.Name = "lblPaymentResult"
        Me.lblPaymentResult.Size = New System.Drawing.Size(180, 34)
        Me.lblPaymentResult.TabIndex = 6
        Me.lblPaymentResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblFeeResult
        '
        Me.lblFeeResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblFeeResult.Location = New System.Drawing.Point(354, 378)
        Me.lblFeeResult.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblFeeResult.Name = "lblFeeResult"
        Me.lblFeeResult.Size = New System.Drawing.Size(180, 34)
        Me.lblFeeResult.TabIndex = 7
        Me.lblFeeResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnCalculate
        '
        Me.btnCalculate.Location = New System.Drawing.Point(356, 468)
        Me.btnCalculate.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnCalculate.Name = "btnCalculate"
        Me.btnCalculate.Size = New System.Drawing.Size(182, 35)
        Me.btnCalculate.TabIndex = 3
        Me.btnCalculate.Text = "Calculate"
        Me.btnCalculate.UseVisualStyleBackColor = True
        '
        'lblCopyRight
        '
        Me.lblCopyRight.AutoSize = True
        Me.lblCopyRight.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCopyRight.Location = New System.Drawing.Point(48, 586)
        Me.lblCopyRight.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblCopyRight.Name = "lblCopyRight"
        Me.lblCopyRight.Size = New System.Drawing.Size(175, 44)
        Me.lblCopyRight.TabIndex = 8
        Me.lblCopyRight.Text = "VB.NET" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Windows Forms Lab"
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(423, 586)
        Me.btnExit.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(112, 35)
        Me.btnExit.TabIndex = 4
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'btnCalculateInputBox
        '
        Me.btnCalculateInputBox.Location = New System.Drawing.Point(356, 512)
        Me.btnCalculateInputBox.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnCalculateInputBox.Name = "btnCalculateInputBox"
        Me.btnCalculateInputBox.Size = New System.Drawing.Size(180, 35)
        Me.btnCalculateInputBox.TabIndex = 4
        Me.btnCalculateInputBox.Text = "Calculate Using Input Box"
        Me.btnCalculateInputBox.UseVisualStyleBackColor = True
        '
        'lbldate
        '
        Me.lbldate.AutoSize = True
        Me.lbldate.Location = New System.Drawing.Point(170, 43)
        Me.lbldate.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lbldate.Name = "lbldate"
        Me.lbldate.Size = New System.Drawing.Size(57, 20)
        Me.lbldate.TabIndex = 9
        Me.lbldate.Text = "Label1"
        '
        'frmLoanCalculator
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(758, 720)
        Me.Controls.Add(Me.lbldate)
        Me.Controls.Add(Me.btnCalculateInputBox)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.lblCopyRight)
        Me.Controls.Add(Me.btnCalculate)
        Me.Controls.Add(Me.lblFeeResult)
        Me.Controls.Add(Me.lblPaymentResult)
        Me.Controls.Add(Me.cboTerm)
        Me.Controls.Add(Me.cboRate)
        Me.Controls.Add(Me.txtPrinciple)
        Me.Controls.Add(Me.lblFees)
        Me.Controls.Add(Me.lblPayment)
        Me.Controls.Add(Me.lblTerm)
        Me.Controls.Add(Me.lblRate)
        Me.Controls.Add(Me.lblPrinciple)
        Me.Controls.Add(Me.lblInfo)
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "frmLoanCalculator"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Loan Payment Calculator"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblInfo As System.Windows.Forms.Label
    Friend WithEvents lblPrinciple As System.Windows.Forms.Label
    Friend WithEvents lblRate As System.Windows.Forms.Label
    Friend WithEvents lblTerm As System.Windows.Forms.Label
    Friend WithEvents lblPayment As System.Windows.Forms.Label
    Friend WithEvents lblFees As System.Windows.Forms.Label
    Friend WithEvents txtPrinciple As System.Windows.Forms.TextBox
    Friend WithEvents cboRate As System.Windows.Forms.ComboBox
    Friend WithEvents cboTerm As System.Windows.Forms.ComboBox
    Friend WithEvents lblPaymentResult As System.Windows.Forms.Label
    Friend WithEvents lblFeeResult As System.Windows.Forms.Label
    Friend WithEvents btnCalculate As System.Windows.Forms.Button
    Friend WithEvents lblCopyRight As System.Windows.Forms.Label
    Friend WithEvents btnExit As System.Windows.Forms.Button
    Friend WithEvents btnCalculateInputBox As System.Windows.Forms.Button
    Friend WithEvents lbldate As Label
End Class
