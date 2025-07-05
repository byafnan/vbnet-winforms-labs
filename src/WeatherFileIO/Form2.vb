''' <summary>
''' Activity 2: collects location and wind speed pairs in a list box, then appends them to weather.txt.
''' </summary>
Public Class Form2
    Private ReadOnly dataFile As String = IO.Path.Combine(Application.StartupPath, "weather.txt")

    ' Input: location text and a numeric wind speed in km/h.
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If txtlocation.Text = "" Or txtwindspeed.Text = "" Then
            MsgBox("Please enter a complete input for location and its wind speed")
            txtlocation.Focus()
        ElseIf Not IsNumeric(txtwindspeed.Text) Then
            MsgBox("Invalid input !.." & vbCrLf & "Please enter wind speed in number")
            txtwindspeed.Clear()
            txtwindspeed.Focus()
        Else
            Dim windspeed As Double = CDbl(txtwindspeed.Text)
            lstweather.Items.Add(txtlocation.Text & vbTab & ":" & vbTab & windspeed)
            txtlocation.Clear()
            txtwindspeed.Clear()
            txtlocation.Focus()
        End If
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        txtlocation.Clear()
        txtwindspeed.Clear()
        txtlocation.Focus()
    End Sub

    ' Output: appends every listed row to the file, then empties the list
    ' so a second Save does not write the same rows twice.
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If lstweather.Items.Count = 0 Then
            MsgBox("Nothing to save. Add some data first.")
            Return
        End If

        Using saveData As New IO.StreamWriter(dataFile, True)
            For Each row As Object In lstweather.Items
                saveData.WriteLine(row)
            Next
        End Using

        MsgBox(lstweather.Items.Count & " DATA IS SAVED")
        lstweather.Items.Clear()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        lstweather.Items.Clear()
    End Sub

    Private Sub btnOpen_Click(sender As Object, e As EventArgs) Handles btnOpen.Click
        If IO.File.Exists(dataFile) Then System.Diagnostics.Process.Start("notepad.exe", dataFile)
    End Sub
End Class
