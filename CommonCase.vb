Imports MySql.Data.MySqlClient
Imports System.Drawing.Printing
Imports System.Globalization
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.ListView

Public Class Commoncase
    Private connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
    Private casesData As DataTable ' Declare casesData at the class level

    Public Sub New()
        InitializeComponent() ' Ensure form components are initialized
    End Sub

    Private Sub FormViewCases_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim currentMonth As Integer = Date.Now.Month
        Dim currentYear As Integer = DateTime.Now.Year
        Dim schoolYearStart As Integer = If(currentMonth < 6, currentYear - 1, currentYear)
        Dim schoolYearEnd As Integer = schoolYearStart + 1
        Dim schoolYearRange As String = $"{schoolYearStart}-{schoolYearEnd}"

        ' Clear and add school year periods
        comboBoxPeriod.Items.Clear()
        comboBoxPeriod.Items.Add(schoolYearRange)
        comboBoxPeriod.Items.Add("Monthly")
        comboBoxPeriod.Items.Add("Weekly")

        ' Add past and future school years (adjust range as needed)
        For year As Integer = schoolYearStart - 2 To schoolYearStart + 5
            comboBoxPeriod.Items.Add($"{year}-{year + 1}")
        Next

        ' ✅ Move this selection block AFTER all Items have been added
        If comboBoxPeriod.Items.Contains(schoolYearRange) Then
            comboBoxPeriod.SelectedItem = schoolYearRange
        ElseIf comboBoxPeriod.Items.Contains("Annual") Then
            comboBoxPeriod.SelectedItem = "Annual"
        End If

        ' Continue the rest of your code...
        UpdatePictureBoxForSelectedPeriod()

        ' TabControl setup
        Dim tabControls() As TabControl = {TabControl1, TabControl2, TabControl3, TabControl4, TabControl5,
                                       TabControl6, TabControl7, TabControl8, TabControl9, TabControl10,
                                       TabControl11, TabControl12}

        For Each tab As TabControl In tabControls
            tab.SelectedIndex = 0
            tab.DrawMode = TabDrawMode.OwnerDrawFixed
            tab.Invalidate()
        Next

        ' ComboBox appearance
        ComboBox1.Font = New Font("Segoe UI", 9.75, FontStyle.Regular)
        ComboBox1.Size = New Size(120, 50)
        comboBoxPeriod.Size = New Size(100, 50)

        ' Add items to ComboBox1
        ComboBox1.Items.Clear()
        ComboBox1.Items.AddRange({
        "Common Cases", "Abdominal Pain", "Allergies", "Colds", "Cough",
        "Difficulty of Breathing", "Dysmenorrhea", "Fever", "Headache",
        "Toothache", "Wounds", "Case Details"
    })

        ComboBox1.SelectedIndex = 0
    End Sub

    ' Function to check if the selected period has data
    Private Function IsYearDataAvailable(selectedYear As Integer, selectedPeriod As String) As Boolean
        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()
                Dim query As String

                ' Check based on the period selected
                If selectedPeriod = "Weekly" Then
                    query = "SELECT COUNT(*) FROM consultation WHERE visitDate >= CURDATE() - INTERVAL 7 DAY"
                ElseIf selectedPeriod = "Monthly" Then
                    query = "SELECT COUNT(*) FROM consultation WHERE visitDate >= CURDATE() - INTERVAL 1 MONTH"
                ElseIf selectedPeriod = "Annual" Then
                    query = "SELECT COUNT(*) FROM consultation WHERE visitDate LIKE @Year"
                ElseIf selectedPeriod.Contains("-") Then
                    ' For year-range periods, check the start year
                    query = "SELECT COUNT(*) FROM consultation WHERE visitDate LIKE @Year"
                Else
                    ' Fallback case for any unknown period (shouldn't hit here)
                    Return False
                End If

                Using command As New MySqlCommand(query, connection)
                    If selectedPeriod.Contains("-") Then
                        command.Parameters.AddWithValue("@Year", selectedYear & "%")
                    ElseIf selectedPeriod = "Annual" Then
                        command.Parameters.AddWithValue("@Year", selectedYear & "%")
                    End If

                    Dim result = Convert.ToInt32(command.ExecuteScalar())
                    Return result > 0
                End Using
            End Using
        Catch ex As Exception
            ' If an error occurs, return False without showing a message
            Return False
        End Try
    End Function
    Private Sub comboBoxPeriod_SelectedIndexChanged(sender As Object, e As EventArgs) Handles comboBoxPeriod.SelectedIndexChanged
        UpdatePictureBoxForSelectedPeriod() ' Call the method whenever the selected index changes
    End Sub

    Private Sub UpdatePictureBoxForSelectedPeriod()
        If comboBoxPeriod.SelectedItem IsNot Nothing Then
            Dim selectedPeriod As String = comboBoxPeriod.SelectedItem.ToString()
            Dim selectedYear As Integer
            Dim dateText As String = ""

            ' Define the current school year start
            Dim currentYear As Integer = DateTime.Now.Year
            Dim schoolYearStart As Integer = If(DateTime.Now.Month >= 6, currentYear, currentYear - 1)
            Dim schoolYearRange As String = $"{schoolYearStart}-{schoolYearStart + 1}"

            ' Determine the selected year or range
            If selectedPeriod.Contains("-") Then
                ' This is a specific school year range (e.g., 2024-2025)
                selectedYear = Convert.ToInt32(selectedPeriod.Split("-"c)(0))
                dateText = $"Period: {selectedPeriod}"
            ElseIf selectedPeriod = "Weekly" Then
                ' This is a weekly period
                Dim startOfWeek As DateTime = DateTime.Now.AddDays(-(CInt(DateTime.Now.DayOfWeek) - 1))
                Dim endOfWeek As DateTime = startOfWeek.AddDays(6)
                dateText = $"Week: {startOfWeek:MMM dd, yyyy} - {endOfWeek:MMM dd, yyyy}"
                selectedYear = schoolYearStart ' Set the year to the current school year
            ElseIf selectedPeriod = "Monthly" Then
                ' This is a monthly period
                Dim startOfMonth As DateTime = New DateTime(DateTime.Now.Year, DateTime.Now.Month, 1)
                Dim endOfMonth As DateTime = startOfMonth.AddMonths(1).AddDays(-1)
                dateText = $"Month: {startOfMonth:MMM dd, yyyy} - {endOfMonth:MMM dd, yyyy}"
                selectedYear = schoolYearStart ' Set the year to the current school year
            ElseIf selectedPeriod = "Annual" Then
                ' This is an annual period (school year)
                dateText = $"School Year: {schoolYearRange}"
                selectedYear = schoolYearStart ' Set the year to the current school year
            End If

            lblDateDisplay.Text = dateText

            ' Automatically refresh without checking if data is available
            RefreshPanelsAndFetchData(selectedPeriod)
            PanelInformation.Invalidate()
            PanelInformation3.Invalidate()

            ' Ensure FetchCaseDetailsData uses the correct year based on the selected period
            FetchCaseDetailsData(selectedPeriod, selectedYear)
        End If
    End Sub

    Private Sub SetupTabControl()
        ' Set the TabControl1 background color to white
        TabControl1.BackColor = Color.White
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Select Case ComboBox1.SelectedItem.ToString()
            Case "Common Cases"
                ' Make sure TabControl1 shows its first page (that contains TabControl12)
                TabControl1.SelectedIndex = 0 ' or use the specific index of the page where TabControl12 is placed

                ' Ensure TabPages are inside TabControl12 only (DO NOT add TabPage33 to TabControl1)
                If Not TabControl12.TabPages.Contains(TabPage33) Then
                    TabControl12.TabPages.Add(TabPage33)
                End If

                If Not TabControl12.TabPages.Contains(TabPage34) Then
                    TabControl12.TabPages.Add(TabPage34)
                End If

                ' Select the correct tab
                TabControl12.SelectedTab = TabPage33

                ' Make everything visible
                PanelAllStudentAndEmployeeWithCases.Visible = True
                TabControl12.Visible = True
                TabControl12.BringToFront()





            Case "Abdominal Pain"
                TabControl1.SelectedTab = TabControl2.Parent
                TabControl2.SelectedTab = TabPage13

            Case "Allergies"
                TabControl1.SelectedTab = TabControl3.Parent
                TabControl3.SelectedTab = TabPage15

            Case "Colds"
                TabControl1.SelectedTab = TabControl4.Parent
                TabControl4.SelectedTab = TabPage17

            Case "Cough"
                TabControl1.SelectedTab = TabControl5.Parent
                TabControl5.SelectedTab = TabPage19

            Case "Difficulty of Breathing"
                TabControl1.SelectedTab = TabControl6.Parent
                TabControl6.SelectedTab = TabPage21

            Case "Dysmenorrhea"
                TabControl1.SelectedTab = TabControl7.Parent
                TabControl7.SelectedTab = TabPage23

            Case "Fever"
                TabControl1.SelectedTab = TabControl8.Parent
                TabControl8.SelectedTab = TabPage25

            Case "Headache"
                TabControl1.SelectedTab = TabControl9.Parent
                TabControl9.SelectedTab = TabPage27

            Case "Toothache"
                TabControl1.SelectedTab = TabControl10.Parent
                TabControl10.SelectedTab = TabPage29

            Case "Wounds"
                TabControl1.SelectedTab = TabControl11.Parent
                TabControl11.SelectedTab = TabPage31

            Case "Case Details"
                TabControl1.SelectedTab = TabPage12
                PanelDisplayCasesWithCaseDetails.Visible = True
        End Select
    End Sub






    Private Sub PopulateCasesTable(dt As DataTable)
        ' Clear previous data
        PanelAllStudentAndEmployeeWithCases.Invalidate()
        PanelAllStudentAndEmployeeWithCases.AutoScroll = True
        PanelAllStudentAndEmployeeWithCases.VerticalScroll.Visible = True
        ' Store data for painting
        PanelAllStudentAndEmployeeWithCases.Tag = dt
    End Sub




    Private messageDisplayed As Boolean = False





    Private Sub DisplayAllCountslWithCasesPanel(selectedPeriod As String)
        Dim query As String = ""
        Dim selectedYear As Integer

        ' Determine the CasesYear based on selectedPeriod
        If selectedPeriod.Contains("-") Then
            ' For school year format like "2024-2025", pick the starting year
            selectedYear = Convert.ToInt32(selectedPeriod.Split("-"c)(0))
        ElseIf selectedPeriod = "Annual" Then
            selectedYear = DateTime.Now.Year
        ElseIf selectedPeriod = "Monthly" Or selectedPeriod = "Weekly" Then
            selectedYear = DateTime.Now.Year ' Simplified logic (optional: add month/week filtering if needed)
        Else
            selectedYear = DateTime.Now.Year ' Default fallback
        End If

        query = "SELECT GradeSec, 
        SUM(CASE WHEN AbdominalPain IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) AS AbdominalPain,
        SUM(CASE WHEN Allergies IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) AS Allergies,
        SUM(CASE WHEN Colds IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) AS Colds,
        SUM(CASE WHEN Cough IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) AS Cough,
        SUM(CASE WHEN DifficultyOfBreathing IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) AS DifficultyOfBreathing,
        SUM(CASE WHEN Dysmenorrhea IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) AS Dysmenorrhea,
        SUM(CASE WHEN Fever IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) AS Fever,
        SUM(CASE WHEN Headache IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) AS Headache,
        SUM(CASE WHEN Toothache IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) AS Toothache,
        SUM(CASE WHEN Wounds IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) AS Wounds
        FROM consultation
        WHERE CasesYear = @selectedYear
        AND StudentPatientID IS NOT NULL AND EmployeePatientID IS NULL
        GROUP BY GradeSec
        ORDER BY 
            CASE 
                WHEN GradeSec = 'K-1' THEN 1
                WHEN GradeSec = 'K-2' THEN 2
                WHEN GradeSec = 'J-7' THEN 3
                WHEN GradeSec = 'J-8' THEN 4
                WHEN GradeSec = 'J-9' THEN 5
                WHEN GradeSec = 'J-10' THEN 6
                WHEN GradeSec = 'S-11' THEN 7
                WHEN GradeSec = 'S-12' THEN 8
                ELSE 100
            END,
            CAST(GradeSec AS UNSIGNED) ASC"

        ' Execute query
        Dim dt As New DataTable()
        Using conn As New MySqlConnection("server=localhost;userid=root;password=-gold123456789;database=XavierAcademy")
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@selectedYear", selectedYear)
                Dim adapter As New MySqlDataAdapter(cmd)
                adapter.Fill(dt)
            End Using
        End Using

        ' Populate the table with data
        PopulateCasesTable(dt)
    End Sub



    Private Sub PanelAllStudentAndEmployeeWithCases_Paint(sender As Object, e As PaintEventArgs) Handles PanelAllStudentAndEmployeeWithCases.Paint
        Dim g = e.Graphics
        Dim font As New Font("Arial", 9, FontStyle.Regular)
        Dim headerFont As New Font("Arial", 9, FontStyle.Bold)
        Dim brush As New SolidBrush(Color.Black)
        Dim pen As New Pen(Color.Black)

        Dim headers = {"Grade Level", "Abdominal Pain", "Allergies", "Colds", "Cough", "Breathing", "Dysmenorrhea", "Fever", "Headache", "Toothache", "Wounds"}
        Dim xPositions = {10, 100, 210, 295, 350, 420, 500, 620, 690, 766, 850}

        ' Increased yPosition to move the table downward
        Dim yPosition = 60
        Dim rowHeight = 25

        ' Draw headers
        For i = 0 To headers.Length - 1
            g.DrawString(headers(i), headerFont, brush, xPositions(i), yPosition)
        Next
        yPosition += rowHeight
        g.DrawLine(pen, 10, yPosition - 5, 1150, yPosition - 5)

        ' Retrieve stored data
        Dim dt As DataTable = TryCast(PanelAllStudentAndEmployeeWithCases.Tag, DataTable)

        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            ' Display table data
            For Each row As DataRow In dt.Rows
                For i = 0 To headers.Length - 1
                    g.DrawString(row(i).ToString(), font, brush, xPositions(i), yPosition)
                Next
                yPosition += rowHeight
                g.DrawLine(pen, 10, yPosition - 5, 1150, yPosition - 5)
            Next
        Else
            ' Display "No Information" if there's no data
            Dim noInfoFont As New Font("Arial", 20, FontStyle.Bold)
            Dim noInfoBrush As New SolidBrush(Color.Red)
            Dim textSize As SizeF = g.MeasureString("No Information", noInfoFont)
            Dim textX As Integer = (PanelAllStudentAndEmployeeWithCases.Width - textSize.Width) / 2
            Dim textY As Integer = (PanelAllStudentAndEmployeeWithCases.Height - textSize.Height) / 2 + 20 ' Lowered message position
            g.DrawString("No Information", noInfoFont, noInfoBrush, textX, textY)
        End If
    End Sub










    Private Sub PanelInformation_Paint(sender As Object, e As PaintEventArgs) Handles PanelInformation.Paint
        Dim g = e.Graphics
        Dim font As New Font("Arial", 7, FontStyle.Bold)
        Dim brush As New SolidBrush(Color.Black)

        ' Sample data
        Dim selectedPeriod = If(comboBoxPeriod.SelectedItem IsNot Nothing, comboBoxPeriod.SelectedItem.ToString, "N/A")
        Dim currentDate = Date.Now.ToString("MMMM dd, yyyy")
        Dim totalCases = GetTotalCasesForPeriod(selectedPeriod)
        Dim totalCasesStudent = GetTotalCasesStudentForPeriod(selectedPeriod)
        Dim mostCommonIssue = GetMostCommonIssue(selectedPeriod)
        Dim mostCommonIssueStudent = GetMostCommonIssueStudent(selectedPeriod) ' Get issue for students only
        Dim lastUpdated = Date.Now.ToString("MMM dd, yyyy hh:mm tt")

        ' Set initial position
        Dim yPosition = 10

        ' Draw text on the panel with NO extra spacing
        Dim info = {
        $"Selected Period: {selectedPeriod}",
        $"Current Date: {currentDate}",
        $"Total Cases(Student & Employee): {totalCases}",
        $"Total Cases Student: {totalCasesStudent}",
        $"Most Common Issue: {mostCommonIssue}",
        $"Most Common Issue (Student): {mostCommonIssueStudent}", ' Added this line
        $"Last Updated: {lastUpdated}"
    }

        For Each line In info
            g.DrawString(line, font, brush, 10, yPosition)
            yPosition += 14 ' Adjusted for tight spacing
        Next
    End Sub
    ' Dummy GetDateRange function (Modify this according to your period logic)
    Private Function GetDateRange(selectedPeriod As String) As (Date, Date)
        Dim startDate As Date
        Dim endDate As Date

        Select Case selectedPeriod
            Case "Weekly"
                startDate = DateTime.Now.AddDays(-CInt(DateTime.Now.DayOfWeek) + 1) ' Start of this week (Monday)
                endDate = startDate.AddDays(6) ' End of this week (Sunday)

            Case "Monthly"
                startDate = New DateTime(DateTime.Now.Year, DateTime.Now.Month, 1) ' 1st day of the month
                endDate = startDate.AddMonths(1).AddDays(-1) ' Last day of the month

            Case "Annual"
                startDate = New DateTime(DateTime.Now.Year, 1, 1) ' Start of the year
                endDate = New DateTime(DateTime.Now.Year, 12, 31) ' End of the year

            Case Else
                ' Handles custom periods like "2023-2024"
                If selectedPeriod.Contains("-") Then
                    Dim years = selectedPeriod.Split("-"c)
                    If years.Length = 2 AndAlso IsNumeric(years(0)) AndAlso IsNumeric(years(1)) Then
                        startDate = New DateTime(CInt(years(0)), 1, 1)
                        endDate = New DateTime(CInt(years(1)), 12, 31)
                    Else
                        Return (Date.MinValue, Date.MinValue) ' Invalid range
                    End If
                Else
                    Return (Date.MinValue, Date.MinValue) ' Invalid period
                End If
        End Select

        Return (startDate, endDate)
    End Function


    Private Function GetTotalCasesForPeriod(selectedPeriod As String) As Integer
        Dim query As String = "SELECT COUNT(*) FROM consultation WHERE visitDate BETWEEN @startDate AND @endDate"
        Using conn As New MySqlConnection("server=localhost;userid=root;password=-gold123456789;database=XavierAcademy")
            Using cmd As New MySqlCommand(query, conn)
                Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

                ' Ensure valid date range
                If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
                    Return 0
                End If

                cmd.Parameters.AddWithValue("@startDate", dateRange.Item1)
                cmd.Parameters.AddWithValue("@endDate", dateRange.Item2)

                conn.Open()
                Return Convert.ToInt32(cmd.ExecuteScalar())
            End Using
        End Using
    End Function

    Private Function GetTotalCasesStudentForPeriod(selectedPeriod As String) As Integer
        Dim query As String = "SELECT COUNT(*) FROM consultation WHERE visitDate BETWEEN @startDate AND @endDate AND StudentPatientID IS NOT NULL"
        Using conn As New MySqlConnection("server=localhost;userid=root;password=-gold123456789;database=XavierAcademy")
            Using cmd As New MySqlCommand(query, conn)
                Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)
                cmd.Parameters.AddWithValue("@startDate", dateRange.Item1)
                cmd.Parameters.AddWithValue("@endDate", dateRange.Item2)
                conn.Open()
                Return Convert.ToInt32(cmd.ExecuteScalar())
            End Using
        End Using
    End Function


    Private Function GetMostCommonIssueStudent(selectedPeriod As String) As String
        Dim query As String = "
        SELECT COLUMN_NAME, IssueCount FROM (
            SELECT 'AbdominalPain' AS COLUMN_NAME, SUM(CASE WHEN AbdominalPain IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) AS IssueCount FROM consultation 
                WHERE StudentPatientID IS NOT NULL AND visitDate BETWEEN @startDate AND @endDate
            UNION
            SELECT 'Allergies', SUM(CASE WHEN Allergies IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) FROM consultation 
                WHERE StudentPatientID IS NOT NULL AND visitDate BETWEEN @startDate AND @endDate
            UNION
            SELECT 'Colds', SUM(CASE WHEN Colds IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) FROM consultation 
                WHERE StudentPatientID IS NOT NULL AND visitDate BETWEEN @startDate AND @endDate
            UNION
            SELECT 'Cough', SUM(CASE WHEN Cough IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) FROM consultation 
                WHERE StudentPatientID IS NOT NULL AND visitDate BETWEEN @startDate AND @endDate
            UNION
            SELECT 'DifficultyOfBreathing', SUM(CASE WHEN DifficultyOfBreathing IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) FROM consultation 
                WHERE StudentPatientID IS NOT NULL AND visitDate BETWEEN @startDate AND @endDate
            UNION
            SELECT 'Dysmenorrhea', SUM(CASE WHEN Dysmenorrhea IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) FROM consultation 
                WHERE StudentPatientID IS NOT NULL AND visitDate BETWEEN @startDate AND @endDate
            UNION
            SELECT 'Fever', SUM(CASE WHEN Fever IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) FROM consultation 
                WHERE StudentPatientID IS NOT NULL AND visitDate BETWEEN @startDate AND @endDate
            UNION
            SELECT 'Headache', SUM(CASE WHEN Headache IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) FROM consultation 
                WHERE StudentPatientID IS NOT NULL AND visitDate BETWEEN @startDate AND @endDate
            UNION
            SELECT 'Toothache', SUM(CASE WHEN Toothache IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) FROM consultation 
                WHERE StudentPatientID IS NOT NULL AND visitDate BETWEEN @startDate AND @endDate
            UNION
            SELECT 'Wounds', SUM(CASE WHEN Wounds IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) FROM consultation 
                WHERE StudentPatientID IS NOT NULL AND visitDate BETWEEN @startDate AND @endDate
        ) AS IssueCounts 
        ORDER BY IssueCounts.IssueCount DESC 
        LIMIT 1"

        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            Return "N/A"
        End If

        Using conn As New MySqlConnection("server=localhost;userid=root;password=-gold123456789;database=XavierAcademy")
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@startDate", dateRange.Item1)
                cmd.Parameters.AddWithValue("@endDate", dateRange.Item2)

                conn.Open()
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        If Not IsDBNull(reader("IssueCount")) Then
                            Dim count As Integer = Convert.ToInt32(reader("IssueCount"))
                            If count > 0 Then
                                Return reader("COLUMN_NAME").ToString()
                            End If
                        End If
                    End If
                End Using
            End Using
        End Using

        Return "No Data"
    End Function


    Private Function GetMostCommonIssue(selectedPeriod As String) As String
        Dim query As String = "
    SELECT COLUMN_NAME, IssueCount FROM (
        SELECT 'AbdominalPain' AS COLUMN_NAME, SUM(CASE WHEN AbdominalPain IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) AS IssueCount FROM consultation 
            WHERE visitDate BETWEEN @startDate AND @endDate
        UNION
        SELECT 'Allergies', SUM(CASE WHEN Allergies IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) FROM consultation 
            WHERE visitDate BETWEEN @startDate AND @endDate
        UNION
        SELECT 'Colds', SUM(CASE WHEN Colds IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) FROM consultation 
            WHERE visitDate BETWEEN @startDate AND @endDate
        UNION
        SELECT 'Cough', SUM(CASE WHEN Cough IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) FROM consultation 
            WHERE visitDate BETWEEN @startDate AND @endDate
        UNION
        SELECT 'DifficultyOfBreathing', SUM(CASE WHEN DifficultyOfBreathing IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) FROM consultation 
            WHERE visitDate BETWEEN @startDate AND @endDate
        UNION
        SELECT 'Dysmenorrhea', SUM(CASE WHEN Dysmenorrhea IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) FROM consultation 
            WHERE visitDate BETWEEN @startDate AND @endDate
        UNION
        SELECT 'Fever', SUM(CASE WHEN Fever IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) FROM consultation 
            WHERE visitDate BETWEEN @startDate AND @endDate
        UNION
        SELECT 'Headache', SUM(CASE WHEN Headache IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) FROM consultation 
            WHERE visitDate BETWEEN @startDate AND @endDate
        UNION
        SELECT 'Toothache', SUM(CASE WHEN Toothache IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) FROM consultation 
            WHERE visitDate BETWEEN @startDate AND @endDate
        UNION
        SELECT 'Wounds', SUM(CASE WHEN Wounds IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) FROM consultation 
            WHERE visitDate BETWEEN @startDate AND @endDate
    ) AS IssueCounts 
    ORDER BY IssueCounts.IssueCount DESC 
    LIMIT 1"

        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            Return "N/A"
        End If

        Using conn As New MySqlConnection("server=localhost;userid=root;password=-gold123456789;database=XavierAcademy")
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@startDate", dateRange.Item1)
                cmd.Parameters.AddWithValue("@endDate", dateRange.Item2)

                conn.Open()
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        If Not IsDBNull(reader("IssueCount")) AndAlso Convert.ToInt32(reader("IssueCount")) > 0 Then
                            Return reader("COLUMN_NAME").ToString()
                        End If
                    End If
                End Using
            End Using
        End Using

        Return "No Data"
    End Function




    Private Sub PanelInformation2_Paint(sender As Object, e As PaintEventArgs) Handles PanelInformation2.Paint
        Dim g = e.Graphics
        Dim font As New Font("Arial", 7, FontStyle.Bold)
        Dim brush As New SolidBrush(Color.Black)

        ' Set initial position
        Dim yPosition = 1

        ' Combined Health & Wellness Tips and Additional Information
        Dim info = {
        "Health & Wellness Tips for Common Conditions                                           Additional Information:",
        "Abdominal Pain: Fiber-rich foods, avoid oily meals, warm water.               Action Required: Review clinic records for patterns.",
        "Allergies: Avoid allergens, clean environment, good hygiene.                   Source: Data from Xavier Academy's student consultation database",
        "Colds, Cough, Fever: Drink fluids, rest, vitamin-rich foods.                       Disclaimer: Data reflects reported cases only.",
        "Difficulty Breathing: Deep breathing, avoid smoke/dust, seek help.",
        "Dysmenorrhea (Menstrual Cramps): Light exercises, warm tea, heat therapy.",
        "Headache: Stay hydrated, rest, reduce screen time.",
        "Toothache: Good oral hygiene, limit sugary food, visit dentist.",
        "Wounds: Clean wounds, apply antiseptic, keep covered.",
        "General Health Tips: Stay active, eat nutritious foods.",
        ""
    }

        ' Draw health tips
        For i = 0 To 9
            g.DrawString(info(i), font, brush, 20, yPosition)
            yPosition += 15 ' Adjust spacing
        Next

        ' Draw Additional Information on the right
        Dim rightPosition = PanelInformation2.Width - 200 ' Adjust position for right side
        For i = 10 To info.Length - 1
            g.DrawString(info(i), font, brush, rightPosition, yPosition)
            yPosition += 15 ' Adjust spacing
        Next
    End Sub

    Private Sub PanelInformation4_Paint(sender As Object, e As PaintEventArgs) Handles PanelInformation4.Paint
        Dim g = e.Graphics
        Dim font As New Font("Arial", 7, FontStyle.Bold)
        Dim brush As New SolidBrush(Color.Black)

        ' Set initial position
        Dim yPosition = 1

        ' Shortened Employee Wellness Tips and Additional Notes
        Dim info = {
    "Everyday Employee Wellness Tips                                                         Additional Notes:",
    "Stomach Pain: Eat fiber, avoid oily food, drink water.                         Action Required: Review clinic records for patterns.",
    "Allergies: Avoid triggers, clean workspace, stay hygienic.                 Source: Data from Xavier Academy's employee consultation database",
    "Colds/Flu: Rest, hydrate, eat healthy.                                                   Disclaimer: Data reflects reported cases only.",
    "Breathing: Breathe deeply, avoid dust/smoke, report issues.",
    "Cramps: Light exercise, warm tea, heat pad.",
    "Headaches: Drink water, rest, limit screen use.",
    "Toothache: Brush regularly, avoid sweets, see dentist.",
    "Wounds: Clean, use antiseptic, cover properly.",
    "Wellness: Stay active, eat well, stay positive.",
    ""
    }

        ' Draw health tips
        For i = 0 To 9
            g.DrawString(info(i), font, brush, 20, yPosition)
            yPosition += 15 ' Adjust spacing
        Next

        ' Draw Additional Information on the right
        Dim rightPosition = PanelInformation2.Width - 200 ' Adjust position for right side
        For i = 10 To info.Length - 1
            g.DrawString(info(i), font, brush, rightPosition, yPosition)
            yPosition += 15 ' Adjust spacing
        Next
    End Sub





















    Private Sub PanelInformation3_Paint(sender As Object, e As PaintEventArgs) Handles PanelInformation3.Paint
        Dim g = e.Graphics
        Dim font As New Font("Arial", 7, FontStyle.Bold)
        Dim brush As New SolidBrush(Color.Black)

        ' Sample data
        Dim selectedPeriod = If(comboBoxPeriod.SelectedItem IsNot Nothing, comboBoxPeriod.SelectedItem.ToString, "N/A")
        Dim currentDate = Date.Now.ToString("MMMM dd, yyyy")
        Dim totalCases = GetTotalCasesForPeriodEmployee(selectedPeriod)
        Dim totalCasesEmployee = GetTotalCasesEmployeeForPeriod(selectedPeriod)
        Dim mostCommonIssue = GetMostCommonIssuee(selectedPeriod)
        Dim mostCommonIssueEmployees = GetMostCommonIssueEmployees(selectedPeriod) ' Get issue for employee only
        Dim lastUpdated = Date.Now.ToString("MMM dd, yyyy hh:mm tt")

        ' Set initial position
        Dim yPosition = 10

        ' Draw text on the panel with NO extra spacing
        Dim info = {
        $"Selected Period: {selectedPeriod}",
        $"Current Date: {currentDate}",
        $"Total Cases(Student & Employee): {totalCases}",
        $"Total Cases Employee: {totalCasesEmployee}",
        $"Most Common Issue: {mostCommonIssue}",
        $"Most Common Issue (Employee): {mostCommonIssueEmployees}", ' Added this line
        $"Last Updated: {lastUpdated}"
    }

        For Each line In info
            g.DrawString(line, font, brush, 10, yPosition)
            yPosition += 15 ' Adjusted for tight spacing
        Next
    End Sub


    ' Dummy GetDateRange function (Modify this according to your period logic)
    Private Function GetDateRangeEmployee(selectedPeriod As String) As (Date, Date)
        Dim startDate As Date
        Dim endDate As Date

        Select Case selectedPeriod
            Case "Weekly"
                startDate = DateTime.Now.AddDays(-CInt(DateTime.Now.DayOfWeek) + 1) ' Start of this week (Monday)
                endDate = startDate.AddDays(6) ' End of this week (Sunday)

            Case "Monthly"
                startDate = New DateTime(DateTime.Now.Year, DateTime.Now.Month, 1) ' 1st day of the month
                endDate = startDate.AddMonths(1).AddDays(-1) ' Last day of the month

            Case "Annual"
                startDate = New DateTime(DateTime.Now.Year, 1, 1) ' Start of the year
                endDate = New DateTime(DateTime.Now.Year, 12, 31) ' End of the year

            Case Else
                ' Handles custom periods like "2023-2024"
                If selectedPeriod.Contains("-") Then
                    Dim years = selectedPeriod.Split("-"c)
                    If years.Length = 2 AndAlso IsNumeric(years(0)) AndAlso IsNumeric(years(1)) Then
                        startDate = New DateTime(CInt(years(0)), 1, 1)
                        endDate = New DateTime(CInt(years(1)), 12, 31)
                    Else
                        Return (Date.MinValue, Date.MinValue) ' Invalid range
                    End If
                Else
                    Return (Date.MinValue, Date.MinValue) ' Invalid period
                End If
        End Select

        Return (startDate, endDate)
    End Function

    Private Function GetTotalCasesForPeriodEmployee(selectedPeriod As String) As Integer
        Dim query As String = "SELECT COUNT(*) FROM consultation WHERE visitDate BETWEEN @startDate AND @endDate"
        Using conn As New MySqlConnection("server=localhost;userid=root;password=-gold123456789;database=XavierAcademy")
            Using cmd As New MySqlCommand(query, conn)
                Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

                ' Ensure valid date range
                If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
                    Return 0
                End If

                cmd.Parameters.AddWithValue("@startDate", dateRange.Item1)
                cmd.Parameters.AddWithValue("@endDate", dateRange.Item2)

                conn.Open()
                Return Convert.ToInt32(cmd.ExecuteScalar())
            End Using
        End Using
    End Function
    Private Function GetTotalCasesEmployeeForPeriod(selectedPeriod As String) As Integer
        Dim query As String = "SELECT COUNT(*) FROM consultation WHERE visitDate BETWEEN @startDate AND @endDate AND EmployeePatientID IS NOT NULL"
        Using conn As New MySqlConnection("server=localhost;userid=root;password=-gold123456789;database=XavierAcademy")
            Using cmd As New MySqlCommand(query, conn)
                Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)
                cmd.Parameters.AddWithValue("@startDate", dateRange.Item1)
                cmd.Parameters.AddWithValue("@endDate", dateRange.Item2)
                conn.Open()
                Return Convert.ToInt32(cmd.ExecuteScalar())
            End Using
        End Using
    End Function


    Private Function GetMostCommonIssueEmployees(selectedPeriod As String) As String
        Dim query As String = "
    SELECT COLUMN_NAME, IssueCount FROM (
        SELECT 'AbdominalPain' AS COLUMN_NAME, SUM(CASE WHEN AbdominalPain IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) AS IssueCount 
        FROM consultation WHERE EmployeePatientID IS NOT NULL AND visitDate BETWEEN @startDate AND @endDate
        UNION
        SELECT 'Allergies', SUM(CASE WHEN Allergies IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) 
        FROM consultation WHERE EmployeePatientID IS NOT NULL AND visitDate BETWEEN @startDate AND @endDate
        UNION
        SELECT 'Colds', SUM(CASE WHEN Colds IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) 
        FROM consultation WHERE EmployeePatientID IS NOT NULL AND visitDate BETWEEN @startDate AND @endDate
        UNION
        SELECT 'Cough', SUM(CASE WHEN Cough IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) 
        FROM consultation WHERE EmployeePatientID IS NOT NULL AND visitDate BETWEEN @startDate AND @endDate
        UNION
        SELECT 'DifficultyOfBreathing', SUM(CASE WHEN DifficultyOfBreathing IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) 
        FROM consultation WHERE EmployeePatientID IS NOT NULL AND visitDate BETWEEN @startDate AND @endDate
        UNION
        SELECT 'Dysmenorrhea', SUM(CASE WHEN Dysmenorrhea IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) 
        FROM consultation WHERE EmployeePatientID IS NOT NULL AND visitDate BETWEEN @startDate AND @endDate
        UNION
        SELECT 'Fever', SUM(CASE WHEN Fever IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) 
        FROM consultation WHERE EmployeePatientID IS NOT NULL AND visitDate BETWEEN @startDate AND @endDate
        UNION
        SELECT 'Headache', SUM(CASE WHEN Headache IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) 
        FROM consultation WHERE EmployeePatientID IS NOT NULL AND visitDate BETWEEN @startDate AND @endDate
        UNION
        SELECT 'Toothache', SUM(CASE WHEN Toothache IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) 
        FROM consultation WHERE EmployeePatientID IS NOT NULL AND visitDate BETWEEN @startDate AND @endDate
        UNION
        SELECT 'Wounds', SUM(CASE WHEN Wounds IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) 
        FROM consultation WHERE EmployeePatientID IS NOT NULL AND visitDate BETWEEN @startDate AND @endDate
    ) AS IssueCounts 
    ORDER BY IssueCounts.IssueCount DESC 
    LIMIT 1"

        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            Return "N/A"
        End If

        Using conn As New MySqlConnection("server=localhost;userid=root;password=-gold123456789;database=XavierAcademy")
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@startDate", dateRange.Item1)
                cmd.Parameters.AddWithValue("@endDate", dateRange.Item2)

                conn.Open()
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        If Not IsDBNull(reader("IssueCount")) AndAlso Convert.ToInt32(reader("IssueCount")) > 0 Then
                            Return reader("COLUMN_NAME").ToString()
                        End If
                    End If
                End Using
            End Using
        End Using

        Return "No Data"
    End Function



    Private Function GetMostCommonIssuee(selectedPeriod As String) As String
        Dim query As String = "
    SELECT COLUMN_NAME, IssueCount FROM (
        SELECT 'AbdominalPain' AS COLUMN_NAME, SUM(CASE WHEN AbdominalPain IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) AS IssueCount FROM consultation 
            WHERE visitDate BETWEEN @startDate AND @endDate
        UNION
        SELECT 'Allergies', SUM(CASE WHEN Allergies IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) FROM consultation 
            WHERE visitDate BETWEEN @startDate AND @endDate
        UNION
        SELECT 'Colds', SUM(CASE WHEN Colds IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) FROM consultation 
            WHERE visitDate BETWEEN @startDate AND @endDate
        UNION
        SELECT 'Cough', SUM(CASE WHEN Cough IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) FROM consultation 
            WHERE visitDate BETWEEN @startDate AND @endDate
        UNION
        SELECT 'DifficultyOfBreathing', SUM(CASE WHEN DifficultyOfBreathing IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) FROM consultation 
            WHERE visitDate BETWEEN @startDate AND @endDate
        UNION
        SELECT 'Dysmenorrhea', SUM(CASE WHEN Dysmenorrhea IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) FROM consultation 
            WHERE visitDate BETWEEN @startDate AND @endDate
        UNION
        SELECT 'Fever', SUM(CASE WHEN Fever IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) FROM consultation 
            WHERE visitDate BETWEEN @startDate AND @endDate
        UNION
        SELECT 'Headache', SUM(CASE WHEN Headache IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) FROM consultation 
            WHERE visitDate BETWEEN @startDate AND @endDate
        UNION
        SELECT 'Toothache', SUM(CASE WHEN Toothache IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) FROM consultation 
            WHERE visitDate BETWEEN @startDate AND @endDate
        UNION
        SELECT 'Wounds', SUM(CASE WHEN Wounds IN ('Yes', '✔', '1') THEN 1 ELSE 0 END) FROM consultation 
            WHERE visitDate BETWEEN @startDate AND @endDate
    ) AS IssueCounts 
    ORDER BY IssueCounts.IssueCount DESC 
    LIMIT 1"

        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            Return "N/A"
        End If

        Using conn As New MySqlConnection("server=localhost;userid=root;password=-gold123456789;database=XavierAcademy")
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@startDate", dateRange.Item1)
                cmd.Parameters.AddWithValue("@endDate", dateRange.Item2)

                conn.Open()
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        If Not IsDBNull(reader("IssueCount")) AndAlso Convert.ToInt32(reader("IssueCount")) > 0 Then
                            Return reader("COLUMN_NAME").ToString()
                        End If
                    End If
                End Using
            End Using
        End Using

        Return "No Data"
    End Function








    Private Sub UpdatePositionWithCasesPanel(selectedPeriod As String)
        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim query As String = "
                SELECT ep.Position, 
                    SUM(CASE WHEN c.AbdominalPain = '✔' THEN 1 ELSE 0 END) AS AbdominalPainCount,
                    SUM(CASE WHEN c.Allergies = '✔' THEN 1 ELSE 0 END) AS AllergiesCount,
                    SUM(CASE WHEN c.Colds = '✔' THEN 1 ELSE 0 END) AS ColdsCount,
                    SUM(CASE WHEN c.Cough = '✔' THEN 1 ELSE 0 END) AS CoughCount,
                    SUM(CASE WHEN c.DifficultyOfBreathing = '✔' THEN 1 ELSE 0 END) AS DifficultyOfBreathingCount,
                    SUM(CASE WHEN c.Dysmenorrhea = '✔' THEN 1 ELSE 0 END) AS DysmenorrheaCount,
                    SUM(CASE WHEN c.Fever = '✔' THEN 1 ELSE 0 END) AS FeverCount,
                    SUM(CASE WHEN c.Headache = '✔' THEN 1 ELSE 0 END) AS HeadacheCount,
                    SUM(CASE WHEN c.Toothache = '✔' THEN 1 ELSE 0 END) AS ToothacheCount,
                    SUM(CASE WHEN c.Wounds = '✔' THEN 1 ELSE 0 END) AS WoundsCount
                FROM EmployeeProfile ep
                LEFT JOIN consultation c ON ep.patientID = c.EmployeePatientID
                WHERE c.EmployeePatientID IS NOT NULL "

                Dim startDate As Date
                Dim endDate As Date

                ' Set current school year date range (June to May)
                Dim currentDate As Date = DateTime.Now
                If currentDate.Month >= 6 Then
                    ' School year starts this year
                    startDate = New Date(currentDate.Year, 6, 1)
                    endDate = New Date(currentDate.Year + 1, 5, 31)
                Else
                    ' School year started last year
                    startDate = New Date(currentDate.Year - 1, 6, 1)
                    endDate = New Date(currentDate.Year, 5, 31)
                End If

                query &= " AND c.visitDate BETWEEN @startDate AND @endDate 
                       GROUP BY ep.Position
                       ORDER BY FIELD(ep.Position, 'Inside the column position');"

                ' Execute the query
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@startDate", startDate)
                    command.Parameters.AddWithValue("@endDate", endDate)
                    Dim adapter As New MySqlDataAdapter(command)
                    casesData = New DataTable()
                    adapter.Fill(casesData)
                End Using
            End Using

            ' Refresh the panel
            PanelPositionWithCases.Invalidate()
        Catch ex As Exception
            MessageBox.Show("Error fetching data: " & ex.Message)
        End Try
    End Sub


    Private Sub PanelPositionWithCases_Paint(sender As Object, e As PaintEventArgs) Handles PanelPositionWithCases.Paint
        Dim g = e.Graphics
        Dim font As New Font("Arial", 9, FontStyle.Regular)
        Dim headerFont As New Font("Arial", 9, FontStyle.Bold)
        Dim brush As New SolidBrush(Color.Black)
        Dim pen As New Pen(Color.Black)

        ' Draw headers with a straight-line design
        Dim headers = {"Position", "Abdominal Pain", "Allergies", "Colds", "Cough", "Breathing", "Dysmenorrhea", "Fever", "Headache", "Toothache", "Wounds"}
        Dim xPositions = {10, 100, 210, 295, 350, 420, 500, 620, 690, 766, 850}

        ' Increased yPosition to move the table downward
        Dim yPosition = 60
        Dim rowHeight = 25

        ' If no data, show "No Information" in red
        If casesData Is Nothing OrElse casesData.Rows.Count = 0 Then
            Dim noInfoFont As New Font("Arial", 20, FontStyle.Bold)
            Dim noInfoBrush As New SolidBrush(Color.Red)
            Dim textSize As SizeF = g.MeasureString("No Information", noInfoFont)
            Dim textX As Integer = (PanelPositionWithCases.Width - textSize.Width) \ 2
            Dim textY As Integer = (PanelPositionWithCases.Height - textSize.Height) \ 2 + 30 ' Lowered message position
            g.DrawString("No Information", noInfoFont, noInfoBrush, textX, textY)
            noInfoFont.Dispose()
            noInfoBrush.Dispose()
            Exit Sub
        End If

        ' Draw header row
        For i = 0 To headers.Length - 1
            g.DrawString(headers(i), headerFont, brush, xPositions(i), yPosition)
        Next
        yPosition += rowHeight
        g.DrawLine(pen, 10, yPosition - 5, 1150, yPosition - 5)

        ' Draw data rows
        For Each row As DataRow In casesData.Rows
            g.DrawString(row("Position").ToString(), font, brush, xPositions(0), yPosition)
            g.DrawString(row("AbdominalPainCount").ToString(), font, brush, xPositions(1), yPosition)
            g.DrawString(row("AllergiesCount").ToString(), font, brush, xPositions(2), yPosition)
            g.DrawString(row("ColdsCount").ToString(), font, brush, xPositions(3), yPosition)
            g.DrawString(row("CoughCount").ToString(), font, brush, xPositions(4), yPosition)
            g.DrawString(row("DifficultyOfBreathingCount").ToString(), font, brush, xPositions(5), yPosition)
            g.DrawString(row("DysmenorrheaCount").ToString(), font, brush, xPositions(6), yPosition)
            g.DrawString(row("FeverCount").ToString(), font, brush, xPositions(7), yPosition)
            g.DrawString(row("HeadacheCount").ToString(), font, brush, xPositions(8), yPosition)
            g.DrawString(row("ToothacheCount").ToString(), font, brush, xPositions(9), yPosition)
            g.DrawString(row("WoundsCount").ToString(), font, brush, xPositions(10), yPosition)
            yPosition += rowHeight
            g.DrawLine(pen, 10, yPosition - 5, 1150, yPosition - 5) ' Add line after each row
        Next

        ' Clean up
        font.Dispose()
        headerFont.Dispose()
        brush.Dispose()
        pen.Dispose()
    End Sub


















    Private currentPage As Integer = 0
    Private rowsPerPage As Integer = 15
    Private totalRows As Integer = 0

    Private Sub btnPrevious_Click(sender As Object, e As EventArgs) Handles btnPrevious.Click
        If currentPage > 0 Then
            currentPage -= 1
            LoadData()
        End If
    End Sub

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        If (currentPage + 1) * rowsPerPage < totalRows Then
            currentPage += 1
            LoadData()
        End If
    End Sub

    Private Sub LoadData()
        ' Fetch data for the current page
        FetchAbdominalPainStudentData("Weekly") ' Example: You can change the period as needed
        FetchAbdominalPainEmployeeData("Weekly") ' Example: You can change the period as needed
        ' Add similar calls for other data fetch methods as needed

        ' Update the total rows count for pagination
        UpdateTotalRows("AbdominalPain")
        UpdateTotalRows("Allergies")
        UpdateTotalRows("Colds")
        UpdateTotalRows("Cough")
        UpdateTotalRows("DifficultyOfBreathing")
        UpdateTotalRows("Dysmenorrhea")
        UpdateTotalRows("Fever")
        UpdateTotalRows("Headache")
        UpdateTotalRows("Toothache")
        UpdateTotalRows("Wounds")



    End Sub

    Private Sub UpdateTotalRows(condition As String)
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = $"SELECT COUNT(*) FROM consultation WHERE {condition} = '✔'"

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    connection.Open()
                    totalRows = Convert.ToInt32(command.ExecuteScalar())
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching total rows: " & ex.Message)
        End Try
    End Sub







    ' Reusable method to handle drawing for all TabControls
    Private Sub TabControl_DrawItem(sender As Object, e As DrawItemEventArgs) Handles _
    TabControl1.DrawItem, TabControl2.DrawItem, TabControl3.DrawItem, TabControl4.DrawItem,
    TabControl5.DrawItem, TabControl6.DrawItem, TabControl7.DrawItem, TabControl8.DrawItem,
    TabControl9.DrawItem, TabControl10.DrawItem, TabControl11.DrawItem, TabControl12.DrawItem

        Dim tabControl As TabControl = DirectCast(sender, TabControl)
        Dim selectedIndex As Integer = e.Index

        ' Define colors
        Dim selectedColor As Brush = New SolidBrush(Color.FromArgb(1, 53, 111)) ' Background color for selected tab
        Dim unselectedColor As Brush = New SolidBrush(Color.White) ' Background color for unselected tab
        Dim selectedTextColor As Brush = New SolidBrush(Color.White) ' Text color for selected tab
        Dim unselectedTextColor As Brush = New SolidBrush(Color.Black) ' Text color for unselected tab

        ' Check if the current tab is selected
        If selectedIndex = tabControl.SelectedIndex Then
            e.Graphics.FillRectangle(selectedColor, e.Bounds)
            e.Graphics.DrawString(tabControl.TabPages(selectedIndex).Text, e.Font, selectedTextColor, e.Bounds.X + 10, e.Bounds.Y + 5)
        Else
            e.Graphics.FillRectangle(unselectedColor, e.Bounds)
            e.Graphics.DrawString(tabControl.TabPages(selectedIndex).Text, e.Font, unselectedTextColor, e.Bounds.X + 10, e.Bounds.Y + 5)
        End If
    End Sub

    ' Reusable method for EnabledChanged event
    Private Sub TabControl_EnabledChanged(sender As Object, e As EventArgs) Handles _
    TabControl1.EnabledChanged, TabControl2.EnabledChanged, TabControl3.EnabledChanged, TabControl4.EnabledChanged,
    TabControl5.EnabledChanged, TabControl6.EnabledChanged, TabControl7.EnabledChanged, TabControl8.EnabledChanged,
    TabControl9.EnabledChanged, TabControl10.EnabledChanged, TabControl11.EnabledChanged, TabControl12.EnabledChanged

        Dim tabControl As TabControl = DirectCast(sender, TabControl)
        tabControl.DrawMode = TabDrawMode.OwnerDrawFixed
    End Sub






    ' Separated logic to avoid repeating the same function calls
    Private Sub RefreshPanelsAndFetchData(selectedPeriod As String)
        PanelAbdominalPainStud.Invalidate()
        GetTotalAbdominalPainStudentForPeriod(selectedPeriod)
        PanelAllergiesStud.Invalidate()
        GetTotalAllergiesStudentForPeriod(selectedPeriod)
        PanelColdsStud.Invalidate()
        GetTotalColdsStudentForPeriod(selectedPeriod)
        PanelCoughStud.Invalidate()
        GetTotalCoughStudentForPeriod(selectedPeriod)
        PanelDifficultyOfBreathingStud.Invalidate()
        GetTotalDifficultyofBreathingStudentForPeriod(selectedPeriod)
        PanelDysmenorrheaStud.Invalidate()
        GetTotalDysmenorrheaStudentForPeriod(selectedPeriod)
        PanelFeverStud.Invalidate()
        GetTotalFeverStudentForPeriod(selectedPeriod)
        PanelHeadacheStud.Invalidate()
        GetTotalHeadacheStudentForPeriod(selectedPeriod)
        PanelToothacheStud.Invalidate()
        GetTotalToothacheStudentForPeriod(selectedPeriod)
        PanelWoundsStud.Invalidate()
        GetTotalWoundsStudentForPeriod(selectedPeriod)


        PanelAbdominalPainEmployee.Invalidate()
        GetTotalAbdominalPainEmployeeForPeriod(selectedPeriod)
        PanelAllergiesEmployee.Invalidate()
        GetTotalAllergiesEmployeeForPeriod(selectedPeriod)
        PanelColdsEmployee.Invalidate()
        GetTotalColdsEmployeeForPeriod(selectedPeriod)
        PanelCoughEmployee.Invalidate()
        GetTotalCoughEmployeeForPeriod(selectedPeriod)
        PanelDifficultyOfBreathingEmployee.Invalidate()
        GetTotalDifficultyofBreathingEmployeeForPeriod(selectedPeriod)
        PanelDysmenorrheaEmployee.Invalidate()
        GetTotalDysmenorrheaEmployeeForPeriod(selectedPeriod)
        PanelFeverEmployee.Invalidate()
        GetTotalFeverEmployeeForPeriod(selectedPeriod)
        PanelHeadacheEmployee.Invalidate()
        GetTotalHeadacheEmployeeForPeriod(selectedPeriod)
        PanelToothacheEmployee.Invalidate()
        GetTotalToothacheEmployeeForPeriod(selectedPeriod)
        PanelWoundsEmployee.Invalidate()
        GetTotalWoundsEmployeeForPeriod(selectedPeriod)



        FetchAbdominalPainStudentData(selectedPeriod)
        FetchAllergiesStudentData(selectedPeriod)
        FetchColdsStudentData(selectedPeriod)
        FetchCoughStudentData(selectedPeriod)
        FetchDifficultyOfBreathingStudentData(selectedPeriod)
        FetchDysmenorrheaStudentData(selectedPeriod)
        FetchFeverStudentData(selectedPeriod)
        FetchHeadacheStudentData(selectedPeriod)
        FetchToothacheStudentData(selectedPeriod)
        FetchWoundsStudentData(selectedPeriod)


        FetchAbdominalPainEmployeeData(selectedPeriod)
        FetchAllergiesEmployeeData(selectedPeriod)
        FetchColdsEmployeeData(selectedPeriod)
        FetchCoughEmployeeData(selectedPeriod)
        FetchDifficultyOfBreathingEmployeeData(selectedPeriod)
        FetchDysmenorrheaEmployeeData(selectedPeriod)
        FetchFeverEmployeeData(selectedPeriod)
        FetchHeadacheEmployeeData(selectedPeriod)
        FetchToothacheEmployeeData(selectedPeriod)
        FetchWoundsEmployeeData(selectedPeriod)

        FetchCaseDetailsData(selectedPeriod, DateTime.Now.Year)
        DisplayAllCountslWithCasesPanel(selectedPeriod)
        UpdatePositionWithCasesPanel(selectedPeriod)
        Panel1.Invalidate()
    End Sub

    Private Sub FetchAbdominalPainStudentData(selectedPeriod As String)
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT sp.patientID, sp.studentID, sp.Fname, sp.Lname, sp.Age, c.GradeSec, c.visitDate, c.con_note AS Remarks, c.CaseDetails 
                           FROM studentsprofile sp 
                           INNER JOIN consultation c ON sp.patientID = c.StudentPatientID 
                           WHERE c.AbdominalPain = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Pagination (Modify as needed)
        query &= " LIMIT @Offset, @RowsPerPage"

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)
                    command.Parameters.AddWithValue("@Offset", currentPage * rowsPerPage)
                    command.Parameters.AddWithValue("@RowsPerPage", rowsPerPage)

                    connection.Open()
                    Dim adapter As New MySqlDataAdapter(command)
                    Dim dataTable As New DataTable()
                    adapter.Fill(dataTable)

                    ' Bind data to DataGridView
                    DataGridViewAbdominalPainStudent.DataSource = dataTable
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching cases data: " & ex.Message)
        End Try
    End Sub
    Private Function GetTotalAbdominalPainStudentForPeriod(selectedPeriod As String) As Integer
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT COUNT(*) 
                           FROM studentsprofile sp 
                           INNER JOIN consultation c ON sp.patientID = c.StudentPatientID 
                           WHERE c.AbdominalPain = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return 0 ' Return 0 instead of Exit Sub
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)

                    connection.Open()
                    Dim result As Object = command.ExecuteScalar()
                    If result IsNot Nothing Then
                        Return Convert.ToInt32(result)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching abdominal pain cases data: " & ex.Message)
        End Try
        Return 0
    End Function



    Private Sub PanelAbdominalPainStud_Paint(sender As Object, e As PaintEventArgs) Handles PanelAbdominalPainStud.Paint
        If comboBoxPeriod.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a time period from the dropdown.")
            Return
        End If
        Dim totalCases = GetTotalAbdominalPainStudentForPeriod(comboBoxPeriod.SelectedItem.ToString)
        Dim selectedPeriod = comboBoxPeriod.SelectedItem.ToString
        Dim titleText = "Abdominal Pain Cases Report"
        Dim totalCasesText = $"Total Cases Reported: {totalCases}"
        Dim periodText = $"Selected Period: {selectedPeriod}"
        Dim healthAdviceText = "Health Tip: Encourage students to stay hydrated and eat fiber-rich foods to prevent abdominal pain."
        Dim actionRequiredText = "Action Required: Consider reviewing clinic records to identify patterns or recurring issues."
        Dim dataSourceText = "Source: Data extracted from Xavier Academy's student consultation database."
        Dim disclaimerText = "Disclaimer: The data reflects only reported cases. Undiagnosed or unreported cases may not be included."
        Dim graphics = e.Graphics
        Dim fontSmall As New Font("Arial", 8, FontStyle.Regular)
        Dim fontBold As New Font("Arial", 10, FontStyle.Bold)
        Dim brush As New SolidBrush(Color.Black)
        Dim startY = 5
        Dim lineHeight = 15 ' Line spacing for small text
        Dim marginLeft = 10
        graphics.DrawString(titleText, fontBold, brush, marginLeft, startY)
        graphics.DrawString(totalCasesText, fontSmall, brush, marginLeft, startY + lineHeight)
        graphics.DrawString(periodText, fontSmall, brush, marginLeft, startY + lineHeight * 2)
        graphics.DrawString(healthAdviceText, fontSmall, brush, marginLeft, startY + lineHeight * 3)
        graphics.DrawString(actionRequiredText, fontSmall, brush, marginLeft, startY + lineHeight * 4)
        graphics.DrawString(dataSourceText, fontSmall, brush, marginLeft, startY + lineHeight * 5)
        graphics.DrawString(disclaimerText, fontSmall, brush, marginLeft, startY + lineHeight * 6)
    End Sub



    Private Sub FetchAbdominalPainEmployeeData(selectedPeriod As String)
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT ep.patientID, ep.employeeID, ep.eFname, ep.eLname, ep.eAge, ep.position, c.visitDate, 
                                  c.con_note AS Remarks, c.CaseDetails 
                           FROM employeeprofile ep 
                           INNER JOIN consultation c ON ep.patientID = c.EmployeePatientID 
                           WHERE c.AbdominalPain = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Add pagination if necessary
        If rowsPerPage > 0 Then
            query &= " LIMIT @Offset, @RowsPerPage"
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    ' Add date range parameters
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)

                    ' Add pagination parameters if applicable
                    If rowsPerPage > 0 Then
                        command.Parameters.AddWithValue("@Offset", currentPage * rowsPerPage)
                        command.Parameters.AddWithValue("@RowsPerPage", rowsPerPage)
                    End If

                    connection.Open()
                    Dim adapter As New MySqlDataAdapter(command)
                    Dim dataTable As New DataTable()
                    adapter.Fill(dataTable)
                    DataGridViewAbdominalPainEmployee.DataSource = dataTable
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching cases data: " & ex.Message)
        End Try
    End Sub

    Private Function GetTotalAbdominalPainEmployeeForPeriod(selectedPeriod As String) As Integer
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT COUNT(*) 
                           FROM employeeprofile ep 
                           INNER JOIN consultation c ON ep.patientID = c.EmployeePatientID 
                           WHERE c.AbdominalPain = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return 0 ' Corrected from Exit Sub
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)

                    connection.Open()
                    Dim result As Object = command.ExecuteScalar()
                    If result IsNot Nothing Then
                        Return Convert.ToInt32(result)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching abdominal pain cases data: " & ex.Message)
        End Try
        Return 0
    End Function

    Private Sub PanelAbdominalPainEmployee_Paint(sender As Object, e As PaintEventArgs) Handles PanelAbdominalPainEmployee.Paint
        If comboBoxPeriod.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a time period from the dropdown.")
            Return
        End If
        Dim totalCases As Integer = GetTotalAbdominalPainEmployeeForPeriod(comboBoxPeriod.SelectedItem.ToString())
        Dim selectedPeriod As String = comboBoxPeriod.SelectedItem.ToString()
        Dim titleText As String = "Abdominal Pain Cases Report"
        Dim totalCasesText As String = $"Total Cases Reported: {totalCases}"
        Dim periodText As String = $"Selected Period: {selectedPeriod}"
        Dim healthAdviceText As String = "Health Tip: Encourage employee to stay hydrated and eat fiber-rich foods to prevent abdominal pain."
        Dim actionRequiredText As String = "Action Required: Consider reviewing clinic records to identify patterns or recurring issues."
        Dim dataSourceText As String = "Source: Data extracted from Xavier Academy's employee consultation database."
        Dim disclaimerText As String = "Disclaimer: The data reflects only reported cases. Undiagnosed or unreported cases may not be included."
        Dim graphics As Graphics = e.Graphics
        Dim fontSmall As New Font("Arial", 8, FontStyle.Regular)
        Dim fontBold As New Font("Arial", 10, FontStyle.Bold)
        Dim brush As New SolidBrush(Color.Black)
        Dim startY As Integer = 5
        Dim lineHeight As Integer = 15 ' Line spacing for small text
        Dim marginLeft As Integer = 10

        graphics.DrawString(titleText, fontBold, brush, marginLeft, startY)
        graphics.DrawString(totalCasesText, fontSmall, brush, marginLeft, startY + lineHeight)
        graphics.DrawString(periodText, fontSmall, brush, marginLeft, startY + lineHeight * 2)
        graphics.DrawString(healthAdviceText, fontSmall, brush, marginLeft, startY + lineHeight * 3)
        graphics.DrawString(actionRequiredText, fontSmall, brush, marginLeft, startY + lineHeight * 4)
        graphics.DrawString(dataSourceText, fontSmall, brush, marginLeft, startY + lineHeight * 5)
        graphics.DrawString(disclaimerText, fontSmall, brush, marginLeft, startY + lineHeight * 6)
    End Sub


















    Private Sub FetchAllergiesStudentData(selectedPeriod As String)
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT sp.patientID, sp.studentID, sp.Fname, sp.Lname, sp.Age, c.GradeSec, c.visitDate, c.con_note AS Remarks, c.CaseDetails 
                           FROM studentsprofile sp 
                           INNER JOIN consultation c ON sp.patientID = c.StudentPatientID 
                           WHERE c.Allergies = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Pagination (Modify as needed)
        query &= " LIMIT @Offset, @RowsPerPage"

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)
                    command.Parameters.AddWithValue("@Offset", currentPage * rowsPerPage)
                    command.Parameters.AddWithValue("@RowsPerPage", rowsPerPage)

                    connection.Open()
                    Dim adapter As New MySqlDataAdapter(command)
                    Dim dataTable As New DataTable()
                    adapter.Fill(dataTable)

                    ' Bind data to DataGridView
                    DataGridViewAllergiesStudent.DataSource = dataTable
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching cases data: " & ex.Message)
        End Try
    End Sub
    Private Function GetTotalAllergiesStudentForPeriod(selectedPeriod As String) As Integer
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT COUNT(*) 
                           FROM studentsprofile sp 
                           INNER JOIN consultation c ON sp.patientID = c.StudentPatientID 
                           WHERE c.Allergies = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return 0 ' Return 0 instead of Exit Sub
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)

                    connection.Open()
                    Dim result As Object = command.ExecuteScalar()
                    If result IsNot Nothing Then
                        Return Convert.ToInt32(result)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching allergies cases data: " & ex.Message)
        End Try
        Return 0
    End Function
    Private Sub PanelAllergiesStud_Paint(sender As Object, e As PaintEventArgs) Handles PanelAllergiesStud.Paint
        If comboBoxPeriod.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a time period from the dropdown.")
            Return
        End If
        Dim totalCases = GetTotalAllergiesStudentForPeriod(comboBoxPeriod.SelectedItem.ToString)
        Dim selectedPeriod = comboBoxPeriod.SelectedItem.ToString
        Dim titleText = "Allergies Cases Report"
        Dim totalCasesText = $"Total Cases Reported: {totalCases}"
        Dim periodText = $"Selected Period: {selectedPeriod}"
        Dim healthAdviceText = "Health Tip: Encourage individuals to stay hydrated, maintain a clean environment, and avoid known allergens to reduce the risk of allergic reactions."
        Dim actionRequiredText = "Action Required: Consider reviewing clinic records to identify patterns or recurring issues."
        Dim dataSourceText = "Source: Data extracted from Xavier Academy's student consultation database."
        Dim disclaimerText = "Disclaimer: The data reflects only reported cases. Undiagnosed or unreported cases may not be included."
        Dim graphics = e.Graphics
        Dim fontSmall As New Font("Arial", 8, FontStyle.Regular)
        Dim fontBold As New Font("Arial", 10, FontStyle.Bold)
        Dim brush As New SolidBrush(Color.Black)
        Dim startY = 5
        Dim lineHeight = 15
        Dim marginLeft = 10
        graphics.DrawString(titleText, fontBold, brush, marginLeft, startY)
        graphics.DrawString(totalCasesText, fontSmall, brush, marginLeft, startY + lineHeight)
        graphics.DrawString(periodText, fontSmall, brush, marginLeft, startY + lineHeight * 2)
        graphics.DrawString(healthAdviceText, fontSmall, brush, marginLeft, startY + lineHeight * 3)
        graphics.DrawString(actionRequiredText, fontSmall, brush, marginLeft, startY + lineHeight * 4)
        graphics.DrawString(dataSourceText, fontSmall, brush, marginLeft, startY + lineHeight * 5)
        graphics.DrawString(disclaimerText, fontSmall, brush, marginLeft, startY + lineHeight * 6)
    End Sub
    Private Sub FetchAllergiesEmployeeData(selectedPeriod As String)
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT ep.patientID, ep.employeeID, ep.eFname, ep.eLname, ep.eAge, ep.position, c.visitDate, 
                                  c.con_note AS Remarks, c.CaseDetails 
                           FROM employeeprofile ep 
                           INNER JOIN consultation c ON ep.patientID = c.EmployeePatientID 
                           WHERE c.Allergies = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Add pagination if necessary
        If rowsPerPage > 0 Then
            query &= " LIMIT @Offset, @RowsPerPage"
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    ' Add date range parameters
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)

                    ' Add pagination parameters if applicable
                    If rowsPerPage > 0 Then
                        command.Parameters.AddWithValue("@Offset", currentPage * rowsPerPage)
                        command.Parameters.AddWithValue("@RowsPerPage", rowsPerPage)
                    End If

                    connection.Open()
                    Dim adapter As New MySqlDataAdapter(command)
                    Dim dataTable As New DataTable()
                    adapter.Fill(dataTable)
                    DataGridViewAllergiesEmployee.DataSource = dataTable
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching cases data: " & ex.Message)
        End Try
    End Sub
    Private Function GetTotalAllergiesEmployeeForPeriod(selectedPeriod As String) As Integer
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT COUNT(*) 
                           FROM employeeprofile ep 
                           INNER JOIN consultation c ON ep.patientID = c.EmployeePatientID 
                           WHERE c.Allergies = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return 0 ' Corrected from Exit Sub
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)

                    connection.Open()
                    Dim result As Object = command.ExecuteScalar()
                    If result IsNot Nothing Then
                        Return Convert.ToInt32(result)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching allergies cases data: " & ex.Message)
        End Try
        Return 0
    End Function
    Private Sub PanelAllergiesEmployee_Paint(sender As Object, e As PaintEventArgs) Handles PanelAllergiesEmployee.Paint
        If comboBoxPeriod.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a time period from the dropdown.")
            Return
        End If
        Dim totalCases As Integer = GetTotalAllergiesEmployeeForPeriod(comboBoxPeriod.SelectedItem.ToString())
        Dim selectedPeriod As String = comboBoxPeriod.SelectedItem.ToString()
        Dim titleText As String = "Allergies Cases Report"
        Dim totalCasesText As String = $"Total Cases Reported: {totalCases}"
        Dim periodText As String = $"Selected Period: {selectedPeriod}"
        Dim healthAdviceText = "Health Tip: Encourage individuals to stay hydrated, maintain a clean environment, and avoid known allergens to reduce the risk of allergic reactions."
        Dim actionRequiredText As String = "Action Required: Consider reviewing clinic records to identify patterns or recurring issues."
        Dim dataSourceText As String = "Source: Data extracted from Xavier Academy's employee consultation database."
        Dim disclaimerText As String = "Disclaimer: The data reflects only reported cases. Undiagnosed or unreported cases may not be included."
        Dim graphics As Graphics = e.Graphics
        Dim fontSmall As New Font("Arial", 8, FontStyle.Regular)
        Dim fontBold As New Font("Arial", 10, FontStyle.Bold)
        Dim brush As New SolidBrush(Color.Black)
        Dim startY As Integer = 5
        Dim lineHeight As Integer = 15 ' Line spacing for small text
        Dim marginLeft As Integer = 10

        graphics.DrawString(titleText, fontBold, brush, marginLeft, startY)
        graphics.DrawString(totalCasesText, fontSmall, brush, marginLeft, startY + lineHeight)
        graphics.DrawString(periodText, fontSmall, brush, marginLeft, startY + lineHeight * 2)
        graphics.DrawString(healthAdviceText, fontSmall, brush, marginLeft, startY + lineHeight * 3)
        graphics.DrawString(actionRequiredText, fontSmall, brush, marginLeft, startY + lineHeight * 4)
        graphics.DrawString(dataSourceText, fontSmall, brush, marginLeft, startY + lineHeight * 5)
        graphics.DrawString(disclaimerText, fontSmall, brush, marginLeft, startY + lineHeight * 6)
    End Sub
















    Private Sub FetchColdsStudentData(selectedPeriod As String)
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT sp.patientID, sp.studentID, sp.Fname, sp.Lname, sp.Age, c.GradeSec, c.visitDate, c.con_note AS Remarks, c.CaseDetails 
                           FROM studentsprofile sp 
                           INNER JOIN consultation c ON sp.patientID = c.StudentPatientID 
                           WHERE c.Colds = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Pagination (Modify as needed)
        query &= " LIMIT @Offset, @RowsPerPage"

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)
                    command.Parameters.AddWithValue("@Offset", currentPage * rowsPerPage)
                    command.Parameters.AddWithValue("@RowsPerPage", rowsPerPage)

                    connection.Open()
                    Dim adapter As New MySqlDataAdapter(command)
                    Dim dataTable As New DataTable()
                    adapter.Fill(dataTable)

                    ' Bind data to DataGridView
                    DataGridViewColdsStudent.DataSource = dataTable
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching cases data: " & ex.Message)
        End Try
    End Sub
    Private Function GetTotalColdsStudentForPeriod(selectedPeriod As String) As Integer
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT COUNT(*) 
                           FROM studentsprofile sp 
                           INNER JOIN consultation c ON sp.patientID = c.StudentPatientID 
                           WHERE c.Colds = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return 0 ' Return 0 instead of Exit Sub
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)

                    connection.Open()
                    Dim result As Object = command.ExecuteScalar()
                    If result IsNot Nothing Then
                        Return Convert.ToInt32(result)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching colds cases data: " & ex.Message)
        End Try
        Return 0
    End Function
    Private Sub PanelColdsStud_Paint(sender As Object, e As PaintEventArgs) Handles PanelColdsStud.Paint
        If comboBoxPeriod.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a time period from the dropdown.")
            Return
        End If
        Dim totalCases = GetTotalColdsStudentForPeriod(comboBoxPeriod.SelectedItem.ToString)
        Dim selectedPeriod = comboBoxPeriod.SelectedItem.ToString
        Dim titleText = "Colds Cases Report"
        Dim totalCasesText = $"Total Cases Reported: {totalCases}"
        Dim periodText = $"Selected Period: {selectedPeriod}"
        Dim healthAdviceText = "Health Tip: Stay hydrated, get plenty of rest, and consume vitamin-rich foods to support your immune system and recover quickly from colds."
        Dim actionRequiredText = "Action Required: Consider reviewing clinic records to identify patterns or recurring issues."
        Dim dataSourceText = "Source: Data extracted from Xavier Academy's student consultation database."
        Dim disclaimerText = "Disclaimer: The data reflects only reported cases. Undiagnosed or unreported cases may not be included."
        Dim graphics = e.Graphics
        Dim fontSmall As New Font("Arial", 8, FontStyle.Regular)
        Dim fontBold As New Font("Arial", 10, FontStyle.Bold)
        Dim brush As New SolidBrush(Color.Black)
        Dim startY = 5
        Dim lineHeight = 15
        Dim marginLeft = 10
        graphics.DrawString(titleText, fontBold, brush, marginLeft, startY)
        graphics.DrawString(totalCasesText, fontSmall, brush, marginLeft, startY + lineHeight)
        graphics.DrawString(periodText, fontSmall, brush, marginLeft, startY + lineHeight * 2)
        graphics.DrawString(healthAdviceText, fontSmall, brush, marginLeft, startY + lineHeight * 3)
        graphics.DrawString(actionRequiredText, fontSmall, brush, marginLeft, startY + lineHeight * 4)
        graphics.DrawString(dataSourceText, fontSmall, brush, marginLeft, startY + lineHeight * 5)
        graphics.DrawString(disclaimerText, fontSmall, brush, marginLeft, startY + lineHeight * 6)
    End Sub
    Private Sub FetchColdsEmployeeData(selectedPeriod As String)
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT ep.patientID, ep.employeeID, ep.eFname, ep.eLname, ep.eAge, ep.position, c.visitDate, 
                                  c.con_note AS Remarks, c.CaseDetails 
                           FROM employeeprofile ep 
                           INNER JOIN consultation c ON ep.patientID = c.EmployeePatientID 
                           WHERE c.Colds = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Add pagination if necessary
        If rowsPerPage > 0 Then
            query &= " LIMIT @Offset, @RowsPerPage"
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    ' Add date range parameters
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)

                    ' Add pagination parameters if applicable
                    If rowsPerPage > 0 Then
                        command.Parameters.AddWithValue("@Offset", currentPage * rowsPerPage)
                        command.Parameters.AddWithValue("@RowsPerPage", rowsPerPage)
                    End If

                    connection.Open()
                    Dim adapter As New MySqlDataAdapter(command)
                    Dim dataTable As New DataTable()
                    adapter.Fill(dataTable)
                    DataGridViewColdsEmployee.DataSource = dataTable
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching cases data: " & ex.Message)
        End Try
    End Sub
    Private Function GetTotalColdsEmployeeForPeriod(selectedPeriod As String) As Integer
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT COUNT(*) 
                           FROM employeeprofile ep 
                           INNER JOIN consultation c ON ep.patientID = c.EmployeePatientID 
                           WHERE c.Colds = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return 0 ' Corrected from Exit Sub
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)

                    connection.Open()
                    Dim result As Object = command.ExecuteScalar()
                    If result IsNot Nothing Then
                        Return Convert.ToInt32(result)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching colds cases data: " & ex.Message)
        End Try
        Return 0
    End Function
    Private Sub PanelColdsEmployee_Paint(sender As Object, e As PaintEventArgs) Handles PanelColdsEmployee.Paint
        If comboBoxPeriod.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a time period from the dropdown.")
            Return
        End If
        Dim totalCases As Integer = GetTotalColdsEmployeeForPeriod(comboBoxPeriod.SelectedItem.ToString())
        Dim selectedPeriod As String = comboBoxPeriod.SelectedItem.ToString()
        Dim titleText As String = "Colds Cases Report"
        Dim totalCasesText As String = $"Total Cases Reported: {totalCases}"
        Dim periodText As String = $"Selected Period: {selectedPeriod}"
        Dim healthAdviceText = "Health Tip: Stay hydrated, get plenty of rest, and consume vitamin-rich foods to support your immune system and recover quickly from colds."
        Dim actionRequiredText As String = "Action Required: Consider reviewing clinic records to identify patterns or recurring issues."
        Dim dataSourceText As String = "Source: Data extracted from Xavier Academy's employee consultation database."
        Dim disclaimerText As String = "Disclaimer: The data reflects only reported cases. Undiagnosed or unreported cases may not be included."
        Dim graphics As Graphics = e.Graphics
        Dim fontSmall As New Font("Arial", 8, FontStyle.Regular)
        Dim fontBold As New Font("Arial", 10, FontStyle.Bold)
        Dim brush As New SolidBrush(Color.Black)
        Dim startY As Integer = 5
        Dim lineHeight As Integer = 15 ' Line spacing for small text
        Dim marginLeft As Integer = 10

        graphics.DrawString(titleText, fontBold, brush, marginLeft, startY)
        graphics.DrawString(totalCasesText, fontSmall, brush, marginLeft, startY + lineHeight)
        graphics.DrawString(periodText, fontSmall, brush, marginLeft, startY + lineHeight * 2)
        graphics.DrawString(healthAdviceText, fontSmall, brush, marginLeft, startY + lineHeight * 3)
        graphics.DrawString(actionRequiredText, fontSmall, brush, marginLeft, startY + lineHeight * 4)
        graphics.DrawString(dataSourceText, fontSmall, brush, marginLeft, startY + lineHeight * 5)
        graphics.DrawString(disclaimerText, fontSmall, brush, marginLeft, startY + lineHeight * 6)
    End Sub















    Private Sub FetchCoughStudentData(selectedPeriod As String)
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT sp.patientID, sp.studentID, sp.Fname, sp.Lname, sp.Age, c.GradeSec, c.visitDate, c.con_note AS Remarks, c.CaseDetails 
                           FROM studentsprofile sp 
                           INNER JOIN consultation c ON sp.patientID = c.StudentPatientID 
                           WHERE c.Cough = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Pagination (Modify as needed)
        query &= " LIMIT @Offset, @RowsPerPage"

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)
                    command.Parameters.AddWithValue("@Offset", currentPage * rowsPerPage)
                    command.Parameters.AddWithValue("@RowsPerPage", rowsPerPage)

                    connection.Open()
                    Dim adapter As New MySqlDataAdapter(command)
                    Dim dataTable As New DataTable()
                    adapter.Fill(dataTable)

                    ' Bind data to DataGridView
                    DataGridViewCoughStudent.DataSource = dataTable
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching cases data: " & ex.Message)
        End Try
    End Sub
    Private Function GetTotalCoughStudentForPeriod(selectedPeriod As String) As Integer
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT COUNT(*) 
                           FROM studentsprofile sp 
                           INNER JOIN consultation c ON sp.patientID = c.StudentPatientID 
                           WHERE c.Cough = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return 0 ' Return 0 instead of Exit Sub
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)

                    connection.Open()
                    Dim result As Object = command.ExecuteScalar()
                    If result IsNot Nothing Then
                        Return Convert.ToInt32(result)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching cough cases data: " & ex.Message)
        End Try
        Return 0
    End Function
    Private Sub PanelCoughStud_Paint(sender As Object, e As PaintEventArgs) Handles PanelCoughStud.Paint
        If comboBoxPeriod.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a time period from the dropdown.")
            Return
        End If
        Dim totalCases = GetTotalCoughStudentForPeriod(comboBoxPeriod.SelectedItem.ToString)
        Dim selectedPeriod = comboBoxPeriod.SelectedItem.ToString
        Dim titleText = "Cough Cases Report"
        Dim totalCasesText = $"Total Cases Reported: {totalCases}"
        Dim periodText = $"Selected Period: {selectedPeriod}"
        Dim healthAdviceText = "Health Tip: Stay hydrated, soothe your throat with warm liquids like honey and lemon tea, and avoid irritants such as smoke to help ease a cough."
        Dim actionRequiredText = "Action Required: Consider reviewing clinic records to identify patterns or recurring issues."
        Dim dataSourceText = "Source: Data extracted from Xavier Academy's student consultation database."
        Dim disclaimerText = "Disclaimer: The data reflects only reported cases. Undiagnosed or unreported cases may not be included."
        Dim graphics = e.Graphics
        Dim fontSmall As New Font("Arial", 8, FontStyle.Regular)
        Dim fontBold As New Font("Arial", 10, FontStyle.Bold)
        Dim brush As New SolidBrush(Color.Black)
        Dim startY = 5
        Dim lineHeight = 15
        Dim marginLeft = 10
        graphics.DrawString(titleText, fontBold, brush, marginLeft, startY)
        graphics.DrawString(totalCasesText, fontSmall, brush, marginLeft, startY + lineHeight)
        graphics.DrawString(periodText, fontSmall, brush, marginLeft, startY + lineHeight * 2)
        graphics.DrawString(healthAdviceText, fontSmall, brush, marginLeft, startY + lineHeight * 3)
        graphics.DrawString(actionRequiredText, fontSmall, brush, marginLeft, startY + lineHeight * 4)
        graphics.DrawString(dataSourceText, fontSmall, brush, marginLeft, startY + lineHeight * 5)
        graphics.DrawString(disclaimerText, fontSmall, brush, marginLeft, startY + lineHeight * 6)
    End Sub
    Private Sub FetchCoughEmployeeData(selectedPeriod As String)
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT ep.patientID, ep.employeeID, ep.eFname, ep.eLname, ep.eAge, ep.position, c.visitDate, 
                                  c.con_note AS Remarks, c.CaseDetails 
                           FROM employeeprofile ep 
                           INNER JOIN consultation c ON ep.patientID = c.EmployeePatientID 
                           WHERE c.Cough = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Add pagination if necessary
        If rowsPerPage > 0 Then
            query &= " LIMIT @Offset, @RowsPerPage"
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    ' Add date range parameters
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)

                    ' Add pagination parameters if applicable
                    If rowsPerPage > 0 Then
                        command.Parameters.AddWithValue("@Offset", currentPage * rowsPerPage)
                        command.Parameters.AddWithValue("@RowsPerPage", rowsPerPage)
                    End If

                    connection.Open()
                    Dim adapter As New MySqlDataAdapter(command)
                    Dim dataTable As New DataTable()
                    adapter.Fill(dataTable)
                    DataGridViewCoughEmployee.DataSource = dataTable
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching cases data: " & ex.Message)
        End Try
    End Sub
    Private Function GetTotalCoughEmployeeForPeriod(selectedPeriod As String) As Integer
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT COUNT(*) 
                           FROM employeeprofile ep 
                           INNER JOIN consultation c ON ep.patientID = c.EmployeePatientID 
                           WHERE c.Cough = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return 0 ' Corrected from Exit Sub
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)

                    connection.Open()
                    Dim result As Object = command.ExecuteScalar()
                    If result IsNot Nothing Then
                        Return Convert.ToInt32(result)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching cough cases data: " & ex.Message)
        End Try
        Return 0
    End Function
    Private Sub PanelCoughEmployee_Paint(sender As Object, e As PaintEventArgs) Handles PanelCoughEmployee.Paint
        If comboBoxPeriod.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a time period from the dropdown.")
            Return
        End If
        Dim totalCases As Integer = GetTotalCoughEmployeeForPeriod(comboBoxPeriod.SelectedItem.ToString())
        Dim selectedPeriod As String = comboBoxPeriod.SelectedItem.ToString()
        Dim titleText As String = "Cough Cases Report"
        Dim totalCasesText As String = $"Total Cases Reported: {totalCases}"
        Dim periodText As String = $"Selected Period: {selectedPeriod}"
        Dim healthAdviceText = "Health Tip: Stay hydrated, soothe your throat with warm liquids like honey and lemon tea, and avoid irritants such as smoke to help ease a cough."
        Dim actionRequiredText As String = "Action Required: Consider reviewing clinic records to identify patterns or recurring issues."
        Dim dataSourceText As String = "Source: Data extracted from Xavier Academy's employee consultation database."
        Dim disclaimerText As String = "Disclaimer: The data reflects only reported cases. Undiagnosed or unreported cases may not be included."
        Dim graphics As Graphics = e.Graphics
        Dim fontSmall As New Font("Arial", 8, FontStyle.Regular)
        Dim fontBold As New Font("Arial", 10, FontStyle.Bold)
        Dim brush As New SolidBrush(Color.Black)
        Dim startY As Integer = 5
        Dim lineHeight As Integer = 15 ' Line spacing for small text
        Dim marginLeft As Integer = 10
        graphics.DrawString(titleText, fontBold, brush, marginLeft, startY)
        graphics.DrawString(totalCasesText, fontSmall, brush, marginLeft, startY + lineHeight)
        graphics.DrawString(periodText, fontSmall, brush, marginLeft, startY + lineHeight * 2)
        graphics.DrawString(healthAdviceText, fontSmall, brush, marginLeft, startY + lineHeight * 3)
        graphics.DrawString(actionRequiredText, fontSmall, brush, marginLeft, startY + lineHeight * 4)
        graphics.DrawString(dataSourceText, fontSmall, brush, marginLeft, startY + lineHeight * 5)
        graphics.DrawString(disclaimerText, fontSmall, brush, marginLeft, startY + lineHeight * 6)
    End Sub














    Private Sub FetchDifficultyOfBreathingStudentData(selectedPeriod As String)
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT sp.patientID, sp.studentID, sp.Fname, sp.Lname, sp.Age, c.GradeSec, c.visitDate, c.con_note AS Remarks, c.CaseDetails 
                           FROM studentsprofile sp 
                           INNER JOIN consultation c ON sp.patientID = c.StudentPatientID 
                           WHERE c.DifficultyOfBreathing = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Pagination (Modify as needed)
        query &= " LIMIT @Offset, @RowsPerPage"

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)
                    command.Parameters.AddWithValue("@Offset", currentPage * rowsPerPage)
                    command.Parameters.AddWithValue("@RowsPerPage", rowsPerPage)

                    connection.Open()
                    Dim adapter As New MySqlDataAdapter(command)
                    Dim dataTable As New DataTable()
                    adapter.Fill(dataTable)

                    ' Bind data to DataGridView
                    DataGridViewDifficultOfBreathingStudent.DataSource = dataTable
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching cases data: " & ex.Message)
        End Try
    End Sub

    Private Function GetTotalDifficultyofBreathingStudentForPeriod(selectedPeriod As String) As Integer
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT COUNT(*) 
                           FROM studentsprofile sp 
                           INNER JOIN consultation c ON sp.patientID = c.StudentPatientID 
                           WHERE c.DifficultyOfBreathing = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return 0 ' Return 0 instead of Exit Sub
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)

                    connection.Open()
                    Dim result As Object = command.ExecuteScalar()
                    If result IsNot Nothing Then
                        Return Convert.ToInt32(result)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching Difficulty of Breathing cases data: " & ex.Message)
        End Try
        Return 0
    End Function
    Private Sub PanelDifficultyofBreathingStud_Paint(sender As Object, e As PaintEventArgs) Handles PanelDifficultyOfBreathingStud.Paint
        If comboBoxPeriod.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a time period from the dropdown.")
            Return
        End If
        Dim totalCases = GetTotalDifficultyofBreathingStudentForPeriod(comboBoxPeriod.SelectedItem.ToString)
        Dim selectedPeriod = comboBoxPeriod.SelectedItem.ToString
        Dim titleText = "Difficulty of Breathing Cases Report"
        Dim totalCasesText = $"Total Cases Reported: {totalCases}"
        Dim periodText = $"Selected Period: {selectedPeriod}"
        Dim healthAdviceText = "Health Tip: Stay calm, sit upright, avoid triggers, and seek fresh air. Consult a healthcare professional if symptoms worsen."
        Dim actionRequiredText = "Action Required: Consider reviewing clinic records to identify patterns or recurring issues."
        Dim dataSourceText = "Source: Data extracted from Xavier Academy's student consultation database."
        Dim disclaimerText = "Disclaimer: The data reflects only reported cases. Undiagnosed or unreported cases may not be included."
        Dim graphics = e.Graphics
        Dim fontSmall As New Font("Arial", 8, FontStyle.Regular)
        Dim fontBold As New Font("Arial", 10, FontStyle.Bold)
        Dim brush As New SolidBrush(Color.Black)
        Dim startY = 5
        Dim lineHeight = 15
        Dim marginLeft = 10
        graphics.DrawString(titleText, fontBold, brush, marginLeft, startY)
        graphics.DrawString(totalCasesText, fontSmall, brush, marginLeft, startY + lineHeight)
        graphics.DrawString(periodText, fontSmall, brush, marginLeft, startY + lineHeight * 2)
        graphics.DrawString(healthAdviceText, fontSmall, brush, marginLeft, startY + lineHeight * 3)
        graphics.DrawString(actionRequiredText, fontSmall, brush, marginLeft, startY + lineHeight * 4)
        graphics.DrawString(dataSourceText, fontSmall, brush, marginLeft, startY + lineHeight * 5)
        graphics.DrawString(disclaimerText, fontSmall, brush, marginLeft, startY + lineHeight * 6)
    End Sub
    Private Sub FetchDifficultyOfBreathingEmployeeData(selectedPeriod As String)
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT ep.patientID, ep.employeeID, ep.eFname, ep.eLname, ep.eAge, ep.position, c.visitDate, 
                                  c.con_note AS Remarks, c.CaseDetails 
                           FROM employeeprofile ep 
                           INNER JOIN consultation c ON ep.patientID = c.EmployeePatientID 
                           WHERE c.DifficultyOfBreathing = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Add pagination if necessary
        If rowsPerPage > 0 Then
            query &= " LIMIT @Offset, @RowsPerPage"
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    ' Add date range parameters
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)

                    ' Add pagination parameters if applicable
                    If rowsPerPage > 0 Then
                        command.Parameters.AddWithValue("@Offset", currentPage * rowsPerPage)
                        command.Parameters.AddWithValue("@RowsPerPage", rowsPerPage)
                    End If

                    connection.Open()
                    Dim adapter As New MySqlDataAdapter(command)
                    Dim dataTable As New DataTable()
                    adapter.Fill(dataTable)
                    DataGridViewDifficultOfBreathingEmployee.DataSource = dataTable
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching cases data: " & ex.Message)
        End Try
    End Sub

    Private Function GetTotalDifficultyofBreathingEmployeeForPeriod(selectedPeriod As String) As Integer
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT COUNT(*) 
                           FROM employeeprofile ep 
                           INNER JOIN consultation c ON ep.patientID = c.EmployeePatientID 
                           WHERE c.DifficultyOfBreathing = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return 0 ' Corrected from Exit Sub
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)

                    connection.Open()
                    Dim result As Object = command.ExecuteScalar()
                    If result IsNot Nothing Then
                        Return Convert.ToInt32(result)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching Difficulty of Breathing cases data: " & ex.Message)
        End Try
        Return 0
    End Function
    Private Sub PanelDifficultyofBreathingEmployee_Paint(sender As Object, e As PaintEventArgs) Handles PanelDifficultyOfBreathingEmployee.Paint
        If comboBoxPeriod.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a time period from the dropdown.")
            Return
        End If
        Dim totalCases As Integer = GetTotalDifficultyofBreathingEmployeeForPeriod(comboBoxPeriod.SelectedItem.ToString())
        Dim selectedPeriod As String = comboBoxPeriod.SelectedItem.ToString()
        Dim titleText As String = "Difficulty of Breathing Cases Report"
        Dim totalCasesText As String = $"Total Cases Reported: {totalCases}"
        Dim periodText As String = $"Selected Period: {selectedPeriod}"
        Dim healthAdviceText = "Health Tip: Stay calm, sit upright, avoid triggers, and seek fresh air. Consult a healthcare professional if symptoms worsen."
        Dim actionRequiredText As String = "Action Required: Consider reviewing clinic records to identify patterns or recurring issues."
        Dim dataSourceText As String = "Source: Data extracted from Xavier Academy's employee consultation database."
        Dim disclaimerText As String = "Disclaimer: The data reflects only reported cases. Undiagnosed or unreported cases may not be included."
        Dim graphics As Graphics = e.Graphics
        Dim fontSmall As New Font("Arial", 8, FontStyle.Regular)
        Dim fontBold As New Font("Arial", 10, FontStyle.Bold)
        Dim brush As New SolidBrush(Color.Black)
        Dim startY As Integer = 5
        Dim lineHeight As Integer = 15 ' Line spacing for small text
        Dim marginLeft As Integer = 10
        graphics.DrawString(titleText, fontBold, brush, marginLeft, startY)
        graphics.DrawString(totalCasesText, fontSmall, brush, marginLeft, startY + lineHeight)
        graphics.DrawString(periodText, fontSmall, brush, marginLeft, startY + lineHeight * 2)
        graphics.DrawString(healthAdviceText, fontSmall, brush, marginLeft, startY + lineHeight * 3)
        graphics.DrawString(actionRequiredText, fontSmall, brush, marginLeft, startY + lineHeight * 4)
        graphics.DrawString(dataSourceText, fontSmall, brush, marginLeft, startY + lineHeight * 5)
        graphics.DrawString(disclaimerText, fontSmall, brush, marginLeft, startY + lineHeight * 6)
    End Sub








    Private Sub FetchDysmenorrheaStudentData(selectedPeriod As String)
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT sp.patientID, sp.studentID, sp.Fname, sp.Lname, sp.Age, c.GradeSec, c.visitDate, c.con_note AS Remarks, c.CaseDetails 
                           FROM studentsprofile sp 
                           INNER JOIN consultation c ON sp.patientID = c.StudentPatientID 
                           WHERE c.Dysmenorrhea = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Pagination (Modify as needed)
        query &= " LIMIT @Offset, @RowsPerPage"

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)
                    command.Parameters.AddWithValue("@Offset", currentPage * rowsPerPage)
                    command.Parameters.AddWithValue("@RowsPerPage", rowsPerPage)

                    connection.Open()
                    Dim adapter As New MySqlDataAdapter(command)
                    Dim dataTable As New DataTable()
                    adapter.Fill(dataTable)

                    ' Bind data to DataGridView
                    DataGridViewDysmenorrheaStudent.DataSource = dataTable
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching cases data: " & ex.Message)
        End Try
    End Sub


    Private Function GetTotalDysmenorrheaStudentForPeriod(selectedPeriod As String) As Integer
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT COUNT(*) 
                           FROM studentsprofile sp 
                           INNER JOIN consultation c ON sp.patientID = c.StudentPatientID 
                           WHERE c.Dysmenorrhea = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return 0 ' Return 0 instead of Exit Sub
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)

                    connection.Open()
                    Dim result As Object = command.ExecuteScalar()
                    If result IsNot Nothing Then
                        Return Convert.ToInt32(result)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching Dysmenorrhea cases data: " & ex.Message)
        End Try
        Return 0
    End Function
    Private Sub PanelDysmenorrheaStud_Paint(sender As Object, e As PaintEventArgs) Handles PanelDysmenorrheaStud.Paint
        If comboBoxPeriod.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a time period from the dropdown.")
            Return
        End If
        Dim totalCases = GetTotalDysmenorrheaStudentForPeriod(comboBoxPeriod.SelectedItem.ToString)
        Dim selectedPeriod = comboBoxPeriod.SelectedItem.ToString
        Dim titleText = "Dysmenorrhea Cases Report"
        Dim totalCasesText = $"Total Cases Reported: {totalCases}"
        Dim periodText = $"Selected Period: {selectedPeriod}"
        Dim healthAdviceText = "Health Tip: Apply a warm compress, stay hydrated, and try light exercise for dysmenorrhea relief. Consult a professional if pain persists."
        Dim actionRequiredText = "Action Required: Consider reviewing clinic records to identify patterns or recurring issues."
        Dim dataSourceText = "Source: Data extracted from Xavier Academy's student consultation database."
        Dim disclaimerText = "Disclaimer: The data reflects only reported cases. Undiagnosed or unreported cases may not be included."
        Dim graphics = e.Graphics
        Dim fontSmall As New Font("Arial", 8, FontStyle.Regular)
        Dim fontBold As New Font("Arial", 10, FontStyle.Bold)
        Dim brush As New SolidBrush(Color.Black)
        Dim startY = 5
        Dim lineHeight = 15
        Dim marginLeft = 10
        graphics.DrawString(titleText, fontBold, brush, marginLeft, startY)
        graphics.DrawString(totalCasesText, fontSmall, brush, marginLeft, startY + lineHeight)
        graphics.DrawString(periodText, fontSmall, brush, marginLeft, startY + lineHeight * 2)
        graphics.DrawString(healthAdviceText, fontSmall, brush, marginLeft, startY + lineHeight * 3)
        graphics.DrawString(actionRequiredText, fontSmall, brush, marginLeft, startY + lineHeight * 4)
        graphics.DrawString(dataSourceText, fontSmall, brush, marginLeft, startY + lineHeight * 5)
        graphics.DrawString(disclaimerText, fontSmall, brush, marginLeft, startY + lineHeight * 6)
    End Sub
    Private Sub FetchDysmenorrheaEmployeeData(selectedPeriod As String)
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT ep.patientID, ep.employeeID, ep.eFname, ep.eLname, ep.eAge, ep.position, c.visitDate, 
                                  c.con_note AS Remarks, c.CaseDetails 
                           FROM employeeprofile ep 
                           INNER JOIN consultation c ON ep.patientID = c.EmployeePatientID 
                           WHERE c.Dysmenorrhea = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Add pagination if necessary
        If rowsPerPage > 0 Then
            query &= " LIMIT @Offset, @RowsPerPage"
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    ' Add date range parameters
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)

                    ' Add pagination parameters if applicable
                    If rowsPerPage > 0 Then
                        command.Parameters.AddWithValue("@Offset", currentPage * rowsPerPage)
                        command.Parameters.AddWithValue("@RowsPerPage", rowsPerPage)
                    End If

                    connection.Open()
                    Dim adapter As New MySqlDataAdapter(command)
                    Dim dataTable As New DataTable()
                    adapter.Fill(dataTable)
                    DataGridViewDysmenorrheaEmployee.DataSource = dataTable
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching cases data: " & ex.Message)
        End Try
    End Sub


    Private Function GetTotalDysmenorrheaEmployeeForPeriod(selectedPeriod As String) As Integer
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT COUNT(*) 
                           FROM employeeprofile ep 
                           INNER JOIN consultation c ON ep.patientID = c.EmployeePatientID 
                           WHERE c.Dysmenorrhea = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return 0 ' Corrected from Exit Sub
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)

                    connection.Open()
                    Dim result As Object = command.ExecuteScalar()
                    If result IsNot Nothing Then
                        Return Convert.ToInt32(result)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching Dysmenorrhea cases data: " & ex.Message)
        End Try
        Return 0
    End Function
    Private Sub PanelDysmenorrheaEmployee_Paint(sender As Object, e As PaintEventArgs) Handles PanelDysmenorrheaEmployee.Paint
        If comboBoxPeriod.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a time period from the dropdown.")
            Return
        End If
        Dim totalCases As Integer = GetTotalDysmenorrheaEmployeeForPeriod(comboBoxPeriod.SelectedItem.ToString())
        Dim selectedPeriod As String = comboBoxPeriod.SelectedItem.ToString()
        Dim titleText As String = "Dysmenorrhea Cases Report"
        Dim totalCasesText As String = $"Total Cases Reported: {totalCases}"
        Dim periodText As String = $"Selected Period: {selectedPeriod}"
        Dim healthAdviceText = "Health Tip: Apply a warm compress, stay hydrated, and try light exercise for dysmenorrhea relief. Consult a professional if pain persists."
        Dim actionRequiredText As String = "Action Required: Consider reviewing clinic records to identify patterns or recurring issues."
        Dim dataSourceText As String = "Source: Data extracted from Xavier Academy's employee consultation database."
        Dim disclaimerText As String = "Disclaimer: The data reflects only reported cases. Undiagnosed or unreported cases may not be included."
        Dim graphics As Graphics = e.Graphics
        Dim fontSmall As New Font("Arial", 8, FontStyle.Regular)
        Dim fontBold As New Font("Arial", 10, FontStyle.Bold)
        Dim brush As New SolidBrush(Color.Black)
        Dim startY As Integer = 5
        Dim lineHeight As Integer = 15 ' Line spacing for small text
        Dim marginLeft As Integer = 10
        graphics.DrawString(titleText, fontBold, brush, marginLeft, startY)
        graphics.DrawString(totalCasesText, fontSmall, brush, marginLeft, startY + lineHeight)
        graphics.DrawString(periodText, fontSmall, brush, marginLeft, startY + lineHeight * 2)
        graphics.DrawString(healthAdviceText, fontSmall, brush, marginLeft, startY + lineHeight * 3)
        graphics.DrawString(actionRequiredText, fontSmall, brush, marginLeft, startY + lineHeight * 4)
        graphics.DrawString(dataSourceText, fontSmall, brush, marginLeft, startY + lineHeight * 5)
        graphics.DrawString(disclaimerText, fontSmall, brush, marginLeft, startY + lineHeight * 6)
    End Sub












    Private Sub FetchFeverStudentData(selectedPeriod As String)
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT sp.patientID, sp.studentID, sp.Fname, sp.Lname, sp.Age, c.GradeSec, c.visitDate, c.con_note AS Remarks, c.CaseDetails 
                           FROM studentsprofile sp 
                           INNER JOIN consultation c ON sp.patientID = c.StudentPatientID 
                           WHERE c.Fever = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Pagination (Modify as needed)
        query &= " LIMIT @Offset, @RowsPerPage"

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)
                    command.Parameters.AddWithValue("@Offset", currentPage * rowsPerPage)
                    command.Parameters.AddWithValue("@RowsPerPage", rowsPerPage)

                    connection.Open()
                    Dim adapter As New MySqlDataAdapter(command)
                    Dim dataTable As New DataTable()
                    adapter.Fill(dataTable)

                    ' Bind data to DataGridView
                    DataGridViewFeverStudent.DataSource = dataTable
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching cases data: " & ex.Message)
        End Try
    End Sub

    Private Function GetTotalFeverStudentForPeriod(selectedPeriod As String) As Integer

        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT COUNT(*) 
                           FROM studentsprofile sp 
                           INNER JOIN consultation c ON sp.patientID = c.StudentPatientID 
                           WHERE c.Fever = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return 0 ' Return 0 instead of Exit Sub
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)

                    connection.Open()
                    Dim result As Object = command.ExecuteScalar()
                    If result IsNot Nothing Then
                        Return Convert.ToInt32(result)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching Fever cases data: " & ex.Message)
        End Try
        Return 0
    End Function
    Private Sub PanelFeverStud_Paint(sender As Object, e As PaintEventArgs) Handles PanelFeverStud.Paint
        If comboBoxPeriod.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a time period from the dropdown.")
            Return
        End If
        Dim totalCases = GetTotalFeverStudentForPeriod(comboBoxPeriod.SelectedItem.ToString)
        Dim selectedPeriod = comboBoxPeriod.SelectedItem.ToString
        Dim titleText = "Fever Cases Report"
        Dim totalCasesText = $"Total Cases Reported: {totalCases}"
        Dim periodText = $"Selected Period: {selectedPeriod}"
        Dim healthAdviceText = "Health Tip: Rest, stay hydrated, and use fever-reducing medications if necessary. Seek medical attention if fever persists or is accompanied by severe symptoms."
        Dim actionRequiredText = "Action Required: Consider reviewing clinic records to identify patterns or recurring issues."
        Dim dataSourceText = "Source: Data extracted from Xavier Academy's student consultation database."
        Dim disclaimerText = "Disclaimer: The data reflects only reported cases. Undiagnosed or unreported cases may not be included."
        Dim graphics = e.Graphics
        Dim fontSmall As New Font("Arial", 8, FontStyle.Regular)
        Dim fontBold As New Font("Arial", 10, FontStyle.Bold)
        Dim brush As New SolidBrush(Color.Black)
        Dim startY = 5
        Dim lineHeight = 15
        Dim marginLeft = 10
        graphics.DrawString(titleText, fontBold, brush, marginLeft, startY)
        graphics.DrawString(totalCasesText, fontSmall, brush, marginLeft, startY + lineHeight)
        graphics.DrawString(periodText, fontSmall, brush, marginLeft, startY + lineHeight * 2)
        graphics.DrawString(healthAdviceText, fontSmall, brush, marginLeft, startY + lineHeight * 3)
        graphics.DrawString(actionRequiredText, fontSmall, brush, marginLeft, startY + lineHeight * 4)
        graphics.DrawString(dataSourceText, fontSmall, brush, marginLeft, startY + lineHeight * 5)
        graphics.DrawString(disclaimerText, fontSmall, brush, marginLeft, startY + lineHeight * 6)
    End Sub
    Private Sub FetchFeverEmployeeData(selectedPeriod As String)
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT ep.patientID, ep.employeeID, ep.eFname, ep.eLname, ep.eAge, ep.position, c.visitDate, 
                                  c.con_note AS Remarks, c.CaseDetails 
                           FROM employeeprofile ep 
                           INNER JOIN consultation c ON ep.patientID = c.EmployeePatientID 
                           WHERE c.Fever = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Add pagination if necessary
        If rowsPerPage > 0 Then
            query &= " LIMIT @Offset, @RowsPerPage"
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    ' Add date range parameters
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)

                    ' Add pagination parameters if applicable
                    If rowsPerPage > 0 Then
                        command.Parameters.AddWithValue("@Offset", currentPage * rowsPerPage)
                        command.Parameters.AddWithValue("@RowsPerPage", rowsPerPage)
                    End If

                    connection.Open()
                    Dim adapter As New MySqlDataAdapter(command)
                    Dim dataTable As New DataTable()
                    adapter.Fill(dataTable)
                    DataGridViewFeverEmployee.DataSource = dataTable
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching cases data: " & ex.Message)
        End Try
    End Sub
    Private Function GetTotalFeverEmployeeForPeriod(selectedPeriod As String) As Integer
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT COUNT(*) 
                           FROM employeeprofile ep 
                           INNER JOIN consultation c ON ep.patientID = c.EmployeePatientID 
                           WHERE c.Fever = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return 0 ' Corrected from Exit Sub
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)

                    connection.Open()
                    Dim result As Object = command.ExecuteScalar()
                    If result IsNot Nothing Then
                        Return Convert.ToInt32(result)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching Fever cases data: " & ex.Message)
        End Try
        Return 0
    End Function
    Private Sub PanelFeverEmployee_Paint(sender As Object, e As PaintEventArgs) Handles PanelFeverEmployee.Paint
        If comboBoxPeriod.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a time period from the dropdown.")
            Return
        End If
        Dim totalCases As Integer = GetTotalFeverEmployeeForPeriod(comboBoxPeriod.SelectedItem.ToString())
        Dim selectedPeriod As String = comboBoxPeriod.SelectedItem.ToString()
        Dim titleText As String = "Fever Cases Report"
        Dim totalCasesText As String = $"Total Cases Reported: {totalCases}"
        Dim periodText As String = $"Selected Period: {selectedPeriod}"
        Dim healthAdviceText = "Health Tip: Rest, stay hydrated, and use fever-reducing medications if necessary. Seek medical attention if fever persists or is accompanied by severe symptoms."
        Dim actionRequiredText As String = "Action Required: Consider reviewing clinic records to identify patterns or recurring issues."
        Dim dataSourceText As String = "Source: Data extracted from Xavier Academy's employee consultation database."
        Dim disclaimerText As String = "Disclaimer: The data reflects only reported cases. Undiagnosed or unreported cases may not be included."
        Dim graphics As Graphics = e.Graphics
        Dim fontSmall As New Font("Arial", 8, FontStyle.Regular)
        Dim fontBold As New Font("Arial", 10, FontStyle.Bold)
        Dim brush As New SolidBrush(Color.Black)
        Dim startY As Integer = 5
        Dim lineHeight As Integer = 15 ' Line spacing for small text
        Dim marginLeft As Integer = 10
        graphics.DrawString(titleText, fontBold, brush, marginLeft, startY)
        graphics.DrawString(totalCasesText, fontSmall, brush, marginLeft, startY + lineHeight)
        graphics.DrawString(periodText, fontSmall, brush, marginLeft, startY + lineHeight * 2)
        graphics.DrawString(healthAdviceText, fontSmall, brush, marginLeft, startY + lineHeight * 3)
        graphics.DrawString(actionRequiredText, fontSmall, brush, marginLeft, startY + lineHeight * 4)
        graphics.DrawString(dataSourceText, fontSmall, brush, marginLeft, startY + lineHeight * 5)
        graphics.DrawString(disclaimerText, fontSmall, brush, marginLeft, startY + lineHeight * 6)
    End Sub










    Private Sub FetchHeadacheStudentData(selectedPeriod As String)
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT sp.patientID, sp.studentID, sp.Fname, sp.Lname, sp.Age, c.GradeSec, c.visitDate, c.con_note AS Remarks, c.CaseDetails 
                           FROM studentsprofile sp 
                           INNER JOIN consultation c ON sp.patientID = c.StudentPatientID 
                           WHERE c.Headache = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Pagination (Modify as needed)
        query &= " LIMIT @Offset, @RowsPerPage"

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)
                    command.Parameters.AddWithValue("@Offset", currentPage * rowsPerPage)
                    command.Parameters.AddWithValue("@RowsPerPage", rowsPerPage)

                    connection.Open()
                    Dim adapter As New MySqlDataAdapter(command)
                    Dim dataTable As New DataTable()
                    adapter.Fill(dataTable)

                    ' Bind data to DataGridView
                    DataGridViewHeadacheStudent.DataSource = dataTable
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching cases data: " & ex.Message)
        End Try
    End Sub


    Private Function GetTotalHeadacheStudentForPeriod(selectedPeriod As String) As Integer

        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT COUNT(*) 
                           FROM studentsprofile sp 
                           INNER JOIN consultation c ON sp.patientID = c.StudentPatientID 
                           WHERE c.Headache = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return 0 ' Return 0 instead of Exit Sub
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)

                    connection.Open()
                    Dim result As Object = command.ExecuteScalar()
                    If result IsNot Nothing Then
                        Return Convert.ToInt32(result)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching Headache cases data: " & ex.Message)
        End Try
        Return 0
    End Function
    Private Sub PanelHeadacheStud_Paint(sender As Object, e As PaintEventArgs) Handles PanelHeadacheStud.Paint
        If comboBoxPeriod.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a time period from the dropdown.")
            Return
        End If
        Dim totalCases = GetTotalHeadacheStudentForPeriod(comboBoxPeriod.SelectedItem.ToString)
        Dim selectedPeriod = comboBoxPeriod.SelectedItem.ToString
        Dim titleText = "Headache Cases Report"
        Dim totalCasesText = $"Total Cases Reported: {totalCases}"
        Dim periodText = $"Selected Period: {selectedPeriod}"
        Dim healthAdviceText = "Health Tip: Rest in a quiet, dark room, stay hydrated, and apply a cold compress to your forehead to relieve headache symptoms."
        Dim actionRequiredText = "Action Required: Consider reviewing clinic records to identify patterns or recurring issues."
        Dim dataSourceText = "Source: Data extracted from Xavier Academy's student consultation database."
        Dim disclaimerText = "Disclaimer: The data reflects only reported cases. Undiagnosed or unreported cases may not be included."
        Dim graphics = e.Graphics
        Dim fontSmall As New Font("Arial", 8, FontStyle.Regular)
        Dim fontBold As New Font("Arial", 10, FontStyle.Bold)
        Dim brush As New SolidBrush(Color.Black)
        Dim startY = 5
        Dim lineHeight = 15
        Dim marginLeft = 10
        graphics.DrawString(titleText, fontBold, brush, marginLeft, startY)
        graphics.DrawString(totalCasesText, fontSmall, brush, marginLeft, startY + lineHeight)
        graphics.DrawString(periodText, fontSmall, brush, marginLeft, startY + lineHeight * 2)
        graphics.DrawString(healthAdviceText, fontSmall, brush, marginLeft, startY + lineHeight * 3)
        graphics.DrawString(actionRequiredText, fontSmall, brush, marginLeft, startY + lineHeight * 4)
        graphics.DrawString(dataSourceText, fontSmall, brush, marginLeft, startY + lineHeight * 5)
        graphics.DrawString(disclaimerText, fontSmall, brush, marginLeft, startY + lineHeight * 6)
    End Sub

    Private Sub FetchHeadacheEmployeeData(selectedPeriod As String)
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT ep.patientID, ep.employeeID, ep.eFname, ep.eLname, ep.eAge, ep.position, c.visitDate, 
                                  c.con_note AS Remarks, c.CaseDetails 
                           FROM employeeprofile ep 
                           INNER JOIN consultation c ON ep.patientID = c.EmployeePatientID 
                           WHERE c.Headache = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Add pagination if necessary
        If rowsPerPage > 0 Then
            query &= " LIMIT @Offset, @RowsPerPage"
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    ' Add date range parameters
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)

                    ' Add pagination parameters if applicable
                    If rowsPerPage > 0 Then
                        command.Parameters.AddWithValue("@Offset", currentPage * rowsPerPage)
                        command.Parameters.AddWithValue("@RowsPerPage", rowsPerPage)
                    End If

                    connection.Open()
                    Dim adapter As New MySqlDataAdapter(command)
                    Dim dataTable As New DataTable()
                    adapter.Fill(dataTable)
                    DataGridViewHeadacheEmployee.DataSource = dataTable
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching cases data: " & ex.Message)
        End Try
    End Sub

    Private Function GetTotalHeadacheEmployeeForPeriod(selectedPeriod As String) As Integer
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT COUNT(*) 
                           FROM employeeprofile ep 
                           INNER JOIN consultation c ON ep.patientID = c.EmployeePatientID 
                           WHERE c.Headache = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return 0 ' Corrected from Exit Sub
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)

                    connection.Open()
                    Dim result As Object = command.ExecuteScalar()
                    If result IsNot Nothing Then
                        Return Convert.ToInt32(result)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching Headache cases data: " & ex.Message)
        End Try
        Return 0
    End Function
    Private Sub PanelHeadacheEmployee_Paint(sender As Object, e As PaintEventArgs) Handles PanelHeadacheEmployee.Paint
        If comboBoxPeriod.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a time period from the dropdown.")
            Return
        End If
        Dim totalCases As Integer = GetTotalHeadacheEmployeeForPeriod(comboBoxPeriod.SelectedItem.ToString())
        Dim selectedPeriod As String = comboBoxPeriod.SelectedItem.ToString()
        Dim titleText As String = "Headache Cases Report"
        Dim totalCasesText As String = $"Total Cases Reported: {totalCases}"
        Dim periodText As String = $"Selected Period: {selectedPeriod}"
        Dim healthAdviceText = "Health Tip: Rest in a quiet, dark room, stay hydrated, and apply a cold compress to your forehead to relieve headache symptoms."
        Dim actionRequiredText As String = "Action Required: Consider reviewing clinic records to identify patterns or recurring issues."
        Dim dataSourceText As String = "Source: Data extracted from Xavier Academy's employee consultation database."
        Dim disclaimerText As String = "Disclaimer: The data reflects only reported cases. Undiagnosed or unreported cases may not be included."
        Dim graphics As Graphics = e.Graphics
        Dim fontSmall As New Font("Arial", 8, FontStyle.Regular)
        Dim fontBold As New Font("Arial", 10, FontStyle.Bold)
        Dim brush As New SolidBrush(Color.Black)
        Dim startY As Integer = 5
        Dim lineHeight As Integer = 15 ' Line spacing for small text
        Dim marginLeft As Integer = 10
        graphics.DrawString(titleText, fontBold, brush, marginLeft, startY)
        graphics.DrawString(totalCasesText, fontSmall, brush, marginLeft, startY + lineHeight)
        graphics.DrawString(periodText, fontSmall, brush, marginLeft, startY + lineHeight * 2)
        graphics.DrawString(healthAdviceText, fontSmall, brush, marginLeft, startY + lineHeight * 3)
        graphics.DrawString(actionRequiredText, fontSmall, brush, marginLeft, startY + lineHeight * 4)
        graphics.DrawString(dataSourceText, fontSmall, brush, marginLeft, startY + lineHeight * 5)
        graphics.DrawString(disclaimerText, fontSmall, brush, marginLeft, startY + lineHeight * 6)
    End Sub








    Private Sub FetchToothacheStudentData(selectedPeriod As String)
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT sp.patientID, sp.studentID, sp.Fname, sp.Lname, sp.Age, c.GradeSec, c.visitDate, c.con_note AS Remarks, c.CaseDetails 
                           FROM studentsprofile sp 
                           INNER JOIN consultation c ON sp.patientID = c.StudentPatientID 
                           WHERE c.Toothache = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Pagination (Modify as needed)
        query &= " LIMIT @Offset, @RowsPerPage"

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)
                    command.Parameters.AddWithValue("@Offset", currentPage * rowsPerPage)
                    command.Parameters.AddWithValue("@RowsPerPage", rowsPerPage)

                    connection.Open()
                    Dim adapter As New MySqlDataAdapter(command)
                    Dim dataTable As New DataTable()
                    adapter.Fill(dataTable)

                    ' Bind data to DataGridView
                    DataGridViewToothacheStudent.DataSource = dataTable
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching cases data: " & ex.Message)
        End Try
    End Sub

    Private Function GetTotalToothacheStudentForPeriod(selectedPeriod As String) As Integer
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT COUNT(*) 
                           FROM studentsprofile sp 
                           INNER JOIN consultation c ON sp.patientID = c.StudentPatientID 
                           WHERE c.Toothache = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return 0 ' Return 0 instead of Exit Sub
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)

                    connection.Open()
                    Dim result As Object = command.ExecuteScalar()
                    If result IsNot Nothing Then
                        Return Convert.ToInt32(result)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching Toothache cases data: " & ex.Message)
        End Try
        Return 0
    End Function
    Private Sub PanelToothacheStud_Paint(sender As Object, e As PaintEventArgs) Handles PanelToothacheStud.Paint
        If comboBoxPeriod.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a time period from the dropdown.")
            Return
        End If
        Dim totalCases = GetTotalToothacheStudentForPeriod(comboBoxPeriod.SelectedItem.ToString)
        Dim selectedPeriod = comboBoxPeriod.SelectedItem.ToString
        Dim titleText = "Toothache Cases Report"
        Dim totalCasesText = $"Total Cases Reported: {totalCases}"
        Dim periodText = $"Selected Period: {selectedPeriod}"
        Dim healthAdviceText = "Health Tip: Rinse your mouth with warm salt water, apply a cold compress to the affected area, and consult a dentist for proper treatment."
        Dim actionRequiredText = "Action Required: Consider reviewing clinic records to identify patterns or recurring issues."
        Dim dataSourceText = "Source: Data extracted from Xavier Academy's student consultation database."
        Dim disclaimerText = "Disclaimer: The data reflects only reported cases. Undiagnosed or unreported cases may not be included."
        Dim graphics = e.Graphics
        Dim fontSmall As New Font("Arial", 8, FontStyle.Regular)
        Dim fontBold As New Font("Arial", 10, FontStyle.Bold)
        Dim brush As New SolidBrush(Color.Black)
        Dim startY = 5
        Dim lineHeight = 15
        Dim marginLeft = 10
        graphics.DrawString(titleText, fontBold, brush, marginLeft, startY)
        graphics.DrawString(totalCasesText, fontSmall, brush, marginLeft, startY + lineHeight)
        graphics.DrawString(periodText, fontSmall, brush, marginLeft, startY + lineHeight * 2)
        graphics.DrawString(healthAdviceText, fontSmall, brush, marginLeft, startY + lineHeight * 3)
        graphics.DrawString(actionRequiredText, fontSmall, brush, marginLeft, startY + lineHeight * 4)
        graphics.DrawString(dataSourceText, fontSmall, brush, marginLeft, startY + lineHeight * 5)
        graphics.DrawString(disclaimerText, fontSmall, brush, marginLeft, startY + lineHeight * 6)
    End Sub
    Private Sub FetchToothacheEmployeeData(selectedPeriod As String)
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT ep.patientID, ep.employeeID, ep.eFname, ep.eLname, ep.eAge, ep.position, c.visitDate, 
                                  c.con_note AS Remarks, c.CaseDetails 
                           FROM employeeprofile ep 
                           INNER JOIN consultation c ON ep.patientID = c.EmployeePatientID 
                           WHERE c.Toothache = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Add pagination if necessary
        If rowsPerPage > 0 Then
            query &= " LIMIT @Offset, @RowsPerPage"
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    ' Add date range parameters
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)

                    ' Add pagination parameters if applicable
                    If rowsPerPage > 0 Then
                        command.Parameters.AddWithValue("@Offset", currentPage * rowsPerPage)
                        command.Parameters.AddWithValue("@RowsPerPage", rowsPerPage)
                    End If

                    connection.Open()
                    Dim adapter As New MySqlDataAdapter(command)
                    Dim dataTable As New DataTable()
                    adapter.Fill(dataTable)
                    DataGridViewToothacheEmployee.DataSource = dataTable
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching cases data: " & ex.Message)
        End Try
    End Sub
    Private Function GetTotalToothacheEmployeeForPeriod(selectedPeriod As String) As Integer
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT COUNT(*) 
                           FROM employeeprofile ep 
                           INNER JOIN consultation c ON ep.patientID = c.EmployeePatientID 
                           WHERE c.Toothache = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return 0 ' Corrected from Exit Sub
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)

                    connection.Open()
                    Dim result As Object = command.ExecuteScalar()
                    If result IsNot Nothing Then
                        Return Convert.ToInt32(result)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching Toothache cases data: " & ex.Message)
        End Try
        Return 0
    End Function
    Private Sub PanelToothacheEmployee_Paint(sender As Object, e As PaintEventArgs) Handles PanelToothacheEmployee.Paint
        If comboBoxPeriod.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a time period from the dropdown.")
            Return
        End If
        Dim totalCases As Integer = GetTotalToothacheEmployeeForPeriod(comboBoxPeriod.SelectedItem.ToString())
        Dim selectedPeriod As String = comboBoxPeriod.SelectedItem.ToString()
        Dim titleText As String = "Toothache Cases Report"
        Dim totalCasesText As String = $"Total Cases Reported: {totalCases}"
        Dim periodText As String = $"Selected Period: {selectedPeriod}"
        Dim healthAdviceText = "Health Tip: Rinse your mouth with warm salt water, apply a cold compress to the affected area, and consult a dentist for proper treatment."
        Dim actionRequiredText As String = "Action Required: Consider reviewing clinic records to identify patterns or recurring issues."
        Dim dataSourceText As String = "Source: Data extracted from Xavier Academy's employee consultation database."
        Dim disclaimerText As String = "Disclaimer: The data reflects only reported cases. Undiagnosed or unreported cases may not be included."
        Dim graphics As Graphics = e.Graphics
        Dim fontSmall As New Font("Arial", 8, FontStyle.Regular)
        Dim fontBold As New Font("Arial", 10, FontStyle.Bold)
        Dim brush As New SolidBrush(Color.Black)
        Dim startY As Integer = 5
        Dim lineHeight As Integer = 15 ' Line spacing for small text
        Dim marginLeft As Integer = 10
        graphics.DrawString(titleText, fontBold, brush, marginLeft, startY)
        graphics.DrawString(totalCasesText, fontSmall, brush, marginLeft, startY + lineHeight)
        graphics.DrawString(periodText, fontSmall, brush, marginLeft, startY + lineHeight * 2)
        graphics.DrawString(healthAdviceText, fontSmall, brush, marginLeft, startY + lineHeight * 3)
        graphics.DrawString(actionRequiredText, fontSmall, brush, marginLeft, startY + lineHeight * 4)
        graphics.DrawString(dataSourceText, fontSmall, brush, marginLeft, startY + lineHeight * 5)
        graphics.DrawString(disclaimerText, fontSmall, brush, marginLeft, startY + lineHeight * 6)
    End Sub













    Private Sub FetchWoundsStudentData(selectedPeriod As String)
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT sp.patientID, sp.studentID, sp.Fname, sp.Lname, sp.Age, c.GradeSec, c.visitDate, c.con_note AS Remarks, c.CaseDetails 
                           FROM studentsprofile sp 
                           INNER JOIN consultation c ON sp.patientID = c.StudentPatientID 
                           WHERE c.Wounds = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Pagination (Modify as needed)
        query &= " LIMIT @Offset, @RowsPerPage"

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)
                    command.Parameters.AddWithValue("@Offset", currentPage * rowsPerPage)
                    command.Parameters.AddWithValue("@RowsPerPage", rowsPerPage)

                    connection.Open()
                    Dim adapter As New MySqlDataAdapter(command)
                    Dim dataTable As New DataTable()
                    adapter.Fill(dataTable)

                    ' Bind data to DataGridView
                    DataGridViewWoundsStudent.DataSource = dataTable
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching cases data: " & ex.Message)
        End Try
    End Sub
    Private Function GetTotalWoundsStudentForPeriod(selectedPeriod As String) As Integer

        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT COUNT(*) 
                           FROM studentsprofile sp 
                           INNER JOIN consultation c ON sp.patientID = c.StudentPatientID 
                           WHERE c.Wounds = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return 0 ' Return 0 instead of Exit Sub
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)

                    connection.Open()
                    Dim result As Object = command.ExecuteScalar()
                    If result IsNot Nothing Then
                        Return Convert.ToInt32(result)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching Wounds cases data: " & ex.Message)
        End Try
        Return 0
    End Function
    Private Sub PanelWoundsStud_Paint(sender As Object, e As PaintEventArgs) Handles PanelWoundsStud.Paint
        If comboBoxPeriod.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a time period from the dropdown.")
            Return
        End If
        Dim totalCases = GetTotalWoundsStudentForPeriod(comboBoxPeriod.SelectedItem.ToString)
        Dim selectedPeriod = comboBoxPeriod.SelectedItem.ToString
        Dim titleText = "Wounds Cases Report"
        Dim totalCasesText = $"Total Cases Reported: {totalCases}"
        Dim periodText = $"Selected Period: {selectedPeriod}"
        Dim healthAdviceText = "Health Tip: Clean the wound with mild soap and water, apply an antiseptic, and cover it with a sterile bandage. Seek medical attention if the wound is deep or shows signs of infection."
        Dim actionRequiredText = "Action Required: Consider reviewing clinic records to identify patterns or recurring issues."
        Dim dataSourceText = "Source: Data extracted from Xavier Academy's student consultation database."
        Dim disclaimerText = "Disclaimer: The data reflects only reported cases. Undiagnosed or unreported cases may not be included."
        Dim graphics = e.Graphics
        Dim fontSmall As New Font("Arial", 8, FontStyle.Regular)
        Dim fontBold As New Font("Arial", 10, FontStyle.Bold)
        Dim brush As New SolidBrush(Color.Black)
        Dim startY = 5
        Dim lineHeight = 15
        Dim marginLeft = 10
        graphics.DrawString(titleText, fontBold, brush, marginLeft, startY)
        graphics.DrawString(totalCasesText, fontSmall, brush, marginLeft, startY + lineHeight)
        graphics.DrawString(periodText, fontSmall, brush, marginLeft, startY + lineHeight * 2)
        graphics.DrawString(healthAdviceText, fontSmall, brush, marginLeft, startY + lineHeight * 3)
        graphics.DrawString(actionRequiredText, fontSmall, brush, marginLeft, startY + lineHeight * 4)
        graphics.DrawString(dataSourceText, fontSmall, brush, marginLeft, startY + lineHeight * 5)
        graphics.DrawString(disclaimerText, fontSmall, brush, marginLeft, startY + lineHeight * 6)
    End Sub
    Private Sub FetchWoundsEmployeeData(selectedPeriod As String)
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT ep.patientID, ep.employeeID, ep.eFname, ep.eLname, ep.eAge, ep.position, c.visitDate, 
                                  c.con_note AS Remarks, c.CaseDetails 
                           FROM employeeprofile ep 
                           INNER JOIN consultation c ON ep.patientID = c.EmployeePatientID 
                           WHERE c.Wounds = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Add pagination if necessary
        If rowsPerPage > 0 Then
            query &= " LIMIT @Offset, @RowsPerPage"
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    ' Add date range parameters
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)

                    ' Add pagination parameters if applicable
                    If rowsPerPage > 0 Then
                        command.Parameters.AddWithValue("@Offset", currentPage * rowsPerPage)
                        command.Parameters.AddWithValue("@RowsPerPage", rowsPerPage)
                    End If

                    connection.Open()
                    Dim adapter As New MySqlDataAdapter(command)
                    Dim dataTable As New DataTable()
                    adapter.Fill(dataTable)
                    DataGridViewWoundsEmployee.DataSource = dataTable
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching cases data: " & ex.Message)
        End Try
    End Sub
    Private Function GetTotalWoundsEmployeeForPeriod(selectedPeriod As String) As Integer
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT COUNT(*) 
                           FROM employeeprofile ep 
                           INNER JOIN consultation c ON ep.patientID = c.EmployeePatientID 
                           WHERE c.Wounds = '✔' AND c.visitDate BETWEEN @startDate AND @endDate"

        ' Get the correct date range
        Dim dateRange As (Date, Date) = GetDateRange(selectedPeriod)

        ' Ensure valid date range
        If dateRange.Item1 = Date.MinValue OrElse dateRange.Item2 = Date.MinValue Then
            MessageBox.Show("Invalid selected period.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return 0 ' Corrected from Exit Sub
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@startDate", dateRange.Item1)
                    command.Parameters.AddWithValue("@endDate", dateRange.Item2)

                    connection.Open()
                    Dim result As Object = command.ExecuteScalar()
                    If result IsNot Nothing Then
                        Return Convert.ToInt32(result)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching Wounds cases data: " & ex.Message)
        End Try
        Return 0
    End Function
    Private Sub PanelWoundsEmployee_Paint(sender As Object, e As PaintEventArgs) Handles PanelWoundsEmployee.Paint
        If comboBoxPeriod.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a time period from the dropdown.")
            Return
        End If
        Dim totalCases As Integer = GetTotalWoundsEmployeeForPeriod(comboBoxPeriod.SelectedItem.ToString())
        Dim selectedPeriod As String = comboBoxPeriod.SelectedItem.ToString()
        Dim titleText As String = "Wounds Cases Report"
        Dim totalCasesText As String = $"Total Cases Reported: {totalCases}"
        Dim periodText As String = $"Selected Period: {selectedPeriod}"
        Dim healthAdviceText = "Health Tip: Clean the wound with mild soap and water, apply an antiseptic, and cover it with a sterile bandage. Seek medical attention if the wound is deep or shows signs of infection."
        Dim actionRequiredText As String = "Action Required: Consider reviewing clinic records to identify patterns or recurring issues."
        Dim dataSourceText As String = "Source: Data extracted from Xavier Academy's employee consultation database."
        Dim disclaimerText As String = "Disclaimer: The data reflects only reported cases. Undiagnosed or unreported cases may not be included."
        Dim graphics As Graphics = e.Graphics
        Dim fontSmall As New Font("Arial", 8, FontStyle.Regular)
        Dim fontBold As New Font("Arial", 10, FontStyle.Bold)
        Dim brush As New SolidBrush(Color.Black)
        Dim startY As Integer = 5
        Dim lineHeight As Integer = 15 ' Line spacing for small text
        Dim marginLeft As Integer = 10
        graphics.DrawString(titleText, fontBold, brush, marginLeft, startY)
        graphics.DrawString(totalCasesText, fontSmall, brush, marginLeft, startY + lineHeight)
        graphics.DrawString(periodText, fontSmall, brush, marginLeft, startY + lineHeight * 2)
        graphics.DrawString(healthAdviceText, fontSmall, brush, marginLeft, startY + lineHeight * 3)
        graphics.DrawString(actionRequiredText, fontSmall, brush, marginLeft, startY + lineHeight * 4)
        graphics.DrawString(dataSourceText, fontSmall, brush, marginLeft, startY + lineHeight * 5)
        graphics.DrawString(disclaimerText, fontSmall, brush, marginLeft, startY + lineHeight * 6)
    End Sub









    Private caseDetailsData As DataTable
    Private noDataAvailable As Boolean = False ' Flag to check if no data is available
 Private Sub FetchCaseDetailsData(selectedPeriod As String, selectedYear As Integer)
    Try
        ' Clear previous case details data
        caseDetailsData?.Clear()

        Using connection As New MySqlConnection(connectionString)
            connection.Open()

            ' Query to fetch CaseDetails grouped by cases
            Dim query As String = "SELECT " &
                      "GROUP_CONCAT(CASE WHEN AbdominalPain = '✔' THEN CaseDetails END SEPARATOR ', ') AS `Abdominal Pain`, " &
                      "GROUP_CONCAT(CASE WHEN Allergies = '✔' THEN CaseDetails END SEPARATOR ', ') AS `Allergies`, " &
                      "GROUP_CONCAT(CASE WHEN Colds = '✔' THEN CaseDetails END SEPARATOR ', ') AS `Colds`, " &
                      "GROUP_CONCAT(CASE WHEN Cough = '✔' THEN CaseDetails END SEPARATOR ', ') AS `Cough`, " &
                      "GROUP_CONCAT(CASE WHEN DifficultyOfBreathing = '✔' THEN CaseDetails END SEPARATOR ', ') AS `Difficulty of Breathing`, " &
                      "GROUP_CONCAT(CASE WHEN Dysmenorrhea = '✔' THEN CaseDetails END SEPARATOR ', ') AS `Dysmenorrhea`, " &
                      "GROUP_CONCAT(CASE WHEN Fever = '✔' THEN CaseDetails END SEPARATOR ', ') AS `Fever`, " &
                      "GROUP_CONCAT(CASE WHEN Headache = '✔' THEN CaseDetails END SEPARATOR ', ') AS `Headache`, " &
                      "GROUP_CONCAT(CASE WHEN Toothache = '✔' THEN CaseDetails END SEPARATOR ', ') AS `Toothache`, " &
                      "GROUP_CONCAT(CASE WHEN Wounds = '✔' THEN CaseDetails END SEPARATOR ', ') AS `Wounds` " &
                      "FROM consultation "

            ' Filter by the selected period and year
            Select Case selectedPeriod
                Case "Weekly"
                    query &= "WHERE YEAR(visitDate) = @selectedYear AND visitDate >= CURDATE() - INTERVAL 7 DAY "
                Case "Monthly"
                    query &= "WHERE YEAR(visitDate) = @selectedYear AND visitDate >= CURDATE() - INTERVAL 1 MONTH "
                Case "Annual"
                    query &= "WHERE YEAR(visitDate) = @selectedYear AND visitDate >= CURDATE() - INTERVAL 1 YEAR "
                Case Else
                    query &= "WHERE YEAR(visitDate) = @selectedYear "
            End Select

            ' Execute the query
            Using command As New MySqlCommand(query, connection)
                command.Parameters.AddWithValue("@selectedYear", selectedYear)  ' Use the selected year as a parameter
                Dim adapter As New MySqlDataAdapter(command)
                caseDetailsData = New DataTable()
                    adapter.Fill(caseDetailsData)
                    ' Remove duplicate case details from each column
                    For Each row As DataRow In caseDetailsData.Rows
                        For Each col As DataColumn In caseDetailsData.Columns
                            If Not IsDBNull(row(col)) Then
                                Dim original As String = row(col).ToString()
                                ' Split, trim, and remove duplicates
                                Dim uniqueWords = original.Split(","c).
                                Select(Function(s) s.Trim()).
                                Where(Function(s) s <> "").
                                Distinct().
                                ToArray()
                                ' Join back into a string
                                row(col) = String.Join(", ", uniqueWords)
                            End If
                        Next
                    Next

                End Using
        End Using

        ' Check if there are no rows fetched and update the flag
        noDataAvailable = caseDetailsData.Rows.Count = 0

        ' Refresh the panel to display updated data
        PanelDisplayCasesWithCaseDetails.Invalidate()

    Catch ex As Exception
        MessageBox.Show("Error fetching case details: " & ex.Message)
    End Try
End Sub


    Private Sub PanelDisplayCasesWithCaseDetails_Paint(sender As Object, e As PaintEventArgs) Handles PanelDisplayCasesWithCaseDetails.Paint
        e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

        ' Display no-data message
        If noDataAvailable OrElse caseDetailsData Is Nothing OrElse caseDetailsData.Rows.Count = 0 Then
            e.Graphics.DrawString("No data available for the selected period.",
                         New Font("Segoe UI", 12, FontStyle.Italic),
                         Brushes.Gray,
                         New PointF(10, 10))
            Return
        End If

        ' Fonts and brushes
        Dim titleFont As New Font("Segoe UI", 14, FontStyle.Bold)
        Dim infoFont As New Font("Segoe UI", 9, FontStyle.Regular)
        Dim headerFont As New Font("Segoe UI", 9, FontStyle.Bold)
        Dim cellFont As New Font("Segoe UI", 9)
        Dim pen As New Pen(Color.Gray, 1)
        Dim brush As Brush = Brushes.Black
        Dim highlightBrush As New SolidBrush(Color.FromArgb(240, 240, 240))

        ' Draw title
        Dim title As String = "Consultation Case Details"
        e.Graphics.DrawString(title, titleFont, Brushes.DarkBlue, 10, 5)

        ' Optional: Display current period (you can make this dynamic by storing selectedPeriod and selectedYear globally)
        Dim periodInfo As String = $"Summary generated for the selected time frame."
        e.Graphics.DrawString(periodInfo, infoFont, Brushes.DimGray, 10, 30)

        Dim currentY As Integer = 55 ' Adjusted to leave room for title/info
        Dim columnWidths(caseDetailsData.Columns.Count - 1) As Integer
        Dim totalWidth As Integer = 0
        Dim panelWidth As Integer = PanelDisplayCasesWithCaseDetails.ClientSize.Width

        ' Measure and assign column widths
        For i As Integer = 0 To caseDetailsData.Columns.Count - 1
            Dim headerText As String = caseDetailsData.Columns(i).ColumnName
            Dim width As Integer = CInt(e.Graphics.MeasureString(headerText, headerFont).Width) + 30
            columnWidths(i) = width
            totalWidth += width
        Next

        ' Scale if too wide
        If totalWidth > panelWidth Then
            Dim scaleFactor As Double = panelWidth / totalWidth
            For i As Integer = 0 To columnWidths.Length - 1
                columnWidths(i) = CInt(columnWidths(i) * scaleFactor)
            Next
        End If

        ' Draw headers
        Dim currentX As Integer = 0
        For i As Integer = 0 To caseDetailsData.Columns.Count - 1
            Dim colWidth As Integer = columnWidths(i)
            e.Graphics.FillRectangle(Brushes.SteelBlue, currentX, currentY, colWidth, 30)
            e.Graphics.DrawRectangle(Pens.Black, currentX, currentY, colWidth, 30)
            e.Graphics.DrawString(caseDetailsData.Columns(i).ColumnName, headerFont, Brushes.White, currentX + 5, currentY + 7)
            currentX += colWidth
        Next

        currentY += 30 ' Adjusted to avoid large gaps

        ' Draw rows
        For rowIndex As Integer = 0 To caseDetailsData.Rows.Count - 1
            currentX = 0
            Dim row As DataRow = caseDetailsData.Rows(rowIndex)

            ' Alternate row background
            If rowIndex Mod 2 = 1 Then
                e.Graphics.FillRectangle(highlightBrush, 0, currentY, panelWidth, 30)
            End If

            ' Max cell height
            Dim maxCellHeight As Integer = 30
            For i As Integer = 0 To caseDetailsData.Columns.Count - 1
                Dim text As String = If(IsDBNull(row(i)) OrElse row(i).ToString().Trim() = "", "—", row(i).ToString())
                Dim height As Integer = CInt(e.Graphics.MeasureString(text, cellFont, columnWidths(i)).Height) + 8
                maxCellHeight = Math.Max(maxCellHeight, height)
            Next

            ' Draw cells
            For i As Integer = 0 To caseDetailsData.Columns.Count - 1
                Dim colWidth As Integer = columnWidths(i)
                Dim text As String = If(IsDBNull(row(i)) OrElse row(i).ToString().Trim() = "", "—", row(i).ToString())
                Dim rect As New RectangleF(currentX + 5, currentY + 2, colWidth - 10, maxCellHeight - 4)

                e.Graphics.DrawRectangle(pen, currentX, currentY, colWidth, maxCellHeight)
                Dim stringFormat As New StringFormat()
                stringFormat.Alignment = StringAlignment.Near
                stringFormat.LineAlignment = StringAlignment.Near
                stringFormat.Trimming = StringTrimming.EllipsisWord
                stringFormat.FormatFlags = StringFormatFlags.LineLimit

                e.Graphics.DrawString(text, cellFont, brush, Rectangle.Round(rect), stringFormat)
                currentX += colWidth
            Next
            currentY += maxCellHeight
        Next

        ' Enable scrolling if content exceeds bounds
        If currentY > PanelDisplayCasesWithCaseDetails.ClientSize.Height Then
            PanelDisplayCasesWithCaseDetails.AutoScroll = True
            PanelDisplayCasesWithCaseDetails.AutoScrollMinSize = New Size(panelWidth, currentY)
        Else
            PanelDisplayCasesWithCaseDetails.AutoScroll = False
        End If

        ' Draw additional info or notes at the bottom
        Dim notesFont As New Font("Segoe UI", 9, FontStyle.Italic)
        Dim notesY As Integer = currentY + 15

        Dim notes As String = "* Note: The case details are grouped by symptoms and pulled from consultations within the selected timeframe." & vbCrLf &
                          "  Blank cells (—) indicate no recorded cases for that symptom. Multiple case details are separated by commas." & vbCrLf &
                          "  Additional notes may include patient history, consultation outcomes, or recommendations." & vbCrLf &
                          "  Data is dynamically updated based on the selected time period and consultation data."

        e.Graphics.DrawString(notes, notesFont, Brushes.DarkRed, New RectangleF(10, notesY, panelWidth - 20, 100))

    End Sub

    Private Sub PrintDocument1_PrintPage(sender As Object, e As PrintPageEventArgs) Handles PrintDocument1.PrintPage
        Dim g As Graphics = e.Graphics
        g.PageUnit = GraphicsUnit.Point

        If TabControl1.SelectedTab IsNot Nothing Then
            ' First, hide TabControl12 if present
            Dim hiddenControls As New List(Of Control)
            For Each ctrl As Control In TabControl1.SelectedTab.Controls
                If TypeOf ctrl Is TabControl AndAlso ctrl Is TabControl12 Then
                    ctrl.Visible = False
                    hiddenControls.Add(ctrl)
                End If
            Next

            ' Create a bitmap for the selected tab content (initial size)
            Using fullTabBitmap As New Bitmap(TabControl1.SelectedTab.Width, TabControl1.SelectedTab.Height)
                Using tabGraphics As Graphics = Graphics.FromImage(fullTabBitmap)
                    ' Temporarily expand scrollable panels and draw them separately
                    Dim panelsToCapture As New List(Of Panel) From {PanelInformation2, PanelInformation4}
                    Dim originalHeights As New Dictionary(Of Panel, Integer)

                    For Each pnl As Panel In panelsToCapture
                        If TabControl1.SelectedTab.Controls.Contains(pnl) Then
                            originalHeights(pnl) = pnl.Height

                            ' Determine full required height
                            Dim fullHeight As Integer = pnl.Controls.Cast(Of Control).Max(Function(c) c.Bottom) + 10
                            Dim panelBitmap As New Bitmap(pnl.Width, fullHeight)

                            ' Temporarily expand and draw to bitmap
                            pnl.Height = fullHeight
                            pnl.DrawToBitmap(panelBitmap, New Rectangle(0, 0, pnl.Width, fullHeight))

                            ' Paste panel bitmap into the tabGraphics
                            tabGraphics.DrawImage(panelBitmap, pnl.Left, pnl.Top)

                            panelBitmap.Dispose()
                        End If
                    Next

                    ' Now draw the rest of the tab (excluding the expanded panels)
                    TabControl1.SelectedTab.DrawToBitmap(fullTabBitmap, New Rectangle(0, 0, TabControl1.SelectedTab.Width, TabControl1.SelectedTab.Height))

                    ' Restore panel heights
                    For Each kvp In originalHeights
                        kvp.Key.Height = kvp.Value
                    Next

                    ' Restore hidden TabControl12
                    For Each ctrl In hiddenControls
                        ctrl.Visible = True
                    Next

                    ' === Draw to the print page ===
                    Dim pageWidth As Integer = e.PageBounds.Width - 20
                    Dim pageHeight As Integer = e.PageBounds.Height - 50

                    Dim reductionFactor As Single = 0.7F
                    Dim scaleX As Single = (pageWidth / fullTabBitmap.Width) * reductionFactor
                    Dim scaleY As Single = (pageHeight / fullTabBitmap.Height) * reductionFactor
                    Dim scale As Single = Math.Min(scaleX, scaleY)

                    Dim scaledWidth As Integer = CInt(fullTabBitmap.Width * scale)
                    Dim scaledHeight As Integer = CInt(fullTabBitmap.Height * scale)

                    Dim x As Integer = 20
                    Dim y As Integer = 10

                    g.DrawImage(fullTabBitmap, x, y, scaledWidth, scaledHeight)
                End Using
            End Using
        End If

        ' Print date
        g.DrawString("Printed on: " & DateTime.Now.ToString(), New Font("Arial", 8), Brushes.Black, 10, e.PageBounds.Height - 30)
    End Sub


    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        ' Set the PrintPreviewDialog to show the document
        PrintPreviewDialog1.Document = PrintDocument1
        ' Show the preview automatically
        If PrintPreviewDialog1.ShowDialog() = DialogResult.OK Then
            ' If the user confirms the preview, proceed to print
            PrintDocument1.PrinterSettings = PrintDialog1.PrinterSettings
            PrintDocument1.Print()
        End If
    End Sub


End Class
