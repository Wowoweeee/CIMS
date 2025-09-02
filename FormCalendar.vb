Imports System.IO

Public Class FormCalendar

    ' Declare sticky note components
    Private stickyNotePanel As Panel
    Private stickyNoteTextBox As TextBox
    Private closeButton As Button

    ' File path to save the content
    Private Const filePath As String = "C:\Users\HP\Desktop\CalendarEvents.txt"

    ' Timer to delay saving the content
    Private WithEvents saveTimer As New Timer()
    Private Const SaveDelay As Integer = 1000 ' 1 second delay (1000 milliseconds)

    ' Flag to prevent the initial timer start before the form is fully loaded
    Private isFormLoaded As Boolean = False

    Public Sub New()
        InitializeComponent()

        ' Initialize the timer after the form is fully loaded
        AddHandler Me.Load, AddressOf FormCalendar_Load
    End Sub

    Private Sub FormCalendar_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If isFormLoaded Then Exit Sub ' Prevent double loading

        isFormLoaded = True
        saveTimer.Interval = SaveDelay

        ' Get the currently selected date from the calendar
        Dim selectedDate As Date = MonthCalendar1.SelectionStart
        Dim notifications As New List(Of String)

        ' Weekly Notification - Every Friday
        If selectedDate.DayOfWeek = DayOfWeek.Friday Then
            notifications.Add("• Weekly Reminder: Regular evaluations or activities are scheduled.")
        End If

        ' School Year Start or End
        If selectedDate.Month = 6 And selectedDate.Day <= 7 Then
            notifications.Add("• School Year Start: Ensure all startup protocols are in place.")
        ElseIf selectedDate.Month = 3 And selectedDate.Day >= 15 Then
            notifications.Add("• School Year End: Final assessments and closing procedures.")
        End If

        ' Post-Vacation Check
        If selectedDate.Month = 12 And selectedDate.Day >= 15 Then
            notifications.Add("• Post-Holiday Reminder: Health and wellness checks recommended.")
        End If

        ' Quarterly Assessment
        If selectedDate.Month Mod 3 = 0 And selectedDate.Day <= 7 Then
            notifications.Add("• Quarterly Review: Time for scheduled monitoring and reporting.")
        End If

        ' Monthly Reminder
        If selectedDate.DayOfWeek = DayOfWeek.Monday Then
            notifications.Add("• Monthly Start: Begin evaluations and task reviews.")
        End If

        ' Health Examination
        If selectedDate.Month = 10 And selectedDate.Day = 1 Then
            notifications.Add("• Health Examination: Annual health assessments scheduled.")
        End If

        ' Emergency / Unannounced Event
        If selectedDate.DayOfWeek = DayOfWeek.Sunday Then
            notifications.Add("• Emergency Advisory: Be alert for unannounced or emergency events.")
        End If

        If notifications.Count > 0 Then
            MessageBox.Show(String.Join(vbCrLf, notifications), "Event Notifications", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

        LoadHolidays()
        LoadRichTextBoxContent()

    End Sub



    Private Sub RichTextBox1_TextChanged(sender As Object, e As EventArgs) Handles RichTextBox1.TextChanged
        ' Only start the timer if the form is fully loaded
        If isFormLoaded Then
            ' Restart the timer every time the text changes
            saveTimer.Stop()
            saveTimer.Start()
        End If
    End Sub

    Private Sub saveTimer_Tick(sender As Object, e As EventArgs) Handles saveTimer.Tick
        ' Save the content to the file when the timer ticks
        SaveRichTextBoxContent()
        saveTimer.Stop() ' Stop the timer until the next text change
    End Sub

    Private Sub SaveRichTextBoxContent()
        Try
            ' Save the content of the RichTextBox to the specified file
            File.WriteAllText(filePath, RichTextBox1.Text)
        Catch ex As Exception
            MessageBox.Show("Error saving the file: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadRichTextBoxContent()
        Try
            ' Load the content from the file into the RichTextBox
            If File.Exists(filePath) Then
                RichTextBox1.Text = File.ReadAllText(filePath)
            End If
        Catch ex As Exception
            MessageBox.Show("Error loading the file: " & ex.Message)
        End Try
    End Sub


    Private Sub MakeLabelEditable(label As Label)
        ' Create a new TextBox with the same properties as the label
        Dim textBox As New TextBox With {
            .Text = label.Text,
            .Location = label.Location,
            .Size = label.Size,
            .Font = label.Font,
            .BorderStyle = BorderStyle.None
        }

        ' Add the TextBox to the form
        Me.Controls.Add(textBox)

        ' Remove the label
        Me.Controls.Remove(label)

        ' Focus on the TextBox so the user can start typing
        textBox.Focus()

        ' When the TextBox loses focus, replace it with the label again
        AddHandler textBox.Leave, Sub(sender As Object, e As EventArgs)
                                      ' Update the label text with the new text from TextBox
                                      label.Text = textBox.Text

                                      ' Remove the TextBox
                                      Me.Controls.Remove(textBox)

                                      ' Add the label back
                                      Me.Controls.Add(label)
                                  End Sub
    End Sub

    ' Event handler for Label2 (and others like Label11, Label5, etc.)
    Private Sub Label2_Click(sender As Object, e As EventArgs)
        MakeLabelEditable(Label2)
    End Sub

    Private Sub Label11_Click(sender As Object, e As EventArgs)
        MakeLabelEditable(Label11)
    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs)
        MakeLabelEditable(Label5)
    End Sub

    Private Sub Label9_Click(sender As Object, e As EventArgs)
        MakeLabelEditable(Label9)
    End Sub

    Private Sub Label7_Click(sender As Object, e As EventArgs)
        MakeLabelEditable(Label7)
    End Sub

    Private Sub Label13_Click(sender As Object, e As EventArgs)
        MakeLabelEditable(Label13)
    End Sub

    Private Sub Label17_Click(sender As Object, e As EventArgs)
        MakeLabelEditable(Label17)
    End Sub

    Private Sub Label26_Click(sender As Object, e As EventArgs)
        MakeLabelEditable(Label26)
    End Sub

    Private Sub Label24_Click(sender As Object, e As EventArgs)
        MakeLabelEditable(Label24)
    End Sub

    Private Sub Label22_Click(sender As Object, e As EventArgs)
        MakeLabelEditable(Label22)
    End Sub

    Private Sub Label20_Click(sender As Object, e As EventArgs)
        MakeLabelEditable(Label20)
    End Sub

    Private Sub Label18_Click(sender As Object, e As EventArgs)
        MakeLabelEditable(Label18)
    End Sub

    Private Sub Label12_Click(sender As Object, e As EventArgs)
        MakeLabelEditable(Label12)
    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs)
        MakeLabelEditable(Label3)

    End Sub

    Private Sub Label36_Click(sender As Object, e As EventArgs)
        MakeLabelEditable(Label3)

    End Sub
    Private currentDate As Date = Date.Now
    Private holidays As New Dictionary(Of Date, (Name As String, BackColor As Color, ForeColor As Color))

    ' Define a structure to hold holiday information
    ' Define the Holiday structure (put this at the top of your form/module/class)
    Public Structure Holiday
        Public Month As Integer
        Public Day As Integer
        Public Name As String

        Public Sub New(m As Integer, d As Integer, n As String)
            Month = m
            Day = d
            Name = n
        End Sub
    End Structure

    Private Sub LoadHolidays()
        Dim baseHolidays As New List(Of Holiday) From {
        New Holiday(1, 1, "New Year's Day (Global/PH)"),
        New Holiday(2, 14, "Valentine's Day (Global)"),
        New Holiday(2, 25, "EDSA People Power Anniversary (PH)"),
        New Holiday(3, 8, "International Women's Day (Global)"),
        New Holiday(4, 9, "Araw ng Kagitingan / Day of Valor (PH)"),
        New Holiday(4, 22, "Earth Day (Global)"),
        New Holiday(5, 1, "Labor Day (Global/PH)"),
        New Holiday(6, 12, "Independence Day (Philippines)"),
        New Holiday(8, 21, "Ninoy Aquino Day (PH)"),
        New Holiday(8, 26, "National Heroes Day (PH)"),
        New Holiday(11, 1, "All Saints' Day (PH)"),
        New Holiday(11, 2, "All Souls' Day (PH)"),
        New Holiday(11, 30, "Bonifacio Day (PH)"),
        New Holiday(12, 8, "Feast of the Immaculate Conception (PH)"),
        New Holiday(12, 24, "Christmas Eve (PH)"),
        New Holiday(12, 25, "Christmas Day (Global/PH)"),
        New Holiday(12, 30, "Rizal Day (PH)"),
        New Holiday(12, 31, "New Year's Eve (Global/PH)"),
        New Holiday(1, 15, "Health Assessments (School)"),
        New Holiday(6, 15, "Height & Weight Measurement - Start of School Year"),
        New Holiday(3, 20, "Height & Weight Measurement - End of School Year"),
        New Holiday(6, 20, "Vision Testing (School)"),
        New Holiday(6, 5, "Rapid Classroom Inspection (School)"),
        New Holiday(3, 10, "Health Education (Quarter 1)"),
        New Holiday(6, 10, "Health Education (Quarter 2)"),
        New Holiday(9, 10, "Health Education (Quarter 3)"),
        New Holiday(12, 10, "Health Education (Quarter 4)"),
        New Holiday(7, 1, "First Aid Management (Emergency)"),
        New Holiday(9, 15, "Emergency Drill (School)")
    }

        Dim startYear As Integer = 2020
        Dim endYear As Integer = 2050

        For year As Integer = startYear To endYear
            For Each h In baseHolidays
                Dim holidayDate As New Date(year, h.Month, h.Day)
                If Not holidays.ContainsKey(holidayDate) Then
                    holidays.Add(holidayDate, (h.Name, Color.LightSkyBlue, Color.White))
                End If
            Next
        Next
    End Sub




    Private Sub PanelCalendar_Paint(sender As Object, e As PaintEventArgs) Handles PanelCalendar.Paint
        Dim g As Graphics = e.Graphics ' Initialize Graphics first
        g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit

        ' Set base fonts and brushes
        Dim headerFont As New Font("Arial", 12, FontStyle.Bold)
        Dim dayFont As New Font("Arial", 10, FontStyle.Bold)
        Dim brush As New SolidBrush(Color.Black)
        Dim headerBrush As New SolidBrush(Color.DarkBlue)
        Dim linePen As New Pen(Color.Gray, 1)

        ' Panel dimensions
        Dim panelWidth As Integer = PanelCalendar.Width
        Dim panelHeight As Integer = PanelCalendar.Height

        ' Calendar cell dimensions
        Dim cellWidth As Integer = panelWidth \ 7
        Dim cellHeight As Integer = (panelHeight - 40) \ 7 ' Leave space for header

        ' Draw header (Month & Year)
        Dim headerText As String = $"{currentDate:MMMM yyyy}"
        Dim headerSize As SizeF = g.MeasureString(headerText, headerFont)
        Dim headerX As Integer = (panelWidth - CInt(headerSize.Width)) \ 2
        g.DrawString(headerText, headerFont, headerBrush, headerX, 10)

        ' Offset calendar grid below header
        Dim calendarStartY As Integer = CInt(headerSize.Height) + 20

        ' Draw day headers (Sun-Sat)
        Dim daysOfWeek() As String = {"Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat"}
        For i As Integer = 0 To 6
            Dim dayTextSize As SizeF = g.MeasureString(daysOfWeek(i), dayFont)
            Dim dayTextX As Integer = (i * cellWidth) + (cellWidth - CInt(dayTextSize.Width)) \ 2
            g.DrawString(daysOfWeek(i), dayFont, headerBrush, dayTextX, calendarStartY)
        Next

        ' Adjust Y position for days
        calendarStartY += cellHeight

        ' Get first day of the month
        Dim firstDayOfMonth As Date = New Date(currentDate.Year, currentDate.Month, 1)
        Dim daysInMonth As Integer = DateTime.DaysInMonth(currentDate.Year, currentDate.Month)
        Dim startDay As Integer = CInt(firstDayOfMonth.DayOfWeek)

        ' Draw container around the calendar
        Dim containerPen As New Pen(Color.Black, 2)
        Dim containerX As Integer = 0
        Dim containerY As Integer = calendarStartY
        Dim containerWidth As Integer = panelWidth
        Dim containerHeight As Integer = (Math.Ceiling((daysInMonth + startDay) / 7.0) * cellHeight)
        g.DrawRectangle(containerPen, containerX, containerY, containerWidth, containerHeight)

        ' Start positioning for first day
        Dim currentX As Integer = startDay * cellWidth
        Dim currentY As Integer = calendarStartY

        ' Draw the calendar days
        For day As Integer = 1 To daysInMonth
            Dim currentDay As Date = New Date(currentDate.Year, currentDate.Month, day)

            ' Check if the current day is a holiday
            If holidays.ContainsKey(currentDay) Then
                Dim holidayColor As Color = holidays(currentDay).Item2
                Dim holidayBrush As New SolidBrush(holidayColor)
                g.FillRectangle(holidayBrush, currentX, currentY, cellWidth, cellHeight)
            End If

            ' Draw the day number
            Dim dayText As String = day.ToString()
            Dim dayTextSize As SizeF = g.MeasureString(dayText, dayFont)
            Dim dayTextX As Integer = currentX + (cellWidth - CInt(dayTextSize.Width)) \ 2
            Dim dayTextY As Integer = currentY + 5
            g.DrawString(dayText, dayFont, brush, dayTextX, dayTextY)

            ' Draw holiday name if exists
            If holidays.ContainsKey(currentDay) Then
                Dim holidayName As String = holidays(currentDay).Item1
                Dim holidayFont As New Font("Arial", 8, FontStyle.Bold)
                Dim format As New StringFormat()
                format.Alignment = StringAlignment.Center
                format.LineAlignment = StringAlignment.Center
                Dim textRect As New RectangleF(currentX + 2, currentY + cellHeight \ 2, cellWidth - 4, cellHeight \ 2)

                ' Reduce font size if text is too long
                While g.MeasureString(holidayName, holidayFont).Width > textRect.Width AndAlso holidayFont.Size > 6
                    holidayFont = New Font("Arial", holidayFont.Size - 1, FontStyle.Bold)
                End While

                g.DrawString(holidayName, holidayFont, brush, textRect, format)
            End If

            ' Draw the cell border
            g.DrawRectangle(linePen, currentX, currentY, cellWidth, cellHeight)

            ' Move to the next cell
            currentX += cellWidth
            If currentX >= panelWidth Then
                currentX = 0
                currentY += cellHeight
            End If
        Next
    End Sub


    ' Handle "Next" button click to navigate to the next month
    Private Sub btnCalendarNext_Click(sender As Object, e As EventArgs) Handles btnCalendarNext.Click
        currentDate = currentDate.AddMonths(1)
        PanelCalendar.Invalidate()
    End Sub

    ' Handle "Previous" button click to navigate to the previous month
    Private Sub btnCalendarPrevious_Click(sender As Object, e As EventArgs) Handles btnCalendarPrevious.Click
        currentDate = currentDate.AddMonths(-1)
        PanelCalendar.Invalidate()
    End Sub
    Private Sub TabControl2_DrawItem(sender As Object, e As DrawItemEventArgs) Handles TabControl1.DrawItem
        ' Get the selected tab index
        Dim selectedIndex As Integer = e.Index

        ' Define the color for the selected tab and the unselected tab
        Dim selectedColor As Brush = New SolidBrush(Color.FromArgb(1, 53, 111)) ' Background color for selected tab
        Dim unselectedColor As Brush = New SolidBrush(Color.White) ' Background color for unselected tab
        Dim selectedTextColor As Brush = New SolidBrush(Color.White) ' Text color for selected tab
        Dim unselectedTextColor As Brush = New SolidBrush(Color.Black) ' Text color for unselected tab

        ' Check if the current tab is selected
        If selectedIndex = TabControl1.SelectedIndex Then
            ' Highlight the selected tab with a custom background color and white text
            e.Graphics.FillRectangle(selectedColor, e.Bounds)
            e.Graphics.DrawString(TabControl1.TabPages(selectedIndex).Text, e.Font, selectedTextColor, e.Bounds.X + 10, e.Bounds.Y + 5)
        Else
            ' Fill unselected tabs with the default background color and black text
            e.Graphics.FillRectangle(unselectedColor, e.Bounds)
            e.Graphics.DrawString(TabControl1.TabPages(selectedIndex).Text, e.Font, unselectedTextColor, e.Bounds.X + 10, e.Bounds.Y + 5)
        End If
    End Sub


    Private Sub TabControl1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles TabControl1.SelectedIndexChanged
        ' Force the TabControl to redraw when the selected index changes
        TabControl1.Invalidate()
    End Sub

    Private Sub FormCalendar_Load_1(sender As Object, e As EventArgs) Handles MyBase.Load
        TabControl1.DrawMode = TabDrawMode.OwnerDrawFixed
    End Sub
    Private Sub PanelClass_Paint(sender As Object, e As PaintEventArgs) Handles PanelClass.Paint
        Dim startDate As Date = #8/10/2024# ' Start of the school year
        Dim totalSchoolDays As Integer = 209 ' Actual school days in the Philippines (excluding weekends and holidays)

        ' Compute the total number of days including weekends
        Dim currentDate As Date = startDate
        Dim count As Integer = 0

        While count < totalSchoolDays
            If currentDate.DayOfWeek <> DayOfWeek.Saturday AndAlso currentDate.DayOfWeek <> DayOfWeek.Sunday Then
                count += 1
            End If
            currentDate = currentDate.AddDays(1)
        End While

        Dim endDate As Date = currentDate.AddDays(-1) ' Adjust to correct end date

        ' Artistic design elements
        Dim bgColor As Color = Color.LightBlue
        Dim textColor As Brush = Brushes.DarkBlue
        Dim titleFont As New Font("Arial", 14, FontStyle.Bold)
        Dim infoFont As New Font("Arial", 12, FontStyle.Regular)

        ' Fill background
        e.Graphics.Clear(bgColor)

        ' Draw header
        e.Graphics.DrawString("School Calendar Overview", titleFont, textColor, New Point(10, 10))

        ' Display dates with proper spacing
        Dim yPos As Integer = 40
        Dim lineSpacing As Integer = 25
        Dim displayText As String() = {
            $"Start Date: {startDate.ToLongDateString()}",
            $"End Date: {endDate.ToLongDateString()}",
            $"Total School Days: {totalSchoolDays}"
        }

        For Each line As String In displayText
            e.Graphics.DrawString(line, infoFont, textColor, New Point(10, yPos))
            yPos += lineSpacing
        Next

        ' Add decorative border
        Using borderPen As New Pen(Color.DarkBlue, 3)
            e.Graphics.DrawRectangle(borderPen, New Rectangle(5, 5, PanelClass.Width - 10, PanelClass.Height - 10))
        End Using
    End Sub


End Class
