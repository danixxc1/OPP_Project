<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UcPolymorphism_Example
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
        soundDisplay = New Label()
        animalPick = New TextBox()
        animalLbl = New Label()
        titleLbl4 = New Label()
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
        TabControl1.TabIndex = 1
        ' 
        ' interfacePage
        ' 
        interfacePage.Controls.Add(speakBtn)
        interfacePage.Controls.Add(soundDisplay)
        interfacePage.Controls.Add(animalPick)
        interfacePage.Controls.Add(animalLbl)
        interfacePage.Controls.Add(titleLbl4)
        interfacePage.Location = New Point(4, 24)
        interfacePage.Name = "interfacePage"
        interfacePage.Padding = New Padding(3)
        interfacePage.Size = New Size(419, 386)
        interfacePage.TabIndex = 0
        interfacePage.Text = "Interface"
        interfacePage.UseVisualStyleBackColor = True
        ' 
        ' speakBtn
        ' 
        speakBtn.AutoSize = True
        speakBtn.FlatStyle = FlatStyle.Flat
        speakBtn.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        speakBtn.Location = New Point(167, 207)
        speakBtn.Name = "speakBtn"
        speakBtn.Size = New Size(75, 33)
        speakBtn.TabIndex = 16
        speakBtn.Text = "Speak"
        speakBtn.UseVisualStyleBackColor = True
        ' 
        ' soundDisplay
        ' 
        soundDisplay.BackColor = SystemColors.Window
        soundDisplay.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        soundDisplay.Location = New Point(26, 270)
        soundDisplay.Name = "soundDisplay"
        soundDisplay.Size = New Size(366, 23)
        soundDisplay.TabIndex = 15
        soundDisplay.Text = "Result will display here."
        soundDisplay.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' animalPick
        ' 
        animalPick.BorderStyle = BorderStyle.FixedSingle
        animalPick.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        animalPick.Location = New Point(213, 152)
        animalPick.Name = "animalPick"
        animalPick.Size = New Size(113, 29)
        animalPick.TabIndex = 14
        ' 
        ' animalLbl
        ' 
        animalLbl.AutoSize = True
        animalLbl.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        animalLbl.Location = New Point(87, 154)
        animalLbl.Name = "animalLbl"
        animalLbl.Size = New Size(93, 21)
        animalLbl.TabIndex = 13
        animalLbl.Text = "Dog or Cat:"
        ' 
        ' titleLbl4
        ' 
        titleLbl4.AutoSize = True
        titleLbl4.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        titleLbl4.Location = New Point(135, 94)
        titleLbl4.Name = "titleLbl4"
        titleLbl4.Size = New Size(155, 30)
        titleLbl4.TabIndex = 12
        titleLbl4.Text = "Polymorphism"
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
        PictureBox1.Image = My.Resources.Resources.Polymorphism
        PictureBox1.Location = New Point(6, 6)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(407, 374)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' UcPolymorphism_Example
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(TabControl1)
        Name = "UcPolymorphism_Example"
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
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents speakBtn As Button
    Friend WithEvents soundDisplay As Label
    Friend WithEvents animalPick As TextBox
    Friend WithEvents animalLbl As Label
    Friend WithEvents titleLbl4 As Label

End Class
