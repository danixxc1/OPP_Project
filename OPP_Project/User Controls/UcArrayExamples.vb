Public Class UcArrayExamples
    Private Sub showMonthsBtn_Click(sender As Object, e As EventArgs) Handles showMonthsBtn.Click
        ' Create an array of months
        Dim months = {"January", "February", "March", "April", "May", "June",
                                  "July", "August", "September", "October", "November", "December"}

        ' Clear the ListBox first
        MonthsList.Items.Clear()

        ' Add each month to the ListBox
        For Each month As String In months
            MonthsList.Items.Add(month)
        Next
    End Sub

    Private Sub showDaysBtn_Click(sender As Object, e As EventArgs) Handles showDaysBtn.Click
        ' Array of days
        Dim days() As String = {"Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"}

        ' Clear ListBox before adding
        DaysList.Items.Clear()

        ' Add each day
        For Each day As String In days
            DaysList.Items.Add(day)
        Next
    End Sub
End Class
