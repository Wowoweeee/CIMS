Imports MySql.Data.MySqlClient

Public Class ViewGenSurControl

    Private Sub ViewGenSurControl_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim conn As New MySqlConnection("server=localhost;userid=root;password=-gold123456789;database=XavierAcademy")
        Dim patientIDValue As String = PatientID.Text.Trim()

        Try
            conn.Open()

            ' Check in studentsprofile first
            Dim studentCmd As New MySqlCommand("SELECT StudentID FROM studentsprofile WHERE PatientID = @PatientID", conn)
            studentCmd.Parameters.AddWithValue("@PatientID", patientIDValue)

            Dim reader As MySqlDataReader = studentCmd.ExecuteReader()
            If reader.Read() Then
                lblGradeorPosition.Text = "Grade/Sec::"
                reader.Close()
            Else
                reader.Close()

                ' Check in employeeprofile if not found in studentsprofile
                Dim empCmd As New MySqlCommand("SELECT employeeID FROM employeeprofile WHERE PatientID = @PatientID", conn)
                empCmd.Parameters.AddWithValue("@PatientID", patientIDValue)

                reader = empCmd.ExecuteReader()
                If reader.Read() Then
                    lblGradeorPosition.Text = "    Position::"
                End If
                reader.Close()
            End If

        Catch ex As Exception
            MessageBox.Show("Error loading patient data: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Public Sub UpdateGeneralSurveyDetails(reader As MySqlDataReader)

        If reader("StudentPatientID") IsNot DBNull.Value Then
            PatientID.Text = reader("StudentPatientID").ToString()
        ElseIf reader("EmployeePatientID") IsNot DBNull.Value Then
            PatientID.Text = reader("EmployeePatientID").ToString()
        End If

        If reader("StudentPatientID") IsNot DBNull.Value Then
            PatientID.Text = reader("StudentPatientID").ToString()
            lblGradeorPosition.Text = "Grade/Sec::"
        ElseIf reader("EmployeePatientID") IsNot DBNull.Value Then
            PatientID.Text = reader("EmployeePatientID").ToString()
            lblGradeorPosition.Text = "    Position::"
        End If  ' ← THIS WAS MISSING

        GenSurID.Text = reader("GenSurID").ToString()

        SchoolEntry.Text = reader("schoolentry").ToString()
        BloodPressure.Text = reader("bp").ToString()
        Temperature.Text = reader("temperature").ToString()
        Height.Text = reader("height").ToString()
        Weight.Text = reader("weight").ToString()
        PulseRate.Text = reader("pulserate").ToString()
        BMI.Text = reader("bmi").ToString()
        OxygenSaturation.Text = reader("oxygensaturation").ToString()
        RespirationRate.Text = reader("respirationrate").ToString()
        BloodGlucose.Text = reader("bloodglucose").ToString()
        HL.Text = reader("hearingL").ToString()
        HR.Text = reader("hearingR").ToString()
        VGL.Text = reader("visionglassesL").ToString()
        VGR.Text = reader("visionglassesR").ToString()
        VWL.Text = reader("visionL").ToString()
        VWR.Text = reader("visionR").ToString()
        ExaminedBy.Text = reader("examinedby").ToString()
        OSF.Text = reader("osf").ToString()
        lblGrade.Text = reader("grade").ToString()
        lblSection.Text = reader("section").ToString()

        If reader.GetOrdinal("schoolentry2") >= 0 Then
            SchoolEntry2.Text = reader("schoolentry2").ToString()
        End If

        SchoolEntry2.Text = reader("schoolentry2").ToString()
        BloodPressure2.Text = reader("bp2").ToString()
        Temperature2.Text = reader("temperature2").ToString()
        Height2.Text = reader("height2").ToString()
        Weight2.Text = reader("weight2").ToString()
        PulseRate2.Text = reader("pulserate2").ToString()
        BMI2.Text = reader("bmi2").ToString()
        OxygenSaturation2.Text = reader("oxygensaturation2").ToString()
        RespirationRate2.Text = reader("respirationrate2").ToString()
        BloodGlucose2.Text = reader("bloodglucose2").ToString()
        HL2.Text = reader("hearingL2").ToString()
        HR2.Text = reader("hearingR2").ToString()
        VGL2.Text = reader("visionglassesL2").ToString()
        VGR2.Text = reader("visionglassesR2").ToString()
        VWL2.Text = reader("visionL2").ToString()
        VWR2.Text = reader("visionR2").ToString()
        ExaminedBy2.Text = reader("examinedby2").ToString()
        OSF2.Text = reader("osf2").ToString()
        lblGrade2.Text = reader("grade2").ToString()
        lblSection2.Text = reader("section2").ToString()

        SchoolEntry3.Text = reader("schoolentry3").ToString()
        BloodPressure3.Text = reader("bp3").ToString()
        Temperature3.Text = reader("temperature3").ToString()
        Height3.Text = reader("height3").ToString()
        Weight3.Text = reader("weight3").ToString()
        PulseRate3.Text = reader("pulserate3").ToString()
        BMI3.Text = reader("bmi3").ToString()
        OxygenSaturation3.Text = reader("oxygensaturation3").ToString()
        RespirationRate3.Text = reader("respirationrate3").ToString()
        BloodGlucose3.Text = reader("bloodglucose3").ToString()
        HL3.Text = reader("hearingL3").ToString()
        HR3.Text = reader("hearingR3").ToString()
        VGL3.Text = reader("visionglassesL3").ToString()
        VGR3.Text = reader("visionglassesR3").ToString()
        VWL3.Text = reader("visionL3").ToString()
        VWR3.Text = reader("visionR3").ToString()
        ExaminedBy3.Text = reader("examinedby3").ToString()
        OSF3.Text = reader("osf3").ToString()
        lblGrade3.Text = reader("grade3").ToString()
        lblSection3.Text = reader("section3").ToString()


        SchoolEntry4.Text = reader("schoolentry4").ToString()
        BloodPressure4.Text = reader("bp4").ToString()
        Temperature4.Text = reader("temperature4").ToString()
        Height4.Text = reader("height4").ToString()
        Weight4.Text = reader("weight4").ToString()
        PulseRate4.Text = reader("pulserate4").ToString()
        BMI4.Text = reader("bmi4").ToString()
        OxygenSaturation4.Text = reader("oxygensaturation4").ToString()
        RespirationRate4.Text = reader("respirationrate4").ToString()
        BloodGlucose4.Text = reader("bloodglucose4").ToString()
        HL4.Text = reader("hearingL4").ToString()
        HR4.Text = reader("hearingR4").ToString()
        VGL4.Text = reader("visionglassesL4").ToString()
        VGR4.Text = reader("visionglassesR4").ToString()
        VWL4.Text = reader("visionL4").ToString()
        VWR4.Text = reader("visionR4").ToString()
        ExaminedBy4.Text = reader("examinedby4").ToString()
        OSF4.Text = reader("osf4").ToString()
        lblGrade4.Text = reader("grade4").ToString()
        lblSection4.Text = reader("section4").ToString()

        SchoolEntry5.Text = reader("schoolentry5").ToString()
        BloodPressure5.Text = reader("bp5").ToString()
        Temperature5.Text = reader("temperature5").ToString()
        Height5.Text = reader("height5").ToString()
        Weight5.Text = reader("weight5").ToString()
        PulseRate5.Text = reader("pulserate5").ToString()
        BMI5.Text = reader("bmi5").ToString()
        OxygenSaturation5.Text = reader("oxygensaturation5").ToString()
        RespirationRate5.Text = reader("respirationrate5").ToString()
        BloodGlucose5.Text = reader("bloodglucose5").ToString()
        HL5.Text = reader("hearingL5").ToString()
        HR5.Text = reader("hearingR5").ToString()
        VGL5.Text = reader("visionglassesL5").ToString()
        VGR5.Text = reader("visionglassesR5").ToString()
        VWL5.Text = reader("visionL5").ToString()
        VWR5.Text = reader("visionR5").ToString()
        ExaminedBy5.Text = reader("examinedby5").ToString()
        OSF5.Text = reader("osf5").ToString()
        lblGrade5.Text = reader("grade5").ToString()
        lblSection5.Text = reader("section5").ToString()


    End Sub

    Public Sub SetGeneralSurveyDefaultValues()
        ' Reset Patient ID based on Student or Employee
        PatientID.Text = ""

        ' Reset General Survey ID
        GenSurID.Text = ""

        ' Reset Survey Details
        SchoolEntry.Text = ""
        BloodPressure.Text = ""
        Temperature.Text = ""
        Height.Text = ""
        Weight.Text = ""
        PulseRate.Text = ""
        BMI.Text = ""
        OxygenSaturation.Text = ""
        RespirationRate.Text = ""
        BloodGlucose.Text = ""
        HL.Text = ""
        HR.Text = ""
        VGL.Text = ""
        VGR.Text = ""
        VWL.Text = ""
        VWR.Text = ""
        ExaminedBy.Text = ""
        OSF.Text = ""
        lblGrade.Text = ""
        lblSection.Text = ""

        ' Reset additional survey details for SchoolEntry2
        SchoolEntry2.Text = ""
        BloodPressure2.Text = ""
        Temperature2.Text = ""
        Height2.Text = ""
        Weight2.Text = ""
        PulseRate2.Text = ""
        BMI2.Text = ""
        OxygenSaturation2.Text = ""
        RespirationRate2.Text = ""
        BloodGlucose2.Text = ""
        HL2.Text = ""
        HR2.Text = ""
        VGL2.Text = ""
        VGR2.Text = ""
        VWL2.Text = ""
        VWR2.Text = ""
        ExaminedBy2.Text = ""
        OSF2.Text = ""
        lblGrade2.Text = ""
        lblSection2.Text = ""

        ' Reset additional survey details for SchoolEntry3
        SchoolEntry3.Text = ""
        BloodPressure3.Text = ""
        Temperature3.Text = ""
        Height3.Text = ""
        Weight3.Text = ""
        PulseRate3.Text = ""
        BMI3.Text = ""
        OxygenSaturation3.Text = ""
        RespirationRate3.Text = ""
        BloodGlucose3.Text = ""
        HL3.Text = ""
        HR3.Text = ""
        VGL3.Text = ""
        VGR3.Text = ""
        VWL3.Text = ""
        VWR3.Text = ""
        ExaminedBy3.Text = ""
        OSF3.Text = ""
        lblGrade3.Text = ""
        lblSection3.Text = ""

        ' Reset additional survey details for SchoolEntry4
        SchoolEntry4.Text = ""
        BloodPressure4.Text = ""
        Temperature4.Text = ""
        Height4.Text = ""
        Weight4.Text = ""
        PulseRate4.Text = ""
        BMI4.Text = ""
        OxygenSaturation4.Text = ""
        RespirationRate4.Text = ""
        BloodGlucose4.Text = ""
        HL4.Text = ""
        HR4.Text = ""
        VGL4.Text = ""
        VGR4.Text = ""
        VWL4.Text = ""
        VWR4.Text = ""
        ExaminedBy4.Text = ""
        OSF4.Text = ""
        lblGrade4.Text = ""
        lblSection4.Text = ""

        ' Reset additional survey details for SchoolEntry5
        SchoolEntry5.Text = ""
        BloodPressure5.Text = ""
        Temperature5.Text = ""
        Height5.Text = ""
        Weight5.Text = ""
        PulseRate5.Text = ""
        BMI5.Text = ""
        OxygenSaturation5.Text = ""
        RespirationRate5.Text = ""
        BloodGlucose5.Text = ""
        HL5.Text = ""
        HR5.Text = ""
        VGL5.Text = ""
        VGR5.Text = ""
        VWL5.Text = ""
        VWR5.Text = ""
        ExaminedBy5.Text = ""
        OSF5.Text = ""
        lblGrade5.Text = ""
        lblSection5.Text = ""
    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub


End Class
