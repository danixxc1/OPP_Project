Public Class Form1

    ' --- Topic model ---
    Private Class Topic
        Public Property Title As String
        Public Property Content As String
        ' ExampleKey matches a key in ExampleFactory
        Public Property ExampleKey As String
    End Class

    ' Weeks dictionary
    Private Weeks As Dictionary(Of String, List(Of Topic))

    ' Factory mapping: ExampleKey -> function that creates the corresponding UserControl
    Private ExampleFactory As Dictionary(Of String, Func(Of UserControl))

    ' -------------------------
    ' Form load
    ' -------------------------
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Initialize factory (add entries as you create UserControls)
        ExampleFactory = New Dictionary(Of String, Func(Of UserControl)) From {
            {"Palindrome", Function() New UcPalindrome()},
            {"BasicCalculator", Function() New UcBasicCalculator()},
            {"Assignment6", Function() New UcAssignment6()},
            {"ClassesObjectExample", Function() New UcClasses_Object_Example()},
            {"EncapsulationExample", Function() New UcEncapsulation_Example()},
            {"InheritanceExample", Function() New UcInheritance_Example()},
            {"PolymorphismExample", Function() New UcPolymorphism_Example()},
            {"InterfaceExample", Function() New UcInterface_Example()},
            {"MonthsArray", Function() New UcArrayExamples()},
            {"TruthTable", Function() New UcTruthTable()},
            {"Game", Function() New UcGame()},
            {"PvEGame", Function() New UcPvEGame()},
            {"CRUD", Function() New ERMLogin()}
        }

        ' Initialize Weeks and add sample content using AddWeek helper
        Weeks = New Dictionary(Of String, List(Of Topic))()

        AddWeek("Week 1 - Orientation", New List(Of Topic) From {
            New Topic With {.Title = "Orientation", .Content = "This week is for orientation. See the syllabus that serves as learning pathway by clicking download button below."}
        })

        AddWeek("Week 2 - Introduction to Object Oriented in Visual Basic", New List(Of Topic) From {
            New Topic With {.Title = "OOP", .Content = "Visual Basic provides full support for object-oriented programming including encapsulation, inheritance, and polymorphism."},
            New Topic With {.Title = "Classes & Object", .Content = "The terms class and object are sometimes used interchangeably, but in fact, classes describe the type of objects, while objects are usable instances of classes. So, the act of creating an object is called instantiation. Using the blueprint analogy, a class is a blueprint, and an object is a building made from that blueprint.", .ExampleKey = "ClassesObjectExample"},
            New Topic With {.Title = "Encapsulation", .Content = "Encapsulation is a key concept in object-oriented programming (OOP) that bundles data (attributes) and the methods (functions or procedures) that operate on it within a single unit, usually a class, while restricting direct access to certain components to protect data integrity and prevent misuse. By hiding an object's internal state and allowing interaction only through well-defined interfaces such as getter and setter methods, encapsulation enhances modularity, maintainability, and security in software design.", .ExampleKey = "EncapsulationExample"},
            New Topic With {.Title = "Inheritance", .Content = "Inheritance in OOP lets a subclass inherit properties and methods from a superclass, promoting code reuse and allowing behavior extension or modification. For example, a Dog subclass can inherit eat() and sleep() from Animal and add bark().", .ExampleKey = "InheritanceExample"},
            New Topic With {.Title = "Polymorphism", .Content = "Polymorphism in OOP allows objects of different classes to be treated as a common superclass, enabling a single interface to represent different behaviors. It is achieved through method overriding or overloading, making code more flexible, modular, and maintainable.", .ExampleKey = "PolymorphismExample"},
            New Topic With {.Title = "Interface", .Content = "Interfaces are used to define a contract that classes can implement. An interface specifies a set of methods, properties, events, or indexers that implementing classes must provide, without providing the actual implementation itself. This allows for a form of abstraction and promotes loose coupling in your code.", .ExampleKey = "InterfaceExample"}
        })

        AddWeek("Week 3 - Getting Started with Microsoft VB.Net", New List(Of Topic) From {
            New Topic With {.Title = "Temp", .Content = "Declare a class with fields, properties and methods. Use Property blocks for encapsulation and validation.", .ExampleKey = ""}
        })

        AddWeek("Week 4 - Planning Application and Designing Interfaces", New List(Of Topic) From {
            New Topic With {.Title = "Temp", .Content = "Inheritance lets a derived class reuse base class members. Use 'Inherits' for subclassing in VB.NET.", .ExampleKey = ""}
        })

        AddWeek("Week 5 - Data Handling", New List(Of Topic) From {
            New Topic With {.Title = "Data Handling", .Content = "Variables store changeable data in memory with unique names, supporting computations; constants hold fixed values declared with Const. Data types include String (text), Integer (whole numbers), Decimal (currency), and Single/Double (floating-point). Naming requires letters/digits/underscores, starting with a letter, no spaces/periods/reserved words, case-insensitive. Operators (+, -, *, /, ^, , Mod) follow precedence: parentheses, ^, */, Mod, +-. Conversion uses ToString, implicit, explicit via Convert, and Parse.", .ExampleKey = "BasicCalculator"}
        })

        AddWeek("Week 6 - The Selection and Repetition Structure", New List(Of Topic) From {
            New Topic With {.Title = "Decision Statements", .Content = "Selection structures include If (executes if condition true), If...Else (true/false branches), If...ElseIf...Else (multiple conditions), nested If, Select Case (multi-value test). Relational operators (>, <, =, <>, >=, <=) form Boolean conditions; logical operators (And, Or, Xor, Not). String methods: ToUpper/ToLower, IsNumeric, Length, Trim. Repetition uses loops: Do While (while true), Do Until (until true), For...Next (counted), nested loops; Exit/Continue manage flow, date/time functions process temporal data.", .ExampleKey = "Palindrome"}
        })

        AddWeek("Week 7 - Arrays", New List(Of Topic) From {
            New Topic With {.Title = "Arrays", .Content = "Arrays are collections of variables that store similar data, with single-dimension arrays managing one set and multidimensional arrays handling multiple sets. Techniques include summing/averaging array elements, summing two-dimensional array columns, searching for specific values, and using parallel arrays.", .ExampleKey = "MonthsArray"}
        })

        AddWeek("Week 8 - Truth Table and Game Design & Code", New List(Of Topic) From {
            New Topic With {.Title = "Truth Table", .Content = "Click the show button below to see simple truth table demonstration.", .ExampleKey = "TruthTable"},
            New Topic With {.Title = "Game", .Content = "Play the ClickTheButton Game below.", .ExampleKey = "Game"}
        })

        AddWeek("Week 10 - Debugging and Tracing", New List(Of Topic) From {
            New Topic With {.Title = "Summarization", .Content = "The presentation defines Visual Basic classes as object blueprints and distinguishes between syntax, run-time, and logic errors. It details structured error handling using Try...Catch...Finally statements and explains how to use debugging mode to trace code line-by-line to fix issues.", .ExampleKey = ""}
        })

        AddWeek("Week 11 & 12 - Working with .NET Framework and Multi Document Interface", New List(Of Topic) From {
            New Topic With {.Title = "Summarization", .Content = "The .NET Framework is a Microsoft platform consisting of the Common Language Runtime (CLR) and Base Class Library, designed to support secure, language-independent application development. It introduces the Multi Document Interface (MDI) to manage multiple child forms within a single parent form for better workflow organization. Additionally, the presentation details essential functions for handling string manipulation and printing controls within the environment.", .ExampleKey = ""}
        })

        AddWeek("Week 13 - Database Connection", New List(Of Topic) From {
            New Topic With {.Title = "Summarization", .Content = "The presentation defines relational databases and the use of Structured Query Language (SQL) to retrieve and filter data using specific clauses like SELECT and WHERE. It explains VB.NET database integration, detailing how to manipulate a DataSet by adding, editing, and deleting table rows. Additionally, the material covers the Command object for executing queries and the DataReader for sequential, forward-only data access.", .ExampleKey = ""}
        })

        AddWeek("Week 14 & 15 - Developing Data Driven Applications", New List(Of Topic) From {
            New Topic With {.Title = "Summarization", .Content = "Developing data-driven applications involves utilizing builders to construct view models from business objects and managing data through DataSets and DataAdapters. The process requires manipulating DataRows for record management while accounting for null values that introduce three-valued logic. Additionally, the topic covers synchronizing local changes to the database using the Update method and differentiating between local Identity columns and globally unique GUIDs.", .ExampleKey = ""}
        })

        AddWeek("Priests vs Evils Game", New List(Of Topic) From {
            New Topic With {.Title = "Game", .Content = "Click the button below to play the Priests vs Evils Game.", .ExampleKey = "PvEGame"}
        })

        AddWeek("Project - Employee Records Management System", New List(Of Topic) From {
            New Topic With {.Title = "System", .Content = "Click the button below to open the ERMS.", .ExampleKey = "CRUD"}
        })
        ' Populate the week ComboBox
        tscWeek.Items.Clear()
        tscWeek.Items.AddRange(Weeks.Keys.ToArray())

        ' Initial UI state
        homePnl.Visible = True
        tcTopics.Visible = False

        UpdateWeekNavigationButtons()
    End Sub

    ' Helper to add a week (keeps Form1_Load readable)
    Private Sub AddWeek(weekName As String, topics As List(Of Topic))
        If String.IsNullOrWhiteSpace(weekName) Then Throw New ArgumentException("weekName")
        Weeks.Add(weekName, topics)
    End Sub

    ' Home button
    Private Sub homeBttn_Click(sender As Object, e As EventArgs) Handles homeBttn.Click
        homePnl.Visible = True
        tcTopics.Visible = False
        tscWeek.SelectedIndex = -1
        UpdateWeekNavigationButtons()
    End Sub

    ' -------------------------
    ' Week selection
    ' -------------------------
    Private Sub tscWeek_SelectedIndexChanged(sender As Object, e As EventArgs) Handles tscWeek.SelectedIndexChanged
        If tscWeek.SelectedItem IsNot Nothing AndAlso tscWeek.SelectedIndex >= 0 Then
            homePnl.Visible = False
            tcTopics.Visible = True
            LoadWeek(tscWeek.SelectedItem.ToString())
        End If

        UpdateWeekNavigationButtons()
    End Sub

    ' -------------------------
    ' Load topics for a week
    ' -------------------------
    Private Sub LoadWeek(weekKey As String)
        tcTopics.TabPages.Clear()

        If String.IsNullOrWhiteSpace(weekKey) OrElse Not Weeks.ContainsKey(weekKey) Then
            Return
        End If

        For Each t As Topic In Weeks(weekKey)
            Dim tab = CreateTopicTab(t)
            tcTopics.TabPages.Add(tab)
        Next

        If tcTopics.TabPages.Count > 0 Then tcTopics.SelectedIndex = 0
    End Sub

    ' Create a TabPage for a topic (keeps LoadWeek tidy)
    Private Function CreateTopicTab(t As Topic) As TabPage
        Dim tab As New TabPage(t.Title)
        tab.Padding = New Padding(15)
        tab.AutoScroll = True
        tab.Tag = t

        ' Header label (top)
        Dim lbl As New Label With {
        .Text = t.Title,
        .Dock = DockStyle.Top,
        .Height = 50,
        .Font = New Font("Segoe UI", 14, FontStyle.Bold),
        .TextAlign = ContentAlignment.MiddleCenter,
        .ForeColor = Color.White,
        .BackColor = Color.FromArgb(41, 128, 185)
    }

        ' Show Example / Download button
        If t.Title.Contains("Orientation") Then
            ' Orientation → Download syllabus button
            Dim btn As New Button With {
            .Text = "Download Syllabus",
            .Height = 40,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 11, FontStyle.Bold),
            .BackColor = Color.FromArgb(41, 128, 185),
            .ForeColor = Color.White,
            .Dock = DockStyle.Bottom,
            .Tag = t
        }
            btn.FlatAppearance.BorderSize = 0
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 152, 219)

            AddHandler btn.Click, Sub()
                                      Dim saveDialog As New SaveFileDialog()
                                      saveDialog.Filter = "PDF Files|*.pdf"
                                      saveDialog.FileName = "Syllabus.pdf"
                                      If saveDialog.ShowDialog() = DialogResult.OK Then
                                          Dim syllabusPath As String = Application.StartupPath & "\Syllabus.pdf"
                                          If IO.File.Exists(syllabusPath) Then
                                              IO.File.Copy(syllabusPath, saveDialog.FileName, True)
                                              MessageBox.Show("Syllabus downloaded successfully!", "Download Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                          Else
                                              MessageBox.Show("Syllabus file not found in app folder.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                          End If
                                      End If
                                  End Sub

            tab.Controls.Add(btn)

        ElseIf Not String.IsNullOrWhiteSpace(t.ExampleKey) AndAlso ExampleFactory.ContainsKey(t.ExampleKey) Then
            ' Example exists → Show Example button
            Dim btn As New Button With {
            .Text = "Show",
            .Height = 40,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 11, FontStyle.Bold),
            .BackColor = Color.FromArgb(41, 128, 185),
            .ForeColor = Color.White,
            .Dock = DockStyle.Bottom,
            .Tag = t
        }
            btn.FlatAppearance.BorderSize = 0
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 152, 219)

            AddHandler btn.Click, Sub() ShowExample(t)
            tab.Controls.Add(btn)
        End If

        ' Outer panel for content
        Dim pnl As New Panel With {
        .Dock = DockStyle.Fill,
        .BackColor = Color.White
    }

        ' Inner panel to add margins
        Dim innerPnl As New Panel With {
        .Dock = DockStyle.Fill,
        .Padding = New Padding(50, 0, 50, 50)
    }

        ' Label for content
        Dim lblContent As New Label With {
        .Text = If(String.IsNullOrWhiteSpace(t.Content),
                  "(No content provided for this topic.)",
                  t.Content),
        .Dock = DockStyle.Fill,
        .Font = New Font("Segoe UI", 16, FontStyle.Regular),
        .ForeColor = Color.Black,
        .TextAlign = ContentAlignment.MiddleCenter,
        .AutoSize = False
    }

        innerPnl.Controls.Add(lblContent)
        pnl.Controls.Add(innerPnl)

        ' Add in correct order
        tab.Controls.Add(pnl) ' content in middle
        tab.Controls.Add(lbl) ' header on top

        Return tab
    End Function

    ' -------------------------
    ' Show example via factory
    ' -------------------------
    Private Sub ShowExample(t As Topic)
        If String.IsNullOrWhiteSpace(t.ExampleKey) OrElse Not ExampleFactory.ContainsKey(t.ExampleKey) Then
            MessageBox.Show("No example available for this topic.", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        ' Create the control for this example
        Dim exampleControl As UserControl = ExampleFactory(t.ExampleKey).Invoke()

        ' Create the form that will host it
        Dim exForm As New FormExample()
        exForm.LoadExample(exampleControl)

        ' Prevent maximizing the example window (disable full-screen/maximize)
        exForm.MaximizeBox = False
        exForm.FormBorderStyle = FormBorderStyle.FixedSingle

        ' Center relative to the main form
        exForm.StartPosition = FormStartPosition.Manual
        exForm.Location = New Point(
        Me.Location.X + (Me.Width - exForm.Width) \ 2,
        Me.Location.Y + (Me.Height - exForm.Height) \ 2)

        exForm.ShowDialog(Me)
    End Sub

    ' -------------------------
    ' Week Prev/Next navigation
    ' -------------------------
    Private Sub tsBtnPrev_Click(sender As Object, e As EventArgs) Handles tsBtnPrev.Click
        If tscWeek.SelectedIndex > 0 Then
            tscWeek.SelectedIndex -= 1
        End If
    End Sub

    Private Sub tsBtnNext_Click(sender As Object, e As EventArgs) Handles tsBtnNext.Click
        If tscWeek.SelectedIndex < tscWeek.Items.Count - 1 Then
            tscWeek.SelectedIndex += 1
        End If
    End Sub

    Private Sub UpdateWeekNavigationButtons()
        tsBtnPrev.Enabled = (tscWeek.SelectedIndex > 0)
        tsBtnNext.Enabled = (tscWeek.SelectedIndex >= 0 AndAlso tscWeek.SelectedIndex < tscWeek.Items.Count - 1)
    End Sub

    ' Study Now button on home
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If tscWeek.Items.Count > 0 Then
            tscWeek.SelectedIndex = 0
        End If
    End Sub

    Private Sub homePnl_Resize(sender As Object, e As EventArgs) Handles homePnl.Resize
        ' Scale the font based on panel width
        Dim scaleFactor As Single = homePnl.Width / 800.0F ' 800 = base width you designed for

        ' Adjust label font size (min 20, max 60)
        Dim newLabelFontSize As Single = Math.Max(20, Math.Min(60, 28 * scaleFactor))
        homeDisplay.Font = New Font(homeDisplay.Font.FontFamily, newLabelFontSize, FontStyle.Bold)

        ' Adjust button font size (min 10, max 20)
        Dim newButtonFontSize As Single = Math.Max(10, Math.Min(20, 12 * scaleFactor))
        Button1.Font = New Font(Button1.Font.FontFamily, newButtonFontSize, FontStyle.Bold)

        ' Resize button width/height proportionally
        Button1.Width = CInt(150 * scaleFactor)
        Button1.Height = CInt(40 * scaleFactor)

        ' Recenter everything
        homeDisplay.Left = (homePnl.Width - homeDisplay.Width) \ 2
        homeDisplay.Top = (homePnl.Height \ 2) - homeDisplay.Height - 20

        Button1.Left = (homePnl.Width - Button1.Width) \ 2
        Button1.Top = homeDisplay.Bottom + 30
    End Sub

End Class
