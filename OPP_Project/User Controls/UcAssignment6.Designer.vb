<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UcAssignment6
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
        TabControl1 = New TabControl()
        TabPage1 = New TabPage()
        result = New Label()
        submitBtn = New Button()
        lName = New TextBox()
        fName = New TextBox()
        lNameLbl = New Label()
        fNameLbl = New Label()
        TabPage2 = New TabPage()
        result1 = New Label()
        submitBtn1 = New Button()
        lName1 = New TextBox()
        fName1 = New TextBox()
        lNameLbl1 = New Label()
        fNameLbl1 = New Label()
        TabControl1.SuspendLayout()
        TabPage1.SuspendLayout()
        TabPage2.SuspendLayout()
        SuspendLayout()
        ' 
        ' TabControl1
        ' 
        TabControl1.Controls.Add(TabPage1)
        TabControl1.Controls.Add(TabPage2)
        TabControl1.Dock = DockStyle.Fill
        TabControl1.Location = New Point(0, 0)
        TabControl1.Name = "TabControl1"
        TabControl1.SelectedIndex = 0
        TabControl1.Size = New Size(366, 232)
        TabControl1.TabIndex = 6
        ' 
        ' TabPage1
        ' 
        TabPage1.Controls.Add(result)
        TabPage1.Controls.Add(submitBtn)
        TabPage1.Controls.Add(lName)
        TabPage1.Controls.Add(fName)
        TabPage1.Controls.Add(lNameLbl)
        TabPage1.Controls.Add(fNameLbl)
        TabPage1.Location = New Point(4, 24)
        TabPage1.Name = "TabPage1"
        TabPage1.Padding = New Padding(3)
        TabPage1.Size = New Size(358, 204)
        TabPage1.TabIndex = 0
        TabPage1.Text = "Using Variables"
        TabPage1.UseVisualStyleBackColor = True
        ' 
        ' result
        ' 
        result.AutoSize = True
        result.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        result.Location = New Point(69, 145)
        result.Name = "result"
        result.Size = New Size(90, 21)
        result.TabIndex = 11
        result.Text = "Full Name: "
        ' 
        ' submitBtn
        ' 
        submitBtn.BackColor = SystemColors.Window
        submitBtn.FlatStyle = FlatStyle.Flat
        submitBtn.Location = New Point(69, 109)
        submitBtn.Name = "submitBtn"
        submitBtn.Size = New Size(213, 23)
        submitBtn.TabIndex = 10
        submitBtn.Text = "Submit"
        submitBtn.UseVisualStyleBackColor = False
        ' 
        ' lName
        ' 
        lName.BorderStyle = BorderStyle.FixedSingle
        lName.Location = New Point(182, 71)
        lName.Name = "lName"
        lName.Size = New Size(100, 23)
        lName.TabIndex = 9
        ' 
        ' fName
        ' 
        fName.BorderStyle = BorderStyle.FixedSingle
        fName.Location = New Point(182, 34)
        fName.Name = "fName"
        fName.Size = New Size(100, 23)
        fName.TabIndex = 8
        ' 
        ' lNameLbl
        ' 
        lNameLbl.AutoSize = True
        lNameLbl.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        lNameLbl.Location = New Point(69, 73)
        lNameLbl.Name = "lNameLbl"
        lNameLbl.Size = New Size(90, 21)
        lNameLbl.TabIndex = 7
        lNameLbl.Text = "Last Name:"
        ' 
        ' fNameLbl
        ' 
        fNameLbl.AutoSize = True
        fNameLbl.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        fNameLbl.Location = New Point(69, 36)
        fNameLbl.Name = "fNameLbl"
        fNameLbl.Size = New Size(92, 21)
        fNameLbl.TabIndex = 6
        fNameLbl.Text = "First Name:"
        ' 
        ' TabPage2
        ' 
        TabPage2.Controls.Add(result1)
        TabPage2.Controls.Add(submitBtn1)
        TabPage2.Controls.Add(lName1)
        TabPage2.Controls.Add(fName1)
        TabPage2.Controls.Add(lNameLbl1)
        TabPage2.Controls.Add(fNameLbl1)
        TabPage2.Location = New Point(4, 24)
        TabPage2.Name = "TabPage2"
        TabPage2.Padding = New Padding(3)
        TabPage2.Size = New Size(358, 204)
        TabPage2.TabIndex = 1
        TabPage2.Text = "Without Using Variables"
        TabPage2.UseVisualStyleBackColor = True
        ' 
        ' result1
        ' 
        result1.AutoSize = True
        result1.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        result1.Location = New Point(73, 147)
        result1.Name = "result1"
        result1.Size = New Size(90, 21)
        result1.TabIndex = 17
        result1.Text = "Full Name: "
        ' 
        ' submitBtn1
        ' 
        submitBtn1.BackColor = SystemColors.Window
        submitBtn1.FlatStyle = FlatStyle.Flat
        submitBtn1.Location = New Point(73, 111)
        submitBtn1.Name = "submitBtn1"
        submitBtn1.Size = New Size(213, 23)
        submitBtn1.TabIndex = 16
        submitBtn1.Text = "Submit"
        submitBtn1.UseVisualStyleBackColor = False
        ' 
        ' lName1
        ' 
        lName1.BorderStyle = BorderStyle.FixedSingle
        lName1.Location = New Point(186, 73)
        lName1.Name = "lName1"
        lName1.Size = New Size(100, 23)
        lName1.TabIndex = 15
        ' 
        ' fName1
        ' 
        fName1.BorderStyle = BorderStyle.FixedSingle
        fName1.Location = New Point(186, 36)
        fName1.Name = "fName1"
        fName1.Size = New Size(100, 23)
        fName1.TabIndex = 14
        ' 
        ' lNameLbl1
        ' 
        lNameLbl1.AutoSize = True
        lNameLbl1.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        lNameLbl1.Location = New Point(73, 75)
        lNameLbl1.Name = "lNameLbl1"
        lNameLbl1.Size = New Size(90, 21)
        lNameLbl1.TabIndex = 13
        lNameLbl1.Text = "Last Name:"
        ' 
        ' fNameLbl1
        ' 
        fNameLbl1.AutoSize = True
        fNameLbl1.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        fNameLbl1.Location = New Point(73, 38)
        fNameLbl1.Name = "fNameLbl1"
        fNameLbl1.Size = New Size(92, 21)
        fNameLbl1.TabIndex = 12
        fNameLbl1.Text = "First Name:"
        ' 
        ' UcAssignment6
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(TabControl1)
        Name = "UcAssignment6"
        Size = New Size(366, 232)
        TabControl1.ResumeLayout(False)
        TabPage1.ResumeLayout(False)
        TabPage1.PerformLayout()
        TabPage2.ResumeLayout(False)
        TabPage2.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents result As Label
    Friend WithEvents submitBtn As Button
    Friend WithEvents lName As TextBox
    Friend WithEvents fName As TextBox
    Friend WithEvents lNameLbl As Label
    Friend WithEvents fNameLbl As Label
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents result1 As Label
    Friend WithEvents submitBtn1 As Button
    Friend WithEvents lName1 As TextBox
    Friend WithEvents fName1 As TextBox
    Friend WithEvents lNameLbl1 As Label
    Friend WithEvents fNameLbl1 As Label

End Class
