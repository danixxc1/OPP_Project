<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UcEncapsulation_Example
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
        interfacePage = New TabPage()
        showBtn = New Button()
        fullName = New Label()
        lName = New TextBox()
        fName = New TextBox()
        lNameLbl = New Label()
        fNameLbl = New Label()
        titleLbl2 = New Label()
        codePage = New TabPage()
        PictureBox1 = New PictureBox()
        TabControl1.SuspendLayout()
        interfacePage.SuspendLayout()
        codePage.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' TabControl1
        ' 
        TabControl1.Controls.Add(interfacePage)
        TabControl1.Controls.Add(codePage)
        TabControl1.Dock = DockStyle.Fill
        TabControl1.Location = New Point(0, 0)
        TabControl1.Name = "TabControl1"
        TabControl1.SelectedIndex = 0
        TabControl1.Size = New Size(427, 414)
        TabControl1.TabIndex = 0
        ' 
        ' interfacePage
        ' 
        interfacePage.Controls.Add(showBtn)
        interfacePage.Controls.Add(fullName)
        interfacePage.Controls.Add(lName)
        interfacePage.Controls.Add(fName)
        interfacePage.Controls.Add(lNameLbl)
        interfacePage.Controls.Add(fNameLbl)
        interfacePage.Controls.Add(titleLbl2)
        interfacePage.Location = New Point(4, 24)
        interfacePage.Name = "interfacePage"
        interfacePage.Padding = New Padding(3)
        interfacePage.Size = New Size(419, 386)
        interfacePage.TabIndex = 0
        interfacePage.Text = "Interface"
        interfacePage.UseVisualStyleBackColor = True
        ' 
        ' showBtn
        ' 
        showBtn.AutoSize = True
        showBtn.FlatStyle = FlatStyle.Flat
        showBtn.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        showBtn.Location = New Point(135, 218)
        showBtn.Name = "showBtn"
        showBtn.Size = New Size(136, 33)
        showBtn.TabIndex = 13
        showBtn.Text = "Show Full Name"
        showBtn.UseVisualStyleBackColor = True
        ' 
        ' fullName
        ' 
        fullName.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        fullName.Location = New Point(5, 287)
        fullName.Name = "fullName"
        fullName.Size = New Size(413, 23)
        fullName.TabIndex = 12
        fullName.Text = "Result will display here."
        fullName.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lName
        ' 
        lName.BorderStyle = BorderStyle.FixedSingle
        lName.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lName.Location = New Point(217, 167)
        lName.Name = "lName"
        lName.Size = New Size(113, 29)
        lName.TabIndex = 11
        ' 
        ' fName
        ' 
        fName.BorderStyle = BorderStyle.FixedSingle
        fName.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        fName.Location = New Point(217, 115)
        fName.Name = "fName"
        fName.Size = New Size(113, 29)
        fName.TabIndex = 10
        ' 
        ' lNameLbl
        ' 
        lNameLbl.AutoSize = True
        lNameLbl.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lNameLbl.Location = New Point(99, 170)
        lNameLbl.Name = "lNameLbl"
        lNameLbl.Size = New Size(90, 21)
        lNameLbl.TabIndex = 9
        lNameLbl.Text = "Last Name:"
        ' 
        ' fNameLbl
        ' 
        fNameLbl.AutoSize = True
        fNameLbl.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        fNameLbl.Location = New Point(97, 118)
        fNameLbl.Name = "fNameLbl"
        fNameLbl.Size = New Size(92, 21)
        fNameLbl.TabIndex = 8
        fNameLbl.Text = "First Name:"
        ' 
        ' titleLbl2
        ' 
        titleLbl2.AutoSize = True
        titleLbl2.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        titleLbl2.Location = New Point(134, 57)
        titleLbl2.Name = "titleLbl2"
        titleLbl2.Size = New Size(150, 30)
        titleLbl2.TabIndex = 7
        titleLbl2.Text = "Encapsulation"
        ' 
        ' codePage
        ' 
        codePage.Controls.Add(PictureBox1)
        codePage.Location = New Point(4, 24)
        codePage.Name = "codePage"
        codePage.Padding = New Padding(3)
        codePage.Size = New Size(419, 386)
        codePage.TabIndex = 1
        codePage.Text = "Show Code"
        codePage.UseVisualStyleBackColor = True
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = My.Resources.Resources.Encapsulation
        PictureBox1.Location = New Point(6, 6)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(407, 374)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' UcEncapsulation_Example
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(TabControl1)
        Name = "UcEncapsulation_Example"
        Size = New Size(427, 414)
        TabControl1.ResumeLayout(False)
        interfacePage.ResumeLayout(False)
        interfacePage.PerformLayout()
        codePage.ResumeLayout(False)
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents interfacePage As TabPage
    Friend WithEvents codePage As TabPage
    Friend WithEvents titleLbl2 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents showBtn As Button
    Friend WithEvents fullName As Label
    Friend WithEvents lName As TextBox
    Friend WithEvents fName As TextBox
    Friend WithEvents lNameLbl As Label
    Friend WithEvents fNameLbl As Label

End Class
