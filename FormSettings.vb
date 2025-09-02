Imports System.IO
Imports System.Text
Imports MySql.Data.MySqlClient

Public Class FormSettings
    Private WithEvents btn_DeleteGradeSec12 As Button
    Public Property NurseForm As FormNurse
    Public Property CicForm As FormCic
    Private connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"

    Private Sub FormSettings_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    End Sub

    Private Sub btn_AccountSettings_Click(sender As Object, e As EventArgs) Handles btn_AccountSettings.Click
        Dim adminForm As New FormAdmin()
        adminForm.DisableButton1()
        adminForm.Show()
    End Sub




    Private Sub BtnArchive_Click(sender As Object, e As EventArgs) Handles btnArchive.Click
        Dim confirm = MessageBox.Show("Are you sure you want to archive and delete graduated Senior High students?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If confirm = DialogResult.Yes Then
            ArchiveGraduatedStudents()

            ' Find FormNurse and activate btn_Patientss
            Dim found As Boolean = False
            For Each frm As Form In Application.OpenForms
                If TypeOf frm Is FormNurse Then
                    found = True
                    Dim nurseForm As FormNurse = DirectCast(frm, FormNurse)
                    nurseForm.btn_Patientss.PerformClick() ' Simulate button click
                    nurseForm.RefreshFormPatientss() ' Ensure FormPatientss refreshes
                    frm.BringToFront()
                    Exit For
                End If
            Next

            ' If FormNurse is not open, create and show it
            If Not found Then
                Dim nurseForm As New FormNurse()
                nurseForm.Show()
                nurseForm.btn_Patientss.PerformClick() ' Simulate button click
                nurseForm.RefreshFormPatientss() ' Ensure FormPatientss refreshes
            End If
        End If
    End Sub





    Private Sub ArchiveGraduatedStudents()
        Using connection As New MySqlConnection(connectionString)
            Try
                connection.Open()

                ' Move graduated students to archive
                Dim archiveQuery As String = "
            INSERT INTO archived_students (PatientID, StudentID, Lname, Fname, Mname, Gender, Age, HomeAddress, CivilStatus, Religion, Nationality, Contact, DateOfBirth, BirthOfPlace, FathersName, FConNum, FOccupation, MothersName, MConNum, MOccupation, PAddress, GuardianName, GConNum, GOccupation, GAddress, akallergy, hisOfDis, hisOfSur, adNote, Graduated)
            SELECT PatientID, StudentID, Lname, Fname, Mname, Gender, Age, HomeAddress, CivilStatus, Religion, Nationality, Contact, DateOfBirth, BirthOfPlace, FathersName, FConNum, FOccupation, MothersName, MConNum, MOccupation, PAddress, GuardianName, GConNum, GOccupation, GAddress, akallergy, hisOfDis, hisOfSur, adNote, Graduated
            FROM studentsprofile
            WHERE Graduated = '✔' AND PatientID IS NOT NULL AND StudentID IS NOT NULL;"

                ' Execute archive query
                Dim archivedRows As Integer
                Using archiveCommand As New MySqlCommand(archiveQuery, connection)
                    archivedRows = archiveCommand.ExecuteNonQuery()
                End Using

                ' Delete graduated students from main table
                Dim deleteQuery As String = "
            DELETE FROM studentsprofile
            WHERE Graduated = '✔';"

                ' Execute delete query
                Dim deletedRows As Integer
                Using deleteCommand As New MySqlCommand(deleteQuery, connection)
                    deletedRows = deleteCommand.ExecuteNonQuery()
                End Using

                ' Show a single message with total records processed
                MessageBox.Show(archivedRows & " records archived and " & deletedRows & " records deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub



    Private graduatedStudentsForm As FormGraduatedStudents = Nothing

    Private Sub btnGraduatedStudents_Click(sender As Object, e As EventArgs) Handles btnGraduatedStudents.Click
        ' Check if the form is already open
        If graduatedStudentsForm Is Nothing OrElse graduatedStudentsForm.IsDisposed Then
            graduatedStudentsForm = New FormGraduatedStudents()
            graduatedStudentsForm.Show()
        Else
            ' If already open, bring it to the front
            graduatedStudentsForm.BringToFront()
        End If
    End Sub











    Private Sub btnBackup_Click(sender As Object, e As EventArgs) Handles btnBackup.Click
        Try
            ' Define the backup file path
            Dim saveFileDialog As New SaveFileDialog With {
                .Filter = "SQL Files|*.sql",
                .Title = "Save Database Backup",
                .FileName = "XavierAcademy_Backup_" & Date.Now.ToString("yyyyMMdd_HHmmss") & ".sql"
            }

            If saveFileDialog.ShowDialog = DialogResult.OK Then
                Dim backupFilePath = saveFileDialog.FileName

                ' Command to back up the database
                Dim backupCommand = $"mysqldump --host=localhost --user=root --password=-gold123456789 XavierAcademy > ""{backupFilePath}"""

                ' Execute the backup command using CMD
                Dim process As New Process
                process.StartInfo.FileName = "cmd.exe"
                process.StartInfo.UseShellExecute = False
                process.StartInfo.RedirectStandardInput = True
                process.StartInfo.RedirectStandardOutput = True
                process.StartInfo.RedirectStandardError = True
                process.StartInfo.CreateNoWindow = True
                process.Start

                Using writer = process.StandardInput
                    If writer.BaseStream.CanWrite Then
                        writer.WriteLine(backupCommand)
                    End If
                End Using

                process.WaitForExit

                ' Check the exit code
                If process.ExitCode = 0 Then
                    MessageBox.Show("Database backup completed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("An error occurred during the backup process.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Backup Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnRestore_Click(sender As Object, e As EventArgs) Handles btnRestore.Click
        Try
            ' Open a dialog to select the backup file
            Dim openFileDialog As New OpenFileDialog With {
                .Filter = "SQL Files|*.sql",
                .Title = "Select Database Backup File"
            }

            If openFileDialog.ShowDialog = DialogResult.OK Then
                Dim backupFilePath = openFileDialog.FileName

                ' Command to restore the database
                Dim restoreCommand = $"mysql --host=localhost --user=root --password=-gold123456789 XavierAcademy < ""{backupFilePath}"""

                ' Execute the restore command using CMD
                Dim process As New Process
                process.StartInfo.FileName = "cmd.exe"
                process.StartInfo.UseShellExecute = False
                process.StartInfo.RedirectStandardInput = True
                process.StartInfo.RedirectStandardOutput = True
                process.StartInfo.RedirectStandardError = True
                process.StartInfo.CreateNoWindow = True
                process.Start()

                Using writer = process.StandardInput
                    If writer.BaseStream.CanWrite Then
                        writer.WriteLine(restoreCommand)
                    End If
                End Using

                process.WaitForExit()

                ' Check the exit code
                If process.ExitCode = 0 Then
                    MessageBox.Show("Database restoration completed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("An error occurred during the restoration process.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Restore Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Btn_HelpCenter_Click(sender As Object, e As EventArgs) Handles Btn_HelpCenter.Click
        Dim contactMessage = "For assistance, you can contact our School Nurse Help Center:" & vbCrLf &
                             "Call us at: 09776536413" & vbCrLf &
                             "Or reach us on Facebook: https://web.facebook.com/llauderes" & vbCrLf &
                             "Email: jbllauderes@gmail.com" & vbCrLf & vbCrLf &
                             "Developer Information:" & vbCrLf &
                             "1. Phone: 09638148164" & vbCrLf &
                             "2. Email: judemoriposadas@gmail.com" & vbCrLf &
                             "3. Facebook: https://web.facebook.com/fokmoriwowowee/" & vbCrLf & vbCrLf &
                             "We are here to help you with any issues you may encounter." & vbCrLf &
                             "Thank you for reaching out!"

        MessageBox.Show(contactMessage, "Help Center", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Dim result = MessageBox.Show("Are you sure you want to log out?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            Hide()

            Dim homepageForm As New FormHomePage
            homepageForm.Show()
            Close() '

        End If
    End Sub
End Class
