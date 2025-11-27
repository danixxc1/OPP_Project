Public Class UcPalindrome
    Public Sub New()
        InitializeComponent()
    End Sub
    Private Sub checkBtn_Click_1(sender As Object, e As EventArgs) Handles checkBtn.Click
        Dim originalText As String = inputText.Text.Trim()
        Dim reversedText As String = StrReverse(originalText)

        If String.IsNullOrWhiteSpace(originalText) Then
            MessageBox.Show("Please enter some text first.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            inputText.Focus()
            Exit Sub
        End If

        If Not originalText.Any(AddressOf Char.IsLetter) Then
            MessageBox.Show("Input must contain at least one letter.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error)
            inputText.Focus()
            Exit Sub
        End If

        ' Show reversed text
        ReversedTxtDisplay.Text = reversedText

        ' Compare original with reversed (ignore case and spaces if you like)
        If String.Equals(originalText, reversedText, StringComparison.OrdinalIgnoreCase) Then
            resultDisplay.Text = "Palindrome!"
            resultDisplay.ForeColor = Color.Green
        Else
            resultDisplay.Text = "Not a palindrome."
            resultDisplay.ForeColor = Color.Red
        End If
    End Sub

    Private Sub inputText_TextChanged(sender As Object, e As EventArgs) Handles inputText.TextChanged

    End Sub
End Class
