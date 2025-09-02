Imports MySql.Data.MySqlClient

Public Class AnalysisNoOfPatients
    Dim totalStudents As Integer = 0
    Dim totalEmployees As Integer = 0



    'NO. OF PATIENTS

    Private maleCount As Integer = 0
    Private femaleCount As Integer = 0
    Private empMaleCount As Integer = 0
    Private empFemaleCount As Integer = 0
    Private totalCount As Integer = 0

    Private Sub UpdatePatientCounts(selectedYear As String)
        ' Initialize counts
        maleCount = 0
        femaleCount = 0
        empMaleCount = 0
        empFemaleCount = 0
        totalCount = 0

        Try
            Using conn As New MySqlConnection("server=localhost;userid=root;password=-gold123456789;database=XavierAcademy")
                conn.Open()

                ' Get StudentPatientIDs for the selected year from schoolentry, schoolentry2, schoolentry3, schoolentry4, and schoolentry5
                Dim cmdStudentIDs As New MySqlCommand("SELECT StudentPatientID FROM generalsurvey WHERE schoolentry = @Year OR schoolentry2 = @Year OR schoolentry3 = @Year OR schoolentry4 = @Year OR schoolentry5 = @Year", conn)
                cmdStudentIDs.Parameters.AddWithValue("@Year", selectedYear)

                Dim studentIDs As New List(Of String)()
                Using reader As MySqlDataReader = cmdStudentIDs.ExecuteReader()
                    While reader.Read()
                        If Not reader.IsDBNull(0) Then
                            studentIDs.Add(reader.GetString(0))
                        End If
                    End While
                End Using

                If studentIDs.Count > 0 Then
                    Dim studentIDsString As String = String.Join(",", studentIDs.Select(Function(id) "'" & id & "'"))
                    Dim cmdStudents As New MySqlCommand($"SELECT COUNT(*) FROM studentsprofile WHERE Gender = 'Male' AND patientID IN ({studentIDsString}) AND Gender IS NOT NULL", conn)
                    Dim result As Object = cmdStudents.ExecuteScalar()
                    maleCount = If(result IsNot DBNull.Value, Convert.ToInt32(result), 0)

                    cmdStudents.CommandText = $"SELECT COUNT(*) FROM studentsprofile WHERE Gender = 'Female' AND patientID IN ({studentIDsString}) AND Gender IS NOT NULL"
                    result = cmdStudents.ExecuteScalar()
                    femaleCount = If(result IsNot DBNull.Value, Convert.ToInt32(result), 0)
                End If

                totalCount = maleCount + femaleCount

                ' Get EmployeePatientIDs for the selected year from schoolentry, schoolentry2, schoolentry3, schoolentry4, and schoolentry5
                Dim cmdEmployeeIDs As New MySqlCommand("SELECT EmployeePatientID FROM generalsurvey WHERE schoolentry = @Year OR schoolentry2 = @Year OR schoolentry3 = @Year OR schoolentry4 = @Year OR schoolentry5 = @Year", conn)
                cmdEmployeeIDs.Parameters.AddWithValue("@Year", selectedYear)

                Dim employeeIDs As New List(Of String)()
                Using reader As MySqlDataReader = cmdEmployeeIDs.ExecuteReader()
                    While reader.Read()
                        If Not reader.IsDBNull(0) Then
                            employeeIDs.Add(reader.GetString(0))
                        End If
                    End While
                End Using

                If employeeIDs.Count > 0 Then
                    Dim employeeIDsString As String = String.Join(",", employeeIDs.Select(Function(id) "'" & id & "'"))
                    Dim cmdEmployees As New MySqlCommand($"SELECT COUNT(*) FROM employeeprofile WHERE eGender = 'Male' AND patientID IN ({employeeIDsString}) AND eGender IS NOT NULL", conn)
                    Dim result As Object = cmdEmployees.ExecuteScalar()
                    empMaleCount = If(result IsNot DBNull.Value, Convert.ToInt32(result), 0)

                    cmdEmployees.CommandText = $"SELECT COUNT(*) FROM employeeprofile WHERE eGender = 'Female' AND patientID IN ({employeeIDsString}) AND eGender IS NOT NULL"
                    result = cmdEmployees.ExecuteScalar()
                    empFemaleCount = If(result IsNot DBNull.Value, Convert.ToInt32(result), 0)
                End If
            End Using
        Catch ex As MySqlException
            MessageBox.Show("Database error: " & ex.Message)
            Return
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message)
            Return
        End Try

        ' Invalidate the PictureBox to trigger the Paint event
        PictureBox_PatientCount.Invalidate()
    End Sub




    Private Sub PictureBox_PatientCount_Paint(sender As Object, e As PaintEventArgs) Handles PictureBox_PatientCount.Paint
        Dim g As Graphics = e.Graphics

        ' Get the dimensions of the PictureBox
        Dim pbWidth As Integer = PictureBox_PatientCount.Width
        Dim pbHeight As Integer = PictureBox_PatientCount.Height

        ' Adjust proportions dynamically
        Dim pieDiameter As Integer = Math.Min(pbWidth, pbHeight) \ 3 ' Larger pie size
        Dim margin As Integer = pbWidth \ 10
        Dim labelHeight As Integer = pbHeight \ 15

        ' Define the positions for two pie charts (side by side)
        Dim pie1Rect As New Rectangle(margin, pbHeight \ 2 - pieDiameter \ 2, pieDiameter, pieDiameter) ' First pie chart (Students)
        Dim pie2Rect As New Rectangle(pbWidth - pieDiameter - margin, pbHeight \ 2 - pieDiameter \ 2, pieDiameter, pieDiameter) ' Second pie chart (Employees)

        ' Draw labels above the charts
        Dim font As New Font("Arial", Math.Max(pbWidth, pbHeight) \ 40, FontStyle.Bold)
        g.DrawString("Total Students:", font, Brushes.Black, margin, pie1Rect.Y - labelHeight)
        g.DrawString("Total Employees:", font, Brushes.Black, pie2Rect.X, pie2Rect.Y - labelHeight)

        ' Draw legend
        Dim legendFont As New Font("Arial", Math.Max(pbWidth, pbHeight) \ 50, FontStyle.Bold)
        Dim legendBoxSize As Integer = pbHeight \ 25
        Dim legendX As Integer = pbWidth \ 2 - margin
        Dim legendY As Integer = pie1Rect.Bottom + labelHeight

        g.FillRectangle(Brushes.Blue, legendX, legendY, legendBoxSize, legendBoxSize)
        g.DrawString("Male", legendFont, Brushes.Black, legendX + legendBoxSize + 5, legendY)

        g.FillRectangle(Brushes.Pink, legendX, legendY + legendBoxSize + 5, legendBoxSize, legendBoxSize)
        g.DrawString("Female", legendFont, Brushes.Black, legendX + legendBoxSize + 5, legendY + legendBoxSize + 5)

        ' Calculate angles and percentages for the pie charts
        Dim totalCount As Integer = maleCount + femaleCount
        Dim maleAngle As Single = If(totalCount > 0, CSng(maleCount) / totalCount * 360, 0)
        Dim femaleAngle As Single = If(totalCount > 0, CSng(femaleCount) / totalCount * 360, 0)
        Dim empTotalCount As Integer = empMaleCount + empFemaleCount
        Dim empMaleAngle As Single = If(empTotalCount > 0, CSng(empMaleCount) / empTotalCount * 360, 0)
        Dim empFemaleAngle As Single = If(empTotalCount > 0, CSng(empFemaleCount) / empTotalCount * 360, 0)

        ' Draw the first pie chart (students)
        g.FillPie(Brushes.Blue, pie1Rect, 0, maleAngle)
        g.FillPie(Brushes.Pink, pie1Rect, maleAngle, femaleAngle)

        ' Display percentages or counts on the first pie chart
        Dim studentFont As New Font("Arial", Math.Max(pbWidth, pbHeight) \ 60, FontStyle.Bold)
        g.DrawString($"{maleCount} ({maleAngle / 3.6:F1}%)", studentFont, Brushes.White, pie1Rect.X + pie1Rect.Width \ 2, pie1Rect.Y + pie1Rect.Height \ 3)
        g.DrawString($"{femaleCount} ({femaleAngle / 3.6:F1}%)", studentFont, Brushes.White, pie1Rect.X + pie1Rect.Width \ 2, pie1Rect.Y + 2 * pie1Rect.Height \ 3)

        ' Draw the second pie chart (employees)
        g.FillPie(Brushes.Blue, pie2Rect, 0, empMaleAngle)
        g.FillPie(Brushes.Pink, pie2Rect, empMaleAngle, empFemaleAngle)

        ' Display percentages or counts on the second pie chart
        g.DrawString($"{empMaleCount} ({empMaleAngle / 3.6:F1}%)", studentFont, Brushes.White, pie2Rect.X + pie2Rect.Width \ 2, pie2Rect.Y + pie2Rect.Height \ 3)
        g.DrawString($"{empFemaleCount} ({empFemaleAngle / 3.6:F1}%)", studentFont, Brushes.White, pie2Rect.X + pie2Rect.Width \ 2, pie2Rect.Y + 2 * pie2Rect.Height \ 3)

        ' Dispose fonts
        font.Dispose()
        legendFont.Dispose()
        studentFont.Dispose()
    End Sub






    Private Sub combo_schoolentry_SelectedIndexChanged(sender As Object, e As EventArgs) Handles combo_schoolentry.SelectedIndexChanged
        ' Ensure the selected year is fetched before any operations
        Dim selectedYear1 As String = combo_schoolentry.SelectedItem?.ToString()

        If Not String.IsNullOrEmpty(selectedYear1) Then
            ' Fetch and update data for the selected year
            PictureBox_PatientCount.Invalidate()
            UpdatePatientCounts(selectedYear1)

        Else
            MessageBox.Show("Please select a valid school year.", "Invalid Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub PictureBox_PatientCount_Click(sender As Object, e As EventArgs) Handles PictureBox_PatientCount.Click

    End Sub

    Private Sub Panel6_Paint(sender As Object, e As PaintEventArgs) Handles Panel6.Paint

    End Sub
End Class