<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UcTruthTable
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
        ttTitle = New Label()
        dgvTruthTable = New DataGridView()
        CType(dgvTruthTable, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' ttTitle
        ' 
        ttTitle.AutoSize = True
        ttTitle.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        ttTitle.Location = New Point(295, 13)
        ttTitle.Name = "ttTitle"
        ttTitle.Size = New Size(122, 30)
        ttTitle.TabIndex = 0
        ttTitle.Text = "Truth Table"
        ' 
        ' dgvTruthTable
        ' 
        dgvTruthTable.AllowUserToAddRows = False
        dgvTruthTable.BackgroundColor = SystemColors.Window
        dgvTruthTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvTruthTable.GridColor = SystemColors.Window
        dgvTruthTable.Location = New Point(13, 56)
        dgvTruthTable.Name = "dgvTruthTable"
        dgvTruthTable.RowHeadersVisible = False
        dgvTruthTable.Size = New Size(700, 300)
        dgvTruthTable.TabIndex = 1
        ' 
        ' UcTruthTable
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(dgvTruthTable)
        Controls.Add(ttTitle)
        Name = "UcTruthTable"
        Size = New Size(730, 393)
        CType(dgvTruthTable, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents ttTitle As Label
    Friend WithEvents dgvTruthTable As DataGridView

End Class
