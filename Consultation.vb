Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports MySql.Data.MySqlClient
Imports System.Globalization
Imports System.Text.RegularExpressions

Public Class Consultation
    Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy;Max Pool Size=1000000;
"
    Private conn As New MySqlConnection(connectionString)


    Public ParentFormPatients As Formpatientss



    Private _consultationParentForm As Formpatientss

    ' Renamed property to avoid shadowing
    Public Property ConsultationParentForm As Formpatientss
        Get
            Return _consultationParentForm
        End Get
        Set(value As Formpatientss)
            _consultationParentForm = value
        End Set
    End Property

    Public Property PatientID As String
        Get
            Return txtpatientID.Text
        End Get
        Set(value As String)
            txtpatientID.Text = value
        End Set
    End Property

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim currentDate As Date = DateTime.Now
        Dim schoolYearStart As Integer

        If currentDate.Month >= 7 Then
            schoolYearStart = currentDate.Year
        Else
            schoolYearStart = currentDate.Year - 1
        End If

        Dim schoolYearEnd As Integer = schoolYearStart + 1
        comboCaseYear.Text = $"{schoolYearStart}-{schoolYearEnd}"
    End Sub

    Private Sub LoadConsultationData()
        Using Mysqlconn As New MySqlConnection(connectionString)
            Dim query As String = "SELECT * FROM consultation WHERE StudentPatientID = @PatientID OR EmployeePatientID = @PatientID ORDER BY visitDate DESC LIMIT 1"
            Try
                Mysqlconn.Open()
                Using cmd As New MySqlCommand(query, Mysqlconn)
                    cmd.Parameters.AddWithValue("@PatientID", txtpatientID.Text)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            UpdateConsultationDetails(reader)
                        End If
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Error loading consultation data: " & ex.Message)
            End Try
        End Using
    End Sub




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

    Private Function RecordExists(studentPatientID As String, employeePatientID As String) As Boolean
        Using conn As New MySqlConnection(connectionString)
            conn.Open()
            Dim query As String = "SELECT COUNT(*) FROM consultation WHERE StudentPatientID = @StudentPatientID OR EmployeePatientID = @EmployeePatientID"
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@StudentPatientID", If(studentPatientID, DBNull.Value))
                cmd.Parameters.AddWithValue("@EmployeePatientID", If(employeePatientID, DBNull.Value))
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                Return count > 0
            End Using
        End Using
    End Function
    Private Sub btn_SaveConsultation_Click(sender As Object, e As EventArgs) Handles btn_SaveConsultation.Click
        If MessageBox.Show("Are you sure you want to save this consultation?", "Confirm Save", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
            Return
        End If

        Try
            ' Check if txtpatientID is not Nothing
            If txtpatientID Is Nothing OrElse String.IsNullOrWhiteSpace(txtpatientID.Text) Then
                MessageBox.Show("Please enter a Patient ID.")
                Return
            End If

            Dim employeePatientID As String = Nothing
            Dim studentPatientID As String = Nothing

            If IsValidEmployeeID(txtpatientID.Text) Then
                employeePatientID = txtpatientID.Text
            ElseIf IsValidStudentID(txtpatientID.Text) Then
                studentPatientID = txtpatientID.Text
            Else
                MessageBox.Show("Invalid Patient ID. Please enter a valid Employee or Student ID.")
                Return
            End If

            ' Check for existing consultation record
            If RecordExists(studentPatientID, employeePatientID) Then
                MessageBox.Show("A consultation record for this Patient ID already exists. Please update the existing record instead.")
                Return
            End If
            ' ✅ Validate Severity
            If String.IsNullOrWhiteSpace(ComboSeverity.Text) Then
                MessageBox.Show("Please select a Severity level before saving.")
                Return
            End If

            Using conn As New MySqlConnection(connectionString)
                conn.Open()
                Dim query As String = "INSERT INTO consultation (StudentPatientID, EmployeePatientID, visitDate, diagnosis, treatment, con_height, con_weight, con_temperature, con_bp, con_note, AbdominalPain, Allergies, Colds, Cough, DifficultyOfBreathing, Dysmenorrhea, Fever, Headache, Toothache, Wounds, CasesYear, ExaminedBy, GradeSec, CaseDetails, Severity) " &
                                  "VALUES (@StudentPatientID, @EmployeePatientID, @VisitDate, @Diagnosis, @Treatment, @Height, @Weight, @Temperature, @BP, @Note, @AbdominalPain, @Allergies, @Colds, @Cough, @DifficultyOfBreathing, @Dysmenorrhea, @Fever, @Headache, @Toothache, @Wounds, @CasesYear, @ExaminedBy, @GradeSec, @CaseDetails, @Severity); " &
                                  "SELECT LAST_INSERT_ID();"
                Using cmd As New MySqlCommand(query, conn)

                    cmd.Parameters.AddWithValue("@StudentPatientID", If(studentPatientID, DBNull.Value))
                    cmd.Parameters.AddWithValue("@EmployeePatientID", If(employeePatientID, DBNull.Value))
                    cmd.Parameters.AddWithValue("@VisitDate", DateTime.Now.Date)
                    cmd.Parameters.AddWithValue("@Diagnosis", txtDiagnosis.Text)
                    cmd.Parameters.AddWithValue("@Treatment", txtTreatment.Text)
                    cmd.Parameters.AddWithValue("@ExaminedBy", txtExaminedBy.Text)
                    cmd.Parameters.AddWithValue("@GradeSec", ComboGradeSec.Text)

                    ' Validate Height (Only Numbers Allowed, Up to 5 Digits, No Symbols except Decimal)
                    Dim height As String = txtHeight.Text
                    If Not Regex.IsMatch(height, "^\d{1,5}(\.\d{0,2})?$") Then
                        MessageBox.Show("Height must be a numeric value and should not exceed 5 digits with up to 2 decimal places.")
                        Return
                    End If
                    Dim heightValue As Decimal = Decimal.Parse(height)

                    ' Validate Weight (Allow Numbers and Optional Decimal, Up to 5 Digits)
                    Dim weight As String = txtWeight.Text
                    If Not Regex.IsMatch(weight, "^\d{1,5}(\.\d{0,2})?$") Then
                        MessageBox.Show("Weight must be a numeric value (up to 2 decimal places) and should not exceed 5 digits in total.")
                        Return
                    End If
                    Dim weightValue As Decimal = Decimal.Parse(weight)

                    ' Validate Temperature (Allow Numbers and Optional Decimal, Up to 5 Digits)
                    Dim temperature As String = txtTemperature.Text
                    If Not Regex.IsMatch(temperature, "^\d{1,5}(\.\d{0,2})?$") Then
                        MessageBox.Show("Temperature must be a numeric value (up to 2 decimal places) and should not exceed 5 digits in total.")
                        Return
                    End If
                    Dim temperatureValue As Decimal = Decimal.Parse(temperature)


                    cmd.Parameters.AddWithValue("@Height", height)
                    cmd.Parameters.AddWithValue("@Weight", weight)
                    cmd.Parameters.AddWithValue("@Temperature", temperature)
                    cmd.Parameters.AddWithValue("@BP", txtBP.Text)
                    cmd.Parameters.AddWithValue("@Note", txtConsultNotes.Text)
                    cmd.Parameters.AddWithValue("@AbdominalPain", If(status_AbdominalPain.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@Allergies", If(status_Allergies.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@Colds", If(status_Colds.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@Cough", If(status_Cough.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@DifficultyOfBreathing", If(status_DifficultyOfBreathing.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@Dysmenorrhea", If(status_Dysmenorrhea.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@Fever", If(status_fever.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@Headache", If(status_Headache.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@Toothache", If(status_Toothache.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@Wounds", If(status_Wounds.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@CasesYear", comboCaseYear.Text)
                    cmd.Parameters.AddWithValue("@CaseDetails", txt_CaseDetails.Text)
                    cmd.Parameters.AddWithValue("@Severity", ComboSeverity.Text)
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Consultation saved successfully.")


                    ' Clear the text boxes and remove .00
                    txtHeight.Text = height.ToString()
                    txtWeight.Text = weight.ToString()
                    txtTemperature.Text = temperature.ToString()

                    If ConsultationParentForm IsNot Nothing Then
                        ConsultationParentForm.ReloadData()
                    End If
                End Using
            End Using
            ' Handle Referral Logic
            Dim result As DialogResult = MessageBox.Show("Would you like to refer this patient for further evaluation or treatment?", "Referral Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If result = DialogResult.Yes Then
                If ParentFormPatientss Is Nothing Then
                    MessageBox.Show("Parent form is not set.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If

                If ParentFormPatientss.ViewProfileControl.TabPages.Count > 5 Then
                    ParentFormPatientss.ViewProfileControl.TabPages(5).Enabled = True
                    ParentFormPatientss.ViewProfileControl.SelectedTab = ParentFormPatientss.ViewProfileControl.TabPages(5)
                Else
                    Dim newTabPage As New TabPage("Referral")
                    ParentFormPatientss.ViewProfileControl.TabPages.Add(newTabPage)
                    ParentFormPatientss.ViewProfileControl.SelectedTab = newTabPage
                End If

                ' Trigger current row click
                ParentFormPatientss.ClickCurrentRow()
            Else
                If ParentFormPatientss IsNot Nothing AndAlso ParentFormPatientss.ViewProfileControl.TabPages.Count > 5 Then
                    ParentFormPatientss.ViewProfileControl.TabPages(5).Enabled = False
                End If
            End If


        Catch ex As Exception
            MessageBox.Show("Error saving consultation: " & ex.Message)
        End Try

    End Sub


    Private Sub btn_UpdateConsultation_Click(sender As Object, e As EventArgs) Handles btn_UpdateConsultation.Click
        If MessageBox.Show("Are you sure you want to update this consultation?", "Confirm Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
            Return
        End If
        Try
            ' Ensure ConsultationID is provided
            If String.IsNullOrWhiteSpace(txtConsultationID.Text) Then
                MessageBox.Show("Please select a consultation to update.")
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

            ' Validate Height (Only Numbers Allowed, Up to 5 Digits, No Symbols except Decimal)
            Dim height As String = txtHeight.Text
            If Not Regex.IsMatch(height, "^\d{1,5}(\.\d{0,2})?$") Then
                MessageBox.Show("Height must be a numeric value and should not exceed 5 digits with up to 2 decimal places.")
                Return
            End If
            Dim heightValue As Decimal = Decimal.Parse(height)

            ' Validate Weight (Allow Numbers and Optional Decimal, Up to 5 Digits)
            Dim weight As String = txtWeight.Text
            If Not Regex.IsMatch(weight, "^\d{1,5}(\.\d{0,2})?$") Then
                MessageBox.Show("Weight must be a numeric value (up to 2 decimal places) and should not exceed 5 digits in total.")
                Return
            End If
            Dim weightValue As Decimal = Decimal.Parse(weight)

            ' Validate Temperature (Allow Numbers and Optional Decimal, Up to 5 Digits)
            Dim temperature As String = txtTemperature.Text
            If Not Regex.IsMatch(temperature, "^\d{1,5}(\.\d{0,2})?$") Then
                MessageBox.Show("Temperature must be a numeric value (up to 2 decimal places) and should not exceed 5 digits in total.")
                Return
            End If
            Dim temperatureValue As Decimal = Decimal.Parse(temperature)


            ' Ensure ComboBox selections are valid
            If String.IsNullOrWhiteSpace(ComboGradeSec.Text) Then
                MessageBox.Show("Please select a grade/section.")
                Return
            End If
            If String.IsNullOrWhiteSpace(comboCaseYear.Text) Then
                MessageBox.Show("Please select a case year.")
                Return
            End If



            ' Execute SQL Update
            Using conn As New MySqlConnection(connectionString)
                conn.Open()
                Dim query As String = "UPDATE consultation SET 
    StudentPatientID = @StudentPatientID, 
    EmployeePatientID = @EmployeePatientID, 
    visitDate = @VisitDate, 
    diagnosis = @Diagnosis, 
    treatment = @Treatment, 
    con_height = @Height, 
    con_weight = @Weight, 
    con_temperature = @Temperature, 
    con_bp = @BP, 
    con_note = @Note, 
    AbdominalPain = @AbdominalPain, 
    Allergies = @Allergies, 
    Colds = @Colds, 
    Cough = @Cough, 
    DifficultyOfBreathing = @DifficultyOfBreathing, 
    Dysmenorrhea = @Dysmenorrhea, 
    Fever = @Fever, 
    Headache = @Headache, 
    Toothache = @Toothache, 
    Wounds = @Wounds, 
    CasesYear = @CasesYear, 
    GradeSec = @GradeSec,
    CaseDetails = @CaseDetails,
    Severity = @Severity,
    ExaminedBy = @ExaminedBy
    WHERE consultationID = @ConsultationID"


                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@ConsultationID", txtConsultationID.Text)
                    cmd.Parameters.AddWithValue("@StudentPatientID", If(studentPatientID, DBNull.Value))
                    cmd.Parameters.AddWithValue("@EmployeePatientID", If(employeePatientID, DBNull.Value))
                    cmd.Parameters.AddWithValue("@VisitDate", DateTime.Now.Date)
                    cmd.Parameters.AddWithValue("@Diagnosis", txtDiagnosis.Text)
                    cmd.Parameters.AddWithValue("@Treatment", txtTreatment.Text)
                    cmd.Parameters.AddWithValue("@GradeSec", ComboGradeSec.Text)
                    cmd.Parameters.AddWithValue("@Height", height)
                    cmd.Parameters.AddWithValue("@Weight", weight)
                    cmd.Parameters.AddWithValue("@Temperature", temperature)
                    cmd.Parameters.AddWithValue("@BP", txtBP.Text)
                    cmd.Parameters.AddWithValue("@Note", txtConsultNotes.Text)
                    cmd.Parameters.AddWithValue("@AbdominalPain", If(status_AbdominalPain.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@Allergies", If(status_Allergies.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@Colds", If(status_Colds.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@Cough", If(status_Cough.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@DifficultyOfBreathing", If(status_DifficultyOfBreathing.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@Dysmenorrhea", If(status_Dysmenorrhea.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@Fever", If(status_fever.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@Headache", If(status_Headache.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@Toothache", If(status_Toothache.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@Wounds", If(status_Wounds.Checked, "✔", ""))
                    cmd.Parameters.AddWithValue("@CasesYear", comboCaseYear.Text)
                    cmd.Parameters.AddWithValue("@CaseDetails", txt_CaseDetails.Text)
                    cmd.Parameters.AddWithValue("@Severity", ComboSeverity.Text)
                    cmd.Parameters.AddWithValue("@ExaminedBy", txtExaminedBy.Text)

                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Consultation updated successfully!")

            ' Clear the text boxes and remove .00
            txtHeight.Text = height.ToString()
            txtWeight.Text = weight.ToString()
            txtTemperature.Text = temperature.ToString()

            ' Display a MessageBox asking if they want to refer the patient for further evaluation/treatment
            Dim result As DialogResult = MessageBox.Show("Would you like to refer this patient for further evaluation or treatment?",
                                         "Referral Confirmation",
                                         MessageBoxButtons.YesNo,
                                         MessageBoxIcon.Question)

            ' If the user clicks Yes, enable TabPage6 and navigate to it
            If result = DialogResult.Yes Then
                ' Ensure ParentFormPatientss is not Nothing
                If ParentFormPatientss Is Nothing Then
                    MessageBox.Show("Parent form is not set.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If

                ' Make sure TabPage6 exists
                If ParentFormPatientss.ViewProfileControl.TabPages.Count > 5 Then
                    ParentFormPatientss.ViewProfileControl.TabPages(5).Enabled = True
                    ParentFormPatientss.ViewProfileControl.SelectedTab = ParentFormPatientss.ViewProfileControl.TabPages(5)
                Else
                    ' TabPage6 doesn't exist, create it and enable it
                    Dim newTabPage As New TabPage("Referral")
                    ParentFormPatientss.ViewProfileControl.TabPages.Add(newTabPage)
                    ParentFormPatientss.ViewProfileControl.SelectedTab = newTabPage
                End If
            Else
                ' If No is clicked, keep TabPage6 disabled
                If ParentFormPatientss IsNot Nothing AndAlso ParentFormPatientss.ViewProfileControl.TabPages.Count > 5 Then
                    ParentFormPatientss.ViewProfileControl.TabPages(5).Enabled = False
                End If
            End If

        Catch ex As Exception
            MessageBox.Show("Error saving consultation: " & ex.Message)
        End Try
    End Sub


    Private Sub btn_DeleteConsultation_Click(sender As Object, e As EventArgs) Handles btn_DeleteConsultation.Click
        If MessageBox.Show("Are you sure you want to delete this consultation?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.No Then
            Return
        End If
        Try
            Using conn As New MySqlConnection(connectionString)
                conn.Open()
                Dim query As String = "DELETE FROM consultation WHERE consultationID = @ConsultationID"
                Dim cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@ConsultationID", txtConsultationID.Text)
                cmd.ExecuteNonQuery()
            End Using
            MessageBox.Show("Consultation deleted successfully!")
            ConsultationParentForm.ReloadData()
        Catch ex As Exception
            MessageBox.Show("Error deleting consultation: " & ex.Message)
        End Try
    End Sub

    Private Sub btn_ClearConsultation_Click(sender As Object, e As EventArgs) Handles btn_ClearConsultation.Click
        ' Clear all fields in the consultation form
        txtConsultationID.Clear()
        txtHeight.Clear()
        txtWeight.Clear()
        txtTemperature.Clear()
        txtBP.Clear()
        txtDiagnosis.Clear()
        txtTreatment.Clear()
        txtConsultNotes.Clear()
        status_AbdominalPain.Checked = False
        status_Allergies.Checked = False
        status_Colds.Checked = False
        status_Cough.Checked = False
        status_DifficultyOfBreathing.Checked = False
        status_Dysmenorrhea.Checked = False
        status_fever.Checked = False
        status_Headache.Checked = False
        status_Toothache.Checked = False
        status_Wounds.Checked = False
        txtExaminedBy.Clear()
        ComboGradeSec.SelectedIndex = -1
        comboCaseYear.SelectedIndex = -1 ' Clears the combo box selection
        DateConsult.Value = DateTime.Now ' Reset to current date
        txt_CaseDetails.Clear()
        ComboSeverity.SelectedIndex = -1
    End Sub

    Public Sub SetDefaultValues()
        ' Set default values for the consultation form fields
        txtConsultationID.Text = ""
        txtpatientID.Text = ""
        txtHeight.Text = ""
        txtWeight.Text = ""
        txtTemperature.Text = ""
        txtBP.Text = ""
        txtDiagnosis.Text = ""
        txtTreatment.Text = ""
        txtConsultNotes.Text = ""
        status_AbdominalPain.Checked = False
        status_Allergies.Checked = False
        status_Colds.Checked = False
        status_Cough.Checked = False
        status_DifficultyOfBreathing.Checked = False
        status_Dysmenorrhea.Checked = False
        status_fever.Checked = False
        status_Headache.Checked = False
        status_Toothache.Checked = False
        status_Wounds.Checked = False
        txtExaminedBy.Text = ""
        ComboGradeSec.SelectedIndex = -1 ' Clears the combo box selection
        comboCaseYear.SelectedIndex = -1 ' Clears the combo box selection
        DateConsult.Value = DateTime.Now ' Reset to current date
        txt_CaseDetails.Text = ""
        ComboSeverity.SelectedIndex = -1 ' Clears the combo box selection


    End Sub





    Private Sub LoadSearchResults(searchQuery As String)
        Dim query As String = "SELECT * FROM consultation 
                               WHERE StudentPatientID LIKE @search OR EmployeePatientID LIKE @search"

        Using conn As New MySqlConnection(connectionString)
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@search", "%" & searchQuery & "%")
                Try
                    conn.Open()
                    Dim adapter As New MySqlDataAdapter(cmd)
                    Dim table As New DataTable()
                    adapter.Fill(table)
                Catch ex As Exception
                    MessageBox.Show("Error searching consultation data: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub
    Private Sub btn_Treatment_Click(sender As Object, e As EventArgs) Handles btn_Treatment.Click
        ' Ensure the ParentFormPatientss is set
        If ParentFormPatientss Is Nothing Then
            MessageBox.Show("Parent form is not set.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim dgv As DataGridView = ParentFormPatientss.gdvPatientss

        If dgv.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a patient from the list before proceeding.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim selectedRow As DataGridViewRow = dgv.SelectedRows(0)
        Dim selectedID As String = Nothing

        ' Get ID from column "ID"
        If dgv.Columns.Contains("ID") Then
            selectedID = selectedRow.Cells("ID").Value?.ToString()
        Else
            MessageBox.Show("The DataGridView does not contain an 'ID' column. Unable to proceed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        If String.IsNullOrEmpty(selectedID) Then
            MessageBox.Show("Unable to retrieve the selected ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim query As String = "
        SELECT 
            c.GradeSec, 
            c.visitDate, 
            c.con_note,
            c.ExaminedBy
        FROM consultation c
        WHERE c.StudentPatientID = @ID OR c.EmployeePatientID = @ID;
    "

        Dim grade As String = ""
        Dim visitDate As String = ""
        Dim note As String = ""
        Dim examinedBy As String = ""

        Try
            Using conn As New MySqlConnection(connectionString)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@ID", selectedID)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            grade = If(IsDBNull(reader("GradeSec")), "", reader("GradeSec").ToString())
                            visitDate = If(IsDBNull(reader("visitDate")), "", reader("visitDate").ToString())
                            note = If(IsDBNull(reader("con_note")), "", reader("con_note").ToString())
                            examinedBy = If(IsDBNull(reader("ExaminedBy")), "", reader("ExaminedBy").ToString())
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show($"An error occurred while fetching data: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End Try

        Dim conInForm As New ConIn()

        ' Set PatientID
        conInForm.PatientID = selectedID

        ' Set patient name
        If dgv.Columns.Contains("LName") Then
            conInForm.lblLastName.Text = selectedRow.Cells("LName").Value?.ToString()
        End If
        If dgv.Columns.Contains("Mname") Then
            conInForm.lblMiddle.Text = selectedRow.Cells("Mname").Value?.ToString()
        End If
        If dgv.Columns.Contains("Fname") Then
            conInForm.lblName.Text = selectedRow.Cells("Fname").Value?.ToString()
        End If

        ' Fetch contact numbers from studentsprofile table
        Dim motherContact As String = ""
        Dim fatherContact As String = ""

        Try
            Using conn As New MySqlConnection(connectionString)
                conn.Open()
                Dim contactQuery As String = "
                SELECT MConNum, FConNum 
                FROM studentsprofile 
                WHERE PatientID = @PatientID
            "
                Using cmd As New MySqlCommand(contactQuery, conn)
                    cmd.Parameters.AddWithValue("@PatientID", selectedID)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            motherContact = If(IsDBNull(reader("MConNum")), "", reader("MConNum").ToString().Trim())
                            fatherContact = If(IsDBNull(reader("FConNum")), "", reader("FConNum").ToString().Trim())
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Failed to fetch contact numbers: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        ' Debug
        ' MessageBox.Show("Mother: " & motherContact & vbCrLf & "Father: " & fatherContact)

        ' Assign contact
        If Not String.IsNullOrWhiteSpace(motherContact) Then
            conInForm.FatherorMotherCnum.Text = motherContact
        ElseIf Not String.IsNullOrWhiteSpace(fatherContact) Then
            conInForm.FatherorMotherCnum.Text = fatherContact
        Else
            conInForm.FatherorMotherCnum.Text = "N/A"
        End If

        ' Set other labels
        conInForm.lblGrade.Text = grade
        conInForm.lblDate.Text = visitDate
        conInForm.lblNote.Text = note
        conInForm.lblNurse.Text = examinedBy

        ' Show form
        conInForm.ShowDialog()
    End Sub


    Private Sub btnReferral_Click(sender As Object, e As EventArgs) Handles btnReferral.Click
        ' Display a MessageBox asking if they want to refer the patient for further evaluation/treatment
        Dim result As DialogResult = MessageBox.Show("Would you like to refer this patient for further evaluation or treatment?",
                                             "Referral Confirmation",
                                             MessageBoxButtons.YesNo,
                                             MessageBoxIcon.Question)

        ' If the user clicks Yes, enable TabPage6 and navigate to it
        If result = DialogResult.Yes Then
            ' Ensure ParentFormPatientss is not Nothing
            If ParentFormPatientss Is Nothing Then
                MessageBox.Show("Parent form is not set.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            ' Make sure TabPage6 exists
            If ParentFormPatientss.ViewProfileControl.TabPages.Count > 5 Then
                ParentFormPatientss.ViewProfileControl.TabPages(5).Enabled = True
                ParentFormPatientss.ViewProfileControl.SelectedTab = ParentFormPatientss.ViewProfileControl.TabPages(5)
            Else
                ' TabPage6 doesn't exist, create it and enable it
                Dim newTabPage As New TabPage("Referral")
                ParentFormPatientss.ViewProfileControl.TabPages.Add(newTabPage)
                ParentFormPatientss.ViewProfileControl.SelectedTab = newTabPage
            End If
        Else
            ' If No is clicked, keep TabPage6 disabled
            If ParentFormPatientss IsNot Nothing AndAlso ParentFormPatientss.ViewProfileControl.TabPages.Count > 5 Then
                ParentFormPatientss.ViewProfileControl.TabPages(5).Enabled = False
            End If
        End If
    End Sub














    Public Property ParentFormPatientss As Formpatientss
    Private Sub txtpatientID_TextChanged(sender As Object, e As EventArgs) Handles txtpatientID.TextChanged
        AutoFillNurseInfo(txtpatientID.Text)

        Dim position As String = AutoFillEmployeePosition(txtpatientID.Text)
        If Not String.IsNullOrWhiteSpace(position) Then
            If Not ComboGradeSec.Items.Contains(position) Then
                ComboGradeSec.Items.Add(position)
            End If
            ComboGradeSec.SelectedItem = position
        Else
            ' If not employee, try fetching student grade
            Dim grade As String = AutoFillStudentGrade(txtpatientID.Text)
            If Not String.IsNullOrWhiteSpace(grade) Then
                If Not ComboGradeSec.Items.Contains(grade) Then
                    ComboGradeSec.Items.Add(grade)
                End If
                ComboGradeSec.SelectedItem = grade
            End If
        End If
    End Sub

    Private Sub FormConsultation_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtpatientID.Text = PatientID
        LoadConsultationData()
        AutoFillNurseInfo(txtpatientID.Text) ' Automatically fill the nurse info
        AutoFillEmployeePosition(txtpatientID.Text) ' Automatically fill the employee position

        Dim currentYear As Integer = DateTime.Now.Year
        Dim nextYear As Integer = currentYear + 1
        comboCaseYear.Text = $"{currentYear}-{nextYear}"
    End Sub

    Private Sub ComboGradeSec_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboGradeSec.SelectedIndexChanged
        AutoFillStudentGrade(PatientID)
        AutoFillEmployeePosition(PatientID)
    End Sub


    Public Sub UpdateConsultationDetails(reader As MySqlDataReader)
        ' Update Patient ID based on Student or Employee
        txtpatientID.Text = If(reader("StudentPatientID") IsNot DBNull.Value, reader("StudentPatientID").ToString(), reader("EmployeePatientID").ToString())
        ' Basic consultation info
        txtConsultationID.Text = reader("consultationID").ToString()
        txtDiagnosis.Text = reader("diagnosis").ToString()
        txtTreatment.Text = reader("treatment").ToString()
        txtHeight.Text = reader("con_height").ToString()
        txtWeight.Text = reader("con_weight").ToString()
        txtTemperature.Text = reader("con_temperature").ToString()
        txtBP.Text = reader("con_bp").ToString()


        txtConsultNotes.Text = reader("con_note").ToString()
        comboCaseYear.Text = reader("CasesYear").ToString()
        ComboSeverity.Text = reader("Severity").ToString()
        txt_CaseDetails.Text = reader("CaseDetails").ToString()
        ComboGradeSec.Text = reader("GradeSec").ToString()

        ' Checkboxes
        status_AbdominalPain.Checked = reader("AbdominalPain").ToString() = "✔"
        status_Allergies.Checked = reader("Allergies").ToString() = "✔"
        status_Colds.Checked = reader("Colds").ToString() = "✔"
        status_Cough.Checked = reader("Cough").ToString() = "✔"
        status_DifficultyOfBreathing.Checked = reader("DifficultyOfBreathing").ToString() = "✔"
        status_Dysmenorrhea.Checked = reader("Dysmenorrhea").ToString() = "✔"
        status_fever.Checked = reader("Fever").ToString() = "✔"
        status_Headache.Checked = reader("Headache").ToString() = "✔"
        status_Toothache.Checked = reader("Toothache").ToString() = "✔"
        status_Wounds.Checked = reader("Wounds").ToString() = "✔"

        ' ExaminedBy handling

        ' visitDate handling
        If reader.IsDBNull(reader.GetOrdinal("visitDate")) Then
            DateConsult.Text = ""
        Else
            Dim visitDateString As String = reader("visitDate").ToString().Trim()
            Dim visitDate As DateTime
            If DateTime.TryParse(visitDateString, visitDate) Then
                DateConsult.Text = visitDate.ToString("dd/MM/yyyy")
            Else
                MessageBox.Show("Invalid visit date format: " & visitDateString)
                DateConsult.Text = ""
            End If
        End If

        Dim gradeSecValue As String = reader("GradeSec").ToString().Trim()

        If Not String.IsNullOrWhiteSpace(gradeSecValue) Then
            ComboGradeSec.Text = gradeSecValue
        Else
            ' Check if it's a student
            If Not String.IsNullOrWhiteSpace(reader("StudentPatientID").ToString()) Then
                Dim fetchedGrade As String = AutoFillStudentGrade(txtpatientID.Text)
                If Not String.IsNullOrWhiteSpace(fetchedGrade) Then
                    If Not ComboGradeSec.Items.Contains(fetchedGrade) Then
                        ComboGradeSec.Items.Add(fetchedGrade)
                    End If
                    ComboGradeSec.Text = fetchedGrade
                End If
            ElseIf Not String.IsNullOrWhiteSpace(reader("EmployeePatientID").ToString()) Then
                ' It's an employee
                Dim fetchedPosition As String = AutoFillEmployeePosition(txtpatientID.Text)
                If Not String.IsNullOrWhiteSpace(fetchedPosition) Then
                    If Not ComboGradeSec.Items.Contains(fetchedPosition) Then
                        ComboGradeSec.Items.Add(fetchedPosition)
                    End If
                    ComboGradeSec.Text = fetchedPosition
                End If
            End If
        End If

        Dim examinedBy As String = reader("ExaminedBy").ToString().Trim()
        If Not String.IsNullOrWhiteSpace(examinedBy) Then
            txtExaminedBy.Text = examinedBy
        Else
            ' Fetch automatically if empty
            AutoFillNurseInfo(txtpatientID.Text)
        End If

    End Sub
    Public Function AutoFillStudentGrade(studentPatientID As String) As String
        Dim latestGrade As String = String.Empty

        Using Mysqlconn As New MySqlConnection(connectionString)
            Dim query As String = "SELECT bmi, bmi2, bmi3, bmi4, bmi5, grade, grade2, grade3, grade4, grade5 FROM generalsurvey WHERE StudentPatientID = @StudentPatientID"
            Try
                Mysqlconn.Open()
                Using cmd As New MySqlCommand(query, Mysqlconn)
                    cmd.Parameters.AddWithValue("@StudentPatientID", studentPatientID)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            ' Check bmi5 → bmi
                            For i As Integer = 5 To 1 Step -1
                                Dim bmiCol As String = If(i = 1, "bmi", "bmi" & i.ToString())
                                Dim gradeCol As String = If(i = 1, "grade", "grade" & i.ToString())

                                If Not reader.IsDBNull(reader.GetOrdinal(bmiCol)) Then
                                    Dim bmiValue As String = reader(bmiCol).ToString().Trim()
                                    If Not String.IsNullOrWhiteSpace(bmiValue) Then
                                        ' BMI exists, now get the corresponding grade
                                        If Not reader.IsDBNull(reader.GetOrdinal(gradeCol)) Then
                                            Dim gradeValue As String = reader(gradeCol).ToString().Trim()
                                            If Not String.IsNullOrWhiteSpace(gradeValue) Then
                                                latestGrade = gradeValue
                                                Exit For
                                            End If
                                        End If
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









    Public Sub AutoFillNurseInfo(patientID As String)
        Using Mysqlconn As New MySqlConnection(connectionString)
            Dim query As String = "SELECT ExaminedBy FROM Consultation WHERE StudentPatientID = @PatientID OR EmployeePatientID = @PatientID"
            Try
                Mysqlconn.Open()
                Using cmd As New MySqlCommand(query, Mysqlconn)
                    cmd.Parameters.AddWithValue("@PatientID", patientID)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Dim dbExaminedBy As String = reader("ExaminedBy").ToString()
                            If String.IsNullOrWhiteSpace(dbExaminedBy) Then
                                FetchLoggedInUserInfo() ' Assume this sets txtExaminedBy
                            Else
                                txtExaminedBy.Text = dbExaminedBy
                            End If
                        Else
                            ' No record found, fallback to nurse info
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
                Dim COMMAND As New MySqlCommand(query, Mysqlconn)
                COMMAND.Parameters.AddWithValue("@Username", UserSession.LoggedInUsername)

                Using READER As MySqlDataReader = COMMAND.ExecuteReader()
                    If READER.Read() Then
                        Dim fname As String = READER("Nurse_fName").ToString()
                        Dim mname As String = READER("Nurse_mName").ToString()
                        Dim lname As String = READER("Nurse_lName").ToString()

                        txtExaminedBy.Text = $"{fname} {mname} {lname}".Trim()
                    Else
                        txtExaminedBy.Text = UserSession.LoggedInUsername
                    End If
                End Using
            Catch ex As Exception
                MessageBox.Show("Error fetching nurse full name: " & ex.Message)
            End Try
        End Using
    End Sub

    Public Function AutoFillEmployeePosition(patientID As String) As String
        Dim position As String = String.Empty

        Using Mysqlconn As New MySqlConnection(connectionString)
            Dim query As String = "SELECT Position FROM employeeprofile WHERE patientID = @PatientID"
            Try
                Mysqlconn.Open()
                Using cmd As New MySqlCommand(query, Mysqlconn)
                    cmd.Parameters.AddWithValue("@PatientID", patientID)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            position = reader("Position").ToString().Trim()
                        End If
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Error fetching employee position: " & ex.Message)
            End Try
        End Using

        Return position
    End Function








    Private Sub comboCaseYear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles comboCaseYear.SelectedIndexChanged

        Dim currentDate As Date = DateTime.Now
        Dim schoolYearStart As Integer

        If currentDate.Month >= 6 Then
            schoolYearStart = currentDate.Year
        Else
            schoolYearStart = currentDate.Year - 1
        End If

        Dim schoolYearEnd As Integer = schoolYearStart + 1
        comboCaseYear.Text = $"{schoolYearStart}-{schoolYearEnd}"
    End Sub

    Private Sub txtConsultationID_TextChanged(sender As Object, e As EventArgs) Handles txtConsultationID.TextChanged
        AutoFillStudentGrade(PatientID)
        AutoFillEmployeePosition(PatientID)
    End Sub










    'txtConsultationID
    'txtpatientID
    'txtHeight
    'txtWeight
    'txtTemperature
    'txtBP
    'txtDiagnosis
    'txtTreatment
    'txtConsultNotes
    'status_AbdominalPain
    'status_Allergies
    'status_Colds
    'status_Cough
    'status_DifficultyOfBreathing
    'status_Dysmenorrhea
    'status_fever
    'status_Headache
    'status_Toothache
    'status_Wounds
    'comboCaseYear
    'txtGradeSec


End Class
