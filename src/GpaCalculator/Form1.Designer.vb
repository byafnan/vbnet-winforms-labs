<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmExamResult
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmExamResult))
        Me.picLogo = New System.Windows.Forms.PictureBox()
        Me.lblCNameFoP2 = New System.Windows.Forms.Label()
        Me.lblCNameIBIS = New System.Windows.Forms.Label()
        Me.lblCNameCalc = New System.Windows.Forms.Label()
        Me.lblCName = New System.Windows.Forms.Label()
        Me.lblMark = New System.Windows.Forms.Label()
        Me.txtFoP2 = New System.Windows.Forms.TextBox()
        Me.txtIBIS = New System.Windows.Forms.TextBox()
        Me.txtCalculus = New System.Windows.Forms.TextBox()
        Me.lblGrade = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lblCrdHour = New System.Windows.Forms.Label()
        Me.lblGradeFoP2 = New System.Windows.Forms.Label()
        Me.lblGradeIBIS = New System.Windows.Forms.Label()
        Me.lblGradeCalc = New System.Windows.Forms.Label()
        Me.lblTotPoint = New System.Windows.Forms.Label()
        Me.lblPointCalc = New System.Windows.Forms.Label()
        Me.lblPointIBIS = New System.Windows.Forms.Label()
        Me.lblPointFoP2 = New System.Windows.Forms.Label()
        Me.lblTotPointCalc = New System.Windows.Forms.Label()
        Me.lblTotPointIBIS = New System.Windows.Forms.Label()
        Me.lblTotPointFoP2 = New System.Windows.Forms.Label()
        Me.btnCalculate = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lblStandingResult = New System.Windows.Forms.Label()
        Me.lblStanding = New System.Windows.Forms.Label()
        Me.lblGPAResult = New System.Windows.Forms.Label()
        Me.lblGPA = New System.Windows.Forms.Label()
        Me.lblCrdFoP2 = New System.Windows.Forms.Label()
        Me.lblCrdIBIS = New System.Windows.Forms.Label()
        Me.lblCrdCalculus = New System.Windows.Forms.Label()
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'picLogo
        '
        Me.picLogo.Image = CType(resources.GetObject("picLogo.Image"), System.Drawing.Image)
        Me.picLogo.Location = New System.Drawing.Point(508, 18)
        Me.picLogo.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.picLogo.Name = "picLogo"
        Me.picLogo.Size = New System.Drawing.Size(118, 195)
        Me.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picLogo.TabIndex = 0
        Me.picLogo.TabStop = False
        '
        'lblCNameFoP2
        '
        Me.lblCNameFoP2.AutoSize = True
        Me.lblCNameFoP2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCNameFoP2.Location = New System.Drawing.Point(50, 291)
        Me.lblCNameFoP2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblCNameFoP2.Name = "lblCNameFoP2"
        Me.lblCNameFoP2.Size = New System.Drawing.Size(284, 25)
        Me.lblCNameFoP2.TabIndex = 1
        Me.lblCNameFoP2.Text = "Fundamental of Programming 2"
        '
        'lblCNameIBIS
        '
        Me.lblCNameIBIS.AutoSize = True
        Me.lblCNameIBIS.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCNameIBIS.Location = New System.Drawing.Point(50, 338)
        Me.lblCNameIBIS.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblCNameIBIS.Name = "lblCNameIBIS"
        Me.lblCNameIBIS.Size = New System.Drawing.Size(391, 25)
        Me.lblCNameIBIS.TabIndex = 2
        Me.lblCNameIBIS.Text = "Introduction to Business Information System"
        '
        'lblCNameCalc
        '
        Me.lblCNameCalc.AutoSize = True
        Me.lblCNameCalc.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCNameCalc.Location = New System.Drawing.Point(50, 386)
        Me.lblCNameCalc.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblCNameCalc.Name = "lblCNameCalc"
        Me.lblCNameCalc.Size = New System.Drawing.Size(88, 25)
        Me.lblCNameCalc.TabIndex = 3
        Me.lblCNameCalc.Text = "Calculus"
        '
        'lblCName
        '
        Me.lblCName.AutoSize = True
        Me.lblCName.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCName.Location = New System.Drawing.Point(50, 243)
        Me.lblCName.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblCName.Name = "lblCName"
        Me.lblCName.Size = New System.Drawing.Size(133, 25)
        Me.lblCName.TabIndex = 4
        Me.lblCName.Text = "Course Name"
        '
        'lblMark
        '
        Me.lblMark.AutoSize = True
        Me.lblMark.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMark.Location = New System.Drawing.Point(609, 243)
        Me.lblMark.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblMark.Name = "lblMark"
        Me.lblMark.Size = New System.Drawing.Size(56, 25)
        Me.lblMark.TabIndex = 5
        Me.lblMark.Text = "Mark"
        '
        'txtFoP2
        '
        Me.txtFoP2.Location = New System.Drawing.Point(594, 285)
        Me.txtFoP2.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtFoP2.Name = "txtFoP2"
        Me.txtFoP2.Size = New System.Drawing.Size(90, 26)
        Me.txtFoP2.TabIndex = 6
        '
        'txtIBIS
        '
        Me.txtIBIS.Location = New System.Drawing.Point(594, 332)
        Me.txtIBIS.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtIBIS.Name = "txtIBIS"
        Me.txtIBIS.Size = New System.Drawing.Size(90, 26)
        Me.txtIBIS.TabIndex = 7
        '
        'txtCalculus
        '
        Me.txtCalculus.Location = New System.Drawing.Point(594, 380)
        Me.txtCalculus.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtCalculus.Name = "txtCalculus"
        Me.txtCalculus.Size = New System.Drawing.Size(90, 26)
        Me.txtCalculus.TabIndex = 8
        '
        'lblGrade
        '
        Me.lblGrade.AutoSize = True
        Me.lblGrade.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGrade.Location = New System.Drawing.Point(722, 243)
        Me.lblGrade.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblGrade.Name = "lblGrade"
        Me.lblGrade.Size = New System.Drawing.Size(66, 25)
        Me.lblGrade.TabIndex = 9
        Me.lblGrade.Text = "Grade"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(831, 243)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(56, 25)
        Me.Label2.TabIndex = 10
        Me.Label2.Text = "Point"
        '
        'lblCrdHour
        '
        Me.lblCrdHour.AutoSize = True
        Me.lblCrdHour.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCrdHour.Location = New System.Drawing.Point(466, 243)
        Me.lblCrdHour.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblCrdHour.Name = "lblCrdHour"
        Me.lblCrdHour.Size = New System.Drawing.Size(111, 25)
        Me.lblCrdHour.TabIndex = 11
        Me.lblCrdHour.Text = "Credit Hour"
        '
        'lblGradeFoP2
        '
        Me.lblGradeFoP2.AutoSize = True
        Me.lblGradeFoP2.Enabled = False
        Me.lblGradeFoP2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGradeFoP2.Location = New System.Drawing.Point(726, 285)
        Me.lblGradeFoP2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblGradeFoP2.Name = "lblGradeFoP2"
        Me.lblGradeFoP2.Size = New System.Drawing.Size(62, 25)
        Me.lblGradeFoP2.TabIndex = 15
        Me.lblGradeFoP2.Text = "          "
        '
        'lblGradeIBIS
        '
        Me.lblGradeIBIS.AutoSize = True
        Me.lblGradeIBIS.Enabled = False
        Me.lblGradeIBIS.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGradeIBIS.Location = New System.Drawing.Point(726, 334)
        Me.lblGradeIBIS.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblGradeIBIS.Name = "lblGradeIBIS"
        Me.lblGradeIBIS.Size = New System.Drawing.Size(62, 25)
        Me.lblGradeIBIS.TabIndex = 16
        Me.lblGradeIBIS.Text = "          "
        '
        'lblGradeCalc
        '
        Me.lblGradeCalc.AutoSize = True
        Me.lblGradeCalc.Enabled = False
        Me.lblGradeCalc.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGradeCalc.Location = New System.Drawing.Point(726, 383)
        Me.lblGradeCalc.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblGradeCalc.Name = "lblGradeCalc"
        Me.lblGradeCalc.Size = New System.Drawing.Size(62, 25)
        Me.lblGradeCalc.TabIndex = 17
        Me.lblGradeCalc.Text = "          "
        '
        'lblTotPoint
        '
        Me.lblTotPoint.AutoSize = True
        Me.lblTotPoint.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotPoint.Location = New System.Drawing.Point(914, 243)
        Me.lblTotPoint.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblTotPoint.Name = "lblTotPoint"
        Me.lblTotPoint.Size = New System.Drawing.Size(105, 25)
        Me.lblTotPoint.TabIndex = 18
        Me.lblTotPoint.Text = "Total Point"
        '
        'lblPointCalc
        '
        Me.lblPointCalc.AutoSize = True
        Me.lblPointCalc.Enabled = False
        Me.lblPointCalc.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPointCalc.Location = New System.Drawing.Point(828, 383)
        Me.lblPointCalc.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblPointCalc.Name = "lblPointCalc"
        Me.lblPointCalc.Size = New System.Drawing.Size(62, 25)
        Me.lblPointCalc.TabIndex = 21
        Me.lblPointCalc.Text = "          "
        '
        'lblPointIBIS
        '
        Me.lblPointIBIS.AutoSize = True
        Me.lblPointIBIS.Enabled = False
        Me.lblPointIBIS.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPointIBIS.Location = New System.Drawing.Point(828, 334)
        Me.lblPointIBIS.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblPointIBIS.Name = "lblPointIBIS"
        Me.lblPointIBIS.Size = New System.Drawing.Size(62, 25)
        Me.lblPointIBIS.TabIndex = 20
        Me.lblPointIBIS.Text = "          "
        '
        'lblPointFoP2
        '
        Me.lblPointFoP2.AutoSize = True
        Me.lblPointFoP2.Enabled = False
        Me.lblPointFoP2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPointFoP2.Location = New System.Drawing.Point(828, 285)
        Me.lblPointFoP2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblPointFoP2.Name = "lblPointFoP2"
        Me.lblPointFoP2.Size = New System.Drawing.Size(62, 25)
        Me.lblPointFoP2.TabIndex = 19
        Me.lblPointFoP2.Text = "          "
        '
        'lblTotPointCalc
        '
        Me.lblTotPointCalc.AutoSize = True
        Me.lblTotPointCalc.Enabled = False
        Me.lblTotPointCalc.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotPointCalc.Location = New System.Drawing.Point(940, 382)
        Me.lblTotPointCalc.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblTotPointCalc.Name = "lblTotPointCalc"
        Me.lblTotPointCalc.Size = New System.Drawing.Size(62, 25)
        Me.lblTotPointCalc.TabIndex = 24
        Me.lblTotPointCalc.Text = "          "
        '
        'lblTotPointIBIS
        '
        Me.lblTotPointIBIS.AutoSize = True
        Me.lblTotPointIBIS.Enabled = False
        Me.lblTotPointIBIS.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotPointIBIS.Location = New System.Drawing.Point(940, 332)
        Me.lblTotPointIBIS.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblTotPointIBIS.Name = "lblTotPointIBIS"
        Me.lblTotPointIBIS.Size = New System.Drawing.Size(62, 25)
        Me.lblTotPointIBIS.TabIndex = 23
        Me.lblTotPointIBIS.Text = "          "
        '
        'lblTotPointFoP2
        '
        Me.lblTotPointFoP2.AutoSize = True
        Me.lblTotPointFoP2.Enabled = False
        Me.lblTotPointFoP2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotPointFoP2.Location = New System.Drawing.Point(940, 283)
        Me.lblTotPointFoP2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblTotPointFoP2.Name = "lblTotPointFoP2"
        Me.lblTotPointFoP2.Size = New System.Drawing.Size(62, 25)
        Me.lblTotPointFoP2.TabIndex = 22
        Me.lblTotPointFoP2.Text = "          "
        '
        'btnCalculate
        '
        Me.btnCalculate.Location = New System.Drawing.Point(423, 646)
        Me.btnCalculate.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnCalculate.Name = "btnCalculate"
        Me.btnCalculate.Size = New System.Drawing.Size(112, 35)
        Me.btnCalculate.TabIndex = 25
        Me.btnCalculate.Text = "Calculate"
        Me.btnCalculate.UseVisualStyleBackColor = True
        '
        'btnClear
        '
        Me.btnClear.Location = New System.Drawing.Point(549, 646)
        Me.btnClear.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(112, 35)
        Me.btnClear.TabIndex = 26
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(670, 646)
        Me.btnExit.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(112, 35)
        Me.btnExit.TabIndex = 27
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.lblStandingResult)
        Me.Panel1.Controls.Add(Me.lblStanding)
        Me.Panel1.Controls.Add(Me.lblGPAResult)
        Me.Panel1.Controls.Add(Me.lblGPA)
        Me.Panel1.Location = New System.Drawing.Point(435, 454)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(428, 154)
        Me.Panel1.TabIndex = 28
        '
        'lblStandingResult
        '
        Me.lblStandingResult.AutoSize = True
        Me.lblStandingResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblStandingResult.Enabled = False
        Me.lblStandingResult.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStandingResult.Location = New System.Drawing.Point(136, 77)
        Me.lblStandingResult.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblStandingResult.Name = "lblStandingResult"
        Me.lblStandingResult.Size = New System.Drawing.Size(224, 27)
        Me.lblStandingResult.TabIndex = 32
        Me.lblStandingResult.Text = "                                          "
        '
        'lblStanding
        '
        Me.lblStanding.AutoSize = True
        Me.lblStanding.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStanding.Location = New System.Drawing.Point(32, 80)
        Me.lblStanding.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblStanding.Name = "lblStanding"
        Me.lblStanding.Size = New System.Drawing.Size(96, 25)
        Me.lblStanding.TabIndex = 31
        Me.lblStanding.Text = "Standing:"
        '
        'lblGPAResult
        '
        Me.lblGPAResult.AutoSize = True
        Me.lblGPAResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblGPAResult.Enabled = False
        Me.lblGPAResult.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGPAResult.Location = New System.Drawing.Point(136, 17)
        Me.lblGPAResult.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblGPAResult.Name = "lblGPAResult"
        Me.lblGPAResult.Size = New System.Drawing.Size(64, 27)
        Me.lblGPAResult.TabIndex = 30
        Me.lblGPAResult.Text = "          "
        '
        'lblGPA
        '
        Me.lblGPA.AutoSize = True
        Me.lblGPA.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGPA.Location = New System.Drawing.Point(32, 20)
        Me.lblGPA.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblGPA.Name = "lblGPA"
        Me.lblGPA.Size = New System.Drawing.Size(60, 25)
        Me.lblGPA.TabIndex = 29
        Me.lblGPA.Text = "GPA:"
        '
        'lblCrdFoP2
        '
        Me.lblCrdFoP2.AutoSize = True
        Me.lblCrdFoP2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCrdFoP2.Location = New System.Drawing.Point(504, 285)
        Me.lblCrdFoP2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblCrdFoP2.Name = "lblCrdFoP2"
        Me.lblCrdFoP2.Size = New System.Drawing.Size(23, 25)
        Me.lblCrdFoP2.TabIndex = 12
        Me.lblCrdFoP2.Text = "5"
        '
        'lblCrdIBIS
        '
        Me.lblCrdIBIS.AutoSize = True
        Me.lblCrdIBIS.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCrdIBIS.Location = New System.Drawing.Point(504, 338)
        Me.lblCrdIBIS.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblCrdIBIS.Name = "lblCrdIBIS"
        Me.lblCrdIBIS.Size = New System.Drawing.Size(23, 25)
        Me.lblCrdIBIS.TabIndex = 13
        Me.lblCrdIBIS.Text = "5"
        '
        'lblCrdCalculus
        '
        Me.lblCrdCalculus.AutoSize = True
        Me.lblCrdCalculus.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCrdCalculus.Location = New System.Drawing.Point(504, 386)
        Me.lblCrdCalculus.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblCrdCalculus.Name = "lblCrdCalculus"
        Me.lblCrdCalculus.Size = New System.Drawing.Size(23, 25)
        Me.lblCrdCalculus.TabIndex = 14
        Me.lblCrdCalculus.Text = "5"
        '
        'frmExamResult
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1056, 705)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnCalculate)
        Me.Controls.Add(Me.lblTotPointCalc)
        Me.Controls.Add(Me.lblTotPointIBIS)
        Me.Controls.Add(Me.lblTotPointFoP2)
        Me.Controls.Add(Me.lblPointCalc)
        Me.Controls.Add(Me.lblPointIBIS)
        Me.Controls.Add(Me.lblPointFoP2)
        Me.Controls.Add(Me.lblTotPoint)
        Me.Controls.Add(Me.lblGradeCalc)
        Me.Controls.Add(Me.lblGradeIBIS)
        Me.Controls.Add(Me.lblGradeFoP2)
        Me.Controls.Add(Me.lblCrdCalculus)
        Me.Controls.Add(Me.lblCrdIBIS)
        Me.Controls.Add(Me.lblCrdFoP2)
        Me.Controls.Add(Me.lblCrdHour)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.lblGrade)
        Me.Controls.Add(Me.txtCalculus)
        Me.Controls.Add(Me.txtIBIS)
        Me.Controls.Add(Me.txtFoP2)
        Me.Controls.Add(Me.lblMark)
        Me.Controls.Add(Me.lblCName)
        Me.Controls.Add(Me.lblCNameCalc)
        Me.Controls.Add(Me.lblCNameIBIS)
        Me.Controls.Add(Me.lblCNameFoP2)
        Me.Controls.Add(Me.picLogo)
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "frmExamResult"
        Me.Text = "Examination Result"
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents picLogo As System.Windows.Forms.PictureBox
    Friend WithEvents lblCNameFoP2 As System.Windows.Forms.Label
    Friend WithEvents lblCNameIBIS As System.Windows.Forms.Label
    Friend WithEvents lblCNameCalc As System.Windows.Forms.Label
    Friend WithEvents lblCName As System.Windows.Forms.Label
    Friend WithEvents lblMark As System.Windows.Forms.Label
    Friend WithEvents txtFoP2 As System.Windows.Forms.TextBox
    Friend WithEvents txtIBIS As System.Windows.Forms.TextBox
    Friend WithEvents txtCalculus As System.Windows.Forms.TextBox
    Friend WithEvents lblGrade As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents lblCrdHour As System.Windows.Forms.Label
    Friend WithEvents lblGradeFoP2 As System.Windows.Forms.Label
    Friend WithEvents lblGradeIBIS As System.Windows.Forms.Label
    Friend WithEvents lblGradeCalc As System.Windows.Forms.Label
    Friend WithEvents lblTotPoint As System.Windows.Forms.Label
    Friend WithEvents lblPointCalc As System.Windows.Forms.Label
    Friend WithEvents lblPointIBIS As System.Windows.Forms.Label
    Friend WithEvents lblPointFoP2 As System.Windows.Forms.Label
    Friend WithEvents lblTotPointCalc As System.Windows.Forms.Label
    Friend WithEvents lblTotPointIBIS As System.Windows.Forms.Label
    Friend WithEvents lblTotPointFoP2 As System.Windows.Forms.Label
    Friend WithEvents btnCalculate As System.Windows.Forms.Button
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents btnExit As System.Windows.Forms.Button
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents lblStandingResult As System.Windows.Forms.Label
    Friend WithEvents lblStanding As System.Windows.Forms.Label
    Friend WithEvents lblGPAResult As System.Windows.Forms.Label
    Friend WithEvents lblGPA As System.Windows.Forms.Label
    Friend WithEvents lblCrdFoP2 As System.Windows.Forms.Label
    Friend WithEvents lblCrdIBIS As System.Windows.Forms.Label
    Friend WithEvents lblCrdCalculus As System.Windows.Forms.Label

End Class
