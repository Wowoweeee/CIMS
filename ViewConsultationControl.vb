Imports MySql.Data.MySqlClient

Public Class ViewConsultationControl

    Public Sub UpdateConsultationDetails(reader As MySqlDataReader)
        ' Update Patient ID based on Student or Employee
        If reader("StudentPatientID") IsNot DBNull.Value Then
            PatientID.Text = reader("StudentPatientID").ToString()
        ElseIf reader("EmployeePatientID") IsNot DBNull.Value Then
            PatientID.Text = reader("EmployeePatientID").ToString()
        End If

        ' Update consultation-specific details
        ConsultationID.Text = reader("consultationID").ToString()
        Diagnosis.Text = reader("diagnosis").ToString()
        Treatment.Text = reader("treatment").ToString()
        Height.Text = reader("con_height").ToString()
        Weight.Text = reader("con_weight").ToString()
        Temperature.Text = reader("con_temperature").ToString()
        BP.Text = reader("con_bp").ToString()
        Notes.Text = reader("con_note").ToString()
        ExaminedBy.Text = reader("ExaminedBy").ToString()
        CaseYear.Text = reader("CasesYear").ToString()
        AbdominalPain.Text = reader("AbdominalPain").ToString()
        Allergies.Text = reader("Allergies").ToString()
        Colds.Text = reader("Colds").ToString()
        Cough.Text = reader("Cough").ToString()
        DifficultyofBreathing.Text = reader("DifficultyOfBreathing").ToString()
        Dysmenorrhea.Text = reader("Dysmenorrhea").ToString()
        Fever.Text = reader("Fever").ToString()
        Headeache.Text = reader("Headache").ToString()
        Toothache.Text = reader("Toothache").ToString()
        Wounds.Text = reader("Wounds").ToString()
        GradeSection.Text = reader("GradeSec").ToString()
        Datee.Text = reader("visitDate").ToString()
        lblSeverity.Text = reader("Severity").ToString()
        lblCaseDetails.Text = reader("CaseDetails").ToString()
    End Sub

    Public Sub SetConsultationDefaultValues()
        ' Set default values for consultation details
        PatientID.Text = ""
        ConsultationID.Text = ""
        Diagnosis.Text = ""
        Treatment.Text = ""
        Height.Text = ""
        Weight.Text = ""
        Temperature.Text = ""
        BP.Text = ""
        Notes.Text = ""
        ExaminedBy.Text = ""
        CaseYear.Text = ""
        lblSeverity.Text = ""
        lblCaseDetails.Text = ""

        ' Set default values for symptoms details
        AbdominalPain.Text = ""
        Allergies.Text = ""
        Colds.Text = ""
        Cough.Text = ""
        DifficultyofBreathing.Text = ""
        Dysmenorrhea.Text = ""
        Fever.Text = ""
        Headeache.Text = ""
        Toothache.Text = ""
        Wounds.Text = ""

        ' Set default values for additional details
        GradeSection.Text = ""
        Datee.Text = ""

    End Sub


End Class
