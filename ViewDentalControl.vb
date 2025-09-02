Imports MySql.Data.MySqlClient

Public Class ViewDentalControl

    Public Sub UpdateDentalDetails(reader As MySqlDataReader)
        ' Update Patient ID based on Student or Employee
        If reader("StudentPatientID") IsNot DBNull.Value Then
            PatientID.Text = reader("StudentPatientID").ToString()
        ElseIf reader("EmployeePatientID") IsNot DBNull.Value Then
            PatientID.Text = reader("EmployeePatientID").ToString()
        End If

        ' Update dental-specific details
        DentalID.Text = reader("DentalID").ToString()
        SchoolEntry.Text = reader("SchoolEntry").ToString()
        Grade.Text = reader("Grade").ToString()
        Examination.Text = reader("Examination").ToString()
        Decay.Text = reader("WithDecayCavity").ToString()
        NoDecay.Text = reader("NoDecayCavity").ToString()
        Fillings.Text = reader("WithFillingsCrownsBridges").ToString()
        NoFillings.Text = reader("NoFillingsCrownsBridges").ToString()
        Chips.Text = reader("WithChipsCracks").ToString()
        NoChips.Text = reader("NoChipsCracks").ToString()
        Urgent.Text = reader("YesUrgent").ToString()
        Additional.Text = reader("Remarks").ToString()
        ExaminedBy.Text = reader("ExaminedBy").ToString()
        Datee.Text = reader("Date").ToString()
    End Sub
    Public Sub SetDefaultValues()
        ' Set default values for the dental form fields
        DentalID.Text = ""
        PatientID.Text = ""
        SchoolEntry.Text = ""    ' Assuming it's a TextBox or Label
        Grade.Text = ""          ' Assuming it's a TextBox or Label
        Examination.Text = ""    ' Assuming it's a TextBox or Label
        Decay.Text = ""
        NoDecay.Text = ""
        Fillings.Text = ""
        NoFillings.Text = ""
        Chips.Text = ""
        NoChips.Text = ""
        Urgent.Text = ""
        Additional.Text = ""
        ExaminedBy.Text = ""
        Datee.Text = ""
    End Sub
    Private Sub DisplayCurrentSchoolYear()
        Dim currentYear As Integer = DateTime.Now.Year
        Dim previousYear As Integer = currentYear - 1
        Dim nextYear As Integer = currentYear + 1

        ' If the month is between January and May, use (PreviousYear - CurrentYear)
        ' Otherwise, use (CurrentYear - NextYear)
        Dim schoolYear As String
        If DateTime.Now.Month <= 5 Then
            schoolYear = previousYear.ToString() & "-" & currentYear.ToString()
        Else
            schoolYear = currentYear.ToString() & "-" & nextYear.ToString()
        End If

        lblDentalSchoolYear.Text = schoolYear
    End Sub

    Private Sub ViewStudentControl_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DisplayCurrentSchoolYear()
    End Sub


End Class
