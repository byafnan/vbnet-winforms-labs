''' <summary>
''' GPA calculator for three foundation courses. Each mark is graded when its text box loses focus,
''' and Calculate turns the three course totals into a GPA and an academic standing.
''' </summary>
Public Class frmExamResult
    ' Grade point x credit hours for each course, set by the Leave handlers.
    Dim sngFoP2_totpoint, sngIBIS_totpoint, sngCalc_totpoint As Single

    ''' <summary>Maps a mark (0 to 100) to a letter grade and grade point on a foundation-level grading scale.</summary>
    ''' <param name="mark">Course mark.</param>
    ''' <param name="grade">Receives the letter grade.</param>
    ''' <param name="point">Receives the grade point.</param>
    Private Sub GradeFor(mark As Single, ByRef grade As String, ByRef point As Single)
        Select Case mark
            Case Is < 40 : grade = "F" : point = 0.0
            Case Is < 45 : grade = "D" : point = 1.0
            Case Is < 50 : grade = "D+" : point = 1.5
            Case Is < 55 : grade = "C" : point = 2.0
            Case Is < 65 : grade = "C+" : point = 2.5
            Case Is < 75 : grade = "B" : point = 3.0
            Case Is < 80 : grade = "B+" : point = 3.5
            Case Is < 85 : grade = "A-" : point = 3.75
            Case Else : grade = "A" : point = 4.0
        End Select
    End Sub

    ''' <summary>
    ''' Grades one course and fills its grade, point and total-point labels.
    ''' An empty or invalid mark clears the row instead.
    ''' </summary>
    ''' <returns>The course total point (grade point x credit hours), or 0 for an invalid mark.</returns>
    Private Function ShowCourseResult(markBox As TextBox, creditLabel As Label, gradeLabel As Label,
                                      pointLabel As Label, totalLabel As Label) As Single
        If markBox.Text = "" Then Return 0

        If Not IsNumeric(markBox.Text) OrElse Val(markBox.Text) < 0 OrElse Val(markBox.Text) > 100 Then
            MsgBox("Mark must be a number from 0 to 100.", MsgBoxStyle.Exclamation, "Invalid mark")
            markBox.Clear()
            gradeLabel.Text = "" : pointLabel.Text = "" : totalLabel.Text = ""
            Return 0
        End If

        Dim grade As String = ""
        Dim point As Single
        GradeFor(CSng(Val(markBox.Text)), grade, point)

        Dim total As Single = point * CSng(Val(creditLabel.Text))
        gradeLabel.Text = grade
        pointLabel.Text = point.ToString()
        totalLabel.Text = Format(total, "0.00")
        Return total
    End Function

    Private Sub txtFoP2_Leave(sender As Object, e As EventArgs) Handles txtFoP2.Leave
        sngFoP2_totpoint = ShowCourseResult(txtFoP2, lblCrdFoP2, lblGradeFoP2, lblPointFoP2, lblTotPointFoP2)
    End Sub

    Private Sub txtIBIS_Leave(sender As Object, e As EventArgs) Handles txtIBIS.Leave
        sngIBIS_totpoint = ShowCourseResult(txtIBIS, lblCrdIBIS, lblGradeIBIS, lblPointIBIS, lblTotPointIBIS)
    End Sub

    Private Sub txtCalculus_Leave(sender As Object, e As EventArgs) Handles txtCalculus.Leave
        sngCalc_totpoint = ShowCourseResult(txtCalculus, lblCrdCalculus, lblGradeCalc, lblPointCalc, lblTotPointCalc)
    End Sub

    ' Output: GPA = sum of total points / sum of credit hours, then standing by GPA band.
    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        If txtFoP2.Text = "" OrElse txtIBIS.Text = "" OrElse txtCalculus.Text = "" Then
            MsgBox("Enter all three marks first.", MsgBoxStyle.Exclamation, "Missing marks")
            Return
        End If

        Dim sngGPA As Single = (sngFoP2_totpoint + sngIBIS_totpoint + sngCalc_totpoint) /
                               (Val(lblCrdFoP2.Text) + Val(lblCrdIBIS.Text) + Val(lblCrdCalculus.Text))
        lblGPAResult.Text = Format(sngGPA, "0.00")

        Select Case sngGPA
            Case Is < 1.0 : lblStandingResult.Text = "ACADEMIC DISMISSAL"
            Case Is < 2.0 : lblStandingResult.Text = "PROBATION"
            Case Is < 2.5 : lblStandingResult.Text = "PASS"
            Case Is < 3.5 : lblStandingResult.Text = "GOOD STANDING"
            Case Else : lblStandingResult.Text = "DEAN'S LIST"
        End Select
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        For Each box As TextBox In {txtFoP2, txtIBIS, txtCalculus}
            box.Clear()
        Next
        For Each lbl As Label In {lblGradeFoP2, lblGradeIBIS, lblGradeCalc,
                                  lblPointFoP2, lblPointIBIS, lblPointCalc,
                                  lblTotPointFoP2, lblTotPointIBIS, lblTotPointCalc,
                                  lblGPAResult, lblStandingResult}
            lbl.Text = ""
        Next
        sngFoP2_totpoint = 0 : sngIBIS_totpoint = 0 : sngCalc_totpoint = 0
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class
