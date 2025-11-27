<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UcArrayExamples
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
        MonthsPage = New TabPage()
        showMonthsBtn = New Button()
        MonthsList = New ListBox()
        DaysPage = New TabPage()
        DaysList = New ListBox()
        showDaysBtn = New Button()
        TabControl1.SuspendLayout()
        MonthsPage.SuspendLayout()
        DaysPage.SuspendLayout()
        SuspendLayout()
        ' 
        ' TabControl1
        ' 
        TabControl1.Controls.Add(MonthsPage)
        TabControl1.Controls.Add(DaysPage)
        TabControl1.Dock = DockStyle.Fill
        TabControl1.Location = New Point(0, 0)
        TabControl1.Name = "TabControl1"
        TabControl1.SelectedIndex = 0
        TabControl1.Size = New Size(201, 292)
        TabControl1.TabIndex = 0
        ' 
        ' MonthsPage
        ' 
        MonthsPage.Controls.Add(showMonthsBtn)
        MonthsPage.Controls.Add(MonthsList)
        MonthsPage.Location = New Point(4, 24)
        MonthsPage.Name = "MonthsPage"
        MonthsPage.Padding = New Padding(3)
        MonthsPage.Size = New Size(193, 264)
        MonthsPage.TabIndex = 0
        MonthsPage.Text = "Months"
        MonthsPage.UseVisualStyleBackColor = True
        ' 
        ' showMonthsBtn
        ' 
        showMonthsBtn.AutoSize = True
        showMonthsBtn.Dock = DockStyle.Bottom
        showMonthsBtn.FlatStyle = FlatStyle.Flat
        showMonthsBtn.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        showMonthsBtn.Location = New Point(3, 234)
        showMonthsBtn.Name = "showMonthsBtn"
        showMonthsBtn.Size = New Size(187, 27)
        showMonthsBtn.TabIndex = 3
        showMonthsBtn.Text = "Show Months"
        showMonthsBtn.UseVisualStyleBackColor = True
        ' 
        ' MonthsList
        ' 
        MonthsList.BorderStyle = BorderStyle.FixedSingle
        MonthsList.Dock = DockStyle.Fill
        MonthsList.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold)
        MonthsList.FormattingEnabled = True
        MonthsList.ItemHeight = 17
        MonthsList.Location = New Point(3, 3)
        MonthsList.Name = "MonthsList"
        MonthsList.Size = New Size(187, 258)
        MonthsList.TabIndex = 2
        ' 
        ' DaysPage
        ' 
        DaysPage.Controls.Add(DaysList)
        DaysPage.Controls.Add(showDaysBtn)
        DaysPage.Location = New Point(4, 24)
        DaysPage.Name = "DaysPage"
        DaysPage.Padding = New Padding(3)
        DaysPage.Size = New Size(193, 264)
        DaysPage.TabIndex = 1
        DaysPage.Text = "Days"
        DaysPage.UseVisualStyleBackColor = True
        ' 
        ' DaysList
        ' 
        DaysList.BorderStyle = BorderStyle.FixedSingle
        DaysList.Dock = DockStyle.Fill
        DaysList.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        DaysList.FormattingEnabled = True
        DaysList.ItemHeight = 21
        DaysList.Location = New Point(3, 3)
        DaysList.Name = "DaysList"
        DaysList.Size = New Size(187, 231)
        DaysList.TabIndex = 5
        ' 
        ' showDaysBtn
        ' 
        showDaysBtn.AutoSize = True
        showDaysBtn.Dock = DockStyle.Bottom
        showDaysBtn.FlatStyle = FlatStyle.Flat
        showDaysBtn.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        showDaysBtn.Location = New Point(3, 234)
        showDaysBtn.Name = "showDaysBtn"
        showDaysBtn.Size = New Size(187, 27)
        showDaysBtn.TabIndex = 4
        showDaysBtn.Text = "Show Days"
        showDaysBtn.UseVisualStyleBackColor = True
        ' 
        ' UcMonths_Array
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(TabControl1)
        Name = "UcMonths_Array"
        Size = New Size(201, 292)
        TabControl1.ResumeLayout(False)
        MonthsPage.ResumeLayout(False)
        MonthsPage.PerformLayout()
        DaysPage.ResumeLayout(False)
        DaysPage.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents MonthsPage As TabPage
    Friend WithEvents showMonthsBtn As Button
    Friend WithEvents MonthsList As ListBox
    Friend WithEvents DaysPage As TabPage
    Friend WithEvents DaysList As ListBox
    Friend WithEvents showDaysBtn As Button

End Class
