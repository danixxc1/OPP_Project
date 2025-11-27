Public Class UcInterface_Example
    Private Sub ccBtn_Click(sender As Object, e As EventArgs) Handles ccBtn.Click
        Dim payment As IPayment = New CreditCardPayment()
        payment.Pay(Convert.ToDecimal(amount.Text))
    End Sub
    Private Sub cBtn_Click(sender As Object, e As EventArgs) Handles cBtn.Click
        Dim payment As IPayment = New CashPayment()
        payment.Pay(Convert.ToDecimal(amount.Text))
    End Sub
End Class
Public Interface IPayment
    Sub Pay(amount As Decimal)
End Interface
Public Class CreditCardPayment
    Implements IPayment
    Public Sub Pay(amount As Decimal) Implements IPayment.Pay
        MessageBox.Show("Paid " & amount & " using Credit Card")
    End Sub
End Class
Public Class CashPayment
    Implements IPayment
    Public Sub Pay(amount As Decimal) Implements IPayment.Pay
        MessageBox.Show("Paid " & amount & " in Cash")
    End Sub
End Class


