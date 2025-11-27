Public Class UcGame
    Private score As Integer, timeLeft As Integer = 30
    Private rand As New Random(), firstClick As Boolean = True
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ResetGame()
    End Sub
    Private Sub btnTarget_Click(sender As Object, e As EventArgs) Handles btnTarget.Click
        score += 1 : lblScore.Text = "Score: " & score
        If firstClick Then
            firstClick = False
            gameTimer.Enabled = True
            btnRestart.Visible = False
        End If
        MoveButtonRandomly()
    End Sub
    Private Sub timerGame_Tick(sender As Object, e As EventArgs) Handles gameTimer.Tick
        timeLeft -= 1
        lblTime.Text = "Time: " & timeLeft
        If timeLeft <= 0 Then
            gameTimer.Stop()
            btnTarget.Enabled = False
            btnRestart.Visible = True
            MessageBox.Show("Time's up! Your score: " & score, "Game Over")
        End If
    End Sub
    Private Sub btnRestart_Click(sender As Object, e As EventArgs) Handles btnRestart.Click
        ResetGame()
    End Sub
    Private Sub ResetGame()
        score = 0 : timeLeft = 30 : firstClick = True
        lblScore.Text = "Score: 0" : lblTime.Text = "Time: " & timeLeft
        btnTarget.Enabled = True : btnRestart.Visible = False : gameTimer.Enabled = False
        btnTarget.Left = (tabGame.ClientSize.Width - btnTarget.Width) \ 2
        btnTarget.Top = (tabGame.ClientSize.Height - btnTarget.Height) \ 2
    End Sub
    Private Sub MoveButtonRandomly()
        btnTarget.Left = rand.Next(0, tabGame.ClientSize.Width - btnTarget.Width)
        btnTarget.Top = rand.Next(0, tabGame.ClientSize.Height - btnTarget.Height)
    End Sub
End Class





