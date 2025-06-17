''' <summary>
''' Reads Sales.txt (one "name TAB TAB amount" row per salesperson), lists the rows,
''' and shows the total and average sales.
''' </summary>
Public Class frmSales
    ' Sales.txt is copied next to the .exe on build (see SalesReport.vbproj).
    Private ReadOnly salesFile As String = IO.Path.Combine(Application.StartupPath, "Sales.txt")

    Private Sub btnRetrieve_Click(sender As Object, e As EventArgs) Handles btnRetrieve.Click
        If Not IO.File.Exists(salesFile) Then
            MsgBox("Sales.txt not found next to the program.", MsgBoxStyle.Exclamation, "Missing file")
            Return
        End If

        ' Input: every non-empty line of the file.
        lstSales.Items.Clear()
        Dim total As Double = 0
        Using reader As New IO.StreamReader(salesFile)
            Do While reader.Peek <> -1
                Dim line As String = reader.ReadLine()
                If line.Trim() = "" Then Continue Do
                lstSales.Items.Add(line)
                ' Process: the amount is the last tab-separated field.
                Dim fields() As String = line.Split(ControlChars.Tab)
                total += Val(fields(fields.Length - 1))
            Loop
        End Using

        If lstSales.Items.Count = 0 Then Return

        ' Output: total and average per salesperson.
        Dim average As Double = total / lstSales.Items.Count
        lblResult.Text = "The total sales is " & Format(total, "currency") & vbNewLine &
                         "The average sales is " & Format(average, "currency")
    End Sub
End Class
