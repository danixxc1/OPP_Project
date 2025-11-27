<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UcPalindrome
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
        textLbl = New Label()
        inputText = New TextBox()
        titleLbl = New Label()
        reversedTxtLbl = New Label()
        ReversedTxtDisplay = New TextBox()
        resultLbl = New Label()
        resultDisplay = New Label()
        checkBtn = New Button()
        SuspendLayout()
        ' 
        ' textLbl
        ' 
        textLbl.AutoSize = True
        textLbl.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        textLbl.Location = New Point(232, 175)
        textLbl.Name = "textLbl"
        textLbl.Size = New Size(79, 21)
        textLbl.TabIndex = 0
        textLbl.Text = "Enter Text:"
        ' 
        ' inputText
        ' 
        inputText.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        inputText.Location = New Point(328, 172)
        inputText.Name = "inputText"
        inputText.PlaceholderText = "Input here..."
        inputText.Size = New Size(209, 25)
        inputText.TabIndex = 1
        inputText.TextAlign = HorizontalAlignment.Center
        ' 
        ' titleLbl
        ' 
        titleLbl.AutoSize = True
        titleLbl.Font = New Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        titleLbl.Location = New Point(209, 100)
        titleLbl.Name = "titleLbl"
        titleLbl.Size = New Size(339, 40)
        titleLbl.TabIndex = 2
        titleLbl.Text = "PALINDROME CHECKER"
        ' 
        ' reversedTxtLbl
        ' 
        reversedTxtLbl.AutoSize = True
        reversedTxtLbl.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        reversedTxtLbl.Location = New Point(209, 223)
        reversedTxtLbl.Name = "reversedTxtLbl"
        reversedTxtLbl.Size = New Size(111, 21)
        reversedTxtLbl.TabIndex = 3
        reversedTxtLbl.Text = "Reversed Text: "
        ' 
        ' ReversedTxtDisplay
        ' 
        ReversedTxtDisplay.BackColor = SystemColors.HighlightText
        ReversedTxtDisplay.Enabled = False
        ReversedTxtDisplay.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        ReversedTxtDisplay.ForeColor = Color.Black
        ReversedTxtDisplay.Location = New Point(328, 223)
        ReversedTxtDisplay.Name = "ReversedTxtDisplay"
        ReversedTxtDisplay.PlaceholderText = "Reversed text will appear here..."
        ReversedTxtDisplay.ReadOnly = True
        ReversedTxtDisplay.Size = New Size(209, 25)
        ReversedTxtDisplay.TabIndex = 4
        ReversedTxtDisplay.TextAlign = HorizontalAlignment.Center
        ' 
        ' resultLbl
        ' 
        resultLbl.AutoSize = True
        resultLbl.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        resultLbl.Location = New Point(255, 266)
        resultLbl.Name = "resultLbl"
        resultLbl.Size = New Size(56, 21)
        resultLbl.TabIndex = 5
        resultLbl.Text = "Result:"
        ' 
        ' resultDisplay
        ' 
        resultDisplay.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        resultDisplay.Location = New Point(328, 266)
        resultDisplay.Name = "resultDisplay"
        resultDisplay.Size = New Size(209, 26)
        resultDisplay.TabIndex = 6
        resultDisplay.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' checkBtn
        ' 
        checkBtn.AutoSize = True
        checkBtn.BackColor = SystemColors.GradientActiveCaption
        checkBtn.FlatStyle = FlatStyle.System
        checkBtn.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        checkBtn.Location = New Point(471, 305)
        checkBtn.Name = "checkBtn"
        checkBtn.Size = New Size(66, 33)
        checkBtn.TabIndex = 7
        checkBtn.Text = "Check"
        checkBtn.UseVisualStyleBackColor = False
        ' 
        ' UcPalindrome
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(checkBtn)
        Controls.Add(resultDisplay)
        Controls.Add(resultLbl)
        Controls.Add(ReversedTxtDisplay)
        Controls.Add(reversedTxtLbl)
        Controls.Add(titleLbl)
        Controls.Add(inputText)
        Controls.Add(textLbl)
        Name = "UcPalindrome"
        Size = New Size(800, 450)
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents textLbl As Label
    Friend WithEvents inputText As TextBox
    Friend WithEvents titleLbl As Label
    Friend WithEvents reversedTxtLbl As Label
    Friend WithEvents ReversedTxtDisplay As TextBox
    Friend WithEvents resultLbl As Label
    Friend WithEvents resultDisplay As Label
    Friend WithEvents checkBtn As Button

End Class
