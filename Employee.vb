Imports System.Text.RegularExpressions
Imports MySql.Data.MySqlClient

Public Class Employee
    Private connString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
    Private conn As New MySqlConnection(connString)


    Private Sub Employee_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        AutoGenerateEmployeePatientID() ' Call the method to generate the Employee Patient ID

        TCeHistory.SelectedIndex = 0 ' This will select TabPage1
        TCeHistory.DrawMode = TabDrawMode.OwnerDrawFixed
        TCeHistory.Invalidate()
        GenerateLatestEmployeePatientID()
    End Sub

    Private Function AutoGenerateEmployeePatientID() As String
        Try
            Dim newPatientID As String = GenerateLatestEmployeePatientID() ' Call the function to generate the ID
            txtePID.Text = newPatientID
            Return newPatientID ' Return the generated Patient ID
        Catch ex As Exception
            MessageBox.Show("Error generating employee ID: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return String.Empty ' Return an empty string in case of an error
        End Try
    End Function

    Private Function GenerateLatestEmployeePatientID() As String
        Using conn As New MySqlConnection(connString)
            Dim query As String = "SELECT MAX(CAST(SUBSTRING(patientID, 4) AS UNSIGNED)) FROM employeeprofile"
            Using cmd As New MySqlCommand(query, conn)
                conn.Open()
                Dim result = cmd.ExecuteScalar()
                If result IsNot DBNull.Value Then
                    Dim nextID As Integer = Convert.ToInt32(result) + 1
                    Return "E" & nextID.ToString("D5") ' Format as E00001, E00002, etc.
                Else
                    Return "E00001" ' Start from E00001 if no IDs exist
                End If
            End Using
        End Using
    End Function



    Public Sub ReloadData()
        ' Call LoadData with True to indicate that we want to load employee data
        If TypeOf EmployeeParentForm Is Formpatientss Then
            CType(EmployeeParentForm, Formpatientss).LoadData(True)
        Else
            MessageBox.Show("Parent form is not of type Formpatientss.")
        End If
    End Sub







    Private _employeeParentForm As Object ' Can hold either Formpatientss or FormCicPatient
    Public Property EmployeeParentForm As Object
        Get
            Return _employeeParentForm
        End Get
        Set(value As Object)
            If TypeOf value Is Formpatientss OrElse TypeOf value Is FormCicpatient Then
                _employeeParentForm = value
            Else
                Throw New InvalidCastException("Parent form must be of type Formpatientss or FormCicPatient.")
            End If
        End Set
    End Property


    Public ParentFormPatientss As Formpatientss
    Public Sub SetParentForm(parentForm As Formpatientss)
        ParentFormPatientss = parentForm
    End Sub
    Private Sub btn_SaveEmployee_Click(sender As Object, e As EventArgs) Handles btn_SaveEmployee.Click
        ' Check if EmployeeParentForm is set
        If _employeeParentForm Is Nothing Then
            _employeeParentForm = Me.FindForm()
            If Not (TypeOf _employeeParentForm Is Formpatientss OrElse TypeOf _employeeParentForm Is FormCicpatient) Then
                MessageBox.Show("Parent form is not set. Please open the parent form first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If
        End If

        Dim result As DialogResult = MessageBox.Show("Are you sure you want to save this patient?", "Confirm Save", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.No Then Exit Sub

        ' Input validation
        If String.IsNullOrWhiteSpace(txtEmployeeID.Text) OrElse
       String.IsNullOrWhiteSpace(txteLname.Text) OrElse
       String.IsNullOrWhiteSpace(txteFname.Text) OrElse
       Not (rdoeMale.Checked OrElse rdoeFemale.Checked) OrElse
       combo_eCivilStatus.SelectedIndex = -1 OrElse
       combo_eReligion.SelectedIndex = -1 Then
            MessageBox.Show("Please fill in all required fields and select appropriate options.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Age validation
        Dim age As Integer
        If Not Integer.TryParse(txteage.Text, age) OrElse age <= 0 OrElse age > 120 Then
            MessageBox.Show("Please enter a valid age between 1 and 120.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Contact number validation
        If Not Regex.IsMatch(txteContact.Text, "^\d{10,15}$") Then
            MessageBox.Show("Please enter a valid contact number (10-15 digits).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Generate new Employee Patient ID
        Dim patientID As String = GenerateLatestEmployeePatientID()
        txtePID.Text = patientID ' Set the generated Patient ID in the text box

        Try
            Using conn As New MySqlConnection("server=localhost;userid=root;password=-gold123456789;database=XavierAcademy")
                conn.Open()

                ' Check if the Employee ID already exists
                Using checkCmd As New MySqlCommand("SELECT COUNT(*) FROM employeeprofile WHERE employeeID = @employeeID", conn)
                    checkCmd.Parameters.AddWithValue("@employeeID", Integer.Parse(txtEmployeeID.Text))
                    Dim count As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())
                    If count > 0 Then
                        MessageBox.Show("A record with this Employee ID already exists.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                End Using

                ' Insert the new employee record
                Using cmd As New MySqlCommand("INSERT INTO employeeprofile (patientID, employeeID, eLname, eFname, eMname, eGender, eAge, eHomeAddress, eCivilStatus, eReligion, eNationality, eContact, eDateOfBirth, eBirthOfPlace, IOEname, IOEconNum, IOErelationship, IOEoccupation, IOEaddress, eakallergy, eHisOfDis, eHisOfSur, eAdNote, position) 
                                           VALUES (@patientID, @employeeID, @eLname, @eFname, @eMname, @eGender, @eAge, @eHomeAddress, @eCivilStatus, @eReligion, @eNationality, @eContact, @eDateOfBirth, @eBirthOfPlace, @IOEname, @IOEconNum, @IOErelationship, @IOEoccupation, @IOEaddress, @eakallergy, @eHisOfDis, @eHisOfSur, @eAdNote, @position)", conn)

                    ' Add parameters
                    cmd.Parameters.AddWithValue("@patientID", patientID)
                    cmd.Parameters.AddWithValue("@employeeID", Integer.Parse(txtEmployeeID.Text))
                    cmd.Parameters.AddWithValue("@eLname", txteLname.Text)
                    cmd.Parameters.AddWithValue("@eFname", txteFname.Text)
                    cmd.Parameters.AddWithValue("@eMname", txteMname.Text)
                    cmd.Parameters.AddWithValue("@eGender", If(rdoeMale.Checked, "Male", "Female"))
                    cmd.Parameters.AddWithValue("@eAge", age)
                    cmd.Parameters.AddWithValue("@eHomeAddress", txtehomeAddress.Text)
                    cmd.Parameters.AddWithValue("@eCivilStatus", combo_eCivilStatus.SelectedItem.ToString())
                    cmd.Parameters.AddWithValue("@eReligion", combo_eReligion.SelectedItem.ToString())
                    cmd.Parameters.AddWithValue("@eNationality", txteNationality.Text)
                    cmd.Parameters.AddWithValue("@eContact", txteContact.Text)
                    cmd.Parameters.AddWithValue("@eDateOfBirth", DateeDOB.Text)
                    cmd.Parameters.AddWithValue("@eBirthOfPlace", txtePOB.Text)
                    cmd.Parameters.AddWithValue("@IOEname", txtIOEName.Text)
                    cmd.Parameters.AddWithValue("@IOEconNum", txtIOEConNum.Text)
                    cmd.Parameters.AddWithValue("@IOErelationship", txtIOErelationship.Text)
                    cmd.Parameters.AddWithValue("@IOEoccupation", txtIOEOccupation.Text)
                    cmd.Parameters.AddWithValue("@IOEaddress", txtIOEAddress.Text)
                    cmd.Parameters.AddWithValue("@eakallergy", txteakallergy.Text)
                    cmd.Parameters.AddWithValue("@eHisOfDis", txteHisOfDis.Text)
                    cmd.Parameters.AddWithValue("@eHisOfSur", txteHisOfSur.Text)
                    cmd.Parameters.AddWithValue("@eAdNote", txteAdNote.Text)
                    cmd.Parameters.AddWithValue("@position", txteposition.Text)

                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Employee data saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Refresh the parent form depending on type
            If TypeOf _employeeParentForm Is Formpatientss Then
                Dim parent As Formpatientss = CType(_employeeParentForm, Formpatientss)
                parent.ReloadData()
                parent.ReloadFormEmployee()
                parent.GoToLastPage()
                parent.ClickLastRow()

            ElseIf TypeOf _employeeParentForm Is FormCicpatient Then
                Dim parent As FormCicpatient = CType(_employeeParentForm, FormCicpatient)
                parent.ReloadData()
                parent.ReloadFormEmployee()
                parent.GoToLastPage()
                parent.ClickLastRow()
            End If

            ClearEmployeeFields()
            DateeDOB.Text = "yyyy-MM-dd"
            AutoGenerateEmployeePatientID()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub



    Private Sub btn_UpdateEmployee_Click(sender As Object, e As EventArgs) Handles btn_UpdateEmployee.Click
        Try
            Dim result As DialogResult = MessageBox.Show("Are you sure you want to update this patient?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.No Then Exit Sub

            ' Validate controls
            If String.IsNullOrWhiteSpace(txtePID.Text) OrElse String.IsNullOrWhiteSpace(txtEmployeeID.Text) Then
                MessageBox.Show("Please ensure all required fields are filled.")
                Exit Sub
            End If

            If combo_eCivilStatus.SelectedItem Is Nothing OrElse combo_eReligion.SelectedItem Is Nothing Then
                MessageBox.Show("Please select valid options for Civil Status and Religion.")
                Exit Sub
            End If

            ' Validate connection
            If conn Is Nothing Then
                MessageBox.Show("Database connection is not initialized.")
                Exit Sub
            End If

            If conn.State = ConnectionState.Closed Then conn.Open()

            ' Validate connection before any command
            If conn Is Nothing Then
                MessageBox.Show("Database connection is not initialized.")
                Exit Sub
            End If

            If conn.State = ConnectionState.Closed Then conn.Open()

            ' Check for duplicate employeeID
            Dim checkCmd As New MySqlCommand("SELECT COUNT(*) FROM employeeprofile WHERE employeeID = @employeeID AND patientID <> @patientID", conn)
            checkCmd.Parameters.AddWithValue("@employeeID", Integer.Parse(txtEmployeeID.Text))
            checkCmd.Parameters.AddWithValue("@patientID", txtePID.Text)

            Dim duplicateCount As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())


            ' SQL Command Setup
            Dim cmd As New MySqlCommand("UPDATE employeeprofile SET employeeID = @employeeID, eLname = @eLname, eFname = @eFname, eMname = @eMname, eGender = @eGender, eAge = @eAge, eHomeAddress = @eHomeAddress, eCivilStatus = @eCivilStatus, eReligion = @eReligion, eNationality = @eNationality, eContact = @eContact, eDateOfBirth = @eDateOfBirth, eBirthOfPlace = @eBirthOfPlace, IOEname = @IOEname, IOEconNum = @IOEconNum, IOErelationship = @IOErelationship, IOEoccupation = @IOEoccupation, IOEaddress = @IOEaddress, eakallergy = @eakallergy, eHisOfDis = @eHisOfDis, eHisOfSur = @eHisOfSur, eAdNote = @eAdNote, position = @position WHERE patientID = @patientID", conn)

            ' Add Parameters
            cmd.Parameters.AddWithValue("@patientID", txtePID.Text)
            cmd.Parameters.AddWithValue("@employeeID", Integer.Parse(txtEmployeeID.Text))
            cmd.Parameters.AddWithValue("@eLname", txteLname.Text)
            cmd.Parameters.AddWithValue("@eFname", txteFname.Text)
            cmd.Parameters.AddWithValue("@eMname", txteMname.Text)
            cmd.Parameters.AddWithValue("@eGender", If(rdoeMale.Checked, "Male", "Female"))
            cmd.Parameters.AddWithValue("@eAge", Integer.Parse(txteage.Text))
            cmd.Parameters.AddWithValue("@eHomeAddress", txtehomeAddress.Text)
            cmd.Parameters.AddWithValue("@eCivilStatus", combo_eCivilStatus.SelectedItem.ToString())
            cmd.Parameters.AddWithValue("@eReligion", combo_eReligion.SelectedItem.ToString())
            cmd.Parameters.AddWithValue("@eNationality", txteNationality.Text)
            cmd.Parameters.AddWithValue("@eContact", txteContact.Text)
            cmd.Parameters.AddWithValue("@eDateOfBirth", DateeDOB.Text)
            cmd.Parameters.AddWithValue("@eBirthOfPlace", txtePOB.Text)
            cmd.Parameters.AddWithValue("@IOEname", txtIOEName.Text)
            cmd.Parameters.AddWithValue("@IOEconNum", txtIOEConNum.Text)
            cmd.Parameters.AddWithValue("@IOErelationship", txtIOErelationship.Text)
            cmd.Parameters.AddWithValue("@IOEoccupation", txtIOEOccupation.Text)
            cmd.Parameters.AddWithValue("@IOEaddress", txtIOEAddress.Text)
            cmd.Parameters.AddWithValue("@eakallergy", txteakallergy.Text)
            cmd.Parameters.AddWithValue("@eHisOfDis", txteHisOfDis.Text)
            cmd.Parameters.AddWithValue("@eHisOfSur", txteHisOfSur.Text)
            cmd.Parameters.AddWithValue("@eAdNote", txteAdNote.Text)
            cmd.Parameters.AddWithValue("@position", txteposition.Text)

            ' Execute Command
            cmd.ExecuteNonQuery()

            MessageBox.Show("Employee record updated successfully.")
            ' Navigate to the last page and select the last row

            ClearEmployeeFields()
            DateeDOB.Text = "yyyy-MM-dd" ' Set the date format
            AutoGenerateEmployeePatientID()
        Catch ex As Exception
            MessageBox.Show("Error updating employee record: " & ex.Message & vbCrLf & ex.StackTrace)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub





    Private Sub btn_DeleteEmployee_Click(sender As Object, e As EventArgs) Handles btn_DeleteEmployee.Click
        Try
            Dim result As DialogResult = MessageBox.Show("Are you sure you want to delete this employee record?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If result = DialogResult.No Then Exit Sub

            If conn.State = ConnectionState.Closed Then conn.Open()

            Dim cmd As New MySqlCommand("DELETE FROM employeeprofile WHERE patientID = @patientID", conn)
            cmd.Parameters.AddWithValue("@patientID", txtePID.Text)
            cmd.ExecuteNonQuery()

            MessageBox.Show("Employee record deleted successfully.")

            ' Access parent form safely
            If EmployeeParentForm IsNot Nothing Then
                EmployeeParentForm.ReloadData()
                EmployeeParentForm.GoToLastPage()
                EmployeeParentForm.ClickLastRow()

                ' Handle only if parent form is Formpatientss (since FormCicPatient has no ViewProfileControl)
                If TypeOf EmployeeParentForm Is Formpatientss Then
                    Dim pf As Formpatientss = DirectCast(EmployeeParentForm, Formpatientss)
                    If pf.ViewProfileControl IsNot Nothing Then
                        pf.ViewProfileControl.SelectedIndex = 1
                    End If
                End If

            Else
                MessageBox.Show("Parent form reference is missing. Please set EmployeeParentForm.")
            End If

            ' Clear fields and regenerate ID
            ClearEmployeeFields()
            DateeDOB.Text = "yyyy-MM-dd"
            AutoGenerateEmployeePatientID()

        Catch ex As Exception
            MessageBox.Show("Error deleting employee record: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub


    Private Sub ClearEmployeeFields()
        txtEmployeeID.Clear() ' Keep the Employee ID field if needed
        txteLname.Clear()
        txteFname.Clear()
        txteMname.Clear()
        txtehomeAddress.Clear()
        txteage.Clear()
        txteContact.Clear()
        txtePOB.Clear()
        txteNationality.Clear()
        txtIOEName.Clear()
        txtIOEConNum.Clear()
        txtIOErelationship.Clear()
        txtIOEOccupation.Clear()
        txtIOEAddress.Clear()
        txteakallergy.Clear()
        txteHisOfDis.Clear()
        txteHisOfSur.Clear()
        txteAdNote.Clear()
        txteposition.Clear()
        rdoeMale.Checked = False
        rdoeFemale.Checked = False
        combo_eCivilStatus.SelectedIndex = -1
        combo_eReligion.SelectedIndex = -1
        ' Do not clear DateeDOB, set it to "mm/dd/yyyy" in BtnAdd_Click
    End Sub

    Private Sub LoadSearchResults(searchQuery As String)
        Dim query As String = "SELECT * FROM employeeprofile 
                           WHERE eLname LIKE @search OR eFname LIKE @search OR eMname LIKE @search 
                           OR patientID LIKE @search OR employeeID LIKE @search OR eGender LIKE @search"
        Using conn As New MySqlConnection(connString)
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@search", "%" & searchQuery & "%")
                Try
                    conn.Open()
                    Dim adapter As New MySqlDataAdapter(cmd)
                    Dim table As New DataTable()
                    adapter.Fill(table)
                Catch ex As Exception
                    MessageBox.Show("Error searching employee data: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub


    Public Sub UpdateEmployeeDetails(reader As MySqlDataReader)
        ' Update textboxes with employee profile information from employeeprofile table
        txtePID.Text = reader("patientID").ToString()
        txtEmployeeID.Text = reader("employeeID").ToString()
        txteLname.Text = reader("eLname").ToString()
        txteFname.Text = reader("eFname").ToString()
        txteMname.Text = reader("eMname").ToString()

        If reader("eGender").ToString() = "Male" Then
            rdoeMale.Checked = True
        Else
            rdoeFemale.Checked = True
        End If

        txteage.Text = reader("eAge").ToString()
        txtehomeAddress.Text = reader("eHomeAddress").ToString()
        combo_eCivilStatus.SelectedItem = reader("eCivilStatus").ToString()
        combo_eReligion.SelectedItem = reader("eReligion").ToString()
        txteNationality.Text = reader("eNationality").ToString()
        txteContact.Text = reader("eContact").ToString()
        txtePOB.Text = reader("eBirthOfPlace").ToString()




        DateeDOB.Text = reader("eDateOfBirth").ToString()
        txtIOEName.Text = reader("IOEname").ToString()
        txtIOEOccupation.Text = reader("IOEoccupation").ToString()
        txtIOEConNum.Text = reader("IOEconNum").ToString()
        txtIOErelationship.Text = reader("IOErelationship").ToString()
        txtIOEAddress.Text = reader("IOEaddress").ToString()

        ' Medical and additional notes
        txteakallergy.Text = reader("eakallergy").ToString()
        txteHisOfDis.Text = reader("eHisOfDis").ToString()
        txteHisOfSur.Text = reader("eHisOfSur").ToString()
        txteAdNote.Text = reader("eAdNote").ToString()

        ' Employee position
        txteposition.Text = reader("position").ToString()
    End Sub

    Private Sub btn_ClearEmployee_Click(sender As Object, e As EventArgs) Handles btn_AddEmployee.Click
        ClearEmployeeFields() ' Clear all fields
        AutoGenerateEmployeePatientID() ' Generate and display a new Employee Patient ID
    End Sub





    Private Sub TCeHistory_DrawItem(sender As Object, e As DrawItemEventArgs) Handles TCeHistory.DrawItem
        ' Get the selected tab index
        Dim selectedIndex As Integer = e.Index

        ' Define the color for the selected tab and the unselected tab
        Dim selectedColor As Brush = New SolidBrush(Color.FromArgb(1, 53, 111)) ' Background color for selected tab
        Dim unselectedColor As Brush = New SolidBrush(Color.White) ' Background color for unselected tab
        Dim selectedTextColor As Brush = New SolidBrush(Color.White) ' Text color for selected tab
        Dim unselectedTextColor As Brush = New SolidBrush(Color.Black) ' Text color for unselected tabZz

        ' Check if the current tab is selected
        If selectedIndex = TCeHistory.SelectedIndex Then
            ' Highlight the selected tab with a custom background color and white text
            e.Graphics.FillRectangle(selectedColor, e.Bounds)
            e.Graphics.DrawString(TCeHistory.TabPages(selectedIndex).Text, e.Font, selectedTextColor, e.Bounds.X + 10, e.Bounds.Y + 5)
        Else
            ' Fill unselected tabs with the default background color and black text
            e.Graphics.FillRectangle(unselectedColor, e.Bounds)
            e.Graphics.DrawString(TCeHistory.TabPages(selectedIndex).Text, e.Font, unselectedTextColor, e.Bounds.X + 10, e.Bounds.Y + 5)
        End If
    End Sub

    Private Sub TCeHistory_EnabledChanged(sender As Object, e As EventArgs) Handles TCeHistory.EnabledChanged
        ' Ensure the DrawMode is set correctly when enabled
        TCeHistory.DrawMode = TabDrawMode.OwnerDrawFixed
    End Sub




    Private Sub DateDOB_TextChanged(sender As Object, e As EventArgs) Handles DateeDOB.TextChanged
        UpdateAge()
    End Sub

    Private Sub UpdateAge()
        If DateeDOB.Text.Trim() <> "" Then
            Dim birthDate As Date
            Try
                birthDate = DateTime.ParseExact(DateeDOB.Text, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)

                Dim today As Date = Date.Today
                Dim age As Integer = today.Year - birthDate.Year

                ' Adjust if birthdate hasn't occurred yet this year
                If birthDate > today.AddYears(-age) Then
                    age -= 1
                End If

                txteage.Text = age.ToString()
            Catch ex As Exception
                txteage.Clear() ' Clear if the date format is invalid
            End Try
        End If
    End Sub
    Private Sub ValidateContactNumber(txtBox As TextBox)
        Dim input As String = txtBox.Text

        ' Check if input contains only digits
        If Not System.Text.RegularExpressions.Regex.IsMatch(input, "^\d{0,12}$") Then
            MessageBox.Show("Only numbers are allowed!", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtBox.Text = ""
            Exit Sub
        End If

        ' Check if input exceeds 11 digits
        If input.Length > 11 Then
            MessageBox.Show("Contact number should not exceed 11 digits!", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtBox.Text = input.Substring(0, 11) ' Truncate to 11 digits
        End If
    End Sub

    ' Attach the validation to each textbox
    Private Sub txtContact_TextChanged(sender As Object, e As EventArgs) Handles txteContact.TextChanged
        ValidateContactNumber(txteContact)
    End Sub

    Private Sub txtIOEConNum_TextChanged(sender As Object, e As EventArgs) Handles txtIOEConNum.TextChanged
        ValidateContactNumber(txtIOEConNum)
    End Sub

    Private Sub txtEmployeeID_TextChanged(sender As Object, e As EventArgs) Handles txtEmployeeID.TextChanged
        ValidateEmployeeID(txtEmployeeID)
    End Sub

    Private Sub ValidateEmployeeID(txtBox As TextBox)
        Dim input As String = txtBox.Text

        ' Check if input contains only digits (no letters or special characters)
        If Not System.Text.RegularExpressions.Regex.IsMatch(input, "^\d*$") Then
            MessageBox.Show("Only numbers are allowed!", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtBox.Text = ""
            Exit Sub
        End If

        ' Set maximum allowed length (adjust as needed)
        Dim maxLength As Integer = 20
        If input.Length > maxLength Then
            MessageBox.Show("Employee ID should not exceed " & maxLength & " digits!", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtBox.Text = input.Substring(0, maxLength) ' Trim to max length
        End If
    End Sub

    Private Sub btn_AddEmployee_Click(sender As Object, e As EventArgs) Handles btn_AddEmployee.Click
        ClearEmployeeFields() ' Clear all fields
        Dim newID As String = AutoGenerateEmployeePatientID() ' Generate a new Patient ID and store it
        DateeDOB.Text = "yyyy-MM-dd" ' Set the date format
        If Me.EmployeeParentForm IsNot Nothing Then
            If TypeOf Me.EmployeeParentForm Is Formpatientss Then
                Dim parentForm As Formpatientss = CType(Me.EmployeeParentForm, Formpatientss)
                parentForm.LoadData(True) ' Load employee data
                parentForm.GoToLastPage() ' Navigate to the last page
                If Not String.IsNullOrEmpty(newID) Then
                    parentForm.SelectRowByID(newID) ' Select the newly generated ID
                End If

            ElseIf TypeOf Me.EmployeeParentForm Is FormCicpatient Then
                Dim parentForm As FormCicpatient = CType(Me.EmployeeParentForm, FormCicpatient)
                parentForm.LoadData(True) ' Load employee data
                parentForm.GoToLastPage() ' Navigate to the last page
                If Not String.IsNullOrEmpty(newID) Then
                    parentForm.SelectRowByID(newID) ' Select the newly generated ID
                End If
            End If
        End If
    End Sub


End Class







'txtePID
'txtEmployeeID
'txteFname
'txteMname
'txteLname
'txtehomeAddress
'txteage
'txteContact
'txtePOB
'txteNationality
'txtIOEName
'txtIOEOccupation
'txtIOEConNum
'txtIOErelationship
'txtIOEAddress
'rdoeMale
'rdoeFemale
'combo_eCivilStatus
'combo_eReligion
'DateeDOB
'txteakallergy
'txteHisOfDis
'txteHisOfSur
'txteAdNote
'txteposition




