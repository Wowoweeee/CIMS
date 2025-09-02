Imports MySql.Data.MySqlClient

Public Class GeneralSurvey
    Private connectionString As String = " server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
    Private conn As New MySqlConnection(connectionString)
    Public ParentFormPatients As Formpatientss




    Private _generalSurveyParentForm As Object ' Can hold either Formpatientss or FormCicPatient
    Public Property GeneralSurveyParentForm As Object
        Get
            Return _generalSurveyParentForm
        End Get
        Set(value As Object)
            If TypeOf value Is Formpatientss Then
                _generalSurveyParentForm = CType(value, Formpatientss)
            ElseIf TypeOf value Is FormCicPatient Then
                _generalSurveyParentForm = CType(value, FormCicPatient)
            Else
                Throw New InvalidCastException("Parent form must be of type Formpatientss or FormCicPatient.")
            End If
        End Set
    End Property


    Private Sub PopulatePositions()
        ' Clear existing items
        ComboSection.Items.Clear()
        ComboSection2.Items.Clear()
        ComboSection3.Items.Clear()
        ComboSection4.Items.Clear()
        ComboSection5.Items.Clear()

        ' Define positions
        Dim positions As String() = {"Adviser", "Nurse", "Assistant", "Security Guard", "Janitor", "Guidance", "Admin", "Canteen Staff", "Director", "IT Support"}

        ' Populate positions into the combo boxes
        ComboSection.Items.AddRange(positions)
        ComboSection2.Items.AddRange(positions)
        ComboSection3.Items.AddRange(positions)
        ComboSection4.Items.AddRange(positions)
        ComboSection5.Items.AddRange(positions)

        ' Set default selections
        ComboSection.SelectedIndex = -1
        ComboSection2.SelectedIndex = -1
        ComboSection3.SelectedIndex = -1
        ComboSection4.SelectedIndex = -1
        ComboSection5.SelectedIndex = -1
    End Sub
    Private Sub PopulateSections()
        ' Clear existing items in all combo boxes
        ComboSection.Items.Clear()
        ComboSection2.Items.Clear()
        ComboSection3.Items.Clear()
        ComboSection4.Items.Clear()
        ComboSection5.Items.Clear()


        ' Define sections and strands
        Dim kinder As String() = {"Holy Angels", "Holy Angels"}
        Dim sections As String() = {"St. Joseph", "St. Michae", "St. Paul", "St. Matthew", "St. Philomena", "St. Lorenzo Ruiz", "St. Pedro Calungsod", "Our Lady of Assumption", "St.Therese", "St.Christine"}
        Dim strands As String() = {"STEM", "ABM", "HUMSS", "GAS", "TVL", "ARTS & DESIGN", "SPORTS"}

        ' Populate sections and strands into the combo boxes
        ComboSection.Items.AddRange(sections)
        ComboSection2.Items.AddRange(sections)
        ComboSection3.Items.AddRange(sections)
        ComboSection4.Items.AddRange(sections)
        ComboSection5.Items.AddRange(strands)

        ' Populate kinder sections
        ComboSection.Items.AddRange(kinder)
        ComboSection2.Items.AddRange(kinder)

        ' Set default selections
        ComboSection.SelectedIndex = -1
        ComboSection2.SelectedIndex = -1
        ComboSection3.SelectedIndex = -1
        ComboSection4.SelectedIndex = -1
        ComboSection5.SelectedIndex = -1
    End Sub

    Public Property PatientID As String
        Get
            Return txtPatientID.Text
        End Get
        Set(value As String)
            txtPatientID.Text = value
        End Set
    End Property


    Private Function SafeGetString(value As Object) As String
        If IsDBNull(value) Then
            Return String.Empty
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
    Private Function RecordExistsForSurvey(studentID As String, employeeID As String) As Boolean
        Dim exists As Boolean = False
        Using conn As New MySqlConnection(connectionString)
            conn.Open()
            Dim query As String = "SELECT COUNT(*) FROM generalsurvey WHERE StudentPatientID = @StudentID OR EmployeePatientID = @EmployeeID"
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@StudentID", studentID)
                cmd.Parameters.AddWithValue("@EmployeeID", employeeID)
                exists = Convert.ToInt32(cmd.ExecuteScalar()) > 0
            End Using
        End Using
        Return exists
    End Function



    Private Function CalculateBMI(height As Decimal, weight As Decimal) As Decimal
        If height > 10 Then height /= 100 ' Convert cm to meters if necessary
        If height > 0 AndAlso weight > 0 Then
            Return Math.Round(weight / (height * height), 1) ' Return BMI rounded to 1 decimal place
        Else
            Return 0 ' Return 0 if height or weight is invalid
        End If
    End Function





    Private Sub btn_SaveGeneralSurvey_Click(sender As Object, e As EventArgs) Handles btn_SaveGen.Click
        Try
            ' Confirm saving
            Dim result As DialogResult = MessageBox.Show("Are you sure you want to save this survey?", "Save Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.No Then Return

            ' Retrieve and validate Patient ID input
            If String.IsNullOrWhiteSpace(txtPatientID.Text) Then
                MessageBox.Show("Please enter a Patient ID.")
                Return
            End If

            ' Initialize variables for EmployeePatientID and StudentPatientID
            Dim employeePatientID As String = Nothing
            Dim studentPatientID As String = Nothing

            ' Check if the Patient ID is valid as either an Employee ID or Student ID
            If IsValidEmployeeID(txtPatientID.Text) Then
                employeePatientID = txtPatientID.Text
            ElseIf IsValidStudentID(txtPatientID.Text) Then
                studentPatientID = txtPatientID.Text
            Else
                MessageBox.Show("Invalid Patient ID. Please enter a valid Employee or Student ID.")
                Return
            End If

            ' Check for existing survey record
            If RecordExists(studentPatientID, employeePatientID) Then
                MessageBox.Show("A survey record for this Patient ID already exists. Please update the existing record instead.")
                Return
            End If

            ' Validate the selected year
            If Not IsYearValid(combo_Entry.Text) Then
                MessageBox.Show("The selected year is invalid. Please select a valid year.")
                Return
            End If

            Using conn As New MySqlConnection(connectionString)
                conn.Open()
                Dim query As String = "INSERT INTO generalsurvey (StudentPatientID, EmployeePatientID, height, weight, bmi, temperature, bp, pulserate, bloodglucose, respirationrate, oxygensaturation, visionR, visionL, visionglassesR, visionglassesL, hearingR, hearingL, osf, examinedby, schoolentry, schoolentry2, schoolentry3, schoolentry4, schoolentry5, Grade, Section) " &
                                 "VALUES (@StudentPatientID, @EmployeePatientID, @Height, @Weight, @BMI, @Temperature, @BP, @PulseRate, @BloodGlucose, @RespirationRate, @OxygenSaturation, @VisionR, @VisionL, @VisionGlassesR, @VisionGlassesL, @HearingR, @HearingL, @OSF, @ExaminedBy, @SchoolEntry, @SchoolEntry2, @SchoolEntry3, @SchoolEntry4, @SchoolEntry5, @Grade, @Section)"
                Using cmd As New MySqlCommand(query, conn)
                    ' Ensure only one ID is assigned and prevent NULL errors
                    cmd.Parameters.AddWithValue("@StudentPatientID", If(String.IsNullOrEmpty(studentPatientID), DBNull.Value, studentPatientID))
                    cmd.Parameters.AddWithValue("@EmployeePatientID", If(String.IsNullOrEmpty(employeePatientID), DBNull.Value, employeePatientID))

                    ' Validate and set height, weight, BMI, and other vitals
                    Dim height, weight, bmi, temperature, pulseRate, bloodGlucose, respirationRate, oxygenSaturation As Decimal
                    If Decimal.TryParse(txtHeight.Text, height) AndAlso Decimal.TryParse(txtWeight.Text, weight) AndAlso
                   Decimal.TryParse(txtTemperature.Text, temperature) AndAlso Decimal.TryParse(txtPR.Text, pulseRate) AndAlso
                   Decimal.TryParse(txtBlood.Text, bloodGlucose) AndAlso Decimal.TryParse(txtRespiration.Text, respirationRate) AndAlso
                   Decimal.TryParse(txtOxygen.Text, oxygenSaturation) Then

                        ' Ensure height is in meters (convert if input is in cm)
                        If height > 10 Then height /= 100

                        ' Recalculate BMI
                        bmi = Math.Round(weight / (height * height), 1) ' BMI rounded to 1 decimal place
                        txtBMI.Text = bmi.ToString() ' Update txtBMI.Text with the correct value

                        cmd.Parameters.AddWithValue("@Height", height)
                        cmd.Parameters.AddWithValue("@Weight", weight)
                        cmd.Parameters.AddWithValue("@BMI", bmi)
                        cmd.Parameters.AddWithValue("@Temperature", temperature)
                        cmd.Parameters.AddWithValue("@PulseRate", pulseRate)
                        cmd.Parameters.AddWithValue("@BloodGlucose", bloodGlucose)
                        cmd.Parameters.AddWithValue("@RespirationRate", respirationRate)
                        cmd.Parameters.AddWithValue("@OxygenSaturation", oxygenSaturation)
                    Else
                        MessageBox.Show("Please enter valid numeric values for all vitals.")
                        Return
                    End If

                    cmd.Parameters.AddWithValue("@BP", txtBP.Text)
                    cmd.Parameters.AddWithValue("@VisionR", txtVR.Text)
                    cmd.Parameters.AddWithValue("@VisionL", txtVL.Text)
                    cmd.Parameters.AddWithValue("@VisionGlassesR", txtVGR.Text)
                    cmd.Parameters.AddWithValue("@VisionGlassesL", txtVGL.Text)
                    cmd.Parameters.AddWithValue("@HearingR", txtHR.Text)
                    cmd.Parameters.AddWithValue("@HearingL", txtHL.Text)
                    cmd.Parameters.AddWithValue("@OSF", txtFindings.Text)
                    cmd.Parameters.AddWithValue("@ExaminedBy", txtExamined.Text)
                    cmd.Parameters.AddWithValue("@SchoolEntry", combo_Entry.Text)
                    cmd.Parameters.AddWithValue("@SchoolEntry2", combo_Entry2.Text)
                    cmd.Parameters.AddWithValue("@SchoolEntry3", combo_Entry3.Text)
                    cmd.Parameters.AddWithValue("@SchoolEntry4", combo_Entry4.Text)
                    cmd.Parameters.AddWithValue("@SchoolEntry5", combo_Entry5.Text)

                    cmd.Parameters.AddWithValue("@Grade", ComboGrade.Text)
                    cmd.Parameters.AddWithValue("@Section", ComboSection.Text)

                    ' Execute the command
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("General Survey saved successfully!")
                    Formpatientss.ClickLastRow()
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error saving general survey: " & ex.Message)
        End Try
    End Sub


    Private Function IsYearValid(selectedYear As String) As Boolean
        If String.IsNullOrWhiteSpace(selectedYear) OrElse Not selectedYear.Contains("-") Then
            Return False
        End If

        Dim yearRange As String() = selectedYear.Split("-"c)
        If yearRange.Length <> 2 Then Return False
        Dim startYear, endYear As Integer
        If Not Integer.TryParse(yearRange(0), startYear) OrElse Not Integer.TryParse(yearRange(1), endYear) Then
            Return False
        End If
        If endYear <> startYear + 1 Then
            Return False
        End If
        Return True
    End Function

    Private Function RecordExists(studentPatientID As String, employeePatientID As String) As Boolean
        Using conn As New MySqlConnection(connectionString)
            conn.Open()
            Dim query As String = "SELECT COUNT(*) FROM generalsurvey WHERE StudentPatientID = @StudentPatientID OR EmployeePatientID = @EmployeePatientID"
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@StudentPatientID", If(studentPatientID, DBNull.Value))
                cmd.Parameters.AddWithValue("@EmployeePatientID", If(employeePatientID, DBNull.Value))
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                Return count > 0
            End Using
        End Using
    End Function



    Private Sub btn_UpdateGen_Click(sender As Object, e As EventArgs) Handles btn_UpdateGen.Click
        Try
            Dim result As DialogResult = MessageBox.Show("Are you sure you want to update this survey?", "Update Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.No Then Return

            If String.IsNullOrWhiteSpace(txtPatientID.Text) Then
                MessageBox.Show("Please enter a Patient ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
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

            ' Validate and set height, weight, BMI, temperature, and other vitals
            Dim height, weight, bmi, temperature, pulseRate, bloodGlucose, respirationRate, oxygenSaturation As Decimal
            If Decimal.TryParse(txtHeight.Text, height) AndAlso Decimal.TryParse(txtWeight.Text, weight) AndAlso
           Decimal.TryParse(txtTemperature.Text, temperature) AndAlso Decimal.TryParse(txtPR.Text, pulseRate) AndAlso
           Decimal.TryParse(txtBlood.Text, bloodGlucose) AndAlso Decimal.TryParse(txtRespiration.Text, respirationRate) AndAlso
           Decimal.TryParse(txtOxygen.Text, oxygenSaturation) Then

                ' Ensure height is in meters
                If height > 10 Then height /= 100

                ' Calculate BMI for main fields
                bmi = Math.Round(weight / (height * height), 1)
                txtBMI.Text = $"{bmi} - {GetBMICategory(bmi)}" ' Append category to BMI

                ' BMI for other fields (optional)
                If Decimal.TryParse(txtHeight2.Text, height) AndAlso Decimal.TryParse(txtWeight2.Text, weight) Then
                    If height > 10 Then height /= 100
                    bmi = Math.Round(weight / (height * height), 1)
                    txtBMI2.Text = $"{bmi} - {GetBMICategory(bmi)}"
                ElseIf String.IsNullOrWhiteSpace(txtHeight2.Text) Or String.IsNullOrWhiteSpace(txtWeight2.Text) Then
                    txtBMI2.Clear()
                End If

                ' Repeat the logic for BMI3, BMI4, and BMI5
                If Decimal.TryParse(txtHeight3.Text, height) AndAlso Decimal.TryParse(txtWeight3.Text, weight) Then
                    If height > 10 Then height /= 100
                    bmi = Math.Round(weight / (height * height), 1)
                    txtBMI3.Text = $"{bmi} - {GetBMICategory(bmi)}"
                ElseIf String.IsNullOrWhiteSpace(txtHeight3.Text) Or String.IsNullOrWhiteSpace(txtWeight3.Text) Then
                    txtBMI3.Clear()
                End If

                If Decimal.TryParse(txtHeight4.Text, height) AndAlso Decimal.TryParse(txtWeight4.Text, weight) Then
                    If height > 10 Then height /= 100
                    bmi = Math.Round(weight / (height * height), 1)
                    txtBMI4.Text = $"{bmi} - {GetBMICategory(bmi)}"
                ElseIf String.IsNullOrWhiteSpace(txtHeight4.Text) Or String.IsNullOrWhiteSpace(txtWeight4.Text) Then
                    txtBMI4.Clear()
                End If

                If Decimal.TryParse(txtHeight5.Text, height) AndAlso Decimal.TryParse(txtWeight5.Text, weight) Then
                    If height > 10 Then height /= 100
                    bmi = Math.Round(weight / (height * height), 1)
                    txtBMI5.Text = $"{bmi} - {GetBMICategory(bmi)}"
                ElseIf String.IsNullOrWhiteSpace(txtHeight5.Text) Or String.IsNullOrWhiteSpace(txtWeight5.Text) Then
                    txtBMI5.Clear()
                End If

            ElseIf height <= 10 Then
                MessageBox.Show("Please enter a valid height.")
                Return
            End If

            Using conn As New MySqlConnection(connectionString)
                conn.Open()

                ' Prepare SQL query
                Dim query As String = "UPDATE generalsurvey SET " &
                "StudentPatientID = @StudentPatientID, EmployeePatientID = @EmployeePatientID, height = @Height, " &
                "weight = @Weight, bmi = @BMI, temperature = @Temperature, bp = @BP, pulserate = @PulseRate, " &
                "bloodglucose = @BloodGlucose, respirationrate = @RespirationRate, oxygensaturation = @OxygenSaturation, " &
                "visionR = @VisionR, visionL = @VisionL, visionglassesR = @VisionGlassesR, visionglassesL = @VisionGlassesL, " &
                "hearingR = @HearingR, hearingL = @HearingL, osf = @OSF, examinedby = @ExaminedBy, schoolentry = @SchoolEntry, " &
                "Grade = @Grade, Section = @Section, " &
                "height2 = @Height2, weight2 = @Weight2, bmi2 = @BMI2, temperature2 = @Temperature2, " &
                "bp2 = @BP2, pulserate2 = @PulseRate2, bloodglucose2 = @BloodGlucose2, respirationrate2 = @RespirationRate2, " &
                "oxygensaturation2 = @OxygenSaturation2, visionR2 = @VisionR2, visionL2 = @VisionL2, " &
                "visionglassesR2 = @VisionGlassesR2, visionglassesL2 = @VisionGlassesL2, hearingR2 = @HearingR2, " &
                "hearingL2 = @HearingL2, osf2 = @OSF2, examinedby2 = @ExaminedBy2, schoolentry2 = @SchoolEntry2, " &
                "Grade2 = @Grade2, Section2 = @Section2, " &
                "height3 = @Height3, weight3 = @Weight3, bmi3 = @BMI3, temperature3 = @Temperature3, " &
                "bp3 = @BP3, pulserate3 = @PulseRate3, bloodglucose3 = @BloodGlucose3, respirationrate3 = @RespirationRate3, " &
                "oxygensaturation3 = @OxygenSaturation3, visionR3 = @VisionR3, visionL3 = @VisionL3, " &
                "visionglassesR3 = @VisionGlassesR3, visionglassesL3 = @VisionGlassesL3, hearingR3 = @HearingR3, " &
                "hearingL3 = @HearingL3, osf3 = @OSF3, examinedby3 = @ExaminedBy3, schoolentry3 = @SchoolEntry3, " &
                "Grade3 = @Grade3, Section3 = @Section3, " &
                "height4 = @Height4, weight4 = @Weight4, bmi4 = @BMI4, temperature4 = @Temperature4, " &
                "bp4 = @BP4, pulserate4 = @PulseRate4, bloodglucose4 = @BloodGlucose4, respirationrate4 = @RespirationRate4, " &
                "oxygensaturation4 = @OxygenSaturation4, visionR4 = @VisionR4, visionL4 = @VisionL4, " &
                "visionglassesR4 = @VisionGlassesR4, visionglassesL4 = @VisionGlassesL4, hearingR4 = @HearingR4, " &
                "hearingL4 = @HearingL4, osf4 = @OSF4, examinedby4 = @ExaminedBy4, schoolentry4 = @SchoolEntry4, " &
                "Grade4 = @Grade4, Section4 = @Section4, " &
                "height5 = @Height5, weight5 = @Weight5, bmi5 = @BMI5, temperature5 = @Temperature5, " &
                "bp5 = @BP5, pulserate5 = @PulseRate5, bloodglucose5 = @BloodGlucose5, respirationrate5 = @RespirationRate5, " &
                "oxygensaturation5 = @OxygenSaturation5, visionR5 = @VisionR5, visionL5 = @VisionL5, " &
                "visionglassesR5 = @VisionGlassesR5, visionglassesL5 = @VisionGlassesL5, hearingR5 = @HearingR5, " &
                "hearingL5 = @HearingL5, osf5 = @OSF5, examinedby5 = @ExaminedBy5, schoolentry5 = @SchoolEntry5, " &
                "Grade5 = @Grade5, Section5 = @Section5 " &
                "WHERE StudentPatientID = @StudentPatientID OR EmployeePatientID = @EmployeePatientID"

                Dim cmd As New MySqlCommand(query, conn)
                ' Add Parameters
                cmd.Parameters.AddWithValue("@StudentPatientID", If(studentPatientID, DBNull.Value))
                cmd.Parameters.AddWithValue("@EmployeePatientID", If(employeePatientID, DBNull.Value))

                cmd.Parameters.AddWithValue("@Height", txtHeight.Text)
                cmd.Parameters.AddWithValue("@Weight", txtWeight.Text)
                cmd.Parameters.AddWithValue("@BMI", txtBMI.Text)
                cmd.Parameters.AddWithValue("@Temperature", txtTemperature.Text)
                cmd.Parameters.AddWithValue("@PulseRate", txtPR.Text)
                cmd.Parameters.AddWithValue("@BloodGlucose", txtBlood.Text)
                cmd.Parameters.AddWithValue("@RespirationRate", txtRespiration.Text)
                cmd.Parameters.AddWithValue("@OxygenSaturation", txtOxygen.Text)
                cmd.Parameters.AddWithValue("@BP", txtBP.Text)
                cmd.Parameters.AddWithValue("@VisionR", txtVR.Text)
                cmd.Parameters.AddWithValue("@VisionL", txtVL.Text)
                cmd.Parameters.AddWithValue("@VisionGlassesR", txtVGR.Text)
                cmd.Parameters.AddWithValue("@VisionGlassesL", txtVGL.Text)
                cmd.Parameters.AddWithValue("@HearingR", txtHR.Text)
                cmd.Parameters.AddWithValue("@HearingL", txtHL.Text)
                cmd.Parameters.AddWithValue("@OSF", txtFindings.Text)
                cmd.Parameters.AddWithValue("@ExaminedBy", txtExamined.Text)
                cmd.Parameters.AddWithValue("@SchoolEntry", combo_Entry.Text)
                cmd.Parameters.AddWithValue("@Grade", ComboGrade.Text)
                cmd.Parameters.AddWithValue("@Section", ComboSection.Text)

                ' Add parameters for 2, 3, 4, 5
                cmd.Parameters.AddWithValue("@Height2", txtHeight2.Text)
                cmd.Parameters.AddWithValue("@Weight2", txtWeight2.Text)
                cmd.Parameters.AddWithValue("@BMI2", txtBMI2.Text)
                cmd.Parameters.AddWithValue("@Temperature2", txtTemperature2.Text)
                cmd.Parameters.AddWithValue("@PulseRate2", txtPR2.Text)
                cmd.Parameters.AddWithValue("@BloodGlucose2", txtBlood2.Text)
                cmd.Parameters.AddWithValue("@RespirationRate2", txtRespiration2.Text)
                cmd.Parameters.AddWithValue("@OxygenSaturation2", txtOxygen2.Text)
                cmd.Parameters.AddWithValue("@BP2", txtBP2.Text)
                cmd.Parameters.AddWithValue("@VisionR2", txtVR2.Text)
                cmd.Parameters.AddWithValue("@VisionL2", txtVL2.Text)
                cmd.Parameters.AddWithValue("@VisionGlassesR2", txtVGR2.Text)
                cmd.Parameters.AddWithValue("@VisionGlassesL2", txtVGL2.Text)
                cmd.Parameters.AddWithValue("@HearingR2", txtHR2.Text)
                cmd.Parameters.AddWithValue("@HearingL2", txtHL2.Text)
                cmd.Parameters.AddWithValue("@OSF2", txtFindings2.Text)
                cmd.Parameters.AddWithValue("@ExaminedBy2", txtExamined2.Text)
                cmd.Parameters.AddWithValue("@SchoolEntry2", combo_Entry2.Text)
                cmd.Parameters.AddWithValue("@Grade2", ComboGrade2.Text)
                cmd.Parameters.AddWithValue("@Section2", ComboSection2.Text)

                cmd.Parameters.AddWithValue("@Height3", txtHeight3.Text)
                cmd.Parameters.AddWithValue("@Weight3", txtWeight3.Text)
                cmd.Parameters.AddWithValue("@BMI3", txtBMI3.Text)
                cmd.Parameters.AddWithValue("@Temperature3", txtTemperature3.Text)
                cmd.Parameters.AddWithValue("@PulseRate3", txtPR3.Text)
                cmd.Parameters.AddWithValue("@BloodGlucose3", txtBlood3.Text)
                cmd.Parameters.AddWithValue("@RespirationRate3", txtRespiration3.Text)
                cmd.Parameters.AddWithValue("@OxygenSaturation3", txtOxygen3.Text)
                cmd.Parameters.AddWithValue("@BP3", txtBP3.Text)
                cmd.Parameters.AddWithValue("@VisionR3", txtVR3.Text)
                cmd.Parameters.AddWithValue("@VisionL3", txtVL3.Text)
                cmd.Parameters.AddWithValue("@VisionGlassesR3", txtVGR3.Text)
                cmd.Parameters.AddWithValue("@VisionGlassesL3", txtVGL3.Text)
                cmd.Parameters.AddWithValue("@HearingR3", txtHR3.Text)
                cmd.Parameters.AddWithValue("@HearingL3", txtHL3.Text)
                cmd.Parameters.AddWithValue("@OSF3", txtFindings3.Text)
                cmd.Parameters.AddWithValue("@ExaminedBy3", txtExamined3.Text)
                cmd.Parameters.AddWithValue("@SchoolEntry3", combo_Entry3.Text)
                cmd.Parameters.AddWithValue("@Grade3", ComboGrade3.Text)
                cmd.Parameters.AddWithValue("@Section3", ComboSection3.Text)

                cmd.Parameters.AddWithValue("@Height4", txtHeight4.Text)
                cmd.Parameters.AddWithValue("@Weight4", txtWeight4.Text)
                cmd.Parameters.AddWithValue("@BMI4", txtBMI4.Text)
                cmd.Parameters.AddWithValue("@Temperature4", txtTemperature4.Text)
                cmd.Parameters.AddWithValue("@PulseRate4", txtPR4.Text)
                cmd.Parameters.AddWithValue("@BloodGlucose4", txtBlood4.Text)
                cmd.Parameters.AddWithValue("@RespirationRate4", txtRespiration4.Text)
                cmd.Parameters.AddWithValue("@OxygenSaturation4", txtOxygen4.Text)
                cmd.Parameters.AddWithValue("@BP4", txtBP4.Text)
                cmd.Parameters.AddWithValue("@VisionR4", txtVR4.Text)
                cmd.Parameters.AddWithValue("@VisionL4", txtVL4.Text)
                cmd.Parameters.AddWithValue("@VisionGlassesR4", txtVGR4.Text)
                cmd.Parameters.AddWithValue("@VisionGlassesL4", txtVGL4.Text)
                cmd.Parameters.AddWithValue("@HearingR4", txtHR4.Text)
                cmd.Parameters.AddWithValue("@HearingL4", txtHL4.Text)
                cmd.Parameters.AddWithValue("@OSF4", txtFindings4.Text)
                cmd.Parameters.AddWithValue("@ExaminedBy4", txtExamined4.Text)
                cmd.Parameters.AddWithValue("@SchoolEntry4", combo_Entry4.Text)
                cmd.Parameters.AddWithValue("@Grade4", ComboGrade4.Text)
                cmd.Parameters.AddWithValue("@Section4", ComboSection4.Text)

                cmd.Parameters.AddWithValue("@Height5", txtHeight5.Text)
                cmd.Parameters.AddWithValue("@Weight5", txtWeight5.Text)
                cmd.Parameters.AddWithValue("@BMI5", txtBMI5.Text)
                cmd.Parameters.AddWithValue("@Temperature5", txtTemperature5.Text)
                cmd.Parameters.AddWithValue("@PulseRate5", txtPR5.Text)
                cmd.Parameters.AddWithValue("@BloodGlucose5", txtBlood5.Text)
                cmd.Parameters.AddWithValue("@RespirationRate5", txtRespiration5.Text)
                cmd.Parameters.AddWithValue("@OxygenSaturation5", txtOxygen5.Text)
                cmd.Parameters.AddWithValue("@BP5", txtBP5.Text)
                cmd.Parameters.AddWithValue("@VisionR5", txtVR5.Text)
                cmd.Parameters.AddWithValue("@VisionL5", txtVL5.Text)
                cmd.Parameters.AddWithValue("@VisionGlassesR5", txtVGR5.Text)
                cmd.Parameters.AddWithValue("@VisionGlassesL5", txtVGL5.Text)
                cmd.Parameters.AddWithValue("@HearingR5", txtHR5.Text)
                cmd.Parameters.AddWithValue("@HearingL5", txtHL5.Text)
                cmd.Parameters.AddWithValue("@OSF5", txtFindings5.Text)
                cmd.Parameters.AddWithValue("@ExaminedBy5", txtExamined5.Text)
                cmd.Parameters.AddWithValue("@SchoolEntry5", combo_Entry5.Text)
                cmd.Parameters.AddWithValue("@Grade5", ComboGrade5.Text)
                cmd.Parameters.AddWithValue("@Section5", ComboSection5.Text)

                ' Execute query
                If cmd.ExecuteNonQuery() > 0 Then
                    MessageBox.Show("Survey updated successfully!", "Update Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("No records updated. Please check the Patient ID.", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            End Using

        Catch ex As Exception
            MessageBox.Show("Error updating general survey: " & ex.Message)
        End Try
    End Sub



    Private Sub ClearFormFields()
        txtGenSurID.Clear()
        txtHeight.Clear()
        txtWeight.Clear()
        txtBMI.Clear()
        txtTemperature.Clear()
        txtBP.Clear()
        txtPR.Clear()
        txtBlood.Clear()
        txtRespiration.Clear()
        txtOxygen.Clear()
        txtVR.Clear()
        txtVL.Clear()
        txtVGR.Clear()
        txtVGL.Clear()
        txtHR.Clear()
        txtHL.Clear()
        txtFindings.Clear()
        txtExamined.Clear()
        combo_Entry.SelectedIndex = -1
        ComboGrade.SelectedIndex = -1
        ComboSection.SelectedIndex = -1

        ' Clear fields for set 2
        txtHeight2.Clear()
        txtWeight2.Clear()
        txtBMI2.Clear()
        txtTemperature2.Clear()
        txtBP2.Clear()
        txtPR2.Clear()
        txtBlood2.Clear()
        txtRespiration2.Clear()
        txtOxygen2.Clear()
        txtVR2.Clear()
        txtVL2.Clear()
        txtVGR2.Clear()
        txtVGL2.Clear()
        txtHR2.Clear()
        txtHL2.Clear()
        txtFindings2.Clear()
        txtExamined2.Clear()
        combo_Entry2.SelectedIndex = -1
        ComboGrade2.SelectedIndex = -1
        ComboSection2.SelectedIndex = -1

        ' Clear fields for set 3
        txtHeight3.Clear()
        txtWeight3.Clear()
        txtBMI3.Clear()
        txtTemperature3.Clear()
        txtBP3.Clear()
        txtPR3.Clear()
        txtBlood3.Clear()
        txtRespiration3.Clear()
        txtOxygen3.Clear()
        txtVR3.Clear()
        txtVL3.Clear()
        txtVGR3.Clear()
        txtVGL3.Clear()
        txtHR3.Clear()
        txtHL3.Clear()
        txtFindings3.Clear()
        txtExamined3.Clear()
        combo_Entry3.SelectedIndex = -1
        ComboGrade3.SelectedIndex = -1
        ComboSection3.SelectedIndex = -1

        ' Clear fields for set 4
        txtHeight4.Clear()
        txtWeight4.Clear()
        txtBMI4.Clear()
        txtTemperature4.Clear()
        txtBP4.Clear()
        txtPR4.Clear()
        txtBlood4.Clear()
        txtRespiration4.Clear()
        txtOxygen4.Clear()
        txtVR4.Clear()
        txtVL4.Clear()
        txtVGR4.Clear()
        txtVGL4.Clear()
        txtHR4.Clear()
        txtHL4.Clear()
        txtFindings4.Clear()
        txtExamined4.Clear()
        combo_Entry4.SelectedIndex = -1
        ComboGrade4.SelectedIndex = -1
        ComboSection4.SelectedIndex = -1

        ' Clear fields for set 5
        txtHeight5.Clear()
        txtWeight5.Clear()
        txtBMI5.Clear()
        txtTemperature5.Clear()
        txtBP5.Clear()
        txtPR5.Clear()
        txtBlood5.Clear()
        txtRespiration5.Clear()
        txtOxygen5.Clear()
        txtVR5.Clear()
        txtVL5.Clear()
        txtVGR5.Clear()
        txtVGL5.Clear()
        txtHR5.Clear()
        txtHL5.Clear()
        txtFindings5.Clear()
        txtExamined5.Clear()
        combo_Entry5.SelectedIndex = -1
        ComboGrade5.SelectedIndex = -1
        ComboSection5.SelectedIndex = -1
    End Sub

    Private Sub btn_DeleteSurvey_Click(sender As Object, e As EventArgs) Handles btn_DeleteGen.Click
        Try
            ' Confirm deletion
            Dim result As DialogResult = MessageBox.Show("Are you sure you want to delete this survey?", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If result = DialogResult.No Then Return

            conn.Open()
            Dim query As String = "DELETE FROM generalsurvey WHERE GenSurID = @GenSurID"
            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@GenSurID", txtGenSurID.Text)

            cmd.ExecuteNonQuery()
            MessageBox.Show("Survey deleted successfully!")
            GeneralSurveyParentForm.ReloadData()
        Catch ex As Exception
            MessageBox.Show("Error deleting survey: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub
    Private Sub LoadSearchResults(searchQuery As String)
        Dim query As String = "SELECT * FROM generalsurvey 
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





    Private Sub txtPatientID_TextChanged(sender As Object, e As EventArgs) Handles txtPatientID.TextChanged
        GetEmployeePosition(PatientID)
        Dim position As String = GetEmployeePosition(txtPatientID.Text)
        If Not String.IsNullOrWhiteSpace(position) Then
            ' Populate the position in the relevant combo boxes
            ComboSection.Text = position
            ComboSection2.Text = position
        End If

        ' Optionally, you can also call AutoFillNurseInfo here if needed
        AutoFillNurseInfo(txtPatientID.Text)
    End Sub

    Private Sub txtGenSurID_TextChanged(sender As Object, e As EventArgs) Handles txtGenSurID.TextChanged
        GetEmployeePosition(PatientID)
        AutoFillNurseInfo(txtPatientID.Text)
    End Sub


    Private Sub GenSur_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        PopulatePositions()
        PopulateSections()
        UpdateYearFields() ' Add this line here
        txtPatientID.Text = PatientID
        LoadGenSurData()
        AddHandler ComboGrade2.SelectedIndexChanged, AddressOf CheckForDuplicateSelections
        AddHandler ComboGrade3.SelectedIndexChanged, AddressOf CheckForDuplicateSelections
        AddHandler ComboGrade4.SelectedIndexChanged, AddressOf CheckForDuplicateSelections
        AddHandler ComboGrade5.SelectedIndexChanged, AddressOf CheckForDuplicateSelections
        AutoFillNurseInfo(txtPatientID.Text)
    End Sub



    Private Sub LoadGenSurData()
        Try
            If conn.State = ConnectionState.Closed Then
                conn.Open()
            End If

            Dim cmd As New MySqlCommand("SELECT * FROM generalsurvey", conn)
            Dim adapter As New MySqlDataAdapter(cmd)
            Dim table As New DataTable()
            adapter.Fill(table)
        Catch ex As Exception
        Finally
            conn.Close()
        End Try
    End Sub

    Public Sub UpdateGeneralSurveyDetails(reader As MySqlDataReader)
        ' ✅ Keep this part
        If reader("StudentPatientID") IsNot DBNull.Value Then
            ' If it's a student, enable grade-related combo boxes without clearing them
            txtPatientID.Text = reader("StudentPatientID").ToString()

            ' Enable grade combo boxes for students without clearing them
            ComboGrade.Enabled = True
            ComboGrade2.Enabled = True
            ComboGrade3.Enabled = True
            ComboGrade4.Enabled = True
            ComboGrade5.Enabled = True

            lblPosition.Text = "Grade/Section::"
            PopulateSections()

        ElseIf reader("EmployeePatientID") IsNot DBNull.Value Then
            txtPatientID.Text = reader("EmployeePatientID").ToString()



            ' Disable grade combo boxes for employees
            ComboGrade.Enabled = False
            ComboGrade2.Enabled = False
            ComboGrade3.Enabled = False
            ComboGrade4.Enabled = False
            ComboGrade5.Enabled = False

            lblPosition.Text = "        Position::"

            ' Enable position combo boxes for employees
            combo_Entry.Enabled = True
            combo_Entry2.Enabled = True
            combo_Entry3.Enabled = True
            combo_Entry4.Enabled = True
            combo_Entry5.Enabled = True
            PopulatePositions()
        End If

        ' Now fetch the position for the employee and set it to the ComboSection if valid
        Dim position As String = GetEmployeePosition(txtPatientID.Text)
        If Not String.IsNullOrWhiteSpace(position) Then
            ' If the position is not already in ComboSection, add it
            If Not ComboSection.Items.Contains(position) Then
                ComboSection.Items.Add(position)
            End If
            ComboSection.Text = position

            ' Repeat the same logic for ComboSection2
            If Not ComboSection2.Items.Contains(position) Then
                ComboSection2.Items.Add(position)
            End If
            ComboSection2.Text = position
        End If



        txtGenSurID.Text = reader("GenSurID").ToString()
        txtBP.Text = reader("bp").ToString()
        txtTemperature.Text = reader("temperature").ToString()
        txtHeight.Text = reader("height").ToString()
        txtWeight.Text = reader("weight").ToString()
        txtPR.Text = reader("pulserate").ToString()
        txtBMI.Text = reader("bmi").ToString()
        txtOxygen.Text = reader("oxygensaturation").ToString()
        txtRespiration.Text = reader("respirationrate").ToString()
        txtBlood.Text = reader("bloodglucose").ToString()
        txtHL.Text = reader("hearingL").ToString()
        txtHR.Text = reader("hearingR").ToString()
        txtVGL.Text = reader("visionglassesL").ToString()
        txtVGR.Text = reader("visionglassesR").ToString()
        txtVL.Text = reader("visionL").ToString()
        txtVR.Text = reader("visionR").ToString()
        txtExamined.Text = reader("examinedby").ToString()
        txtFindings.Text = reader("osf").ToString()
        combo_Entry.Text = reader("SchoolEntry").ToString()
        ComboSection.Text = reader("Section").ToString()
        ComboGrade.Text = reader("Grade").ToString()


        ' Set 3 - Survey Details (Duplicated with numbers)
        txtBP2.Text = reader("bp2").ToString() ' 2
        txtTemperature2.Text = reader("temperature2").ToString() ' 3
        txtHeight2.Text = reader("height2").ToString() ' 4
        txtWeight2.Text = reader("weight2").ToString() ' 5
        txtPR2.Text = reader("pulserate2").ToString() ' 6
        txtBMI2.Text = reader("bmi2").ToString() ' 7
        txtOxygen2.Text = reader("oxygensaturation2").ToString() ' 8
        txtRespiration2.Text = reader("respirationrate2").ToString() ' 9
        txtBlood2.Text = reader("bloodglucose2").ToString() ' 10
        txtHL2.Text = reader("hearingL2").ToString() ' 11
        txtHR2.Text = reader("hearingR2").ToString() ' 12
        txtVGL2.Text = reader("visionglassesL2").ToString() ' 13
        txtVGR2.Text = reader("visionglassesR2").ToString() ' 14
        txtVL2.Text = reader("visionL2").ToString() ' 15
        txtVR2.Text = reader("visionR2").ToString() ' 16
        txtExamined2.Text = reader("examinedby2").ToString() ' 17
        txtFindings2.Text = reader("osf2").ToString() ' 18
        combo_Entry2.Text = reader("SchoolEntry2").ToString()
        ComboSection2.Text = reader("Section2").ToString()
        ComboGrade2.Text = reader("Grade2").ToString()

        ' Set 4 - Survey Details (Duplicated with numbers)
        txtBP3.Text = reader("bp3").ToString() ' 2
        txtTemperature3.Text = reader("temperature3").ToString() ' 3
        txtHeight3.Text = reader("height3").ToString() ' 4
        txtWeight3.Text = reader("weight3").ToString() ' 5
        txtPR3.Text = reader("pulserate3").ToString() ' 6
        txtBMI3.Text = reader("bmi3").ToString() ' 7
        txtOxygen3.Text = reader("oxygensaturation3").ToString() ' 8
        txtRespiration3.Text = reader("respirationrate3").ToString() ' 9
        txtBlood3.Text = reader("bloodglucose3").ToString() ' 10
        txtHL3.Text = reader("hearingL3").ToString() ' 11
        txtHR3.Text = reader("hearingR3").ToString() ' 12
        txtVGL3.Text = reader("visionglassesL3").ToString() ' 13
        txtVGR3.Text = reader("visionglassesR3").ToString() ' 14
        txtVL3.Text = reader("visionL3").ToString() ' 15
        txtVR3.Text = reader("visionR3").ToString() ' 16
        txtExamined3.Text = reader("examinedby3").ToString() ' 17
        txtFindings3.Text = reader("osf3").ToString() ' 18
        combo_Entry3.Text = reader("SchoolEntry3").ToString()
        ComboSection3.Text = reader("Section3").ToString()
        ComboGrade3.Text = reader("Grade3").ToString()

        ' Set 5 - Survey Details (Duplicated with numbers)
        txtBP4.Text = reader("bp4").ToString() ' 2
        txtTemperature4.Text = reader("temperature4").ToString() ' 3
        txtHeight4.Text = reader("height4").ToString() ' 4
        txtWeight4.Text = reader("weight4").ToString() ' 5
        txtPR4.Text = reader("pulserate4").ToString() ' 6
        txtBMI4.Text = reader("bmi4").ToString() ' 7
        txtOxygen4.Text = reader("oxygensaturation4").ToString() ' 8
        txtRespiration4.Text = reader("respirationrate4").ToString() ' 9
        txtBlood4.Text = reader("bloodglucose4").ToString() ' 10
        txtHL4.Text = reader("hearingL4").ToString() ' 11
        txtHR4.Text = reader("hearingR4").ToString() ' 12
        txtVGL4.Text = reader("visionglassesL4").ToString() ' 13
        txtVGR4.Text = reader("visionglassesR4").ToString() ' 14
        txtVL4.Text = reader("visionL4").ToString() ' 15
        txtVR4.Text = reader("visionR4").ToString() ' 16
        txtExamined4.Text = reader("examinedby4").ToString() ' 17
        txtFindings4.Text = reader("osf4").ToString() ' 18
        combo_Entry4.Text = reader("SchoolEntry4").ToString()
        ComboSection4.Text = reader("Section4").ToString()
        ComboGrade4.Text = reader("Grade4").ToString()

        ' Set 6 - Survey Details (Duplicated with numbers)
        txtBP5.Text = reader("bp5").ToString() ' 2
        txtTemperature5.Text = reader("temperature5").ToString() ' 3
        txtHeight5.Text = reader("height5").ToString() ' 4
        txtWeight5.Text = reader("weight5").ToString() ' 5
        txtPR5.Text = reader("pulserate5").ToString() ' 6
        txtBMI5.Text = reader("bmi5").ToString() ' 7
        txtOxygen5.Text = reader("oxygensaturation5").ToString() ' 8
        txtRespiration5.Text = reader("respirationrate5").ToString() ' 9
        txtBlood5.Text = reader("bloodglucose5").ToString() ' 10
        txtHL5.Text = reader("hearingL5").ToString() ' 11
        txtHR5.Text = reader("hearingR5").ToString() ' 12
        txtVGL5.Text = reader("visionglassesL5").ToString() ' 13
        txtVGR5.Text = reader("visionglassesR5").ToString() ' 14
        txtVL5.Text = reader("visionL5").ToString() ' 15
        txtVR5.Text = reader("visionR5").ToString() ' 16
        txtExamined5.Text = reader("examinedby5").ToString() ' 17
        txtFindings5.Text = reader("osf5").ToString() ' 18
        combo_Entry5.Text = reader("SchoolEntry5").ToString()
        ComboSection5.Text = reader("Section5").ToString()
        ComboGrade5.Text = reader("Grade5").ToString()

        ' Fetch and set the employee position if applicable
        If reader("EmployeePatientID") IsNot DBNull.Value Then
            Dim empPosition As String = GetEmployeePosition(txtPatientID.Text)
            If Not String.IsNullOrWhiteSpace(empPosition) Then
                ComboSection.Text = empPosition
                ComboSection2.Text = empPosition
            End If
        End If


        Dim examinedBy As String = reader("ExaminedBy").ToString().Trim()
        If Not String.IsNullOrWhiteSpace(examinedBy) Then
            txtExamined.Text = examinedBy
        Else
            ' Fetch automatically if empty
            AutoFillNurseInfo(txtPatientID.Text)
        End If

        Dim fetchedPosition As String = GetEmployeePosition(txtPatientID.Text)
        If Not String.IsNullOrWhiteSpace(fetchedPosition) Then
            If Not ComboSection.Items.Contains(fetchedPosition) Then
                ComboSection.Items.Add(fetchedPosition)
            End If
            ComboSection.Text = fetchedPosition
        End If

    End Sub
    Private Function GetEmployeePosition(patientID As String) As String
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

    Public Sub AutoFillNurseInfo(patientID As String)
        Using Mysqlconn As New MySqlConnection(connectionString)
            Dim query As String = "SELECT examinedby FROM Consultation WHERE StudentPatientID = @PatientID OR EmployeePatientID = @PatientID"
            Try
                Mysqlconn.Open()
                Using cmd As New MySqlCommand(query, Mysqlconn)
                    cmd.Parameters.AddWithValue("@PatientID", patientID)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Dim dbExaminedBy As String = reader("examinedby").ToString()
                            If String.IsNullOrWhiteSpace(dbExaminedBy) Then
                                FetchLoggedInUserInfo() ' Assume this sets txtExaminedBy
                            Else
                                txtExamined.Text = dbExaminedBy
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

                        txtExamined.Text = $"{fname} {mname} {lname}".Trim()
                    Else
                        txtExamined.Text = UserSession.LoggedInUsername
                    End If
                End Using
            Catch ex As Exception
                MessageBox.Show("Error fetching nurse or clinic in-charge full name: " & ex.Message)
            End Try
        End Using
    End Sub




    Public Sub SetDefaultValues()

        txtPatientID.Text = ""
        txtGenSurID.Text = ""
        txtBP.Text = ""
        txtTemperature.Text = ""
        txtHeight.Text = ""
        txtWeight.Text = ""
        txtPR.Text = ""
        txtBMI.Text = ""
        txtOxygen.Text = ""
        txtRespiration.Text = " "
        txtBlood.Text = ""
        txtHL.Text = ""
        txtHR.Text = ""
        txtVGL.Text = ""
        txtVGR.Text = ""
        txtVL.Text = ""
        txtVR.Text = ""
        txtExamined.Text = ""
        txtFindings.Text = ""
        combo_Entry.Text = ""
        ComboGrade.Text = ""
        ComboSection.Text = ""


        txtBP2.Text = ""
        txtTemperature2.Text = ""
        txtHeight2.Text = ""
        txtWeight2.Text = ""
        txtPR2.Text = ""
        txtBMI2.Text = ""
        txtOxygen2.Text = ""
        txtRespiration2.Text = " "
        txtBlood2.Text = ""
        txtHL2.Text = ""
        txtHR2.Text = ""
        txtVGL2.Text = ""
        txtVGR2.Text = ""
        txtVL2.Text = ""
        txtVR2.Text = ""
        txtExamined2.Text = ""
        txtFindings2.Text = ""
        combo_Entry2.Text = ""
        ComboGrade2.Text = ""
        ComboSection2.Text = ""

        txtBP3.Text = ""
        txtTemperature3.Text = ""
        txtHeight3.Text = ""
        txtWeight3.Text = ""
        txtPR3.Text = ""
        txtBMI3.Text = ""
        txtOxygen3.Text = ""
        txtRespiration3.Text = " "
        txtBlood3.Text = ""
        txtHL3.Text = ""
        txtHR3.Text = ""
        txtVGL3.Text = ""
        txtVGR3.Text = ""
        txtVL3.Text = ""
        txtVR3.Text = ""
        txtExamined3.Text = ""
        txtFindings3.Text = ""
        combo_Entry3.Text = ""
        ComboGrade3.Text = ""
        ComboSection3.Text = ""

        txtBP4.Text = ""
        txtTemperature4.Text = ""
        txtHeight4.Text = ""
        txtWeight4.Text = ""
        txtPR4.Text = ""
        txtBMI4.Text = ""
        txtOxygen4.Text = ""
        txtRespiration4.Text = " "
        txtBlood4.Text = ""
        txtHL4.Text = ""
        txtHR4.Text = ""
        txtVGL4.Text = ""
        txtVGR4.Text = ""
        txtVL4.Text = ""
        txtVR4.Text = ""
        txtExamined4.Text = ""
        txtFindings4.Text = ""
        combo_Entry4.Text = ""
        ComboGrade4.Text = ""
        ComboSection4.Text = ""

        txtBP5.Text = ""
        txtTemperature5.Text = ""
        txtHeight5.Text = ""
        txtWeight5.Text = ""
        txtPR5.Text = ""
        txtBMI5.Text = ""
        txtOxygen5.Text = ""
        txtRespiration5.Text = " "
        txtBlood5.Text = ""
        txtHL5.Text = ""
        txtHR5.Text = ""
        txtVGL5.Text = ""
        txtVGR5.Text = ""
        txtVL5.Text = ""
        txtVR5.Text = ""
        txtExamined5.Text = ""
        txtFindings5.Text = ""
        combo_Entry5.Text = ""
        ComboGrade5.Text = ""
        ComboSection5.Text = ""


    End Sub
    Private Sub combo_Entry_SelectedIndexChanged(sender As Object, e As EventArgs) Handles combo_Entry.SelectedIndexChanged
        ' Ensure selection is not empty
        If combo_Entry.SelectedItem Is Nothing Then Exit Sub

        ' Check if the selected patient is an employee or a student
        If IsValidEmployeeID(txtPatientID.Text) Then
            ' If the patient is an employee, do not populate the rest of the combo entries
            Exit Sub
        End If

        Dim selectedRange As String = combo_Entry.SelectedItem.ToString()
        Dim startYear As Integer = Convert.ToInt32(selectedRange.Split("-"c)(0))

        ' Clear and update year ranges
        combo_Entry2.Items.Clear()
        combo_Entry3.Items.Clear()
        combo_Entry4.Items.Clear()
        combo_Entry5.Items.Clear()

        combo_Entry2.Items.Add($"{startYear + 1}-{startYear + 2}")
        combo_Entry3.Items.Add($"{startYear + 2}-{startYear + 3}")
        combo_Entry4.Items.Add($"{startYear + 3}-{startYear + 4}")
        combo_Entry5.Items.Add($"{startYear + 4}-{startYear + 5}")

        ' Set default selections
        If combo_Entry2.Items.Count > 0 Then combo_Entry2.SelectedIndex = 0
        If combo_Entry3.Items.Count > 0 Then combo_Entry3.SelectedIndex = 0
        If combo_Entry4.Items.Count > 0 Then combo_Entry4.SelectedIndex = 0
        If combo_Entry5.Items.Count > 0 Then combo_Entry5.SelectedIndex = 0
    End Sub

    Private Sub UpdateYearFields()
        Dim currentYear As Integer = DateTime.Now.Year

        ' Clear existing items
        combo_Entry.Items.Clear()
        combo_Entry2.Items.Clear()
        combo_Entry3.Items.Clear()
        combo_Entry4.Items.Clear()
        combo_Entry5.Items.Clear()

        ' COMBO GRADE
        ComboGrade.Items.Clear()
        ComboGrade.Items.Add("K-1") ' Kinder
        ComboGrade.Items.Add("J-7")  ' Grade levels start from 7
        ComboGrade.Items.Add("S-11")  ' Grade levels start from 7

        ' Add years to the combo boxes
        combo_Entry.Items.Add($"{currentYear}-{currentYear + 1}")
        combo_Entry2.Items.Add($"{currentYear + 1}-{currentYear + 2}")
        combo_Entry3.Items.Add($"{currentYear + 2}-{currentYear + 3}")
        combo_Entry4.Items.Add($"{currentYear + 3}-{currentYear + 4}")
        combo_Entry5.Items.Add($"{currentYear + 4}-{currentYear + 5}")

        ' Set default selections
        combo_Entry.SelectedIndex = 0
        combo_Entry2.SelectedIndex = 0
        combo_Entry3.SelectedIndex = 0
        combo_Entry4.SelectedIndex = 0
        combo_Entry5.SelectedIndex = 0
    End Sub


    Private Sub ComboGrade_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboGrade.SelectedIndexChanged
        ' Exit if nothing is selected
        If ComboGrade.SelectedItem Is Nothing Then Exit Sub

        Dim selectedGrade As String = ComboGrade.SelectedItem.ToString().Trim()

        ' Clear all dependent ComboBoxes
        ComboGrade2.Items.Clear()
        ComboGrade3.Items.Clear()
        ComboGrade4.Items.Clear()
        ComboGrade5.Items.Clear()
        ComboSection.Items.Clear()
        ComboSection2.Items.Clear()
        ComboSection3.Items.Clear()
        ComboSection4.Items.Clear()
        ComboSection5.Items.Clear()

        ' Load values based on grade selection
        If selectedGrade = "K-1" OrElse selectedGrade = "K-2" OrElse selectedGrade = "K-1 or K2" Then
            ComboGrade2.Items.Add("K-2")
            ComboGrade3.Items.Add(" ")
            ComboGrade4.Items.Add("  ")
            ComboGrade5.Items.Add("   ")

            Dim kinderSections() As String = {"Holy Angels", "Holy Angels"}
            For Each sec As String In kinderSections
                ComboSection.Items.Add(sec)
                ComboSection2.Items.Add(sec)
                ComboSection3.Items.Add(" ")
                ComboSection4.Items.Add(" ")
                ComboSection5.Items.Add(" ")
            Next

        ElseIf selectedGrade.Contains("J-7") OrElse selectedGrade.Contains("J-8") OrElse
           selectedGrade.Contains("J-9") OrElse selectedGrade.Contains("J-10") Then
            ComboGrade2.Items.Add("J-8")
            ComboGrade3.Items.Add("J-9")
            ComboGrade4.Items.Add("J-10")
            Dim juniorSections() As String = {
    "St. Joseph",
    "St. Michael",
    "St. Paul",
    "St. Matthew",
    "St. Philomena",
    "St. Lorenzo Ruiz",
    "St. Pedro Calungsod",
    "Our Lady of Assumption",
    "St. Therese",
    "St. Christine"
}
            For Each sec As String In juniorSections
                ComboSection.Items.Add(sec)
                ComboSection2.Items.Add(sec)
                ComboSection3.Items.Add(sec)
                ComboSection4.Items.Add(sec)
                ComboSection5.Items.Add(sec)
            Next

        ElseIf selectedGrade = "S-11" OrElse selectedGrade = "S-12" OrElse selectedGrade = "S-11 Or S-12" Then
            ComboGrade2.Items.Add("S-12")
            ComboGrade3.Items.Add(" ")
            ComboGrade4.Items.Add("  ")
            ComboGrade5.Items.Add("   ")

            Dim strands() As String = {"STEM", "ABM", "HUMSS", "GAS", "TVL", "ARTS & DESIGN", "SPORTS"}
            For Each strand As String In strands
                ComboSection.Items.Add(strand)
                ComboSection2.Items.Add(strand)
                ComboSection5.Items.Add(strand)
                ComboSection3.Items.Add(" ")
                ComboSection4.Items.Add(" ")
            Next
        End If

        ' Set default selections safely
        ComboGrade2.SelectedIndex = If(ComboGrade2.Items.Count > 0, 0, -1)
        ComboGrade3.SelectedIndex = If(ComboGrade3.Items.Count > 0, 0, -1)
        ComboGrade4.SelectedIndex = If(ComboGrade4.Items.Count > 0, 0, -1)
        ComboGrade5.SelectedIndex = If(ComboGrade5.Items.Count > 0, 0, -1)

        ComboSection.SelectedIndex = If(ComboSection.Items.Count > 0, 0, -1)
        ComboSection2.SelectedIndex = If(ComboSection2.Items.Count > 0, 0, -1)
        ComboSection3.SelectedIndex = If(ComboSection3.Items.Count > 0, 0, -1)
        ComboSection4.SelectedIndex = If(ComboSection4.Items.Count > 0, 0, -1)
        ComboSection5.SelectedIndex = If(ComboSection5.Items.Count > 0, 0, -1)
    End Sub

    Private Sub CheckForDuplicateSelections(sender As Object, e As EventArgs)
        Dim selectedGrades As New List(Of String)

        ' Collect selected grades
        If ComboGrade2.SelectedIndex <> -1 Then selectedGrades.Add(ComboGrade2.SelectedItem.ToString())
        If ComboGrade3.SelectedIndex <> -1 Then selectedGrades.Add(ComboGrade3.SelectedItem.ToString())
        If ComboGrade4.SelectedIndex <> -1 Then selectedGrades.Add(ComboGrade4.SelectedItem.ToString())
        If ComboGrade5.SelectedIndex <> -1 Then selectedGrades.Add(ComboGrade5.SelectedItem.ToString())

        ' Check for duplicates
        If selectedGrades.Count <> selectedGrades.Distinct().Count() Then
            MessageBox.Show("Error: Duplicate grade selections are not allowed!", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            ' Reset the last selected ComboBox
            Dim combo As ComboBox = TryCast(sender, ComboBox)
            If sender IsNot Nothing Then sender.SelectedIndex = -1
        End If
    End Sub




    Private Sub ComboSection_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboSection.SelectedIndexChanged
        If ComboSection.SelectedItem Is Nothing Then Exit Sub

        Dim selectedSection As String = ComboSection.SelectedItem.ToString()

        ' If "=" is selected, show all sections and strands
        If selectedSection = "St. Joseph" Then
            Dim kinder() As String = {"Holy Angels", "Holy Angels"}
            Dim sections() As String = {
    "St. Joseph",
    "St. Michael",
    "St. Paul",
    "St. Matthew",
    "St. Philomena",
    "St. Lorenzo Ruiz",
    "St. Pedro Calungsod",
    "Our Lady of Assumption",
    "St. Therese",
    "St. Christine"
}
            Dim strands() As String = {"STEM", "ABM", "HUMSS", "GAS", "TVL", "ARTS & DESIGN", "SPORTS"}

            ' Clear existing items
            ComboSection.Items.Clear()
            ComboSection2.Items.Clear()
            ComboSection3.Items.Clear()
            ComboSection4.Items.Clear()
            ComboSection5.Items.Clear()

            ' Add Kinder Sections
            For Each kin As String In kinder
                ComboSection.Items.Add(kin)
                ComboSection2.Items.Add(kin)
            Next

            ' Add Grade Sections
            For Each sec As String In sections
                ComboSection.Items.Add(sec)
                ComboSection2.Items.Add(sec)
                ComboSection3.Items.Add(sec)
                ComboSection4.Items.Add(sec)
            Next

            ' Add Strands
            For Each str As String In strands
                ComboSection5.Items.Add(str)
            Next

            ' Set default selections
            If ComboSection.Items.Count > 0 Then ComboSection.SelectedIndex = 0
            If ComboSection2.Items.Count > 0 Then ComboSection.SelectedIndex = 0
            If ComboSection3.Items.Count > 0 Then ComboSection.SelectedIndex = 0
            If ComboSection4.Items.Count > 0 Then ComboSection2.SelectedIndex = 0
            If ComboSection5.Items.Count > 0 Then ComboSection5.SelectedIndex = 0
        End If
    End Sub
    Private Sub CalculateBMI(txtHeight As System.Windows.Forms.TextBox, txtWeight As System.Windows.Forms.TextBox, txtBMI As System.Windows.Forms.TextBox)
        Dim height As Decimal
        Dim weight As Decimal

        ' Ensure valid numeric input
        If Decimal.TryParse(txtHeight.Text, height) AndAlso Decimal.TryParse(txtWeight.Text, weight) Then
            ' Convert height from cm to meters if greater than 10
            If height > 10 Then height /= 100

            ' Calculate BMI
            If height > 0 Then
                Dim bmi As Decimal = Math.Round(weight / (height * height), 1)
                Dim category As String = GetBMICategory(bmi)
                txtBMI.Text = bmi.ToString() & " (" & category & ")"
            Else
                txtBMI.Text = ""
            End If
        Else
            txtBMI.Text = ""
        End If
    End Sub

    Private Function GetBMICategory(bmi As Decimal) As String
        Select Case bmi
            Case < 18.5
                Return "Underweight"
            Case 18.5 To 24.9
                Return "Normal Weight"
            Case 25 To 29.9
                Return "Overweight"
            Case Else
                Return "Obese"
        End Select
    End Function

    ' Call the function inside each TextChanged event
    Private Sub txtHeight_TextChanged(sender As Object, e As EventArgs) Handles txtHeight.TextChanged, txtWeight.TextChanged
        CalculateBMI(txtHeight, txtWeight, txtBMI)
    End Sub

    Private Sub txtHeight2_TextChanged(sender As Object, e As EventArgs) Handles txtHeight2.TextChanged, txtWeight2.TextChanged
        CalculateBMI(txtHeight2, txtWeight2, txtBMI2)
    End Sub

    Private Sub txtHeight3_TextChanged(sender As Object, e As EventArgs) Handles txtHeight3.TextChanged, txtWeight3.TextChanged
        CalculateBMI(txtHeight3, txtWeight3, txtBMI3)
    End Sub

    Private Sub txtHeight4_TextChanged(sender As Object, e As EventArgs) Handles txtHeight4.TextChanged, txtWeight4.TextChanged
        CalculateBMI(txtHeight4, txtWeight4, txtBMI4)
    End Sub

    Private Sub txtHeight5_TextChanged(sender As Object, e As EventArgs) Handles txtHeight5.TextChanged, txtWeight5.TextChanged
        CalculateBMI(txtHeight5, txtWeight5, txtBMI5)
    End Sub

    Private Sub ComboSection2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboSection2.SelectedIndexChanged

    End Sub

    Private Sub ComboSection3_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboSection3.SelectedIndexChanged

    End Sub

    Private Sub ComboSection4_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboSection4.SelectedIndexChanged

    End Sub

    Private Sub ComboSection5_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboSection5.SelectedIndexChanged

    End Sub

    Private Sub txtExamined_TextChanged(sender As Object, e As EventArgs) Handles txtExamined.TextChanged
        AutoFillNurseInfo(txtPatientID.Text)
        AutoFillNurseInfo(PatientID)

    End Sub

    Private Sub ComboGrade2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboGrade2.SelectedIndexChanged

    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub

















    'txtGenSurID
    'txtPatiendID
    'txtHeight
    'txtWeight'
    'txtBMI
    'txtTemperature
    'txtBP
    'txtPR
    'txtBlood
    'txtRespiration
    'txtOxygen
    'txtExamined
    'txtVR
    'txtVL
    'txtVGR
    'txtVGL
    'txtHR
    'txtHL
    'txtFindings
    'combo_Entry
    'combo_Grade
    'combo_Section


End Class
