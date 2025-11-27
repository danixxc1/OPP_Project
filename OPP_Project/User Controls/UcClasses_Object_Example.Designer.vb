<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UcClasses_Object_Example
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
        enterBtn = New Button()
        resultDisplay = New Label()
        carColor = New TextBox()
        carBrand = New TextBox()
        colorLbl = New Label()
        brandLbl = New Label()
        titleLbl1 = New Label()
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
        TabControl1.Size = New Size(366, 328)
        TabControl1.TabIndex = 0
        ' 
        ' interfacePage
        ' 
        interfacePage.Controls.Add(enterBtn)
        interfacePage.Controls.Add(resultDisplay)
        interfacePage.Controls.Add(carColor)
        interfacePage.Controls.Add(carBrand)
        interfacePage.Controls.Add(colorLbl)
        interfacePage.Controls.Add(brandLbl)
        interfacePage.Controls.Add(titleLbl1)
        interfacePage.Location = New Point(4, 24)
        interfacePage.Name = "interfacePage"
        interfacePage.Padding = New Padding(3)
        interfacePage.Size = New Size(358, 300)
        interfacePage.TabIndex = 0
        interfacePage.Text = "Interface"
        interfacePage.UseVisualStyleBackColor = True
        ' 
        ' enterBtn
        ' 
        enterBtn.AutoSize = True
        enterBtn.FlatStyle = FlatStyle.Flat
        enterBtn.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        enterBtn.Location = New Point(135, 193)
        enterBtn.Name = "enterBtn"
        enterBtn.Size = New Size(75, 33)
        enterBtn.TabIndex = 6
        enterBtn.Text = "Enter"
        enterBtn.UseVisualStyleBackColor = True
        ' 
        ' resultDisplay
        ' 
        resultDisplay.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        resultDisplay.Location = New Point(-4, 245)
        resultDisplay.Name = "resultDisplay"
        resultDisplay.Size = New Size(366, 23)
        resultDisplay.TabIndex = 5
        resultDisplay.Text = "Result will display here."
        resultDisplay.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' carColor
        ' 
        carColor.BorderStyle = BorderStyle.FixedSingle
        carColor.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        carColor.Location = New Point(184, 142)
        carColor.Name = "carColor"
        carColor.Size = New Size(113, 29)
        carColor.TabIndex = 4
        ' 
        ' carBrand
        ' 
        carBrand.BorderStyle = BorderStyle.FixedSingle
        carBrand.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        carBrand.Location = New Point(184, 90)
        carBrand.Name = "carBrand"
        carBrand.Size = New Size(113, 29)
        carBrand.TabIndex = 3
        ' 
        ' colorLbl
        ' 
        colorLbl.AutoSize = True
        colorLbl.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        colorLbl.Location = New Point(53, 144)
        colorLbl.Name = "colorLbl"
        colorLbl.Size = New Size(125, 21)
        colorLbl.TabIndex = 2
        colorLbl.Text = "Enter Car Color:"
        ' 
        ' brandLbl
        ' 
        brandLbl.AutoSize = True
        brandLbl.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        brandLbl.Location = New Point(51, 93)
        brandLbl.Name = "brandLbl"
        brandLbl.Size = New Size(127, 21)
        brandLbl.TabIndex = 1
        brandLbl.Text = "Enter Car Brand:"
        ' 
        ' titleLbl1
        ' 
        titleLbl1.AutoSize = True
        titleLbl1.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        titleLbl1.Location = New Point(75, 29)
        titleLbl1.Name = "titleLbl1"
        titleLbl1.Size = New Size(194, 30)
        titleLbl1.TabIndex = 0
        titleLbl1.Text = "Classes and Object"
        ' 
        ' codePage
        ' 
        codePage.Controls.Add(PictureBox1)
        codePage.Location = New Point(4, 24)
        codePage.Name = "codePage"
        codePage.Padding = New Padding(3)
        codePage.Size = New Size(358, 300)
        codePage.TabIndex = 1
        codePage.Text = "Show Code"
        codePage.UseVisualStyleBackColor = True
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = My.Resources.Resources.Classes_Object
        PictureBox1.Location = New Point(3, 6)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(349, 288)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' UcClasses_Object_Example
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(TabControl1)
        Name = "UcClasses_Object_Example"
        Size = New Size(366, 328)
        TabControl1.ResumeLayout(False)
        interfacePage.ResumeLayout(False)
        interfacePage.PerformLayout()
        codePage.ResumeLayout(False)
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents interfacePage As TabPage
    Friend WithEvents titleLbl1 As Label
    Friend WithEvents codePage As TabPage
    Friend WithEvents carColor As TextBox
    Friend WithEvents carBrand As TextBox
    Friend WithEvents colorLbl As Label
    Friend WithEvents brandLbl As Label
    Friend WithEvents resultDisplay As Label
    Friend WithEvents enterBtn As Button
    Friend WithEvents PictureBox1 As PictureBox

End Class
