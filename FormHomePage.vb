Imports MySql.Data.MySqlClient

Public Class FormHomePage
    ' List to store the image file paths or resource names
    Private imageList As List(Of String)
    Private currentIndex As Integer = 0

    ' Timer control to handle auto-sliding
    Private WithEvents Timer1 As New Timer()

    ' Load the form and initialize the auto-sliding image functionality
    Private Sub FormHomePage_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Ensure the form starts at the top
        Me.AutoScrollPosition = New Point(0, 0)

        ' Initialize the image list with file paths or resources
        imageList = New List(Of String) From {
        "C:\Users\HP\Downloads\467478085_1302127947601907_1920126106588058169_n.jpg",
        "C:\Users\HP\Downloads\470051312_1297320478077239_4220103499664030622_n.jpg",
        "C:\Users\HP\Downloads\467471248_1141303127626428_5561612624010959649_n.jpg",
        "C:\Users\HP\Downloads\467565996_1253415742540321_6042252032334361417_n.jpg",
        "C:\Users\HP\Downloads\470053621_906855168308900_2221455048931754957_n.jpg",
        "C:\Users\HP\Downloads\467159548_1114369963705811_4677308065638211280_n.jpg"
    }

        ' Set the first image
        If imageList.Count > 0 Then
            PictureBox1.Image = Image.FromFile(imageList(currentIndex))
        End If

        ' Configure the Timer
        Timer1.Interval = 3000 ' Set interval to 3000ms (3 seconds)
        Timer1.Enabled = True ' Start the Timer
        TabControl1.DrawMode = TabDrawMode.OwnerDrawFixed
        TabControl2.DrawMode = TabDrawMode.OwnerDrawFixed

    End Sub


    Private Sub TabControl1_DrawItem(sender As Object, e As DrawItemEventArgs) Handles TabControl1.DrawItem
        ' Get the selected tab index
        Dim selectedIndex = e.Index

        ' Define the color for the selected tab and the unselected tab
        Dim selectedColor As Brush = New SolidBrush(Color.FromArgb(1, 53, 111)) ' Background color for selected tab
        Dim unselectedColor As Brush = New SolidBrush(Color.White) ' Background color for unselected tab
        Dim selectedTextColor As Brush = New SolidBrush(Color.White) ' Text color for selected tab
        Dim unselectedTextColor As Brush = New SolidBrush(Color.Black) ' Text color for unselected tab

        ' Check if the current tab is selected
        If selectedIndex = TabControl1.SelectedIndex Then
            ' Highlight the selected tab with a custom background color and white text
            e.Graphics.FillRectangle(selectedColor, e.Bounds)
            e.Graphics.DrawString(TabControl1.TabPages(selectedIndex).Text, e.Font, selectedTextColor, e.Bounds.X + 10, e.Bounds.Y + 5)
        Else
            ' Fill unselected tabs with the default background color and black text
            e.Graphics.FillRectangle(unselectedColor, e.Bounds)
            e.Graphics.DrawString(TabControl1.TabPages(selectedIndex).Text, e.Font, unselectedTextColor, e.Bounds.X + 10, e.Bounds.Y + 5)
        End If
    End Sub

    ' For TabControl2 (same code as TabControl1_DrawItem)
    Private Sub TabControl2_DrawItem(sender As Object, e As DrawItemEventArgs) Handles TabControl2.DrawItem
        ' Get the selected tab index
        Dim selectedIndex As Integer = e.Index

        ' Define the color for the selected tab and the unselected tab
        Dim selectedColor As Brush = New SolidBrush(Color.FromArgb(1, 53, 111)) ' Background color for selected tab
        Dim unselectedColor As Brush = New SolidBrush(Color.White) ' Background color for unselected tab
        Dim selectedTextColor As Brush = New SolidBrush(Color.White) ' Text color for selected tab
        Dim unselectedTextColor As Brush = New SolidBrush(Color.Black) ' Text color for unselected tab

        ' Check if the current tab is selected
        If selectedIndex = TabControl2.SelectedIndex Then
            ' Highlight the selected tab with a custom background color and white text
            e.Graphics.FillRectangle(selectedColor, e.Bounds)
            e.Graphics.DrawString(TabControl2.TabPages(selectedIndex).Text, e.Font, selectedTextColor, e.Bounds.X + 10, e.Bounds.Y + 5)
        Else
            ' Fill unselected tabs with the default background color and black text
            e.Graphics.FillRectangle(unselectedColor, e.Bounds)
            e.Graphics.DrawString(TabControl2.TabPages(selectedIndex).Text, e.Font, unselectedTextColor, e.Bounds.X + 10, e.Bounds.Y + 5)
        End If
    End Sub


    Private Sub TabControl1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles TabControl1.SelectedIndexChanged
        ' Force the TabControl to redraw when the selected index changes
        TabControl1.Invalidate()
    End Sub

    Private Sub TabControl2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles TabControl2.SelectedIndexChanged
        ' Force the TabControl to redraw when the selected index changes
        TabControl2.Invalidate()
    End Sub





    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        ' Increment the current index
        currentIndex += 1

        ' Loop back to the first image if at the end of the list
        If currentIndex >= imageList.Count Then
            currentIndex = 0
        End If

        ' Update the PictureBox with the next image
        PictureBox1.Image = Image.FromFile(imageList(currentIndex))
    End Sub

    ' Button click event for navigating to Dashboard
    Private Sub BtnDashboard_Click(sender As Object, e As EventArgs)
        Dim loginForm As New Login
        loginForm.Show()
    End Sub

    ' Button click event for logging out
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Dim result = MessageBox.Show("Are you sure you want to log out?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            Hide()
            Close() '
        End If
    End Sub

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

    Public LoggedInUserID As Integer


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
                        usernameExists = True
                        If READER("password").ToString() = txtPass.Text Then

                            passwordCorrect = True
                            ' Save the logged-in user ID for later use
                            SessionData.LoggedInUserID = Convert.ToInt32(READER("UserID"))

                            ' ✅ Save the logged-in username for later use
                            UserSession.LoggedInUsername = READER("username").ToString()

                            Dim userType As String = READER("user_type").ToString()
                            If Not IsDBNull(READER("profile")) Then
                                ProfilePictureData = CType(READER("profile"), Byte()) ' Store the binary data in a shared property
                            End If
                            Select Case userType.ToLower()
                                Case "nurse"
                                    Dim formNurse As New FormNurse()
                                    formNurse.UpdateProfilePicture(ProfilePictureData) ' Pass the profile picture
                                    formNurse.Show()
                                    Me.Hide()

                                Case "cic"
                                    Dim formCic As New FormCic()
                                    formCic.UpdateProfilePicture(ProfilePictureData) ' Pass the profile picture
                                    formCic.Show()
                                    Me.Hide()

                                Case "admin"
                                    Dim formAdmin As New FormAdmin()
                                    formAdmin.Show() ' Keep login form visible for admin
                                    ' Do NOT hide the login form

                                Case Else
                                    MessageBox.Show("Unknown user type. Please contact support.")
                                    Return
                            End Select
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

    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        Dim inputPassword As String = InputBox("Enter Password to access Admin Panel:", "Password Required")

        If inputPassword = "eda" Then
            FormAdmin.Show()
        ElseIf inputPassword <> "" Then
            MessageBox.Show("Incorrect password. Access denied.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

End Class
