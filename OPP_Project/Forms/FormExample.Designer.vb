<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormExample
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
        pnlExampleHost = New Panel()
        GroupBox1 = New GroupBox()
        pnlExampleHost.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlExampleHost
        ' 
        pnlExampleHost.Controls.Add(GroupBox1)
        pnlExampleHost.Dock = DockStyle.Fill
        pnlExampleHost.Location = New Point(0, 0)
        pnlExampleHost.Name = "pnlExampleHost"
        pnlExampleHost.Size = New Size(800, 450)
        pnlExampleHost.TabIndex = 0
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Location = New Point(181, 234)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(200, 100)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        GroupBox1.Text = "GroupBox1"
        ' 
        ' FormExample
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(pnlExampleHost)
        Name = "FormExample"
        Text = "Show"
        pnlExampleHost.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlExampleHost As Panel
    Friend WithEvents GroupBox1 As GroupBox
End Class
