<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UcEmployeeList
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        txtSearch = New TextBox()
        btnSearch = New Button()
        btnAdd = New Button()
        btnEdit = New Button()
        btnDelete = New Button()
        dgvEmployees = New DataGridView()
        employee_id_col = New DataGridViewTextBoxColumn()
        first_name_col = New DataGridViewTextBoxColumn()
        last_name_col = New DataGridViewTextBoxColumn()
        position_col = New DataGridViewTextBoxColumn()
        department_col = New DataGridViewTextBoxColumn()
        salary_col = New DataGridViewTextBoxColumn()
        hire_date_col = New DataGridViewTextBoxColumn()
        contact_no_col = New DataGridViewTextBoxColumn()
        email_col = New DataGridViewTextBoxColumn()
        btnExport = New Button()
        btnPrint = New Button()
        CType(dgvEmployees, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtSearch
        ' 
        txtSearch.Location = New Point(10, 12)
        txtSearch.Name = "txtSearch"
        txtSearch.PlaceholderText = "Search by name, position, department..."
        txtSearch.ScrollBars = ScrollBars.Both
        txtSearch.Size = New Size(360, 23)
        txtSearch.TabIndex = 0
        ' 
        ' btnSearch
        ' 
        btnSearch.Location = New Point(382, 10)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(80, 28)
        btnSearch.TabIndex = 1
        btnSearch.Text = "Search"
        btnSearch.UseVisualStyleBackColor = True
        ' 
        ' btnAdd
        ' 
        btnAdd.Location = New Point(480, 10)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(90, 28)
        btnAdd.TabIndex = 2
        btnAdd.Text = "Add"
        btnAdd.UseVisualStyleBackColor = True
        ' 
        ' btnEdit
        ' 
        btnEdit.Location = New Point(576, 10)
        btnEdit.Name = "btnEdit"
        btnEdit.Size = New Size(90, 28)
        btnEdit.TabIndex = 3
        btnEdit.Text = "Edit"
        btnEdit.UseVisualStyleBackColor = True
        ' 
        ' btnDelete
        ' 
        btnDelete.Location = New Point(676, 10)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(70, 28)
        btnDelete.TabIndex = 4
        btnDelete.Text = "Delete"
        btnDelete.UseVisualStyleBackColor = True
        ' 
        ' dgvEmployees
        ' 
        dgvEmployees.AllowUserToAddRows = False
        dgvEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvEmployees.BackgroundColor = Color.White
        dgvEmployees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvEmployees.Columns.AddRange(New DataGridViewColumn() {employee_id_col, first_name_col, last_name_col, position_col, department_col, salary_col, hire_date_col, contact_no_col, email_col})
        dgvEmployees.Location = New Point(10, 48)
        dgvEmployees.Name = "dgvEmployees"
        dgvEmployees.ReadOnly = True
        dgvEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvEmployees.Size = New Size(730, 460)
        dgvEmployees.TabIndex = 5
        ' 
        ' employee_id_col
        ' 
        employee_id_col.HeaderText = "ID"
        employee_id_col.Name = "employee_id_col"
        employee_id_col.ReadOnly = True
        ' 
        ' first_name_col
        ' 
        first_name_col.HeaderText = "First Name"
        first_name_col.Name = "first_name_col"
        first_name_col.ReadOnly = True
        ' 
        ' last_name_col
        ' 
        last_name_col.HeaderText = "Last Name"
        last_name_col.Name = "last_name_col"
        last_name_col.ReadOnly = True
        ' 
        ' position_col
        ' 
        position_col.HeaderText = "Position"
        position_col.Name = "position_col"
        position_col.ReadOnly = True
        ' 
        ' department_col
        ' 
        department_col.HeaderText = "Department"
        department_col.Name = "department_col"
        department_col.ReadOnly = True
        ' 
        ' salary_col
        ' 
        salary_col.HeaderText = "Salary"
        salary_col.Name = "salary_col"
        salary_col.ReadOnly = True
        ' 
        ' hire_date_col
        ' 
        hire_date_col.HeaderText = "Hire Date"
        hire_date_col.Name = "hire_date_col"
        hire_date_col.ReadOnly = True
        ' 
        ' contact_no_col
        ' 
        contact_no_col.HeaderText = "Contact"
        contact_no_col.Name = "contact_no_col"
        contact_no_col.ReadOnly = True
        ' 
        ' email_col
        ' 
        email_col.HeaderText = "Email"
        email_col.Name = "email_col"
        email_col.ReadOnly = True
        ' 
        ' btnExport
        ' 
        btnExport.BackColor = Color.FromArgb(CByte(41), CByte(128), CByte(185))
        btnExport.FlatStyle = FlatStyle.Flat
        btnExport.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnExport.ForeColor = Color.White
        btnExport.Location = New Point(665, 527)
        btnExport.Name = "btnExport"
        btnExport.Size = New Size(75, 30)
        btnExport.TabIndex = 7
        btnExport.Text = "Export"
        btnExport.UseVisualStyleBackColor = False
        ' 
        ' btnPrint
        ' 
        btnPrint.BackColor = Color.FromArgb(CByte(41), CByte(128), CByte(185))
        btnPrint.FlatStyle = FlatStyle.Flat
        btnPrint.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnPrint.ForeColor = Color.White
        btnPrint.Location = New Point(569, 527)
        btnPrint.Name = "btnPrint"
        btnPrint.Size = New Size(75, 30)
        btnPrint.TabIndex = 6
        btnPrint.Text = "Print"
        btnPrint.UseVisualStyleBackColor = False
        ' 
        ' UcEmployeeList
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(btnExport)
        Controls.Add(btnPrint)
        Controls.Add(dgvEmployees)
        Controls.Add(btnDelete)
        Controls.Add(btnEdit)
        Controls.Add(btnAdd)
        Controls.Add(btnSearch)
        Controls.Add(txtSearch)
        Name = "UcEmployeeList"
        Size = New Size(750, 573)
        CType(dgvEmployees, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents dgvEmployees As DataGridView
    Friend WithEvents employee_id_col As DataGridViewTextBoxColumn
    Friend WithEvents first_name_col As DataGridViewTextBoxColumn
    Friend WithEvents last_name_col As DataGridViewTextBoxColumn
    Friend WithEvents position_col As DataGridViewTextBoxColumn
    Friend WithEvents department_col As DataGridViewTextBoxColumn
    Friend WithEvents salary_col As DataGridViewTextBoxColumn
    Friend WithEvents hire_date_col As DataGridViewTextBoxColumn
    Friend WithEvents contact_no_col As DataGridViewTextBoxColumn
    Friend WithEvents email_col As DataGridViewTextBoxColumn
    Friend WithEvents btnExport As Button
    Friend WithEvents btnPrint As Button

End Class
