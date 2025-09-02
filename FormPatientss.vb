Imports System.Drawing.Printing
Imports MySql.Data.MySqlClient

Public Class Formpatientss
    ' Create instances of PrintDocument and PrintPreviewDialog
    Private WithEvents printDoc As New PrintDocument()
    Private WithEvents printPreviewDialog As New PrintPreviewDialog()
    Private selectedPatientID As String = String.Empty

    Private Students As New Students()
    Private Employee As New Employee()
    Private GeneralSurvey As New GeneralSurvey()
    Private Consultation As New Consultation()
    Private Dentals As New Dentals()
    Private Referral As New Referral()


    Public Sub New()
        InitializeComponent()
        Dim conIn As New ConIn()
        conIn.ParentFormPatientss = Me ' Set the parent form
    End Sub

    Private connString As String = "server=localhost;userid=root;password=-gold123456789;database=xavieracademy"


    Public Sub ReloadForm()
        ' Reset tabs if needed
        If ViewProfileControl IsNot Nothing AndAlso ViewProfileControl.TabPages.Count > 0 Then
            ViewProfileControl.SelectedTab = ViewProfileControl.TabPages(0)
        End If

        ' Reload data and jump to the latest ID
        Try
            LoadData() ' Refresh your DataGridView

            If gdvPatientss.Rows.Count > 0 Then
                ' Get last row index
                Dim lastRowIndex As Integer = gdvPatientss.Rows.Count - 1

                ' Select the last row
                gdvPatientss.ClearSelection()
                gdvPatientss.Rows(lastRowIndex).Selected = True
                gdvPatientss.FirstDisplayedScrollingRowIndex = lastRowIndex

                ' Simulate a cell click to trigger the row click event
                Dim firstVisibleColumn As Integer = 0
                For i As Integer = 0 To gdvPatientss.Columns.Count - 1
                    If gdvPatientss.Columns(i).Visible Then
                        firstVisibleColumn = i
                        Exit For
                    End If
                Next

                gdvPatientss.CurrentCell = gdvPatientss.Rows(lastRowIndex).Cells(firstVisibleColumn)
                gdvPatientss.Rows(lastRowIndex).Selected = True
                gdvPatientss.Focus()
            End If

        Catch ex As Exception
            MessageBox.Show("Error reloading form: " & ex.Message)
        End Try
    End Sub
    Public Sub ReloadFormEmployee()
        ' Make sure the tab is set to Employee
        If ViewProfileControl IsNot Nothing AndAlso ViewProfileControl.TabPages.Count > 1 Then
            ' Assuming Employee tab is at index 1 (adjust if necessary)
            ViewProfileControl.SelectedTab = ViewProfileControl.TabPages(1)
        End If

        ' Reload Employee data
        Try
            LoadData(isEmployeeTab:=True)

            If gdvPatientss.Rows.Count > 0 Then
                Dim lastRowIndex As Integer = gdvPatientss.Rows.Count - 1

                ' Select the last row
                gdvPatientss.ClearSelection()
                gdvPatientss.Rows(lastRowIndex).Selected = True
                gdvPatientss.FirstDisplayedScrollingRowIndex = lastRowIndex

                ' Simulate a cell click
                Dim firstVisibleColumn As Integer = 0
                For i As Integer = 0 To gdvPatientss.Columns.Count - 1
                    If gdvPatientss.Columns(i).Visible Then
                        firstVisibleColumn = i
                        Exit For
                    End If
                Next

                gdvPatientss.CurrentCell = gdvPatientss.Rows(lastRowIndex).Cells(firstVisibleColumn)
                gdvPatientss.Rows(lastRowIndex).Selected = True
                gdvPatientss.Focus()
            End If

        Catch ex As Exception
            MessageBox.Show("Error reloading employee data: " & ex.Message)
        End Try
    End Sub

    Private currentPage As Integer = 0
    Private pageSize As Integer = 20
    Private totalRecords As Integer = 0
    Public Sub LoadData(Optional isEmployeeTab As Boolean = False)
        Using conn As New MySqlConnection(connString)
            Dim query As String

            If isEmployeeTab Then
                query = "
            SELECT DISTINCT ep.patientID AS ID, ep.eLname AS Lname, ep.eFname AS Fname, ep.eMname AS Mname,
            IFNULL(NULLIF(gs.EmployeePatientID, 'N/A'), '') AS GeneralSurveyID,
            IFNULL(NULLIF(c.EmployeePatientID, 'N/A'), '') AS ConsultationID,
            IFNULL(NULLIF(d.EmployeePatientID, 'N/A'), '') AS DentalID,
            IFNULL(NULLIF(r.EmployeePatientID, 'N/A'), '') AS ReferralID,
            c.consultationID
            FROM employeeprofile ep
            LEFT JOIN generalsurvey gs ON ep.patientID = gs.EmployeePatientID
            LEFT JOIN consultation c ON ep.patientID = c.EmployeePatientID
            LEFT JOIN dental d ON ep.patientID = d.EmployeePatientID
            LEFT JOIN referral r ON ep.patientID = r.EmployeePatientID"
            Else
                query = "
            SELECT DISTINCT sp.patientID AS ID, sp.Lname, sp.Fname, sp.Mname,
            IFNULL(NULLIF(gs.StudentPatientID, 'N/A'), '') AS GeneralSurveyID,
            IFNULL(NULLIF(c.StudentPatientID, 'N/A'), '') AS ConsultationID,
            IFNULL(NULLIF(d.StudentPatientID, 'N/A'), '') AS DentalID,
            IFNULL(NULLIF(r.StudentPatientID, 'N/A'), '') AS ReferralID,
            c.consultationID
            FROM studentsprofile sp
            LEFT JOIN generalsurvey gs ON sp.patientID = gs.StudentPatientID
            LEFT JOIN consultation c ON sp.patientID = c.StudentPatientID
            LEFT JOIN dental d ON sp.patientID = d.StudentPatientID
            LEFT JOIN referral r ON sp.patientID = r.StudentPatientID"
            End If

            Using cmd As New MySqlCommand(query, conn)
                conn.Open()
                Dim adapter As New MySqlDataAdapter(cmd)
                Dim table As New DataTable()
                adapter.Fill(table)

                ' Calculate total records
                totalRecords = table.Rows.Count

                ' Apply pagination logic
                Dim paginatedTable As DataTable = table.Clone() ' Clone the structure

                ' Get the rows for the current page
                For i As Integer = currentPage * pageSize To Math.Min((currentPage + 1) * pageSize - 1, totalRecords - 1)
                    paginatedTable.ImportRow(table.Rows(i))
                Next

                ' Bind the paginated data to the grid view
                gdvPatientss.DataSource = Nothing
                gdvPatientss.DataSource = paginatedTable

                ' Update pagination buttons
                UpdatePaginationButtons()
            End Using
        End Using
    End Sub

    Private Sub UpdatePaginationButtons()
        ' Enable or disable buttons based on the current page
        btnPrevious.Enabled = currentPage > 0
        btnNext.Enabled = (currentPage + 1) * pageSize < totalRecords
    End Sub

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        ' Store the currently selected row before switching pages
        SaveSelectedRow()

        If (currentPage + 1) * pageSize < totalRecords Then
            currentPage += 1
            LoadData(isEmployeeSelected) ' Load the new page
            SelectLastRow() ' Select the last row of the new page
        End If
    End Sub

    Private Sub btnPrevious_Click(sender As Object, e As EventArgs) Handles btnPrevious.Click
        ' Store the currently selected row before switching pages
        SaveSelectedRow()

        If currentPage > 0 Then
            currentPage -= 1
            LoadData(isEmployeeSelected) ' Load the previous page
            SelectLastRow() ' Select the last row of the new page
        End If
    End Sub

    Private Sub ViewProfileControl_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ViewProfileControl.SelectedIndexChanged
        ' Fetch the latest ID from the database
        Dim latestEmployeeID As String = GetLatestID(True)
        Dim latestStudentID As String = GetLatestID(False)

        ' Force refresh to ensure the latest ID is always set
        ViewProfileControl.Invalidate()
        ViewProfileControl.DrawMode = TabDrawMode.OwnerDrawFixed

        Select Case ViewProfileControl.SelectedIndex
            Case 0 ' Students tab
                isEmployeeSelected = False
                DisplayControlInTab(Students, TabPage1)
                LoadData(False)
                RestoreSelectedRow()

                ' Show Student search box, hide Employee search box
                txtPatientSearch.Visible = True
                SearchEmployee.Visible = False

            Case 1 ' Employees tab
                isEmployeeSelected = True
                DisplayControlInTab(Employee, TabPage2)
                LoadData(True)
                RestoreSelectedRow()

                ' Show Employee search box, hide Student search box
                txtPatientSearch.Visible = False
                SearchEmployee.Visible = True

            Case 2 ' General Survey
                DisplayControlInTab(GeneralSurvey, TabPage3)
                GeneralSurvey.PatientID = If(isEmployeeSelected, selectedEmployeeID, selectedStudentID)
                GeneralSurvey.txtPatientID.Text = GeneralSurvey.PatientID

            Case 3 ' Consultation
                DisplayControlInTab(Consultation, TabPage4)
                Consultation.PatientID = If(isEmployeeSelected, selectedEmployeeID, selectedStudentID)
                Consultation.txtpatientID.Text = Consultation.PatientID

            Case 4 ' Dental
                DisplayControlInTab(Dentals, TabPage5)
                Dentals.PatientID = If(isEmployeeSelected, selectedEmployeeID, selectedStudentID)
                Dentals.txtpatientID.Text = Dentals.PatientID

            Case 5 ' Referral
                DisplayControlInTab(Referral, TabPage6)
                Referral.PatientID = If(isEmployeeSelected, selectedEmployeeID, selectedStudentID)
                Referral.txtPatientID.Text = Referral.PatientID
        End Select


    End Sub

    Private Sub RestoreSelectedRow()
        If gdvPatientss.Rows.Count = 0 Then Exit Sub ' Prevent errors if no data is loaded

        Dim idToRestore As String = If(isEmployeeSelected, selectedEmployeeID, selectedStudentID)
        If Not String.IsNullOrEmpty(idToRestore) Then
            For Each row As DataGridViewRow In gdvPatientss.Rows
                If row.Cells("ID").Value.ToString() = idToRestore Then
                    row.Selected = True
                    gdvPatientss.CurrentCell = row.Cells(0) ' Ensure selection is visible

                    ' Scroll so the selected row appears at the top
                    Try
                        gdvPatientss.FirstDisplayedScrollingRowIndex = row.Index
                    Catch ex As Exception
                        ' In case of error, ignore (e.g., index out of range)
                    End Try

                    Exit Sub ' Exit once found
                End If
            Next
        End If
    End Sub

    Private Function GetLatestID(isEmployee As Boolean) As String
        Dim latestID As String = ""
        Dim tableName As String = If(isEmployee, "employeeprofile", "studentsprofile")
        Dim idPrefix As String = If(isEmployee, "E", "S")
        Dim query As String = $"SELECT PatientID FROM {tableName} WHERE PatientID LIKE '{idPrefix}%' ORDER BY CAST(SUBSTRING(PatientID, 2) AS UNSIGNED) DESC LIMIT 1"

        Try
            Using conn As New MySqlConnection(connString)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    Dim result As Object = cmd.ExecuteScalar()
                    If result IsNot Nothing Then
                        latestID = result.ToString()
                    Else
                        latestID = idPrefix & "00001" ' Default if no records exist
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error fetching latest Patient ID: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Return latestID
    End Function




    Private Sub ViewProfileControl_DrawItem(sender As Object, e As DrawItemEventArgs) Handles ViewProfileControl.DrawItem
        Dim selectedIndex As Integer = e.Index

        ' Define colors for Student and Employee tabs
        Dim studentColor As Brush = New SolidBrush(Color.DeepSkyBlue)
        Dim employeeColor As Brush = New SolidBrush(Color.DeepPink)
        Dim defaultColor As Brush = New SolidBrush(Color.White) ' Default color for unselected tabs
        Dim relatedTabColor As Brush = New SolidBrush(Color.DeepSkyBlue) ' Color for related tabs

        Dim selectedTextColor As Brush = New SolidBrush(Color.White)
        Dim unselectedTextColor As Brush = New SolidBrush(Color.Black)

        ' Get tab name
        Dim tabName As String = ViewProfileControl.TabPages(selectedIndex).Text

        ' Set tab color based on selection and tab name
        Dim tabColor As Brush
        If selectedIndex = ViewProfileControl.SelectedIndex Then
            If tabName = "Student" Then
                tabColor = studentColor
            ElseIf tabName = "Employee" Then
                tabColor = employeeColor
            ElseIf isStudentSelected Then
                tabColor = studentColor ' Maintain green if student is selected
            ElseIf isEmployeeSelected Then
                tabColor = employeeColor ' Maintain red if employee is selected
            Else
                tabColor = relatedTabColor
            End If
            e.Graphics.FillRectangle(tabColor, e.Bounds)
            e.Graphics.DrawString(tabName, e.Font, selectedTextColor, e.Bounds.X + 10, e.Bounds.Y + 5)
        Else
            e.Graphics.FillRectangle(defaultColor, e.Bounds)
            e.Graphics.DrawString(tabName, e.Font, unselectedTextColor, e.Bounds.X + 10, e.Bounds.Y + 5)
        End If
    End Sub



    Private Sub DisplayControlInTab(control As UserControl, tabPage As TabPage)
        tabPage.Controls.Clear()

        ' Set the parent form for the UserControl
        If TypeOf control Is Students Then
            Dim studentsControl As Students = CType(control, Students)
            studentsControl.StudentParentForm = Me ' Set the parent form
        End If

        If TypeOf control Is Employee Then
            Dim employeeControl As Employee = CType(control, Employee)
            employeeControl.EmployeeParentForm = Me ' Set the parent form
        End If

        If TypeOf control Is GeneralSurvey Then
            Dim generalSurveyControl As GeneralSurvey = CType(control, GeneralSurvey)
            generalSurveyControl.GeneralSurveyParentForm = Me ' Set the parent form
        End If

        If TypeOf control Is Consultation Then
            Dim consultationControl As Consultation = CType(control, Consultation)
            consultationControl.ParentFormPatientss = Me ' Set reference to the parent form
        End If
        If TypeOf control Is Dentals Then
            Dim dentalsControl As Dentals = CType(control, Dentals)
            dentalsControl.DentalssParentForm = Me ' Set the parent form
        End If

        If TypeOf control Is Referral Then
            Dim referralControl As Referral = CType(control, Referral)
            referralControl.ReferralParentForm = Me ' Set the parent form
        End If

        control.Dock = DockStyle.Fill
        tabPage.Controls.Add(control)
    End Sub

    Public Sub LoadPatientData()
        ' Code to reload patient list from database
        ' Example:
        Using connection As New MySqlConnection("server=localhost;userid=root;password=-gold123456789;database=xavieracademy")
            Try
                connection.Open()
                Dim query As String = "SELECT * FROM studentsprofile WHERE Graduated != '✔';"
                Dim adapter As New MySqlDataAdapter(query, connection)
                Dim dt As New DataTable()
                adapter.Fill(dt)
                gdvPatientss.DataSource = dt ' Replace with your DataGridView name
            Catch ex As Exception
                MessageBox.Show("Error loading patient data: " & ex.Message)
            End Try
        End Using
    End Sub



    Private Sub ViewProfileControl_EnabledChanged(sender As Object, e As EventArgs) Handles ViewProfileControl.EnabledChanged
        ViewProfileControl.DrawMode = TabDrawMode.OwnerDrawFixed
    End Sub


    Public Sub ReloadData()
        LoadData()
    End Sub
    Private selectedRowID As String = ""
    Private selectedStudentID As String = ""
    Private selectedEmployeeID As String = ""
    Private isEmployeeSelected As Boolean = False ' Track if an employee is selected
    Private selectedRowIndex As Integer = -1 ' Store selected row index
    Private isStudentSelected As Boolean = False ' Track if an employee is selected
    Private txtPatientID As Object


    Private Function IsIDUnique(patientID As String) As Boolean
        Using conn As New MySqlConnection(connString)
            Dim query As String = "SELECT COUNT(*) FROM studentsprofile WHERE patientID = @patientID UNION SELECT COUNT(*) FROM employeeprofile WHERE patientID = @patientID"
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@patientID", patientID)
                conn.Open()
                Dim result As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                Return result = 1 ' Return true if the ID is unique
            End Using
        End Using
    End Function



    Private Sub SaveSelectedRow()
        If gdvPatientss.SelectedRows.Count > 0 Then
            Dim selectedRow As DataGridViewRow = gdvPatientss.SelectedRows(0)
            If isEmployeeSelected Then
                selectedEmployeeID = selectedRow.Cells("ID").Value.ToString()
            Else
                selectedStudentID = selectedRow.Cells("ID").Value.ToString()
            End If
        End If
    End Sub
    Public Sub SelectRowByID(patientID As String)
        ' Removed unique ID check and message prompt

        For Each row As DataGridViewRow In gdvPatientss.Rows
            If row.Cells("ID").Value.ToString() = patientID Then
                row.Selected = True
                gdvPatientss.CurrentCell = row.Cells(0)
                gdvPatientss.FirstDisplayedScrollingRowIndex = row.Index
                Exit For
            End If
        Next
    End Sub

    Public Sub SelectLatestRow()
        If gdvPatientss.Rows.Count > 0 Then
            Dim lastRowIndex As Integer = gdvPatientss.Rows.Count - 1 ' Get last row index

            ' Clear any previous selections
            gdvPatientss.ClearSelection()

            ' Select the last row
            gdvPatientss.Rows(lastRowIndex).Selected = True
            gdvPatientss.CurrentCell = gdvPatientss.Rows(lastRowIndex).Cells(0)

            ' Optionally scroll to the latest row
            gdvPatientss.FirstDisplayedScrollingRowIndex = lastRowIndex
        End If
    End Sub

    Public Sub SelectLastRow()
        If gdvPatientss.Rows.Count > 0 Then
            Dim lastRowIndex As Integer = gdvPatientss.Rows.Count - 1 ' Get last row index

            ' Clear any previous selections
            gdvPatientss.ClearSelection()

            ' Select the last row
            gdvPatientss.Rows(lastRowIndex).Selected = True
            gdvPatientss.CurrentCell = gdvPatientss.Rows(lastRowIndex).Cells(0) ' Optionally focus on the first cell

            ' Scroll to the latest row
            gdvPatientss.FirstDisplayedScrollingRowIndex = lastRowIndex
        End If
    End Sub
    Public Sub GoToLastPage()
        If totalRecords > 0 Then
            currentPage = Math.Ceiling(totalRecords / pageSize) - 1 ' Calculate the last page index
            LoadData(isEmployeeSelected) ' Load the data for the last page

            ' Select the last row in the DataGridView
            SelectLastRow()
        End If
    End Sub
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles gdvPatientss.CellClick

        If e.RowIndex >= 0 AndAlso e.RowIndex < gdvPatientss.Rows.Count Then
            Try
                ' Get selected ID from the clicked row
                Dim selectedID As String = gdvPatientss.Rows(e.RowIndex).Cells("ID").Value.ToString()
                selectedRowIndex = e.RowIndex ' Save selected row index

                ' Determine if it's an employee or student
                If IsEmployee(selectedID) Then
                    isEmployeeSelected = True
                    selectedEmployeeID = selectedID
                    DisplayEmployeeDetails(selectedEmployeeID)
                Else
                    isEmployeeSelected = False
                    selectedStudentID = selectedID
                    DisplayStudentDetails(selectedStudentID)
                End If

                ' Display other related details
                DisplayGeneralSurveyDetails(selectedID)
                DisplayConsultationDetails(selectedID)
                DisplayDentalDetails(selectedID)
                DisplayReferralDetails(selectedID)

                ' Assign selected ID to corresponding forms
                GeneralSurvey.PatientID = selectedID
                GeneralSurvey.txtPatientID.Text = selectedID
                Consultation.PatientID = selectedID
                Consultation.txtpatientID.Text = selectedID
                Dentals.PatientID = selectedID
                Dentals.txtpatientID.Text = selectedID
                Referral.PatientID = selectedID
                Referral.txtPatientID.Text = selectedID

            Catch ex As Exception
                MessageBox.Show("Error retrieving ID: " & ex.Message)
            End Try
        End If
    End Sub


    Private Function IsEmployee(patientID As String) As Boolean
        Using conn As New MySqlConnection(connString)
            Dim query As String = "SELECT COUNT(*) FROM employeeprofile WHERE patientID = @patientID"
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@patientID", patientID)
                conn.Open()
                Dim result As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                Return result > 0 'If result > 0, Then it's an employee
            End Using
        End Using
    End Function

    Private Sub DisplayStudentDetails(selectedID As String)
        Using conn As New MySqlConnection(connString)
            Dim query As String = "
            SELECT 
                patientID, studentID, Lname, Fname, Mname, Gender, Age, HomeAddress, CivilStatus, Religion, Nationality, Contact, DateOfBirth,
                BirthOfPlace, FathersName, FConNum, FOccupation, MothersName, MConNum, MOccupation, PAddress, GuardianName, 
                GConNum, GOccupation, GAddress, akallergy, hisOfDis, hisOfSur, adNote, Graduated
            FROM studentsprofile 
            WHERE patientID = @patientID"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@patientID", selectedID)
                conn.Open()
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        Students.UpdateStudentDetails(reader)
                    End If
                End Using
            End Using
        End Using
    End Sub

    Private Sub DisplayEmployeeDetails(selectedID As String)
        ' Query to get employee details
        Using conn As New MySqlConnection(connString)
            Dim query As String = "
            SELECT 
                patientID, employeeID, eLname, eFname, eMname, eGender, eAge, eHomeAddress, eCivilStatus, eReligion, eNationality, eContact, eDateOfBirth,
                eBirthOfPlace, IOEname, IOEconNum, IOErelationship, IOEoccupation, IOEaddress, eakallergy, eHisOfDis, eHisOfSur, eAdNote, position
            FROM employeeprofile 
            WHERE patientID = @patientID"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@patientID", selectedID)
                conn.Open()
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        Employee.UpdateEmployeeDetails(reader)
                    End If
                End Using
            End Using
        End Using
    End Sub

    Private Sub DisplayGeneralSurveyDetails(selectedID As String)
        Using conn As New MySqlConnection(connString)
            Dim query As String = "
        SELECT 
            GenSurID, height, weight, bmi, temperature, bp, pulserate, bloodglucose, respirationrate, 
            oxygensaturation, visionR, visionL, visionglassesR, visionglassesL, hearingR, hearingL, osf, 
            examinedby, schoolentry, grade, section, height2, weight2, bmi2, temperature2, bp2, pulserate2, bloodglucose2, respirationrate2, 
            oxygensaturation2, visionR2, visionL2, visionglassesR2, visionglassesL2, hearingR2, hearingL2, osf2, 
            examinedby2, schoolentry2, grade2, section2, height3, weight3, bmi3, temperature3, bp3, pulserate3, bloodglucose3, respirationrate3, 
            oxygensaturation3, visionR3, visionL3, visionglassesR3, visionglassesL3, hearingR3, hearingL3, osf3, 
            examinedby3, schoolentry3, grade3, section3, height4, weight4, bmi4, temperature4, bp4, pulserate4, bloodglucose4, respirationrate4, 
            oxygensaturation4, visionR4, visionL4, visionglassesR4, visionglassesL4, hearingR4, hearingL4, osf4, 
            examinedby4, schoolentry4, grade4, section4, height5, weight5, bmi5, temperature5, bp5, pulserate5, bloodglucose5, respirationrate5, 
            oxygensaturation5, visionR5, visionL5, visionglassesR5, visionglassesL5, hearingR5, hearingL5, osf5, 
            examinedby5, schoolentry5, grade5, section5,   
            StudentPatientID, EmployeePatientID
        FROM generalsurvey 
        WHERE StudentPatientID = @patientID OR EmployeePatientID = @patientID"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@patientID", selectedID)
                conn.Open()
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        GeneralSurvey.UpdateGeneralSurveyDetails(reader)
                    Else
                        ' Set default values if no data is found
                        GeneralSurvey.SetDefaultValues()
                    End If
                End Using
            End Using
        End Using
    End Sub




    Private Sub DisplayConsultationDetails(selectedID As String)
        ' Query to get consultation details based on the selected ID
        Using conn As New MySqlConnection(connString)
            Dim query As String = "
SELECT 
    consultationID, visitDate, diagnosis, treatment, con_height, con_weight, con_temperature, 
    con_bp, con_note, AbdominalPain, Allergies, Colds, Cough, DifficultyOfBreathing, Dysmenorrhea, 
    Fever, Headache, Toothache, Wounds, CasesYear, ExaminedBy, GradeSec, CaseDetails, Severity,
    StudentPatientID, EmployeePatientID
FROM consultation 
WHERE StudentPatientID = @patientID OR EmployeePatientID = @patientID"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@patientID", selectedID)
                conn.Open()
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        ' Pass the data reader to update the consultation details
                        Consultation.UpdateConsultationDetails(reader)
                    Else
                        ' Set default values if no data is found
                        Consultation.SetDefaultValues()
                    End If
                End Using
            End Using
        End Using
    End Sub


    Private Sub DisplayDentalDetails(selectedID As String)
        ' Query to get dental details based on the selected ID
        Using conn As New MySqlConnection(connString)
            Dim query As String = "
 SELECT 
     DentalID, SchoolEntry, Grade, Examination, WithDecayCavity, NoDecayCavity, WithFillingsCrownsBridges, 
     NoFillingsCrownsBridges, WithChipsCracks, NoChipsCracks, YesUrgent, Remarks, ExaminedBy, Date,
  StudentPatientID, EmployeePatientID
 FROM dental 
 WHERE StudentPatientID = @patientID OR EmployeePatientID = @patientID"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@patientID", selectedID)
                conn.Open()
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        ' Update your view logic with the fetched data from the reader
                        Dentals.UpdateDentalDetails(reader)
                    Else
                        ' Set default values if no data is found
                        Dentals.SetDefaultValues()
                    End If
                End Using
            End Using
        End Using
    End Sub



    Private Sub DisplayReferralDetails(selectedID As String)
        ' Query to get referral details based on the selected ID (ConsultationID, StudentPatientID, or EmployeePatientID)
        Using conn As New MySqlConnection(connString)
            Dim query As String = "
SELECT 
    ReferralID, ConsultationID, UserID, DateOfReferral, `For`, ChiefComplaint, Age, NurseName, PatientName, Gender,
    Impression, DateOfDisposition, NotAccepted, HospitalAdmission, OPDTreatment, ERTreatment, Others, Remarks, 
    StudentPatientID, EmployeePatientID
FROM referral 
WHERE StudentPatientID = @patientID OR EmployeePatientID = @patientID"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@patientID", selectedID)  ' Use selectedID (S00016) here
                conn.Open()
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        ' Update your view logic with the fetched data from the reader
                        Referral.UpdateReferralDetails(reader)

                        ' Access txtConsultationID through the Referral user control
                        Dim consultationID As String = reader("ConsultationID").ToString()

                        ' Ensure txtConsultationID is part of the Referral user control on TabPage 6
                        If Not String.IsNullOrEmpty(consultationID) Then
                            Referral.txtConsultationID.Text = consultationID ' Populate txtConsultationID in Referral control
                        Else
                            Referral.txtConsultationID.Text = String.Empty ' Clear the textbox if ConsultationID is not found
                        End If
                    Else
                        ' Set default values if no data is found
                        Referral.SetDefaultValues()
                        Referral.txtConsultationID.Text = String.Empty ' Clear the textbox if no data
                    End If
                End Using
            End Using
        End Using
    End Sub







    Private Sub Button1_Click(sender As Object, e As EventArgs)
        AddHandler printDoc.PrintPage, AddressOf printDoc_PrintPage
        printPreviewDialog.Document = printDoc
        printPreviewDialog.ShowDialog() ' This will show the print preview
    End Sub

    Private Sub printDoc_PrintPage(sender As Object, e As PrintPageEventArgs)
        Dim activeTabControl As TabPage = ViewProfileControl.SelectedTab
        If activeTabControl Is Nothing Then Exit Sub
        Dim bmp As New Bitmap(activeTabControl.Width, activeTabControl.Height)

        activeTabControl.DrawToBitmap(bmp, New Rectangle(0, 0, activeTabControl.Width, activeTabControl.Height))
        e.Graphics.DrawImage(bmp, 0, 0)
        bmp.Dispose()
        e.HasMorePages = False
    End Sub

    Private Sub txtPatientSearch_TextChanged(sender As Object, e As EventArgs) Handles txtPatientSearch.TextChanged
        Dim filterText As String = txtPatientSearch.Text.Trim().ToLower()

        ' Refresh DataTable based on the selected tab
        LoadData(isEmployeeSelected)

        ' Get the refreshed DataTable
        Dim dt As DataTable = TryCast(gdvPatientss.DataSource, DataTable)

        If dt IsNot Nothing Then
            Dim dv As DataView = dt.DefaultView

            ' Debugging: Print column names to ensure correct filtering
            Debug.Print("Columns in DataTable: " & String.Join(", ", dt.Columns.Cast(Of DataColumn).Select(Function(c) c.ColumnName)))

            If Not String.IsNullOrEmpty(filterText) Then
                ' Apply filtering
                Dim filterConditions As New List(Of String)

                If isEmployeeSelected Then ' Filtering for employees
                    If dt.Columns.Contains("employeeID") Then filterConditions.Add($"CONVERT(employeeID, 'System.String') LIKE '%{filterText}%'")
                    If dt.Columns.Contains("eLname") Then filterConditions.Add($"eLname LIKE '%{filterText}%'")
                    If dt.Columns.Contains("eFname") Then filterConditions.Add($"eFname LIKE '%{filterText}%'")
                    If dt.Columns.Contains("eMname") Then filterConditions.Add($"eMname LIKE '%{filterText}%'")
                Else
                    If dt.Columns.Contains("studentID") Then filterConditions.Add($"CONVERT(studentID, 'System.String') LIKE '%{filterText}%'")
                    If dt.Columns.Contains("Lname") Then filterConditions.Add($"Lname LIKE '%{filterText}%'")
                    If dt.Columns.Contains("Fname") Then filterConditions.Add($"Fname LIKE '%{filterText}%'")
                    If dt.Columns.Contains("Mname") Then filterConditions.Add($"Mname LIKE '%{filterText}%'")
                End If

                ' Apply filter
                dv.RowFilter = String.Join(" OR ", filterConditions)
            Else
                dv.RowFilter = "" ' Show all data when search is cleared
            End If

            ' Update the DataGridView
            gdvPatientss.DataSource = dv
        Else
            Debug.Print("DataTable is NULL. Ensure LoadData() is correctly fetching records.")
        End If
    End Sub
    Private Sub FormProfile_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ViewProfileControl.SelectedIndex = 0 ' This will select TabPage
        DisplayControlInTab(Students, TabPage1)
        LoadData() ' Load initial data

        ' Ensure TabPage6 is enabled (if it was previously disabled)
        ViewProfileControl.TabPages(5).Enabled = False

        ViewProfileControl.DrawMode = TabDrawMode.OwnerDrawFixed
        ViewProfileControl.Invalidate()
    End Sub
    Private Sub gdvPatientss_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles gdvPatientss.CellContentClick
        If e.RowIndex >= 0 Then
            gdvPatientss.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            gdvPatientss.MultiSelect = False
            gdvPatientss.ClearSelection()

        End If
    End Sub

    Public Sub ClickLastRow()
        If gdvPatientss.Rows.Count > 0 Then
            Dim lastRowIndex As Integer = gdvPatientss.Rows.Count - 1 ' Get last row index

            ' Clear any previous selections
            gdvPatientss.ClearSelection()

            ' Select the last row
            gdvPatientss.Rows(lastRowIndex).Selected = True
            gdvPatientss.CurrentCell = gdvPatientss.Rows(lastRowIndex).Cells(0) ' Optionally focus on the first cell

            ' Scroll to make the last row visible
            gdvPatientss.FirstDisplayedScrollingRowIndex = lastRowIndex

            ' Simulate the CellClick event on the last row's first visible cell
            Dim firstVisibleColumn As Integer = 0
            For i As Integer = 0 To gdvPatientss.Columns.Count - 1
                If gdvPatientss.Columns(i).Visible Then
                    firstVisibleColumn = i
                    Exit For
                End If
            Next

            ' Trigger the CellClick event
            Dim args As New DataGridViewCellEventArgs(firstVisibleColumn, lastRowIndex)
            DataGridView1_CellClick(gdvPatientss, args) ' Ensure this is the correct event handler
        End If
    End Sub

    Public Sub ClickCurrentRow()
        If gdvPatientss.CurrentRow IsNot Nothing Then
            Dim currentRowIndex As Integer = gdvPatientss.CurrentRow.Index

            ' Ensure the row is visible and selected
            gdvPatientss.ClearSelection()
            gdvPatientss.Rows(currentRowIndex).Selected = True
            gdvPatientss.CurrentCell = gdvPatientss.Rows(currentRowIndex).Cells(0)
            gdvPatientss.FirstDisplayedScrollingRowIndex = currentRowIndex

            ' Find first visible column to simulate CellClick
            Dim firstVisibleColumn As Integer = 0
            For i As Integer = 0 To gdvPatientss.Columns.Count - 1
                If gdvPatientss.Columns(i).Visible Then
                    firstVisibleColumn = i
                    Exit For
                End If
            Next

            ' Trigger the CellClick event
            Dim args As New DataGridViewCellEventArgs(firstVisibleColumn, currentRowIndex)
            DataGridView1_CellClick(gdvPatientss, args) ' Adjust this handler name if needed
        End If
    End Sub


    Private Sub gdvPatientss_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles gdvPatientss.CellClick
        If e.RowIndex >= 0 Then
            ' Get the selected ID from the clicked row
            Dim selectedID As String = gdvPatientss.Rows(e.RowIndex).Cells("ID").Value.ToString()

            ' Load the details for the selected student
            DisplayStudentDetails(selectedID)
            DisplayEmployeeDetails(selectedID)

        End If
    End Sub

    Private Sub SearchEmployee_TextChanged(sender As Object, e As EventArgs) Handles SearchEmployee.TextChanged
        Dim keyword As String = SearchEmployee.Text.Trim()

        Using conn As New MySqlConnection(connString)
            Dim query As String = "
            SELECT 
                ep.patientID AS ID, 
                ep.eLname AS Lname, 
                ep.eFname AS Fname, 
                ep.eMname AS Mname,
                ep.patientID AS EmployeePatientID,
                gs.EmployeePatientID AS GeneralSurveyID,
                c.EmployeePatientID AS ConsultationID,
                d.EmployeePatientID AS DentalID,
                r.EmployeePatientID AS ReferralID
            FROM employeeprofile ep
            LEFT JOIN generalsurvey gs ON ep.patientID = gs.EmployeePatientID
            LEFT JOIN consultation c ON ep.patientID = c.EmployeePatientID
            LEFT JOIN dental d ON ep.patientID = d.EmployeePatientID
            LEFT JOIN referral r ON ep.patientID = r.EmployeePatientID
            WHERE ep.eLname LIKE @keyword OR ep.eFname LIKE @keyword OR ep.eMname LIKE @keyword
            LIMIT 100"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@keyword", "%" & keyword & "%")
                Dim adapter As New MySqlDataAdapter(cmd)
                Dim table As New DataTable()
                adapter.Fill(table)
                gdvPatientss.DataSource = table
            End Using
        End Using
    End Sub
End Class
