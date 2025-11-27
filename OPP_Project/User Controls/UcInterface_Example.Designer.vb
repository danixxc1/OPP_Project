<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UcInterface_Example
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
        paymentOptionLbl = New Label()
        cBtn = New Button()
        ccBtn = New Button()
        amountLbl = New Label()
        amount = New TextBox()
        titleLbl = New Label()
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
        interfacePage.Controls.Add(paymentOptionLbl)
        interfacePage.Controls.Add(cBtn)
        interfacePage.Controls.Add(ccBtn)
        interfacePage.Controls.Add(amountLbl)
        interfacePage.Controls.Add(amount)
        interfacePage.Controls.Add(titleLbl)
        interfacePage.Location = New Point(4, 24)
        interfacePage.Name = "interfacePage"
        interfacePage.Padding = New Padding(3)
        interfacePage.Size = New Size(419, 386)
        interfacePage.TabIndex = 0
        interfacePage.Text = "Interface"
        interfacePage.UseVisualStyleBackColor = True
        ' 
        ' paymentOptionLbl
        ' 
        paymentOptionLbl.AutoSize = True
        paymentOptionLbl.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        paymentOptionLbl.Location = New Point(120, 206)
        paymentOptionLbl.Name = "paymentOptionLbl"
        paymentOptionLbl.Size = New Size(181, 21)
        paymentOptionLbl.TabIndex = 5
        paymentOptionLbl.Text = "Select Payment Option:"
        ' 
        ' cBtn
        ' 
        cBtn.AutoSize = True
        cBtn.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cBtn.Location = New Point(226, 249)
        cBtn.Name = "cBtn"
        cBtn.Size = New Size(75, 30)
        cBtn.TabIndex = 4
        cBtn.Text = "Cash"
        cBtn.UseVisualStyleBackColor = True
        ' 
        ' ccBtn
        ' 
        ccBtn.AutoSize = True
        ccBtn.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        ccBtn.Location = New Point(120, 249)
        ccBtn.Name = "ccBtn"
        ccBtn.Size = New Size(94, 30)
        ccBtn.TabIndex = 3
        ccBtn.Text = "Credit Card"
        ccBtn.UseVisualStyleBackColor = True
        ' 
        ' amountLbl
        ' 
        amountLbl.AutoSize = True
        amountLbl.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        amountLbl.Location = New Point(50, 151)
        amountLbl.Name = "amountLbl"
        amountLbl.Size = New Size(182, 21)
        amountLbl.TabIndex = 2
        amountLbl.Text = "Enter Payment Amount:"
        ' 
        ' amount
        ' 
        amount.BorderStyle = BorderStyle.FixedSingle
        amount.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        amount.Location = New Point(238, 149)
        amount.Name = "amount"
        amount.Size = New Size(126, 25)
        amount.TabIndex = 1
        ' 
        ' titleLbl
        ' 
        titleLbl.AutoSize = True
        titleLbl.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        titleLbl.Location = New Point(156, 81)
        titleLbl.Name = "titleLbl"
        titleLbl.Size = New Size(101, 30)
        titleLbl.TabIndex = 0
        titleLbl.Text = "Interface"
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
        PictureBox1.Image = My.Resources.Resources._Interface
        PictureBox1.Location = New Point(6, 6)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(407, 374)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' UcInterface_Example
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(TabControl1)
        Name = "UcInterface_Example"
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
    Friend WithEvents amount As TextBox
    Friend WithEvents titleLbl As Label
    Friend WithEvents codePage As TabPage
    Friend WithEvents paymentOptionLbl As Label
    Friend WithEvents cBtn As Button
    Friend WithEvents ccBtn As Button
    Friend WithEvents amountLbl As Label
    Friend WithEvents PictureBox1 As PictureBox

End Class
