Imports MySql.Data.MySqlClient
Imports Microsoft.Office.Interop

Public Class ExamplePrint

    Private Sub btnprint_Click(sender As Object, e As EventArgs) Handles btnprint.Click
        Try
            ' === CONNECT TO MYSQL ===
            Dim connStr As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
            Dim query As String = "SELECT * FROM studentsprofile WHERE PatientID = 'S00001'" ' <-- Change PatientID filter

            Dim conn As New MySqlConnection(connStr)
            conn.Open()
            Dim cmd As New MySqlCommand(query, conn)
            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            If reader.Read() Then
                ' === OPEN WORD ===
                Dim wordApp As New Word.Application
                wordApp.Visible = True
                Dim wordDoc As Word.Document = wordApp.Documents.Add()

                ' === ADD TITLE ===
                Dim rng As Word.Range = wordDoc.Range(0, 0)
                rng.Text = "STUDENT PROFILE INFORMATION" & vbCrLf
                rng.Font.Size = 14
                rng.Font.Bold = True
                rng.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter
                rng.InsertParagraphAfter()

                ' === ADD STUDENT INFO ===
                Dim info As String =
                    "Patient ID: " & reader("PatientID").ToString() & vbCrLf &
                    "Student ID: " & reader("StudentID").ToString() & vbCrLf &
                    "Name: " & reader("Lname").ToString() & ", " & reader("Fname").ToString() & " " & reader("Mname").ToString() & vbCrLf &
                    "Gender: " & reader("Gender").ToString() & vbCrLf &
                    "Age: " & reader("Age").ToString() & vbCrLf &
                    "Address: " & reader("HomeAddress").ToString() & vbCrLf &
                    "Religion: " & reader("Religion").ToString() & vbCrLf &
                    "Nationality: " & reader("Nationality").ToString() & vbCrLf &
                    "Contact: " & reader("Contact").ToString() & vbCrLf &
                    "Date of Birth: " & reader("DateOfBirth").ToString() & vbCrLf &
                    "Place of Birth: " & reader("BirthOfPlace").ToString()

                wordDoc.Content.InsertAfter(vbCrLf & info)

            Else
                MessageBox.Show("No student found.")
            End If

            reader.Close()
            conn.Close()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

End Class
