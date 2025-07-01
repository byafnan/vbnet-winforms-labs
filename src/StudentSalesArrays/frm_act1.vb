''' <summary>
''' Activity 1: reads 10 student names into a one-dimensional array and lists them.
''' Next opens the sales form (Activity 2).
''' </summary>
Public Class Form1
    Const LastIndex As Integer = 9       ' 0-based, so 10 students
    Dim strName(LastIndex) As String

    ' Input: one input box per student.
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        For intIndex As Integer = 0 To LastIndex
            strName(intIndex) = InputBox("Please enter student's name " & intIndex + 1 & ":", "Name")
        Next
    End Sub

    ' Output: numbered list. Cleared first so repeated clicks don't duplicate rows.
    Private Sub btnDisplay_Click(sender As Object, e As EventArgs) Handles btnDisplay.Click
        lstName.Items.Clear()
        For intIndex As Integer = 0 To LastIndex
            lstName.Items.Add(intIndex + 1 & ": " & strName(intIndex))
        Next
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        frm_act2.Show()
        Me.Hide()
    End Sub
End Class
