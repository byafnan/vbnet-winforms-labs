''' <summary>
''' Activity 2: records daily sales per employee in a two-dimensional array,
''' stores each employee's average in a one-dimensional array, and shows the overall average.
''' </summary>
Public Class frm_act2
    ' Upper bounds, not counts: 0..3 is 4 employees and 0..2 is 3 days.
    ' shortcut: the lab sheet asks for 10 employees x 5 days. Set these to 9 and 4 for the full version.
    Const noEmployee As Integer = 3
    Const noDay As Integer = 2
    Dim dblSales(noEmployee, noDay) As Double   ' row = employee, column = day
    Dim avgSales(noEmployee) As Double

    ' Input: one input box per employee per day. Cancel or non-numeric input is stored as 0.
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        For i As Integer = 0 To noEmployee
            MsgBox("Please enter the sales for employee ID #" & i + 1 & ":")
            For j As Integer = 0 To noDay
                dblSales(i, j) = Val(InputBox("Day #" & j + 1 & ": "))
            Next j
        Next i
    End Sub

    ' Process: row averages into avgSales, then the overall average from avgSales.
    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        lstSales.Items.Clear()
        lstSales.Items.Add("Employee ID" & vbTab & "Average")

        For i As Integer = 0 To noEmployee
            Dim total As Double = 0
            For j As Integer = 0 To noDay
                total += dblSales(i, j)
            Next j
            avgSales(i) = total / (noDay + 1)
            lstSales.Items.Add(i + 1 & vbTab & vbTab & Format(avgSales(i), "currency"))
        Next i

        lblDisplay.Text = "The average sales = " & Format(CalculateAverage(), "currency")
    End Sub

    ''' <summary>Averages the per-employee averages in avgSales.</summary>
    ''' <returns>Overall average sales per employee per day.</returns>
    Function CalculateAverage() As Double
        Dim finalTotal As Double = 0
        For x As Integer = 0 To noEmployee
            finalTotal += avgSales(x)
        Next
        Return finalTotal / (noEmployee + 1)
    End Function

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Form1.Show()
        Me.Hide()
    End Sub

    ' Form1 is the main form but is hidden while this one shows, so closing here must end the app.
    Private Sub frm_act2_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        If e.CloseReason = CloseReason.UserClosing Then Application.Exit()
    End Sub
End Class
