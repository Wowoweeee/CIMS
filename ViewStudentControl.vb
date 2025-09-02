Imports MySql.Data.MySqlClient

Public Class ViewStudentControl
    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint
        'grade
    End Sub
    Private Sub ViewStudentControl_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DisplayCurrentSchoolYear()
    End Sub
    Public Sub UpdateStudentDetails(reader As MySqlDataReader)
        ' Helper function to get safe string values or return an empty string
        Dim GetSafeString = Function(columnName As String) As String
                                If reader.IsDBNull(reader.GetOrdinal(columnName)) Then
                                    Return ""
                                Else
                                    Return reader(columnName).ToString()
                                End If
                            End Function

        ' Assuming you have labels to display the student information in your panel
        PatientID.Text = GetSafeString("patientID")
        ID.Text = GetSafeString("studentID")
        FirstName.Text = GetSafeString("Fname")
        MiddleName.Text = GetSafeString("Mname")
        LastName.Text = GetSafeString("Lname")
        Gender1.Text = GetSafeString("Gender")
        Age.Text = GetSafeString("Age")
        HomeAddress.Text = GetSafeString("HomeAddress")
        CivilStatus.Text = GetSafeString("CivilStatus")
        Religion.Text = GetSafeString("Religion")
        Nationality.Text = GetSafeString("Nationality")
        ContactNumber.Text = GetSafeString("Contact")
        DateOfBirth.Text = GetSafeString("DateOfBirth")
        PlaceOfBirth.Text = GetSafeString("BirthOfPlace")
        Father.Text = GetSafeString("FathersName")
        fContactNumber.Text = GetSafeString("FConNum")
        fOccupation.Text = GetSafeString("FOccupation")
        Mother.Text = GetSafeString("MothersName")
        mContactNumber.Text = GetSafeString("MConNum")
        mOccupation.Text = GetSafeString("MOccupation")
        Guardian.Text = GetSafeString("GuardianName")
        gContactNumber.Text = GetSafeString("GConNum")
        gOccupation.Text = GetSafeString("GOccupation")
        gAddress.Text = GetSafeString("GAddress")
        Address.Text = GetSafeString("PAddress")
        Allergies.Text = GetSafeString("akallergy")
        Surgeries.Text = GetSafeString("hisOfSur")
        Disease.Text = GetSafeString("hisOfDis")
        Additional.Text = GetSafeString("adNote")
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

        lblSchoolYear.Text = schoolYear
    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub
End Class

'this is the labels that you should fetch base on the datagrid
'PatientID", "FirstName", "HomeAddress", "CivilStatus", "PlaceOfBirth", "SchoolID", "MiddleName", 
'ContactNumber", "DateOfBirth", "Nationality", "GradeSection", "LastName", "Gender1", "Age", "Religion", 
'Father", "fOccupation", "fContactNumber", "Mother", "mOccupation", "mContactNumber", "Address", 
'Guardian", "gOccupation", "gContactNumber", "gAddress", "Allergies", "Surgeries", "Disease", "Additional"