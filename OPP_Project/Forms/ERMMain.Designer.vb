<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ERMMain
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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
        pnlTop = New Panel()
        btnLogout = New Button()
        lblUserInfo = New Label()
        lblAppTitle = New Label()
        LogoImg = New PictureBox()
        pnlNav = New Panel()
        btnEmployees = New Button()
        pnlMainHost = New Panel()
        PrintDialog1 = New PrintDialog()
        lblRights = New Label()
        pnlTop.SuspendLayout()
        CType(LogoImg, ComponentModel.ISupportInitialize).BeginInit()
        pnlNav.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlTop
        ' 
        pnlTop.BackColor = Color.FromArgb(CByte(41), CByte(128), CByte(185))
        pnlTop.Controls.Add(btnLogout)
        pnlTop.Controls.Add(lblUserInfo)
        pnlTop.Controls.Add(lblAppTitle)
        pnlTop.Controls.Add(LogoImg)
        pnlTop.Dock = DockStyle.Top
        pnlTop.Location = New Point(0, 0)
        pnlTop.Name = "pnlTop"
        pnlTop.Size = New Size(984, 60)
        pnlTop.TabIndex = 0
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.White
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLogout.ForeColor = Color.FromArgb(CByte(41), CByte(128), CByte(185))
        btnLogout.Location = New Point(868, 14)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(80, 30)
        btnLogout.TabIndex = 1
        btnLogout.Text = "Logout"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' lblUserInfo
        ' 
        lblUserInfo.Anchor = AnchorStyles.Right
        lblUserInfo.BackColor = Color.Transparent
        lblUserInfo.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblUserInfo.ForeColor = Color.White
        lblUserInfo.Location = New Point(758, 18)
        lblUserInfo.Name = "lblUserInfo"
        lblUserInfo.Size = New Size(100, 23)
        lblUserInfo.TabIndex = 1
        lblUserInfo.Text = "Admin: "
        ' 
        ' lblAppTitle
        ' 
        lblAppTitle.AutoSize = True
        lblAppTitle.BackColor = Color.Transparent
        lblAppTitle.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblAppTitle.ForeColor = Color.White
        lblAppTitle.Location = New Point(103, 18)
        lblAppTitle.Name = "lblAppTitle"
        lblAppTitle.Size = New Size(242, 25)
        lblAppTitle.TabIndex = 1
        lblAppTitle.Text = "Employee Records System"
        ' 
        ' LogoImg
        ' 
        LogoImg.BackColor = Color.White
        LogoImg.Image = My.Resources.Resources.LogoSystem
        LogoImg.Location = New Point(35, 10)
        LogoImg.Name = "LogoImg"
        LogoImg.Size = New Size(58, 42)
        LogoImg.SizeMode = PictureBoxSizeMode.StretchImage
        LogoImg.TabIndex = 1
        LogoImg.TabStop = False
        ' 
        ' pnlNav
        ' 
        pnlNav.Controls.Add(lblRights)
        pnlNav.Controls.Add(btnEmployees)
        pnlNav.Dock = DockStyle.Left
        pnlNav.Location = New Point(0, 60)
        pnlNav.Name = "pnlNav"
        pnlNav.Size = New Size(220, 601)
        pnlNav.TabIndex = 1
        ' 
        ' btnEmployees
        ' 
        btnEmployees.BackColor = Color.FromArgb(CByte(41), CByte(128), CByte(185))
        btnEmployees.FlatStyle = FlatStyle.Flat
        btnEmployees.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnEmployees.ForeColor = Color.White
        btnEmployees.Location = New Point(11, 26)
        btnEmployees.Name = "btnEmployees"
        btnEmployees.Size = New Size(200, 40)
        btnEmployees.TabIndex = 2
        btnEmployees.Text = "Employees"
        btnEmployees.UseVisualStyleBackColor = False
        ' 
        ' pnlMainHost
        ' 
        pnlMainHost.Dock = DockStyle.Fill
        pnlMainHost.Location = New Point(220, 60)
        pnlMainHost.Name = "pnlMainHost"
        pnlMainHost.Size = New Size(764, 601)
        pnlMainHost.TabIndex = 2
        ' 
        ' PrintDialog1
        ' 
        PrintDialog1.UseEXDialog = True
        ' 
        ' lblRights
        ' 
        lblRights.AutoSize = True
        lblRights.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblRights.ForeColor = SystemColors.ControlDarkDark
        lblRights.Location = New Point(53, 536)
        lblRights.Name = "lblRights"
        lblRights.Size = New Size(98, 21)
        lblRights.TabIndex = 3
        lblRights.Text = "@2025 DRP."
        ' 
        ' ERMMain
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(984, 661)
        Controls.Add(pnlMainHost)
        Controls.Add(pnlNav)
        Controls.Add(pnlTop)
        Name = "ERMMain"
        StartPosition = FormStartPosition.CenterScreen
        Text = "ERMMain"
        pnlTop.ResumeLayout(False)
        pnlTop.PerformLayout()
        CType(LogoImg, ComponentModel.ISupportInitialize).EndInit()
        pnlNav.ResumeLayout(False)
        pnlNav.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlTop As Panel
    Friend WithEvents lblAppTitle As Label
    Friend WithEvents LogoImg As PictureBox
    Friend WithEvents btnLogout As Button
    Friend WithEvents lblUserInfo As Label
    Friend WithEvents pnlNav As Panel
    Friend WithEvents btnEmployees As Button
    Friend WithEvents pnlMainHost As Panel
    Friend WithEvents PrintDialog1 As PrintDialog
    Friend WithEvents lblRights As Label
End Class
