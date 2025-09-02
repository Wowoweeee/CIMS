Imports MySql.Data.MySqlClient

Public Class ViewReferralControl

    Public Sub UpdateReferralDetails(reader As MySqlDataReader)
        ' Update Patient ID based on Student or Employee
        If reader("StudentPatientID") IsNot DBNull.Value Then
            PatientName.Text = reader("StudentPatientID").ToString()
        ElseIf reader("EmployeePatientID") IsNot DBNull.Value Then
            PatientName.Text = reader("EmployeePatientID").ToString()
        End If

        PatientName.Text = reader("PatientName").ToString()
        NurseName.Text = reader("NurseName").ToString()
        Forr.Text = reader("For").ToString()  ' Ensure that Forr field is mapped correctly

        ' Set other values
        Age.Text = reader("Age").ToString()
        Gender.Text = reader("Gender").ToString()
        ReferralID.Text = reader("ReferralID").ToString()
        ConsultationID.Text = reader("ConsultationID").ToString()
        DateofReferral.Text = reader("DateOfReferral").ToString()
        ChiefComplaint.Text = reader("ChiefComplaint").ToString()
        Impression.Text = reader("Impression").ToString()
        DateofDisposition.Text = reader("DateOfDisposition").ToString()
        NotAccepted.Text = reader("NotAccepted").ToString()
        HospitalAdmission.Text = reader("HospitalAdmission").ToString()
        OPDTreatment.Text = reader("OPDTreatment").ToString()
        ERTreatment.Text = reader("ERTreatment").ToString()
        Others.Text = reader("Others").ToString()
        Remarks.Text = reader("Remarks").ToString()
    End Sub
    Public Sub SetReferralDefaultValues()
        ' Set default values for the referral form fields
        PatientName.Text = ""
        NurseName.Text = ""
        Forr.Text = ""
        Age.Text = ""
        Gender.Text = ""
        ReferralID.Text = ""
        ConsultationID.Text = ""
        DateofReferral.Text = ""
        ChiefComplaint.Text = ""
        Impression.Text = ""
        DateofDisposition.Text = ""
        NotAccepted.Text = ""
        HospitalAdmission.Text = ""
        OPDTreatment.Text = ""
        ERTreatment.Text = ""
        Others.Text = ""
        Remarks.Text = ""
    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub PatientName_Click(sender As Object, e As EventArgs) Handles PatientName.Click

    End Sub
End Class
