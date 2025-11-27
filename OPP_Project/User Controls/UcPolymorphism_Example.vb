Public Class UcPolymorphism_Example
    Private Sub speakBtn_Click(sender As Object, e As EventArgs) Handles speakBtn.Click
        Dim animal As Animal1

        If animalPick.Text.ToLower = "dog" Then
            animal = New Dog1
        ElseIf animalPick.Text.ToLower = "cat" Then
            animal = New Cat1
        Else
            animal = New Animal1
        End If

        soundDisplay.Text = animal.Speak
    End Sub
End Class
Public Class Animal1
    Public Overridable Function Speak() As String
        Return "Some sound"
    End Function
End Class
Public Class Dog1
    Inherits Animal1
    Public Overrides Function Speak() As String
        Return "Woof! Woof!"
    End Function
End Class
Public Class Cat1
    Inherits Animal1
    Public Overrides Function Speak() As String
        Return "Meooow!"
    End Function
End Class


