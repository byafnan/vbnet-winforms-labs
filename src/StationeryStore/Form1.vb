''' <summary>
''' Stationery store till. The store list holds items as "priceMYR NAME" (for example "2.50MYR PEN").
''' Buying an item copies it, its price and the quantity into three parallel list boxes,
''' and Calculate Total walks those lists with a Do While loop.
''' </summary>
Public Class Stationery

    ' Input: one item in "priceMYR item" format. Stored in upper case.
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim strItem As String = InputBox("Enter stationery item using priceMYR Item Format", "Add item")
        If strItem.Trim() = "" Then Return ' Cancel or empty input

        If Val(strItem) <= 0 Then
            MsgBox("Start the item with its price, for example 2.50MYR PEN.", MsgBoxStyle.Exclamation, "Invalid item")
            Return
        End If
        lstStationery.Items.Add(UCase(strItem))
    End Sub

    ' Input: selected store item plus a quantity from an input box.
    Private Sub btnBuy_Click(sender As Object, e As EventArgs) Handles btnBuy.Click
        If lstStationery.SelectedItem Is Nothing Then
            MsgBox("Select an item in the store list first.", MsgBoxStyle.Exclamation, "No item selected")
            Return
        End If

        Dim strQuantity As String = InputBox("Quantity", "Quantity")
        If Not IsNumeric(strQuantity) OrElse Val(strQuantity) <= 0 OrElse Val(strQuantity) <> Int(Val(strQuantity)) Then
            MsgBox("Quantity must be a whole number above 0.", MsgBoxStyle.Exclamation, "Invalid quantity")
            Return
        End If

        Dim strItem As String = lstStationery.SelectedItem.ToString()
        Dim sngPrice As Single = CSng(Val(strItem)) ' Val reads the leading price and stops at "MYR"

        lstStationeryBuy.Items.Add(strItem)
        lstPrice.Items.Add(Format(sngPrice, "0.00"))
        lstQuantity.Items.Add(CInt(Val(strQuantity)))
    End Sub

    ' Process: total = sum of price x quantity over the bought rows.
    ' The lab also asks for Do Loop While, For Next and Do Until versions. Any of them works here.
    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        Dim sngTotalPrice As Single = 0
        Dim intIndex As Integer = 0

        Do While intIndex < lstPrice.Items.Count
            sngTotalPrice += CSng(lstPrice.Items(intIndex)) * CInt(lstQuantity.Items(intIndex))
            intIndex += 1
        Loop

        lblTotal.Text = "Your total stationery sales: " & Format(sngTotalPrice, "currency")
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        lstPrice.Items.Clear()
        lstQuantity.Items.Clear()
        lstStationeryBuy.Items.Clear()
        lblTotal.Text = ""
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class
