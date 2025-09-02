Imports System.Drawing.Printing
Imports MySql.Data.MySqlClient

Public Class AnalysisBMI

    Dim totalStudents As Integer = 0
    Dim totalEmployees As Integer = 0
    Private boysCounts() As Integer
    Private girlsCounts() As Integer
    Private Sub AnalysisBMI_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim currentYear As Integer = Date.Now.Year
        Dim currentMonth As Integer = Date.Now.Month

        ' Determine the current school year start
        Dim currentSchoolYearStart As Integer = If(currentMonth < 6, currentYear - 1, currentYear)
        Dim currentSchoolYear As String = $"{currentSchoolYearStart}-{currentSchoolYearStart + 1}"

        ' Clear and add a range of school years (e.g., from 2020 to 2030)
        combo_schoolentry.Items.Clear()
        For year As Integer = 2024 To 2035
            combo_schoolentry.Items.Add($"{year}-{year + 1}")
        Next

        ' Auto-select the current school year if it exists in the list
        If combo_schoolentry.Items.Contains(currentSchoolYear) Then
            combo_schoolentry.SelectedItem = currentSchoolYear
        End If

        PanelBMI.BackColor = Color.Transparent
    End Sub


    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles PanelBMI.Click
        PanelBMI.BackColor = Color.Transparent
        PanelBMI.Invalidate()
    End Sub

    Private Function CalculateBMI(height As Decimal, weight As Decimal) As String
        ' Validate height and weight
        If height > 0 AndAlso weight > 0 Then
            ' Convert height to meters if needed
            If height > 10 Then height /= 100

            ' Calculate BMI
            Dim heightSquared As Decimal = height * height
            Dim bmi As Decimal = weight / heightSquared

            ' Round to 1 decimal place
            Dim roundedBMI As Decimal = Math.Round(bmi, 1)

            ' Return BMI category
            Return GetBMICategory(roundedBMI)
        Else
            Return "Invalid"
        End If
    End Function

    Private Function GetBMICategory(bmi As Decimal) As String
        Select Case bmi
            Case < 18.5D
                Return "Underweight"
            Case 18.5D To 24.9D
                Return "Normal weight"
            Case 25D To 29.9D
                Return "Overweight"
            Case Else
                Return "Obese"
        End Select
    End Function

    Private Function GetBMICategoryCounts(Optional schoolYear As String = "") As (Integer(), Integer())
        Dim boysCounts(3) As Integer
        Dim girlsCounts(3) As Integer
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"

        Try
            Using conn As New MySqlConnection(connectionString)
                conn.Open()
                Dim boysQuery As String = "
SELECT
    SUM(CASE WHEN schoolentry = @selectedPeriod AND bmi IS NOT NULL AND bmi != '' AND CAST(bmi AS DECIMAL(5,2)) < 18.5 THEN 1 ELSE 0 END) +
    SUM(CASE WHEN schoolentry2 = @selectedPeriod AND bmi2 IS NOT NULL AND bmi2 != '' AND CAST(bmi2 AS DECIMAL(5,2)) < 18.5 THEN 1 ELSE 0 END) +
    SUM(CASE WHEN schoolentry3 = @selectedPeriod AND bmi3 IS NOT NULL AND bmi3 != '' AND CAST(bmi3 AS DECIMAL(5,2)) < 18.5 THEN 1 ELSE 0 END) +
    SUM(CASE WHEN schoolentry4 = @selectedPeriod AND bmi4 IS NOT NULL AND bmi4 != '' AND CAST(bmi4 AS DECIMAL(5,2)) < 18.5 THEN 1 ELSE 0 END) +
    SUM(CASE WHEN schoolentry5 = @selectedPeriod AND bmi5 IS NOT NULL AND bmi5 != '' AND CAST(bmi5 AS DECIMAL(5,2)) < 18.5 THEN 1 ELSE 0 END) AS Underweight,

    SUM(CASE WHEN schoolentry = @selectedPeriod AND bmi IS NOT NULL AND bmi != '' AND CAST(bmi AS DECIMAL(5,2)) BETWEEN 18.5 AND 24.89 THEN 1 ELSE 0 END) +
    SUM(CASE WHEN schoolentry2 = @selectedPeriod AND bmi2 IS NOT NULL AND bmi2 != '' AND CAST(bmi2 AS DECIMAL(5,2)) BETWEEN 18.5 AND 24.89 THEN 1 ELSE 0 END) +
    SUM(CASE WHEN schoolentry3 = @selectedPeriod AND bmi3 IS NOT NULL AND bmi3 != '' AND CAST(bmi3 AS DECIMAL(5,2)) BETWEEN 18.5 AND 24.89 THEN 1 ELSE 0 END) +
    SUM(CASE WHEN schoolentry4 = @selectedPeriod AND bmi4 IS NOT NULL AND bmi4 != '' AND CAST(bmi4 AS DECIMAL(5,2)) BETWEEN 18.5 AND 24.89 THEN 1 ELSE 0 END) +
    SUM(CASE WHEN schoolentry5 = @selectedPeriod AND bmi5 IS NOT NULL AND bmi5 != '' AND CAST(bmi5 AS DECIMAL(5,2)) BETWEEN 18.5 AND 24.89 THEN 1 ELSE 0 END) AS Normal,

    SUM(CASE WHEN schoolentry = @selectedPeriod AND bmi IS NOT NULL AND bmi != '' AND CAST(bmi AS DECIMAL(5,2)) BETWEEN 25 AND 29.99 THEN 1 ELSE 0 END) +
    SUM(CASE WHEN schoolentry2 = @selectedPeriod AND bmi2 IS NOT NULL AND bmi2 != '' AND CAST(bmi2 AS DECIMAL(5,2)) BETWEEN 25 AND 29.99 THEN 1 ELSE 0 END) +
    SUM(CASE WHEN schoolentry3 = @selectedPeriod AND bmi3 IS NOT NULL AND bmi3 != '' AND CAST(bmi3 AS DECIMAL(5,2)) BETWEEN 25 AND 29.99 THEN 1 ELSE 0 END) +
    SUM(CASE WHEN schoolentry4 = @selectedPeriod AND bmi4 IS NOT NULL AND bmi4 != '' AND CAST(bmi4 AS DECIMAL(5,2)) BETWEEN 25 AND 29.99 THEN 1 ELSE 0 END) +
    SUM(CASE WHEN schoolentry5 = @selectedPeriod AND bmi5 IS NOT NULL AND bmi5 != '' AND CAST(bmi5 AS DECIMAL(5,2)) BETWEEN 25 AND 29.99 THEN 1 ELSE 0 END) AS Overweight,

    SUM(CASE WHEN schoolentry = @selectedPeriod AND bmi IS NOT NULL AND bmi != '' AND CAST(bmi AS DECIMAL(5,2)) >= 30 THEN 1 ELSE 0 END) +
    SUM(CASE WHEN schoolentry2 = @selectedPeriod AND bmi2 IS NOT NULL AND bmi2 != '' AND CAST(bmi2 AS DECIMAL(5,2)) >= 30 THEN 1 ELSE 0 END) +
    SUM(CASE WHEN schoolentry3 = @selectedPeriod AND bmi3 IS NOT NULL AND bmi3 != '' AND CAST(bmi3 AS DECIMAL(5,2)) >= 30 THEN 1 ELSE 0 END) +
    SUM(CASE WHEN schoolentry4 = @selectedPeriod AND bmi4 IS NOT NULL AND bmi4 != '' AND CAST(bmi4 AS DECIMAL(5,2)) >= 30 THEN 1 ELSE 0 END) +
    SUM(CASE WHEN schoolentry5 = @selectedPeriod AND bmi5 IS NOT NULL AND bmi5 != '' AND CAST(bmi5 AS DECIMAL(5,2)) >= 30 THEN 1 ELSE 0 END) AS Obese
FROM generalsurvey g
INNER JOIN studentsprofile s ON g.StudentPatientID = s.patientID
WHERE s.Gender = 'Male'
"



                Using boysCmd As New MySqlCommand(boysQuery, conn)
                    boysCmd.Parameters.AddWithValue("@selectedPeriod", schoolYear)

                    Using reader As MySqlDataReader = boysCmd.ExecuteReader()
                        If reader.Read() Then
                            boysCounts(0) = If(IsDBNull(reader("Underweight")), 0, Convert.ToInt32(reader("Underweight")))
                            boysCounts(1) = If(IsDBNull(reader("Normal")), 0, Convert.ToInt32(reader("Normal")))
                            boysCounts(2) = If(IsDBNull(reader("Overweight")), 0, Convert.ToInt32(reader("Overweight")))
                            boysCounts(3) = If(IsDBNull(reader("Obese")), 0, Convert.ToInt32(reader("Obese")))
                        End If

                    End Using
                End Using

                ' === GIRLS QUERY ===
                Dim girlsQuery As String = "
               SELECT
    SUM(CASE WHEN schoolentry = @selectedPeriod AND bmi IS NOT NULL AND bmi != '' AND CAST(bmi AS DECIMAL(5,2)) < 18.5 THEN 1 ELSE 0 END) +
    SUM(CASE WHEN schoolentry2 = @selectedPeriod AND bmi2 IS NOT NULL AND bmi2 != '' AND CAST(bmi2 AS DECIMAL(5,2)) < 18.5 THEN 1 ELSE 0 END) +
    SUM(CASE WHEN schoolentry3 = @selectedPeriod AND bmi3 IS NOT NULL AND bmi3 != '' AND CAST(bmi3 AS DECIMAL(5,2)) < 18.5 THEN 1 ELSE 0 END) +
    SUM(CASE WHEN schoolentry4 = @selectedPeriod AND bmi4 IS NOT NULL AND bmi4 != '' AND CAST(bmi4 AS DECIMAL(5,2)) < 18.5 THEN 1 ELSE 0 END) +
    SUM(CASE WHEN schoolentry5 = @selectedPeriod AND bmi5 IS NOT NULL AND bmi5 != '' AND CAST(bmi5 AS DECIMAL(5,2)) < 18.5 THEN 1 ELSE 0 END) AS Underweight,

    SUM(CASE WHEN schoolentry = @selectedPeriod AND bmi IS NOT NULL AND bmi != '' AND CAST(bmi AS DECIMAL(5,2)) BETWEEN 18.5 AND 24.89 THEN 1 ELSE 0 END) +
    SUM(CASE WHEN schoolentry2 = @selectedPeriod AND bmi2 IS NOT NULL AND bmi2 != '' AND CAST(bmi2 AS DECIMAL(5,2)) BETWEEN 18.5 AND 24.89 THEN 1 ELSE 0 END) +
    SUM(CASE WHEN schoolentry3 = @selectedPeriod AND bmi3 IS NOT NULL AND bmi3 != '' AND CAST(bmi3 AS DECIMAL(5,2)) BETWEEN 18.5 AND 24.89 THEN 1 ELSE 0 END) +
    SUM(CASE WHEN schoolentry4 = @selectedPeriod AND bmi4 IS NOT NULL AND bmi4 != '' AND CAST(bmi4 AS DECIMAL(5,2)) BETWEEN 18.5 AND 24.89 THEN 1 ELSE 0 END) +
    SUM(CASE WHEN schoolentry5 = @selectedPeriod AND bmi5 IS NOT NULL AND bmi5 != '' AND CAST(bmi5 AS DECIMAL(5,2)) BETWEEN 18.5 AND 24.89 THEN 1 ELSE 0 END) AS Normal,

    SUM(CASE WHEN schoolentry = @selectedPeriod AND bmi IS NOT NULL AND bmi != '' AND CAST(bmi AS DECIMAL(5,2)) BETWEEN 25 AND 29.99 THEN 1 ELSE 0 END) +
    SUM(CASE WHEN schoolentry2 = @selectedPeriod AND bmi2 IS NOT NULL AND bmi2 != '' AND CAST(bmi2 AS DECIMAL(5,2)) BETWEEN 25 AND 29.99 THEN 1 ELSE 0 END) +
    SUM(CASE WHEN schoolentry3 = @selectedPeriod AND bmi3 IS NOT NULL AND bmi3 != '' AND CAST(bmi3 AS DECIMAL(5,2)) BETWEEN 25 AND 29.99 THEN 1 ELSE 0 END) +
    SUM(CASE WHEN schoolentry4 = @selectedPeriod AND bmi4 IS NOT NULL AND bmi4 != '' AND CAST(bmi4 AS DECIMAL(5,2)) BETWEEN 25 AND 29.99 THEN 1 ELSE 0 END) +
    SUM(CASE WHEN schoolentry5 = @selectedPeriod AND bmi5 IS NOT NULL AND bmi5 != '' AND CAST(bmi5 AS DECIMAL(5,2)) BETWEEN 25 AND 29.99 THEN 1 ELSE 0 END) AS Overweight,

    SUM(CASE WHEN schoolentry = @selectedPeriod AND bmi IS NOT NULL AND bmi != '' AND CAST(bmi AS DECIMAL(5,2)) >= 30 THEN 1 ELSE 0 END) +
    SUM(CASE WHEN schoolentry2 = @selectedPeriod AND bmi2 IS NOT NULL AND bmi2 != '' AND CAST(bmi2 AS DECIMAL(5,2)) >= 30 THEN 1 ELSE 0 END) +
    SUM(CASE WHEN schoolentry3 = @selectedPeriod AND bmi3 IS NOT NULL AND bmi3 != '' AND CAST(bmi3 AS DECIMAL(5,2)) >= 30 THEN 1 ELSE 0 END) +
    SUM(CASE WHEN schoolentry4 = @selectedPeriod AND bmi4 IS NOT NULL AND bmi4 != '' AND CAST(bmi4 AS DECIMAL(5,2)) >= 30 THEN 1 ELSE 0 END) +
    SUM(CASE WHEN schoolentry5 = @selectedPeriod AND bmi5 IS NOT NULL AND bmi5 != '' AND CAST(bmi5 AS DECIMAL(5,2)) >= 30 THEN 1 ELSE 0 END) AS Obese
FROM generalsurvey g
INNER JOIN studentsprofile s ON g.StudentPatientID = s.patientID
WHERE s.Gender = 'Female'
"


                Using girlsCmd As New MySqlCommand(girlsQuery, conn)
                    girlsCmd.Parameters.AddWithValue("@selectedPeriod", schoolYear)

                    Using reader As MySqlDataReader = girlsCmd.ExecuteReader()
                        If reader.Read() Then
                            girlsCounts(0) = If(IsDBNull(reader("Underweight")), 0, Convert.ToInt32(reader("Underweight")))
                            girlsCounts(1) = If(IsDBNull(reader("Normal")), 0, Convert.ToInt32(reader("Normal")))
                            girlsCounts(2) = If(IsDBNull(reader("Overweight")), 0, Convert.ToInt32(reader("Overweight")))
                            girlsCounts(3) = If(IsDBNull(reader("Obese")), 0, Convert.ToInt32(reader("Obese")))
                        End If
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try

        Return (boysCounts, girlsCounts)
    End Function

    Private Sub PictureBox3_Paint(sender As Object, e As PaintEventArgs) Handles PanelBMI.Paint
        ' Get the BMI category counts for both boys and girls
        Dim bmiData = GetBMICategoryCounts(combo_schoolentry.SelectedItem?.ToString())
        Dim boysCounts = bmiData.Item1
        Dim girlsCounts = bmiData.Item2
        Dim categories() As String = {"Underweight", "Normal weight", "Overweight", "Obese"}

        ' Calculate the total counts for boys and girls
        Dim totalBoys As Integer = boysCounts.Sum()
        Dim totalGirls As Integer = girlsCounts.Sum()

        ' Calculate the combined total counts for each category (both boys and girls)
        Dim totalCounts(3) As Integer
        For i As Integer = 0 To 3
            totalCounts(i) = boysCounts(i) + girlsCounts(i)
        Next

        ' Calculate percentages for boys and girls
        Dim boysPercentages(3) As Double
        Dim girlsPercentages(3) As Double
        For i As Integer = 0 To 3
            boysPercentages(i) = If(totalBoys > 0, (boysCounts(i) / totalBoys) * 100, 0)
            girlsPercentages(i) = If(totalGirls > 0, (girlsCounts(i) / totalGirls) * 100, 0)
        Next

        ' Bar width, spacing, and scaling factors
        Dim barWidth = 12
        Dim spacing = 60
        Dim groupSpacing = 5
        Dim maxHeight = PanelBMI.Height - 215
        Dim scaleFactor As Single = 0.8F

        ' Draw the grid and percentage labels
        Dim gridSpacing As Single = (PanelBMI.Height - 100) / 10
        For i = 0 To 10
            Dim yPosition = PanelBMI.Height - i * gridSpacing - 40
            e.Graphics.DrawLine(Pens.LightGray, 30, yPosition, PanelBMI.Width - 20, yPosition)
            e.Graphics.DrawString((i * 10).ToString & "%", New Font("Arial", 8, FontStyle.Bold), Brushes.Black, 5, yPosition - 7)
        Next

        ' Loop through each BMI category and draw the bars
        For i = 0 To 3
            ' Calculate the bar height for boys and girls based on their respective counts
            Dim boysBarHeight As Single = (boysCounts(i) / totalBoys) * maxHeight * scaleFactor
            Dim girlsBarHeight As Single = (girlsCounts(i) / totalGirls) * maxHeight * scaleFactor

            ' Position for the bars
            Dim xBoys = i * (2 * barWidth + spacing) + 60
            Dim xGirls = xBoys + barWidth + groupSpacing

            ' Calculate the vertical position based on the bar height
            Dim yBoys = PanelBMI.Height - boysBarHeight - 40
            Dim yGirls = PanelBMI.Height - girlsBarHeight - 40

            ' Draw the boys' and girls' bars for each BMI category
            If boysCounts(i) > 0 Then
                e.Graphics.FillRectangle(Brushes.Blue, xBoys, yBoys, barWidth, boysBarHeight)
            End If
            If girlsCounts(i) > 0 Then
                e.Graphics.FillRectangle(Brushes.Pink, xGirls, yGirls, barWidth, girlsBarHeight)
            End If
        Next

        ' Draw the axis lines
        e.Graphics.DrawLine(Pens.Brown, 30, PanelBMI.Height - 40, PanelBMI.Width - 20, PanelBMI.Height - 40)
        e.Graphics.DrawLine(Pens.YellowGreen, 30, 10, 30, PanelBMI.Height - 40)
    End Sub

    Private Sub combo_schoolentry_SelectedIndexChanged(sender As Object, e As EventArgs) Handles combo_schoolentry.SelectedIndexChanged
        ' Get the selected school year from the combo box
        Dim selectedYear As String = combo_schoolentry.SelectedItem?.ToString()

        ' If a valid year is selected, fetch and update the counts for the selected year
        If Not String.IsNullOrEmpty(selectedYear) Then
            ' Clear the previous report or notes
            ClearReport()

            ' Fetch the BMI counts for the selected year
            Dim counts = GetBMICategoryCounts(selectedYear)
            boysCounts = counts.Item1
            girlsCounts = counts.Item2

            ' Refresh the panels
            PanelBMI.Invalidate()
            PanelBMIInformation.Invalidate() ' Refresh the Panel with the updated report
        Else
            MessageBox.Show("Please select a valid school year.", "Invalid Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub ClearReport()
        PanelBMIInformation.Invalidate()
    End Sub

    Private Sub PanelBMIInformation_Paint(sender As Object, e As PaintEventArgs) Handles PanelBMIInformation.Paint
        Dim yStart As Integer = 10 ' Starting Y position for top information
        Dim headerFont As New Font("Arial", 12, FontStyle.Bold)
        Dim textFont As New Font("Arial", 9, FontStyle.Bold)
        Dim headerBrush As Brush = Brushes.Navy
        Dim textBrush As Brush = Brushes.Black

        ' Render top information: BMI Year, Note, Importance, Analysis, Suggestions
        Dim reportText As New List(Of String)
        reportText.Add($"BMI Year: {combo_schoolentry.SelectedItem?.ToString()}")
        reportText.Add($"Note: The BMI categories represent the health status of students based on their height and weight.")
        reportText.Add($"Importance: Monitoring BMI is crucial for identifying students at risk of health issues.")
        reportText.Add($"Analysis: The BMI distribution provides insights into the general health of boys and girls in the selected year.")
        reportText.Add($"Suggestions: Consider implementing health interventions for students 'Overweight' and 'Obese' categories.")

        Dim xPosition As Integer = 15 ' Left alignment for text
        For Each line As String In reportText
            e.Graphics.DrawString(line, textFont, textBrush, xPosition, yStart)
            yStart += 18 ' Space between lines
        Next
        yStart += 18 ' Additional space before drawing the BMI categories

        ' Check for valid data before using boysCounts or girlsCounts
        If boysCounts Is Nothing OrElse girlsCounts Is Nothing Then
            e.Graphics.DrawString("No data available.", New Font("Arial", 10, FontStyle.Bold), Brushes.Black, xPosition, yStart)
            Return
        End If

        ' Calculate totals for boys and girls
        Dim totalBoys As Integer = boysCounts.Sum()
        Dim totalGirls As Integer = girlsCounts.Sum()

        ' Define X positions for the headers and values
        Dim boysColumnX As Integer = xPosition
        Dim girlsColumnX As Integer = PanelBMIInformation.Width / 2

        ' Adjust the column spacing to ensure alignment
        Dim columnSpacing As Integer = 150 ' Adjust this value if needed to align the columns properly

        ' Draw headers for boys' and girls' columns
        e.Graphics.DrawString($"Total Boys: {totalBoys}", headerFont, headerBrush, boysColumnX, yStart)
        e.Graphics.DrawString($"Total Girls: {totalGirls}", headerFont, headerBrush, girlsColumnX, yStart)

        ' Add space before drawing the BMI categories to avoid overlap
        yStart += 25 ' Increased space between headers and BMI categories

        ' Calculate percentages for each category
        Dim boysPercentages(3) As Double
        Dim girlsPercentages(3) As Double
        For i As Integer = 0 To 3
            boysPercentages(i) = If(totalBoys > 0, (boysCounts(i) / totalBoys) * 100, 0)
            girlsPercentages(i) = If(totalGirls > 0, (girlsCounts(i) / totalGirls) * 100, 0)
        Next

        ' Draw BMI categories for Boys and Girls
        Dim categories() As String = {"Underweight:", "Normal weight:", "Overweight:", "Obese:"}
        For i As Integer = 0 To categories.Length - 1
            e.Graphics.DrawString(categories(i), textFont, textBrush, boysColumnX, yStart)
            e.Graphics.DrawString($"{boysCounts(i)} ({boysPercentages(i):F1}%)", textFont, textBrush, boysColumnX + 120, yStart)

            e.Graphics.DrawString(categories(i), textFont, textBrush, girlsColumnX, yStart)
            e.Graphics.DrawString($"{girlsCounts(i)} ({girlsPercentages(i):F1}%)", textFont, textBrush, girlsColumnX + 120, yStart)

            yStart += 18 ' Move down for the next category
        Next

        ' Handle case when there's no data
        If boysCounts.All(Function(count) count = 0) AndAlso girlsCounts.All(Function(count) count = 0) Then
            e.Graphics.DrawString("No data available for the selected year.", New Font("Arial", 10, FontStyle.Bold), Brushes.Black, xPosition, yStart)
            Return
        End If

        ' Add total counts and percentages at the end
        Dim totalStudents As Integer = totalBoys + totalGirls
        Dim totalCounts(3) As Integer
        Dim totalPercentages(3) As Double
        For i As Integer = 0 To 3
            totalCounts(i) = boysCounts(i) + girlsCounts(i)
            totalPercentages(i) = If(totalStudents > 0, (totalCounts(i) / totalStudents) * 100, 0)
        Next

        yStart += 25 ' Space before totals
        For i As Integer = 0 To 3
            e.Graphics.DrawString($"{categories(i)}: {totalCounts(i)} ({totalPercentages(i):F1}%)", textFont, textBrush, xPosition, yStart)
            yStart += 18
        Next
    End Sub

    Private Sub PrintDocument1_PrintPage(sender As Object, e As PrintPageEventArgs) Handles PrintDocument1.PrintPage
        Dim g As Graphics = e.Graphics
        g.PageUnit = GraphicsUnit.Point

        ' --- Step 1: Save original sizes and positions ---
        Dim originalPanel8Size As Size = Panel8.Size
        Dim originalPanelBMISize As Size = PanelBMI.Size
        Dim originalPanel8Location As Point = Panel8.Location
        Dim originalPanelBMILocation As Point = PanelBMI.Location

        ' --- Step 2: Resize panels to fit full content ---
        Panel8.AutoScroll = False
        Panel8.Height = Panel8.PreferredSize.Height

        PanelBMI.AutoScroll = False
        PanelBMI.Height = PanelBMI.PreferredSize.Height

        ' --- Step 3: Calculate full area (Label8 + Panel8 + PanelBMI) ---
        Dim topMostY As Integer = Math.Min(Label8.Top, Math.Min(Panel8.Top, PanelBMI.Top))
        Dim bottomMostY As Integer = Math.Max(Label8.Bottom, Math.Max(Panel8.Bottom, PanelBMI.Bottom))
        Dim combinedHeight As Integer = bottomMostY - topMostY
        Dim combinedWidth As Integer = Math.Max(Label8.Right, Math.Max(Panel8.Right, PanelBMI.Right))

        Using combinedBitmap As New Bitmap(combinedWidth, combinedHeight)
            Using gCombined As Graphics = Graphics.FromImage(combinedBitmap)
                gCombined.Clear(Color.White)

                ' Draw Label8
                Dim labelRect As New Rectangle(Label8.Left, Label8.Top - topMostY, Label8.Width, Label8.Height)
                Dim labelFont As New Font(Label8.Font.FontFamily, Label8.Font.Size, Label8.Font.Style)
                TextRenderer.DrawText(gCombined, Label8.Text, labelFont, labelRect, Label8.ForeColor, Label8.BackColor)

                ' Draw Panel8
                Panel8.DrawToBitmap(combinedBitmap, New Rectangle(Panel8.Left, Panel8.Top - topMostY, Panel8.Width, Panel8.Height))

                ' Draw PanelBMI
                PanelBMI.DrawToBitmap(combinedBitmap, New Rectangle(PanelBMI.Left, PanelBMI.Top - topMostY, PanelBMI.Width, PanelBMI.Height))
            End Using

            ' --- Step 4: Scale to fit page with margin ---
            Dim padding As Single = 1
            Dim maxWidth As Single = e.PageBounds.Width - padding * 2
            Dim maxHeight As Single = e.PageBounds.Height - padding * 2

            Dim scaleX As Single = maxWidth / combinedBitmap.Width
            Dim scaleY As Single = maxHeight / combinedBitmap.Height
            Dim finalScale As Single = Math.Min(scaleX, scaleY)

            finalScale *= 0.73F

            Dim finalWidth As Single = combinedBitmap.Width * finalScale
            Dim finalHeight As Single = combinedBitmap.Height * finalScale

            Dim posX As Single = padding
            Dim posY As Single = padding

            g.DrawImage(combinedBitmap, posX, posY, finalWidth, finalHeight)

            ' --- Step 5: Print timestamp ---
            Dim printDate As String = "Printed on: " & DateTime.Now.ToString("yyyy-MM-dd HH:mm")
            Dim printFont As New Font("Arial", 8)
            g.DrawString(printDate, printFont, Brushes.Black, padding, e.PageBounds.Height - 40)
        End Using

        ' --- Step 6: Restore original sizes and positions ---
        Panel8.Size = originalPanel8Size
        PanelBMI.Size = originalPanelBMISize
        Panel8.Location = originalPanel8Location
        PanelBMI.Location = originalPanelBMILocation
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
