Imports System.Globalization
Imports System.Windows.Forms
Public Class WebForm1
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        '    ' Create a DataGridView to display the calendar
        '    Dim dgvCalendar As New DataGridView()
        '    dgvCalendar.Dock = DockStyle.Fill
        '    dgvCalendar.AutoGenerateColumns = False
        '    dgvCalendar.AllowUserToAddRows = False
        '    dgvCalendar.ReadOnly = True
        '    dgvCalendar.RowHeadersVisible = False
        '    dgvCalendar.ColumnHeadersVisible = False

        '    ' Add columns for the days of the week
        '    For Each day As DayOfWeek In [Enum].GetValues(GetType(DayOfWeek))
        '        Dim column As New DataGridViewTextBoxColumn()
        '        column.HeaderText = CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedDayName(day)
        '        column.Width = 50 ' Set column width
        '        dgvCalendar.Columns.Add(column)
        '    Next

        '    ' Set up the calendar dates
        '    Dim year As Integer = 2023 ' Specify the year
        '    Dim month As Integer = 12 ' Specify the month

        '    Dim daysInMonth As Integer = DateTime.DaysInMonth(year, month)
        '    Dim currentDate As New DateTime(year, month, 1)
        '    Dim currentColumn As Integer = 0

        '    ' Loop through the days of the month
        '    For day As Integer = 1 To daysInMonth
        '        ' Add a new row for the week if it's the start of the week
        '        If currentDate.DayOfWeek = DayOfWeek.Sunday AndAlso day <> 1 Then
        '            dgvCalendar.Rows.Add()
        '        End If

        '        ' Add the date to the calendar
        '        dgvCalendar.Rows(dgvCalendar.Rows.Count - 1).Cells(currentColumn).Value = day.ToString()

        '        ' Move to the next column
        '        currentColumn += 1
        '        If currentColumn = 7 Then
        '            currentColumn = 0
        '        End If

        '        ' Move to the next day
        '        currentDate = currentDate.AddDays(1)
        '    Next

        '    ' Add the DataGridView to the form
        '    Me.Controls.Add(dgvCalendar)
    End Sub
    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim dt As String = Request.Form(txtDate.UniqueID)
        ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Selected Date: " & dt & "');", True)
    End Sub

End Class
