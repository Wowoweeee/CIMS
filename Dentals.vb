Imports MySql.Data.MySqlClient

Public Class Dentals
    Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
    Private conn As New MySqlConnection(connectionString)


    Public Property PatientID As String
        Get
            Return txtpatientID.Text
        End Get
        Set(value As String)
            txtpatientID.Text = value
        End Set
    End Property


    Private _dentalssParentForm As Object ' Can hold either Formpatientss or FormCicPatient

    ' Property to handle both Formpatientss and FormCicPatient
    Public Property DentalssParentForm As Object
        Get
            Return _dentalssParentForm
        End Get
        Set(value As Object)
            ' Validate the type during assignment
            If TypeOf value Is Formpatientss Then
                _dentalssParentForm = CType(value, Formpatientss)
            ElseIf TypeOf value Is FormCicPatient Then
                _dentalssParentForm = CType(value, FormCicPatient)
            Else
                ' Handle invalid types
                Throw New InvalidCastException("Dentalss parent form must be of type Formpatientss or FormCicPatient.")
            End If
        End Set
    End Property



















    Private Sub LoadDentalData()
        Using Mysqlconn As New MySqlConnection(connectionString)
            Try
                Mysqlconn.Open()
                Dim query As String = "SELECT * FROM Dental WHERE StudentPatientID = @PatientID OR EmployeePatientID = @PatientID ORDER BY DentalID DESC LIMIT 1"
                Using cmd As New MySqlCommand(query, Mysqlconn)
                    cmd.Parameters.AddWithValue("@PatientID", txtpatientID.Text.Trim())
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            UpdateDentalDetails(reader)
                        End If
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Error loading dental data: " & ex.Message)
            End Try
        End Using
    End Sub



    ' Helper function to handle DBNull values
    Private Function SafeGetString(value As Object) As String
        If IsDBNull(value) Then
            Return String.Empty ' Return empty string for DBNull
        Else
            Return value.ToString()
        End If
    End Function

    Private Function IsValidEmployeeID(employeeID As String) As Boolean
        Using conn As New MySqlConnection(connectionString)
            conn.Open()
            Dim query As String = "SELECT COUNT(*) FROM employeeprofile WHERE patientID = @patientID"
            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@patientID", employeeID)
            Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
            Return count > 0
        End Using
    End Function

    Private Function IsValidStudentID(studentID As String) As Boolean
        Using conn As New MySqlConnection(connectionString)
            conn.Open()
            Dim query As String = "SELECT COUNT(*) FROM studentsprofile WHERE patientID = @patientID"
            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@patientID", studentID)
            Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
            Return count > 0
        End Using
    End Function

    Private Sub btn_SaveDental_Click(sender As Object, e As EventArgs) Handles btn_SaveDental.Click
        Try
            ' Retrieve and validate Patient ID input
            If String.IsNullOrWhiteSpace(txtpatientID.Text) Then
                MessageBox.Show("Please enter a Patient ID.")
                Return
            End If

            ' Initialize variables for EmployeePatientID and StudentPatientID
            Dim employeePatientID As String = Nothing
            Dim studentPatientID As String = Nothing

            ' Check if the Patient ID is valid as either an Employee ID or Student ID
            If IsValidEmployeeID(txtpatientID.Text) Then
                employeePatientID = txtpatientID.Text
            ElseIf IsValidStudentID(txtpatientID.Text) Then
                studentPatientID = txtpatientID.Text
            Else
                MessageBox.Show("Invalid Patient ID. Please enter a valid Employee or Student ID.")
                Return
            End If

            ' Check for existing dental record
            If RecordExists(studentPatientID, employeePatientID) Then
                MessageBox.Show("A dental record for this Patient ID already exists. Please update the existing record instead.")
                Return
            End If

            ' Confirmation before saving
            If MessageBox.Show("Are you sure you want to save this dental examination?", "Confirm Save", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                Using conn As New MySqlConnection(connectionString)
                    conn.Open()
                    Dim query As String = "INSERT INTO dental (StudentPatientID, EmployeePatientID, Date, SchoolEntry, Grade, Examination, WithDecayCavity, NoDecayCavity, WithFillingsCrownsBridges, NoFillingsCrownsBridges, WithChipsCracks, NoChipsCracks, YesUrgent, Remarks, ExaminedBy) " &
                                       "VALUES (@StudentPatientID, @EmployeePatientID, @Date, @SchoolEntry, @Grade, @Examination, @WithDecayCavity, @NoDecayCavity, @WithFillingsCrownsBridges, @NoFillingsCrownsBridges, @WithChipsCracks, @NoChipsCracks, @YesUrgent, @Remarks, @ExaminedBy)"
                    Dim cmd As New MySqlCommand(query, conn)

                    cmd.Parameters.AddWithValue("@Date", DateTime.Now.Date)
                    cmd.Parameters.AddWithValue("@StudentPatientID", If(studentPatientID, DBNull.Value))
                    cmd.Parameters.AddWithValue("@EmployeePatientID", If(employeePatientID, DBNull.Value))
                    cmd.Parameters.AddWithValue("@SchoolEntry", combo_Entry.Text)
                    cmd.Parameters.AddWithValue("@Grade", combo_Grade.Text)
                    cmd.Parameters.AddWithValue("@Examination", If(status_Examination.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@WithDecayCavity", If(status_WithDecayCavity.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@NoDecayCavity", If(status_NoDecayCavity.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@WithFillingsCrownsBridges", If(status_WithFillingsCrownsBridges.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@NoFillingsCrownsBridges", If(status_NoFillingsCrownsBridges.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@WithChipsCracks", If(status_WithChipsCracks.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@NoChipsCracks", If(status_NoChipsCracks.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@YesUrgent", If(status_YesUrgent.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@Remarks", txt_Remarks.Text)
                    cmd.Parameters.AddWithValue("@ExaminedBy", txt_ExamineBy.Text)

                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Dental examination saved successfully!")
                End Using
            End If
        Catch ex As Exception
            MessageBox.Show("Error saving dental: " & ex.Message)
        End Try
    End Sub

    Private Function RecordExists(studentPatientID As String, employeePatientID As String) As Boolean
        Using conn As New MySqlConnection(connectionString)
            conn.Open()
            Dim query As String = "SELECT COUNT(*) FROM dental WHERE StudentPatientID = @StudentPatientID OR EmployeePatientID = @EmployeePatientID"
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@StudentPatientID", If(studentPatientID, DBNull.Value))
                cmd.Parameters.AddWithValue("@EmployeePatientID", If(employeePatientID, DBNull.Value))
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                Return count > 0
            End Using
        End Using
    End Function

    Private Sub btn_UpdateDental_Click(sender As Object, e As EventArgs) Handles btn_UpdateDental.Click
        Try
            If String.IsNullOrWhiteSpace(txt_DentalID.Text) Then
                MessageBox.Show("Please select a dental examination to update.")
                Return
            End If

            ' Validate Patient ID for either Employee or Student
            Dim employeePatientID As String = Nothing
            Dim studentPatientID As String = Nothing

            If IsValidEmployeeID(txtpatientID.Text) Then
                employeePatientID = txtpatientID.Text
            ElseIf IsValidStudentID(txtpatientID.Text) Then
                studentPatientID = txtpatientID.Text
            Else
                MessageBox.Show("Invalid Patient ID. Please provide a valid Employee or Student ID.")
                Return
            End If

            ' Confirmation before updating
            If MessageBox.Show("Are you sure you want to update this dental examination?", "Confirm Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                Using conn As New MySqlConnection(connectionString)
                    conn.Open()
                    Dim query As String = "UPDATE dental SET StudentPatientID = @StudentPatientID, EmployeePatientID = @EmployeePatientID, SchoolEntry = @SchoolEntry, Date = @Date, Grade = @Grade, Examination = @Examination, WithDecayCavity = @WithDecayCavity, NoDecayCavity = @NoDecayCavity, WithFillingsCrownsBridges = @WithFillingsCrownsBridges, NoFillingsCrownsBridges = @NoFillingsCrownsBridges, WithChipsCracks = @WithChipsCracks, NoChipsCracks = @NoChipsCracks, YesUrgent = @YesUrgent, Remarks = @Remarks, ExaminedBy = @ExaminedBy " &
                                       "WHERE DentalID = @DentalID"
                    Dim cmd As New MySqlCommand(query, conn)

                    cmd.Parameters.AddWithValue("@Date", DateTime.Now.Date)
                    cmd.Parameters.AddWithValue("@DentalID", txt_DentalID.Text)
                    cmd.Parameters.AddWithValue("@StudentPatientID", If(studentPatientID, DBNull.Value))
                    cmd.Parameters.AddWithValue("@EmployeePatientID", If(employeePatientID, DBNull.Value))
                    cmd.Parameters.AddWithValue("@SchoolEntry", combo_Entry.Text)
                    cmd.Parameters.AddWithValue("@Grade", combo_Grade.Text)
                    cmd.Parameters.AddWithValue("@Examination", If(status_Examination.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@WithDecayCavity", If(status_WithDecayCavity.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@NoDecayCavity", If(status_NoDecayCavity.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@WithFillingsCrownsBridges", If(status_WithFillingsCrownsBridges.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@NoFillingsCrownsBridges", If(status_NoFillingsCrownsBridges.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@WithChipsCracks", If(status_WithChipsCracks.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@NoChipsCracks", If(status_NoChipsCracks.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@YesUrgent", If(status_YesUrgent.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@Remarks", txt_Remarks.Text)
                    cmd.Parameters.AddWithValue("@ExaminedBy", txt_ExamineBy.Text)

                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Dental examination updated successfully!")
                End Using
            End If
        Catch ex As Exception
            MessageBox.Show("Error updating dental examination: " & ex.Message)
        End Try
    End Sub

    Private Sub btn_DeleteDental_Click(sender As Object, e As EventArgs) Handles btn_DeleteDental.Click
        Try
            If String.IsNullOrWhiteSpace(txt_DentalID.Text) Then
                MessageBox.Show("Please select a dental examination to delete.")
                Return
            End If

            ' Confirmation before deleting
            If MessageBox.Show("Are you sure you want to delete this dental examination?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                conn.Open()
                Dim query As String = "DELETE FROM dental WHERE DentalID = @DentalID"
                Dim cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@DentalID", txt_DentalID.Text)

                cmd.ExecuteNonQuery()
                MessageBox.Show("Dental examination deleted successfully!")
                DentalssParentForm.ReloadData()
            End If
        Catch ex As Exception
            MessageBox.Show("Error deleting dental examination: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub


    Private Sub btn_ClearDental_Click(sender As Object, e As EventArgs) Handles btn_ClearDental.Click
        ' Clear all fields in the dental form
        txt_DentalID.Clear()
        combo_Entry.SelectedIndex = -1
        combo_Grade.SelectedIndex = -1
        status_Examination.Checked = False
        txt_Remarks.Clear()
        status_WithDecayCavity.Checked = False
        status_NoDecayCavity.Checked = False
        status_WithFillingsCrownsBridges.Checked = False
        status_NoFillingsCrownsBridges.Checked = False
        status_WithChipsCracks.Checked = False
        status_NoChipsCracks.Checked = False
        status_YesUrgent.Checked = False
        txt_ExamineBy.Clear()
    End Sub

    Public Sub SetDefaultValues()
        ' Set default values for the dental form fields
        txt_DentalID.Text = ""
        txtpatientID.Text = ""
        combo_Entry.SelectedIndex = -1 ' Clears the combo box selection
        combo_Grade.SelectedIndex = -1 ' Clears the combo box selection
        status_Examination.Checked = False
        txt_Remarks.Text = ""
        status_WithDecayCavity.Checked = False
        status_NoDecayCavity.Checked = False
        status_WithFillingsCrownsBridges.Checked = False
        status_NoFillingsCrownsBridges.Checked = False
        status_WithChipsCracks.Checked = False
        status_NoChipsCracks.Checked = False
        status_YesUrgent.Checked = False
        txt_ExamineBy.Text = ""
    End Sub

    Private Sub LoadDentalSearchResults(searchQuery As String)
        Dim query As String = "SELECT * FROM dental WHERE StudentPatientID LIKE @search OR EmployeePatientID LIKE @search"

        Using conn As New MySqlConnection(connectionString)
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@search", "%" & searchQuery & "%")
                Try
                    conn.Open()
                    Dim adapter As New MySqlDataAdapter(cmd)
                    Dim table As New DataTable()
                    adapter.Fill(table)
                Catch ex As Exception
                    MessageBox.Show("Error searching dental data: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub




    Private Sub ClearDentalFields()
        txtpatientID.Clear()
        txt_ExamineBy.Clear()
        combo_Grade.Items.Clear() ' Clear the items in the combo box to ensure fresh data each time
        combo_Grade.Text = "" ' Reset the text in the combo box
    End Sub







    Private Sub FormDental_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        txtpatientID.Text = PatientID
        AutoFillNurseInfo(txtpatientID.Text)
        LoadDentalData()


        Dim currentDate As Date = DateTime.Now
        Dim schoolYearStart As Integer = If(currentDate.Month >= 7, currentDate.Year, currentDate.Year - 1)
        combo_Entry.Text = $"{schoolYearStart}-{schoolYearStart + 1}"

        Dim fetchedGrade As String = AutoFillGrade(PatientID)
        combo_Grade.Text = If(String.IsNullOrWhiteSpace(fetchedGrade), String.Empty, fetchedGrade)
    End Sub





    Public Sub UpdateDentalDetails(reader As MySqlDataReader)


        txt_DentalID.Text = reader("DentalID").ToString()
        combo_Entry.Text = reader("SchoolEntry").ToString()

        status_Examination.Checked = (reader("Examination").ToString() = "✔")
        status_WithDecayCavity.Checked = (reader("WithDecayCavity").ToString() = "✔")
        status_NoDecayCavity.Checked = (reader("NoDecayCavity").ToString() = "✔")
        status_WithFillingsCrownsBridges.Checked = (reader("WithFillingsCrownsBridges").ToString() = "✔")
        status_NoFillingsCrownsBridges.Checked = (reader("NoFillingsCrownsBridges").ToString() = "✔")
        status_WithChipsCracks.Checked = (reader("WithChipsCracks").ToString() = "✔")
        status_NoChipsCracks.Checked = (reader("NoChipsCracks").ToString() = "✔")
        status_YesUrgent.Checked = (reader("YesUrgent").ToString() = "✔")

        txt_Remarks.Text = reader("Remarks").ToString()

        Dim examinedBy As String = reader("ExaminedBy").ToString()
        If String.IsNullOrWhiteSpace(examinedBy) Then
            AutoFillNurseInfo(txtpatientID.Text)
        Else
            txt_ExamineBy.Text = examinedBy
        End If

        If reader.IsDBNull(reader.GetOrdinal("Date")) Then
            DateDental.Text = String.Empty
        Else
            Dim dateDentalString As String = reader("Date").ToString().Trim()
            Dim dob As DateTime
            If DateTime.TryParse(dateDentalString, dob) Then
                DateDental.Text = dob.ToString("dd/MM/yyyy")
            Else
                MessageBox.Show("Invalid Date format: " & dateDentalString)
                DateDental.Text = String.Empty
            End If
        End If

        Dim fetchedAge As String = AutoFillGrade(txtpatientID.Text)
        combo_Grade.Text = If(String.IsNullOrWhiteSpace(fetchedAge), String.Empty, fetchedAge)
    End Sub



    'GRADE 

    Public Function AutoFillGrade(patientID As String) As String
        Dim Grade As String = FetchGrade(patientID)

        ' Map specific codes to broader terms
        If Not String.IsNullOrWhiteSpace(Grade) Then
            Grade = MapGradeLevel(Grade)
            combo_Grade.Text = Grade
            Return Grade
        End If

        ' Fallback to Dental table (Student only)
        Using Mysqlconn As New MySqlConnection(connectionString)
            Dim query As String = "SELECT Grade FROM Dental WHERE StudentPatientID = @PatientID"
            Try
                Mysqlconn.Open()
                Using cmd As New MySqlCommand(query, Mysqlconn)
                    cmd.Parameters.AddWithValue("@PatientID", patientID.Trim())
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Grade = reader("Grade").ToString().Trim()
                            Grade = MapGradeLevel(Grade)
                        End If
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Error fetching Grade from Dental: " & ex.Message)
            End Try
        End Using

        ' Fallback for Employee: fetch Position as Grade equivalent
        If String.IsNullOrWhiteSpace(Grade) Then
            Using Mysqlconn As New MySqlConnection(connectionString)
                Dim query As String = "SELECT Position FROM EmployeeProfile WHERE PatientID = @PatientID"
                Try
                    Mysqlconn.Open()
                    Using cmd As New MySqlCommand(query, Mysqlconn)
                        cmd.Parameters.AddWithValue("@PatientID", patientID.Trim())
                        Using reader As MySqlDataReader = cmd.ExecuteReader()
                            If reader.Read() Then
                                Grade = reader("Position").ToString().Trim()
                            End If
                        End Using
                    End Using
                Catch ex As Exception
                    MessageBox.Show("Error fetching Position from EmployeeProfile: " & ex.Message)
                End Try
            End Using
        End If

        combo_Grade.Text = Grade
        Return Grade
    End Function

    Private Function MapGradeLevel(rawGrade As String) As String
        Select Case rawGrade.ToUpper()
            Case "K-1", "K-2"
                Return "Kinder"
            Case "J-7", "J-8", "J-9", "J-10"
                Return "Highschool"
            Case "S-11", "S-12"
                Return "Senior High"
            Case Else
                Return rawGrade ' Return original if no match
        End Select
    End Function



    Private Function FetchGrade(patientID As String) As String
        Dim Grade As String = String.Empty
        Using Mysqlconn As New MySqlConnection(connectionString)
            Try
                Mysqlconn.Open()

                ' Column pairs for checking in reverse (latest first)
                Dim gradeBmiPairs = {
                New With {.GradeCol = "grade5", .BmiCol = "bmi5"},
                New With {.GradeCol = "grade4", .BmiCol = "bmi4"},
                New With {.GradeCol = "grade3", .BmiCol = "bmi3"},
                New With {.GradeCol = "grade2", .BmiCol = "bmi2"},
                New With {.GradeCol = "grade", .BmiCol = "bmi"}
            }

                ' Check for Student entry only
                Dim query As String = "SELECT grade, grade2, grade3, grade4, grade5, bmi, bmi2, bmi3, bmi4, bmi5 FROM GeneralSurvey WHERE StudentPatientID = @PatientID LIMIT 1"
                Using cmd As New MySqlCommand(query, Mysqlconn)
                    cmd.Parameters.AddWithValue("@PatientID", patientID)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            For Each pair In gradeBmiPairs
                                Dim bmiVal = reader(pair.BmiCol).ToString().Trim()
                                Dim gradeVal = reader(pair.GradeCol).ToString().Trim()
                                If Not String.IsNullOrWhiteSpace(bmiVal) AndAlso Not String.IsNullOrWhiteSpace(gradeVal) Then
                                    Grade = gradeVal
                                    Exit For
                                End If
                            Next
                        End If
                    End Using
                End Using

            Catch ex As Exception
                MessageBox.Show("Error fetching Grade: " & ex.Message)
            End Try
        End Using

        Return Grade
    End Function




    Private Sub txt_DentalID_TextChanged(sender As Object, e As EventArgs) Handles txt_DentalID.TextChanged
        LoadDentalData()
        AutoFillGrade(PatientID)
    End Sub
    Private Sub txtPatientID_TextChanged(sender As Object, e As EventArgs) Handles txtpatientID.TextChanged
        LoadDentalData()
        AutoFillGrade(PatientID)

    End Sub

    Private Sub txt_ExamineBy_TextChanged(sender As Object, e As EventArgs) Handles txt_ExamineBy.TextChanged
        AutoFillNurseInfo(txtpatientID.Text)
    End Sub

    Private Sub combo_Grade_SelectedIndexChanged(sender As Object, e As EventArgs) Handles combo_Grade.SelectedIndexChanged
        LoadDentalData()
        AutoFillGrade(PatientID)
    End Sub


















    Public Sub AutoFillNurseInfo(patientID As String)
        Using Mysqlconn As New MySqlConnection(connectionString)
            Dim query As String = "SELECT ExaminedBy FROM Dental WHERE StudentPatientID = @PatientID OR EmployeePatientID = @PatientID"
            Try
                Mysqlconn.Open()
                Using cmd As New MySqlCommand(query, Mysqlconn)
                    cmd.Parameters.AddWithValue("@PatientID", patientID)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Dim dbExaminedBy As String = reader("ExaminedBy").ToString()
                            If String.IsNullOrWhiteSpace(dbExaminedBy) Then
                                FetchLoggedInUserInfo()
                            Else
                                txt_ExamineBy.Text = dbExaminedBy
                            End If
                        Else
                            FetchLoggedInUserInfo()
                        End If
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Error checking ExaminedBy: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub FetchLoggedInUserInfo()
        Using Mysqlconn As New MySqlConnection(connectionString)
            Dim query As String = "SELECT Nurse_fName, Nurse_mName, Nurse_lName FROM user WHERE Username = @Username"
            Try
                Mysqlconn.Open()
                Using cmd As New MySqlCommand(query, Mysqlconn)
                    cmd.Parameters.AddWithValue("@Username", UserSession.LoggedInUsername)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Dim fname As String = reader("Nurse_fName").ToString()
                            Dim mname As String = reader("Nurse_mName").ToString()
                            Dim lname As String = reader("Nurse_lName").ToString()
                            txt_ExamineBy.Text = $"{fname} {mname} {lname}".Trim()
                        Else
                            txt_ExamineBy.Text = UserSession.LoggedInUsername
                        End If
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Error fetching nurse name: " & ex.Message)
            End Try
        End Using
    End Sub






    Public Function AutoFillStudentGrade(studentPatientID As String) As String
        Dim latestGrade As String = ""
        Using Mysqlconn As New MySqlConnection(connectionString)
            Dim query As String = "SELECT grade, grade2, grade3, grade4, grade5 FROM generalsurvey WHERE StudentPatientID = @StudentPatientID"
            Try
                Mysqlconn.Open()
                Using cmd As New MySqlCommand(query, Mysqlconn)
                    cmd.Parameters.AddWithValue("@StudentPatientID", studentPatientID)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            ' Check from grade5 down to grade
                            Dim grades() As String = {"grade5", "grade4", "grade3", "grade2", "grade"}
                            For Each g As String In grades
                                If Not reader.IsDBNull(reader.GetOrdinal(g)) Then
                                    Dim val As String = reader(g).ToString().Trim()
                                    If Not String.IsNullOrWhiteSpace(val) Then
                                        ' Map specific grade values to their corresponding names
                                        Select Case val
                                            Case "K-1", "K-2"
                                                latestGrade = "Kinder"
                                            Case "J-7", "J-8", "J-9", "J-10"
                                                latestGrade = "Highschool"
                                            Case "S-11", "S-12"
                                                latestGrade = "Senior High"
                                            Case Else
                                                latestGrade = val ' Use the grade as it is if no mapping applies
                                        End Select
                                        Exit For
                                    End If
                                End If
                            Next
                        End If
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Error fetching student grade: " & ex.Message)
            End Try
        End Using
        Return latestGrade
    End Function













    Private Sub combo_Entry_SelectedIndexChanged(sender As Object, e As EventArgs) Handles combo_Entry.SelectedIndexChanged

        Dim currentDate As Date = DateTime.Now
        Dim schoolYearStart As Integer

        ' School year starts in July
        If currentDate.Month >= 6 Then
            schoolYearStart = currentDate.Year
        Else
            schoolYearStart = currentDate.Year - 1
        End If

        Dim schoolYearEnd As Integer = schoolYearStart + 1
        combo_Entry.Text = $"{schoolYearStart}-{schoolYearEnd}"
    End Sub











    'txt_DentalID
    'txtPatientID
    'txt_Remarks
    'txt_ExamineBy
    'combo_Entry
    'combo_Grade
    'DateConsult
    'status_Examination
    'status_WithDecayCavity
    'status_NoDecayCavity
    'status_WithFillingsCrownsBridges
    'status_NoFillingsCrownsBridges
    'status_WithChipsCracks'
    'status_NoChipsCracks
    'status_YesUrgent

End Class
