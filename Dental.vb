Imports System.Drawing.Printing
Imports MySql.Data.MySqlClient

Public Class Dental
    Private connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"

    Private Sub comboBoxYear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles comboBoxYear.SelectedIndexChanged
        ' Get the selected year from the ComboBox
        Dim selectedYear As String = comboBoxYear.SelectedItem?.ToString()

        ' Default to "0" if no year is selected
        If String.IsNullOrEmpty(selectedYear) Then
            selectedYear = "0"
        End If

        ' Call the method to load dental data and display the details
        LoadDentalData(selectedYear)
        DisplayDentalDetails(selectedYear)
    End Sub
    Private Sub LoadSchoolYears_ComboBoxYear()
        Dim currentYear As Integer = Date.Now.Year
        Dim currentMonth As Integer = Date.Now.Month

        ' School year starts in June, so adjust if before June
        Dim startYear As Integer = If(currentMonth < 6, currentYear - 1, currentYear)

        comboBoxYear.Items.Clear()

        ' Add previous, current, and next 4 school years
        For i As Integer = -1 To 4
            Dim year1 As Integer = startYear + i
            Dim year2 As Integer = year1 + 1
            comboBoxYear.Items.Add($"{year1}-{year2}")
        Next

        ' Auto-select the current school year
        comboBoxYear.SelectedItem = $"{startYear}-{startYear + 1}"
    End Sub

    Private Sub LoadDentalData(selectedYear As String)
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "
    SELECT Grade, 
        SUM(CASE WHEN Examination = '✔' THEN 1 ELSE 0 END) AS ExaminationCount,
        SUM(CASE WHEN WithDecayCavity = '✔' THEN 1 ELSE 0 END) AS WithDecayCavityCount,
        SUM(CASE WHEN NoDecayCavity = '✔' THEN 1 ELSE 0 END) AS NoDecayCavityCount,
        SUM(CASE WHEN WithFillingsCrownsBridges = '✔' THEN 1 ELSE 0 END) AS WithFillingsCrownsBridgesCount,
        SUM(CASE WHEN NoFillingsCrownsBridges = '✔' THEN 1 ELSE 0 END) AS NoFillingsCrownsBridgesCount,
        SUM(CASE WHEN WithChipsCracks = '✔' THEN 1 ELSE 0 END) AS WithChipsCracksCount,
        SUM(CASE WHEN NoChipsCracks = '✔' THEN 1 ELSE 0 END) AS NoChipsCracksCount,
        SUM(CASE WHEN YesUrgent = '✔' THEN 1 ELSE 0 END) AS YesUrgentCount
    FROM dental 
    WHERE SchoolEntry = @SelectedYear
    GROUP BY Grade"

        Using connection As New MySqlConnection(connectionString)
            Dim command As New MySqlCommand(query, connection)
            command.Parameters.AddWithValue("@SelectedYear", selectedYear)

            Try
                connection.Open()
                Dim adapter As New MySqlDataAdapter(command)
                Dim dentalData As New DataTable()
                adapter.Fill(dentalData)

                ' If no data is retrieved, create an empty table structure with default columns and rows.
                If dentalData.Rows.Count = 0 Then
                    Dim defaultGrades As String() = {"Kinder", "Highschool", "Senior High"}
                    Dim columns As String() = {"ExaminationCount", "WithDecayCavityCount", "NoDecayCavityCount",
                                           "WithFillingsCrownsBridgesCount", "NoFillingsCrownsBridgesCount",
                                           "WithChipsCracksCount", "NoChipsCracksCount", "YesUrgentCount"}

                    For Each grade In defaultGrades
                        Dim row = dentalData.NewRow()
                        row("Grade") = grade
                        For Each column In columns
                            row(column) = 0
                        Next
                        dentalData.Rows.Add(row)
                    Next
                End If

                DisplayVerticalData(dentalData)
            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub DisplayVerticalData(dentalData As DataTable)
        ' Clear the panel
        PanelDental.Controls.Clear()

        ' Add headers with reduced spacing
        Dim headers() As String = {"Category", "Kinder", "Highschool", "Senior High", "Total"}
        Dim headerLabels As New List(Of Label)
        Dim headerX As Integer = 10 ' Start position for the first header
        Dim headerSpacing As Integer = 170 ' Reduced spacing between headers

        For i As Integer = 0 To headers.Length - 1
            Dim headerLabel As New Label With {
            .Text = headers(i),
            .Font = New Font("Arial", 10, FontStyle.Bold),
            .Location = New Point(headerX, 10),
            .AutoSize = True
        }
            PanelDental.Controls.Add(headerLabel)
            headerLabels.Add(headerLabel)
            headerX += headerSpacing
        Next

        ' Add categories vertically with counts
        Dim categories As String() = {
        "Examination", "With Decay/Cavity", "No Decay/Cavity",
        "With Fillings/Crowns/Bridges", "No Fillings/Crowns/Bridges",
        "With Chips/Cracks", "No Chips/Cracks", "Yes Urgent"
    }

        Dim y As Integer = 40 ' Start position for categories
        Dim categorySpacing As Integer = 25 ' Reduced vertical spacing between rows

        For Each category As String In categories
            ' Add category label
            Dim categoryLabel As New Label With {
            .Text = category,
            .Location = New Point(10, y),
            .AutoSize = True
        }
            PanelDental.Controls.Add(categoryLabel)

            ' Add counts for each grade with reduced horizontal spacing
            Dim x As Integer = 190 ' Start position for the first grade's count (aligned with "Kinder")
            Dim total As Integer = 0 ' Initialize total for this category

            For Each grade As String In {"Kinder", "Highschool", "Senior High"}
                Dim count As Integer = Convert.ToInt32(GetCategoryCount(dentalData, category, grade))
                total += count ' Add to total

                Dim countLabel As New Label With {
                .Text = count.ToString(),
                .Location = New Point(x, y),
                .AutoSize = True
            }
                PanelDental.Controls.Add(countLabel)
                x += headerSpacing ' Increment position with spacing
            Next

            ' Add total label next to the "Senior High" column
            Dim totalLabel As New Label With {
            .Text = total.ToString(),
            .Location = New Point(x, y),
            .AutoSize = True,
            .Font = New Font("Arial", 10, FontStyle.Bold)
        }
            PanelDental.Controls.Add(totalLabel)

            y += categorySpacing ' Increment vertical position
        Next
    End Sub

    Private Function GetCategoryCount(dentalData As DataTable, category As String, grade As String) As String
        Dim columnName As String = category.Replace(" ", "").Replace("/", "") & "Count" ' Match column name

        If dentalData IsNot Nothing AndAlso dentalData.Rows.Count > 0 Then
            ' Use LINQ to find the row matching the grade
            Dim row = dentalData.AsEnumerable().FirstOrDefault(Function(r) r.Field(Of String)("Grade") IsNot Nothing AndAlso r.Field(Of String)("Grade").Contains(grade))

            If row IsNot Nothing AndAlso dentalData.Columns.Contains(columnName) Then
                ' Safely retrieve the value and convert it to a string
                Dim value As Object = row(columnName)
                If value IsNot DBNull.Value Then
                    Return value.ToString()
                End If
            End If
        End If
        ' Return 0 if no data is available
        Return "0"
    End Function

    Private Sub DisplayDentalDetails(selectedYear As String)
        ' Clear the panel to add new details
        PanelDetails.Controls.Clear()

        ' Add Title to PanelDetails
        Dim titleLabel As New Label With {
        .Text = "Dental Information and Recommendations for " & selectedYear,
        .Font = New Font("Arial", 10, FontStyle.Bold),
        .Location = New Point(10, 10),
        .AutoSize = True
    }
        PanelDetails.Controls.Add(titleLabel)

        ' Add Information on Dental Examination
        Dim infoExamination As New Label With {
         .Text = "• Dental check-ups help catch and prevent cavities, gum disease, and other mouth problems early.",
        .Font = New Font("Arial", 9),
        .Location = New Point(10, 30),
        .AutoSize = True,
        .TextAlign = ContentAlignment.TopLeft
    }
        PanelDetails.Controls.Add(infoExamination)

        ' Add Suggestion on Decay and Cavities
        Dim infoDecay As New Label With {
.Text = "• Early cavities can be fixed with fillings, stopping infection and pain from getting worse.",
        .Font = New Font("Arial", 9),
        .Location = New Point(10, 50),
        .AutoSize = True,
        .TextAlign = ContentAlignment.TopLeft
    }
        PanelDetails.Controls.Add(infoDecay)

        ' Add Suggestion for Urgent Cases
        Dim infoUrgent As New Label With {
.Text = "• Treat urgent dental issues right away. See a dentist if you have pain, swelling, or bleeding.",
        .Font = New Font("Arial", 9),
        .Location = New Point(10, 70),
        .AutoSize = True,
        .TextAlign = ContentAlignment.TopLeft
    }
        PanelDetails.Controls.Add(infoUrgent)

        ' Add Information on Oral Hygiene
        Dim infoHygiene As New Label With {
        .Text = "• Brushing and flossing daily is essential to prevent cavities and gum disease. Teach children good dental care early.",
        .Font = New Font("Arial", 9),
        .Location = New Point(10, 90),
        .AutoSize = True,
        .TextAlign = ContentAlignment.TopLeft
    }
        PanelDetails.Controls.Add(infoHygiene)

        ' Add Suggestions for Preventive Care
        Dim infoPreventive As New Label With {
        .Text = "• Preventive care, such as fluoride treatments and dental sealants, can help reduce the risk of cavities in children and teenagers.",
        .Font = New Font("Arial", 9),
        .Location = New Point(10, 110),
        .AutoSize = True,
        .TextAlign = ContentAlignment.TopLeft
    }
        PanelDetails.Controls.Add(infoPreventive)

        ' Add Year-Specific Notes
        Dim yearSpecificInfo As New Label With {
.Text = "• In " & selectedYear & ", prioritize routine dental care. Early check-ups help students avoid serious dental problems.",
        .Font = New Font("Arial", 9),
        .Location = New Point(10, 130),
        .AutoSize = True,
        .TextAlign = ContentAlignment.TopLeft
    }
        PanelDetails.Controls.Add(yearSpecificInfo)

        ' Add Additional Information about the Importance of Dental Care
        Dim importanceDentalCare As New Label With {
        .Text = "• Dental care affects overall health, as poor oral health can lead to heart disease, diabetes, and other conditions.",
        .Font = New Font("Arial", 9),
        .Location = New Point(10, 150),
        .AutoSize = True,
        .TextAlign = ContentAlignment.TopLeft
    }
        PanelDetails.Controls.Add(importanceDentalCare)

        ' Optional: You can add more information based on your needs.
        ' Add footer with the importance of regular check-ups
        Dim footerText As New Label With {
        .Text = "• Don't forget to schedule regular dental visits! Regular check-ups ensure a healthy smile and prevent major dental issues.",
        .Font = New Font("Arial", 9, FontStyle.Italic),
        .Location = New Point(10, 170),
        .AutoSize = True,
        .TextAlign = ContentAlignment.TopLeft
    }
        PanelDetails.Controls.Add(footerText)
    End Sub



    Private Sub PrintDocument1_PrintPage(sender As Object, e As PrintPageEventArgs) Handles PrintDocument1.PrintPage
        Dim g As Graphics = e.Graphics
        g.PageUnit = GraphicsUnit.Point

        ' Set a 3-point margin
        Dim margin As Integer = 3

        ' Print the panel content (capture it as an image)
        Dim panelBitmap As New Bitmap(pictureBoxDental.Width, pictureBoxDental.Height)
        pictureBoxDental.DrawToBitmap(panelBitmap, New Rectangle(0, 0, pictureBoxDental.Width, pictureBoxDental.Height))

        ' Draw the panel image onto the print page with margin
        g.DrawImage(panelBitmap, margin, margin)

        ' Draw the printed date at the bottom with margin
        g.DrawString("Printed on: " & DateTime.Now.ToString(),
                 New Font("Arial", 10),
                 Brushes.Black,
                 margin,
                 e.PageBounds.Height - margin - 20) ' 20 is approx. height of the font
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

    Private Sub PanelDental_Paint(sender As Object, e As PaintEventArgs) Handles PanelDental.Paint

    End Sub

    Private Sub Dental_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadSchoolYears_ComboBoxYear()
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs)

    End Sub
End Class
