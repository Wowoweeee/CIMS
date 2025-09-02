Imports MySql.Data.MySqlClient

Module SharedPatientIDModule
    ' Function to generate the next available PatientID based on the type
    Public Function GeneratePatientID(patientType As String) As String
        Dim prefix As String = If(patientType = "Student", "S", "E")
        Dim maxId As Integer = GetMaxPatientIDFromDatabase(prefix)
        Return prefix & maxId.ToString("D5")
    End Function

    ' Function to retrieve the max ID based on prefix from the database
    Private Function GetMaxPatientIDFromDatabase(prefix As String) As Integer
        Dim maxId As Integer = 0

        Try
            Using conn As New MySqlConnection("server=localhost;userid=root;password=-gold123456789;database=XavierAcademy")
                conn.Open()

                ' Query to get the highest PatientID from studentsprofile and archived_students
                Dim query As String = "SELECT MAX(id_num) FROM ( " &
                                  "SELECT MAX(CAST(SUBSTRING(PatientID, 2) AS UNSIGNED)) AS id_num FROM studentsprofile " &
                                  "WHERE PatientID LIKE @prefix " &
                                  "UNION " &
                                  "SELECT MAX(CAST(SUBSTRING(PatientID, 2) AS UNSIGNED)) AS id_num FROM archived_students " &
                                  "WHERE PatientID LIKE @prefix " &
                                  ") AS combined_results"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@prefix", prefix & "%")
                    Dim result = cmd.ExecuteScalar()
                    If result IsNot DBNull.Value AndAlso result IsNot Nothing Then
                        maxId = Convert.ToInt32(result) + 1
                    Else
                        maxId = 1
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error generating PatientID: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Return maxId
    End Function

    ' Function to get the current PatientID
    Public Function GetCurrentPatientID() As String
        ' This function should return the current PatientID based on your application's logic
        ' For demonstration, let's assume you have a variable that holds the current PatientID
        ' In a real application, you might retrieve this from a form, session, or database

        ' Example: return a hardcoded value or retrieve from a form
        ' Replace this with your actual logic to get the current PatientID
        Return "S00001" ' Example return value, replace with actual logic
    End Function
End Module