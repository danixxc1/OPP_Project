<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UcBasicCalculator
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        solutionText = New Panel()
        calcBttn = New Button()
        solDisplay = New Label()
        resultLbl = New Label()
        resultBox = New TextBox()
        Label1 = New Label()
        secondNum = New Label()
        Label2 = New Label()
        firstNum = New Label()
        inputSecond = New TextBox()
        inputFirst = New TextBox()
        gbOptions = New GroupBox()
        rad4 = New RadioButton()
        rad5 = New RadioButton()
        rad6 = New RadioButton()
        rad3 = New RadioButton()
        rad7 = New RadioButton()
        rad2 = New RadioButton()
        rad8 = New RadioButton()
        rad1 = New RadioButton()
        solutionText.SuspendLayout()
        gbOptions.SuspendLayout()
        SuspendLayout()
        ' 
        ' solutionText
        ' 
        solutionText.Controls.Add(calcBttn)
        solutionText.Controls.Add(solDisplay)
        solutionText.Controls.Add(resultLbl)
        solutionText.Controls.Add(resultBox)
        solutionText.Controls.Add(Label1)
        solutionText.Controls.Add(secondNum)
        solutionText.Controls.Add(Label2)
        solutionText.Controls.Add(firstNum)
        solutionText.Controls.Add(inputSecond)
        solutionText.Controls.Add(inputFirst)
        solutionText.Controls.Add(gbOptions)
        solutionText.Dock = DockStyle.Fill
        solutionText.Location = New Point(0, 0)
        solutionText.Name = "solutionText"
        solutionText.Size = New Size(736, 448)
        solutionText.TabIndex = 2
        ' 
        ' calcBttn
        ' 
        calcBttn.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        calcBttn.ForeColor = SystemColors.ActiveCaptionText
        calcBttn.Location = New Point(349, 206)
        calcBttn.Name = "calcBttn"
        calcBttn.Size = New Size(291, 33)
        calcBttn.TabIndex = 10
        calcBttn.Text = "Calculate"
        calcBttn.UseVisualStyleBackColor = True
        ' 
        ' solDisplay
        ' 
        solDisplay.BackColor = SystemColors.ButtonHighlight
        solDisplay.BorderStyle = BorderStyle.FixedSingle
        solDisplay.Font = New Font("Segoe UI", 12F)
        solDisplay.Location = New Point(343, 302)
        solDisplay.Name = "solDisplay"
        solDisplay.Size = New Size(297, 84)
        solDisplay.TabIndex = 9
        solDisplay.Text = "Solution:"
        ' 
        ' resultLbl
        ' 
        resultLbl.AutoSize = True
        resultLbl.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        resultLbl.Location = New Point(349, 248)
        resultLbl.Name = "resultLbl"
        resultLbl.Size = New Size(61, 21)
        resultLbl.TabIndex = 8
        resultLbl.Text = "Result:"
        ' 
        ' resultBox
        ' 
        resultBox.BorderStyle = BorderStyle.FixedSingle
        resultBox.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        resultBox.Location = New Point(457, 245)
        resultBox.Name = "resultBox"
        resultBox.Size = New Size(183, 29)
        resultBox.TabIndex = 7
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(349, 61)
        Label1.Name = "Label1"
        Label1.Size = New Size(207, 32)
        Label1.TabIndex = 6
        Label1.Text = "Basic Calculation"
        ' 
        ' secondNum
        ' 
        secondNum.AutoSize = True
        secondNum.Font = New Font("Segoe UI", 12F)
        secondNum.Location = New Point(343, 175)
        secondNum.Name = "secondNum"
        secondNum.Size = New Size(102, 21)
        secondNum.TabIndex = 5
        secondNum.Text = "2nd Number:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 12F)
        Label2.Location = New Point(366, 171)
        Label2.Name = "Label2"
        Label2.Size = New Size(0, 21)
        Label2.TabIndex = 4
        ' 
        ' firstNum
        ' 
        firstNum.AutoSize = True
        firstNum.Font = New Font("Segoe UI", 12F)
        firstNum.Location = New Point(343, 135)
        firstNum.Name = "firstNum"
        firstNum.Size = New Size(96, 21)
        firstNum.TabIndex = 3
        firstNum.Text = "1st Number:"
        ' 
        ' inputSecond
        ' 
        inputSecond.BorderStyle = BorderStyle.FixedSingle
        inputSecond.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        inputSecond.Location = New Point(457, 171)
        inputSecond.Name = "inputSecond"
        inputSecond.Size = New Size(183, 29)
        inputSecond.TabIndex = 2
        ' 
        ' inputFirst
        ' 
        inputFirst.BackColor = SystemColors.Window
        inputFirst.BorderStyle = BorderStyle.FixedSingle
        inputFirst.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        inputFirst.Location = New Point(457, 130)
        inputFirst.Name = "inputFirst"
        inputFirst.Size = New Size(183, 29)
        inputFirst.TabIndex = 1
        ' 
        ' gbOptions
        ' 
        gbOptions.BackColor = SystemColors.ButtonHighlight
        gbOptions.Controls.Add(rad4)
        gbOptions.Controls.Add(rad5)
        gbOptions.Controls.Add(rad6)
        gbOptions.Controls.Add(rad3)
        gbOptions.Controls.Add(rad7)
        gbOptions.Controls.Add(rad2)
        gbOptions.Controls.Add(rad8)
        gbOptions.Controls.Add(rad1)
        gbOptions.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        gbOptions.Location = New Point(67, 61)
        gbOptions.Name = "gbOptions"
        gbOptions.Size = New Size(193, 326)
        gbOptions.TabIndex = 0
        gbOptions.TabStop = False
        gbOptions.Text = "Select Operation"
        ' 
        ' rad4
        ' 
        rad4.AutoSize = True
        rad4.Font = New Font("Segoe UI", 12F)
        rad4.Location = New Point(29, 135)
        rad4.Name = "rad4"
        rad4.Size = New Size(134, 25)
        rad4.TabIndex = 7
        rad4.Text = "* Multiplication"
        rad4.UseVisualStyleBackColor = True
        ' 
        ' rad5
        ' 
        rad5.AutoSize = True
        rad5.Font = New Font("Segoe UI", 12F)
        rad5.Location = New Point(29, 166)
        rad5.Name = "rad5"
        rad5.Size = New Size(94, 25)
        rad5.TabIndex = 0
        rad5.Text = "/ Division"
        rad5.UseVisualStyleBackColor = True
        ' 
        ' rad6
        ' 
        rad6.AutoSize = True
        rad6.Font = New Font("Segoe UI", 12F)
        rad6.Location = New Point(29, 201)
        rad6.Name = "rad6"
        rad6.Size = New Size(147, 25)
        rad6.TabIndex = 1
        rad6.Text = "\ Integer Division"
        rad6.UseVisualStyleBackColor = True
        ' 
        ' rad3
        ' 
        rad3.AutoSize = True
        rad3.Font = New Font("Segoe UI", 12F)
        rad3.Location = New Point(29, 104)
        rad3.Name = "rad3"
        rad3.Size = New Size(118, 25)
        rad3.TabIndex = 6
        rad3.Text = "- Subtraction"
        rad3.UseVisualStyleBackColor = True
        ' 
        ' rad7
        ' 
        rad7.AutoSize = True
        rad7.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        rad7.Location = New Point(29, 232)
        rad7.Name = "rad7"
        rad7.Size = New Size(123, 25)
        rad7.TabIndex = 2
        rad7.Text = "Mod Modular"
        rad7.UseVisualStyleBackColor = True
        ' 
        ' rad2
        ' 
        rad2.AutoSize = True
        rad2.Font = New Font("Segoe UI", 12F)
        rad2.Location = New Point(29, 73)
        rad2.Name = "rad2"
        rad2.Size = New Size(102, 25)
        rad2.TabIndex = 5
        rad2.Text = "+ Addition"
        rad2.UseVisualStyleBackColor = True
        ' 
        ' rad8
        ' 
        rad8.AutoSize = True
        rad8.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        rad8.Location = New Point(29, 263)
        rad8.Name = "rad8"
        rad8.Size = New Size(52, 25)
        rad8.TabIndex = 3
        rad8.Text = "Sqr"
        rad8.UseVisualStyleBackColor = True
        ' 
        ' rad1
        ' 
        rad1.AutoSize = True
        rad1.Font = New Font("Segoe UI", 12F)
        rad1.Location = New Point(29, 42)
        rad1.Name = "rad1"
        rad1.Size = New Size(107, 25)
        rad1.TabIndex = 4
        rad1.Text = "^ Exponent"
        rad1.UseVisualStyleBackColor = True
        ' 
        ' UcBasicCalculator
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(solutionText)
        Name = "UcBasicCalculator"
        Size = New Size(736, 448)
        solutionText.ResumeLayout(False)
        solutionText.PerformLayout()
        gbOptions.ResumeLayout(False)
        gbOptions.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents solutionText As Panel
    Friend WithEvents gbOptions As GroupBox
    Friend WithEvents rad4 As RadioButton
    Friend WithEvents rad3 As RadioButton
    Friend WithEvents rad2 As RadioButton
    Friend WithEvents rad1 As RadioButton
    Friend WithEvents rad8 As RadioButton
    Friend WithEvents rad7 As RadioButton
    Friend WithEvents rad6 As RadioButton
    Friend WithEvents rad5 As RadioButton
    Friend WithEvents inputSecond As TextBox
    Friend WithEvents inputFirst As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents firstNum As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents secondNum As Label
    Friend WithEvents resultLbl As Label
    Friend WithEvents resultBox As TextBox
    Friend WithEvents solDisplay As Label
    Friend WithEvents calcBttn As Button


End Class
