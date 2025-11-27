Public Class UcInheritance_Example
    Private Sub speakBtn_Click(sender As Object, e As EventArgs) Handles speakBtn.Click
        Dim dog As New Dog()
        dog.Name = dogName.Text
        resultDisplay.Text = dog.Speak()
    End Sub
End Class
Public Class Animal
    Public Property Name As String
    Public Overridable Function Speak() As String
        Return "Some sound"
    End Function
End Class
Public Class Dog
    Inherits Animal
    Public Overrides Function Speak() As String
        Return "Woof! Woof! My name is " & Name & "."
    End Function
End Class
