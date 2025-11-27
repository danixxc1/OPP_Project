<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UcInheritance_Example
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
        speakBtn = New Button()
        resultDisplay = New Label()
        dogName = New TextBox()
        dogNameLbl = New Label()
        titleLbl3 = New Label()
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
        TabControl1.TabIndex = 1
        ' 
        ' interfacePage
        ' 
        interfacePage.Controls.Add(speakBtn)
        interfacePage.Controls.Add(resultDisplay)
        interfacePage.Controls.Add(dogName)
        interfacePage.Controls.Add(dogNameLbl)
        interfacePage.Controls.Add(titleLbl3)
        interfacePage.Location = New Point(4, 24)
        interfacePage.Name = "interfacePage"
        interfacePage.Padding = New Padding(3)
        interfacePage.Size = New Size(358, 300)
        interfacePage.TabIndex = 0
        interfacePage.Text = "Interface"
        interfacePage.UseVisualStyleBackColor = True
        ' 
        ' speakBtn
        ' 
        speakBtn.AutoSize = True
        speakBtn.FlatStyle = FlatStyle.Flat
        speakBtn.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        speakBtn.Location = New Point(137, 149)
        speakBtn.Name = "speakBtn"
        speakBtn.Size = New Size(75, 33)
        speakBtn.TabIndex = 6
        speakBtn.Text = "Speak"
        speakBtn.UseVisualStyleBackColor = True
        ' 
        ' resultDisplay
        ' 
        resultDisplay.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        resultDisplay.Location = New Point(-4, 212)
        resultDisplay.Name = "resultDisplay"
        resultDisplay.Size = New Size(366, 23)
        resultDisplay.TabIndex = 5
        resultDisplay.Text = "Result will display here."
        resultDisplay.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' dogName
        ' 
        dogName.BorderStyle = BorderStyle.FixedSingle
        dogName.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        dogName.Location = New Point(183, 94)
        dogName.Name = "dogName"
        dogName.Size = New Size(113, 29)
        dogName.TabIndex = 3
        ' 
        ' dogNameLbl
        ' 
        dogNameLbl.AutoSize = True
        dogNameLbl.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        dogNameLbl.Location = New Point(43, 96)
        dogNameLbl.Name = "dogNameLbl"
        dogNameLbl.Size = New Size(134, 21)
        dogNameLbl.TabIndex = 1
        dogNameLbl.Text = "Enter Dog Name:"
        ' 
        ' titleLbl3
        ' 
        titleLbl3.AutoSize = True
        titleLbl3.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        titleLbl3.Location = New Point(105, 36)
        titleLbl3.Name = "titleLbl3"
        titleLbl3.Size = New Size(124, 30)
        titleLbl3.TabIndex = 0
        titleLbl3.Text = "Inheritance"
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
        PictureBox1.Image = My.Resources.Resources.Inheritance
        PictureBox1.Location = New Point(3, 6)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(349, 288)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' UcInheritance_Example
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(TabControl1)
        Name = "UcInheritance_Example"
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
    Friend WithEvents speakBtn As Button
    Friend WithEvents resultDisplay As Label
    Friend WithEvents dogName As TextBox
    Friend WithEvents dogNameLbl As Label
    Friend WithEvents titleLbl3 As Label
    Friend WithEvents codePage As TabPage
    Friend WithEvents PictureBox1 As PictureBox

End Class
