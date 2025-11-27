Public Class UcBasicCalculator
    Private defaultResultLocation As Point
    Private defaultResultLblLocation As Point
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        defaultResultLocation = resultBox.Location
        defaultResultLblLocation = resultLbl.Location

        rad1.Checked = False
        rad2.Checked = False
        rad3.Checked = False
        rad4.Checked = False
        rad5.Checked = False
        rad6.Checked = False
        rad7.Checked = False
        rad8.Checked = False
    End Sub

    Private Sub rad1_CheckedChanged(sender As Object, e As EventArgs) Handles rad1.Click



        If rad1.Checked Then
            firstNum.Text = "Base:"
            secondNum.Text = "Power:"
            secondNum.Visible = True
            inputSecond.Visible = True

            resultBox.Location = defaultResultLocation
            resultLbl.Location = defaultResultLblLocation
        End If

    End Sub

    Private Sub rad2_CheckedChanged(sender As Object, e As EventArgs) Handles rad2.Click

        If rad2.Checked Then
            firstNum.Text = "1st Number:"
            secondNum.Text = "2nd Number:"
            secondNum.Visible = True
            inputSecond.Visible = True

            resultBox.Location = defaultResultLocation
            resultLbl.Location = defaultResultLblLocation
        End If

    End Sub

    Private Sub rad3_CheckedChanged(sender As Object, e As EventArgs) Handles rad3.Click

        If rad3.Checked Then
            firstNum.Text = "1st Number:"
            secondNum.Text = "2nd Number:"
            secondNum.Visible = True
            inputSecond.Visible = True

            resultBox.Location = defaultResultLocation
            resultLbl.Location = defaultResultLblLocation
        End If

    End Sub

    Private Sub rad4_CheckedChanged(sender As Object, e As EventArgs) Handles rad4.Click

        If rad4.Checked Then
            firstNum.Text = "1st Number:"
            secondNum.Text = "2nd Number:"
            secondNum.Visible = True
            inputSecond.Visible = True

            resultBox.Location = defaultResultLocation
            resultLbl.Location = defaultResultLblLocation
        End If

    End Sub

    Private Sub rad5_CheckedChanged(sender As Object, e As EventArgs) Handles rad5.Click

        If rad5.Checked Then
            firstNum.Text = "1st Number:"
            secondNum.Text = "2nd Number:"
            secondNum.Visible = True
            inputSecond.Visible = True

            resultBox.Location = defaultResultLocation
            resultLbl.Location = defaultResultLblLocation
        End If

    End Sub

    Private Sub rad6_CheckedChanged(sender As Object, e As EventArgs) Handles rad6.Click

        If rad6.Checked Then
            firstNum.Text = "1st Number:"
            secondNum.Text = "2nd Number:"
            secondNum.Visible = True
            inputSecond.Visible = True

            resultBox.Location = defaultResultLocation
            resultLbl.Location = defaultResultLblLocation
        End If

    End Sub

    Private Sub rad7_CheckedChanged(sender As Object, e As EventArgs) Handles rad7.Click

        If rad7.Checked Then
            firstNum.Text = "1st Number:"
            secondNum.Text = "2nd Number:"
            secondNum.Visible = True
            inputSecond.Visible = True

            resultBox.Location = defaultResultLocation
            resultLbl.Location = defaultResultLblLocation
        End If

    End Sub

    Private Sub rad8_CheckedChanged(sender As Object, e As EventArgs) Handles rad8.Click

        If rad8.Checked Then
            firstNum.Text = "Input Number:"
            secondNum.Visible = False
            inputSecond.Visible = False

            resultBox.Location = inputSecond.Location
            resultLbl.Location = secondNum.Location
        End If

    End Sub

    Private Sub calcBttn_Click(sender As Object, e As EventArgs) Handles calcBttn.Click

        Dim num1 As Double
        Dim num2 As Double

        If Not Double.TryParse(inputFirst.Text, num1) Then
            MessageBox.Show("Enter a valid first number")
            Exit Sub
        End If

        If inputSecond.Visible AndAlso Not Double.TryParse(inputSecond.Text, num2) Then
            MessageBox.Show("Enter a valid second number")
            Exit Sub
        End If

        Dim result As Double = 0

        Select Case True
            Case rad1.Checked
                resultBox.Text = Math.Pow(num1, num2)
                solDisplay.Text = "Solution: The selected operation is " & rad1.Text & ". So, " & num1 & " is raised to " & num2 & " equals to " & resultBox.Text
            Case rad2.Checked
                resultBox.Text = num1 + num2
                solDisplay.Text = "Solution: The selected operation is " & rad2.Text & ". So, " & num1 & " plus " & num2 & " equals to " & resultBox.Text
            Case rad3.Checked
                resultBox.Text = num1 - num2
                solDisplay.Text = "Solution: The selected operation is " & rad3.Text & ". So, " & num1 & " minus " & num2 & " equals to " & resultBox.Text
            Case rad4.Checked
                resultBox.Text = num1 * num2
                solDisplay.Text = "Solution: The selected operation is " & rad4.Text & ". So, " & num1 & " times " & num2 & " equals to " & resultBox.Text
            Case rad5.Checked
                resultBox.Text = num1 / num2
                solDisplay.Text = "Solution: The selected operation is " & rad5.Text & ". So, " & num1 & " divided by " & num2 & " equals to " & resultBox.Text
            Case rad6.Checked
                resultBox.Text = num1 \ num2
                solDisplay.Text = "Solution: The selected operation is " & rad6.Text & ". So, " & num1 & " \ " & num2 & " = " & resultBox.Text
            Case rad7.Checked
                resultBox.Text = num1 Mod num2
                solDisplay.Text = "Solution: The selected operation is " & rad7.Text & ". So, the remainder of " & num1 & " divided by " & num2 & " is equals to " & resultBox.Text
            Case rad8.Checked
                resultBox.Text = num1 * num1
                solDisplay.Text = "Solution: The selected operation is " & rad8.Text & ". So, " & num1 & " times " & num1 & " equals to " & resultBox.Text

        End Select

    End Sub
End Class
