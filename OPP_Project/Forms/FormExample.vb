Public Class FormExample
    Private currentControl As UserControl

    Public Sub LoadExample(ctrl As UserControl)
        pnlExampleHost.Controls.Clear()
        currentControl = ctrl

        ' Resize the form around the control
        Me.ClientSize = ctrl.Size

        ctrl.Dock = DockStyle.Fill
        pnlExampleHost.Controls.Add(ctrl)
    End Sub

    Public Shared Sub ShowExampleForm(ctrl As UserControl, Optional hideForm1 As Boolean = True)
        Dim f As New FormExample()
        If hideForm1 Then
            ' Hide Form1 so it doesn't appear when FormExample closes
            Dim form1 = Application.OpenForms("Form1")
            If form1 IsNot Nothing Then
                form1.Hide()
            End If
        End If
        f.LoadExample(ctrl)
        f.StartPosition = FormStartPosition.CenterScreen
        f.Show()
    End Sub

    Private Sub FormExample_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        ' If Tag = "DoNotShowForm1", it means login was successful; do NOT show Form1
        If Me.Tag IsNot Nothing AndAlso Me.Tag.ToString() = "DoNotShowForm1" Then
            Return
        End If

        ' Otherwise user closed FormExample manually; show Form1 again (logout flow)
        Dim form1 = Application.OpenForms("Form1")
        If form1 IsNot Nothing Then
            form1.Show()
            form1.BringToFront()
        End If
    End Sub
End Class