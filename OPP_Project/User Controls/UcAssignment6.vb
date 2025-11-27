Public Class UcAssignment6

    Private Sub submitBtn_Click(sender As Object, e As EventArgs) Handles submitBtn.Click
        Dim firstName = fName.Text
        Dim lastName = lName.Text

        result.Text = "Full Name: " & firstName & " " & lastName
    End Sub

    Private Sub submitBtn1_Click(sender As Object, e As EventArgs) Handles submitBtn1.Click
        result1.Text = "Full Name: " & fName1.Text & " " & lName1.Text
    End Sub
End Class

