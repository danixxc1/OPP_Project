<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        tsMainMenu = New ToolStrip()
        homeBttn = New ToolStripButton()
        ToolStripSeparator3 = New ToolStripSeparator()
        tsLabelWeek = New ToolStripLabel()
        tscWeek = New ToolStripComboBox()
        ToolStripSeparator2 = New ToolStripSeparator()
        tsBtnPrev = New ToolStripButton()
        tsBtnNext = New ToolStripButton()
        homePnl = New Panel()
        Button1 = New Button()
        homeDisplay = New Label()
        tcTopics = New TabControl()
        tsMainMenu.SuspendLayout()
        homePnl.SuspendLayout()
        SuspendLayout()
        ' 
        ' tsMainMenu
        ' 
        tsMainMenu.BackColor = Color.FromArgb(CByte(41), CByte(128), CByte(185))
        tsMainMenu.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        tsMainMenu.ForeColor = Color.White
        tsMainMenu.GripStyle = ToolStripGripStyle.Hidden
        tsMainMenu.Items.AddRange(New ToolStripItem() {homeBttn, ToolStripSeparator3, tsLabelWeek, tscWeek, ToolStripSeparator2, tsBtnPrev, tsBtnNext})
        tsMainMenu.Location = New Point(0, 0)
        tsMainMenu.Name = "tsMainMenu"
        tsMainMenu.RenderMode = ToolStripRenderMode.System
        tsMainMenu.Size = New Size(800, 26)
        tsMainMenu.TabIndex = 0
        ' 
        ' homeBttn
        ' 
        homeBttn.DisplayStyle = ToolStripItemDisplayStyle.Text
        homeBttn.ForeColor = Color.White
        homeBttn.Name = "homeBttn"
        homeBttn.Size = New Size(54, 23)
        homeBttn.Text = "Home"
        ' 
        ' ToolStripSeparator3
        ' 
        ToolStripSeparator3.Name = "ToolStripSeparator3"
        ToolStripSeparator3.Size = New Size(6, 26)
        ' 
        ' tsLabelWeek
        ' 
        tsLabelWeek.ForeColor = Color.White
        tsLabelWeek.Name = "tsLabelWeek"
        tsLabelWeek.Size = New Size(52, 23)
        tsLabelWeek.Text = "Week:"
        ' 
        ' tscWeek
        ' 
        tscWeek.DropDownStyle = ComboBoxStyle.DropDownList
        tscWeek.DropDownWidth = 350
        tscWeek.Name = "tscWeek"
        tscWeek.Size = New Size(150, 26)
        ' 
        ' ToolStripSeparator2
        ' 
        ToolStripSeparator2.Name = "ToolStripSeparator2"
        ToolStripSeparator2.Size = New Size(6, 26)
        ' 
        ' tsBtnPrev
        ' 
        tsBtnPrev.DisplayStyle = ToolStripItemDisplayStyle.Text
        tsBtnPrev.ForeColor = Color.White
        tsBtnPrev.Name = "tsBtnPrev"
        tsBtnPrev.Size = New Size(61, 23)
        tsBtnPrev.Text = "◀ Prev"
        ' 
        ' tsBtnNext
        ' 
        tsBtnNext.DisplayStyle = ToolStripItemDisplayStyle.Text
        tsBtnNext.ForeColor = Color.White
        tsBtnNext.Name = "tsBtnNext"
        tsBtnNext.Size = New Size(62, 23)
        tsBtnNext.Text = "Next ▶"
        ' 
        ' homePnl
        ' 
        homePnl.BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        homePnl.Controls.Add(Button1)
        homePnl.Controls.Add(homeDisplay)
        homePnl.Dock = DockStyle.Fill
        homePnl.Location = New Point(0, 26)
        homePnl.Name = "homePnl"
        homePnl.Size = New Size(800, 424)
        homePnl.TabIndex = 2
        ' 
        ' Button1
        ' 
        Button1.Anchor = AnchorStyles.None
        Button1.AutoSize = True
        Button1.BackColor = Color.FromArgb(CByte(41), CByte(128), CByte(185))
        Button1.FlatAppearance.BorderSize = 0
        Button1.FlatStyle = FlatStyle.Flat
        Button1.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        Button1.ForeColor = Color.White
        Button1.Location = New Point(315, 200)
        Button1.Name = "Button1"
        Button1.Size = New Size(150, 40)
        Button1.TabIndex = 0
        Button1.Text = "Study Now"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' homeDisplay
        ' 
        homeDisplay.Anchor = AnchorStyles.None
        homeDisplay.AutoSize = True
        homeDisplay.Font = New Font("Segoe UI", 28F, FontStyle.Bold)
        homeDisplay.ForeColor = Color.FromArgb(CByte(52), CByte(73), CByte(94))
        homeDisplay.Location = New Point(284, 135)
        homeDisplay.Name = "homeDisplay"
        homeDisplay.Size = New Size(219, 51)
        homeDisplay.TabIndex = 1
        homeDisplay.Text = "WELCOME!"
        ' 
        ' tcTopics
        ' 
        tcTopics.Dock = DockStyle.Fill
        tcTopics.Font = New Font("Segoe UI", 11F)
        tcTopics.Location = New Point(0, 26)
        tcTopics.Name = "tcTopics"
        tcTopics.SelectedIndex = 0
        tcTopics.Size = New Size(800, 424)
        tcTopics.TabIndex = 1
        tcTopics.Visible = False
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(800, 450)
        Controls.Add(homePnl)
        Controls.Add(tcTopics)
        Controls.Add(tsMainMenu)
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "StudyMate"
        tsMainMenu.ResumeLayout(False)
        tsMainMenu.PerformLayout()
        homePnl.ResumeLayout(False)
        homePnl.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents tsMainMenu As ToolStrip
    Friend WithEvents homeBttn As ToolStripButton
    Friend WithEvents tsLabelWeek As ToolStripLabel
    Friend WithEvents tscWeek As ToolStripComboBox
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents tsBtnPrev As ToolStripButton
    Friend WithEvents tsBtnNext As ToolStripButton
    Friend WithEvents ToolStripSeparator3 As ToolStripSeparator
    Friend WithEvents homePnl As Panel
    Friend WithEvents Button1 As Button
    Friend WithEvents homeDisplay As Label
    Friend WithEvents tcTopics As TabControl
End Class