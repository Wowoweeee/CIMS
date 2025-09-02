
Imports MySql.Data.MySqlClient
Imports Mysqlx
Imports Mysqlx.XDevAPI.Common

Public Class Students
    Private connString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
    Private conn As New MySqlConnection(connString)

    Public Property PatientID As String


    Private Sub FormStudent_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        AutoGeneratePatientID()
        LoadStudentData()
        TCsHistory.SelectedIndex = 0 ' This will select TabPage1
        TCsHistory.DrawMode = TabDrawMode.OwnerDrawFixed
        TCsHistory.Invalidate()
    End Sub
    Private Function AutoGeneratePatientID() As String
        Try
            Dim newPatientID As String = GeneratePatientID("Student")
            txtsPID.Text = newPatientID
            Return newPatientID ' Return the generated Patient ID
        Catch ex As Exception
            MessageBox.Show("Error generating Student ID: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return String.Empty ' Return an empty string in case of an error
        End Try
    End Function
    Private Sub LoadStudentData()
        Try
            If conn.State = ConnectionState.Closed Then
                conn.Open()
            End If

            Dim cmd As New MySqlCommand("SELECT * FROM Studentsprofile", conn)
            Dim adapter As New MySqlDataAdapter(cmd)
            Dim table As New DataTable()
            adapter.Fill(table)

            ' Bind the DataTable to the DataGridView
        Catch ex As Exception
            ' Handle exceptions silently or log them if necessary
        Finally
            conn.Close()
        End Try
    End Sub

    Private _studentParentForm As Object ' Can hold either Formpatientss or FormCicpatient
    Public Property StudentParentForm As Object
        Get
            Return _studentParentForm
        End Get
        Set(value As Object)
            If TypeOf value Is Formpatientss OrElse TypeOf value Is FormCicpatient Then
                _studentParentForm = value
            Else
                Throw New InvalidCastException("Parent form must be of type Formpatientss or FormCicPatient.")
            End If
        End Set
    End Property




    Public ParentFormPatientss As Formpatientss
    Public Sub SetParentForm(parentForm As Formpatientss)
        ParentFormPatientss = parentForm
    End Sub



    Private Sub btn_SaveStudent_Click(sender As Object, e As EventArgs) Handles btn_SaveStudent.Click
        ' Check if StudentParentForm is initialized
        If StudentParentForm Is Nothing Then
            StudentParentForm = TryCast(Me.FindForm(), Formpatientss)
            If StudentParentForm Is Nothing Then
                StudentParentForm = TryCast(Me.FindForm(), FormCicpatient)
            End If
            If StudentParentForm Is Nothing Then
                MessageBox.Show("Parent form is not set. Please open the parent form first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If
        End If ' ← This was missing

        ' Ask for confirmation before saving
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to save this patient?", "Save Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            Dim patientID = txtsPID.Text
            Dim studentID = txtStudentID.Text

            ' Specific validations for critical fields
            If String.IsNullOrEmpty(studentID) Then
                MessageBox.Show("Student LRN is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If String.IsNullOrEmpty(txtlName.Text) Then
                MessageBox.Show("Last name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If String.IsNullOrEmpty(txtfName.Text) Then
                MessageBox.Show("First name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If String.IsNullOrEmpty(txtage.Text) Then
                MessageBox.Show("Age is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Try
                If conn.State = ConnectionState.Closed Then
                    conn.Open()
                End If

                ' Check if StudentID already exists
                Dim checkStudentIdCmd As New MySqlCommand("SELECT COUNT(*) FROM studentsprofile WHERE StudentID = @studentID", conn)
                checkStudentIdCmd.Parameters.AddWithValue("@studentID", studentID)
                Dim studentIdCount = Convert.ToInt32(checkStudentIdCmd.ExecuteScalar())

                If studentIdCount > 0 Then
                    MessageBox.Show("Student ID already exists in the system! Please use a different Student ID.", "Duplicate Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If

                ' Check if PatientID already exists
                Dim checkPatientIdCmd As New MySqlCommand("SELECT COUNT(*) FROM ( " &
                              "SELECT PatientID FROM studentsprofile WHERE PatientID = @patientID " &
                              "UNION " &
                              "SELECT PatientID FROM archived_students WHERE PatientID = @patientID " &
                              ") AS combined_results", conn)
                checkPatientIdCmd.Parameters.AddWithValue("@patientID", patientID)
                Dim patientIdCount = Convert.ToInt32(checkPatientIdCmd.ExecuteScalar())

                If patientIdCount > 0 Then
                    MessageBox.Show("Patient ID already exists in the system! Please use a different Patient ID.", "Duplicate Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If

                ' Insert new record
                Dim cmd As New MySqlCommand("INSERT INTO studentsprofile (patientID, studentID, Lname, Fname, Mname, Gender, Age, HomeAddress, CivilStatus, Religion , Nationality, Contact, DateOfBirth, BirthOfPlace, FathersName, FConNum, FOccupation, MothersName, MConNum, MOccupation, PAddress, GuardianName, GConNum, GOccupation, GAddress, akallergy, hisOfDis, hisOfSur, adNote, Graduated) 
                 VALUES (@patientID, @studentID, @Lname, @Fname, @Mname, @Gender, @Age, @HomeAddress, @CivilStatus, @Religion, @Nationality, @Contact, @DateOfBirth, @BirthOfPlace, @FathersName, @FConNum, @FOccupation, @MothersName, @MConNum, @MOccupation, @PAddress, @GuardianName, @GConNum, @GOccupation, @GAddress, @akallergy, @hisOfDis, @hisOfSur, @adNote, @Graduated)", conn)

                ' Add parameters
                cmd.Parameters.AddWithValue("@patientID", patientID)
                cmd.Parameters.AddWithValue("@studentID", Integer.Parse(studentID))
                cmd.Parameters.AddWithValue("@Lname", txtlName.Text)
                cmd.Parameters.AddWithValue("@Fname", txtfName.Text)
                cmd.Parameters.AddWithValue("@Mname", If(String.IsNullOrEmpty(txtmName.Text), DBNull.Value, txtmName.Text))
                cmd.Parameters.AddWithValue("@Gender", If(rdoMale.Checked, "Male", "Female"))
                cmd.Parameters.AddWithValue("@Age", txtage.Text)
                cmd.Parameters.AddWithValue("@HomeAddress", txthomeAddress.Text)
                cmd.Parameters.AddWithValue("@CivilStatus", combo_CivilStatus.SelectedItem.ToString())
                cmd.Parameters.AddWithValue("@Religion", combo_Religion.SelectedItem.ToString())
                cmd.Parameters.AddWithValue("@Nationality", txtNationality.Text)
                cmd.Parameters.AddWithValue("@Contact", txtContact.Text)
                cmd.Parameters.AddWithValue("@DateOfBirth", DateDOB.Text)
                cmd.Parameters.AddWithValue("@BirthOfPlace", txtPOB.Text)
                cmd.Parameters.AddWithValue("@FathersName", txtFathersName.Text)
                cmd.Parameters.AddWithValue("@FConNum", txtFConNum.Text)
                cmd.Parameters.AddWithValue("@FOccupation", txtFOccupation.Text)
                cmd.Parameters.AddWithValue("@MothersName", txtMothersName.Text)
                cmd.Parameters.AddWithValue("@MConNum", txtMConNum.Text)
                cmd.Parameters.AddWithValue("@MOccupation", txtMOccupation.Text)
                cmd.Parameters.AddWithValue("@PAddress", txtPAddress.Text)
                cmd.Parameters.AddWithValue("@GuardianName", txtGuardianName.Text)
                cmd.Parameters.AddWithValue("@GConNum", txtGConNum.Text)
                cmd.Parameters.AddWithValue("@GOccupation", txtGOccupation.Text)
                cmd.Parameters.AddWithValue("@GAddress", txtGAddress.Text)
                cmd.Parameters.AddWithValue("@akallergy", txtakallergy.Text)
                cmd.Parameters.AddWithValue("@hisOfDis", txthisOfDis.Text)
                cmd.Parameters.AddWithValue("@hisOfSur", txthisOfSur.Text)
                cmd.Parameters.AddWithValue("@adNote", txtadNote.Text)
                cmd.Parameters.AddWithValue("@Graduated", If(status_Graduated.Checked, "✔", ""))

                cmd.ExecuteNonQuery()
                MessageBox.Show("Student data saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Ask about General Survey BEFORE clearing the form
                Dim generalSurveyResult As DialogResult = MessageBox.Show("Would you like to proceed to the General Survey?", "General Survey", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If generalSurveyResult = DialogResult.Yes Then
                    If TypeOf StudentParentForm Is Formpatientss Then
                        Dim parentForm As Formpatientss = CType(StudentParentForm, Formpatientss)
                        parentForm.ReloadForm()
                        If parentForm.ViewProfileControl IsNot Nothing AndAlso parentForm.ViewProfileControl.TabPages.Count > 2 Then
                            parentForm.ViewProfileControl.SelectedTab = parentForm.ViewProfileControl.TabPages(2)
                            Dim generalSurvey As GeneralSurvey = TryCast(parentForm.ViewProfileControl.TabPages(2).Controls(0), GeneralSurvey)
                            If generalSurvey IsNot Nothing Then
                                generalSurvey.PatientID = patientID
                                generalSurvey.txtPatientID.Text = patientID
                            Else
                                MessageBox.Show("General Survey control not found on Tab Page 3.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            End If
                        Else
                            MessageBox.Show("Tab Page 3 not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End If
                    ElseIf TypeOf StudentParentForm Is FormCicpatient Then
                        Dim parentForm As FormCicpatient = CType(StudentParentForm, FormCicpatient)
                        parentForm.ReloadForm()
                        If parentForm.ViewProfileControl IsNot Nothing AndAlso parentForm.ViewProfileControl.TabPages.Count > 2 Then
                            parentForm.ViewProfileControl.SelectedTab = parentForm.ViewProfileControl.TabPages(2)
                            Dim generalSurvey As GeneralSurvey = TryCast(parentForm.ViewProfileControl.TabPages(2).Controls(0), GeneralSurvey)
                            If generalSurvey IsNot Nothing Then
                                generalSurvey.PatientID = patientID
                                generalSurvey.txtPatientID.Text = patientID
                            Else
                                MessageBox.Show("General Survey control not found on Tab Page 3.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            End If
                        Else
                            MessageBox.Show("Tab Page 3 not found in FormCicPatient.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End If
                    End If

                End If

                ' Clear form and generate new PatientID
                ClearFormFields()
                DateDOB.Text = "yyyy-MM-dd"
                AutoGeneratePatientID()

                ' Navigate to the last page and select the last row
                If TypeOf StudentParentForm Is Formpatientss Then
                    Dim parentForm As Formpatientss = CType(StudentParentForm, Formpatientss)
                    parentForm.GoToLastPage()
                    parentForm.ClickLastRow()
                End If

            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                conn.Close()
            End Try
        End If ' ← Matches the confirmation If
    End Sub



    Private Sub btn_UpdateStudent_Click(sender As Object, e As EventArgs) Handles btn_UpdateStudent.Click
        If String.IsNullOrEmpty(txtsPID.Text) Then
            MessageBox.Show("Select a student record to update.")
            Return
        End If

        ' Confirmation before updating
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to update this patient?", "Update Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            Try
                If conn Is Nothing Then
                    conn = New MySqlConnection("server=localhost;userid=root;password=-gold123456789;database=XavierAcademy")
                End If

                If conn.State = ConnectionState.Closed Then
                    conn.Open()
                End If

                ' Ensure studentID is a valid integer
                Dim studentID As Integer
                If Not Integer.TryParse(txtStudentID.Text, studentID) Then
                    MessageBox.Show("Invalid Student ID. Please enter a numeric value.")
                    Return
                End If
                ' Check if studentID already exists for another patient
                Dim checkCmd As New MySqlCommand("SELECT COUNT(*) FROM studentsprofile WHERE studentID = @studentID AND patientID <> @patientID", conn)
                checkCmd.Parameters.AddWithValue("@studentID", studentID)
                checkCmd.Parameters.AddWithValue("@patientID", txtsPID.Text)

                Dim existingCount As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())
                If existingCount > 0 Then
                    MessageBox.Show("Student LRN/ID already exists for another record. Please use a unique ID.", "Duplicate Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If

                ' Ensure DateOfBirth is properly formatted
                Dim dob As DateTime
                If Not DateTime.TryParse(DateDOB.Text, dob) Then
                    MessageBox.Show("Invalid Date of Birth. Please enter a valid date.")
                    Return
                End If

                Dim cmd As New MySqlCommand("
                UPDATE studentsprofile 
                SET studentID = @studentID, 
                    Lname = @Lname, 
                    Fname = @Fname, 
                    Mname = @Mname, 
                    Gender = @Gender, 
                    Age = @Age, 
                    HomeAddress = @HomeAddress, 
                    CivilStatus = @CivilStatus, 
                    Religion = @Religion, 
                    Nationality = @Nationality, 
                    Contact = @Contact, 
                    DateOfBirth = @DateOfBirth, 
                    BirthOfPlace = @BirthOfPlace, 
                    FathersName = @FathersName, 
                    FConNum = @FConNum, 
                    FOccupation = @FOccupation, 
                    MothersName = @MothersName, 
                    MConNum = @MConNum, 
                    MOccupation = @MOccupation, 
                    PAddress = @PAddress, 
                    GuardianName = @GuardianName, 
                    GConNum = @GConNum, 
                    GOccupation = @GOccupation, 
                    GAddress = @GAddress, 
                    akallergy = @akallergy, 
                    hisOfDis = @hisOfDis, 
                    hisOfSur = @hisOfSur, 
                    adNote = @adNote, 
                    graduated = @graduated 
                WHERE patientID = @patientID", conn)

                ' Add parameters safely
                cmd.Parameters.AddWithValue("@patientID", txtsPID.Text)
                cmd.Parameters.AddWithValue("@studentID", studentID)
                cmd.Parameters.AddWithValue("@Lname", txtlName.Text)
                cmd.Parameters.AddWithValue("@Fname", txtfName.Text)
                cmd.Parameters.AddWithValue("@Mname", txtmName.Text)
                cmd.Parameters.AddWithValue("@Gender", If(rdoMale.Checked, "Male", "Female"))
                cmd.Parameters.AddWithValue("@Age", txtage.Text)
                cmd.Parameters.AddWithValue("@HomeAddress", txthomeAddress.Text)
                cmd.Parameters.AddWithValue("@CivilStatus", If(combo_CivilStatus.SelectedItem IsNot Nothing, combo_CivilStatus.SelectedItem.ToString(), ""))
                cmd.Parameters.AddWithValue("@Religion", If(combo_Religion.SelectedItem IsNot Nothing, combo_Religion.SelectedItem.ToString(), ""))
                cmd.Parameters.AddWithValue("@Nationality", txtNationality.Text)
                cmd.Parameters.AddWithValue("@Contact", txtContact.Text)
                cmd.Parameters.AddWithValue("@DateOfBirth", dob.ToString("yyyy-MM-dd")) ' Correct format for MySQL
                cmd.Parameters.AddWithValue("@BirthOfPlace", txtPOB.Text)
                cmd.Parameters.AddWithValue("@FathersName", txtFathersName.Text)
                cmd.Parameters.AddWithValue("@FConNum", txtFConNum.Text)
                cmd.Parameters.AddWithValue("@FOccupation", txtFOccupation.Text)
                cmd.Parameters.AddWithValue("@MothersName", txtMothersName.Text)
                cmd.Parameters.AddWithValue("@MConNum", txtMConNum.Text)
                cmd.Parameters.AddWithValue("@MOccupation", txtMOccupation.Text)
                cmd.Parameters.AddWithValue("@PAddress", txtPAddress.Text)
                cmd.Parameters.AddWithValue("@GuardianName", txtGuardianName.Text)
                cmd.Parameters.AddWithValue("@GConNum", txtGConNum.Text)
                cmd.Parameters.AddWithValue("@GOccupation", txtGOccupation.Text)
                cmd.Parameters.AddWithValue("@GAddress", txtGAddress.Text)
                cmd.Parameters.AddWithValue("@akallergy", txtakallergy.Text)
                cmd.Parameters.AddWithValue("@hisOfDis", txthisOfDis.Text)
                cmd.Parameters.AddWithValue("@hisOfSur", txthisOfSur.Text)
                cmd.Parameters.AddWithValue("@adNote", txtadNote.Text)
                cmd.Parameters.AddWithValue("@Graduated", If(status_Graduated.Checked, "✔", ""))

                cmd.ExecuteNonQuery()
                MessageBox.Show("Student data updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Clear the form fields and generate a new Patient ID
                ClearFormFields()
                DateDOB.Text = "yyyy-MM-dd" ' Set the date format
                AutoGeneratePatientID()

            Catch ex As Exception
                MessageBox.Show("Error updating record: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If conn.State = ConnectionState.Open Then
                    conn.Close()
                End If
            End Try
        End If
    End Sub


    Private Sub btn_DeleteStudent_Click(sender As Object, e As EventArgs) Handles btn_DeleteStudent.Click
        If String.IsNullOrEmpty(txtsPID.Text) Then
            MessageBox.Show("Select a student record to delete.")
            Return
        End If

        ' Confirmation before deleting
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to delete this student record?", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        If result = DialogResult.Yes Then
            Try
                If conn.State = ConnectionState.Closed Then
                    conn.Open()
                End If

                Dim cmd As New MySqlCommand("DELETE FROM studentsprofile WHERE patientID = @patientID", conn)
                cmd.Parameters.AddWithValue("@patientID", txtsPID.Text)

                cmd.ExecuteNonQuery()
                MessageBox.Show("Student data deleted successfully!")

                ' Clear the form fields and generate a new Patient ID
                ClearFormFields()
                DateDOB.Text = "yyyy-MM-dd" ' Set the date format
                AutoGeneratePatientID()
                StudentParentForm.ReloadData()

            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message)
            Finally
                conn.Close()
            End Try
        End If
    End Sub



    Private Sub ClearFormFields()
        txtStudentID.Clear()
        txtlName.Clear()
        txtfName.Clear()
        txtmName.Clear()
        txtage.Clear()
        txthomeAddress.Clear()
        txtNationality.Clear()
        txtContact.Clear()
        txtPOB.Clear()
        txtFathersName.Clear()
        txtFOccupation.Clear()
        txtFConNum.Clear()
        txtMothersName.Clear()
        txtMOccupation.Clear()
        txtMConNum.Clear()
        txtPAddress.Clear()
        txtGuardianName.Clear()
        txtGOccupation.Clear()
        txtGConNum.Clear()
        txtGAddress.Clear()
        txtakallergy.Clear()
        txthisOfDis.Clear()
        txthisOfSur.Clear()
        txtadNote.Clear()
        rdoMale.Checked = False
        rdoFemale.Checked = False
        status_Graduated.Checked = False
        combo_CivilStatus.SelectedIndex = -1
        combo_Religion.SelectedIndex = -1
        DateDOB.Text = "yyyy-MM-dd" ' Set the date format
    End Sub

    Private Sub LoadSearchResults(searchQuery As String)
        Dim query As String = "SELECT * FROM studentsprofile 
                           WHERE Lname LIKE @search OR Fname LIKE @search OR Mname LIKE @search 
                           OR patientID LIKE @search OR StudentID LIKE @search OR Gender LIKE @search"
        Using conn As New MySqlConnection(connString)
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@search", "%" & searchQuery & "%")
                Try
                    conn.Open()
                    Dim adapter As New MySqlDataAdapter(cmd)
                    Dim table As New DataTable()
                    adapter.Fill(table)
                Catch ex As Exception
                    MessageBox.Show("Error searching student data: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub


    Public Sub UpdateStudentDetails(reader As MySqlDataReader)
        ' Assuming you have labels to display the student information in your panel
        txtsPID.Text = reader("patientID").ToString()
        txtStudentID.Text = reader("studentID").ToString()
        txtfName.Text = reader("Fname").ToString()
        txtmName.Text = reader("Mname").ToString()
        txtlName.Text = reader("Lname").ToString()

        If reader("Gender").ToString() = "Male" Then
            rdoMale.Checked = True
        Else
            rdoFemale.Checked = True
        End If

        txtage.Text = reader("Age").ToString()
        txthomeAddress.Text = reader("HomeAddress").ToString()
        combo_CivilStatus.Text = reader("CivilStatus").ToString()
        combo_Religion.Text = reader("Religion").ToString()
        txtNationality.Text = reader("Nationality").ToString()
        txtContact.Text = reader("Contact").ToString()

        DateDOB.Text = reader("DateOfBirth").ToString() ' Set the date of birth

        txtPOB.Text = reader("BirthOfPlace").ToString()
        txtFathersName.Text = reader("FathersName").ToString()
        txtFConNum.Text = reader("FConNum").ToString()
        txtFOccupation.Text = reader("FOccupation").ToString()
        txtMothersName.Text = reader("MothersName").ToString()
        txtMConNum.Text = reader("MConNum").ToString()
        txtMOccupation.Text = reader("MOccupation").ToString()
        txtGuardianName.Text = reader("GuardianName").ToString()
        txtGConNum.Text = reader("GConNum").ToString()
        txtGOccupation.Text = reader("GOccupation").ToString()
        txtGAddress.Text = reader("GAddress").ToString()
        txtPAddress.Text = reader("PAddress").ToString()
        txtakallergy.Text = reader("akallergy").ToString()
        txthisOfSur.Text = reader("hisOfSur").ToString()
        txthisOfDis.Text = reader("hisOfDis").ToString()
        txtadNote.Text = reader("adNote").ToString()
        status_Graduated.Checked = (reader("Graduated").ToString() = "✔")
    End Sub


    Private Sub InsertOrUpdatePatientData(patientID As String)
        Using conn As New MySqlConnection(connString)
            conn.Open()

            ' Insert or update GeneralSurvey table with PatientID
            Dim gsQuery As String = "
        INSERT INTO generalsurvey (StudentPatientID, EmployeePatientID)
        VALUES (@PatientID, @PatientID)
        ON DUPLICATE KEY UPDATE StudentPatientID = @PatientID, EmployeePatientID = @PatientID"
            Using gsCmd As New MySqlCommand(gsQuery, conn)
                gsCmd.Parameters.AddWithValue("@PatientID", patientID)
                gsCmd.ExecuteNonQuery()
            End Using

            ' Insert or update Consultation table with PatientID
            Dim consQuery As String = "
        INSERT INTO consultation (StudentPatientID, EmployeePatientID)
        VALUES (@PatientID, @PatientID)
        ON DUPLICATE KEY UPDATE StudentPatientID = @PatientID, EmployeePatientID = @PatientID"
            Using consCmd As New MySqlCommand(consQuery, conn)
                consCmd.Parameters.AddWithValue("@PatientID", patientID)
                consCmd.ExecuteNonQuery()
            End Using

            ' Insert or update Dental table with PatientID
            Dim dentalQuery As String = "
        INSERT INTO dental (StudentPatientID, EmployeePatientID)
        VALUES (@PatientID, @PatientID)
        ON DUPLICATE KEY UPDATE StudentPatientID = @PatientID, EmployeePatientID = @PatientID"
            Using dentalCmd As New MySqlCommand(dentalQuery, conn)
                dentalCmd.Parameters.AddWithValue("@PatientID", patientID)
                dentalCmd.ExecuteNonQuery()
            End Using

            ' Insert or update Referral table with PatientID
            Dim referralQuery As String = "
        INSERT INTO referral (StudentPatientID, EmployeePatientID)
        VALUES (@PatientID, @PatientID)
        ON DUPLICATE KEY UPDATE StudentPatientID = @PatientID, EmployeePatientID = @PatientID"
            Using referralCmd As New MySqlCommand(referralQuery, conn)
                referralCmd.Parameters.AddWithValue("@PatientID", patientID)
                referralCmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Private Sub btn_ClearStudent_Click(sender As Object, e As EventArgs) Handles btn_ClearStudent.Click
        ClearFormFields() ' Clear all fields
        AutoGeneratePatientID() ' Generate a new Patient ID
    End Sub



    Private Sub TCsHistory_DrawItem(sender As Object, e As DrawItemEventArgs) Handles TCsHistory.DrawItem
        ' Get the selected tab index
        Dim selectedIndex As Integer = e.Index

        ' Define the color for the selected tab and the unselected tab
        Dim selectedColor As Brush = New SolidBrush(Color.FromArgb(1, 53, 111)) ' Background color for selected tab
        Dim unselectedColor As Brush = New SolidBrush(Color.White) ' Background color for unselected tab
        Dim selectedTextColor As Brush = New SolidBrush(Color.White) ' Text color for selected tab
        Dim unselectedTextColor As Brush = New SolidBrush(Color.Black) ' Text color for unselected tabZz

        ' Check if the current tab is selected
        If selectedIndex = TCsHistory.SelectedIndex Then
            ' Highlight the selected tab with a custom background color and white text
            e.Graphics.FillRectangle(selectedColor, e.Bounds)
            e.Graphics.DrawString(TCsHistory.TabPages(selectedIndex).Text, e.Font, selectedTextColor, e.Bounds.X + 10, e.Bounds.Y + 5)
        Else
            ' Fill unselected tabs with the default background color and black text
            e.Graphics.FillRectangle(unselectedColor, e.Bounds)
            e.Graphics.DrawString(TCsHistory.TabPages(selectedIndex).Text, e.Font, unselectedTextColor, e.Bounds.X + 10, e.Bounds.Y + 5)
        End If
    End Sub

    Private Sub TCsHistory_EnabledChanged(sender As Object, e As EventArgs) Handles TCsHistory.EnabledChanged
        ' Ensure the DrawMode is set correctly when enabled
        TCsHistory.DrawMode = TabDrawMode.OwnerDrawFixed
    End Sub


    Private Sub DateDOB_TextChanged(sender As Object, e As EventArgs) Handles DateDOB.TextChanged
        UpdateAge()
    End Sub

    Private Sub UpdateAge()
        If DateDOB.Text.Trim() <> "" Then
            Dim birthDate As Date
            Try
                birthDate = DateTime.ParseExact(DateDOB.Text, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)

                Dim today As Date = Date.Today
                Dim age As Integer = today.Year - birthDate.Year

                ' Adjust if birthdate hasn't occurred yet this year
                If birthDate > today.AddYears(-age) Then
                    age -= 1
                End If

                txtage.Text = age.ToString()
            Catch ex As Exception
                txtage.Clear() ' Clear if the date format is invalid
            End Try
        End If
    End Sub
    Private Sub ValidateContactNumber(txtBox As TextBox)
        Dim input As String = txtBox.Text

        ' Check if input contains only digits
        If Not System.Text.RegularExpressions.Regex.IsMatch(input, "^\d{0,12}$") Then
            MessageBox.Show("Only numbers are allowed!", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtBox.Text = ""
            Exit Sub
        End If

        ' Check if input exceeds 11 digits
        If input.Length > 11 Then
            MessageBox.Show("Contact number should not exceed 11 digits!", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtBox.Text = input.Substring(0, 11) ' Truncate to 11 digits
        End If
    End Sub

    ' Attach the validation to each textbox
    Private Sub txtContact_TextChanged(sender As Object, e As EventArgs) Handles txtContact.TextChanged
        ValidateContactNumber(txtContact)
    End Sub

    Private Sub txtFConNum_TextChanged(sender As Object, e As EventArgs) Handles txtFConNum.TextChanged
        ValidateContactNumber(txtFConNum)
    End Sub

    Private Sub txtMConNum_TextChanged(sender As Object, e As EventArgs) Handles txtMConNum.TextChanged
        ValidateContactNumber(txtMConNum)
    End Sub

    Private Sub txtGConNum_TextChanged(sender As Object, e As EventArgs) Handles txtGConNum.TextChanged
        ValidateContactNumber(txtGConNum)
    End Sub

    Private Sub txtStudentID_TextChanged(sender As Object, e As EventArgs) Handles txtStudentID.TextChanged
        ' Call validation function
        ValidateStudentID(txtStudentID)
    End Sub

    Private Sub ValidateStudentID(txtBox As TextBox)
        Dim input As String = txtBox.Text

        ' Check if input contains only digits (no letters or special characters)
        If Not System.Text.RegularExpressions.Regex.IsMatch(input, "^\d*$") Then
            MessageBox.Show("Only numbers are allowed!", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtBox.Text = ""
            Exit Sub
        End If

        ' Set maximum allowed length (change 10 to your desired max length)
        Dim maxLength As Integer = 20
        If input.Length > maxLength Then
            MessageBox.Show("Student LRN should not exceed " & maxLength & " digits!", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtBox.Text = input.Substring(0, maxLength) ' Trim to max length
        End If
    End Sub
    Private Sub BtnAdd_Click(sender As Object, e As EventArgs) Handles BtnAdd.Click
        ClearFormFields() ' Clear all fields
        Dim newID As String = AutoGeneratePatientID() ' Generate a new Patient ID and store it
        DateDOB.Text = "yyyy-MM-dd" ' Set the date format

        ' Optionally, you can call a method to notify the parent form to refresh the DataGridView
        If Me.StudentParentForm IsNot Nothing Then
            ' Check if the parent form is Formpatientss (nurse)
            If TypeOf Me.StudentParentForm Is Formpatientss Then
                Dim parentForm As Formpatientss = CType(Me.StudentParentForm, Formpatientss)
                parentForm.LoadData(False)
                parentForm.GoToLastPage()
                If Not String.IsNullOrEmpty(newID) Then
                    parentForm.SelectRowByID(newID)
                End If

                ' Or if the parent form is FormCicPatient (clinic in-charge)
            ElseIf TypeOf Me.StudentParentForm Is FormCicpatient Then
                Dim parentForm As FormCicpatient = CType(Me.StudentParentForm, FormCicpatient)
                parentForm.LoadData(False)
                parentForm.GoToLastPage()
                If Not String.IsNullOrEmpty(newID) Then
                    parentForm.SelectRowByID(newID)
                End If
            End If
        End If
    End Sub

End Class









'txtsPID
'   txtStudentID
'  txtfName
' txtmName
'txtlName
'txthomeAddress
'txtage
'txtContact
'txtPOB
'txtNationality
'txtFathersName
'txtFOccupation
'txtFConNum
'txtMothersName
'txtMOccupation
'txtMConNum
'txtPAddress
'txtGuardianName
'txtGOccupation
'txtGConNum
'txtGAddress
'txtakallergy
'txthisOfDis
'txthisOfSur
'txtadNote
'rdoMale
'rdoFemale
'combo_CivilStatus
'combo_Religion
'DateDOB
'txtGradeSec



