Public Class ERMMain
    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblUserInfo.Text = "Admin: " & If(Session.CurrentFullname <> "", Session.CurrentFullname, Session.CurrentUsername)
        LoadEmployeesList()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        ' Clear session
        Session.ClearSession()

        ' Hide this ERMMain form first (so it doesn't interfere)
        Me.Hide()

        ' Show the login user control inside the example host form
        ' hideForm1=False because logout should not hide Form1; user can close FormExample to return
        Dim loginUc As New ERMLogin()
        FormExample.ShowExampleForm(loginUc, hideForm1:=False)

        ' Close the current main form
        Me.Close()
    End Sub

    Private Sub btnEmployees_Click(sender As Object, e As EventArgs) Handles btnEmployees.Click
        LoadEmployeesList()
    End Sub

    Private Sub LoadEmployeesList()
        pnlMainHost.Controls.Clear()
        Dim uc As New UcEmployeeList()
        uc.Dock = DockStyle.Fill
        pnlMainHost.Controls.Add(uc)
    End Sub
End Class
