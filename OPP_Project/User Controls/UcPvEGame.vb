Imports System.Windows.Forms
Imports System.Reflection
Imports System.Media

Public Class UcPvEGame

    Private Enum Side
        LeftSide
        RightSide
        OnBoat
    End Enum

    Public Enum EasingMode
        Linear
        EaseInOutCubic
        EaseOutElastic
    End Enum

    Private lives As Integer
    Private previousLives As Integer
    Private level As Integer
    Private boatAtLeft As Boolean
    Private passengers As New List(Of PictureBox)
    Private charSide As New Dictionary(Of PictureBox, Side)
    Private leftPositions As New Dictionary(Of PictureBox, Point)
    Private rightPositions As New Dictionary(Of PictureBox, Point)

    Private WithEvents gameTimer As Timer
    Private timeLeft As Integer

    ' animation
    Private WithEvents animTimer As Timer
    Private animStart As Point
    Private animTarget As Point
    Private animDurationMs As Integer = 600
    Private animElapsedMs As Integer
    Private animMovingPassengers As New List(Of PictureBox)
    Private animOriginalBoatLocation As Point
    Private animOriginalBoatSide As Boolean
    Private easing As EasingMode = EasingMode.EaseInOutCubic

    Private boatLeftLocation As Point
    Private boatRightLocation As Point

    ' message label for on-screen notifications
    Private msgLabel As Label
    Private WithEvents msgTimer As Timer

    ' life-change floating animation
    Private lifeAnimLabel As Label
    Private WithEvents lifeAnimTimer As Timer
    Private lifeAnimDuration As Integer = 800
    Private lifeAnimElapsed As Integer
    Private lifeAnimStart As Point
    Private lifeAnimFromAlpha As Integer = 255

    Private readyForLevel2 As Boolean = False

    ' optional resource-based sounds
    Private boardPlayer As System.Media.SoundPlayer
    Private unboardPlayer As System.Media.SoundPlayer
    Private violationPlayer As System.Media.SoundPlayer
    Private successPlayer As System.Media.SoundPlayer
    Private lifeChangePlayer As System.Media.SoundPlayer

    Private Sub UcPvEGame_Load(sender As Object, e As EventArgs) Handles Me.Load
        ' enable double buffering to avoid flicker
        Me.DoubleBuffered = True
        EnableDoubleBuffer(BackgroundImgPnl)
        EnableDoubleBuffer(LeftBankPnl)
        EnableDoubleBuffer(RightBankPnl)

        ' ensure pictureboxes have transparent backcolor to blend with background
        SetTransparent(Priest1)
        SetTransparent(Priest2)
        SetTransparent(Priest3)
        SetTransparent(Evil1)
        SetTransparent(Evil2)
        SetTransparent(Evil3)
        SetTransparent(BoatImg)

        ' record boat positions
        boatLeftLocation = BoatImg.Location
        ' position boat near right bank (approx)
        boatRightLocation = New Point(RightBankPnl.Left - BoatImg.Width + 40, BoatImg.Top)

        ' initialize character positions mapping (local coordinates inside each bank panel)
        leftPositions(Priest1) = Priest1.Location
        leftPositions(Priest2) = Priest2.Location
        leftPositions(Priest3) = Priest3.Location
        leftPositions(Evil1) = Evil1.Location
        leftPositions(Evil2) = Evil2.Location
        leftPositions(Evil3) = Evil3.Location

        ' right positions mirror left positions
        rightPositions(Priest1) = leftPositions(Priest1)
        rightPositions(Priest2) = leftPositions(Priest2)
        rightPositions(Priest3) = leftPositions(Priest3)
        rightPositions(Evil1) = leftPositions(Evil1)
        rightPositions(Evil2) = leftPositions(Evil2)
        rightPositions(Evil3) = leftPositions(Evil3)

        ' initialize sides: all characters start on left
        charSide(Priest1) = Side.LeftSide
        charSide(Priest2) = Side.LeftSide
        charSide(Priest3) = Side.LeftSide
        charSide(Evil1) = Side.LeftSide
        charSide(Evil2) = Side.LeftSide
        charSide(Evil3) = Side.LeftSide

        ' wire up click handlers for characters
        AddHandler Priest1.Click, AddressOf Character_Click
        AddHandler Priest2.Click, AddressOf Character_Click
        AddHandler Priest3.Click, AddressOf Character_Click
        AddHandler Evil1.Click, AddressOf Character_Click
        AddHandler Evil2.Click, AddressOf Character_Click
        AddHandler Evil3.Click, AddressOf Character_Click

        ' wire up buttons
        AddHandler StartBtn.Click, AddressOf StartBtn_Click
        AddHandler MoveBtn.Click, AddressOf MoveBtn_Click

        ' initial UI state
        lives = 3
        previousLives = lives
        level = 1
        boatAtLeft = True
        MoveBtn.Visible = False
        MoveBtn.Enabled = False
        TimeLbl.Visible = False
        LevelLbl.Text = "LEVEL 1"
        UpdateLivesUI()

        ' ensure characters are parented to LeftBankPnl (designer already does this)
        BoatImg.Location = boatLeftLocation

        ' timers
        gameTimer = New Timer()
        gameTimer.Interval = 1000

        animTimer = New Timer()
        animTimer.Interval = 15 ' smooth animation (~60fps)

        msgTimer = New Timer()
        msgTimer.Interval = 1500

        lifeAnimTimer = New Timer()
        lifeAnimTimer.Interval = 30

        ' create message label overlay
        msgLabel = New Label()
        msgLabel.AutoSize = True
        msgLabel.BackColor = Color.FromArgb(180, Color.Black)
        msgLabel.ForeColor = Color.White
        msgLabel.Font = New Font("Book Antiqua", 18.0F, FontStyle.Bold)
        msgLabel.Visible = False
        msgLabel.TextAlign = ContentAlignment.MiddleCenter
        BackgroundImgPnl.Controls.Add(msgLabel)

        ' life animation label
        lifeAnimLabel = New Label()
        lifeAnimLabel.AutoSize = True
        lifeAnimLabel.BackColor = Color.Transparent
        lifeAnimLabel.ForeColor = Color.FromArgb(255, Color.Red)
        lifeAnimLabel.Font = New Font("Book Antiqua", 14.0F, FontStyle.Bold)
        lifeAnimLabel.Visible = False
        BackgroundImgPnl.Controls.Add(lifeAnimLabel)

        ' try to load optional WAV resources if user adds them to resources with these names
        TryLoadSound("BoardWav", boardPlayer)
        TryLoadSound("UnboardWav", unboardPlayer)
        TryLoadSound("ViolationWav", violationPlayer)
        TryLoadSound("SuccessWav", successPlayer)
        TryLoadSound("LifeChangeWav", lifeChangePlayer)

        ' center start button at load
        CenterStartBtn()
    End Sub

    Private Sub TryLoadSound(resourceName As String, ByRef player As System.Media.SoundPlayer)
        Try
            Dim obj = My.Resources.ResourceManager.GetObject(resourceName)
            If obj IsNot Nothing Then
                Dim ms = TryCast(obj, System.IO.UnmanagedMemoryStream)
                If ms IsNot Nothing Then
                    player = New System.Media.SoundPlayer(ms)
                    Return
                End If
                ' if resource is byte() try to create stream
                Dim bytes = TryCast(obj, Byte())
                If bytes IsNot Nothing Then
                    Dim mem = New IO.MemoryStream(bytes)
                    player = New System.Media.SoundPlayer(mem)
                    Return
                End If
            End If
        Catch
            ' ignore and leave player Nothing
        End Try
    End Sub

    ' public API to adjust animation and easing
    Public Sub SetAnimationDuration(ms As Integer)
        If ms > 50 Then animDurationMs = ms
    End Sub

    Public Sub SetEasingMode(mode As EasingMode)
        easing = mode
    End Sub

    Private Sub EnableDoubleBuffer(ctrl As Control)
        Try
            Dim prop = ctrl.GetType().GetProperty("DoubleBuffered", BindingFlags.Instance Or BindingFlags.NonPublic)
            If prop IsNot Nothing Then
                prop.SetValue(ctrl, True, Nothing)
            End If
        Catch
            ' ignore
        End Try
    End Sub

    Private Sub SetTransparent(pb As PictureBox)
        Try
            pb.BackColor = Color.Transparent
        Catch
        End Try
    End Sub

    Private Sub CenterStartBtn()
        ' center StartBtn in BackgroundImgPnl
        If StartBtn Is Nothing OrElse BackgroundImgPnl Is Nothing Then Return
        StartBtn.Left = (BackgroundImgPnl.Width - StartBtn.Width) \ 2
        StartBtn.Top = (BackgroundImgPnl.Height - StartBtn.Height) \ 2
    End Sub

    Private Sub StartBtn_Click(sender As Object, e As EventArgs)
        If readyForLevel2 Then
            StartLevel2()
        Else
            StartGame()
        End If
    End Sub

    Private Sub StartGame()
        readyForLevel2 = False
        StartBtn.Enabled = False
        StartBtn.Visible = False
        MoveBtn.Visible = True
        MoveBtn.Enabled = False ' until at least 1 passenger selected
        lives = 3
        previousLives = lives
        level = 1
        LevelLbl.Text = "LEVEL 1"
        TimeLbl.Visible = False
        boatAtLeft = True
        BoatImg.Location = boatLeftLocation
        passengers.Clear()

        ' reset all characters to left bank in their initial spots
        ResetAllCharactersToLeft()
    End Sub

    Private Sub StartLevel2()
        readyForLevel2 = False
        ' reset lives when starting level 2
        lives = 3
        previousLives = lives
        UpdateLivesUI()

        level = 2
        LevelLbl.Text = "LEVEL 2"
        TimeLbl.Visible = True
        timeLeft = 30
        TimeLbl.Text = $"TIME: {timeLeft}"
        gameTimer.Start()

        StartBtn.Visible = False
        MoveBtn.Visible = True
        MoveBtn.Enabled = False

        ' reset boat and characters to left to start level 2
        boatAtLeft = True
        BoatImg.Location = boatLeftLocation
        ResetAllCharactersToLeft()
    End Sub

    Private Sub ResetAllCharactersToLeft()
        Dim all As PictureBox() = {Priest1, Priest2, Priest3, Evil1, Evil2, Evil3}
        For Each p In all
            If p.Parent IsNot LeftBankPnl Then
                LeftBankPnl.Controls.Add(p)
            End If
            p.Location = leftPositions(p)
            charSide(p) = Side.LeftSide

            ' ensure evil images are in their default (unflipped) orientation on left
            If IsEvil(p) Then
                p.Image = CType(My.Resources.Resources.Evil1.Clone(), Drawing.Bitmap)
            End If
        Next
        passengers.Clear()
        UpdateMoveButtonState()
    End Sub

    Private Sub Character_Click(sender As Object, e As EventArgs)
        Dim pic = TryCast(sender, PictureBox)
        If pic Is Nothing Then Return

        ' ignore clicks until game started
        If StartBtn.Visible Then Return

        ' If character is on boat -> unboard it back to current bank
        If charSide(pic) = Side.OnBoat Then
            UnboardCharacter(pic)
            Return
        End If

        ' If character not on same bank as boat, ignore
        Dim currentBankSide = If(boatAtLeft, Side.LeftSide, Side.RightSide)
        If charSide(pic) <> currentBankSide Then
            Return
        End If

        ' board if space (allow 1 or 2)
        If passengers.Count >= 2 Then
            Return
        End If

        BoardCharacter(pic)
    End Sub

    Private Sub BoardCharacter(pic As PictureBox)
        ' reparent to BackgroundImgPnl so we can place relative to control (boat image)
        If pic.Parent IsNot BackgroundImgPnl Then
            BackgroundImgPnl.Controls.Add(pic)
        End If

        ' compute seat positions on boat (two seats) - higher on top of boat
        Dim seatOffset1 As New Point(BoatImg.Left + 20, BoatImg.Top - 28)
        Dim seatOffset2 As New Point(BoatImg.Left + BoatImg.Width - 46, BoatImg.Top - 28)
        Dim target As Point
        If passengers.Count = 0 Then
            target = seatOffset1
        Else
            target = seatOffset2
        End If

        pic.BringToFront()
        pic.Location = target
        charSide(pic) = Side.OnBoat
        passengers.Add(pic)
        UpdateMoveButtonState()

        ' play boarding sound (resource if available)
        PlayOptionalSound(boardPlayer, System.Media.SystemSounds.Asterisk)
    End Sub

    Private Sub UnboardCharacter(pic As PictureBox)
        ' play unboard sound
        PlayOptionalSound(unboardPlayer, System.Media.SystemSounds.Beep)

        ' move back to bank where boat currently is
        Dim targetPanel = If(boatAtLeft, LeftBankPnl, RightBankPnl)
        If pic.Parent IsNot targetPanel Then
            targetPanel.Controls.Add(pic)
        End If

        If targetPanel Is LeftBankPnl Then
            pic.Location = leftPositions(pic)
            charSide(pic) = Side.LeftSide

            ' restore orientation for evil on left
            If IsEvil(pic) Then pic.Image = CType(My.Resources.Resources.Evil1.Clone(), Drawing.Bitmap)
        Else
            pic.Location = rightPositions(pic)
            charSide(pic) = Side.RightSide

            ' flip evil on right
            If IsEvil(pic) Then
                Dim b = CType(My.Resources.Resources.Evil1.Clone(), Drawing.Bitmap)
                b.RotateFlip(RotateFlipType.RotateNoneFlipX)
                pic.Image = b
            End If
        End If

        passengers.Remove(pic)
        UpdateMoveButtonState()
    End Sub

    Private Sub UpdateMoveButtonState()
        ' allow sail with 1 or 2 passengers
        MoveBtn.Enabled = (passengers.Count >= 1)
    End Sub

    Private Sub MoveBtn_Click(sender As Object, e As EventArgs)
        SailBoat()
    End Sub

    Private Sub SailBoat()
        ' allow 1 or 2 passengers
        If passengers.Count < 1 Then
            Return
        End If

        ' record original side and original boat location to allow revert
        animOriginalBoatLocation = BoatImg.Location
        animOriginalBoatSide = boatAtLeft

        ' prepare list of moving passengers
        animMovingPassengers.Clear()
        For Each p In passengers
            animMovingPassengers.Add(p)
        Next

        ' compute target point for animation
        If boatAtLeft Then
            animStart = BoatImg.Location
            animTarget = boatRightLocation
        Else
            animStart = BoatImg.Location
            animTarget = boatLeftLocation
        End If

        animElapsedMs = 0
        animTimer.Start()
    End Sub

    ' easing functions
    Private Function EaseLinear(t As Double) As Double
        Return t
    End Function

    Private Function EaseInOutCubic(t As Double) As Double
        If t < 0.5 Then
            Return 4 * t * t * t
        Else
            Dim f = (2 * t) - 2
            Return 0.5 * f * f * f + 1
        End If
    End Function

    Private Function EaseOutElastic(t As Double) As Double
        If t = 0 OrElse t = 1 Then Return t
        Dim p = 0.3
        Return Math.Pow(2, -10 * t) * Math.Sin((t - p / 4) * (2 * Math.PI) / p) + 1
    End Function

    Private Function EvaluateEasing(t As Double) As Double
        Select Case easing
            Case EasingMode.Linear
                Return EaseLinear(t)
            Case EasingMode.EaseOutElastic
                Return EaseOutElastic(t)
            Case Else
                Return EaseInOutCubic(t)
        End Select
    End Function

    Private Sub animTimer_Tick(sender As Object, e As EventArgs) Handles animTimer.Tick
        Dim dt = animTimer.Interval
        animElapsedMs += dt
        Dim t As Double = Math.Min(1.0, animElapsedMs / animDurationMs)
        Dim eased = EvaluateEasing(t)

        Dim newX As Integer = CInt(animStart.X + (animTarget.X - animStart.X) * eased)
        Dim newY As Integer = CInt(animStart.Y + (animTarget.Y - animStart.Y) * eased)

        Dim deltaX As Integer = newX - BoatImg.Left
        Dim deltaY As Integer = newY - BoatImg.Top

        BoatImg.Left = newX
        BoatImg.Top = newY

        For Each p In animMovingPassengers
            p.Left += deltaX
            p.Top += deltaY
        Next

        If t >= 1.0 Then
            animTimer.Stop()

            ' toggle boat side now that animation finished
            boatAtLeft = Not animOriginalBoatSide

            ' disembark moved passengers to other side
            Dim targetPanel = If(boatAtLeft, LeftBankPnl, RightBankPnl)

            Dim movedList As New List(Of Tuple(Of PictureBox, Side))
            For Each p In animMovingPassengers
                Dim prevSide = If(animOriginalBoatSide, Side.LeftSide, Side.RightSide)
                movedList.Add(New Tuple(Of PictureBox, Side)(p, prevSide))

                If targetPanel Is LeftBankPnl Then
                    LeftBankPnl.Controls.Add(p)
                    p.Location = leftPositions(p)
                    charSide(p) = Side.LeftSide

                    ' ensure evil orientation correct on left
                    If IsEvil(p) Then p.Image = CType(My.Resources.Resources.Evil1.Clone(), Drawing.Bitmap)
                Else
                    RightBankPnl.Controls.Add(p)
                    p.Location = rightPositions(p)
                    charSide(p) = Side.RightSide

                    ' flip evil on right
                    If IsEvil(p) Then
                        Dim b = CType(My.Resources.Resources.Evil1.Clone(), Drawing.Bitmap)
                        b.RotateFlip(RotateFlipType.RotateNoneFlipX)
                        p.Image = b
                    End If
                End If
            Next

            ' clear passengers list (they have disembarked)
            passengers.Clear()
            UpdateMoveButtonState()

            ' after move, check rules
            If CheckViolations() Then
                ' show on-screen message and play violation sound
                ShowMessage("Violation: priests outnumbered!", 1500)
                PlayOptionalSound(violationPlayer, System.Media.SystemSounds.Hand)

                ' revert the move for the moved passengers only and deduct life
                RevertMovedAndLoseLife(movedList)
                Return
            Else
                ' if move successful play success sound
                PlayOptionalSound(successPlayer, System.Media.SystemSounds.Asterisk)
            End If

            ' check for level completion
            If AllCharactersOnRight() Then
                If level = 1 Then
                    ' Do not start level 2 automatically. Show Start button to begin level 2
                    readyForLevel2 = True
                    SetStartBtnText("Start Level 2")
                    StartBtn.Visible = True
                    StartBtn.Enabled = True
                    MoveBtn.Visible = False
                ElseIf level = 2 Then
                    GameWon()
                End If
            End If
        End If
    End Sub

    Private Sub RevertMovedAndLoseLife(movedList As List(Of Tuple(Of PictureBox, Side)))
        ' decrement life and update UI
        Dim oldLives = lives
        lives -= 1
        UpdateLivesUI()
        TriggerLifeChangeAnimation(oldLives - lives)

        ' remember if game timer was running and pause it during revert
        Dim timerWasRunning As Boolean = (gameTimer IsNot Nothing AndAlso gameTimer.Enabled)
        If timerWasRunning Then
            gameTimer.Stop()
        End If

        If lives <= 0 Then
            GameOver()
            Return
        End If

        ' revert moved characters back to their previous side
        For Each tup In movedList
            Dim p = tup.Item1
            Dim prev = tup.Item2
            If prev = Side.LeftSide Then
                If p.Parent IsNot LeftBankPnl Then LeftBankPnl.Controls.Add(p)
                p.Location = leftPositions(p)
                charSide(p) = Side.LeftSide

                If IsEvil(p) Then p.Image = CType(My.Resources.Resources.Evil1.Clone(), Drawing.Bitmap)
            Else
                If p.Parent IsNot RightBankPnl Then RightBankPnl.Controls.Add(p)
                p.Location = rightPositions(p)
                charSide(p) = Side.RightSide

                If IsEvil(p) Then
                    Dim b = CType(My.Resources.Resources.Evil1.Clone(), Drawing.Bitmap)
                    b.RotateFlip(RotateFlipType.RotateNoneFlipX)
                    p.Image = b
                End If
            End If
        Next

        ' move boat back to original location and side
        BoatImg.Location = animOriginalBoatLocation
        boatAtLeft = animOriginalBoatSide

        passengers.Clear()
        UpdateMoveButtonState()

        ' resume the game timer if we were in level 2 and it was running before
        If level = 2 AndAlso lives > 0 AndAlso timerWasRunning Then
            gameTimer.Start()
        End If
    End Sub

    Private Sub PlayOptionalSound(player As System.Media.SoundPlayer, fallback As System.Media.SystemSound)
        Try
            If player IsNot Nothing Then
                player.Play()
            Else
                fallback.Play()
            End If
        Catch
            Try
                fallback.Play()
            Catch
            End Try
        End Try
    End Sub

    Private Sub ShowMessage(text As String, durationMs As Integer)
        msgLabel.Text = text
        msgLabel.Visible = True
        ' size and center label
        Dim sz = TextRenderer.MeasureText(text, msgLabel.Font)
        msgLabel.Width = sz.Width + 24
        msgLabel.Height = sz.Height + 12
        msgLabel.Left = (BackgroundImgPnl.Width - msgLabel.Width) \ 2
        msgLabel.Top = 10
        msgTimer.Interval = durationMs
        msgTimer.Start()
    End Sub

    Private Sub msgTimer_Tick(sender As Object, e As EventArgs) Handles msgTimer.Tick
        msgTimer.Stop()
        msgLabel.Visible = False
    End Sub

    Private Sub TriggerLifeChangeAnimation(delta As Integer)
        ' delta positive means lives decreased? here delta = old - new, so positive = lost lives
        If delta = 0 Then Return
        Dim text = If(delta > 0, $"-{delta} Life", $"+{Math.Abs(delta)} Life")
        lifeAnimLabel.Text = text
        lifeAnimLabel.Visible = True
        lifeAnimElapsed = 0
        lifeAnimFromAlpha = 255
        ' start position near hearts (top-right)
        lifeAnimStart = New Point(Life1.Left + BackgroundImgPnl.Left + Life1.Width \ 2 + 10, Life1.Top + 10)
        lifeAnimLabel.Left = lifeAnimStart.X
        lifeAnimLabel.Top = lifeAnimStart.Y
        lifeAnimLabel.ForeColor = Color.FromArgb(255, Color.Red)
        lifeAnimTimer.Start()

        ' play optional sound
        PlayOptionalSound(lifeChangePlayer, System.Media.SystemSounds.Exclamation)
    End Sub

    Private Sub lifeAnimTimer_Tick(sender As Object, e As EventArgs) Handles lifeAnimTimer.Tick
        lifeAnimElapsed += lifeAnimTimer.Interval
        Dim t As Double = Math.Min(1.0, lifeAnimElapsed / lifeAnimDuration)
        ' animate moving up and fading
        Dim dy As Integer = CInt(-50 * t)
        lifeAnimLabel.Top = lifeAnimStart.Y + dy
        Dim alpha As Integer = CInt(255 * (1 - t))
        If alpha < 0 Then alpha = 0
        lifeAnimLabel.ForeColor = Color.FromArgb(alpha, Color.Red)
        If t >= 1.0 Then
            lifeAnimTimer.Stop()
            lifeAnimLabel.Visible = False
        End If
    End Sub

    Private Sub SetStartBtnText(text As String)
        StartBtn.Text = text
        ' adjust width so full text visible
        Dim sz = TextRenderer.MeasureText(text, StartBtn.Font)
        StartBtn.Width = sz.Width + 24
        CenterStartBtn()
    End Sub

    Private Function CountOnBank(side As Side, wantPriest As Boolean) As Integer
        Dim count = 0
        For Each pb As PictureBox In charSide.Keys
            Dim s = charSide(pb)
            If s = side Then
                If IsPriest(pb) = wantPriest Then count += 1
            End If
        Next
        Return count
    End Function

    Private Function IsPriest(pb As PictureBox) As Boolean
        Return pb Is Priest1 OrElse pb Is Priest2 OrElse pb Is Priest3
    End Function

    Private Function IsEvil(pb As PictureBox) As Boolean
        Return pb Is Evil1 OrElse pb Is Evil2 OrElse pb Is Evil3
    End Function

    Private Function CheckViolations() As Boolean
        ' violation occurs if on either bank priests > 0 and evils > priests
        Dim sides() As Side = New Side() {Side.LeftSide, Side.RightSide}
        For Each side As Side In sides
            Dim priests = CountOnBank(side, True)
            Dim evils = CountOnBank(side, False)
            If priests > 0 AndAlso evils > priests Then
                Return True
            End If
        Next
        Return False
    End Function

    Private Sub UpdateLivesUI()
        Life1.Visible = (lives >= 1)
        Life2.Visible = (lives >= 2)
        Life3.Visible = (lives >= 3)
        ' detect change
        If previousLives <> lives Then
            Dim delta = previousLives - lives
            TriggerLifeChangeAnimation(delta)
            previousLives = lives
        End If
    End Sub

    Private Function AllCharactersOnRight() As Boolean
        For Each kvp In charSide
            If kvp.Value <> Side.RightSide Then Return False
        Next
        Return True
    End Function

    Private Sub GameWon()
        If gameTimer.Enabled Then gameTimer.Stop()
        MessageBox.Show("Congratulations! You have accomplished the game.", "You Win", MessageBoxButtons.OK, MessageBoxIcon.Information)
        ' reset UI to allow restart
        SetStartBtnText("Restart")
        StartBtn.Visible = True
        StartBtn.Enabled = True
        MoveBtn.Visible = False
        TimeLbl.Visible = False
    End Sub

    Private Sub GameOver()
        MessageBox.Show("Game over. You have no more lives.", "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information)
        ' reset to initial state
        SetStartBtnText("Start")
        StartBtn.Visible = True
        StartBtn.Enabled = True
        MoveBtn.Visible = False
        TimeLbl.Visible = False
        lives = 3
        previousLives = lives
        level = 1
        LevelLbl.Text = "LEVEL 1"
        ResetAllCharactersToLeft()
        UpdateLivesUI()
    End Sub

    Private Sub gameTimer_Tick(sender As Object, e As EventArgs) Handles gameTimer.Tick
        timeLeft -= 1
        If timeLeft < 0 Then timeLeft = 0
        TimeLbl.Text = $"TIME: {timeLeft}"
        If timeLeft <= 0 Then
            gameTimer.Stop()
            ' time expired -> lose life
            ' treat like violation that didn't move characters: simply deduct life and reset boat
            Dim oldLives = lives
            lives -= 1
            UpdateLivesUI()
            TriggerLifeChangeAnimation(oldLives - lives)
            If lives <= 0 Then
                GameOver()
                Return
            End If

            ' reset boat to left (characters already on their banks remain)
            BoatImg.Location = boatLeftLocation
            boatAtLeft = True
            passengers.Clear()
            UpdateMoveButtonState()
            ShowMessage("Time expired! -1 life", 1500)
            PlayOptionalSound(violationPlayer, System.Media.SystemSounds.Hand)
        End If
    End Sub

End Class
