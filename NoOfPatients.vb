Imports MySql.Data.MySqlClient
Imports System.Drawing
Imports System.Drawing.Printing

Public Class NoOfPatients



    Private Sub TabControl1_DrawItem(sender As Object, e As DrawItemEventArgs) Handles TabControl1.DrawItem
        ' Get the selected tab index
        Dim selectedIndex As Integer = e.Index

        ' Define the color for the selected tab and the unselected tab
        Dim selectedColor As Brush = New SolidBrush(Color.FromArgb(1, 53, 111)) ' Background color for selected tab
        Dim unselectedColor As Brush = New SolidBrush(Color.White) ' Background color for unselected tab
        Dim selectedTextColor As Brush = New SolidBrush(Color.White) ' Text color for selected tab
        Dim unselectedTextColor As Brush = New SolidBrush(Color.Black) ' Text color for unselected tabZz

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

    Private Sub TabControl1_EnabledChanged(sender As Object, e As EventArgs) Handles TabControl1.EnabledChanged
        ' Ensure the DrawMode is set correctly when enabled
        TabControl1.DrawMode = TabDrawMode.OwnerDrawFixed
    End Sub



    Private Sub NoOfPatients_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If combo_schoolentry.SelectedItem IsNot Nothing Then
            Dim selectedYear = combo_schoolentry.SelectedItem.ToString()
            UpdatePatientCounts(selectedYear)
            UpdateConsultationCounts(selectedYear)
            UpdateDentalCounts(selectedYear)
            UpdateGettingTreatmentCounts(selectedYear)
            UpdateReferralCounts(selectedYear)
            UpdatePanelNote(selectedYear)


            UpdateEmployeePatientCounts(selectedYear)
            UpdateEmployeeConsultationCounts(selectedYear)
            UpdateEmployeeDentalCounts(selectedYear)
            UpdateEmployeeGettingTreatmentCounts(selectedYear)
            UpdateEmployeeReferralCounts(selectedYear)
            UpdateEmployeePanelNote(selectedYear)


        End If

        TabControl1.SelectedIndex = 0 ' This will select TabPage1
        TabControl1.DrawMode = TabDrawMode.OwnerDrawFixed
        TabControl1.Invalidate()
        LoadSchoolYears()

    End Sub

    Private Sub combo_schoolentry_SelectedIndexChanged(sender As Object, e As EventArgs) Handles combo_schoolentry.SelectedIndexChanged
        Dim selectedYear As String = combo_schoolentry.SelectedItem?.ToString()
        If Not String.IsNullOrEmpty(selectedYear) Then
            UpdatePatientCounts(selectedYear)
            UpdateConsultationCounts(selectedYear)
            UpdateDentalCounts(selectedYear)
            UpdateGettingTreatmentCounts(selectedYear)
            UpdateReferralCounts(selectedYear)
            UpdatePanelNote(selectedYear)

            UpdateEmployeePatientCounts(selectedYear)
            UpdateEmployeeConsultationCounts(selectedYear)
            UpdateEmployeeDentalCounts(selectedYear)
            UpdateEmployeeGettingTreatmentCounts(selectedYear)
            UpdateEmployeeReferralCounts(selectedYear)
            UpdateEmployeePanelNote(selectedYear)


        End If
    End Sub
    Private Sub LoadSchoolYears()
        Dim currentYear As Integer = Date.Now.Year
        Dim currentMonth As Integer = Date.Now.Month

        ' Determine school year based on month (start school year in June)
        Dim startYear As Integer = If(currentMonth < 6, currentYear - 1, currentYear)

        combo_schoolentry.Items.Clear()

        ' Add previous, current, and next few school years
        For i As Integer = -1 To 4
            Dim year1 As Integer = startYear + i
            Dim year2 As Integer = year1 + 1
            combo_schoolentry.Items.Add($"{year1}-{year2}")
        Next

        ' Auto-select the current school year
        combo_schoolentry.SelectedItem = $"{startYear}-{startYear + 1}"
    End Sub

    Private Sub UpdatePatientCounts(selectedYear As String)
        Try
            Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy;"
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim query As String =
                    "SELECT grade, COUNT(*) AS total_students " &
                    "FROM generalsurvey " &
                    "WHERE (schoolentry = @selectedYear OR schoolentry2 = @selectedYear OR " &
                    "schoolentry3 = @selectedYear OR schoolentry4 = @selectedYear OR schoolentry5 = @selectedYear) " &
                    "AND (grade IN ('K-1', 'K-2', 'J-7', 'J-8', 'J-9', 'J-10', 'S-11', 'S-12') " &
                    "OR grade2 IN ('K-1', 'K-2', 'J-7', 'J-8', 'J-9', 'J-10', 'S-11', 'S-12') " &
                    "OR grade3 IN ('K-1', 'K-2', 'J-7', 'J-8', 'J-9', 'J-10', 'S-11', 'S-12') " &
                    "OR grade4 IN ('K-1', 'K-2', 'J-7', 'J-8', 'J-9', 'J-10', 'S-11', 'S-12') " &
                    "OR grade5 IN ('K-1', 'K-2', 'J-7', 'J-8', 'J-9', 'J-10', 'S-11', 'S-12')) " &
                    "GROUP BY grade"

                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@selectedYear", selectedYear)

                    Dim reader As MySqlDataReader = command.ExecuteReader()
                    Dim gradeCounts As New Dictionary(Of String, Integer)
                    Dim totalStudents As Integer = 0

                    While reader.Read()
                        Dim grade As String = reader("grade").ToString()
                        Dim count As Integer = Convert.ToInt32(reader("total_students"))
                        gradeCounts(grade) = count
                        totalStudents += count
                    End While

                    reader.Close()

                    ' Populate the panel with the counts
                    PopulatePanel(gradeCounts, totalStudents)
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error fetching data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub PopulatePanel(gradeCounts As Dictionary(Of String, Integer), totalStudents As Integer)
        MaleFemaleTotal.Controls.Clear()

        Dim yPosition As Integer = 10
        Dim fontStyle As New Font("Arial", 9)

        For Each grade As String In New String() {"K-1", "K-2", "J-7", "J-8", "J-9", "J-10", "S-11", "S-12"}
            Dim count As Integer = gradeCounts.GetValueOrDefault(grade, 0)
            Dim gradeLabel As New Label() With {
                .Text = $"{grade}: {count}",
                .Location = New Point(10, yPosition),
                .Size = New Size(200, 20),
                .Font = fontStyle
            }
            MaleFemaleTotal.Controls.Add(gradeLabel)
            yPosition += 30
        Next

        Dim totalLabel As New Label() With {
            .Text = $"Total Students: {totalStudents}",
            .Location = New Point(10, yPosition),
            .Size = New Size(200, 20),
            .Font = fontStyle,
            .ForeColor = Color.Blue
        }
        MaleFemaleTotal.Controls.Add(totalLabel)
    End Sub
    Private Sub UpdateConsultationCounts(selectedYear As String)
        Try
            Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy;"
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                ' Query to count consultations for each case where StudentPatientID exists
                Dim query As String =
            "SELECT StudentPatientID, " &
            "COUNT(DISTINCT CASE WHEN AbdominalPain = '✔' THEN consultationID END) AS AbdominalPainCount, " &
            "COUNT(DISTINCT CASE WHEN Allergies = '✔' THEN consultationID END) AS AllergiesCount, " &
            "COUNT(DISTINCT CASE WHEN Colds = '✔' THEN consultationID END) AS ColdsCount, " &
            "COUNT(DISTINCT CASE WHEN Cough = '✔' THEN consultationID END) AS CoughCount, " &
            "COUNT(DISTINCT CASE WHEN DifficultyOfBreathing = '✔' THEN consultationID END) AS DifficultyOfBreathingCount, " &
            "COUNT(DISTINCT CASE WHEN Dysmenorrhea = '✔' THEN consultationID END) AS DysmenorrheaCount, " &
            "COUNT(DISTINCT CASE WHEN Fever = '✔' THEN consultationID END) AS FeverCount, " &
            "COUNT(DISTINCT CASE WHEN Headache = '✔' THEN consultationID END) AS HeadacheCount, " &
            "COUNT(DISTINCT CASE WHEN Toothache = '✔' THEN consultationID END) AS ToothacheCount, " &
            "COUNT(DISTINCT CASE WHEN Wounds = '✔' THEN consultationID END) AS WoundsCount " &
            "FROM consultation WHERE CasesYear = @selectedYear AND StudentPatientID IS NOT NULL " &
            "GROUP BY StudentPatientID"

                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@selectedYear", selectedYear)

                    Using reader As MySqlDataReader = command.ExecuteReader()
                        ' Initialize total counts with zero
                        Dim totalCounts As New Dictionary(Of String, Integer) From {
                        {"Abdominal Pain", 0},
                        {"Allergies", 0},
                        {"Colds", 0},
                        {"Cough", 0},
                        {"Difficulty of Breathing", 0},
                        {"Dysmenorrhea", 0},
                        {"Fever", 0},
                        {"Headache", 0},
                        {"Toothache", 0},
                        {"Wounds", 0}
                    }

                        ' Read database results
                        While reader.Read()
                            ' Add values from the database
                            totalCounts("Abdominal Pain") += Convert.ToInt32(reader("AbdominalPainCount"))
                            totalCounts("Allergies") += Convert.ToInt32(reader("AllergiesCount"))
                            totalCounts("Colds") += Convert.ToInt32(reader("ColdsCount"))
                            totalCounts("Cough") += Convert.ToInt32(reader("CoughCount"))
                            totalCounts("Difficulty of Breathing") += Convert.ToInt32(reader("DifficultyOfBreathingCount"))
                            totalCounts("Dysmenorrhea") += Convert.ToInt32(reader("DysmenorrheaCount"))
                            totalCounts("Fever") += Convert.ToInt32(reader("FeverCount"))
                            totalCounts("Headache") += Convert.ToInt32(reader("HeadacheCount"))
                            totalCounts("Toothache") += Convert.ToInt32(reader("ToothacheCount"))
                            totalCounts("Wounds") += Convert.ToInt32(reader("WoundsCount"))
                        End While

                        ' Display counts even if they are zero
                        DisplayTotalStudentConsultationCounts(totalCounts)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            ' Show error message if something goes wrong
            Dim errorLabel As New Label() With {
            .Text = "Error fetching consultation data: " & ex.Message,
            .Location = New Point(10, 10),
            .ForeColor = Color.Red,
            .Font = New Font("Arial", 9)
        }
            TotalConsultationMaleFemale.Controls.Clear()
            TotalConsultationMaleFemale.Controls.Add(errorLabel)
        End Try
    End Sub


    Private Sub DisplayTotalStudentConsultationCounts(totalCounts As Dictionary(Of String, Integer))
        ' Clear existing controls in the panel
        TotalConsultationMaleFemale.Controls.Clear()

        Dim yPosition As Integer = 10
        Dim fontStyle As New Font("Arial", 9)

        ' Loop through the total counts and display them
        For Each caseName As String In totalCounts.Keys
            Dim count As Integer = totalCounts(caseName)
            Dim caseLabel As New Label() With {
                .Text = $"{caseName}: {count}",
                .Location = New Point(10, yPosition),
                .Size = New Size(300, 20),
                .Font = fontStyle
            }
            TotalConsultationMaleFemale.Controls.Add(caseLabel)
            yPosition += 30
        Next

        ' Display total consultations across all cases
        Dim totalConsultations As Integer = totalCounts.Values.Sum()
        Dim totalLabel As New Label() With {
            .Text = $"Total Cases: {totalConsultations}",
            .Location = New Point(10, yPosition),
            .Size = New Size(300, 20),
            .Font = fontStyle,
            .ForeColor = Color.Blue
        }
        TotalConsultationMaleFemale.Controls.Add(totalLabel)
    End Sub








    Private Sub UpdateDentalCounts(selectedYear As String)
        Try
            Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy;"
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim query As String = "
                SELECT 
                    COUNT(DISTINCT CASE WHEN Examination = '✔' THEN DentalID END) AS ExaminationCount,
                    COUNT(DISTINCT CASE WHEN WithDecayCavity = '✔' THEN DentalID END) AS WithDecayCavityCount,
                    COUNT(DISTINCT CASE WHEN WithFillingsCrownsBridges = '✔' THEN DentalID END) AS WithFillingsCrownsBridgesCount,
                    COUNT(DISTINCT CASE WHEN WithChipsCracks = '✔' THEN DentalID END) AS WithChipsCracksCount,
                    COUNT(DISTINCT CASE WHEN YesUrgent = '✔' THEN DentalID END) AS YesUrgentCount    
                FROM dental
                WHERE SchoolEntry = @selectedYear AND StudentPatientID IS NOT NULL AND StudentPatientID <> ''"

                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@selectedYear", selectedYear)

                    Using reader As MySqlDataReader = command.ExecuteReader()
                        If reader.Read() Then
                            Dim examinationCount As Integer = Convert.ToInt32(reader("ExaminationCount"))
                            Dim dentalCounts As New Dictionary(Of String, Integer) From {
                            {"With Decay/Cavity", Convert.ToInt32(reader("WithDecayCavityCount"))},
                            {"With Fillings/Crowns/Bridges", Convert.ToInt32(reader("WithFillingsCrownsBridgesCount"))},
                            {"With Chips/Cracks", Convert.ToInt32(reader("WithChipsCracksCount"))},
                            {"Yes Urgent Cases", Convert.ToInt32(reader("YesUrgentCount"))}
                        }

                            DisplayDentalCounts(examinationCount, dentalCounts)
                        Else
                            MessageBox.Show("No dental data found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error fetching dental data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub DisplayDentalCounts(examinationCount As Integer, dentalCounts As Dictionary(Of String, Integer))
        TotalDental.Controls.Clear()

        Dim yPosition As Integer = 10
        Dim boldFont As New Font("Arial", 9, FontStyle.Regular)
        Dim regularFont As New Font("Arial", 9, FontStyle.Regular)

        ' Display Examination count at the top
        Dim examLabel As New Label() With {
        .Text = $"Examination: {examinationCount}",
        .Location = New Point(10, yPosition),
        .Size = New Size(300, 20),
        .Font = boldFont,
        .ForeColor = Color.Black
    }
        TotalDental.Controls.Add(examLabel)
        yPosition += 30

        ' Show other counts
        For Each dentalCase As String In dentalCounts.Keys
            Dim count As Integer = dentalCounts(dentalCase)
            Dim caseLabel As New Label() With {
            .Text = $"{dentalCase}: {count}",
            .Location = New Point(10, yPosition),
            .Size = New Size(300, 20),
            .Font = regularFont
        }
            TotalDental.Controls.Add(caseLabel)
            yPosition += 30
        Next

        Dim totalCases As Integer = dentalCounts.Values.Sum() ' Excludes Examination
        Dim totalLabel As New Label() With {
        .Text = $"Total Dental Cases: {totalCases}",
        .Location = New Point(10, yPosition),
        .Size = New Size(300, 20),
        .Font = regularFont,
        .ForeColor = Color.Blue
    }
        TotalDental.Controls.Add(totalLabel)
    End Sub



    Private Sub UpdateGettingTreatmentCounts(selectedYear As String)
        Try
            Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy;"
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim query As String = "
                SELECT Gender, COUNT(*) AS TreatmentCount
                FROM consultation
                JOIN studentsprofile ON consultation.StudentPatientID = studentsprofile.patientID
                WHERE CasesYear = @selectedYear
                GROUP BY Gender"

                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@selectedYear", selectedYear)

                    Using reader As MySqlDataReader = command.ExecuteReader()
                        Dim maleCount As Integer = 0
                        Dim femaleCount As Integer = 0

                        While reader.Read()
                            If reader("Gender").ToString().ToLower() = "male" Then
                                maleCount = Convert.ToInt32(reader("TreatmentCount"))
                            ElseIf reader("Gender").ToString().ToLower() = "female" Then
                                femaleCount = Convert.ToInt32(reader("TreatmentCount"))
                            End If
                        End While

                        DisplayGettingTreatmentCounts(maleCount, femaleCount)
                    End Using
                End Using
            End Using
        Catch ex As MySqlException
            MessageBox.Show("MySQL Error: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Error fetching treatment data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub DisplayGettingTreatmentCounts(maleCount As Integer, femaleCount As Integer)
        TotalGettingTreatment.Controls.Clear()

        Dim yPosition As Integer = 10
        Dim fontStyle As New Font("Arial", 9)

        Dim maleLabel As New Label() With {
            .Text = $"Male Students Getting Treatment: {maleCount}",
            .Location = New Point(10, yPosition),
            .Size = New Size(300, 20),
            .Font = fontStyle,
            .ForeColor = Color.Black
        }
        TotalGettingTreatment.Controls.Add(maleLabel)

        yPosition += 25

        Dim femaleLabel As New Label() With {
            .Text = $"Female Students Getting Treatment: {femaleCount}",
            .Location = New Point(10, yPosition),
            .Size = New Size(300, 20),
            .Font = fontStyle,
            .ForeColor = Color.Black
        }
        TotalGettingTreatment.Controls.Add(femaleLabel)
    End Sub





    Private Sub UpdateReferralCounts(selectedYear As String)
        Try
            Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy;"
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim query As String = "
                SELECT s.Gender, COUNT(*) AS ReferralCount
                FROM referral r
                INNER JOIN studentsprofile s ON r.StudentPatientID = s.patientID
                INNER JOIN Consultation c ON r.ConsultationID = c.consultationID
                WHERE c.CasesYear = @selectedYear
                GROUP BY s.Gender"

                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@selectedYear", selectedYear)

                    Using reader As MySqlDataReader = command.ExecuteReader()
                        Dim maleCount As Integer = 0
                        Dim femaleCount As Integer = 0

                        While reader.Read()
                            Dim gender As String = reader("Gender").ToString().Trim().ToLower()

                            If gender = "male" Then
                                maleCount = Convert.ToInt32(reader("ReferralCount"))
                            ElseIf gender = "female" Then
                                femaleCount = Convert.ToInt32(reader("ReferralCount"))
                            End If
                        End While

                        DisplayReferralCounts(maleCount, femaleCount)
                    End Using
                End Using
            End Using
        Catch ex As MySqlException
            MessageBox.Show("MySQL Error: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Error fetching referral data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub DisplayReferralCounts(maleCount As Integer, femaleCount As Integer)
        TotalofReferralMaleFemale.Controls.Clear()

        Dim yPosition As Integer = 10
        Dim fontStyle As New Font("Arial", 9)

        Dim maleLabel As New Label() With {
        .Text = $"Male Students Referred: {maleCount}",
        .Location = New Point(10, yPosition),
        .Size = New Size(300, 20),
        .Font = fontStyle,
        .ForeColor = Color.Black
    }
        TotalofReferralMaleFemale.Controls.Add(maleLabel)

        yPosition += 25

        Dim femaleLabel As New Label() With {
        .Text = $"Female Students Referred: {femaleCount}",
        .Location = New Point(10, yPosition),
        .Size = New Size(300, 20),
        .Font = fontStyle,
        .ForeColor = Color.Black
    }
        TotalofReferralMaleFemale.Controls.Add(femaleLabel)
    End Sub


    Private Sub UpdatePanelNote(selectedYear As String)
        Try
            Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy;"

            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim totalConsultations As Integer = 0
                Dim totalCases As Integer = 0
                Dim totalReferred As Integer = 0
                Dim totalTreated As Integer = 0

                ' Query to get total consultations
                Dim consultationsQuery As String = "
                SELECT COUNT(*) 
                FROM consultation 
                WHERE CasesYear = @selectedYear 
                  AND StudentPatientID IS NOT NULL"
                Using consultationsCommand As New MySqlCommand(consultationsQuery, connection)
                    consultationsCommand.Parameters.AddWithValue("@selectedYear", selectedYear)
                    Dim result = consultationsCommand.ExecuteScalar()
                    totalConsultations = If(IsDBNull(result), 0, Convert.ToInt32(result))
                End Using

                ' Query to get total dental cases
                Dim dentalCasesQuery As String = "
                SELECT COUNT(*) 
                FROM dental 
                WHERE SchoolEntry = @selectedYear 
                  AND StudentPatientID IS NOT NULL"
                Using dentalCasesCommand As New MySqlCommand(dentalCasesQuery, connection)
                    dentalCasesCommand.Parameters.AddWithValue("@selectedYear", selectedYear)
                    Dim result = dentalCasesCommand.ExecuteScalar()
                    totalCases = If(IsDBNull(result), 0, Convert.ToInt32(result))
                End Using

                ' Query to get total referrals
                Dim referralsQuery As String = "
                        SELECT COUNT(*) 
                        FROM referral r
                        INNER JOIN Consultation c ON r.ConsultationID = c.consultationID
                        WHERE c.CasesYear = @selectedYear
                        AND r.StudentPatientID IS NOT NULL" ' Use table alias r for StudentPatientID
                Using referralsCommand As New MySqlCommand(referralsQuery, connection)
                    referralsCommand.Parameters.AddWithValue("@selectedYear", selectedYear)
                    Dim result = referralsCommand.ExecuteScalar()
                    totalReferred = If(IsDBNull(result), 0, Convert.ToInt32(result))
                End Using

                ' Query to get total treated
                Dim treatedQuery As String = "
                        SELECT COUNT(*) 
                        FROM Consultation c
                        WHERE c.CasesYear = @selectedYear
                        AND c.StudentPatientID IS NOT NULL" ' Use table alias c for StudentPatientID
                Using treatedCommand As New MySqlCommand(treatedQuery, connection)
                    treatedCommand.Parameters.AddWithValue("@selectedYear", selectedYear)
                    Dim result = treatedCommand.ExecuteScalar()
                    totalTreated = If(IsDBNull(result), 0, Convert.ToInt32(result))
                End Using


                ' Add text to PanelNote
                Dim noteText As String = $"Number of Students" & vbCrLf &
                                     $"Year: {selectedYear}" & vbCrLf &
                                     $"Total Students: {GetTotalStudent(selectedYear).Count}" & vbCrLf &
                                     $"Total Cases: {totalConsultations}" & vbCrLf &
                                     $"Total Dental: {totalCases}" & vbCrLf &
                                     $"Total Referred: {totalReferred}" & vbCrLf &
                                     $"Total Treated: {totalTreated}" & vbCrLf & vbCrLf

                panelNoteforAll.Controls.Clear()

                Dim noteLabel As New Label() With {
                    .Text = noteText,
                    .Location = New Point(10, 10),
                    .Size = New Size(500, 400),
                    .ForeColor = Color.Blue,
                    .Font = New Font("Arial", 9),
                    .AutoSize = True
                }

                panelNoteforAll.Controls.Add(noteLabel)

            End Using
        Catch ex As Exception
            MessageBox.Show("Error generating report: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function GetTotalStudent(selectedYear As String) As Dictionary(Of String, Integer)
        Dim studentCounts As New Dictionary(Of String, Integer)()

        Try
            Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy;"

            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                ' Query to count unique students based on StudentPatientID and selectedYear
                Dim studentQuery As String = "
            SELECT DISTINCT StudentPatientID
            FROM generalsurvey
            WHERE (schoolentry = @selectedYear OR schoolentry2 = @selectedYear OR schoolentry3 = @selectedYear OR schoolentry4 = @selectedYear OR schoolentry5 = @selectedYear)
            AND StudentPatientID IS NOT NULL"

                Using studentCommand As New MySqlCommand(studentQuery, connection)
                    studentCommand.Parameters.AddWithValue("@selectedYear", selectedYear)

                    Using reader As MySqlDataReader = studentCommand.ExecuteReader()
                        While reader.Read()
                            Dim studentID As String = If(IsDBNull(reader("StudentPatientID")), "Unknown", reader("StudentPatientID").ToString())
                            studentCounts(studentID) = 1 ' We just need to count unique students
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error fetching total students: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Return studentCounts
    End Function














    Private Sub UpdateEmployeePatientCounts(selectedYear As String)
        Try
            Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy;"
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim query As String =
            "SELECT ep.position, COUNT(*) AS total_employee " &
            "FROM generalsurvey gs " &
            "INNER JOIN employeeprofile ep ON gs.EmployeePatientID = ep.patientID " &
            "WHERE (gs.schoolentry = @selectedYear OR gs.schoolentry2 = @selectedYear OR gs.schoolentry3 = @selectedYear OR gs.schoolentry4 = @selectedYear OR gs.schoolentry5 = @selectedYear) " &
            "AND ep.position IS NOT NULL " &
            "GROUP BY ep.position"

                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@selectedYear", selectedYear.Trim())

                    Dim reader As MySqlDataReader = command.ExecuteReader()
                    Dim PositionCounts As New Dictionary(Of String, Integer)
                    Dim totalEmployees As Integer = 0

                    While reader.Read()
                        Dim position As String = reader("position").ToString()
                        Dim count As Integer = Convert.ToInt32(reader("total_employee"))
                        PositionCounts(position) = count
                        totalEmployees += count
                    End While

                    reader.Close()

                    ' If no records were found, set totalEmployees to 0
                    If PositionCounts.Count = 0 Then
                        totalEmployees = 0
                    End If

                    PopulateEmployeePanel(PositionCounts, totalEmployees)
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error fetching employee data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub PopulateEmployeePanel(PositionCounts As Dictionary(Of String, Integer), totalEmployees As Integer)
        TotalEmployee.Controls.Clear()

        Dim yPosition As Integer = 10
        Dim fontStyle As New Font("Arial", 9)

        ' Loop through the PositionCounts dictionary and display each position count
        For Each position As String In PositionCounts.Keys
            Dim count As Integer = PositionCounts(position)
            Dim positionLabel As New Label() With {
            .Text = $"{position}: {count}",
            .Location = New Point(10, yPosition),
            .Size = New Size(200, 20),
            .Font = fontStyle
        }
            TotalEmployee.Controls.Add(positionLabel)
            yPosition += 30
        Next

        ' Add total employee label
        Dim totalLabel As New Label() With {
        .Text = $"Total Employees: {totalEmployees}",
        .Location = New Point(10, yPosition),
        .Size = New Size(200, 20),
        .Font = fontStyle,
        .ForeColor = Color.Blue
    }
        TotalEmployee.Controls.Add(totalLabel)
    End Sub


    Private Sub TotalEmployee_Paint(sender As Object, e As PaintEventArgs) Handles TotalEmployee.Paint
        ' Custom painting logic if needed
    End Sub



    Private Sub UpdateEmployeeConsultationCounts(selectedYear As String)
        Try
            Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy;"
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                ' Query to count consultations for each case where EmployeePatientID exists
                Dim query As String =
        "SELECT EmployeePatientID, " &
        "COUNT(DISTINCT CASE WHEN AbdominalPain = '✔' THEN consultationID END) AS AbdominalPainCount, " &
        "COUNT(DISTINCT CASE WHEN Allergies = '✔' THEN consultationID END) AS AllergiesCount, " &
        "COUNT(DISTINCT CASE WHEN Colds = '✔' THEN consultationID END) AS ColdsCount, " &
        "COUNT(DISTINCT CASE WHEN Cough = '✔' THEN consultationID END) AS CoughCount, " &
        "COUNT(DISTINCT CASE WHEN DifficultyOfBreathing = '✔' THEN consultationID END) AS DifficultyOfBreathingCount, " &
        "COUNT(DISTINCT CASE WHEN Dysmenorrhea = '✔' THEN consultationID END) AS DysmenorrheaCount, " &
        "COUNT(DISTINCT CASE WHEN Fever = '✔' THEN consultationID END) AS FeverCount, " &
        "COUNT(DISTINCT CASE WHEN Headache = '✔' THEN consultationID END) AS HeadacheCount, " &
        "COUNT(DISTINCT CASE WHEN Toothache = '✔' THEN consultationID END) AS ToothacheCount, " &
        "COUNT(DISTINCT CASE WHEN Wounds = '✔' THEN consultationID END) AS WoundsCount " &
        "FROM consultation WHERE CasesYear = @selectedYear AND EmployeePatientID IS NOT NULL " &
        "GROUP BY EmployeePatientID"

                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@selectedYear", selectedYear)

                    Using reader As MySqlDataReader = command.ExecuteReader()
                        ' Initialize all cases with 0 by default
                        Dim totalCounts As New Dictionary(Of String, Integer) From {
                        {"Abdominal Pain", 0},
                        {"Allergies", 0},
                        {"Colds", 0},
                        {"Cough", 0},
                        {"Difficulty of Breathing", 0},
                        {"Dysmenorrhea", 0},
                        {"Fever", 0},
                        {"Headache", 0},
                        {"Toothache", 0},
                        {"Wounds", 0}
                    }

                        ' If there are rows, update counts
                        While reader.Read()
                            Dim caseCounts As New Dictionary(Of String, Integer) From {
                            {"Abdominal Pain", Convert.ToInt32(reader("AbdominalPainCount"))},
                            {"Allergies", Convert.ToInt32(reader("AllergiesCount"))},
                            {"Colds", Convert.ToInt32(reader("ColdsCount"))},
                            {"Cough", Convert.ToInt32(reader("CoughCount"))},
                            {"Difficulty of Breathing", Convert.ToInt32(reader("DifficultyOfBreathingCount"))},
                            {"Dysmenorrhea", Convert.ToInt32(reader("DysmenorrheaCount"))},
                            {"Fever", Convert.ToInt32(reader("FeverCount"))},
                            {"Headache", Convert.ToInt32(reader("HeadacheCount"))},
                            {"Toothache", Convert.ToInt32(reader("ToothacheCount"))},
                            {"Wounds", Convert.ToInt32(reader("WoundsCount"))}
                        }

                            ' Accumulate the counts for all employees
                            For Each caseName As String In caseCounts.Keys
                                totalCounts(caseName) += caseCounts(caseName)
                            Next
                        End While

                        ' Display total counts across all employees (including zero counts)
                        DisplayTotalConsultationCounts(totalCounts)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            ' Display an error message in case of failure
            Dim errorLabel As New Label() With {
            .Text = "Error fetching consultation data: " & ex.Message,
            .Location = New Point(10, 5),
            .ForeColor = Color.Red,
            .Font = New Font("Arial", 9)
        }
            EmployeeCommonCases.Controls.Clear()
            EmployeeCommonCases.Controls.Add(errorLabel)
        End Try
    End Sub



    Private Sub DisplayTotalConsultationCounts(totalCounts As Dictionary(Of String, Integer))
        ' Clear existing controls in the panel
        EmployeeCommonCases.Controls.Clear()

        Dim yPosition As Integer = 10
        Dim fontStyle As New Font("Arial", 9)

        ' Loop through the total counts and display them
        For Each caseName As String In totalCounts.Keys
            Dim count As Integer = totalCounts(caseName)
            Dim caseLabel As New Label() With {
                .Text = $"{caseName}: {count}",
                .Location = New Point(10, yPosition),
                .Size = New Size(300, 20),
                .Font = fontStyle
            }
            EmployeeCommonCases.Controls.Add(caseLabel)
            yPosition += 30
        Next

        ' Display total consultations across all cases
        Dim totalConsultations As Integer = totalCounts.Values.Sum()
        Dim totalLabel As New Label() With {
            .Text = $"Total Cases: {totalConsultations}",
            .Location = New Point(10, yPosition),
            .Size = New Size(300, 20),
            .Font = fontStyle,
            .ForeColor = Color.Blue
        }
        EmployeeCommonCases.Controls.Add(totalLabel)
    End Sub

    Private Sub UpdateEmployeeDentalCounts(selectedYear As String)
        Try
            Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy;"
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                ' Query to count dental examination and conditions for employees
                Dim query As String = "
                SELECT 
                    COUNT(DISTINCT CASE WHEN Examination = '✔' AND EmployeePatientID IS NOT NULL THEN DentalID END) AS ExaminationCount,
                    COUNT(DISTINCT CASE WHEN WithDecayCavity = '✔' AND EmployeePatientID IS NOT NULL THEN DentalID END) AS WithDecayCavityCount,
                    COUNT(DISTINCT CASE WHEN WithFillingsCrownsBridges = '✔' AND EmployeePatientID IS NOT NULL THEN DentalID END) AS WithFillingsCrownsBridgesCount,
                    COUNT(DISTINCT CASE WHEN WithChipsCracks = '✔' AND EmployeePatientID IS NOT NULL THEN DentalID END) AS WithChipsCracksCount,
                    COUNT(DISTINCT CASE WHEN YesUrgent = '✔' AND EmployeePatientID IS NOT NULL THEN DentalID END) AS YesUrgentCount
                FROM dental
                WHERE SchoolEntry = @selectedYear"

                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@selectedYear", selectedYear)

                    Using reader As MySqlDataReader = command.ExecuteReader()
                        If reader.Read() Then
                            Dim examinationCount As Integer = Convert.ToInt32(reader("ExaminationCount"))

                            Dim dentalCounts As New Dictionary(Of String, Integer) From {
                            {"With Decay/Cavity", Convert.ToInt32(reader("WithDecayCavityCount"))},
                            {"With Fillings/Crowns/Bridges", Convert.ToInt32(reader("WithFillingsCrownsBridgesCount"))},
                            {"With Chips/Cracks", Convert.ToInt32(reader("WithChipsCracksCount"))},
                            {"Yes Urgent Cases", Convert.ToInt32(reader("YesUrgentCount"))}
                        }

                            ' Now include examination count as well
                            DisplayDentalCountsForAllEmployees(examinationCount, dentalCounts)
                        Else
                            MessageBox.Show("No dental data found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error fetching dental data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub DisplayDentalCountsForAllEmployees(examinationCount As Integer, dentalCounts As Dictionary(Of String, Integer))
        EmployeeDental.Controls.Clear()

        Dim yPosition As Integer = 10
        Dim boldFont As New Font("Arial", 9, FontStyle.Regular)
        Dim regularFont As New Font("Arial", 9, FontStyle.Regular)

        ' Display Examination count first in black and bold
        Dim examLabel As New Label() With {
        .Text = $"Examination: {examinationCount}",
        .Location = New Point(10, yPosition),
        .Size = New Size(300, 20),
        .Font = boldFont,
        .ForeColor = Color.Black
    }
        EmployeeDental.Controls.Add(examLabel)
        yPosition += 30

        ' Display the rest of the counts
        For Each dentalCase As String In dentalCounts.Keys
            Dim count As Integer = dentalCounts(dentalCase)
            Dim caseLabel As New Label() With {
            .Text = $"{dentalCase}: {count}",
            .Location = New Point(10, yPosition),
            .Size = New Size(300, 20),
            .Font = regularFont
        }
            EmployeeDental.Controls.Add(caseLabel)
            yPosition += 30
        Next

        ' Display total cases in blue
        Dim totalCases As Integer = dentalCounts.Values.Sum()
        Dim totalLabel As New Label() With {
        .Text = $"Total Dental Cases: {totalCases}",
        .Location = New Point(10, yPosition),
        .Size = New Size(300, 20),
        .Font = regularFont,
        .ForeColor = Color.Blue
    }
        EmployeeDental.Controls.Add(totalLabel)
    End Sub

    Private Sub UpdateEmployeeGettingTreatmentCounts(selectedYear As String)
        Try
            Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy;"
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim query As String = "
                SELECT eGender, COUNT(*) AS TreatmentCount
                FROM consultation
                JOIN employeeprofile ON consultation.EmployeePatientID = employeeprofile.patientID
                WHERE CasesYear = @selectedYear
                GROUP BY eGender"

                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@selectedYear", selectedYear)

                    Using reader As MySqlDataReader = command.ExecuteReader()
                        Dim maleCount As Integer = 0
                        Dim femaleCount As Integer = 0

                        While reader.Read()
                            If reader("eGender").ToString().ToLower() = "male" Then
                                maleCount = Convert.ToInt32(reader("TreatmentCount"))
                            ElseIf reader("eGender").ToString().ToLower() = "female" Then
                                femaleCount = Convert.ToInt32(reader("TreatmentCount"))
                            End If
                        End While

                        DisplayEmployeeGettingTreatmentCounts(maleCount, femaleCount)
                    End Using
                End Using
            End Using
        Catch ex As MySqlException
            MessageBox.Show("MySQL Error: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Error fetching treatment data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub DisplayEmployeeGettingTreatmentCounts(maleEmployeeCount As Integer, femaleEmployeeCount As Integer)
        EmployeeTreated.Controls.Clear()

        Dim yPosition As Integer = 10
        Dim fontStyle As New Font("Arial", 9)

        Dim maleLabel As New Label() With {
            .Text = $"Male Employee Getting Treatment: {maleEmployeeCount}",
            .Location = New Point(10, yPosition),
            .Size = New Size(300, 20),
            .Font = fontStyle,
            .ForeColor = Color.Black
        }
        EmployeeTreated.Controls.Add(maleLabel)

        yPosition += 25

        Dim femaleLabel As New Label() With {
            .Text = $"Female Employee Getting Treatment: {femaleEmployeeCount}",
            .Location = New Point(10, yPosition),
            .Size = New Size(300, 20),
            .Font = fontStyle,
            .ForeColor = Color.Black
        }
        EmployeeTreated.Controls.Add(femaleLabel)
    End Sub




    Private Sub UpdateEmployeeReferralCounts(selectedYear As String)
        Try
            Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy;"
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim query As String = "
                SELECT s.eGender, COUNT(*) AS ReferralCount
                FROM referral r
                INNER JOIN employeeprofile s ON r.EmployeePatientID = s.patientID
                INNER JOIN Consultation c ON r.ConsultationID = c.consultationID
                WHERE c.CasesYear = @selectedYear
                GROUP BY s.eGender"

                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@selectedYear", selectedYear)

                    Using reader As MySqlDataReader = command.ExecuteReader()
                        Dim maleCount As Integer = 0
                        Dim femaleCount As Integer = 0

                        While reader.Read()
                            Dim gender As String = reader("eGender").ToString().Trim().ToLower()

                            If gender = "male" Then
                                maleCount = Convert.ToInt32(reader("ReferralCount"))
                            ElseIf gender = "female" Then
                                femaleCount = Convert.ToInt32(reader("ReferralCount"))
                            End If
                        End While

                        DisplayEmployeeReferralCounts(maleCount, femaleCount)
                    End Using
                End Using
            End Using
        Catch ex As MySqlException
            MessageBox.Show("MySQL Error: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Error fetching referral data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub DisplayEmployeeReferralCounts(maleEmployeeCount As Integer, femaleEmployeeCount As Integer)
        EmployeeReferred.Controls.Clear()

        Dim yPosition As Integer = 10
        Dim fontStyle As New Font("Arial", 9)

        Dim maleLabel As New Label() With {
        .Text = $"Male Employee Referred: {maleEmployeeCount}",
        .Location = New Point(10, yPosition),
        .Size = New Size(300, 20),
        .Font = fontStyle,
        .ForeColor = Color.Black
    }
        EmployeeReferred.Controls.Add(maleLabel)

        yPosition += 25

        Dim femaleLabel As New Label() With {
        .Text = $"Female Employee Referred: {femaleEmployeeCount}",
        .Location = New Point(10, yPosition),
        .Size = New Size(300, 20),
        .Font = fontStyle,
        .ForeColor = Color.Black
    }
        EmployeeReferred.Controls.Add(femaleLabel)
    End Sub




    Private Sub UpdateEmployeePanelNote(selectedYear As String)
        Try
            Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy;"

            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim totalConsultations As Integer = 0
                Dim totalCases As Integer = 0
                Dim totalReferred As Integer = 0
                Dim totalTreated As Integer = 0

                ' Query to get total consultations
                Dim consultationsQuery As String = "
                SELECT COUNT(*) 
                FROM consultation 
                WHERE CasesYear = @selectedYear 
                  AND consultation.EmployeePatientID IS NOT NULL"
                Using consultationsCommand As New MySqlCommand(consultationsQuery, connection)
                    consultationsCommand.Parameters.AddWithValue("@selectedYear", selectedYear)
                    Dim result = consultationsCommand.ExecuteScalar()
                    totalConsultations = If(IsDBNull(result), 0, Convert.ToInt32(result))
                End Using

                ' Query to get total dental cases
                Dim dentalCasesQuery As String = "
                SELECT COUNT(*) 
                FROM dental 
                WHERE SchoolEntry = @selectedYear 
                  AND dental.EmployeePatientID IS NOT NULL"
                Using dentalCasesCommand As New MySqlCommand(dentalCasesQuery, connection)
                    dentalCasesCommand.Parameters.AddWithValue("@selectedYear", selectedYear)
                    Dim result = dentalCasesCommand.ExecuteScalar()
                    totalCases = If(IsDBNull(result), 0, Convert.ToInt32(result))
                End Using

                ' Query to get total referrals
                Dim referralsQuery As String = "
                SELECT COUNT(*) 
                FROM referral r
                INNER JOIN Consultation c ON r.ConsultationID = c.consultationID
                WHERE c.CasesYear = @selectedYear
                  AND c.EmployeePatientID IS NOT NULL"
                Using referralsCommand As New MySqlCommand(referralsQuery, connection)
                    referralsCommand.Parameters.AddWithValue("@selectedYear", selectedYear)
                    Dim result = referralsCommand.ExecuteScalar()
                    totalReferred = If(IsDBNull(result), 0, Convert.ToInt32(result))
                End Using

                ' Query to get total treated
                Dim treatedQuery As String = "
                SELECT COUNT(*) 
                FROM Consultation
                WHERE CasesYear = @selectedYear
                  AND Consultation.EmployeePatientID IS NOT NULL"
                Using treatedCommand As New MySqlCommand(treatedQuery, connection)
                    treatedCommand.Parameters.AddWithValue("@selectedYear", selectedYear)
                    Dim result = treatedCommand.ExecuteScalar()
                    totalTreated = If(IsDBNull(result), 0, Convert.ToInt32(result))
                End Using

                ' Add text to PanelNote
                Dim noteText As String = $"Number of Employee" & vbCrLf &
                                      $"Year: {selectedYear}" & vbCrLf &
                                      $"Total Employee: {GetTotalEmployee(selectedYear).Count}" & vbCrLf &
                                      $"Total Cases: {totalConsultations}" & vbCrLf &
                                      $"Total Dental: {totalCases}" & vbCrLf &
                                      $"Total Referred: {totalReferred}" & vbCrLf &
                                      $"Total Treated: {totalTreated}" & vbCrLf & vbCrLf

                EmployeeNoteforAll.Controls.Clear()
                Dim noteLabel As New Label() With {
                .Text = noteText,
                .Location = New Point(10, 10),
                .Size = New Size(500, 400),
                .Font = New Font("Arial", 9),
                .ForeColor = Color.Blue,
                .AutoSize = True
            }

                EmployeeNoteforAll.Controls.Add(noteLabel)
            End Using
        Catch ex As Exception
            MessageBox.Show("Error generating report: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Function GetTotalEmployee(selectedYear As String) As Dictionary(Of String, Integer)
        Dim employeeCounts As New Dictionary(Of String, Integer)()

        Try
            ' Connection string for the database
            Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy;"

            ' Open a new connection to the MySQL database
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                ' Query to get total employees and their EmployeePatientID
                Dim employeeQuery As String = "
            SELECT EmployeePatientID, COUNT(*) AS EmployeeCount
            FROM generalsurvey
            WHERE (schoolentry = @selectedYear OR schoolentry2 = @selectedYear OR schoolentry3 = @selectedYear OR schoolentry4 = @selectedYear OR schoolentry5 = @selectedYear)
            AND EmployeePatientID IS NOT NULL
            GROUP BY EmployeePatientID"

                Using employeeCommand As New MySqlCommand(employeeQuery, connection)
                    employeeCommand.Parameters.AddWithValue("@selectedYear", selectedYear)

                    Using reader As MySqlDataReader = employeeCommand.ExecuteReader()
                        While reader.Read()
                            Dim employeeID As String = If(IsDBNull(reader("EmployeePatientID")), "Unknown", reader("EmployeePatientID").ToString())
                            Dim count As Integer = If(IsDBNull(reader("EmployeeCount")), 0, Convert.ToInt32(reader("EmployeeCount")))
                            employeeCounts(employeeID) = count
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error fetching total employees: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Return employeeCounts
    End Function

    Private Sub PrintDocument1_PrintPage(sender As Object, e As PrintPageEventArgs) Handles PrintDocument1.PrintPage
        Dim g As Graphics = e.Graphics
        g.PageUnit = GraphicsUnit.Point

        ' Capture only the active tab page (not the entire TabControl1)
        If TabControl1.SelectedTab IsNot Nothing Then
            Dim tabBitmap As New Bitmap(TabControl1.SelectedTab.Width, TabControl1.SelectedTab.Height)
            TabControl1.SelectedTab.DrawToBitmap(tabBitmap, New Rectangle(0, 0, TabControl1.SelectedTab.Width, TabControl1.SelectedTab.Height))

            ' Print the captured tab content at position (10,10)
            g.DrawImage(tabBitmap, 10, 10)
        End If

        ' Print the date at the bottom
        g.DrawString("Printed on: " & DateTime.Now.ToString(), New Font("Arial", 10), Brushes.Black, 10, 550)
    End Sub


    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        ' Show print preview and proceed with printing
        PrintPreviewDialog1.Document = PrintDocument1
        If PrintPreviewDialog1.ShowDialog() = DialogResult.OK Then
            PrintDocument1.Print()
        End If
    End Sub


    Private Sub MaleFemaleTotal_Paint(sender As Object, e As PaintEventArgs) Handles MaleFemaleTotal.Paint

    End Sub

    Private Sub TotalConsultationMaleFemale_Paint(sender As Object, e As PaintEventArgs) Handles TotalConsultationMaleFemale.Paint

    End Sub

    Private Sub EmployeeCommonCases_Paint(sender As Object, e As PaintEventArgs) Handles EmployeeCommonCases.Paint

    End Sub

    Private Sub TotalofReferralMaleFemale_Paint(sender As Object, e As PaintEventArgs) Handles TotalofReferralMaleFemale.Paint

    End Sub

    Private Sub panelNoteforAll_Paint(sender As Object, e As PaintEventArgs) Handles panelNoteforAll.Paint

    End Sub

    Private Sub EmployeeNoteforAll_Paint(sender As Object, e As PaintEventArgs) Handles EmployeeNoteforAll.Paint

    End Sub

    Private Sub TotalDental_Paint(sender As Object, e As PaintEventArgs) Handles TotalDental.Paint

    End Sub

    Private Sub EmployeeDental_Paint(sender As Object, e As PaintEventArgs) Handles EmployeeDental.Paint

    End Sub

    Private Sub EmployeeReferred_Paint(sender As Object, e As PaintEventArgs) Handles EmployeeReferred.Paint

    End Sub

    Private Sub Label19_Click(sender As Object, e As EventArgs) Handles Label19.Click

    End Sub

    Private Sub TabPage2_Click(sender As Object, e As EventArgs) Handles TabPage2.Click

    End Sub

    Private Sub Label23_Click(sender As Object, e As EventArgs) Handles Label23.Click

    End Sub

    Private Sub PictureBox3_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label29_Click(sender As Object, e As EventArgs) Handles Label29.Click

    End Sub

    Private Sub Label31_Click(sender As Object, e As EventArgs) Handles Label31.Click

    End Sub

    Private Sub Label19_Click_1(sender As Object, e As EventArgs) Handles Label19.Click

    End Sub
End Class