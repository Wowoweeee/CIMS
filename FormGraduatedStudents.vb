Imports System.Drawing.Printing
Imports MySql.Data.MySqlClient

Public Class FormGraduatedStudents
    Private conn As MySqlConnection
    Private adapter As MySqlDataAdapter
    Private dt As DataTable




    Private Sub FormGraduatedStudents_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        ' Check if FormNurse is already open
        Dim found As Boolean = False
        For Each frm As Form In Application.OpenForms
            If TypeOf frm Is FormNurse Then
                found = True
                DirectCast(frm, FormNurse).btn_Patientss.PerformClick() ' Simulate button click
                frm.BringToFront() ' Bring FormNurse to the front
                Exit For
            End If
        Next
    End Sub
    Public Sub New()
        ' This call is required by the designer.
        InitializeComponent()

        ' Initialize the connection
        conn = New MySqlConnection("server=localhost;userid=root;password=-gold123456789;database=XavierAcademy")
    End Sub

    Private Sub FormGraduatedStudents_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DeleteOldRecords() ' Automatically delete records older than 30 days
        LoadData()
        Dim currentYear As Integer = DateTime.Now.Year
        Dim nextYear As Integer = currentYear + 1
        lbl_SchoolYear.Text = $"{currentYear}-{nextYear}"
    End Sub

    Public Sub LoadArchivedStudents()
        Using connection As New MySqlConnection("server=localhost;userid=root;password=-gold123456789;database=XavierAcademy")
            Try
                connection.Open()
                Dim query As String = "SELECT * FROM archived_students;"
                Dim adapter As New MySqlDataAdapter(query, connection)
                Dim table As New DataTable()
                adapter.Fill(table)
                dvgGraduate.DataSource = table ' Make sure this matches your DataGridView name
            Catch ex As Exception
                MessageBox.Show("Error loading archived students: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub


    Private Sub DeleteOldRecords()
        Try
            conn.Open()
            ' Delete records older than 10000 days
            Dim query As String = "DELETE FROM archived_students WHERE archived_at < NOW() - INTERVAL 10000 DAY"
            Dim cmd As New MySqlCommand(query, conn)
            Dim rowsAffected As Integer = cmd.ExecuteNonQuery()

            If rowsAffected > 0 Then
                MessageBox.Show($"{rowsAffected} records older than 10000 days have been deleted.", "Cleanup", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            MessageBox.Show("Error deleting old records: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn.Close()
        End Try
    End Sub
    Private Sub LoadData()
        Try
            ' Use a new connection for loading data
            Using conn As New MySqlConnection("server=localhost;userid=root;password=-gold123456789;database=XavierAcademy")
                conn.Open() ' Open the connection

                Dim query As String = "SELECT PatientID, StudentID, Lname, Fname, Mname, Gender, Age, HomeAddress, CivilStatus, Religion, Nationality, Contact, DateOfBirth, BirthOfPlace, FathersName, FConNum, FOccupation, MothersName, MConNum, MOccupation, PAddress, GuardianName, GConNum, GOccupation, GAddress, akallergy, hisOfDis, hisOfSur, adNote, Graduated, archived_at FROM archived_students"
                adapter = New MySqlDataAdapter(query, conn)
                dt = New DataTable()
                adapter.Fill(dt)

                dvgGraduate.DataSource = dt

                ' Ensure PatientID and StudentID columns are visible
                dvgGraduate.Columns("PatientID").Visible = True
                dvgGraduate.Columns("StudentID").Visible = True

                ' Set the width of the columns
                dvgGraduate.Columns("PatientID").Width = 100
                dvgGraduate.Columns("StudentID").Width = 100

                dvgGraduate.AutoGenerateColumns = True

            End Using ' Automatically closes the connection

        Catch ex As Exception
            MessageBox.Show("Error loading data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dvgGraduate.CellContentClick
        ' Ensure the clicked cell is valid (ignore header clicks)
        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
            Dim selectedRow As DataGridViewRow = dvgGraduate.Rows(e.RowIndex)

            ' Check if "archived_at" column exists and contains a value
            If selectedRow.Cells("archived_at").Value IsNot Nothing AndAlso selectedRow.Cells("archived_at").Value IsNot DBNull.Value Then
                Dim archivedAt As DateTime
                If DateTime.TryParse(selectedRow.Cells("archived_at").Value.ToString(), archivedAt) Then
                    Dim daysLeft As Integer = 10000 - (DateTime.Now - archivedAt).Days
                    If daysLeft <= 0 Then
                        MessageBox.Show("This record is already marked for deletion.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Return
                    End If

                    Dim result As DialogResult = MessageBox.Show($"This record will be deleted in {daysLeft} day(s). Do you want to restore it?", "Restore Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                    If result = DialogResult.Yes Then
                        If selectedRow.Cells("PatientID").Value IsNot Nothing AndAlso selectedRow.Cells("PatientID").Value IsNot DBNull.Value Then
                            Dim patientID As String = selectedRow.Cells("PatientID").Value.ToString()
                            If Not String.IsNullOrEmpty(patientID) Then
                                RestoreRecord(patientID) ' Use `PatientID` as the identifier
                            Else
                                MessageBox.Show("PatientID not found in the selected record.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            End If
                        Else
                            MessageBox.Show("PatientID not found in the selected record.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End If
                    End If
                Else
                    MessageBox.Show("Invalid archived date for the selected record.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            Else
                MessageBox.Show("Archived date not found in the selected record.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End If
    End Sub

    Private Sub RestoreRecord(recordId As String)
        Try
            If conn.State <> ConnectionState.Open Then conn.Open()

            Dim query As String = "
        INSERT INTO studentsprofile (patientID, studentID, Lname, Fname, Mname, Gender, Age, HomeAddress, CivilStatus, Religion, Nationality, Contact, DateOfBirth, BirthOfPlace, FathersName, FConNum, FOccupation, MothersName, MConNum, MOccupation, PAddress, GuardianName, GConNum, GOccupation, GAddress, akallergy, hisOfDis, hisOfSur, adNote, Graduated)
        SELECT PatientID, StudentID, Lname, Fname, Mname, Gender, Age, HomeAddress, CivilStatus, Religion, Nationality, Contact, DateOfBirth, BirthOfPlace, FathersName, FConNum, FOccupation, MothersName, MConNum, MOccupation, PAddress, GuardianName, GConNum, GOccupation, GAddress, akallergy, hisOfDis, hisOfSur, adNote, Graduated
        FROM archived_students
        WHERE PatientID = @id;

        DELETE FROM archived_students WHERE PatientID = @id;"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@id", recordId)
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Record restored successfully.", "Restore", MessageBoxButtons.OK, MessageBoxIcon.Information)


            ' Refresh the DataGridView
            LoadData() ' This will refresh the DataGridView with updated data

        Catch ex As Exception
            MessageBox.Show("Error restoring record: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Private Sub btnRestore_Click(sender As Object, e As EventArgs) Handles btnRestore.Click
        Dim confirm = MessageBox.Show("Are you sure you want to restore all archived students?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If confirm = DialogResult.Yes Then
            RestoreAllArchivedStudents()

            ' Check if FormNurse is already open
            Dim found As Boolean = False
            For Each frm As Form In Application.OpenForms
                If TypeOf frm Is FormNurse Then
                    found = True
                    DirectCast(frm, FormNurse).btn_Patientss.PerformClick() ' Simulate button click
                    frm.BringToFront()
                    Exit For
                End If
            Next

            ' If FormNurse is not open, create a new instance
            If Not found Then
                Dim nurseForm As New FormNurse()
                nurseForm.Show()
                nurseForm.btn_Patientss.PerformClick() ' Simulate button click
            End If

            Me.Close() ' Close the FormGraduatedStudents
        End If
    End Sub



    Private Sub RestoreAllArchivedStudents()
        Using connection As New MySqlConnection("server=localhost;userid=root;password=-gold123456789;database=XavierAcademy")
            Try
                connection.Open()

                ' Move all archived students back to the main table
                Dim restoreQuery As String = "
            INSERT INTO studentsprofile (patientID, studentID, Lname, Fname, Mname, Gender, Age, HomeAddress, CivilStatus, Religion, Nationality, Contact, DateOfBirth, BirthOfPlace, FathersName, FConNum, FOccupation, MothersName, MConNum, MOccupation, PAddress, GuardianName, GConNum, GOccupation, GAddress, akallergy, hisOfDis, hisOfSur, adNote, Graduated)
            SELECT PatientID, StudentID, Lname, Fname, Mname, Gender, Age, HomeAddress, CivilStatus, Religion, Nationality, Contact, DateOfBirth, BirthOfPlace, FathersName, FConNum, FOccupation, MothersName, MConNum, MOccupation, PAddress, GuardianName, GConNum, GOccupation, GAddress, akallergy, hisOfDis, hisOfSur, adNote, Graduated
            FROM archived_students;"

                Dim restoredRows As Integer
                Using restoreCommand As New MySqlCommand(restoreQuery, connection)
                    restoredRows = restoreCommand.ExecuteNonQuery()
                End Using

                ' Delete all records from the archived_students table
                Dim deleteQuery As String = "DELETE FROM archived_students;"
                Using deleteCommand As New MySqlCommand(deleteQuery, connection)
                    deleteCommand.ExecuteNonQuery()
                End Using

                ' Show a message with the total records processed
                MessageBox.Show($"{restoredRows} records restored successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Catch ex As Exception
                MessageBox.Show("Error restoring records: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub


    Private Sub btn_Delete_Click(sender As Object, e As EventArgs) Handles btn_Delete.Click
        'Try
        ' Open connection to check user type
        'If conn.State = ConnectionState.Closed Then conn.Open()

        ' Replace this with your actual way of getting the current username
        ' Dim currentUsername As String = LoggedInUsername

        ' Check if user_type is "cic"
        ' Dim checkUserCmd As New MySqlCommand("SELECT user_type FROM user WHERE username = @username", conn)
        ' checkUserCmd.Parameters.AddWithValue("@username", currentUsername)

        '            Dim userType As String = Convert.ToString(checkUserCmd.ExecuteScalar())

        ' If userType.ToLower() = "cic" Then
        '    MessageBox.Show("You are not authorized to delete records.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        '    Exit Sub
        ' End If

        ' Ask for confirmation
        ' Dim result = MessageBox.Show("Are you sure you want to delete all records?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        ' If result = DialogResult.Yes Then
        ' Proceed with delete
        '   Dim query = "DELETE FROM archived_students"
        '    Dim cmd As New MySqlCommand(query, conn)
        '     cmd.ExecuteNonQuery()
        '      MessageBox.Show("All records have been deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information)
        ' Refresh the DataGridView
        '       LoadData()
        '   End If

        '  Catch ex As Exception
        '   MessageBox.Show("Error deleting records: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        ' Finally
        '   If conn.State = ConnectionState.Open Then conn.Close()
        '    End Try
    End Sub




    Private Sub lbl_SchoolYear_Click(sender As Object, e As EventArgs) Handles lbl_SchoolYear.Click
        ' Get the current year
        Dim currentYear As Integer = DateTime.Now.Year

        ' Calculate the next year
        Dim nextYear As Integer = currentYear + 1

        ' Set the label text to the academic year format
        lbl_SchoolYear.Text = $"{currentYear}-{nextYear}"
    End Sub
    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        ' Ensure dvgGraduate is visible inside Panel21
        dvgGraduate.Parent = Panel21
        Application.DoEvents() ' Refresh UI before capture

        ' Temporarily clear selection to remove the blue row
        Dim selectedRowIndex As Integer = -1
        If dvgGraduate.SelectedRows.Count > 0 Then
            selectedRowIndex = dvgGraduate.SelectedRows(0).Index
            dvgGraduate.ClearSelection()
        End If

        ' Hide buttons before printing
        btnPrint.Visible = False
        btn_Delete.Visible = False
        btnRestore.Visible = False

        ' Show print preview
        PrintPreviewDialog1.Document = PrintDocument1
        If PrintPreviewDialog1.ShowDialog() = DialogResult.OK Then
            PrintDocument1.Print()
        End If

        ' Restore buttons after printing
        btnPrint.Visible = True
        btn_Delete.Visible = True
        btnRestore.Visible = True

        ' Restore previous selection if applicable
        If selectedRowIndex <> -1 Then
            dvgGraduate.Rows(selectedRowIndex).Selected = True
        End If
    End Sub

    Private Sub PrintDocument1_PrintPage(sender As Object, e As PrintPageEventArgs) Handles PrintDocument1.PrintPage
        Dim g As Graphics = e.Graphics
        g.PageUnit = GraphicsUnit.Point

        ' Ensure dvgGraduate is inside Panel21 before printing
        dvgGraduate.Parent = Panel21
        Application.DoEvents() ' Forces UI update before capture

        ' Create a high-resolution bitmap of Panel21
        Dim dvgBitmap As New Bitmap(Panel21.Width, Panel21.Height)
        Panel21.DrawToBitmap(dvgBitmap, New Rectangle(0, 0, Panel21.Width, Panel21.Height))

        ' Scale the image for better printing
        Dim pageBounds As Rectangle = e.MarginBounds
        Dim scaleFactor As Double = Math.Min(pageBounds.Width / Panel21.Width, pageBounds.Height / Panel21.Height) * 0.9 ' 20% larger
        Dim scaledWidth As Integer = CInt(Panel21.Width * scaleFactor)
        Dim scaledHeight As Integer = CInt(Panel21.Height * scaleFactor)
        Dim xPos As Integer = pageBounds.Left + (pageBounds.Width - scaledWidth) \ 2 - 120 ' Move left
        Dim yPos As Integer = pageBounds.Top + 10 - 110 ' Move up

        ' Draw the resized DataGridView image onto the print page
        g.DrawImage(dvgBitmap, New Rectangle(xPos, yPos, scaledWidth, scaledHeight))

        ' Add a professional footer with print date
        Dim footerFont As New Font("Arial", 12, FontStyle.Italic)
        g.DrawString("Printed on: " & DateTime.Now.ToString("MMMM dd, yyyy hh:mm tt"), footerFont, Brushes.Black, xPos, yPos + scaledHeight + 15)
    End Sub

    Private Sub SetupDataGridView()
        ' Ensure dvgGraduate is inside Panel21 and properly docked
        dvgGraduate.Parent = Panel21
        dvgGraduate.Dock = DockStyle.Fill
        dvgGraduate.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dvgGraduate.AllowUserToAddRows = False
        dvgGraduate.AllowUserToDeleteRows = False
        dvgGraduate.AllowUserToResizeRows = False
        dvgGraduate.ReadOnly = True
        dvgGraduate.BackgroundColor = Color.White
        dvgGraduate.BorderStyle = BorderStyle.None
        dvgGraduate.ColumnHeadersDefaultCellStyle.Font = New Font("Arial", 14, FontStyle.Bold)
        dvgGraduate.DefaultCellStyle.Font = New Font("Arial", 12)
    End Sub

    Private Sub Panel21_Paint(sender As Object, e As PaintEventArgs) Handles Panel21.Paint

    End Sub
End Class
