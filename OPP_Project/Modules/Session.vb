Module Session
    Public CurrentUserId As Integer = 0
    Public CurrentUsername As String = ""
    Public CurrentFullname As String = ""

    Public Sub EstablishSession(userId As Integer, username As String, fullname As String)
        CurrentUserId = userId
        CurrentUsername = username
        CurrentFullname = fullname
    End Sub

    Public Sub ClearSession()
        CurrentUserId = 0
        CurrentUsername = ""
        CurrentFullname = ""
    End Sub
End Module
