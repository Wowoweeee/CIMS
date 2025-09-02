Imports System.Diagnostics.Eventing
Imports System.Drawing.Printing
Imports MySql.Data.MySqlClient
Imports Mysqlx

Public Class AnalysisCommonCase


    Private _currentCaseDetails As String
    Private _currentCaseCategory As String



    'COMMON CASES
    Private AbdominalPainYear1 As Integer = 0
    Private AllergiesYear1 As Integer = 0
    Private ColdsYear1 As Integer = 0
    Private CoughYear1 As Integer = 0
    Private DifficultyOfBreathingYear1 As Integer = 0
    Private DysmenorrheaYear1 As Integer = 0
    Private FeverYear1 As Integer = 0
    Private HeadacheYear1 As Integer = 0
    Private ToothacheYear1 As Integer = 0
    Private WoundsYear1 As Integer = 0
    Private counts As Object

    Private Sub FetchCasesData(selectedYear As String, yearIndex As Integer)
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "
    SELECT CasesYear , 
           COUNT(DISTINCT CASE WHEN AbdominalPain = '✔' THEN consultationID END) AS AbdominalPainCount,
           COUNT(DISTINCT CASE WHEN Allergies = '✔' THEN consultationID END) AS AllergiesCount,
           COUNT(DISTINCT CASE WHEN Colds = '✔' THEN consultationID END) AS ColdsCount,
           COUNT(DISTINCT CASE WHEN Cough = '✔' THEN consultationID END) AS CoughCount,
           COUNT(DISTINCT CASE WHEN DifficultyOfBreathing = '✔' THEN consultationID END) AS DifficultyOfBreathingCount,
           COUNT(DISTINCT CASE WHEN Dysmenorrhea = '✔' THEN consultationID END) AS DysmenorrheaCount,
           COUNT(DISTINCT CASE WHEN Fever = '✔' THEN consultationID END) AS FeverCount,
           COUNT(DISTINCT CASE WHEN Headache = '✔' THEN consultationID END) AS HeadacheCount,
           COUNT(DISTINCT CASE WHEN Toothache = '✔' THEN consultationID END) AS ToothacheCount,
           COUNT(DISTINCT CASE WHEN Wounds = '✔' THEN consultationID END) AS WoundsCount
    FROM consultation 
    WHERE CasesYear = @SelectedYear
    GROUP BY CasesYear"

        Using connection As New MySqlConnection(connectionString)
            Dim command As New MySqlCommand(query, connection)
            command.Parameters.AddWithValue("@SelectedYear", selectedYear)

            Try
                connection.Open()
                Dim reader As MySqlDataReader = command.ExecuteReader()

                If reader.Read() Then
                    Dim abdominalPainCount As Integer = Convert.ToInt32(reader("AbdominalPainCount"))
                    Dim allergiesCount As Integer = Convert.ToInt32(reader("AllergiesCount"))
                    Dim coldsCount As Integer = Convert.ToInt32(reader("ColdsCount"))
                    Dim coughCount As Integer = Convert.ToInt32(reader("CoughCount"))
                    Dim difficultyOfBreathingCount As Integer = Convert.ToInt32(reader("DifficultyOfBreathingCount"))
                    Dim dysmenorrheaCount As Integer = Convert.ToInt32(reader("DysmenorrheaCount"))
                    Dim feverCount As Integer = Convert.ToInt32(reader("FeverCount"))
                    Dim headacheCount As Integer = Convert.ToInt32(reader("HeadacheCount"))
                    Dim toothacheCount As Integer = Convert.ToInt32(reader("ToothacheCount"))
                    Dim woundsCount As Integer = Convert.ToInt32(reader("WoundsCount"))
                    AssignValuesBasedOnCasesYear(selectedYear, abdominalPainCount, allergiesCount, coldsCount, coughCount, difficultyOfBreathingCount, dysmenorrheaCount, feverCount, headacheCount, toothacheCount, woundsCount, yearIndex)
                End If
            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message)
            End Try
        End Using
    End Sub
    Private Sub ResetCount()
        AbdominalPainYear1 = 0
        AllergiesYear1 = 0
        ColdsYear1 = 0
        CoughYear1 = 0
        DifficultyOfBreathingYear1 = 0
        DysmenorrheaYear1 = 0
        FeverYear1 = 0
        HeadacheYear1 = 0
        ToothacheYear1 = 0
        WoundsYear1 = 0

    End Sub

    Private Sub AssignValuesBasedOnCasesYear(casesYear As String,
                                        abdominalPainCount As Integer,
                                        allergiesCount As Integer,
                                        coldsCount As Integer,
                                        coughCount As Integer,
                                        difficultyOfBreathingCount As Integer,
                                        dysmenorrheaCount As Integer,
                                        feverCount As Integer,
                                        headacheCount As Integer,
                                        toothacheCount As Integer,
                                        woundsCount As Integer,
                                        yearIndex As Integer)
        If yearIndex = 1 Then
            AbdominalPainYear1 = abdominalPainCount
            AllergiesYear1 = allergiesCount
            ColdsYear1 = coldsCount
            CoughYear1 = coughCount
            DifficultyOfBreathingYear1 = difficultyOfBreathingCount
            DysmenorrheaYear1 = dysmenorrheaCount
            FeverYear1 = feverCount
            HeadacheYear1 = headacheCount
            ToothacheYear1 = toothacheCount
            WoundsYear1 = woundsCount
        Else
            MessageBox.Show("Invalid year index: " & yearIndex)
        End If
    End Sub

    Private Sub picturebox_Cases_Paint(sender As Object, e As PaintEventArgs) Handles picturebox_Cases.Paint
        Dim values = {
        AbdominalPainYear1,
        AllergiesYear1,
        ColdsYear1,
        CoughYear1,
        DifficultyOfBreathingYear1,
        DysmenorrheaYear1,
        FeverYear1,
        HeadacheYear1,
        ToothacheYear1,
        WoundsYear1}
        Dim maxCount = values.Max

        If maxCount = 0 Then
            maxCount = 1
        End If
        Dim g = e.Graphics
        Dim barWidth = 15
        Dim spacing = 0
        Dim groupSpacing = 50
        Dim height = 400
        Dim maxBarHeight = height - 330

        Dim xPosition = 30

        Dim heightAbdominalPainYear1 As Integer = AbdominalPainYear1 / maxCount * maxBarHeight * 2.8
        Dim heightAllergiesYear1 As Integer = AllergiesYear1 / maxCount * maxBarHeight * 2.8
        Dim heightColdsYear1 As Integer = ColdsYear1 / maxCount * maxBarHeight * 2.8
        Dim heightCoughYear1 As Integer = CoughYear1 / maxCount * maxBarHeight * 2.8
        Dim heightDifficultyOfBreathingYear1 As Integer = DifficultyOfBreathingYear1 / maxCount * maxBarHeight * 2.8
        Dim heightDysmenorrheaYear1 As Integer = DysmenorrheaYear1 / maxCount * maxBarHeight * 2.8
        Dim heightFeverYear1 As Integer = FeverYear1 / maxCount * maxBarHeight * 2.8
        Dim heightHeadacheYear1 As Integer = HeadacheYear1 / maxCount * maxBarHeight * 2.8
        Dim heightToothacheYear1 As Integer = ToothacheYear1 / maxCount * maxBarHeight * 2.8
        Dim heightWoundsYear1 As Integer = WoundsYear1 / maxCount * maxBarHeight * 2.8


        Dim verticalLineX = 20
        g.DrawLine(Pens.Gray, verticalLineX, 11, verticalLineX, height - 40)
        Dim smallBoldFont As New Font(Font.FontFamily, 8, FontStyle.Bold)
        For i = 0 To 10
            Dim yPosition As Integer = height - 40 - i * (maxBarHeight / 2)
            g.DrawLine(Pens.Gray, verticalLineX, yPosition, 630, yPosition)
            g.DrawString((i * 3).ToString & "%", smallBoldFont, Brushes.Black, 0, yPosition - 10)
        Next

        Dim whiteBoldFont As New Font(Font.FontFamily, 8, FontStyle.Bold)
        g.FillRectangle(Brushes.Blue, xPosition, height - 40 - heightAbdominalPainYear1, barWidth, heightAbdominalPainYear1)
        xPosition += barWidth + spacing + groupSpacing
        g.FillRectangle(Brushes.Blue, xPosition, height - 40 - heightAllergiesYear1, barWidth, heightAllergiesYear1)
        xPosition += barWidth + spacing + groupSpacing
        g.FillRectangle(Brushes.Blue, xPosition, height - 40 - heightColdsYear1, barWidth, heightColdsYear1)
        xPosition += barWidth + spacing + groupSpacing
        g.FillRectangle(Brushes.Blue, xPosition, height - 40 - heightCoughYear1, barWidth, heightCoughYear1)
        xPosition += barWidth + spacing + groupSpacing
        g.FillRectangle(Brushes.Blue, xPosition, height - 40 - heightDifficultyOfBreathingYear1, barWidth, heightDifficultyOfBreathingYear1)
        xPosition += barWidth + spacing + groupSpacing
        g.FillRectangle(Brushes.Blue, xPosition, height - 40 - heightDysmenorrheaYear1, barWidth, heightDysmenorrheaYear1)
        xPosition += barWidth + spacing + groupSpacing
        g.FillRectangle(Brushes.Blue, xPosition, height - 40 - heightFeverYear1, barWidth, heightFeverYear1)
        xPosition += barWidth + spacing + groupSpacing
        g.FillRectangle(Brushes.Blue, xPosition, height - 40 - heightHeadacheYear1, barWidth, heightHeadacheYear1)
        xPosition += barWidth + spacing + groupSpacing
        g.FillRectangle(Brushes.Blue, xPosition, height - 40 - heightToothacheYear1, barWidth, heightToothacheYear1)
        xPosition += barWidth + spacing + groupSpacing
        g.FillRectangle(Brushes.Blue, xPosition, height - 40 - heightWoundsYear1, barWidth, heightWoundsYear1)
    End Sub










    Private Sub comboBoxYear1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles comboBoxYear1.SelectedIndexChanged
        UpdateBarsBasedOnSelection()
    End Sub

    Private Sub UpdateBarsBasedOnSelection()
        Dim selectedYear1 As String = If(comboBoxYear1.SelectedItem?.ToString(), String.Empty)
        Dim selectedCase As String = If(comboCases.SelectedItem?.ToString(), String.Empty)

        ResetCount() ' Reset counts to zero

        If Not String.IsNullOrEmpty(selectedYear1) AndAlso Not String.IsNullOrEmpty(selectedCase) Then
            FetchCasesData(selectedYear1, 1)
            UpdateMonthYearPanel(selectedYear1)
            UpdateCasePanel(selectedCase)
            UpdateSeverityPanel(selectedYear1, selectedCase)
            UpdateCaseDetailsPanel("CasesYear", selectedYear1, selectedCase)
            UpdateTenCaseWithTotalPanel(selectedYear1)
            UpdateWeeklyMonthlyAnnualTotalCasePanel(selectedYear1)
            UpdateTotalConsultationStudentMaleFemalePanel(selectedYear1)
            UpdateTotalConsultationEmployeeMaleFemalePanel(selectedYear1)
        Else
            MessageBox.Show("Please select a valid year and case.")
        End If

        picturebox_Cases.Invalidate()
        PanelMildModrateSeveree.Invalidate() ' Invalidate the panel to trigger a repaint
    End Sub

    Private Sub comboCases_SelectedIndexChanged(sender As Object, e As EventArgs) Handles comboCases.SelectedIndexChanged
        Dim selectedYear As String = comboBoxYear1.SelectedItem?.ToString()
        Dim selectedCase As String = comboCases.SelectedItem?.ToString()

        If Not String.IsNullOrEmpty(selectedYear) AndAlso Not String.IsNullOrEmpty(selectedCase) Then
            UpdateSeverityPanel(selectedYear, selectedCase)
            UpdateCaseDetailsPanel("CasesYear", selectedYear, selectedCase)
            UpdateCasePanel(selectedCase)
        End If
    End Sub

    Private Sub UpdateCasePanel(selectedCase As String)
        Dim displayText As String = If(Not String.IsNullOrEmpty(selectedCase), $"Selected Case: {selectedCase}", "No Case Selected")

        ' Create or update a label for the panel
        Dim lblCase As New Label() With {
        .Text = displayText,
        .AutoSize = True,
        .Location = New Point(10, 10),
        .Font = New Font("Arial", 10, FontStyle.Bold)
    }

        PanelCaseName.Controls.Clear() ' Clear existing controls
        PanelCaseName.Controls.Add(lblCase) ' Add the new label

        PanelCaseName.Invalidate() ' Invalidate the panel to trigger a repaint
    End Sub

    Private Sub UpdateMonthYearPanel(selectedYear As String)
        Dim currentMonth As String = DateTime.Now.ToString("MMMM") ' Get current month name
        Dim currentYear As String = DateTime.Now.Year.ToString()  ' Get current year
        Dim displayText As String = $"Selected Year: {selectedYear}" & vbCrLf &
                                    $"Current Month & Year: {currentMonth} {currentYear}"
        PanelCurrentMonthYear.Tag = displayText
        PanelCurrentMonthYear.Invalidate()
    End Sub


    Private Sub PanelCurrentMonthYear_Paint(sender As Object, e As PaintEventArgs) Handles PanelCurrentMonthYear.Paint
        Dim displayText As String = If(PanelCurrentMonthYear.Tag?.ToString(), String.Empty)
        Dim panelGraphics As Graphics = e.Graphics

        ' Set professional-looking font and text alignment
        Dim textFont As New Font("Arial", 12, FontStyle.Bold)
        Dim textBrush As New SolidBrush(Color.Black)
        Dim format As New StringFormat() With {
            .Alignment = StringAlignment.Center,
            .LineAlignment = StringAlignment.Center
        }

        ' Clear the panel and draw the text
        panelGraphics.Clear(PanelCurrentMonthYear.BackColor)
        panelGraphics.DrawString(displayText, textFont, textBrush, PanelCurrentMonthYear.ClientRectangle, format)

        ' Clean up
        textFont.Dispose()
        textBrush.Dispose()
    End Sub

    Private Sub PanelCaseName_Paint(sender As Object, e As PaintEventArgs) Handles PanelCaseName.Paint
        Dim displayText As String = If(PanelCaseName.Tag?.ToString(), String.Empty)
        Dim panelGraphics As Graphics = e.Graphics

        ' Set professional-looking font and text alignment
        Dim textFont As New Font("Arial", 12, FontStyle.Italic)
        Dim textBrush As New SolidBrush(Color.Blue)
        Dim format As New StringFormat() With {
            .Alignment = StringAlignment.Center,
            .LineAlignment = StringAlignment.Center
        }

        ' Clear the panel and draw the text
        panelGraphics.Clear(PanelCaseName.BackColor)
        panelGraphics.DrawString(displayText, textFont, textBrush, PanelCaseName.ClientRectangle, format)

        ' Clean up
        textFont.Dispose()
        textBrush.Dispose()
    End Sub
    Private Sub PanelCasesDetails_Paint(sender As Object, e As PaintEventArgs) Handles PanelCasesDetails.Paint

    End Sub












    Private Sub UpdateSeverityPanel(selectedYear As String, selectedCase As String)
        Dim counts As New Dictionary(Of String, Integer) From {{"Mild", 0}, {"Moderate", 0}, {"Severe", 0}}
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim caseCategoryMapping As New Dictionary(Of String, String) From {
    {"Abdominal Pain", "AbdominalPain"},
    {"Allergies", "Allergies"},
    {"Colds", "Colds"},
    {"Cough", "Cough"},
    {"Difficulty of Breathing", "DifficultyOfBreathing"},
    {"Dysmenorrhea", "Dysmenorrhea"},
    {"Fever", "Fever"},
    {"Headache", "Headache"},
    {"Toothache", "Toothache"},
    {"Wounds", "Wounds"}
}
        If Not caseCategoryMapping.ContainsKey(selectedCase) Then
            MessageBox.Show($"Invalid case category selected: {selectedCase}")
            Return
        End If

        Dim columnName As String = caseCategoryMapping(selectedCase)

        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim query As String = $"SELECT Severity, COUNT(*) AS Total FROM consultation WHERE `{columnName}` IS NOT NULL AND `{columnName}` <> '' AND CasesYear = '{selectedYear}' GROUP BY Severity"
                Using command As New MySqlCommand(query, connection)
                    Using reader As MySqlDataReader = command.ExecuteReader()
                        While reader.Read()
                            Dim severity As String = reader.GetString("Severity")
                            Dim total As Integer = reader.GetInt32("Total")
                            If counts.ContainsKey(severity) Then
                                counts(severity) = total
                            End If
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while retrieving case counts: " & ex.Message)
        End Try

        ' Display the data in the panel and invalidate it to trigger a repaint
        Dim displayText As String = $"Mild: {counts("Mild")}{Environment.NewLine}" &
                                $"Moderate: {counts("Moderate")}{Environment.NewLine}" &
                                $"Severe: {counts("Severe")}"
        PanelMildModrateSeveree.Tag = displayText
        PanelMildModrateSeveree.Invalidate() ' Ensure the panel gets redrawn after the data update
    End Sub


    Private Sub PanelMildModrateSevere_Paint(sender As Object, e As PaintEventArgs) Handles PanelMildModrateSeveree.Paint
        Dim displayText As String = If(PanelMildModrateSeveree.Tag?.ToString(), String.Empty)
        Dim panelGraphics As Graphics = e.Graphics
        Dim textFont As New Font("Arial", 9, FontStyle.Bold)
        Dim textBrush As New SolidBrush(Color.Black)

        panelGraphics.Clear(PanelMildModrateSeveree.BackColor)

        Dim xPosition As Single = 0
        Dim yPosition As Single = 0
        Dim labelSpacing As Single = 90 ' Adjust spacing as needed

        Dim labels As String() = displayText.Split(New String() {Environment.NewLine}, StringSplitOptions.None)
        For Each label As String In labels
            panelGraphics.DrawString(label, textFont, textBrush, New PointF(xPosition, yPosition))
            xPosition += labelSpacing
        Next

        textFont.Dispose()
        textBrush.Dispose()
    End Sub





    Private Sub UpdateCaseDetailsPanel(columnName As String, selectedYear As String, selectedCase As String)
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim uniqueCaseDetails As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase) ' Case-insensitive uniqueness
        Dim caseCategoryMapping As New Dictionary(Of String, String) From {
        {"Abdominal Pain", "AbdominalPain"},
        {"Allergies", "Allergies"},
        {"Colds", "Colds"},
        {"Cough", "Cough"},
        {"Difficulty of Breathing", "DifficultyOfBreathing"},
        {"Dysmenorrhea", "Dysmenorrhea"},
        {"Fever", "Fever"},
        {"Headache", "Headache"},
        {"Toothache", "Toothache"},
        {"Wounds", "Wounds"}
    }

        Try
            ' Validate selectedCase
            If Not caseCategoryMapping.ContainsKey(selectedCase) Then
                MessageBox.Show("The selected case does not have a valid column in the database.")
                Exit Sub
            End If

            Dim mappedColumn As String = caseCategoryMapping(selectedCase)

            Using connection As New MySqlConnection(connectionString)
                connection.Open()
                Dim query As String = $"SELECT DISTINCT CaseDetails FROM consultation 
                                   WHERE CasesYear = @Year AND `{mappedColumn}` = '✔' 
                                   AND CaseDetails IS NOT NULL AND CaseDetails <> ''"

                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@Year", selectedYear)

                    Using reader As MySqlDataReader = command.ExecuteReader()
                        While reader.Read()
                            Dim originalDetail As String = reader.GetString("CaseDetails").Trim()
                            If Not String.IsNullOrEmpty(originalDetail) Then
                                Dim normalizedDetail As String = originalDetail.ToLower().Trim()

                                ' Check and add unique details to the dictionary
                                If Not uniqueCaseDetails.ContainsKey(normalizedDetail) Then
                                    uniqueCaseDetails.Add(normalizedDetail, originalDetail)
                                End If
                            End If
                        End While
                    End Using
                End Using
            End Using

            ' Reconstruct the CaseDetails from unique values
            Dim caseDetailsList As String = If(uniqueCaseDetails.Count > 0, String.Join(Environment.NewLine, uniqueCaseDetails.Values), "No details available.")
            Dim caseDetails As String = "Type:" & Environment.NewLine & caseDetailsList

            ' Update the label inside PanelCasesDetails
            For Each control As Control In PanelCasesDetails.Controls
                If TypeOf control Is Label Then
                    Dim label As Label = CType(control, Label)
                    label.Text = caseDetails
                End If
            Next

            ' Store the case details in the Tag property for reference
            PanelCasesDetails.Tag = caseDetails
            PanelCasesDetails.Invalidate()

        Catch ex As Exception
            MessageBox.Show("An error occurred while retrieving case details: " & ex.Message)
        End Try
    End Sub


    ' Helper function to normalize text (you can customize this as needed)
    Private Function NormalizeText(input As String) As String
        ' Remove unwanted characters, convert to lower case, or trim spaces
        Return input.ToLower().Trim()
    End Function

    Private Sub PanelCaseDetails_Paint(sender As Object, e As PaintEventArgs)
        Dim caseDetails = If(PanelCasesDetails.Tag?.ToString(), String.Empty)
        Dim panelGraphics = e.Graphics
        Dim textFont As New Font("Arial", 7, FontStyle.Regular) ' Font size set to 7
        Dim textBrush As New SolidBrush(Color.Black)

        Dim xPosition As Single = 0
        Dim yPosition As Single = 0

        Dim lineHeight = textFont.GetHeight(panelGraphics)

        panelGraphics.Clear(PanelCasesDetails.BackColor)

        If Not String.IsNullOrEmpty(caseDetails) Then
            ' Split the case details by line breaks
            Dim lines As String() = caseDetails.Split(New String() {Environment.NewLine}, StringSplitOptions.None)

            For Each line As String In lines
                ' Print each line starting with a hyphen (-)
                panelGraphics.DrawString("- " & line.Trim(), textFont, textBrush, xPosition, yPosition)
                yPosition += lineHeight ' No extra spacing between lines
            Next
        Else
            panelGraphics.DrawString("No details available.", textFont, textBrush, xPosition, yPosition)
        End If

        textFont.Dispose()
        textBrush.Dispose()
    End Sub














    Private Sub UpdateTenCaseWithTotalPanel(selectedYear As String)
        ' Create a dictionary to store the count of each case
        Dim caseCounts As New Dictionary(Of String, Integer) From {
        {"AbdominalPain", 0},
        {"Allergies", 0},
        {"Colds", 0},
        {"Cough", 0},
        {"DifficultyOfBreathing", 0},
        {"Dysmenorrhea", 0},
        {"Fever", 0},
        {"Headache", 0},
        {"Toothache", 0},
        {"Wounds", 0}
    }

        ' Establish connection string
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"

        ' Query to retrieve case counts for all cases
        Dim topCasesQuery As String = "
        SELECT 'AbdominalPain' AS CaseName, COUNT(*) AS PatientCount FROM consultation WHERE CasesYear = @Year AND AbdominalPain = '✔'
        UNION
        SELECT 'Allergies' AS CaseName, COUNT(*) AS PatientCount FROM consultation WHERE CasesYear = @Year AND Allergies = '✔'
        UNION
        SELECT 'Colds' AS CaseName, COUNT(*) AS PatientCount FROM consultation WHERE CasesYear = @Year AND Colds = '✔'
        UNION
        SELECT 'Cough' AS CaseName, COUNT(*) AS PatientCount FROM consultation WHERE CasesYear = @Year AND Cough = '✔'
        UNION
        SELECT 'DifficultyOfBreathing' AS CaseName, COUNT(*) AS PatientCount FROM consultation WHERE CasesYear = @Year AND DifficultyOfBreathing = '✔'
        UNION
        SELECT 'Dysmenorrhea' AS CaseName, COUNT(*) AS PatientCount FROM consultation WHERE CasesYear = @Year AND Dysmenorrhea = '✔'
        UNION
        SELECT 'Fever' AS CaseName, COUNT(*) AS PatientCount FROM consultation WHERE CasesYear = @Year AND Fever = '✔'
        UNION
        SELECT 'Headache' AS CaseName, COUNT(*) AS PatientCount FROM consultation WHERE CasesYear = @Year AND Headache = '✔'
        UNION
        SELECT 'Toothache' AS CaseName, COUNT(*) AS PatientCount FROM consultation WHERE CasesYear = @Year AND Toothache = '✔'
        UNION
        SELECT 'Wounds' AS CaseName, COUNT(*) AS PatientCount FROM consultation WHERE CasesYear = @Year AND Wounds = '✔'
        ORDER BY PatientCount DESC"


        ' Initialize display text
        Dim topCasesText As String = "Top Cases in " & selectedYear & ":" & Environment.NewLine

        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Using cmd As New MySqlCommand(topCasesQuery, connection)
                    cmd.Parameters.AddWithValue("@Year", selectedYear)

                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        Dim count As Integer = 1
                        While reader.Read()
                            Dim caseName As String = reader("CaseName").ToString()
                            Dim patientCount As Integer = Convert.ToInt32(reader("PatientCount"))

                            ' Update the dictionary with case counts
                            If caseCounts.ContainsKey(caseName) Then
                                caseCounts(caseName) = patientCount
                            End If

                            ' Append the case to the display text
                            topCasesText &= $"{count}. {caseName} - {patientCount}" & Environment.NewLine
                            count += 1
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred while retrieving case counts: " & ex.Message)
        End Try

        ' Set the formatted text to the panel's Tag property
        PanelTenCaseWithTotal.Tag = topCasesText

        ' Refresh the panel to trigger the Paint event and display the new text
        PanelTenCaseWithTotal.Invalidate()
    End Sub
    Private Sub PanelTenCaseWithTotal_Paint(sender As Object, e As PaintEventArgs) Handles PanelTenCaseWithTotal.Paint
        ' Retrieve the formatted case counts from the panel's Tag property
        Dim displayText As String = If(PanelTenCaseWithTotal.Tag?.ToString(), String.Empty)

        ' Get the panel's graphics object for drawing
        Dim panelGraphics As Graphics = e.Graphics
        Dim textFont As New Font("Arial", 9, FontStyle.Bold) ' Bold font with size 9
        Dim textBrush As New SolidBrush(Color.Black)

        ' Clear the panel and prepare to draw the formatted text
        panelGraphics.Clear(PanelTenCaseWithTotal.BackColor)

        ' Define the starting point for the text (X position) and the space between each label
        Dim xPosition As Single = 10 ' Start position for the text
        Dim yPosition As Single = 10 ' Start at the top of the panel
        Dim labelSpacing As Single = 20 ' Space between lines of text

        ' Split the displayText into separate labels based on the case counts
        Dim labels As String() = displayText.Split(New String() {Environment.NewLine}, StringSplitOptions.None)

        ' Draw the text labels on the panel
        For i As Integer = 0 To labels.Length - 1
            ' Draw the string at the current x and y positions
            panelGraphics.DrawString(labels(i), textFont, textBrush, New PointF(xPosition, yPosition))

            ' Update the yPosition to move to the next line
            yPosition += labelSpacing ' Move down to the next line
        Next

        ' Dispose of the font and brush
        textFont.Dispose()
        textBrush.Dispose()
    End Sub











    Private Sub UpdateWeeklyMonthlyAnnualTotalCasePanel(selectedYear As String)
        ' Initialize database connection
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim connection As New MySqlConnection(connectionString)

        ' Retrieve the total number of consultations for the year
        Dim totalConsultations As Integer = 0
        Dim weeklyTotal As Integer = 0
        Dim monthlyTotal As Integer = 0
        Dim majorityCase As String = String.Empty
        Dim majorityCaseCount As Integer = 0
        Dim severityCount As New Dictionary(Of String, Integer)() ' Dictionary to track severity frequencies

        Try
            ' Open the connection
            connection.Open()

            ' SQL Query to fetch consultations based on selected year
            Dim query As String = "SELECT visitDate, Severity FROM consultation WHERE CasesYear = @selectedYear"
            Dim cmd As New MySqlCommand(query, connection)
            cmd.Parameters.AddWithValue("@selectedYear", selectedYear)

            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            ' Loop through the reader to calculate the total, weekly, and monthly consultations, as well as majority case
            While reader.Read()
                totalConsultations += 1
                Dim visitDate As Date = reader.GetDateTime("visitDate")
                Dim severity As String = reader.GetString("Severity")

                ' Weekly total (consider a week to start on Monday, for example)
                If visitDate >= DateTime.Now.AddDays(-7) Then
                    weeklyTotal += 1
                End If

                ' Monthly total (within the last month)
                If visitDate >= DateTime.Now.AddMonths(-1) Then
                    monthlyTotal += 1
                End If

                ' Track severity frequencies
                If severityCount.ContainsKey(severity) Then
                    severityCount(severity) += 1
                Else
                    severityCount.Add(severity, 1)
                End If
            End While

            ' Close the reader
            reader.Close()

            ' Determine the majority case
            If severityCount.Count > 0 Then
                majorityCase = severityCount.OrderByDescending(Function(x) x.Value).First().Key
                majorityCaseCount = severityCount(majorityCase)
            End If

        Catch ex As Exception
            ' Handle any potential errors with the connection or query
            MessageBox.Show("Error: " & ex.Message)
        Finally
            ' Ensure the connection is closed
            connection.Close()
        End Try

        ' Update the panel with the calculated data
        Dim majorityCaseNote As String = $"Majority of cases are {majorityCase} with {majorityCaseCount} cases."

        ' Create the display text for the label
        Dim displayText As String = $"Total Consultations: {totalConsultations}{Environment.NewLine}" &
                                $"Weekly: {weeklyTotal}, Monthly: {monthlyTotal}, Annual: {totalConsultations}{Environment.NewLine}" &
                                $"{majorityCaseNote}"

        ' Clear existing controls in the panel before adding new ones
        PanelWeeklyMonthlyAnnualTotalCase.Controls.Clear()

        ' Create and configure the label to display the data with bold and font size 9
        Dim lbl As New Label() With {
        .Text = displayText,
        .AutoSize = True,
        .Location = New Point(10, 10), ' Adjust the location if needed
        .Font = New Font("Arial", 9, FontStyle.Bold) ' Set font to bold and size 9
    }

        ' Add the label to the panel
        PanelWeeklyMonthlyAnnualTotalCase.Controls.Add(lbl)
    End Sub









    Private Sub UpdateTotalConsultationStudentMaleFemalePanel(selectedYear As String)
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim connection As New MySqlConnection(connectionString)
        maleCount = 0
        femaleCount = 0
        Dim totalConsultations As Integer = 0

        Try
            connection.Open()
            Dim query As String = "SELECT sp.gender " &
                            "FROM studentsprofile sp " &
                            "JOIN consultation c ON sp.patientID = c.StudentPatientID " & ' Corrected join condition
                            "WHERE c.CasesYear = @selectedYear"
            Dim cmd As New MySqlCommand(query, connection)
            cmd.Parameters.AddWithValue("@selectedYear", selectedYear)

            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            While reader.Read()
                Dim gender As String = reader.GetString("gender")
                If gender = "Male" Then
                    maleCount += 1
                ElseIf gender = "Female" Then
                    femaleCount += 1
                End If
                totalConsultations += 1 ' Count each consultation
            End While
            reader.Close()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            connection.Close()
        End Try

        ' Calculate gender distribution percentages
        Dim malePercentage As Double = 0
        Dim femalePercentage As Double = 0
        If totalConsultations > 0 Then
            malePercentage = (maleCount / totalConsultations) * 100
            femalePercentage = (femaleCount / totalConsultations) * 100
        End If

        ' Display text with total consultations, male/female counts, and percentages
        Dim displayText As String = $"Total Consultations: {totalConsultations}{Environment.NewLine}" &
                                $"Total Male Students: {maleCount} ({malePercentage:F2}%){Environment.NewLine}" &
                                $"Total Female Students: {femaleCount} ({femalePercentage:F2}%)"

        ' Add the label to the panel
        Dim lbl As New Label() With {
        .Text = displayText,
        .AutoSize = True,
        .Location = New Point(10, 10), ' Adjust the location if needed
        .Font = New Font("Arial", 9, FontStyle.Bold) ' Set font to bold and size 9
    }

        ' Clear existing controls in the panel before adding the new label
        PanelTotalConsultationStudentMaleFemale.Controls.Clear()
        PanelTotalConsultationStudentMaleFemale.Controls.Add(lbl)
    End Sub









    Private Sub AnalysisCommonCase_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Auto-generate the current school year
        Dim currentYear As Integer = Date.Today.Year
        Dim nextYear As Integer = currentYear + 1
        Dim schoolYear As String

        ' Assume school year starts in June
        If Date.Today.Month >= 6 Then
            schoolYear = $"{currentYear}-{nextYear}"
        Else
            schoolYear = $"{currentYear - 1}-{currentYear}"
        End If

        ' Ensure comboBoxYear1 contains the current school year
        If Not comboBoxYear1.Items.Contains(schoolYear) Then
            comboBoxYear1.Items.Add(schoolYear)
        End If

        ' Set the current school year as selected
        comboBoxYear1.SelectedItem = schoolYear
        UpdateBarsBasedOnSelection()
    End Sub









    ' Declare class-level fields to hold the counts
    Private maleCount As Integer = 0
    Private femaleCount As Integer = 0
    Private maleEmployeeCount As Integer = 0
    Private femaleEmployeeCount As Integer = 0




    Private Sub UpdateTotalConsultationEmployeeMaleFemalePanel(selectedYear As String)
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim connection As New MySqlConnection(connectionString)
        maleEmployeeCount = 0
        femaleEmployeeCount = 0
        Dim totalEmployeeConsultations As Integer = 0

        Try
            connection.Open()
            Dim query As String = "SELECT ep.egender " &
                            "FROM employeeprofile ep " &
                            "JOIN consultation c ON ep.patientID = c.EmployeePatientID " & ' Corrected join condition
                            "WHERE c.CasesYear = @selectedYear"
            Dim cmd As New MySqlCommand(query, connection)
            cmd.Parameters.AddWithValue("@selectedYear", selectedYear)

            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            While reader.Read()
                Dim gender As String = reader.GetString("egender")
                If gender = "Male" Then
                    maleEmployeeCount += 1
                ElseIf gender = "Female" Then
                    femaleEmployeeCount += 1
                End If
                totalEmployeeConsultations += 1 ' Count each consultation
            End While
            reader.Close()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            connection.Close()
        End Try

        ' Calculate gender distribution percentages
        Dim malePercentage As Double = 0
        Dim femalePercentage As Double = 0
        If totalEmployeeConsultations > 0 Then
            malePercentage = (maleEmployeeCount / totalEmployeeConsultations) * 100
            femalePercentage = (femaleEmployeeCount / totalEmployeeConsultations) * 100
        End If

        ' Display text with total consultations, male/female counts, and percentages
        Dim displayText As String = $"Total Employee Consultations: {totalEmployeeConsultations}{Environment.NewLine}" &
                                $"Total Male Employees: {maleEmployeeCount} ({malePercentage:F2}%){Environment.NewLine}" &
                                $"Total Female Employees: {femaleEmployeeCount} ({femalePercentage:F2}%)"

        ' Add the label to the panel
        Dim lbl As New Label() With {
        .Text = displayText,
        .AutoSize = True,
        .Location = New Point(10, 10), ' Adjust the location if needed
        .Font = New Font("Arial", 9, FontStyle.Bold) ' Set font to bold and size 9
    }

        ' Clear existing controls in the panel before adding the new label
        PanelTotalConsultationEmployeeMaleFemale.Controls.Clear()
        PanelTotalConsultationEmployeeMaleFemale.Controls.Add(lbl)
    End Sub
    Private Sub PrintDocument1_PrintPage(sender As Object, e As PrintPageEventArgs) Handles PrintDocument1.PrintPage
        Dim g As Graphics = e.Graphics
        g.PageUnit = GraphicsUnit.Point

        ' Capture the panel as an image
        Using panelBitmap As New Bitmap(Panel10.Width, Panel10.Height)
            Panel10.DrawToBitmap(panelBitmap, New Rectangle(0, 0, Panel10.Width, Panel10.Height))

            ' Padding from edges
            Dim padding As Single = 5

            ' Full page size minus padding
            Dim maxWidth As Single = e.PageBounds.Width - padding * 2
            Dim maxHeight As Single = e.PageBounds.Height - padding * 2

            ' Calculate normal scale
            Dim scaleX As Single = maxWidth / panelBitmap.Width
            Dim scaleY As Single = maxHeight / panelBitmap.Height
            Dim finalScale As Single = Math.Min(scaleX, scaleY)

            ' Manually shrink it down more (adjust factor as needed: 0.9 = 90%)
            finalScale *= 0.73F  ' 85% of the already-scaled size

            ' Apply scaled dimensions
            Dim finalWidth As Single = panelBitmap.Width * finalScale
            Dim finalHeight As Single = panelBitmap.Height * finalScale

            ' Align to top-left with padding
            Dim posX As Single = padding
            Dim posY As Single = padding

            ' Draw the resized image
            g.DrawImage(panelBitmap, posX, posY, finalWidth, finalHeight)

            ' Optional: print date at bottom-left
            Dim printDate As String = "Printed on: " & DateTime.Now.ToString("yyyy-MM-dd HH:mm")
            Dim printFont As New Font("Arial", 8)
            g.DrawString(printDate, printFont, Brushes.Black, padding, e.PageBounds.Height - 40)
        End Using
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        ' Hide the print button temporarily
        btnPrint.Visible = False

        ' Allow the UI to refresh and hide the button before capturing
        Application.DoEvents()

        ' Set the PrintPreviewDialog to show the document
        PrintPreviewDialog1.Document = PrintDocument1

        ' Show the preview
        If PrintPreviewDialog1.ShowDialog() = DialogResult.OK Then
            ' Proceed to print
            PrintDocument1.PrinterSettings = PrintDialog1.PrinterSettings
            PrintDocument1.Print()
        End If

        ' Show the print button again
        btnPrint.Visible = True
    End Sub


End Class

