Imports MySql.Data.MySqlClient

Public Class ViewEmployeeControl
    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub
    Private Sub ViewStudentControl_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DisplayCurrentSchoolYear()
    End Sub
    Public Sub UpdateEmployeeDetails(reader As MySqlDataReader)
        ' Update labels with employee profile information from employeeprofile table
        PatientID.Text = reader("patientID").ToString()
        ID.Text = reader("employeeID").ToString()
        LastName.Text = reader("eLname").ToString()
        FirstName.Text = reader("eFname").ToString()
        MiddleName.Text = reader("eMname").ToString()
        Gender.Text = reader("eGender").ToString()
        Age.Text = reader("eAge").ToString()
        HomeAddress.Text = reader("eHomeAddress").ToString()
        CivilStatus.Text = reader("eCivilStatus").ToString()
        Religion.Text = reader("eReligion").ToString()
        Nationality.Text = reader("eNationality").ToString()
        ContactNumber.Text = reader("eContact").ToString()
        DateOfBirth.Text = reader("eDateOfBirth").ToString()
        PlaceOfBirth.Text = reader("eBirthOfPlace").ToString()

        ' In case of emergency details
        EName.Text = reader("IOEname").ToString()
        ContactNumber1.Text = reader("IOEconNum").ToString()
        Relationship.Text = reader("IOErelationship").ToString()
        Occupation.Text = reader("IOEoccupation").ToString()
        Address.Text = reader("IOEaddress").ToString()

        ' Medical and additional notes
        Allergies.Text = reader("eakallergy").ToString()
        Disease.Text = reader("eHisOfDis").ToString()
        Surgeries.Text = reader("eHisOfSur").ToString()
        Additional.Text = reader("eAdNote").ToString()

        ' Employee position
        Position.Text = reader("position").ToString()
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

        lblEmployeeSchoolYear.Text = schoolYear
    End Sub
End Class
