Public Class UcEncapsulation_Example
    Private Sub showBtn_Click(sender As Object, e As EventArgs) Handles showBtn.Click
        Dim person As New Person()

        ' Set properties (encapsulation in action)
        person.FirstName = fName.Text
        person.LastName = lName.Text

        ' Display full name using a method of the class
        fullName.Text = "Full Name: " & person.GetFullName()
        fullName.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
    End Sub
End Class
Public Class Person
    ' Private fields (encapsulation)
    Private _firstName As String
    Private _lastName As String

    Public Property FirstName As String
        Get
            Return _firstName
        End Get
        Set(value As String)
            _firstName = value
        End Set
    End Property

    Public Property LastName As String
        Get
            Return _lastName
        End Get
        Set(value As String)
            _lastName = value
        End Set
    End Property
    Public Function GetFullName() As String
        Return _firstName & " " & _lastName
    End Function
End Class


