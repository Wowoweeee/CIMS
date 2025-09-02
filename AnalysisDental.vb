Imports MySql.Data.MySqlClient
Imports System.Drawing.Printing
Imports System.Linq

Public Class AnalysisDental

    ' DENTAL ANALYSIS
    ' Declare variables to hold the counts for each grade, including Kindergarten
    Private ExaminationKinder As Integer = 0
    Private Examination7thGrade As Integer = 0
    Private Examination12thGrade As Integer = 0

    Private WithDecayCavityKinder As Integer = 0
    Private WithDecayCavity7thGrade As Integer = 0
    Private WithDecayCavity12thGrade As Integer = 0

    Private NoDecayCavityKinder As Integer = 0
    Private NoDecayCavity7thGrade As Integer = 0
    Private NoDecayCavity12thGrade As Integer = 0

    Private WithFillingsCrownsBridgesKinder As Integer = 0
    Private WithFillingsCrownsBridges7thGrade As Integer = 0
    Private WithFillingsCrownsBridges12thGrade As Integer = 0

    Private NoFillingsCrownsBridgesKinder As Integer = 0
    Private NoFillingsCrownsBridges7thGrade As Integer = 0
    Private NoFillingsCrownsBridges12thGrade As Integer = 0

    Private WithChipsCracksKinder As Integer = 0
    Private WithChipsCracks7thGrade As Integer = 0
    Private WithChipsCracks12thGrade As Integer = 0

    Private NoChipsCracksKinder As Integer = 0
    Private NoChipsCracks7thGrade As Integer = 0
    Private NoChipsCracks12thGrade As Integer = 0

    Private YesUrgentsKinder As Integer = 0
    Private YesUrgents7thGrade As Integer = 0
    Private YesUrgents12thGrade As Integer = 0

    Private count As Object

    Private Sub FetchDentalData(selectedYear As String)
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"

        Dim query As String = "
            SELECT Grade, 
                   SUM(CASE WHEN Examination = '✔' THEN 1 ELSE 0 END) AS ExaminationCount,
                   SUM(CASE WHEN WithDecayCavity  = '✔' THEN 1 ELSE 0 END) AS WithDecayCavityCount,
                   SUM(CASE WHEN NoDecayCavity  = '✔' THEN 1 ELSE 0 END) AS NoDecayCavityCount,
                   SUM(CASE WHEN WithFillingsCrownsBridges  = '✔' THEN 1 ELSE 0 END) AS WithFillingsCrownsBridgesCount,
                   SUM(CASE WHEN NoFillingsCrownsBridges  = '✔' THEN 1 ELSE 0 END) AS NoFillingsCrownsBridgesCount,
                   SUM(CASE WHEN WithChipsCracks  = '✔' THEN 1 ELSE 0 END) AS WithChipsCracksCount,
                   SUM(CASE WHEN NoChipsCracks  = '✔' THEN 1 ELSE 0 END) AS NoChipsCracksCount,
                   SUM(CASE WHEN YesUrgent  = '✔' THEN 1 ELSE 0 END) AS YesUrgentCount
            FROM dental 
            WHERE SchoolEntry = @SelectedYear
            GROUP BY Grade"

        Using connection As New MySql.Data.MySqlClient.MySqlConnection(connectionString)
            Dim command As New MySql.Data.MySqlClient.MySqlCommand(query, connection)
            command.Parameters.AddWithValue("@SelectedYear", selectedYear)

            Try
                connection.Open()
                Dim reader As MySql.Data.MySqlClient.MySqlDataReader = command.ExecuteReader()
                ResetCounts()
                While reader.Read()
                    Dim grade As String = reader("Grade").ToString()
                    Dim examinationCount As Integer = Convert.ToInt32(reader("ExaminationCount"))
                    Dim WithDecayCavityCount As Integer = Convert.ToInt32(reader("WithDecayCavityCount"))
                    Dim NoDecayCavityCount As Integer = Convert.ToInt32(reader("NoDecayCavityCount"))
                    Dim withFillingsCrownsBridgesCount As Integer = Convert.ToInt32(reader("WithFillingsCrownsBridgesCount"))
                    Dim NoFillingsCrownsBridgesCount As Integer = Convert.ToInt32(reader("NoFillingsCrownsBridgesCount"))
                    Dim withChipsCracksCount As Integer = Convert.ToInt32(reader("WithChipsCracksCount"))
                    Dim NoChipsCracksCount As Integer = Convert.ToInt32(reader("NoChipsCracksCount"))
                    Dim yesUrgentsCount As Integer = Convert.ToInt32(reader("YesUrgentCount"))

                    AssignValuesBasedOnGrade(grade, examinationCount, WithDecayCavityCount, NoDecayCavityCount, withFillingsCrownsBridgesCount, NoFillingsCrownsBridgesCount, withChipsCracksCount, NoChipsCracksCount, yesUrgentsCount)
                End While

            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub ResetCounts()
        ' Reset counts for Kindergarten
        ExaminationKinder = 0
        WithDecayCavityKinder = 0
        NoDecayCavityKinder = 0
        WithFillingsCrownsBridgesKinder = 0
        NoFillingsCrownsBridgesKinder = 0
        WithChipsCracksKinder = 0
        NoChipsCracksKinder = 0
        YesUrgentsKinder = 0

        ' Reset counts for 7th grade
        Examination7thGrade = 0
        WithDecayCavity7thGrade = 0
        NoDecayCavity7thGrade = 0
        WithFillingsCrownsBridges7thGrade = 0
        NoFillingsCrownsBridges7thGrade = 0
        WithChipsCracks7thGrade = 0
        NoChipsCracks7thGrade = 0
        YesUrgents7thGrade = 0

        ' Reset counts for 12th grade
        Examination12thGrade = 0
        WithDecayCavity12thGrade = 0
        NoDecayCavity12thGrade = 0
        WithFillingsCrownsBridges12thGrade = 0
        NoFillingsCrownsBridges12thGrade = 0
        WithChipsCracks12thGrade = 0
        NoChipsCracks12thGrade = 0
        YesUrgents12thGrade = 0
    End Sub

    Private Sub AssignValuesBasedOnGrade(grade As String, examinationCount As Integer, withDecayCavityCount As Integer, noDecayCavityCount As Integer, withFillingsCrownsBridgesCount As Integer, noFillingsCrownsBridgesCount As Integer, withChipsCracksCount As Integer, noChipsCracksCount As Integer, yesUrgentsCount As Integer)
        If grade = "Kinder" Then
            ExaminationKinder = examinationCount
            WithDecayCavityKinder = withDecayCavityCount
            NoDecayCavityKinder = noDecayCavityCount
            WithFillingsCrownsBridgesKinder = withFillingsCrownsBridgesCount
            NoFillingsCrownsBridgesKinder = noFillingsCrownsBridgesCount
            WithChipsCracksKinder = withChipsCracksCount
            NoChipsCracksKinder = noChipsCracksCount
            YesUrgentsKinder = yesUrgentsCount
        ElseIf grade = "Highschool" Then
            Examination7thGrade = examinationCount
            WithDecayCavity7thGrade = withDecayCavityCount
            NoDecayCavity7thGrade = noDecayCavityCount
            WithFillingsCrownsBridges7thGrade = withFillingsCrownsBridgesCount
            NoFillingsCrownsBridges7thGrade = noFillingsCrownsBridgesCount
            WithChipsCracks7thGrade = withChipsCracksCount
            NoChipsCracks7thGrade = noChipsCracksCount
            YesUrgents7thGrade = yesUrgentsCount
        ElseIf grade = "Senior High" Then
            Examination12thGrade = examinationCount
            WithDecayCavity12thGrade = withDecayCavityCount
            NoDecayCavity12thGrade = noDecayCavityCount
            WithFillingsCrownsBridges12thGrade = withFillingsCrownsBridgesCount
            NoFillingsCrownsBridges12thGrade = noFillingsCrownsBridgesCount
            WithChipsCracks12thGrade = withChipsCracksCount
            NoChipsCracks12thGrade = noChipsCracksCount
            YesUrgents12thGrade = yesUrgentsCount
        End If
    End Sub

    Private Sub picturebox_Dental_Paint(sender As Object, e As PaintEventArgs) Handles picturebox_Dental.Paint
        DrawGradeBoxes(e.Graphics)
        Dim g = e.Graphics
        Dim barWidth = 20
        Dim spacing = 0
        Dim groupSpacing = 43
        Dim height = picturebox_Dental.Height - 10 ' Use the height of the PictureBox
        Dim maxBarHeight = height - 75

        Dim maxCount1 = Math.Max(ExaminationKinder, Math.Max(Examination7thGrade, Examination12thGrade))
        Dim maxCount2 = Math.Max(WithDecayCavityKinder, Math.Max(WithDecayCavity7thGrade, WithDecayCavity12thGrade))
        Dim maxCount3 = Math.Max(NoDecayCavityKinder, Math.Max(NoDecayCavity7thGrade, NoDecayCavity12thGrade))
        Dim maxCount4 = Math.Max(WithFillingsCrownsBridgesKinder, Math.Max(WithFillingsCrownsBridges7thGrade, WithFillingsCrownsBridges12thGrade))
        Dim maxCount5 = Math.Max(NoFillingsCrownsBridgesKinder, Math.Max(NoFillingsCrownsBridges7thGrade, NoFillingsCrownsBridges12thGrade))
        Dim maxCount6 = Math.Max(WithChipsCracksKinder, Math.Max(WithChipsCracks7thGrade, WithChipsCracks12thGrade))
        Dim maxCount7 = Math.Max(NoChipsCracksKinder, Math.Max(NoChipsCracks7thGrade, NoChipsCracks12thGrade))
        Dim maxCount8 = Math.Max(YesUrgentsKinder, Math.Max(YesUrgents7thGrade, YesUrgents12thGrade))

        Dim maxCount = Math.Max(Math.Max(maxCount1, maxCount2),
            Math.Max(Math.Max(maxCount3, maxCount4),
                     Math.Max(Math.Max(maxCount5, maxCount6),
                              Math.Max(maxCount7, maxCount8))))


        If maxCount = 0 Then
            maxCount = 1
        End If

        Dim heightExaminationKinder As Integer = ExaminationKinder / maxCount * maxBarHeight * 1 ' Added Kinder data
        Dim heightExamination7thGrade As Integer = Examination7thGrade / maxCount * maxBarHeight * 1
        Dim heightExamination12thGrade As Integer = Examination12thGrade / maxCount * maxBarHeight * 1

        Dim heightWithDecayCavityKinder As Integer = WithDecayCavityKinder / maxCount * maxBarHeight * 1 ' Added Kinder data
        Dim heightWithDecayCavity7thGrade As Integer = WithDecayCavity7thGrade / maxCount * maxBarHeight * 1
        Dim heightWithDecayCavity12thGrade As Integer = WithDecayCavity12thGrade / maxCount * maxBarHeight * 1

        Dim heightNoDecayCavityKinder As Integer = NoDecayCavityKinder / maxCount * maxBarHeight * 1 ' Added Kinder data
        Dim heightNoDecayCavity7thGrade As Integer = NoDecayCavity7thGrade / maxCount * maxBarHeight * 1
        Dim heightNoDecayCavity12thGrade As Integer = NoDecayCavity12thGrade / maxCount * maxBarHeight * 1

        Dim heightWithFillingsCrownsBridgesKinder As Integer = WithFillingsCrownsBridgesKinder / maxCount * maxBarHeight * 1 ' Added Kinder data
        Dim heightWithFillingsCrownsBridges7thGrade As Integer = WithFillingsCrownsBridges7thGrade / maxCount * maxBarHeight * 1
        Dim heightWithFillingsCrownsBridges12thGrade As Integer = WithFillingsCrownsBridges12thGrade / maxCount * maxBarHeight * 1

        Dim heightNoFillingsCrownsBridgesKinder As Integer = NoFillingsCrownsBridgesKinder / maxCount * maxBarHeight * 1 ' Added Kinder data
        Dim heightNoFillingsCrownsBridges7thGrade As Integer = NoFillingsCrownsBridges7thGrade / maxCount * maxBarHeight * 1
        Dim heightNoFillingsCrownsBridges12thGrade As Integer = NoFillingsCrownsBridges12thGrade / maxCount * maxBarHeight * 1

        Dim heightWithChipsCracksKinder As Integer = WithChipsCracksKinder / maxCount * maxBarHeight * 1 ' Added Kinder data
        Dim heightWithChipsCracks7thGrade As Integer = WithChipsCracks7thGrade / maxCount * maxBarHeight * 1
        Dim heightWithChipsCracks12thGrade As Integer = WithChipsCracks12thGrade / maxCount * maxBarHeight * 1

        Dim heightNoChipsCracksKinder As Integer = NoChipsCracksKinder / maxCount * maxBarHeight * 1 ' Added Kinder data
        Dim heightNoChipsCracks7thGrade As Integer = NoChipsCracks7thGrade / maxCount * maxBarHeight * 1
        Dim heightNoChipsCracks12thGrade As Integer = NoChipsCracks12thGrade / maxCount * maxBarHeight * 1

        Dim heightYesUrgentsKinder As Integer = YesUrgentsKinder / maxCount * maxBarHeight * 1 ' Added Kinder data
        Dim heightYesUrgents7thGrade As Integer = YesUrgents7thGrade / maxCount * maxBarHeight * 1
        Dim heightYesUrgents12thGrade As Integer = YesUrgents12thGrade / maxCount * maxBarHeight * 1




        Dim verticalLineX = 20
        g.DrawLine(Pens.Gray, verticalLineX, 10, verticalLineX, height - 40)
        Dim smallBoldFont As New Font(Font.FontFamily, 8, FontStyle.Bold)
        For i = 0 To 10
            Dim yPosition As Integer = height - 40 - i * (maxBarHeight / 10)
            g.DrawLine(Pens.Gray, verticalLineX, yPosition, picturebox_Dental.Width - 10, yPosition)
            g.DrawString((i * 10).ToString & "%", smallBoldFont, Brushes.Black, 0, yPosition - 10)
        Next

        Dim xPosition = 30
        Dim whiteBoldFont As New Font(Font.FontFamily, 7, FontStyle.Bold)

        g.FillRectangle(Brushes.Green, xPosition, height - 40 - heightExaminationKinder, barWidth, heightExaminationKinder) ' Kinder Examination bar
        ' g.DrawString(ExaminationKinder.ToString, whiteBoldFont, Brushes.White, xPosition, height - 16 - heightExaminationKinder - 40) ' Count above bar
        xPosition += barWidth + spacing
        g.FillRectangle(Brushes.Blue, xPosition, height - 40 - heightExamination7thGrade, barWidth, heightExamination7thGrade) ' 7th Grade Examination bar
        ' g.DrawString(Examination7thGrade.ToString, whiteBoldFont, Brushes.White, xPosition, height - 16 - heightExamination7thGrade - 40) ' Count above bar
        xPosition += barWidth + spacing
        g.FillRectangle(Brushes.Pink, xPosition, height - 40 - heightExamination12thGrade, barWidth, heightExamination12thGrade) ' 12th Grade Examination bar
        ' g.DrawString(Examination12thGrade.ToString, whiteBoldFont, Brushes.White, xPosition, height - 16 - heightExamination12thGrade - 40) ' Count above bar

        xPosition += barWidth + spacing + groupSpacing

        g.FillRectangle(Brushes.Green, xPosition, height - 40 - heightWithDecayCavityKinder, barWidth, heightWithDecayCavityKinder) ' Kinder YesDecay bar
        xPosition += barWidth + spacing
        g.FillRectangle(Brushes.Blue, xPosition, height - 40 - heightWithDecayCavity7thGrade, barWidth, heightWithDecayCavity7thGrade) ' 7th Grade YesDecay bar
        xPosition += barWidth + spacing
        g.FillRectangle(Brushes.Pink, xPosition, height - 40 - heightWithDecayCavity12thGrade, barWidth, heightWithDecayCavity12thGrade) ' 12th Grade YesDecay bar

        xPosition += barWidth + spacing + groupSpacing

        g.FillRectangle(Brushes.Green, xPosition, height - 40 - heightNoDecayCavityKinder, barWidth, heightNoDecayCavityKinder) ' Kinder NoDecay bar
        xPosition += barWidth + spacing
        g.FillRectangle(Brushes.Blue, xPosition, height - 40 - heightNoDecayCavity7thGrade, barWidth, heightNoDecayCavity7thGrade) ' 7th Grade NoDecay bar
        xPosition += barWidth + spacing
        g.FillRectangle(Brushes.Pink, xPosition, height - 40 - heightNoDecayCavity12thGrade, barWidth, heightNoDecayCavity12thGrade) ' 12th Grade NoDecay bar

        xPosition += barWidth + spacing + groupSpacing

        g.FillRectangle(Brushes.Green, xPosition, height - 40 - heightWithFillingsCrownsBridgesKinder, barWidth, heightWithFillingsCrownsBridgesKinder) ' Kinder Yes bar
        xPosition += barWidth + spacing
        g.FillRectangle(Brushes.Blue, xPosition, height - 40 - heightWithFillingsCrownsBridges7thGrade, barWidth, heightWithFillingsCrownsBridges7thGrade) ' 7th Grade Yes bar
        xPosition += barWidth + spacing
        g.FillRectangle(Brushes.Pink, xPosition, height - 40 - heightWithFillingsCrownsBridges12thGrade, barWidth, heightWithFillingsCrownsBridges12thGrade) ' 12th Grade Yes bar

        xPosition += barWidth + spacing + groupSpacing

        g.FillRectangle(Brushes.Green, xPosition, height - 40 - heightNoFillingsCrownsBridgesKinder, barWidth, heightNoFillingsCrownsBridgesKinder) ' Kinder No bar
        xPosition += barWidth + spacing
        g.FillRectangle(Brushes.Blue, xPosition, height - 40 - heightNoFillingsCrownsBridges7thGrade, barWidth, heightNoFillingsCrownsBridges7thGrade) ' 7th Grade No bar
        xPosition += barWidth + spacing
        g.FillRectangle(Brushes.Pink, xPosition, height - 40 - heightNoFillingsCrownsBridges12thGrade, barWidth, heightNoFillingsCrownsBridges12thGrade) ' 12th Grade No bar

        xPosition += barWidth + spacing + groupSpacing

        g.FillRectangle(Brushes.Green, xPosition, height - 40 - heightWithChipsCracksKinder, barWidth, heightWithChipsCracksKinder)
        xPosition += barWidth + spacing
        g.FillRectangle(Brushes.Blue, xPosition, height - 40 - heightWithChipsCracks7thGrade, barWidth, heightWithChipsCracks7thGrade)
        xPosition += barWidth + spacing
        g.FillRectangle(Brushes.Pink, xPosition, height - 40 - heightWithChipsCracks12thGrade, barWidth, heightWithChipsCracks12thGrade)

        xPosition += barWidth + spacing + groupSpacing

        g.FillRectangle(Brushes.Green, xPosition, height - 40 - heightNoChipsCracksKinder, barWidth, heightNoChipsCracksKinder)
        xPosition += barWidth + spacing
        g.FillRectangle(Brushes.Blue, xPosition, height - 40 - heightNoChipsCracks7thGrade, barWidth, heightNoChipsCracks7thGrade)
        xPosition += barWidth + spacing
        g.FillRectangle(Brushes.Pink, xPosition, height - 40 - heightNoChipsCracks12thGrade, barWidth, heightNoChipsCracks12thGrade)

        xPosition += barWidth + spacing + groupSpacing

        g.FillRectangle(Brushes.Green, xPosition, height - 40 - heightYesUrgentsKinder, barWidth, heightYesUrgentsKinder)
        xPosition += barWidth + spacing
        g.FillRectangle(Brushes.Blue, xPosition, height - 40 - heightYesUrgents7thGrade, barWidth, heightYesUrgents7thGrade)
        xPosition += barWidth + spacing
        g.FillRectangle(Brushes.Pink, xPosition, height - 40 - heightYesUrgents12thGrade, barWidth, heightYesUrgents12thGrade)

        xPosition += barWidth + spacing + groupSpacing


    End Sub
    Private Sub DrawGradeBoxes(g As Graphics)
        Dim boxWidth As Integer = 13
        Dim boxHeight As Integer = 10
        Dim spaceBetweenBoxes As Integer = 10
        Dim labelOffset As Integer = -25

        Dim boldFont As New Font("Arial", 10, FontStyle.Bold)

        Dim offsetX As Integer = picturebox_Dental.Width - boxWidth - 300 ' Adjust as needed to leave space from the right

        Dim boxY As Integer = -40

        Dim blueBrush As New SolidBrush(Color.Blue)
        Dim pinkBrush As New SolidBrush(Color.Pink)
        Dim greenBrush As New SolidBrush(Color.Green) ' Green brush for Kinder

        ' Draw Kinder box (Green)
        Dim offsetX_Kinder As Integer = offsetX - 160 ' Adjust as needed
        g.DrawString("Kinder", boldFont, Brushes.Black, offsetX_Kinder - 13, boxY + 3 * (boxHeight + spaceBetweenBoxes) - 3) ' Label for Kinder

        ' Draw second set: 7th Grade
        Dim offsetX_7thGrade As Integer = offsetX - 75 ' Move the 7th Grade box further to the left
        g.DrawString("Highschool", boldFont, Brushes.Black, offsetX_7thGrade - 28, boxY + 3 * (boxHeight + spaceBetweenBoxes) - 3) ' Label for 7th Grade

        ' Draw third set: 12th Grade
        g.DrawString("Senior High", boldFont, Brushes.Black, offsetX - 13, boxY + 3 * (boxHeight + spaceBetweenBoxes) - 3) ' Label for 12th Grade

        blueBrush.Dispose()
        pinkBrush.Dispose()
        greenBrush.Dispose() ' Dispose of green brush
        boldFont.Dispose()
    End Sub

    ' The PanelDentalInformation_Paint method
    Private Sub PanelDentalInformation_Paint(sender As Object, e As PaintEventArgs) Handles PanelDentalInformation.Paint
        Dim g As Graphics = e.Graphics
        Dim font As New Font("Arial", 10, FontStyle.Bold)
        Dim fontt As New Font("Arial", 9, FontStyle.Bold)
        Dim detailFont As New Font("Arial", 9, FontStyle.Regular)
        Dim textPosition As New Point(10, 10)

        ' Draw header with selected year
        g.DrawString($"Dental Examination Summary for {ComboBoxDental.SelectedItem?.ToString()}", font, Brushes.Black, textPosition)
        textPosition.Y += 25  ' Increased spacing between header and content

        ' Display counts for Kindergarten
        g.DrawString($"Kinder: ", font, Brushes.Black, textPosition)
        textPosition.Y += 15  ' Increased vertical spacing
        g.DrawString($"Examinations: {ExaminationKinder}", detailFont, Brushes.Black, textPosition)
        g.DrawString($"With Decay: {WithDecayCavityKinder}", detailFont, Brushes.Black, New Point(textPosition.X + 100, textPosition.Y))
        g.DrawString($"No Decay: {NoDecayCavityKinder}", detailFont, Brushes.Black, New Point(textPosition.X + 200, textPosition.Y))
        g.DrawString($"With Fillings: {WithFillingsCrownsBridgesKinder}", detailFont, Brushes.Black, New Point(textPosition.X + 300, textPosition.Y))
        g.DrawString($"No Fillings: {NoFillingsCrownsBridgesKinder}", detailFont, Brushes.Black, New Point(textPosition.X + 400, textPosition.Y))
        g.DrawString($"With Cracks: {WithChipsCracksKinder}", detailFont, Brushes.Black, New Point(textPosition.X + 500, textPosition.Y))
        g.DrawString($"No Cracks: {NoChipsCracksKinder}", detailFont, Brushes.Black, New Point(textPosition.X + 600, textPosition.Y))
        textPosition.Y += 20  ' Increased vertical spacing

        ' Display counts for 7th Grade
        g.DrawString($"Highschool: ", font, Brushes.Black, textPosition)
        textPosition.Y += 15  ' Increased vertical spacing
        g.DrawString($"Examinations: {Examination7thGrade}", detailFont, Brushes.Black, textPosition)
        g.DrawString($"With Decay: {WithDecayCavity7thGrade}", detailFont, Brushes.Black, New Point(textPosition.X + 100, textPosition.Y))
        g.DrawString($"No Decay: {NoDecayCavity7thGrade}", detailFont, Brushes.Black, New Point(textPosition.X + 200, textPosition.Y))
        g.DrawString($"With Fillings: {WithFillingsCrownsBridges7thGrade}", detailFont, Brushes.Black, New Point(textPosition.X + 300, textPosition.Y))
        g.DrawString($"No Fillings: {NoFillingsCrownsBridges7thGrade}", detailFont, Brushes.Black, New Point(textPosition.X + 400, textPosition.Y))
        g.DrawString($"With Cracks: {WithChipsCracks7thGrade}", detailFont, Brushes.Black, New Point(textPosition.X + 500, textPosition.Y))
        g.DrawString($"No Cracks: {NoChipsCracks7thGrade}", detailFont, Brushes.Black, New Point(textPosition.X + 600, textPosition.Y))
        textPosition.Y += 20  ' Increased vertical spacing

        ' Display counts for 12th Grade
        g.DrawString($"Senior high: ", font, Brushes.Black, textPosition)
        textPosition.Y += 15  ' Increased vertical spacing
        g.DrawString($"Examinations: {Examination12thGrade}", detailFont, Brushes.Black, textPosition)
        g.DrawString($"With Decay: {WithDecayCavity12thGrade}", detailFont, Brushes.Black, New Point(textPosition.X + 100, textPosition.Y))
        g.DrawString($"No Decay: {NoDecayCavity12thGrade}", detailFont, Brushes.Black, New Point(textPosition.X + 200, textPosition.Y))
        g.DrawString($"With Fillings: {WithFillingsCrownsBridges12thGrade}", detailFont, Brushes.Black, New Point(textPosition.X + 300, textPosition.Y))
        g.DrawString($"No Fillings: {NoFillingsCrownsBridges12thGrade}", detailFont, Brushes.Black, New Point(textPosition.X + 400, textPosition.Y))
        g.DrawString($"With Cracks: {WithChipsCracks12thGrade}", detailFont, Brushes.Black, New Point(textPosition.X + 500, textPosition.Y))
        g.DrawString($"No Cracks: {NoChipsCracks12thGrade}", detailFont, Brushes.Black, New Point(textPosition.X + 600, textPosition.Y))
        textPosition.Y += 20  ' Increased vertical spacing

        ' Draw urgent cases
        g.DrawString($"Urgent Cases: ", font, Brushes.Black, textPosition)
        textPosition.Y += 15  ' Increased vertical spacing
        g.DrawString($"Kinder: {YesUrgentsKinder}", detailFont, Brushes.Black, textPosition)
        g.DrawString($"Highschool: {YesUrgents7thGrade}", detailFont, Brushes.Black, New Point(textPosition.X + 100, textPosition.Y))
        g.DrawString($"Seniorhigh: {YesUrgents12thGrade}", detailFont, Brushes.Black, New Point(textPosition.X + 200, textPosition.Y))

        ' Draw important dental notes on the right
        Dim notePosition As New Point(700, 10) ' Adjusted position for right-side alignment
        g.DrawString("Important Dental Notes:", font, Brushes.Black, notePosition)
        notePosition.Y += 15  ' Increased spacing here
        g.DrawString("1. Brush your teeth twice a day.", detailFont, Brushes.Black, notePosition)
        notePosition.Y += 15
        g.DrawString("2. Visit your dentist regularly.", detailFont, Brushes.Black, notePosition)
        notePosition.Y += 15
        g.DrawString("3. Limit sugary snacks and drinks.", detailFont, Brushes.Black, notePosition)
        notePosition.Y += 15
        g.DrawString("4. Use fluoride toothpaste.", detailFont, Brushes.Black, notePosition)
        notePosition.Y += 15
        g.DrawString("5. Floss daily for healthy gums.", detailFont, Brushes.Black, notePosition)
        notePosition.Y += 15

        ' Dental care summary
        Dim totalKinder As Integer = ExaminationKinder
        Dim total7thGrade As Integer = Examination7thGrade
        Dim total12thGrade As Integer = Examination12thGrade

        Dim totalPatients As Integer = totalKinder + total7thGrade + total12thGrade

        ' Use actual counts for patients who need consultation, medication, or improved brushing habits
        Dim requireConsultation As Integer = WithDecayCavityKinder + WithDecayCavity7thGrade + WithDecayCavity12thGrade
        Dim needMedication As Integer = WithFillingsCrownsBridgesKinder + WithFillingsCrownsBridges7thGrade + WithFillingsCrownsBridges12thGrade
        Dim needBrushingImprovement As Integer = WithChipsCracksKinder + WithChipsCracks7thGrade + WithChipsCracks12thGrade

        g.DrawString($"Majority of the patients ({totalPatients}) require dental care:", fontt, Brushes.Black, notePosition)
        notePosition.Y += 15
        g.DrawString($"- {requireConsultation} need to consult a dentist.", detailFont, Brushes.Black, notePosition)
        notePosition.Y += 15
        g.DrawString($"- {needMedication} need medication for dental issues.", detailFont, Brushes.Black, notePosition)
        notePosition.Y += 15
        g.DrawString($"- {needBrushingImprovement} need to improve brushing habits.", detailFont, Brushes.Black, notePosition)
        ' Clean up
        font.Dispose()
        detailFont.Dispose()
    End Sub



    Private Function GetUrgentCases(grade As String, selectedYear As String) As Integer
        Dim urgentCasesCount As Integer = 0
        Using conn As New MySqlConnection("server=localhost;userid=root;password=-gold123456789;database=XavierAcademy")
            conn.Open()

            Dim validGrades As List(Of String) = New List(Of String) From {"Kinder", "Highschool", "Senior High"}

            If validGrades.Contains(grade) Then
                Dim query As String = "SELECT COUNT(*) FROM dental WHERE Grade = @Grade AND YesUrgent = '✔' AND SchoolEntry = @SchoolEntry"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Grade", grade)
                    cmd.Parameters.AddWithValue("@SchoolEntry", selectedYear)
                    urgentCasesCount = Convert.ToInt32(cmd.ExecuteScalar())
                End Using
            Else
                MessageBox.Show("Invalid grade provided. Please enter 'Kinder', 'Highschool', or 'Senior High'.")
            End If
        End Using
        Return urgentCasesCount
    End Function


    Private Sub DrawGradeData(g As Graphics, grade As String, examinations As Integer, withDecay As Integer, noDecay As Integer, withFillings As Integer, noFillings As Integer, withCracks As Integer, noCracks As Integer, textPosition As Point, font As Font, detailFont As Font)
        g.DrawString($"{grade}: ", font, Brushes.Black, textPosition)
        textPosition.Y += 15
        g.DrawString($"Examinations: {examinations}", detailFont, Brushes.Black, textPosition)
        g.DrawString($"With Decay: {withDecay}", detailFont, Brushes.Black, New Point(textPosition.X + 150, textPosition.Y))
        g.DrawString($"No Decay: {noDecay}", detailFont, Brushes.Black, New Point(textPosition.X + 300, textPosition.Y))
        g.DrawString($"With Fillings: {withFillings}", detailFont, Brushes.Black, New Point(textPosition.X + 450, textPosition.Y))
        g.DrawString($"No Fillings: {noFillings}", detailFont, Brushes.Black, New Point(textPosition.X + 600, textPosition.Y))
        g.DrawString($"With Cracks: {withCracks}", detailFont, Brushes.Black, New Point(textPosition.X + 750, textPosition.Y))
        g.DrawString($"No Cracks: {noCracks}", detailFont, Brushes.Black, New Point(textPosition.X + 900, textPosition.Y))
        textPosition.Y += 15
    End Sub


    Private Sub picturebox_Dental_Resize(sender As Object, e As EventArgs) Handles picturebox_Dental.Resize
        picturebox_Dental.Invalidate() ' Redraw the PictureBox when resized
    End Sub


    Private Sub PrintDocument1_PrintPage(sender As Object, e As PrintPageEventArgs) Handles PrintDocument1.PrintPage
        Dim g = e.Graphics
        g.PageUnit = GraphicsUnit.Point

        ' Step 1: Save the original height of Panel11 and adjust the height to show full content
        Dim originalPanel11Height As Integer = Panel11.Height
        Panel11.AutoScroll = False
        Panel11.Height = Panel11.PreferredSize.Height

        ' Step 2: Capture the entire container (Panel11 and its contents including PictureBoxDental)
        Using panelBitmap As New Bitmap(Panel11.Width, Panel11.Height)
            Panel11.DrawToBitmap(panelBitmap, New Rectangle(0, 0, Panel11.Width, Panel11.Height))

            ' Step 3: Padding from edges
            Dim padding As Single = 5

            ' Full page size minus padding
            Dim maxWidth As Single = e.PageBounds.Width - padding * 2
            Dim maxHeight As Single = e.PageBounds.Height - padding * 2

            ' Step 4: Calculate scale to fit the content properly
            Dim scaleX As Single = maxWidth / panelBitmap.Width
            Dim scaleY As Single = maxHeight / panelBitmap.Height
            Dim finalScale As Single = Math.Min(scaleX, scaleY)

            ' Manually shrink it down more (adjust factor as needed: 0.9 = 90% or 1.0 for full size)
            finalScale *= 0.8F  ' Adjust the scale as needed to fit better

            ' Step 5: Apply scaled dimensions
            Dim finalWidth As Single = panelBitmap.Width * finalScale
            Dim finalHeight As Single = panelBitmap.Height * finalScale

            ' Step 6: Position content as close to the top and left of the page as possible
            Dim posX As Single = padding ' Align to the left of the page
            Dim posY As Single = padding ' Start drawing from the top of the page

            ' Step 7: Draw the resized image
            g.DrawImage(panelBitmap, posX, posY, finalWidth, finalHeight)

            ' Step 8: Optional: print date at bottom-left
            Dim printDate As String = "Printed on: " & Date.Now.ToString("yyyy-MM-dd HH:mm")
            Dim printFont As New Font("Arial", 8)
            g.DrawString(printDate, printFont, Brushes.Black, padding, e.PageBounds.Height - 40)
        End Using

        ' Step 9: Restore the original height of Panel11 after printing
        Panel11.Height = originalPanel11Height
    End Sub


    Private Sub btnPrint_Click_1(sender As Object, e As EventArgs) Handles btnPrint.Click
        ' Hide the print button temporarily
        btnPrint.Visible = False

        ' Allow the UI to refresh and hide the button before capturing
        Application.DoEvents()

        ' Set the PrintPreviewDialog to show the document
        PrintPreviewDialog1.Document = PrintDocument1

        ' Show the preview
        If PrintPreviewDialog1.ShowDialog = DialogResult.OK Then
            ' Proceed to print
            PrintDocument1.PrinterSettings = PrintDialog1.PrinterSettings
            PrintDocument1.Print()
        End If

        ' Show the print button again
        btnPrint.Visible = True
    End Sub

    Private Sub ComboBoxDental_SelectedIndexChanged_1(sender As Object, e As EventArgs) Handles ComboBoxDental.SelectedIndexChanged
        Dim selectedYear1 = ComboBoxDental.SelectedItem?.ToString

        If Not String.IsNullOrEmpty(selectedYear1) Then
            FetchDentalData(selectedYear1)
            picturebox_Dental.Invalidate() ' Redraw the PictureBox with new data
            PanelDentalInformation.Invalidate() ' Redraw the Panel with new data
        Else
            MessageBox.Show("Please select a valid school year.", "Invalid Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub LoadSchoolYears()
        ComboBoxDental.Items.Clear()

        Dim currentYear As Integer = DateTime.Now.Year
        Dim currentMonth As Integer = DateTime.Now.Month

        ' Determine actual school year based on month
        Dim schoolYearStart As Integer = If(currentMonth >= 6, currentYear, currentYear - 1)

        ' Fill from 2020 up to the next possible school year
        For y As Integer = 2020 To schoolYearStart + 1
            Dim schoolYear As String = $"{y}-{y + 1}"
            ComboBoxDental.Items.Add(schoolYear)
        Next

        ' Auto-select the correct school year
        Dim thisSchoolYear As String = $"{schoolYearStart}-{schoolYearStart + 1}"
        If ComboBoxDental.Items.Contains(thisSchoolYear) Then
            ComboBoxDental.SelectedItem = thisSchoolYear
        End If
    End Sub


    Private Sub AnalysisDental_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadSchoolYears()
    End Sub

    Private Sub picturebox_Dental_Click(sender As Object, e As EventArgs) Handles picturebox_Dental.Click

    End Sub
End Class