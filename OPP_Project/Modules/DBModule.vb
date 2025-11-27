Imports MySql.Data.MySqlClient
Imports System.Security.Cryptography
Imports System.Text

Module DBModule
    Public ReadOnly Property ConnString As String
        Get
            ' Adjust user & password if you have set root password.
            Return "server=localhost;user id=root;password=;database=employee_db;"
        End Get
    End Property

    Public Function GetConnection() As MySqlConnection
        Return New MySqlConnection(ConnString)
    End Function

    ' Utility: SHA256 hashing (returns lowercase hex)
    Public Function Sha256Hash(value As String) As String
        Using sha As SHA256 = SHA256.Create()
            Dim bytes = Encoding.UTF8.GetBytes(value)
            Dim hash = sha.ComputeHash(bytes)
            Dim sb As New StringBuilder()
            For Each b In hash
                sb.Append(b.ToString("x2"))
            Next
            Return sb.ToString()
        End Using
    End Function

    ' Execute scalar helper
    Public Function ExecuteScalar(query As String, paramsList As List(Of MySqlParameter)) As Object
        Using conn = GetConnection()
            conn.Open()
            Using cmd = New MySqlCommand(query, conn)
                If paramsList IsNot Nothing Then cmd.Parameters.AddRange(paramsList.ToArray())
                Return cmd.ExecuteScalar()
            End Using
        End Using
    End Function
End Module
