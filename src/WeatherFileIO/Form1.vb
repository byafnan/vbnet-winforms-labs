''' <summary>
''' Activity 1: reads weather.txt line by line into the list box with a StreamReader.
''' </summary>
Public Class Form1
    ' Same file Form2 writes to. Lives next to the .exe so the app runs on any machine.
    Private ReadOnly dataFile As String = IO.Path.Combine(Application.StartupPath, "weather.txt")

    ' Output: every line of the file, replacing what the list showed before.
    Private Sub btnretrieve_Click(sender As Object, e As EventArgs) Handles btnretrieve.Click
        If Not IO.File.Exists(dataFile) Then
            MsgBox("No weather.txt yet. Save some data in Activity 2 first.", MsgBoxStyle.Information, "No data")
            Return
        End If

        ListBox1.Items.Clear()
        Using readData As New IO.StreamReader(dataFile)
            Do Until readData.Peek = -1
                ListBox1.Items.Add(readData.ReadLine())
            Loop
        End Using
    End Sub

    ' Opens the raw file in Notepad so the user can see exactly what was written.
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If IO.File.Exists(dataFile) Then System.Diagnostics.Process.Start("notepad.exe", dataFile)
    End Sub
End Class
