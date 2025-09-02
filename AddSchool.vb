Imports System.Drawing.Printing
Imports MySql.Data.MySqlClient

Public Class AddSchool
    Dim conn As New MySqlConnection("server=localhost;userid=root;password=-gold123456789;database=XavierAcademy")
    Dim _ServiceID As Integer
    Dim _SchoolClinicServices, _Description, _Frequency As String
    Dim _PreparedBy, _NotedBy, _ApprovedBy As String ' New fields for additional information


    Dim _AccomplishmentID As Integer
    Dim _DateFrequency As String
    Dim _Activities As String
    Dim _Recipients As String


    Dim _Recommendation, _Challenges As String

    Private PrintDoc As PrintDocument
    Private PrintFont As Font
    Private DataFont As Font
    Private HeaderFont As Font
    Private TableData As List(Of String())
    Private PreparedByName As String
    Private NotedByName As String
    Private ApprovedByName As String





    'SERVICES
    Private Sub FormSchoolClinicServicesList_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Other initializations
        LoadRecords()
        LoadServiceDataIntoTableData()

        LoadRecordsAccomplishment()
        LoadAccomplishmentDataIntoTableData()


        LoadRecommendationChallengesDataIntoTableData()
        LoadRecordsRecCha()
    End Sub


    Private Sub LoadServiceDataIntoTableData()
        Dim conn As New MySqlConnection("server=localhost;userid=root;password=-gold123456789;database=XavierAcademy")

        Try
            conn.Open()

            Dim cmd As New MySqlCommand("SELECT SchoolClinicServices, Description, Frequency, PreparedBy, NotedBy, ApprovedBy FROM schoolclinicservices", conn)
            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            TableData = New List(Of String())

            While reader.Read()
                Dim serviceRow As String() = {
                reader("SchoolClinicServices").ToString(),
                reader("Description").ToString(),
                reader("Frequency").ToString()
            }
                TableData.Add(serviceRow)

                ' Store the last values of PreparedBy, NotedBy, ApprovedBy
                PreparedByName = reader("PreparedBy").ToString()
                NotedByName = reader("NotedBy").ToString()
                ApprovedByName = reader("ApprovedBy").ToString()
            End While
        Catch ex As Exception
            MessageBox.Show("Error loading service data: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub



    Public Sub LoadRecords()
        Try
            If conn.State = ConnectionState.Closed Then
                conn.Open()
            End If

            Dim cmd As New MySqlCommand("SELECT ServiceID, SchoolClinicServices, Description, Frequency, PreparedBy, NotedBy, ApprovedBy FROM schoolclinicservices", conn)
            Dim adapter As New MySqlDataAdapter(cmd)
            Dim dt As New DataTable()
            adapter.Fill(dt)
            dgvServices.DataSource = dt
            dgvServices.AutoResizeColumns()
        Catch ex As Exception
            MessageBox.Show("Error loading records: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
        End Try
    End Sub



    Private Sub FetchService()
        If dgvServices.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a row in the DataGridView to fetch service data.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim selectedRow As DataGridViewRow = dgvServices.SelectedRows(0)
        _ServiceID = Convert.ToInt32(selectedRow.Cells("ServiceID").Value)
        _SchoolClinicServices = Convert.ToString(selectedRow.Cells("SchoolClinicServices").Value)
        _Description = Convert.ToString(selectedRow.Cells("Description").Value)
        _Frequency = Convert.ToString(selectedRow.Cells("Frequency").Value)
        _PreparedBy = Convert.ToString(selectedRow.Cells("PreparedBy").Value) ' Fetch PreparedBy
        _NotedBy = Convert.ToString(selectedRow.Cells("NotedBy").Value)       ' Fetch NotedBy
        _ApprovedBy = Convert.ToString(selectedRow.Cells("ApprovedBy").Value) ' Fetch ApprovedBy

        ' Populate text fields with the selected row's data
        txt_ServiceID.Text = _ServiceID.ToString()
        txt_SchoolClinicServices.Text = _SchoolClinicServices
        txt_Description.Text = _Description
        txt_Frequency.Text = _Frequency
        txt_Preparedby.Text = _PreparedBy     ' Populate PreparedBy
        txt_Notedby.Text = _NotedBy           ' Populate NotedBy
        txt_Approvedby.Text = _ApprovedBy     ' Populate ApprovedBy
    End Sub




    Private Sub dgvServices_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvServices.CellContentClick
        If e.RowIndex >= 0 Then
            FetchService()
        End If
        dgvServices.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells

        ' Allow text to wrap inside cells
        For Each column As DataGridViewColumn In dgvServices.Columns
            column.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        Next

    End Sub


    Private Sub SaveServices_Click_1(sender As Object, e As EventArgs) Handles SaveServices.Click
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("INSERT INTO schoolclinicservices(SchoolClinicServices, Description, Frequency, PreparedBy, NotedBy, ApprovedBy) VALUES (@SchoolClinicServices, @Description, @Frequency, @PreparedBy, @NotedBy, @ApprovedBy)", conn)

            With cmd.Parameters
                .AddWithValue("@SchoolClinicServices", txt_SchoolClinicServices.Text)
                .AddWithValue("@Description", txt_Description.Text)
                .AddWithValue("@Frequency", txt_Frequency.Text)
                .AddWithValue("@PreparedBy", txt_Preparedby.Text) ' New field
                .AddWithValue("@NotedBy", txt_Notedby.Text)       ' New field
                .AddWithValue("@ApprovedBy", txt_Approvedby.Text) ' New field
            End With

            cmd.ExecuteNonQuery()
            MsgBox("Record has been successfully saved.", vbInformation)

            LoadRecords() ' Refresh the records in the DataGridView
        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub UpdateServices_Click_1(sender As Object, e As EventArgs) Handles UpdateServices.Click
        Try
            If MsgBox("Are you sure you want to update this record?", vbYesNo + vbQuestion) = vbYes Then
                If conn.State = ConnectionState.Closed Then conn.Open() ' Ensure the connection is open

                Dim cmd As New MySqlCommand("UPDATE schoolclinicservices SET SchoolClinicServices = @SchoolClinicServices, Description = @Description, Frequency = @Frequency, PreparedBy = @PreparedBy, NotedBy = @NotedBy, ApprovedBy = @ApprovedBy WHERE ServiceID = @ServiceID", conn)

                With cmd.Parameters
                    .AddWithValue("@SchoolClinicServices", txt_SchoolClinicServices.Text)
                    .AddWithValue("@Description", txt_Description.Text)
                    .AddWithValue("@Frequency", txt_Frequency.Text)
                    .AddWithValue("@PreparedBy", txt_Preparedby.Text)    ' New field
                    .AddWithValue("@NotedBy", txt_Notedby.Text)          ' New field
                    .AddWithValue("@ApprovedBy", txt_Approvedby.Text)    ' New field
                    .AddWithValue("@ServiceID", txt_ServiceID.Text)      ' Existing field
                End With

                cmd.ExecuteNonQuery() ' Execute the update command
                MsgBox("Record has been successfully updated.", vbInformation)

                ' Refresh the records in the main form's DataGridView
                LoadRecords() ' Ensure this references the correct instance
            End If
        Catch ex As Exception
            MsgBox("Error updating record: " & ex.Message, vbCritical)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close() ' Close the connection
        End Try
    End Sub

    Private Sub DeleteServices_Click_1(sender As Object, e As EventArgs) Handles DeleteServices.Click
        If dgvServices.SelectedRows.Count > 0 Then
            Dim selectedRow = dgvServices.SelectedRows(0)
            Dim serviceID = Convert.ToInt32(selectedRow.Cells("ServiceID").Value)

            ' Confirmation prompt
            If MsgBox("Are you sure you want to delete this record?", vbYesNo + vbQuestion, "Confirmation") = vbYes Then
                Try
                    conn.Open()
                    Dim cmd As New MySqlCommand("DELETE FROM schoolclinicservices WHERE ServiceID = @ServiceID", conn)
                    cmd.Parameters.AddWithValue("@ServiceID", serviceID)
                    cmd.ExecuteNonQuery()
                    MsgBox("Record has been successfully deleted.", vbInformation)
                    LoadRecords() ' Refresh the DataGridView
                Catch ex As Exception
                    MessageBox.Show("Error deleting record: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Finally
                    conn.Close()
                End Try
            End If
        Else
            MessageBox.Show("Please select a record to delete.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub










    ''' ACCOMPLISHMENT



    Private Sub LoadAccomplishmentDataIntoTableData()
        Dim conn As New MySqlConnection("server=localhost;userid=root;password=-gold123456789;database=XavierAcademy")

        Try
            conn.Open()

            Dim cmd As New MySqlCommand("SELECT DateFrequency, Activities, Recipients, PreparedBy, NotedBy, ApprovedBy FROM accomplishmentreport", conn)
            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            TableData = New List(Of String())

            While reader.Read()
                Dim accomplishmentRow As String() = {
                reader("DateFrequency").ToString(),
                reader("Activities").ToString(),
                reader("Recipients").ToString()
            }
                TableData.Add(accomplishmentRow)

                ' Store the last values of PreparedBy, NotedBy, ApprovedBy
                PreparedByName = reader("PreparedBy").ToString()
                NotedByName = reader("NotedBy").ToString()
                ApprovedByName = reader("ApprovedBy").ToString()
            End While
        Catch ex As Exception
            MessageBox.Show("Error loading accomplishment data: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub LoadRecordsAccomplishment()
        Try
            If conn.State = ConnectionState.Closed Then
                conn.Open()
            End If

            Dim cmd As New MySqlCommand("SELECT * FROM accomplishmentreport", conn)
            Dim adapter As New MySqlDataAdapter(cmd)
            Dim dt As New DataTable()
            adapter.Fill(dt)

            dvgAccomplishment.DataSource = dt ' Bind the DataTable to the DataGridView
        Catch ex As Exception
            MessageBox.Show("Error loading records: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
        End Try
    End Sub





    Private Sub SaveAccomplishment()
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("INSERT INTO accomplishmentreport(DateFrequency, Activities, Recipients, PreparedBy, NotedBy, ApprovedBy) VALUES (@DateFrequency, @Activities, @Recipients, @PreparedBy, @NotedBy, @ApprovedBy)", conn)
            With cmd.Parameters
                .AddWithValue("@DateFrequency", txt_FrequencyDate.Text)
                .AddWithValue("@Activities", txt_Activities.Text)
                .AddWithValue("@Recipients", txt_Recipients.Text)
                .AddWithValue("@PreparedBy", txt_Preparedby.Text)
                .AddWithValue("@NotedBy", txt_Notedby.Text)
                .AddWithValue("@ApprovedBy", txt_Approvedby.Text)
            End With
            cmd.ExecuteNonQuery()
            MsgBox("Accomplishment has been successfully saved.", vbInformation)
            LoadRecordsAccomplishment() ' Refresh the records in the DataGridView
        Catch ex As Exception
            MsgBox(ex.Message, vbCritical)
        Finally
            conn.Close()
        End Try
    End Sub


    Private Sub DeleteAccomplishment()
        If dvgAccomplishment.SelectedRows.Count > 0 Then
            ' Confirmation prompt
            If MsgBox("Are you sure you want to delete this record?", vbYesNo + vbQuestion, "Confirmation") = vbYes Then
                Try
                    conn.Open()
                    Dim cmd As New MySqlCommand("DELETE FROM accomplishmentreport WHERE AccomplishmentID = @AccomplishmentID", conn)
                    cmd.Parameters.AddWithValue("@AccomplishmentID", txt_AccomplishmentID.Text)
                    cmd.ExecuteNonQuery()
                    MsgBox("Record has been successfully deleted.", vbInformation)
                    LoadRecordsAccomplishment() ' Refresh the DataGridView after deletion
                Catch ex As Exception
                    MsgBox("Error deleting record: " & ex.Message, vbCritical)
                Finally
                    conn.Close()
                End Try
            End If
        Else
            MsgBox("Please select a record to delete.", vbExclamation, "No Record Selected")
        End If
    End Sub

    Private Sub btn_SaveAccomplishment_Click_1(sender As Object, e As EventArgs) Handles btn_SaveAccomplishment.Click
        SaveAccomplishment()
    End Sub

    Private Sub btn_UpdateAccomplishment_Click_1(sender As Object, e As EventArgs) Handles btn_UpdateAccomplishment.Click
        Try
            If MsgBox("Are you sure you want to update this record?", vbYesNo + vbQuestion) = vbYes Then
                conn.Open()
                Dim cmd As New MySqlCommand("UPDATE accomplishmentreport SET DateFrequency = @DateFrequency, Activities = @Activities, Recipients = @Recipients, PreparedBy = @PreparedBy, NotedBy = @Notedby, ApprovedBy = @ApprovedBy WHERE AccomplishmentID = @AccomplishmentID", conn)
                With cmd.Parameters
                    .AddWithValue("@DateFrequency", txt_FrequencyDate.Text)
                    .AddWithValue("@Activities", txt_Activities.Text)
                    .AddWithValue("@Recipients", txt_Recipients.Text)
                    .AddWithValue("@PreparedBy", txt_Preparedby.Text)
                    .AddWithValue("@NotedBy", txt_Notedby.Text)
                    .AddWithValue("@ApprovedBy", txt_Approvedby.Text)
                    .AddWithValue("@AccomplishmentID", txt_AccomplishmentID.Text) ' Ensure this is set correctly
                End With
                cmd.ExecuteNonQuery()
                MsgBox("Record has been successfully updated.", vbInformation)
                DialogResult = DialogResult.OK ' Set DialogResult to OK
                LoadRecordsAccomplishment() ' Refresh the DataGridView after dialog closes
            End If
        Catch ex As Exception
            MsgBox("Error updating record: " & ex.Message, vbCritical)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub btn_Delete_Click_1(sender As Object, e As EventArgs) Handles btn_Delete.Click
        DeleteAccomplishment()
    End Sub




    Private Sub dvgAccomplishment_CellContentClick_1(sender As Object, e As DataGridViewCellEventArgs) Handles dvgAccomplishment.CellContentClick
        If e.RowIndex >= 0 Then
            FetchAccomplishment()
        End If
        ' Enable auto-size for row height
        dvgAccomplishment.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells

        ' Allow text to wrap inside cells
        For Each column As DataGridViewColumn In dvgAccomplishment.Columns
            column.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        Next

    End Sub


    Private Sub FetchAccomplishment()
        If dvgAccomplishment.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a row in the DataGridView to fetch accomplishment data.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim selectedRow As DataGridViewRow = dvgAccomplishment.SelectedRows(0)
        _AccomplishmentID = Convert.ToInt32(selectedRow.Cells("AccomplishmentID").Value)
        _DateFrequency = Convert.ToString(selectedRow.Cells("DateFrequency").Value)
        _Activities = Convert.ToString(selectedRow.Cells("Activities").Value)
        _Recipients = Convert.ToString(selectedRow.Cells("Recipients").Value)
        _PreparedBy = Convert.ToString(selectedRow.Cells("PreparedBy").Value) ' Fetch PreparedBy
        _NotedBy = Convert.ToString(selectedRow.Cells("NotedBy").Value)       ' Fetch NotedBy
        _ApprovedBy = Convert.ToString(selectedRow.Cells("ApprovedBy").Value) ' Fetch ApprovedBy

        ' Populate text fields with the selected row's data
        txt_AccomplishmentID.Text = _AccomplishmentID.ToString()
        txt_FrequencyDate.Text = _DateFrequency
        txt_Activities.Text = _Activities
        txt_Recipients.Text = _Recipients
        txt_Preparedby.Text = _PreparedBy     ' Populate PreparedBy
        txt_Notedby.Text = _NotedBy           ' Populate NotedBy
        txt_Approvedby.Text = _ApprovedBy     ' Populate ApprovedBy
    End Sub




    'Form RecCha

    Private Sub LoadRecommendationChallengesDataIntoTableData()
        Dim conn As New MySqlConnection("server=localhost;userid=root;password=-gold123456789;database=XavierAcademy")

        Try
            conn.Open()

            Dim cmd As New MySqlCommand("SELECT Recommendation, Challenges, PreparedBy, NotedBy, ApprovedBy FROM schoolclinicservices", conn)
            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            TableData = New List(Of String())

            While reader.Read()
                Dim recommendationRow As String() = {
                reader("Recommendation").ToString(),
                reader("Challenges").ToString()
            }
                TableData.Add(recommendationRow)

                ' Store the last values of PreparedBy, NotedBy, ApprovedBy
                PreparedByName = reader("PreparedBy").ToString()
                NotedByName = reader("NotedBy").ToString()
                ApprovedByName = reader("ApprovedBy").ToString()
            End While
        Catch ex As Exception
            MessageBox.Show("Error loading recommendation and challenges data: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Public Sub LoadRecordsRecCha()
        Try
            If conn.State = ConnectionState.Closed Then
                conn.Open()
            End If

            Dim cmd As New MySqlCommand("SELECT ServiceID, Recommendation, Challenges, PreparedBy, NotedBy, ApprovedBy FROM schoolclinicservices", conn)
            Dim adapter As New MySqlDataAdapter(cmd)
            Dim dt As New DataTable()
            adapter.Fill(dt)
            dgvRecCha.DataSource = dt
            dgvRecCha.AutoResizeColumns()
        Catch ex As Exception
            MessageBox.Show("Error loading records: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
        End Try
    End Sub

    Private Sub dgvRecCha_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvRecCha.CellContentClick
        If e.RowIndex >= 0 Then
            FetchServiceRecCha()
        End If
        dgvRecCha.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells

        ' Allow text to wrap inside cells
        For Each column As DataGridViewColumn In dgvRecCha.Columns
            column.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        Next

    End Sub

    Private Sub FetchServiceRecCha()
        If dgvRecCha.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a row in the DataGridView to fetch service data.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim selectedRow As DataGridViewRow = dgvRecCha.SelectedRows(0)
        _ServiceID = Convert.ToInt32(selectedRow.Cells("ServiceID").Value)
        _Recommendation = Convert.ToString(selectedRow.Cells("Recommendation").Value) ' Corrected spelling
        _Challenges = Convert.ToString(selectedRow.Cells("Challenges").Value)
        _PreparedBy = Convert.ToString(selectedRow.Cells("PreparedBy").Value) ' Fetch PreparedBy
        _NotedBy = Convert.ToString(selectedRow.Cells("NotedBy").Value)       ' Fetch NotedBy
        _ApprovedBy = Convert.ToString(selectedRow.Cells("ApprovedBy").Value) ' Fetch ApprovedBy

        ' Populate text fields with the selected row's data
        txt_ServiceID.Text = _ServiceID.ToString()
        txt_Recommendation.Text = _Recommendation ' Corrected to txt_Recommendation
        txt_Challenges.Text = _Challenges ' Corrected to txt_Challenges
        txt_Preparedby.Text = _PreparedBy     ' Populate PreparedBy
        txt_Notedby.Text = _NotedBy           ' Populate NotedBy
        txt_Approvedby.Text = _ApprovedBy     ' Populate ApprovedBy
    End Sub

    Private Sub Save_Click(sender As Object, e As EventArgs) Handles Save.Click
        Try
            If conn.State = ConnectionState.Closed Then
                conn.Open()
            End If

            Dim query As String = "INSERT INTO schoolclinicservices (Recommendation, Challenges, PreparedBy, NotedBy, ApprovedBy) VALUES (@Recommendation, @Challenges, @PreparedBy, @NotedBy, @ApprovedBy)"
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@Recommendation", txt_Recommendation.Text)
                cmd.Parameters.AddWithValue("@Challenges", txt_Challenges.Text)
                cmd.Parameters.AddWithValue("@PreparedBy", txt_Preparedby.Text) ' New field
                cmd.Parameters.AddWithValue("@NotedBy", txt_Notedby.Text)       ' New field
                cmd.Parameters.AddWithValue("@ApprovedBy", txt_Approvedby.Text) ' New field

                cmd.ExecuteNonQuery()
                MessageBox.Show("Record saved successfully!")
                LoadRecordsRecCha() ' Refresh the DataGridView
            End Using
        Catch ex As Exception
            MessageBox.Show("Error saving record: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
        End Try
    End Sub

    Private Sub Update_Click(sender As Object, e As EventArgs) Handles Update.Click
        Try
            If conn.State = ConnectionState.Closed Then
                conn.Open()
            End If

            Dim query = "UPDATE schoolclinicservices SET Recommendation = @Recommendation, Challenges = @Challenges, PreparedBy = @PreparedBy, NotedBy = @NotedBy, ApprovedBy = @ApprovedBy WHERE ServiceID = @ServiceID"
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@Recommendation", txt_Recommendation.Text)
                cmd.Parameters.AddWithValue("@Challenges", txt_Challenges.Text)
                cmd.Parameters.AddWithValue("@ServiceID", _ServiceID)
                cmd.Parameters.AddWithValue("@PreparedBy", txt_Preparedby.Text) ' New field
                cmd.Parameters.AddWithValue("@NotedBy", txt_Notedby.Text)       ' New field
                cmd.Parameters.AddWithValue("@ApprovedBy", txt_Approvedby.Text) ' New field
                Dim rowsAffected = cmd.ExecuteNonQuery
                If rowsAffected > 0 Then
                    MessageBox.Show("Record updated successfully!")
                    LoadRecordsRecCha() ' Refresh the DataGridView
                Else
                    MessageBox.Show("No record updated. Please check the selected service.")
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error updating record: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
        End Try
    End Sub

    Private Sub Delete_Click(sender As Object, e As EventArgs) Handles Delete.Click
        Try
            If conn.State = ConnectionState.Closed Then
                conn.Open()
            End If

            Dim query = "DELETE FROM schoolclinicservices WHERE ServiceID = @ServiceID"
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@ServiceID", _ServiceID)

                cmd.ExecuteNonQuery()
                MessageBox.Show("Record deleted successfully!")
                LoadRecordsRecCha() ' Refresh the DataGridView
            End Using
        Catch ex As Exception
            MessageBox.Show("Error deleting record: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
        End Try
    End Sub


End Class