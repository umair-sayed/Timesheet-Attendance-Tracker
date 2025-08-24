Imports System.Drawing
Public Class WebForm2
    Inherits Page

    Protected Sub Calendar1_DayRender(sender As Object, e As DayRenderEventArgs) Handles Calendar1.DayRender
        ' Logic to highlight specific days
        'If YourConditionToHighlight(e.Day.Date) Then
        '    e.Cell.BackColor = Color.Yellow ' Highlight color
        '    ' You can add more styling or actions for the highlighted days here
        'End If
        'If e.Day.Date < DateTime.Today.AddDays(-DateTime.Today.Day + 1) Then
        '    ' Fading the dates from the previous month by changing the ForeColor
        '    e.Cell.ForeColor = Color.Gray ' You can adjust the color to your preference
        '    ' You can also modify other visual aspects of these dates here
        'End If
        Dim selectedmonthfirstday As New Date(Calendar1.SelectedDate.Year, Calendar1.SelectedDate.Month, 1)
        If e.Day.Date < selectedmonthfirstday Then
            e.Cell.ForeColor = Color.Gray
            ' Fading the dates from the previous month by changing the ForeColor
        End If
    End Sub

    Private Function YourConditionToHighlight(dateToCheck As Date) As Boolean
        ' Define your condition to highlight specific days
        ' For instance:
        ' Return True if the date matches the condition to be highlighted, else False
        ' Example: Return True if the date is a weekend
        Return False 'dateToCheck.DayOfWeek = DayOfWeek.Saturday Or dateToCheck.DayOfWeek = DayOfWeek.Sunday
    End Function
End Class
'