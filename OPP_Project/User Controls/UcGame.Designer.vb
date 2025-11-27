<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UcGame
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
        components = New ComponentModel.Container()
        TabControl1 = New TabControl()
        tabGame = New TabPage()
        btnRestart = New Button()
        lblTime = New Label()
        lblScore = New Label()
        btnTarget = New Button()
        tabCode = New TabPage()
        PictureBox1 = New PictureBox()
        gameTimer = New Timer(components)
        TabControl1.SuspendLayout()
        tabGame.SuspendLayout()
        tabCode.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' TabControl1
        ' 
        TabControl1.Controls.Add(tabGame)
        TabControl1.Controls.Add(tabCode)
        TabControl1.Dock = DockStyle.Fill
        TabControl1.Location = New Point(0, 0)
        TabControl1.Name = "TabControl1"
        TabControl1.SelectedIndex = 0
        TabControl1.Size = New Size(700, 400)
        TabControl1.TabIndex = 0
        ' 
        ' tabGame
        ' 
        tabGame.Controls.Add(btnRestart)
        tabGame.Controls.Add(lblTime)
        tabGame.Controls.Add(lblScore)
        tabGame.Controls.Add(btnTarget)
        tabGame.Location = New Point(4, 24)
        tabGame.Name = "tabGame"
        tabGame.Padding = New Padding(3)
        tabGame.Size = New Size(692, 372)
        tabGame.TabIndex = 0
        tabGame.Text = "Game"
        tabGame.UseVisualStyleBackColor = True
        ' 
        ' btnRestart
        ' 
        btnRestart.AutoSize = True
        btnRestart.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnRestart.Location = New Point(308, 270)
        btnRestart.Name = "btnRestart"
        btnRestart.Size = New Size(75, 30)
        btnRestart.TabIndex = 5
        btnRestart.Text = "Restart"
        btnRestart.UseVisualStyleBackColor = True
        ' 
        ' lblTime
        ' 
        lblTime.AutoSize = True
        lblTime.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTime.Location = New Point(348, 23)
        lblTime.Name = "lblTime"
        lblTime.Size = New Size(74, 21)
        lblTime.TabIndex = 4
        lblTime.Text = "Time: 30"
        ' 
        ' lblScore
        ' 
        lblScore.AutoSize = True
        lblScore.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblScore.Location = New Point(248, 23)
        lblScore.Name = "lblScore"
        lblScore.Size = New Size(69, 21)
        lblScore.TabIndex = 3
        lblScore.Text = "Score: 0"
        ' 
        ' btnTarget
        ' 
        btnTarget.AutoSize = True
        btnTarget.FlatStyle = FlatStyle.Flat
        btnTarget.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnTarget.Location = New Point(281, 164)
        btnTarget.Name = "btnTarget"
        btnTarget.Size = New Size(92, 33)
        btnTarget.TabIndex = 2
        btnTarget.Text = "Click Me!"
        btnTarget.UseVisualStyleBackColor = True
        ' 
        ' tabCode
        ' 
        tabCode.Controls.Add(PictureBox1)
        tabCode.Location = New Point(4, 24)
        tabCode.Name = "tabCode"
        tabCode.Padding = New Padding(3)
        tabCode.Size = New Size(692, 372)
        tabCode.TabIndex = 1
        tabCode.Text = "Code"
        tabCode.UseVisualStyleBackColor = True
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = My.Resources.Resources.GameCode1
        PictureBox1.Location = New Point(6, 6)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(680, 360)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' gameTimer
        ' 
        gameTimer.Interval = 1000
        ' 
        ' UcGame
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(TabControl1)
        Name = "UcGame"
        Size = New Size(700, 400)
        TabControl1.ResumeLayout(False)
        tabGame.ResumeLayout(False)
        tabGame.PerformLayout()
        tabCode.ResumeLayout(False)
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents tabGame As TabPage
    Friend WithEvents lblScore As Label
    Friend WithEvents btnTarget As Button
    Friend WithEvents tabCode As TabPage
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents lblTime As Label
    Friend WithEvents gameTimer As Timer
    Friend WithEvents btnRestart As Button

End Class
