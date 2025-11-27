Public Class UcClasses_Object_Example
    Private Sub enterBtn_Click(sender As Object, e As EventArgs) Handles enterBtn.Click

        Dim car As New Car With {
        .Brand = carBrand.Text,
        .Color = carColor.Text
    }

        resultDisplay.Text = car.Drive()
        resultDisplay.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
    End Sub
End Class
Public Class Car
    Public Property Brand As String
    Public Property Color As String

    Public Function Drive() As String
        Return Brand & " in " & Color & " color is driving."
    End Function
End Class

