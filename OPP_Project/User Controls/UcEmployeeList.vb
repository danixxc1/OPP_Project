Imports MySql.Data.MySqlClient
Imports System.IO
Imports System.Drawing.Printing

Public Class UcEmployeeList
    Private printDoc As PrintDocument
    Private printBitmap As Bitmap
    Private printPositionY As Integer

    Private Sub UcEmployeeList_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadEmployees()
        ' no dynamic AddHandler needed; handlers declared with Handles
    End Sub

    Public Sub LoadEmployees(Optional keyword As String = "")
        dgvEmployees.Rows.Clear()
        Try
            Using conn = DBModule.GetConnection()
                conn.Open()
                Dim sql = "SELECT employee_id, first_name, last_name, position, department, salary, hire_date, contact_no, email FROM employees"
                If Not String.IsNullOrWhiteSpace(keyword) Then
                    sql &= " WHERE CONCAT(first_name, ' ', last_name) LIKE @kw OR position LIKE @kw OR department LIKE @kw"
                End If
                sql &= " ORDER BY employee_id DESC"
                Using cmd = New MySqlCommand(sql, conn)
                    If Not String.IsNullOrWhiteSpace(keyword) Then
                        cmd.Parameters.AddWithValue("@kw", "%" & keyword & "%")
                    End If
                    Using rdr = cmd.ExecuteReader()
                        While rdr.Read()
                            dgvEmployees.Rows.Add(
                                rdr("employee_id"),
                                rdr("first_name"),
                                rdr("last_name"),
                                rdr("position"),
                                rdr("department"),
                                Convert.ToDecimal(rdr("salary")).ToString("F2"),
                                If(rdr("hire_date") IsNot DBNull.Value, Convert.ToDateTime(rdr("hire_date")).ToString("yyyy-MM-dd"), ""),
                                rdr("contact_no"),
                                rdr("email")
                            )
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Failed to load employees: " & ex.Message)
        End Try
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadEmployees(txtSearch.Text.Trim())
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim mainForm = TryCast(GetAncestorForm(), ERMMain)
        If mainForm IsNot Nothing Then
            mainForm.pnlMainHost.Controls.Clear()
            Dim uc As New UcEmployeeForm()
            uc.Mode = UcEmployeeForm.FormMode.Add
            uc.Dock = DockStyle.Fill
            mainForm.pnlMainHost.Controls.Add(uc)
        End If
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If dgvEmployees.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a record to edit.")
            Return
        End If
        Dim id = Convert.ToInt32(dgvEmployees.SelectedRows(0).Cells("employee_id_col").Value)
        Dim mainForm = TryCast(GetAncestorForm(), ERMMain)
        mainForm.pnlMainHost.Controls.Clear()
        Dim uc As New UcEmployeeForm()
        uc.Mode = UcEmployeeForm.FormMode.Edit
        uc.EmployeeId = id
        uc.Dock = DockStyle.Fill
        mainForm.pnlMainHost.Controls.Add(uc)
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If dgvEmployees.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a record to delete.")
            Return
        End If
        Dim id = Convert.ToInt32(dgvEmployees.SelectedRows(0).Cells("employee_id_col").Value)
        If MessageBox.Show("Delete selected employee?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                Using conn = DBModule.GetConnection()
                    conn.Open()
                    Dim sql = "DELETE FROM employees WHERE employee_id = @id"
                    Using cmd = New MySqlCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@id", id)
                        cmd.ExecuteNonQuery()
                    End Using
                End Using
                MessageBox.Show("Deleted.")
                LoadEmployees()
            Catch ex As Exception
                MessageBox.Show("Delete failed: " & ex.Message)
            End Try
        End If
    End Sub

    ' --- Export to CSV -------------------------------------------------
    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        If dgvEmployees.Rows.Count = 0 Then
            MessageBox.Show("No data to export.")
            Return
        End If

        Using sfd As New SaveFileDialog()
            sfd.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*"
            sfd.FileName = "employees.csv"
            If sfd.ShowDialog() = DialogResult.OK Then
                Try
                    Using sw As New StreamWriter(sfd.FileName, False, System.Text.Encoding.UTF8)
                        ' write header
                        Dim headers As New List(Of String)()
                        For Each col As DataGridViewColumn In dgvEmployees.Columns
                            Dim hdr = col.HeaderText.Replace("""", """""")
                            headers.Add("""" & hdr & """")
                        Next
                        sw.WriteLine(String.Join(",", headers))

                        ' write rows
                        For Each row As DataGridViewRow In dgvEmployees.Rows
                            Dim cells As New List(Of String)()
                            For Each cell As DataGridViewCell In row.Cells
                                Dim val = If(cell.Value IsNot Nothing, cell.Value.ToString(), "")
                                val = val.Replace("""", """""")
                                cells.Add("""" & val & """")
                            Next
                            sw.WriteLine(String.Join(",", cells))
                        Next
                    End Using
                    MessageBox.Show("Exported successfully.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Catch ex As Exception
                    MessageBox.Show("Export failed: " & ex.Message, "Export", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End Using
    End Sub

    ' --- Print DataGridView -------------------------------------------
    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        If dgvEmployees.Rows.Count = 0 Then
            MessageBox.Show("No data to print.")
            Return
        End If

        ' create a bitmap that contains entire grid (header + all rows)
        Dim originalHeight = dgvEmployees.Height
        Dim originalWidth = dgvEmployees.Width

        ' calculate total required height
        Dim totalHeight As Integer = dgvEmployees.ColumnHeadersHeight
        For Each row As DataGridViewRow In dgvEmployees.Rows
            totalHeight += row.Height
        Next

        Try
            ' temporarily resize to full height to render all rows
            dgvEmployees.Height = Math.Max(totalHeight, dgvEmployees.Height)
            printBitmap = New Bitmap(dgvEmployees.Width, totalHeight)
            dgvEmployees.DrawToBitmap(printBitmap, New Rectangle(0, 0, printBitmap.Width, printBitmap.Height))
        Finally
            ' restore size
            dgvEmployees.Height = originalHeight
            dgvEmployees.Width = originalWidth
        End Try

        printDoc = New PrintDocument()
        AddHandler printDoc.PrintPage, AddressOf PrintDoc_PrintPage
        printPositionY = 0

        Using pd As New PrintDialog()
            pd.Document = printDoc
            If pd.ShowDialog() = DialogResult.OK Then
                Try
                    printDoc.Print()
                Catch ex As Exception
                    MessageBox.Show("Print failed: " & ex.Message)
                End Try
            End If
        End Using
    End Sub

    Private Sub PrintDoc_PrintPage(sender As Object, e As PrintPageEventArgs)
        If printBitmap Is Nothing Then Return

        ' scale to fit printable width
        Dim marginBounds = e.MarginBounds
        Dim scale As Single = marginBounds.Width / CSng(printBitmap.Width)
        If scale > 1 Then scale = 1 ' do not upscale

        Dim srcHeight As Integer = CInt(marginBounds.Height / scale)
        If printPositionY + srcHeight > printBitmap.Height Then
            srcHeight = printBitmap.Height - printPositionY
        End If

        Dim srcRect As New Rectangle(0, printPositionY, printBitmap.Width, srcHeight)
        Dim destRect As New Rectangle(marginBounds.Left, marginBounds.Top, CInt(srcRect.Width * scale), CInt(srcRect.Height * scale))

        e.Graphics.DrawImage(printBitmap, destRect, srcRect, GraphicsUnit.Pixel)

        printPositionY += srcHeight
        e.HasMorePages = (printPositionY < printBitmap.Height)
    End Sub

    ' Utility: find the top-level form
    Private Function GetAncestorForm() As Form
        Dim c As Control = Me
        While c IsNot Nothing AndAlso Not TypeOf c Is Form
            c = c.Parent
        End While
        Return TryCast(c, Form)
    End Function
End Class
