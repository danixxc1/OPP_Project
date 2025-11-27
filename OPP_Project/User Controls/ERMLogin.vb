Imports MySql.Data.MySqlClient

Public Class ERMLogin
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim username = txtUsername.Text.Trim()
        Dim password = txtPassword.Text

        If username = "" OrElse password = "" Then
            MessageBox.Show("Enter username and password.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn = DBModule.GetConnection()
                conn.Open()
                Dim sql = "SELECT id, username, password_hash, fullname FROM users WHERE username = @username LIMIT 1"
                Using cmd = New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@username", username)
                    Using rdr = cmd.ExecuteReader()
                        If rdr.Read() Then
                            Dim dbHash = rdr("password_hash").ToString()
                            Dim inputHash = DBModule.Sha256Hash(password)
                            If String.Equals(dbHash, inputHash, StringComparison.OrdinalIgnoreCase) Then
                                ' success
                                Dim uid = Convert.ToInt32(rdr("id"))
                                Dim uname = rdr("username").ToString()
                                Dim fname = If(rdr("fullname") IsNot DBNull.Value, rdr("fullname").ToString(), "")
                                Session.EstablishSession(uid, uname, fname)

                                ' show the main ERM form
                                Dim main As New ERMMain()
                                main.Show()

                                ' close the host form (FormExample) that contains this user control
                                Dim hostForm = TryCast(GetAncestorForm(), FormExample)
                                If hostForm IsNot Nothing Then
                                    ' Prevent FormExample_FormClosing from showing Form1
                                    hostForm.Tag = "DoNotShowForm1"
                                    hostForm.Close()
                                End If

                            Else
                                MessageBox.Show("Invalid username or password.", "Login failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            End If
                        Else
                            MessageBox.Show("Invalid username or password.", "Login failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error connecting to database: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtPassword.UseSystemPasswordChar = True
        txtUsername.Focus()
    End Sub

    ' Utility: find the top-level form that hosts this control
    Private Function GetAncestorForm() As Form
        Dim c As Control = Me
        While c IsNot Nothing AndAlso Not TypeOf c Is Form
            c = c.Parent
        End While
        Return TryCast(c, Form)
    End Function
End Class