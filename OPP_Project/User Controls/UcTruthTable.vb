Public Class UcTruthTable
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' DataGridView setup
        dgvTruthTable.AllowUserToAddRows = False
        dgvTruthTable.RowHeadersVisible = False
        dgvTruthTable.ScrollBars = ScrollBars.None
        dgvTruthTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvTruthTable.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvTruthTable.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvTruthTable.Font = New Font("Segoe UI", 11, FontStyle.Bold)

        ' Add input checkbox columns
        dgvTruthTable.Columns.Add(New DataGridViewCheckBoxColumn() With {.HeaderText = "A"})
        dgvTruthTable.Columns.Add(New DataGridViewCheckBoxColumn() With {.HeaderText = "B"})

        ' Add calculated columns
        For Each colName In {"A AND B", "A OR B", "A XOR B", "A NAND B", "A NOR B", "NOT A", "NOT B"}
            dgvTruthTable.Columns.Add(New DataGridViewTextBoxColumn() With {.HeaderText = colName, .ReadOnly = True})
        Next

        ' Determine number of rows and row height
        Dim rowCount As Integer = 4
        Dim rowHeight As Integer = (dgvTruthTable.Height - dgvTruthTable.ColumnHeadersHeight) \ rowCount
        dgvTruthTable.RowTemplate.Height = rowHeight

        ' Add rows
        For i As Integer = 1 To rowCount
            dgvTruthTable.Rows.Add(False, False)
        Next
    End Sub

    ' Recalculate truth table on input change
    Private Sub dgvTruthTable_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTruthTable.CellValueChanged
        If e.RowIndex < 0 Then Exit Sub
        Dim row = dgvTruthTable.Rows(e.RowIndex)
        Dim A = Convert.ToBoolean(row.Cells(0).Value)
        Dim B = Convert.ToBoolean(row.Cells(1).Value)

        Dim vals As Boolean() = {A And B, A Or B, A Xor B, Not (A And B), Not (A Or B), Not A, Not B}
        For i As Integer = 0 To vals.Length - 1
            row.Cells(i + 2).Value = vals(i)
            row.Cells(i + 2).Style.BackColor = If(vals(i), Color.LightGreen, Color.LightCoral)
        Next
    End Sub

    ' Commit checkbox changes immediately
    Private Sub dgvTruthTable_CurrentCellDirtyStateChanged(sender As Object, e As EventArgs) Handles dgvTruthTable.CurrentCellDirtyStateChanged
        If dgvTruthTable.IsCurrentCellDirty Then dgvTruthTable.CommitEdit(DataGridViewDataErrorContexts.Commit)
    End Sub

End Class
