<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UcPvEGame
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
        BackgroundImgPnl = New Panel()
        TimeLbl = New Label()
        LevelLbl = New Label()
        Life3 = New PictureBox()
        Life2 = New PictureBox()
        Life1 = New PictureBox()
        StartBtn = New Button()
        BoatImg = New PictureBox()
        RightBankPnl = New Panel()
        LeftBankPnl = New Panel()
        Evil3 = New PictureBox()
        Evil2 = New PictureBox()
        Evil1 = New PictureBox()
        Priest3 = New PictureBox()
        Priest2 = New PictureBox()
        Priest1 = New PictureBox()
        MoveBtn = New Button()
        BackgroundImgPnl.SuspendLayout()
        CType(Life3, ComponentModel.ISupportInitialize).BeginInit()
        CType(Life2, ComponentModel.ISupportInitialize).BeginInit()
        CType(Life1, ComponentModel.ISupportInitialize).BeginInit()
        CType(BoatImg, ComponentModel.ISupportInitialize).BeginInit()
        LeftBankPnl.SuspendLayout()
        CType(Evil3, ComponentModel.ISupportInitialize).BeginInit()
        CType(Evil2, ComponentModel.ISupportInitialize).BeginInit()
        CType(Evil1, ComponentModel.ISupportInitialize).BeginInit()
        CType(Priest3, ComponentModel.ISupportInitialize).BeginInit()
        CType(Priest2, ComponentModel.ISupportInitialize).BeginInit()
        CType(Priest1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' BackgroundImgPnl
        ' 
        BackgroundImgPnl.BackColor = Color.Transparent
        BackgroundImgPnl.BackgroundImage = My.Resources.Resources.GameBackground1
        BackgroundImgPnl.BackgroundImageLayout = ImageLayout.Stretch
        BackgroundImgPnl.Controls.Add(MoveBtn)
        BackgroundImgPnl.Controls.Add(TimeLbl)
        BackgroundImgPnl.Controls.Add(LevelLbl)
        BackgroundImgPnl.Controls.Add(Life3)
        BackgroundImgPnl.Controls.Add(Life2)
        BackgroundImgPnl.Controls.Add(Life1)
        BackgroundImgPnl.Controls.Add(StartBtn)
        BackgroundImgPnl.Controls.Add(BoatImg)
        BackgroundImgPnl.Controls.Add(RightBankPnl)
        BackgroundImgPnl.Controls.Add(LeftBankPnl)
        BackgroundImgPnl.Dock = DockStyle.Fill
        BackgroundImgPnl.Font = New Font("Comic Sans MS", 18.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        BackgroundImgPnl.Location = New Point(0, 0)
        BackgroundImgPnl.Name = "BackgroundImgPnl"
        BackgroundImgPnl.Size = New Size(800, 424)
        BackgroundImgPnl.TabIndex = 0
        ' 
        ' TimeLbl
        ' 
        TimeLbl.AutoSize = True
        TimeLbl.Font = New Font("Bookman Old Style", 24.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        TimeLbl.ForeColor = Color.Red
        TimeLbl.Location = New Point(305, 32)
        TimeLbl.Name = "TimeLbl"
        TimeLbl.Size = New Size(169, 38)
        TimeLbl.TabIndex = 8
        TimeLbl.Text = "TIME: 30"
        ' 
        ' LevelLbl
        ' 
        LevelLbl.AutoSize = True
        LevelLbl.Font = New Font("Bookman Old Style", 24.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LevelLbl.ForeColor = Color.Red
        LevelLbl.Location = New Point(30, 32)
        LevelLbl.Name = "LevelLbl"
        LevelLbl.Size = New Size(158, 38)
        LevelLbl.TabIndex = 7
        LevelLbl.Text = "LEVEL 1"
        ' 
        ' Life3
        ' 
        Life3.Image = My.Resources.Resources.Heart
        Life3.Location = New Point(727, 32)
        Life3.Name = "Life3"
        Life3.Size = New Size(44, 44)
        Life3.SizeMode = PictureBoxSizeMode.StretchImage
        Life3.TabIndex = 6
        Life3.TabStop = False
        ' 
        ' Life2
        ' 
        Life2.Image = My.Resources.Resources.Heart
        Life2.Location = New Point(677, 32)
        Life2.Name = "Life2"
        Life2.Size = New Size(44, 44)
        Life2.SizeMode = PictureBoxSizeMode.StretchImage
        Life2.TabIndex = 5
        Life2.TabStop = False
        ' 
        ' Life1
        ' 
        Life1.Image = My.Resources.Resources.Heart
        Life1.Location = New Point(627, 32)
        Life1.Name = "Life1"
        Life1.Size = New Size(44, 44)
        Life1.SizeMode = PictureBoxSizeMode.StretchImage
        Life1.TabIndex = 4
        Life1.TabStop = False
        ' 
        ' StartBtn
        ' 
        StartBtn.BackColor = Color.Bisque
        StartBtn.BackgroundImageLayout = ImageLayout.None
        StartBtn.Cursor = Cursors.Hand
        StartBtn.FlatStyle = FlatStyle.Flat
        StartBtn.Font = New Font("Book Antiqua", 18.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        StartBtn.Location = New Point(344, 206)
        StartBtn.Name = "StartBtn"
        StartBtn.Size = New Size(116, 40)
        StartBtn.TabIndex = 3
        StartBtn.Text = "Start"
        StartBtn.UseVisualStyleBackColor = False
        ' 
        ' BoatImg
        ' 
        BoatImg.Image = My.Resources.Resources.Boat3
        BoatImg.Location = New Point(223, 243)
        BoatImg.Name = "BoatImg"
        BoatImg.Size = New Size(103, 51)
        BoatImg.SizeMode = PictureBoxSizeMode.StretchImage
        BoatImg.TabIndex = 2
        BoatImg.TabStop = False
        ' 
        ' RightBankPnl
        ' 
        RightBankPnl.Location = New Point(565, 148)
        RightBankPnl.Name = "RightBankPnl"
        RightBankPnl.Size = New Size(235, 276)
        RightBankPnl.TabIndex = 1
        ' 
        ' LeftBankPnl
        ' 
        LeftBankPnl.Controls.Add(Evil3)
        LeftBankPnl.Controls.Add(Evil2)
        LeftBankPnl.Controls.Add(Evil1)
        LeftBankPnl.Controls.Add(Priest3)
        LeftBankPnl.Controls.Add(Priest2)
        LeftBankPnl.Controls.Add(Priest1)
        LeftBankPnl.Location = New Point(0, 148)
        LeftBankPnl.Name = "LeftBankPnl"
        LeftBankPnl.Size = New Size(217, 273)
        LeftBankPnl.TabIndex = 0
        ' 
        ' Evil3
        ' 
        Evil3.Cursor = Cursors.Hand
        Evil3.Image = My.Resources.Resources.Evil1
        Evil3.Location = New Point(13, 3)
        Evil3.Name = "Evil3"
        Evil3.Size = New Size(50, 61)
        Evil3.SizeMode = PictureBoxSizeMode.StretchImage
        Evil3.TabIndex = 12
        Evil3.TabStop = False
        ' 
        ' Evil2
        ' 
        Evil2.Cursor = Cursors.Hand
        Evil2.Image = My.Resources.Resources.Evil1
        Evil2.Location = New Point(69, 3)
        Evil2.Name = "Evil2"
        Evil2.Size = New Size(50, 61)
        Evil2.SizeMode = PictureBoxSizeMode.StretchImage
        Evil2.TabIndex = 11
        Evil2.TabStop = False
        ' 
        ' Evil1
        ' 
        Evil1.Cursor = Cursors.Hand
        Evil1.Image = My.Resources.Resources.Evil1
        Evil1.Location = New Point(125, 3)
        Evil1.Name = "Evil1"
        Evil1.Size = New Size(50, 61)
        Evil1.SizeMode = PictureBoxSizeMode.StretchImage
        Evil1.TabIndex = 10
        Evil1.TabStop = False
        ' 
        ' Priest3
        ' 
        Priest3.Cursor = Cursors.Hand
        Priest3.Image = My.Resources.Resources.Priest
        Priest3.Location = New Point(85, 70)
        Priest3.Name = "Priest3"
        Priest3.Size = New Size(34, 47)
        Priest3.SizeMode = PictureBoxSizeMode.StretchImage
        Priest3.TabIndex = 9
        Priest3.TabStop = False
        ' 
        ' Priest2
        ' 
        Priest2.Cursor = Cursors.Hand
        Priest2.Image = My.Resources.Resources.Priest
        Priest2.Location = New Point(125, 70)
        Priest2.Name = "Priest2"
        Priest2.Size = New Size(34, 47)
        Priest2.SizeMode = PictureBoxSizeMode.StretchImage
        Priest2.TabIndex = 8
        Priest2.TabStop = False
        ' 
        ' Priest1
        ' 
        Priest1.Cursor = Cursors.Hand
        Priest1.Image = My.Resources.Resources.Priest
        Priest1.Location = New Point(165, 70)
        Priest1.Name = "Priest1"
        Priest1.Size = New Size(34, 47)
        Priest1.SizeMode = PictureBoxSizeMode.StretchImage
        Priest1.TabIndex = 7
        Priest1.TabStop = False
        ' 
        ' MoveBtn
        ' 
        MoveBtn.BackColor = Color.Bisque
        MoveBtn.BackgroundImageLayout = ImageLayout.None
        MoveBtn.Cursor = Cursors.Hand
        MoveBtn.FlatStyle = FlatStyle.Flat
        MoveBtn.Font = New Font("Book Antiqua", 18.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        MoveBtn.Location = New Point(344, 334)
        MoveBtn.Name = "MoveBtn"
        MoveBtn.Size = New Size(116, 40)
        MoveBtn.TabIndex = 9
        MoveBtn.Text = "Sail"
        MoveBtn.UseVisualStyleBackColor = False
        ' 
        ' UcPvEGame
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(BackgroundImgPnl)
        Name = "UcPvEGame"
        Size = New Size(800, 424)
        BackgroundImgPnl.ResumeLayout(False)
        BackgroundImgPnl.PerformLayout()
        CType(Life3, ComponentModel.ISupportInitialize).EndInit()
        CType(Life2, ComponentModel.ISupportInitialize).EndInit()
        CType(Life1, ComponentModel.ISupportInitialize).EndInit()
        CType(BoatImg, ComponentModel.ISupportInitialize).EndInit()
        LeftBankPnl.ResumeLayout(False)
        CType(Evil3, ComponentModel.ISupportInitialize).EndInit()
        CType(Evil2, ComponentModel.ISupportInitialize).EndInit()
        CType(Evil1, ComponentModel.ISupportInitialize).EndInit()
        CType(Priest3, ComponentModel.ISupportInitialize).EndInit()
        CType(Priest2, ComponentModel.ISupportInitialize).EndInit()
        CType(Priest1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents BackgroundImgPnl As Panel
    Friend WithEvents RightBankPnl As Panel
    Friend WithEvents LeftBankPnl As Panel
    Friend WithEvents BoatImg As PictureBox
    Friend WithEvents StartBtn As Button
    Friend WithEvents Life1 As PictureBox
    Friend WithEvents Life3 As PictureBox
    Friend WithEvents Life2 As PictureBox
    Friend WithEvents Priest1 As PictureBox
    Friend WithEvents Priest2 As PictureBox
    Friend WithEvents Evil1 As PictureBox
    Friend WithEvents Priest3 As PictureBox
    Friend WithEvents LevelLbl As Label
    Friend WithEvents Evil3 As PictureBox
    Friend WithEvents Evil2 As PictureBox
    Friend WithEvents TimeLbl As Label
    Friend WithEvents MoveBtn As Button

End Class
