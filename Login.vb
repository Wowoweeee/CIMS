Imports System.IO
Imports MySql.Data.MySqlClient
'DIRI NA PART ANG SA PAG CONNECT SA DATABASE UG VB
Public Class Login
    Dim Mysqlconn As MySqlConnection
    Dim COMMAND As MySqlCommand
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs)
        Mysqlconn = New MySqlConnection
        Mysqlconn.ConnectionString =
        "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Try
            Mysqlconn.Open()
            MessageBox.Show("Connected!")
            Mysqlconn.Close()

        Catch ex As MySqlException
            MessageBox.Show(ex.Message)
        Finally
            Mysqlconn.Dispose()
        End Try
    End Sub


    Public Property UserType As String



    ' Shared property to hold the profile picture data
    Public Shared ProfilePictureData As Byte()

    Private Sub loginBtn_Click(sender As Object, e As EventArgs) Handles loginBtn.Click
        ' Reset the visibility of the error labels
        lblWrongUserName.Visible = False
        lblWrongPassword.Visible = False

        ' Check if fields are empty
        If String.IsNullOrWhiteSpace(txtUser.Text) Or String.IsNullOrWhiteSpace(txtPass.Text) Then
            MessageBox.Show("Please enter both username and password.")
            Return
        End If

        ' Initialize variables to track invalid credentials
        Dim usernameExists As Boolean = False
        Dim passwordCorrect As Boolean = False

        ' Connect to the database
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Using Mysqlconn As New MySqlConnection(connectionString)
            Dim Query As String = "SELECT * FROM user WHERE username=@username"
            Try
                Mysqlconn.Open()
                Dim COMMAND As New MySqlCommand(Query, Mysqlconn)
                COMMAND.Parameters.AddWithValue("@username", txtUser.Text)

                Using READER As MySqlDataReader = COMMAND.ExecuteReader()
                    If READER.Read() Then
                        ' Username exists, check password
                        usernameExists = True
                        If READER("password").ToString() = txtPass.Text Then
                            ' Correct password
                            passwordCorrect = True
                            ' Retrieve the user type and profile picture data
                            Dim userType As String = READER("user_type").ToString()
                            If Not IsDBNull(READER("profile")) Then
                                ProfilePictureData = CType(READER("profile"), Byte()) ' Store the binary data in a shared property
                            End If

                            ' Open the corresponding form based on user type
                            Select Case userType.ToLower()
                                Case "nurse"
                                    Dim formNurse As New FormNurse()
                                    formNurse.UpdateProfilePicture(ProfilePictureData) ' Pass the profile picture
                                    formNurse.Show()
                                Case "cic"
                                    Dim formCic As New FormCic()
                                    formCic.UpdateProfilePicture(ProfilePictureData) ' Pass the profile picture
                                    formCic.Show()
                                Case "admin"
                                    Dim formAdmin As New FormAdmin()
                                    formAdmin.Show() ' No profile picture handling for admin
                                Case Else
                                    MessageBox.Show("Unknown user type. Please contact support.")
                                    Return
                            End Select

                            ' Hide the login form
                            Me.Hide()
                        Else
                            ' Incorrect password
                            lblWrongPassword.Visible = True
                            MessageBox.Show("Incorrect password. Please try again.")
                        End If
                    Else
                        ' Incorrect username
                        lblWrongUserName.Visible = True
                        MessageBox.Show("Incorrect username. Please try again.")
                    End If
                End Using
            Catch ex As MySqlException
                MessageBox.Show("Error connecting to the database: " & ex.Message)
            End Try
        End Using

        ' If both username and password are incorrect, show both error labels
        If Not usernameExists Then
            lblWrongUserName.Visible = True
        End If

        If usernameExists AndAlso Not passwordCorrect Then
            lblWrongPassword.Visible = True
        End If

        ' If both username and password are incorrect, show message
        If Not usernameExists AndAlso Not passwordCorrect Then
            MessageBox.Show("Both username and password are incorrect. Please try again.")
        End If
    End Sub
    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Mysqlconn = New MySqlConnection
        Mysqlconn.ConnectionString =
        "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Try
            Mysqlconn.Open()
            MessageBox.Show("Connected!")
            Mysqlconn.Close()

        Catch ex As MySqlException
            MessageBox.Show(ex.Message)
        Finally
            Mysqlconn.Dispose()
        End Try
    End Sub

    Private Sub lblForgotPassword_Click(sender As Object, e As EventArgs) Handles lblForgotPassword.Click
        ' Ask the user to confirm they want to reset their password
        Dim result As DialogResult = MessageBox.Show("Do you want to reset your password via SMS?", "Forgot Password", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            ' Prompt the user to enter their registered phone number
            Dim phoneNumber As String = InputBox("Please enter your registered phone number:", "Password Reset via SMS")

            If String.IsNullOrWhiteSpace(phoneNumber) Then
                MessageBox.Show("No phone number entered. Password reset canceled.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                ' Simulate sending a password reset SMS
                MessageBox.Show("A password reset code has been sent to " & phoneNumber & ".", "Password Reset via SMS", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End If
    End Sub

    ' Declare a boolean to track password visibility
    Private isPasswordVisible As Boolean = False

    Private Sub txtPass_TextChanged(sender As Object, e As EventArgs) Handles txtPass.TextChanged
        ' Leave this empty unless additional logic is needed
    End Sub

    ' Event for the PictureBox (eye icon) click
    Private Sub picEye_Click(sender As Object, e As EventArgs) Handles picEye.Click
        ' Toggle password visibility
        isPasswordVisible = Not isPasswordVisible

        If isPasswordVisible Then
            txtPass.PasswordChar = ControlChars.NullChar ' Show password
            picEye.BackColor = Color.Green ' Change color to indicate visibility
        Else
            txtPass.PasswordChar = "*" ' Hide password (set your desired masking character)
            picEye.BackColor = Color.Red ' Change color to indicate hidden state
        End If
    End Sub


End Class ' End of the class definition