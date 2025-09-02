Imports System.ComponentModel
Imports System.Diagnostics.Contracts
Imports System.Security.Cryptography
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel
Imports Azure
Imports Microsoft.VisualBasic.ApplicationServices
Imports MySql.Data.MySqlClient

Public Class Referral
    Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy;Max Pool Size=1000000"
    Private _referralParentForm As Formpatientss





    Public Property ReferralParentForm As Formpatientss
        Get
            Return _referralParentForm
        End Get
        Set(value As Formpatientss)
            _referralParentForm = value
        End Set
    End Property



    Public Property PatientID As String
        Get
            Return txtPatientID.Text
        End Get
        Set(value As String)
            txtPatientID.Text = value
        End Set
    End Property



    Private Sub LoadReferralData()
        If String.IsNullOrWhiteSpace(txtPatientID.Text) Then Return

        Dim query As String = "SELECT * FROM Referral WHERE StudentPatientID = @PatientID OR EmployeePatientID = @PatientID ORDER BY ReferralID DESC LIMIT 1"
        Using conn As New MySqlConnection(connectionString)
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@PatientID", txtPatientID.Text.Trim())
                Try
                    conn.Open()
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            UpdateReferralDetails(reader)
                        End If
                    End Using
                Catch ex As Exception
                    MessageBox.Show("Error loading referral data: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub
    Private Function ExecuteScalar(query As String, parameters As Dictionary(Of String, Object)) As Object
        Using conn As New MySqlConnection(connectionString)
            Using cmd As New MySqlCommand(query, conn)
                For Each param In parameters
                    cmd.Parameters.AddWithValue(param.Key, param.Value)
                Next
                conn.Open()
                Return cmd.ExecuteScalar()
            End Using
        End Using
    End Function

    Private Function SafeGetString(value As Object) As String
        If IsDBNull(value) Then
            Return String.Empty
        Else
            Return value.ToString()
        End If
    End Function
    Private Function SafeGetInt(value As Object) As Integer
        If IsDBNull(value) Then
            Return 0
        Else
            Return Convert.ToInt32(value)
        End If
    End Function
    Private Function IsValidEmployeeID(employeeID As String) As Boolean
        Dim query As String = "SELECT COUNT(*) FROM employeeprofile WHERE patientID = @patientID"
        Dim parameters As New Dictionary(Of String, Object) From {
            {"@patientID", employeeID}
        }
        Return Convert.ToInt32(ExecuteScalar(query, parameters)) > 0
    End Function

    Private Function IsValidStudentID(studentID As String) As Boolean
        Dim query As String = "SELECT COUNT(*) FROM studentsprofile WHERE patientID = @patientID"
        Dim parameters As New Dictionary(Of String, Object) From {
            {"@patientID", studentID}
        }
        Return Convert.ToInt32(ExecuteScalar(query, parameters)) > 0
    End Function

    Private Function IsValidConsultationID(consultationID As Integer) As Boolean
        Dim query As String = "SELECT COUNT(*) FROM consultation WHERE ConsultationID = @consultationID"
        Dim parameters As New Dictionary(Of String, Object) From {
            {"@consultationID", consultationID}
        }
        Return Convert.ToInt32(ExecuteScalar(query, parameters)) > 0
    End Function

    Private Function IsValidUserID(userID As Integer) As Boolean
        Dim query As String = "SELECT COUNT(*) FROM user WHERE userID = @userID"
        Dim parameters As New Dictionary(Of String, Object) From {
            {"@userID", userID}
        }
        Return Convert.ToInt32(ExecuteScalar(query, parameters)) > 0
    End Function

    Private Function IsDuplicateReferral(patientID As String) As Boolean
        Dim query As String = "SELECT COUNT(*) FROM referral WHERE StudentPatientID = @patientID OR EmployeePatientID = @patientID"
        Dim parameters As New Dictionary(Of String, Object) From {
        {"@patientID", patientID}
    }
        Return Convert.ToInt32(ExecuteScalar(query, parameters)) > 0
    End Function


    Private Sub btn_SaveReferral_Click(sender As Object, e As EventArgs) Handles btn_SaveReferral.Click
        Try
            Dim result As DialogResult = MessageBox.Show("Are you sure you want to save this referral?", "Save Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.No Then Return

            If String.IsNullOrWhiteSpace(txtPatientID.Text) Then
                MessageBox.Show("Please enter a Patient ID.")
                Return
            End If

            If IsDuplicateReferral(txtPatientID.Text) Then
                MessageBox.Show("A referral with this Patient ID already exists.")
                Return
            End If

            Dim employeePatientID As String = Nothing
            Dim studentPatientID As String = Nothing
            If IsValidEmployeeID(txtPatientID.Text) Then
                employeePatientID = txtPatientID.Text
            ElseIf IsValidStudentID(txtPatientID.Text) Then
                studentPatientID = txtPatientID.Text
            Else
                MessageBox.Show("Invalid Patient ID. Please enter a valid Employee or Student ID.")
                Return
            End If

            Using conn As New MySqlConnection(connectionString)
                conn.Open()
                Dim query As String = "INSERT INTO referral (ConsultationID, StudentPatientID, EmployeePatientID, UserID, DateOfReferral, `For`, NurseName, PatientName, Age, Gender, ChiefComplaint, Impression, DateOfDisposition, NotAccepted, HospitalAdmission, OPDTreatment, ERTreatment, Others, Remarks) " &
"VALUES (@ConsultationID, @StudentPatientID, @EmployeePatientID, @UserID, @DateOfReferral, @For, @NurseName, @PatientName, @Age, @Gender, @ChiefComplaint, @Impression, @DateOfDisposition, @NotAccepted, @HospitalAdmission, @OPDTreatment, @ERTreatment, @Others, @Remarks)"
                Dim cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@UserID", UserID.Text)
                cmd.Parameters.AddWithValue("@ConsultationID", txtConsultationID.Text)
                cmd.Parameters.AddWithValue("@StudentPatientID", If(String.IsNullOrWhiteSpace(studentPatientID), DBNull.Value, studentPatientID))
                cmd.Parameters.AddWithValue("@EmployeePatientID", If(String.IsNullOrWhiteSpace(employeePatientID), DBNull.Value, employeePatientID))
                cmd.Parameters.AddWithValue("@DateOfReferral", date_ReferralDate.Value)
                cmd.Parameters.AddWithValue("@For", txt_For.Text)
                cmd.Parameters.AddWithValue("@PatientName", txt_PatientName.Text)
                cmd.Parameters.AddWithValue("@Age", txt_Age.Text)
                cmd.Parameters.AddWithValue("@NurseName", txt_Nurse.Text)
                cmd.Parameters.AddWithValue("@Gender", combo_Gender.Text)
                cmd.Parameters.AddWithValue("@ChiefComplaint", txt_ChiefComplaint.Text)
                cmd.Parameters.AddWithValue("@Impression", txt_Impression.Text)
                cmd.Parameters.AddWithValue("@DateOfDisposition", date_DateDiscomposition.Value)
                cmd.Parameters.AddWithValue("@NotAccepted", If(status_NotAccepted.Checked, "✔", ""))
                cmd.Parameters.AddWithValue("@HospitalAdmission", If(status_HospitalAdmission.Checked, "✔", ""))
                cmd.Parameters.AddWithValue("@OPDTreatment", If(status_OPDTreatment.Checked, "✔", ""))
                cmd.Parameters.AddWithValue("@ERTreatment", If(status_ERTreatment.Checked, "✔", ""))
                cmd.Parameters.AddWithValue("@Others", txt_Others.Text)
                cmd.Parameters.AddWithValue("@Remarks", txt_Remarks.Text)
                cmd.ExecuteNonQuery()
                MessageBox.Show("Referral information saved successfully!")

            End Using
        Catch ex As MySqlException
            MessageBox.Show("MySQL Error: " & ex.Message & " (Error Code: " & ex.Number & ")")
        Catch ex As Exception
            MessageBox.Show("Error saving referral information: " & ex.Message)
        End Try
    End Sub

    Private Sub btn_UpdateReferral_Click(sender As Object, e As EventArgs) Handles btn_UpdateReferral.Click
        Try
            Dim result As DialogResult = MessageBox.Show("Are you sure you want to update this referral?", "Update Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.No Then Return

            If String.IsNullOrWhiteSpace(txt_ReferralID.Text) Then
                MessageBox.Show("Please select a referral to update.")
                Return
            End If

            Dim employeePatientID As String = Nothing
            Dim studentPatientID As String = Nothing

            If IsValidEmployeeID(txtPatientID.Text) Then
                employeePatientID = txtPatientID.Text
            ElseIf IsValidStudentID(txtPatientID.Text) Then
                studentPatientID = txtPatientID.Text
            Else
                MessageBox.Show("Invalid Patient ID. Please provide a valid Employee or Student ID.")
                Return
            End If

            Using conn As New MySqlConnection(connectionString)
                conn.Open()
                Dim query As String = "UPDATE referral SET StudentPatientID = @StudentPatientID, EmployeePatientID = @EmployeePatientID, ConsultationID = @ConsultationID, UserID = @UserID, DateOfReferral = @DateOfReferral, `For` = @For, NurseName = @NurseName, PatientName = @PatientName, Age = @Age, Gender = @Gender, ChiefComplaint = @ChiefComplaint, Impression = @Impression, DateOfDisposition = @DateOfDisposition, NotAccepted = @NotAccepted, HospitalAdmission = @HospitalAdmission, OPDTreatment = @OPDTreatment, ERTreatment = @ERTreatment, Others = @Others, Remarks = @Remarks " &
                    "WHERE ReferralID = @ReferralID"

                Dim cmd As New MySqlCommand(query, conn)

                cmd.Parameters.AddWithValue("@ConsultationID", txtConsultationID.Text)
                cmd.Parameters.AddWithValue("@UserID", UserID.Text)
                cmd.Parameters.AddWithValue("@ReferralID", txt_ReferralID.Text)
                cmd.Parameters.AddWithValue("@StudentPatientID", If(studentPatientID, DBNull.Value))
                cmd.Parameters.AddWithValue("@EmployeePatientID", If(employeePatientID, DBNull.Value))
                cmd.Parameters.AddWithValue("@DateOfReferral", date_ReferralDate.Value)

                cmd.Parameters.AddWithValue("@For", txt_For.Text)
                cmd.Parameters.AddWithValue("@PatientName", txt_PatientName.Text)
                cmd.Parameters.AddWithValue("@Age", txt_Age.Text)
                cmd.Parameters.AddWithValue("@NurseName", txt_Nurse.Text)
                cmd.Parameters.AddWithValue("@Gender", combo_Gender.Text)
                cmd.Parameters.AddWithValue("@ChiefComplaint", txt_ChiefComplaint.Text)
                cmd.Parameters.AddWithValue("@Impression", txt_Impression.Text)
                cmd.Parameters.AddWithValue("@DateOfDisposition", date_DateDiscomposition.Value)
                cmd.Parameters.AddWithValue("@NotAccepted", If(status_NotAccepted.Checked, "✔", ""))
                cmd.Parameters.AddWithValue("@HospitalAdmission", If(status_HospitalAdmission.Checked, "✔", ""))
                cmd.Parameters.AddWithValue("@OPDTreatment", If(status_OPDTreatment.Checked, "✔", ""))
                cmd.Parameters.AddWithValue("@ERTreatment", If(status_ERTreatment.Checked, "✔", ""))
                cmd.Parameters.AddWithValue("@Others", txt_Others.Text)
                cmd.Parameters.AddWithValue("@Remarks", txt_Remarks.Text)

                cmd.ExecuteNonQuery()
                MessageBox.Show("Referral updated successfully!")

            End Using
        Catch ex As Exception
            MessageBox.Show("Error updating referral: " & ex.Message)
        End Try
    End Sub


    Private Sub btn_DeleteReferral_Click(sender As Object, e As EventArgs) Handles btn_DeleteReferral.Click
        Try
            If MessageBox.Show("Are you sure you want to delete this referral?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                Dim query As String = "DELETE FROM referral WHERE ReferralID = @ReferralID"
                Dim parameters As New Dictionary(Of String, Object) From {
                    {"@ReferralID", txt_ReferralID.Text}
                }
                ExecuteNonQuery(query, parameters)
                MessageBox.Show("Referral deleted successfully!")
                ReferralParentForm.ReloadData()
            End If
        Catch ex As Exception
            MessageBox.Show("Error deleting referral: " & ex.Message)
        End Try
    End Sub
    Private Sub ExecuteNonQuery(query As String, parameters As Dictionary(Of String, Object))
        Using conn As New MySqlConnection(connectionString)
            Using cmd As New MySqlCommand(query, conn)
                For Each param In parameters
                    cmd.Parameters.AddWithValue(param.Key, param.Value)
                Next
                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub


    Private Sub btn_ClearReferral_Click(sender As Object, e As EventArgs) Handles btn_ClearReferral.Click
        txt_ReferralID.Clear()
        txtConsultationID.Clear()
        UserID.Clear()
        txt_For.Clear()
        txt_PatientName.Clear()
        txt_Nurse.Clear()
        txt_Age.Clear()
        combo_Gender.SelectedIndex = -1
        txt_ChiefComplaint.Clear()
        txt_Impression.Clear()
        txt_Others.Clear()
        txt_Remarks.Clear()
        status_NotAccepted.Checked = False
        status_HospitalAdmission.Checked = False
        status_OPDTreatment.Checked = False
        status_ERTreatment.Checked = False
        date_ReferralDate.Value = DateTime.Now
        date_DateDiscomposition.Value = DateTime.Now
    End Sub


    Public Sub SetDefaultValues()
        txt_ReferralID.Text = ""
        txtPatientID.Text = ""
        txtConsultationID.Text = ""
        UserID.Text = ""
        txt_For.Text = ""
        txt_PatientName.Text = ""
        txt_Nurse.Text = ""
        txt_Age.Text = ""
        combo_Gender.SelectedIndex = -1
        txt_ChiefComplaint.Text = ""
        txt_Impression.Text = ""
        txt_Others.Text = ""
        txt_Remarks.Text = ""
        status_NotAccepted.Checked = False
        status_HospitalAdmission.Checked = False
        status_OPDTreatment.Checked = False
        status_ERTreatment.Checked = False
        date_ReferralDate.Value = DateTime.Now
        date_DateDiscomposition.Value = DateTime.Now
    End Sub

    Private Sub LoadReferralSearchResults(searchQuery As String)
        Dim query As String = "SELECT * FROM referral WHERE StudentPatientID LIKE @search OR EmployeePatientID LIKE @search"
        Dim parameters As New Dictionary(Of String, Object) From {
            {"@search", "%" & searchQuery & "%"}
        }
        Using conn As New MySqlConnection(connectionString)
            Using cmd As New MySqlCommand(query, conn)
                For Each param In parameters
                    cmd.Parameters.AddWithValue(param.Key, param.Value)
                Next
                Try
                    conn.Open()
                    Dim adapter As New MySqlDataAdapter(cmd)
                    Dim table As New DataTable()
                    adapter.Fill(table)
                Catch ex As Exception
                    MessageBox.Show("Error searching referral data: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub



    Private Sub FormReferral_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtPatientID.Text = PatientID
        LoadReferralData()
        AutoFillNurseInfo(UserID.Text)
        AutoFillNurseInfoConsultation(txtConsultationID.Text)
        AutoFillNurse(PatientID)
        txt_PatientName.Text = AutoFillName(PatientID)
        txt_Age.Text = AutoFillAge(PatientID)
        combo_Gender.Text = AutoFillGender(PatientID)
        AutoFillAge(PatientID)
    End Sub

    Public Sub UpdateReferralDetails(reader As MySqlDataReader)
        If reader("StudentPatientID") IsNot DBNull.Value Then
            txtPatientID.Text = reader("StudentPatientID").ToString()
        ElseIf reader("EmployeePatientID") IsNot DBNull.Value Then
            txtPatientID.Text = reader("EmployeePatientID").ToString()
        End If



        FetchConsultationID(txtPatientID.Text)
        txt_For.Text = reader("For").ToString()
        txt_ReferralID.Text = reader("ReferralID").ToString()
        txtConsultationID.Text = reader("ConsultationID").ToString()


        If reader.IsDBNull(reader.GetOrdinal("DateOfReferral")) Then
            date_ReferralDate.Text = String.Empty
        Else
            Dim doReferralString As String = reader("DateOfReferral").ToString().Trim()
            If DateTime.TryParse(doReferralString, Nothing) Then
                date_ReferralDate.Text = Convert.ToDateTime(doReferralString).ToString("dd/MM/yyyy")
            Else
                date_ReferralDate.Text = String.Empty
            End If
        End If

        txt_ChiefComplaint.Text = reader("ChiefComplaint").ToString()
        txt_Impression.Text = reader("Impression").ToString()


        If reader.IsDBNull(reader.GetOrdinal("DateOfDisposition")) Then
            date_DateDiscomposition.Text = String.Empty
        Else
            Dim doDiscompositionString As String = reader("DateOfDisposition").ToString().Trim()
            If DateTime.TryParse(doDiscompositionString, Nothing) Then
                date_DateDiscomposition.Text = Convert.ToDateTime(doDiscompositionString).ToString("dd/MM/yyyy")
            Else
                date_DateDiscomposition.Text = String.Empty
            End If
        End If

        status_NotAccepted.Checked = (reader("NotAccepted").ToString() = "✔")
        status_HospitalAdmission.Checked = (reader("HospitalAdmission").ToString() = "✔")
        status_OPDTreatment.Checked = (reader("OPDTreatment").ToString() = "✔")
        status_ERTreatment.Checked = (reader("ERTreatment").ToString() = "✔")

        txt_Others.Text = reader("Others").ToString()
        txt_Remarks.Text = reader("Remarks").ToString()

        AutoFillNurseInfo(txtPatientID.Text)
        AutoFillNurseInfoConsultation(txtPatientID.Text)


        Dim Nurse As String = reader("NurseName").ToString().Trim()
        txt_Nurse.Text = If(String.IsNullOrWhiteSpace(Nurse), UserSession.LoggedInUsername, Nurse)

        combo_Gender.Text = AutoFillGender(txtPatientID.Text)
        txt_PatientName.Text = AutoFillName(txtPatientID.Text)
        txt_Age.Text = AutoFillAge(txtPatientID.Text)
    End Sub



    'AGE
    Private Function AutoFillAge(patientID As String) As String
        Dim Age As String = String.Empty

        Try
            Using conn As MySqlConnection = GetOpenConnection()

                ' Try Studentsprofile
                Dim cmd1 As New MySqlCommand("SELECT Age FROM Studentsprofile WHERE PatientID = @PatientID LIMIT 1", conn)
                cmd1.Parameters.AddWithValue("@PatientID", patientID)
                Dim result = cmd1.ExecuteScalar()
                If result IsNot Nothing Then
                    Age = result.ToString().Trim()
                    txt_Age.Text = Age
                    Return Age
                End If

                ' Try Employeeprofile
                Dim cmd2 As New MySqlCommand("SELECT eAge FROM Employeeprofile WHERE PatientID = @PatientID LIMIT 1", conn)
                cmd2.Parameters.AddWithValue("@PatientID", patientID)
                result = cmd2.ExecuteScalar()
                If result IsNot Nothing Then
                    Age = result.ToString().Trim()
                    txt_Age.Text = Age
                    Return Age
                End If

                ' Fallback to Referral
                Dim cmd3 As New MySqlCommand("SELECT Age FROM Referral WHERE StudentPatientID = @PatientID OR EmployeePatientID = @PatientID", conn)
                cmd3.Parameters.AddWithValue("@PatientID", patientID)
                Using reader = cmd3.ExecuteReader()
                    If reader.Read() Then
                        Age = reader("Age").ToString().Trim()
                        txt_Age.Text = Age
                    End If
                End Using

            End Using
        Catch ex As Exception
            MessageBox.Show("Error fetching Age: " & ex.Message)
        End Try

        Return Age
    End Function

    Private Function FetchAge(patientID As String) As String
        Dim Age As String = String.Empty

        ' Open a single connection to execute all queries
        Using Mysqlconn As New MySqlConnection(connectionString)
            Try
                Mysqlconn.Open()

                ' First try fetching from Studentsprofile
                Dim query1 As String = "SELECT Age FROM Studentsprofile WHERE PatientID = @PatientID LIMIT 1"
                Using cmd1 As New MySqlCommand(query1, Mysqlconn)
                    cmd1.Parameters.AddWithValue("@PatientID", patientID)
                    Dim result = cmd1.ExecuteScalar()
                    If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                        Age = result.ToString().Trim()
                        If Age <> "" Then
                            txt_Age.Text = Age
                            Return Age
                        End If
                    End If
                End Using

                ' If not found, try from Employeeprofile
                Dim query2 As String = "SELECT eAge FROM Employeeprofile WHERE PatientID = @PatientID LIMIT 1"
                Using cmd2 As New MySqlCommand(query2, Mysqlconn)
                    cmd2.Parameters.AddWithValue("@PatientID", patientID)
                    Dim result = cmd2.ExecuteScalar()
                    If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                        Age = result.ToString().Trim()
                        txt_Age.Text = Age
                    End If
                End Using

            Catch ex As Exception
                MessageBox.Show("Error fetching Age: " & ex.Message)
            End Try
        End Using

        Return Age
    End Function







    'PATIENT NAME
    Private Function AutoFillName(patientID As String) As String
        Dim PatientName As String = FetchName(patientID)
        If Not String.IsNullOrWhiteSpace(PatientName) Then
            txt_PatientName.Text = PatientName
            Return PatientName
        End If

        Dim query As String = "SELECT PatientName FROM Referral WHERE StudentPatientID = @PatientID OR EmployeePatientID = @PatientID"
        Dim parameters As New Dictionary(Of String, Object) From {
            {"@PatientID", patientID}
        }
        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    For Each param In parameters
                        cmd.Parameters.AddWithValue(param.Key, param.Value)
                    Next
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            PatientName = reader("PatientName").ToString().Trim()
                            txt_PatientName.Text = PatientName
                        End If
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Error fetching PatientName from Referral: " & ex.Message)
            End Try
        End Using
        Return PatientName
    End Function


    Private Function FetchName(patientID As String) As String
        Dim PatientName As String = String.Empty
        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()
                Dim query1 As String = "SELECT Fname, Mname, Lname FROM Studentsprofile WHERE PatientID = @PatientID LIMIT 1"
                Using cmd1 As New MySqlCommand(query1, conn)
                    cmd1.Parameters.AddWithValue("@PatientID", patientID)
                    Using reader As MySqlDataReader = cmd1.ExecuteReader()
                        If reader.Read() Then
                            PatientName = $"{reader("Fname").ToString().Trim()} {reader("Mname").ToString().Trim()} {reader("Lname").ToString().Trim()}"
                            Return PatientName
                        End If
                    End Using
                End Using

                Dim query2 As String = "SELECT eFname, eMname, eLname FROM Employeeprofile WHERE PatientID = @PatientID LIMIT 1"
                Using cmd2 As New MySqlCommand(query2, conn)
                    cmd2.Parameters.AddWithValue("@PatientID", patientID)
                    Using reader As MySqlDataReader = cmd2.ExecuteReader()
                        If reader.Read() Then
                            PatientName = $"{reader("eFname").ToString().Trim()} {reader("eMname").ToString().Trim()} {reader("eLname").ToString().Trim()}"
                            Return PatientName
                        End If
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Error fetching Patient Name: " & ex.Message)
            End Try
        End Using
        Return PatientName
    End Function





    'GENDER
    Private Function AutoFillGender(patientID As String) As String
        Dim gender As String = FetchGender(patientID)
        If Not String.IsNullOrWhiteSpace(gender) Then
            combo_Gender.Text = gender
            Return gender
        End If

        Dim query As String = "SELECT Gender FROM Referral WHERE StudentPatientID = @PatientID OR EmployeePatientID = @PatientID"
        Dim parameters As New Dictionary(Of String, Object) From {
            {"@PatientID", patientID}
        }
        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    For Each param In parameters
                        cmd.Parameters.AddWithValue(param.Key, param.Value)
                    Next
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            gender = reader("Gender").ToString().Trim()
                            combo_Gender.Text = gender
                        End If
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Error fetching gender from Referral: " & ex.Message)
            End Try
        End Using
        Return gender
    End Function


    Private Function FetchGender(patientID As String) As String
        Dim gender As String = String.Empty
        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()
                Dim query1 As String = "SELECT Gender FROM Studentsprofile WHERE PatientID = @PatientID LIMIT 1"
                Using cmd1 As New MySqlCommand(query1, conn)
                    cmd1.Parameters.AddWithValue("@PatientID", patientID)
                    Dim result = cmd1.ExecuteScalar()
                    If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                        gender = result.ToString().Trim()
                        If gender <> "" Then
                            combo_Gender.Text = gender
                            Return gender
                        End If
                    End If
                End Using

                Dim query2 As String = "SELECT eGender FROM Employeeprofile WHERE PatientID = @PatientID LIMIT 1"
                Using cmd2 As New MySqlCommand(query2, conn)
                    cmd2.Parameters.AddWithValue("@PatientID", patientID)
                    Dim result = cmd2.ExecuteScalar()
                    If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                        gender = result.ToString().Trim()
                        combo_Gender.Text = gender
                    End If
                End Using
            Catch ex As Exception
                MessageBox.Show("Error fetching gender: " & ex.Message)
            End Try
        End Using
        Return gender
    End Function





    ''NURSE NAME
    Private Sub AutoFillNurse(patientID As String)
        Dim query As String = "SELECT NurseName FROM Referral WHERE StudentPatientID = @PatientID OR EmployeePatientID = @PatientID"
        Dim parameters As New Dictionary(Of String, Object) From {
            {"@PatientID", patientID}
        }
        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    For Each param In parameters
                        cmd.Parameters.AddWithValue(param.Key, param.Value)
                    Next
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Dim NurseName As String = reader("NurseName").ToString()
                            If String.IsNullOrWhiteSpace(NurseName) Then
                                FetchConsultationNurse()
                            Else
                                txt_Nurse.Text = NurseName
                            End If
                        Else
                            FetchConsultationNurse()
                        End If
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Error checking ExaminedBy: " & ex.Message)
            End Try
        End Using
    End Sub


    Private Sub FetchConsultationNurse()
        Dim query As String = "SELECT ExaminedBy FROM consultation WHERE StudentPatientID = @PatientID OR EmployeePatientID = @PatientID ORDER BY consultationID DESC LIMIT 1"
        Dim parameters As New Dictionary(Of String, Object) From {
            {"@PatientID", txtPatientID.Text}
        }
        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    For Each param In parameters
                        cmd.Parameters.AddWithValue(param.Key, param.Value)
                    Next
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Dim Nurse As String = reader("ExaminedBy").ToString().Trim()
                            If Not String.IsNullOrWhiteSpace(Nurse) Then
                                txt_Nurse.Text = Nurse
                                Exit Sub
                            End If
                        End If
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Error fetching nurse name from consultation: " & ex.Message)
            End Try
        End Using
        AutoFillNurseFromUserTable(UserSession.LoggedInUsername)
    End Sub



    Private Sub AutoFillNurseFromUserTable(username As String)
        Dim query As String = "SELECT Nurse_fName, Nurse_mName, Nurse_lName FROM user WHERE Username = @Username"
        Dim parameters As New Dictionary(Of String, Object) From {
            {"@Username", username}
        }
        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    For Each param In parameters
                        cmd.Parameters.AddWithValue(param.Key, param.Value)
                    Next
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Dim fullName As String = reader("Nurse_fName").ToString().Trim() & " " &
                                                     reader("Nurse_mName").ToString().Trim() & " " &
                                                     reader("Nurse_lName").ToString().Trim()
                            txt_Nurse.Text = fullName.Trim()
                        Else
                            txt_Nurse.Text = username
                        End If
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Error fetching nurse name from user table: " & ex.Message)
            End Try
        End Using
    End Sub





    ' LAKTAW NI'''''''''''''''''''''
    'USERID
    Private Sub AutoFillNurseInfo(patientID As String)
        Using Mysqlconn As New MySqlConnection(connectionString)
            Dim query As String = "SELECT UserID FROM Referral WHERE StudentPatientID = @PatientID OR EmployeePatientID = @PatientID"
            Try
                Mysqlconn.Open()
                Using COMMAND As New MySqlCommand(query, Mysqlconn)
                    COMMAND.Parameters.AddWithValue("@PatientID", patientID)

                    Using READER As MySqlDataReader = COMMAND.ExecuteReader()
                        If READER.Read() Then
                            If Not IsDBNull(READER("UserID")) Then
                                Dim dbUserID As String = READER("UserID").ToString().Trim()

                                If String.IsNullOrWhiteSpace(dbUserID) Then
                                    FetchLoggedInUserInfo()
                                Else
                                    UserID.Text = dbUserID ' Use the fetched UserID from DB
                                End If
                            Else
                                FetchLoggedInUserInfo() ' If no UserID found in DB, fallback to logged-in user info
                            End If
                        Else
                            FetchLoggedInUserInfo() ' No matching record found, fallback
                        End If
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Error checking UserID: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub FetchLoggedInUserInfo()
        Using Mysqlconn As New MySqlConnection(connectionString)
            Dim query As String = "SELECT UserID FROM user WHERE Username = @Username"
            Try
                Mysqlconn.Open()
                Using COMMAND As New MySqlCommand(query, Mysqlconn)
                    COMMAND.Parameters.AddWithValue("@Username", UserSession.LoggedInUsername)

                    Using READER As MySqlDataReader = COMMAND.ExecuteReader()
                        If READER.Read() Then
                            Dim useID As String = READER("UserID").ToString().Trim()
                            UserID.Text = useID ' Set the UserID from logged-in user
                        Else
                            UserID.Text = UserSession.LoggedInUsername ' fallback if UserID not found
                        End If
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Error fetching nurse UserID: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub UserID_TextChanged(sender As Object, e As EventArgs) Handles UserID.TextChanged
        Using Mysqlconn As New MySqlConnection(connectionString)
            Dim query As String = "SELECT UserID FROM Referral WHERE StudentPatientID = @PatientID OR EmployeePatientID = @PatientID"
            Try
                Mysqlconn.Open()
                Using COMMAND As New MySqlCommand(query, Mysqlconn)
                    COMMAND.Parameters.AddWithValue("@PatientID", PatientID)

                    Using READER As MySqlDataReader = COMMAND.ExecuteReader()
                        If READER.Read() Then
                            If Not IsDBNull(READER("UserID")) Then
                                Dim dbUserID As String = READER("UserID").ToString().Trim()

                                If String.IsNullOrWhiteSpace(dbUserID) Then
                                    FetchLoggedInUserInfo()
                                Else
                                    UserID.Text = dbUserID ' Use the fetched UserID from DB
                                End If
                            Else
                                FetchLoggedInUserInfo() ' If no UserID found in DB, fallback to logged-in user info
                            End If
                        Else
                            FetchLoggedInUserInfo() ' No matching record found, fallback
                        End If
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Error checking UserID: " & ex.Message)
            End Try
        End Using
    End Sub




    'ConsultationID

    Private Sub FetchConsultationID(patientID As String)
        Dim query As String = "SELECT ConsultationID FROM consultation WHERE StudentPatientID = @PatientID OR EmployeePatientID = @PatientID"
        Dim parameters As New Dictionary(Of String, Object) From {
            {"@PatientID", patientID}
        }
        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    For Each param In parameters
                        cmd.Parameters.AddWithValue(param.Key, param.Value)
                    Next
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() AndAlso Not IsDBNull(reader("ConsultationID")) Then
                            txtConsultationID.Text = reader("ConsultationID").ToString().Trim()
                        Else
                            txtConsultationID.Clear()
                        End If
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Error checking ConsultationID: " & ex.Message)
            End Try
        End Using
    End Sub



    'LAKTAW NIII
    Private Sub AutoFillNurseInfoConsultation(patientID As String)
        Using Mysqlconn As New MySqlConnection(connectionString)
            Dim query As String = "SELECT ConsultationID FROM consultation WHERE StudentPatientID = @PatientID OR EmployeePatientID = @PatientID"
            Try
                Mysqlconn.Open()
                Using COMMAND As New MySqlCommand(query, Mysqlconn)
                    COMMAND.Parameters.AddWithValue("@PatientID", patientID)

                    Using READER As MySqlDataReader = COMMAND.ExecuteReader()
                        If READER.Read() AndAlso Not IsDBNull(READER("ConsultationID")) Then
                            Dim dbConsultationID As String = READER("ConsultationID").ToString().Trim()
                            If Not String.IsNullOrWhiteSpace(dbConsultationID) Then
                                txtConsultationID.Text = dbConsultationID
                            End If
                        End If
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Error checking ConsultationID: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Function GetOpenConnection() As MySqlConnection
        Dim conn As New MySqlConnection(connectionString)
        conn.Open()
        Return conn
    End Function



    Private Sub txtConsultationID_TextChanged(sender As Object, e As EventArgs) Handles txtConsultationID.TextChanged
        AutoFillNurseInfoConsultation(txtConsultationID.Text)
        AutoFillNurse(PatientID)
        AutoFillGender(PatientID)
        LoadReferralData()
        AutoFillName(PatientID)
    End Sub

    Private Sub txtPatientID_TextChanged(sender As Object, e As EventArgs) Handles txtPatientID.TextChanged
        FetchConsultationID(txtPatientID.Text)
        AutoFillNurse(PatientID)
        AutoFillGender(PatientID)
        LoadReferralData()
        AutoFillName(PatientID)
        AutoFillAge(PatientID)
    End Sub

    Private Sub txt_ReferralID_TextChanged(sender As Object, e As EventArgs) Handles txt_ReferralID.TextChanged
        AutoFillNurse(PatientID)
        LoadReferralData()
        AutoFillName(PatientID)
        AutoFillAge(PatientID)
    End Sub

    Private Sub combo_Gender_SelectedIndexChanged(sender As Object, e As EventArgs) Handles combo_Gender.SelectedIndexChanged
        AutoFillGender(PatientID)
        LoadReferralData()
    End Sub

    Private Sub txt_PatientName_TextChanged(sender As Object, e As EventArgs) Handles txt_PatientName.TextChanged
        AutoFillName(PatientID)
        LoadReferralData()
    End Sub
    Private Sub txt_Age_TextChanged(sender As Object, e As EventArgs) Handles txt_Age.TextChanged
        AutoFillAge(PatientID)
        LoadReferralData()
    End Sub
End Class



'txt_ReferralID
'ComsultationID
'txtPatientID
'txt_For
'txt_ChiefComplaint
'txt_Impression
'txt_Others
'txt_Remarks
'txt_AttendingPhysician
'date_ReferralDate
'date_DateDiscomposition
'status_NotAccepted
'status_HospitalAdmission
'status_OPDTreatment
'status_ERTreatment