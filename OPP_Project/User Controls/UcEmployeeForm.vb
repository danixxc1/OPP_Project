Imports MySql.Data.MySqlClient

Public Class UcEmployeeForm
    Public Enum FormMode
        Add
        Edit
    End Enum

    Public Property Mode As FormMode = FormMode.Add
    Public Property EmployeeId As Integer = 0

    Private Sub ucEmployeeForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Mode = FormMode.Edit Then
            LoadEmployeeData()
        Else
            ClearForm()
        End If
    End Sub

    Private Sub LoadEmployeeData()
        Try
            Using conn = DBModule.GetConnection()
                conn.Open()
                Dim sql = "SELECT * FROM employees WHERE employee_id = @id LIMIT 1"
                Using cmd = New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id", EmployeeId)
                    Using rdr = cmd.ExecuteReader()
                        If rdr.Read() Then
                            txtFirstName.Text = rdr("first_name").ToString()
                            txtLastName.Text = rdr("last_name").ToString()
                            txtPosition.Text = rdr("position").ToString()
                            txtDepartment.Text = rdr("department").ToString()
                            txtSalary.Text = If(rdr("salary") IsNot DBNull.Value, Convert.ToDecimal(rdr("salary")).ToString("F2"), "")
                            If rdr("hire_date") IsNot DBNull.Value Then dtpHireDate.Value = Convert.ToDateTime(rdr("hire_date"))
                            txtContactNo.Text = rdr("contact_no").ToString()
                            txtEmail.Text = rdr("email").ToString()
                            txtAddress.Text = rdr("address").ToString()
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Failed to load employee details: " & ex.Message)
        End Try
    End Sub

    Private Sub ClearForm()
        txtFirstName.Clear()
        txtLastName.Clear()
        txtPosition.Clear()
        txtDepartment.Clear()
        txtSalary.Clear()
        dtpHireDate.Value = DateTime.Today
        txtContactNo.Clear()
        txtEmail.Clear()
        txtAddress.Clear()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        ' Return to list
        Dim mainForm = TryCast(Me.Parent, ERMMain)
        If mainForm IsNot Nothing Then
            mainForm.pnlMainHost.Controls.Clear()
            Dim uc As New UcEmployeeList()
            uc.Dock = DockStyle.Fill
            mainForm.pnlMainHost.Controls.Add(uc)
        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If Not ValidateForm() Then Return

        Try
            Using conn = DBModule.GetConnection()
                conn.Open()
                Dim sql As String
                If Mode = FormMode.Add Then
                    sql = "INSERT INTO employees (first_name, last_name, position, department, salary, hire_date, contact_no, email, address) " &
                          "VALUES (@first, @last, @pos, @dept, @salary, @hire, @contact, @email, @address)"
                Else
                    sql = "UPDATE employees SET first_name=@first, last_name=@last, position=@pos, department=@dept, salary=@salary, hire_date=@hire, contact_no=@contact, email=@email, address=@address " &
                          "WHERE employee_id=@id"
                End If

                Using cmd = New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@first", txtFirstName.Text.Trim())
                    cmd.Parameters.AddWithValue("@last", txtLastName.Text.Trim())
                    cmd.Parameters.AddWithValue("@pos", txtPosition.Text.Trim())
                    cmd.Parameters.AddWithValue("@dept", txtDepartment.Text.Trim())
                    Dim salaryVal As Decimal = 0
                    Decimal.TryParse(txtSalary.Text.Trim(), salaryVal)
                    cmd.Parameters.AddWithValue("@salary", salaryVal)
                    cmd.Parameters.AddWithValue("@hire", dtpHireDate.Value.Date)
                    cmd.Parameters.AddWithValue("@contact", txtContactNo.Text.Trim())
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim())
                    cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim())

                    If Mode = FormMode.Edit Then
                        cmd.Parameters.AddWithValue("@id", EmployeeId)
                    End If
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Saved successfully.")
            btnCancel.PerformClick() ' go back to list
        Catch ex As Exception
            MessageBox.Show("Save failed: " & ex.Message)
        End Try
    End Sub

    Private Function ValidateForm() As Boolean
        If String.IsNullOrWhiteSpace(txtFirstName.Text) OrElse String.IsNullOrWhiteSpace(txtLastName.Text) Then
            MessageBox.Show("First and last name are required.")
            Return False
        End If
        ' Optionally validate email, salary numeric, etc.
        Return True
    End Function
End Class
