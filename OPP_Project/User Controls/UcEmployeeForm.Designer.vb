<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UcEmployeeForm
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
        txtFirstName = New TextBox()
        lblFirstName = New Label()
        lblLastName = New Label()
        txtLastName = New TextBox()
        Label2 = New Label()
        lblPosition = New Label()
        txtPosition = New TextBox()
        lblDepartment = New Label()
        txtDepartment = New TextBox()
        lblSalary = New Label()
        txtSalary = New TextBox()
        Label6 = New Label()
        lblEmail = New Label()
        txtEmail = New TextBox()
        lblContact = New Label()
        txtContactNo = New TextBox()
        lblAddress = New Label()
        txtAddress = New TextBox()
        btnSave = New Button()
        btnCancel = New Button()
        dtpHireDate = New DateTimePicker()
        SuspendLayout()
        ' 
        ' txtFirstName
        ' 
        txtFirstName.Location = New Point(152, 96)
        txtFirstName.Name = "txtFirstName"
        txtFirstName.Size = New Size(220, 23)
        txtFirstName.TabIndex = 0
        ' 
        ' lblFirstName
        ' 
        lblFirstName.AutoSize = True
        lblFirstName.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblFirstName.Location = New Point(72, 99)
        lblFirstName.Name = "lblFirstName"
        lblFirstName.Size = New Size(74, 17)
        lblFirstName.TabIndex = 1
        lblFirstName.Text = "First Name:"
        ' 
        ' lblLastName
        ' 
        lblLastName.AutoSize = True
        lblLastName.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblLastName.Location = New Point(398, 99)
        lblLastName.Name = "lblLastName"
        lblLastName.Size = New Size(73, 17)
        lblLastName.TabIndex = 3
        lblLastName.Text = "Last Name:"
        ' 
        ' txtLastName
        ' 
        txtLastName.Location = New Point(478, 96)
        txtLastName.Name = "txtLastName"
        txtLastName.Size = New Size(220, 23)
        txtLastName.TabIndex = 2
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(290, 31)
        Label2.Name = "Label2"
        Label2.Size = New Size(150, 25)
        Label2.TabIndex = 4
        Label2.Text = "Employee Form"
        ' 
        ' lblPosition
        ' 
        lblPosition.AutoSize = True
        lblPosition.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblPosition.Location = New Point(72, 150)
        lblPosition.Name = "lblPosition"
        lblPosition.Size = New Size(57, 17)
        lblPosition.TabIndex = 6
        lblPosition.Text = "Position:"
        ' 
        ' txtPosition
        ' 
        txtPosition.Location = New Point(152, 147)
        txtPosition.Name = "txtPosition"
        txtPosition.Size = New Size(220, 23)
        txtPosition.TabIndex = 5
        ' 
        ' lblDepartment
        ' 
        lblDepartment.AutoSize = True
        lblDepartment.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblDepartment.Location = New Point(398, 153)
        lblDepartment.Name = "lblDepartment"
        lblDepartment.Size = New Size(80, 17)
        lblDepartment.TabIndex = 8
        lblDepartment.Text = "Department:"
        ' 
        ' txtDepartment
        ' 
        txtDepartment.Location = New Point(478, 150)
        txtDepartment.Name = "txtDepartment"
        txtDepartment.Size = New Size(220, 23)
        txtDepartment.TabIndex = 7
        ' 
        ' lblSalary
        ' 
        lblSalary.AutoSize = True
        lblSalary.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblSalary.Location = New Point(72, 205)
        lblSalary.Name = "lblSalary"
        lblSalary.Size = New Size(46, 17)
        lblSalary.TabIndex = 10
        lblSalary.Text = "Salary:"
        ' 
        ' txtSalary
        ' 
        txtSalary.Location = New Point(152, 202)
        txtSalary.Name = "txtSalary"
        txtSalary.Size = New Size(220, 23)
        txtSalary.TabIndex = 9
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(398, 206)
        Label6.Name = "Label6"
        Label6.Size = New Size(66, 17)
        Label6.TabIndex = 12
        Label6.Text = "Hire Date:"
        ' 
        ' lblEmail
        ' 
        lblEmail.AutoSize = True
        lblEmail.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblEmail.Location = New Point(398, 266)
        lblEmail.Name = "lblEmail"
        lblEmail.Size = New Size(42, 17)
        lblEmail.TabIndex = 16
        lblEmail.Text = "Email:"
        ' 
        ' txtEmail
        ' 
        txtEmail.Location = New Point(478, 263)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(220, 23)
        txtEmail.TabIndex = 15
        ' 
        ' lblContact
        ' 
        lblContact.AutoSize = True
        lblContact.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblContact.Location = New Point(72, 265)
        lblContact.Name = "lblContact"
        lblContact.Size = New Size(55, 17)
        lblContact.TabIndex = 14
        lblContact.Text = "Contact:"
        ' 
        ' txtContactNo
        ' 
        txtContactNo.Location = New Point(152, 262)
        txtContactNo.Name = "txtContactNo"
        txtContactNo.Size = New Size(220, 23)
        txtContactNo.TabIndex = 13
        ' 
        ' lblAddress
        ' 
        lblAddress.AutoSize = True
        lblAddress.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblAddress.Location = New Point(74, 321)
        lblAddress.Name = "lblAddress"
        lblAddress.Size = New Size(59, 17)
        lblAddress.TabIndex = 17
        lblAddress.Text = "Address:"
        ' 
        ' txtAddress
        ' 
        txtAddress.Location = New Point(152, 321)
        txtAddress.Multiline = True
        txtAddress.Name = "txtAddress"
        txtAddress.Size = New Size(546, 103)
        txtAddress.TabIndex = 18
        ' 
        ' btnSave
        ' 
        btnSave.Location = New Point(252, 453)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(120, 36)
        btnSave.TabIndex = 19
        btnSave.Text = "Save"
        btnSave.UseVisualStyleBackColor = True
        ' 
        ' btnCancel
        ' 
        btnCancel.Location = New Point(398, 453)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(120, 36)
        btnCancel.TabIndex = 20
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = True
        ' 
        ' dtpHireDate
        ' 
        dtpHireDate.Location = New Point(478, 206)
        dtpHireDate.Name = "dtpHireDate"
        dtpHireDate.Size = New Size(220, 23)
        dtpHireDate.TabIndex = 21
        ' 
        ' UcEmployeeForm
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(dtpHireDate)
        Controls.Add(btnCancel)
        Controls.Add(btnSave)
        Controls.Add(txtAddress)
        Controls.Add(lblAddress)
        Controls.Add(lblEmail)
        Controls.Add(txtEmail)
        Controls.Add(lblContact)
        Controls.Add(txtContactNo)
        Controls.Add(Label6)
        Controls.Add(lblSalary)
        Controls.Add(txtSalary)
        Controls.Add(lblDepartment)
        Controls.Add(txtDepartment)
        Controls.Add(lblPosition)
        Controls.Add(txtPosition)
        Controls.Add(Label2)
        Controls.Add(lblLastName)
        Controls.Add(txtLastName)
        Controls.Add(lblFirstName)
        Controls.Add(txtFirstName)
        Name = "UcEmployeeForm"
        Size = New Size(760, 520)
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents lblFirstName As Label
    Friend WithEvents lblLastName As Label
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents lblPosition As Label
    Friend WithEvents txtPosition As TextBox
    Friend WithEvents lblDepartment As Label
    Friend WithEvents txtDepartment As TextBox
    Friend WithEvents lblSalary As Label
    Friend WithEvents txtSalary As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents lblEmail As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents lblContact As Label
    Friend WithEvents txtContactNo As TextBox
    Friend WithEvents lblAddress As Label
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents btnSave As Button
    Friend WithEvents btnCancel As Button
    Friend WithEvents dtpHireDate As DateTimePicker

End Class
