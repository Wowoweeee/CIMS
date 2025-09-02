Imports System.IO
Imports System.Text
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Tab
Imports MySql.Data.MySqlClient
Imports Mysqlx.XDevAPI.Common

Public Class FormNurse
    Dim totalStudents As Integer = 0
    Dim totalEmployees As Integer = 0
    Dim eventDate As DateTime = New DateTime(2025, 12, 31, 23, 59, 59) ' Set your target date for the countdown
    Dim currentTime As DateTime
    Private isBlinking As Boolean = False
    Public WithEvents gdvPatientss As New DataGridView()


    Public Property UserType As String



    Public Sub RefreshFormPatientss()
        If Formpatientss IsNot Nothing AndAlso Not Formpatientss.IsDisposed Then
            Formpatientss.LoadPatientData() ' Call a function that reloads data
        End If
    End Sub

    Private Sub NurseForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim savedImagePath As String = My.Settings.ProfilePicturePath
        If Not String.IsNullOrEmpty(savedImagePath) AndAlso IO.File.Exists(savedImagePath) Then
            Picture_Profile.Image = Image.FromFile(savedImagePath)
        End If
    End Sub

    Sub childform(ByVal form As Form)
        panel_Nurse.Controls.Clear()
        form.TopLevel = False
        form.MdiParent = Nothing ' Ensures the form is not an MDI child
        form.FormBorderStyle = FormBorderStyle.None
        form.Dock = DockStyle.Fill
        panel_Nurse.Controls.Add(form)
        form.Show()
    End Sub


    Private Sub PictureBox1_Click(sender As Object, e As EventArgs)
        ' Open the FormNurse and hide the current form
        Dim formNurse As New FormNurse()
        formNurse.Show()
        Me.Hide()
    End Sub

    Private Sub btn_XA_Click(sender As Object, e As EventArgs)
        ' Change button appearance if applicable

        ' Open the FormNurse and hide the current form
        Dim formNurse As New FormNurse()
        formNurse.Show()
        Me.Hide()
    End Sub

    Private Sub btn_Inventory_Click(sender As Object, e As EventArgs)
        Dim inventoryForm As New FormInventorylist
        childform(inventoryForm)
        inventoryForm.Size = panel_Nurse.ClientSize
    End Sub

    Private Sub ResetButtonStyles()
        ' Reset all button styles to their default state
        Dim buttons As Button() = {btn_Home, Btn_Settings, btn_Patientss, btn_School, Button2, btn_Generatereportlist, Button1, Calendar, btn_NewAnalysis}

        For Each btn As Button In buttons
            btn.BackColor = Color.FromArgb(240, 240, 240) ' Default light gray background color
            btn.ForeColor = Color.Black ' Default black font color
        Next
    End Sub


    Private Sub btn_Home_Click(sender As Object, e As EventArgs) Handles btn_Home.Click
        ResetButtonStyles()
        btn_Home.BackColor = Color.FromArgb(1, 53, 111)
        btn_Home.ForeColor = Color.White

        Dim formNurse As New FormNurse
        formNurse.Show()
        Me.Hide()
    End Sub

    ' Declare a global variable to store the form instance
    Private settingsForm As FormSettings = Nothing

    Private Sub Btn_Settings_Click(sender As Object, e As EventArgs) Handles Btn_Settings.Click
        ResetButtonStyles
        Btn_Settings.BackColor = Color.FromArgb(1, 53, 111)
        Btn_Settings.ForeColor = Color.White

        ' Check if the form is already open
        If settingsForm Is Nothing OrElse settingsForm.IsDisposed Then
            settingsForm = New FormSettings
            settingsForm.NurseForm = Me
            settingsForm.Show
        Else
            ' If already open, bring it to the front
            settingsForm.BringToFront
        End If
    End Sub


    Private Sub btn_Patientss_Click(sender As Object, e As EventArgs) Handles btn_Patientss.Click
        ResetButtonStyles()
        btn_Patientss.BackColor = Color.FromArgb(1, 53, 111)
        btn_Patientss.ForeColor = Color.White
        LoadPatientData()

        Dim formPatientss As New Formpatientss()
        childform(formPatientss)
    End Sub
    Public Sub LoadPatientData()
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
    Private Sub btn_School_Click(sender As Object, e As EventArgs) Handles btn_School.Click
        ResetButtonStyles()
        btn_School.BackColor = Color.FromArgb(1, 53, 111)
        btn_School.ForeColor = Color.White

        Dim formSchool As New FormSchool()
        childform(formSchool)
    End Sub

    Private Sub Button2_Click_1(sender As Object, e As EventArgs) Handles Button2.Click
        ResetButtonStyles()
        Button2.BackColor = Color.FromArgb(1, 53, 111)
        Button2.ForeColor = Color.White

        Dim formProfile As New FormProfile()
        childform(formProfile)
    End Sub

    Private Sub btn_Generatereportlist_Click(sender As Object, e As EventArgs) Handles btn_Generatereportlist.Click
        ResetButtonStyles()
        btn_Generatereportlist.BackColor = Color.FromArgb(1, 53, 111)
        btn_Generatereportlist.ForeColor = Color.White

        Dim generateForm As New FormGenerate()
        childform(generateForm)
        generateForm.Size = panel_Nurse.ClientSize
    End Sub

    Private Sub btn_NewAnalysis_Click(sender As Object, e As EventArgs) Handles btn_NewAnalysis.Click
        ResetButtonStyles()
        btn_NewAnalysis.BackColor = Color.FromArgb(1, 53, 111)
        btn_NewAnalysis.ForeColor = Color.White

        Dim formNewAnalysis As New FormAnalysis()
        childform(formNewAnalysis)
    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click
        ResetButtonStyles()
        Button1.BackColor = Color.FromArgb(1, 53, 111)
        Button1.ForeColor = Color.White

        Dim FormInventorylist As New FormInventorylist()
        childform(FormInventorylist)
    End Sub

    Private Sub Calendar_Click(sender As Object, e As EventArgs) Handles Calendar.Click
        ResetButtonStyles()
        Calendar.BackColor = Color.FromArgb(1, 53, 111)
        Calendar.ForeColor = Color.White

        Dim FormCalendar As New FormCalendar()
        childform(FormCalendar)
    End Sub





    Private Sub btn_Logout_Click(sender As Object, e As EventArgs) Handles btn_Logout.Click
        Dim result = MessageBox.Show("Are you sure you want to log out?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            Hide()

            Dim homepageForm As New FormHomePage
            homepageForm.Show()
            Close() '

        End If
    End Sub



    Private Sub GetCount(query As String, ByRef label As Label)
        Dim connString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Using conn As New MySqlConnection(connString)
            Try
                conn.Open()
                Dim cmd As New MySqlCommand(query, conn)
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                label.Text = count.ToString()
            Catch ex As Exception
                MessageBox.Show("Error fetching data: " & ex.Message)
            End Try
        End Using
    End Sub
    Public Sub UpdateProfilePicture(profilePictureData As Byte())
        If profilePictureData IsNot Nothing AndAlso profilePictureData.Length > 0 Then
            Try
                Using ms As New MemoryStream(profilePictureData)
                    Picture_Profile.Image = Image.FromStream(ms) ' Assuming Picture_Profile is your PictureBox
                End Using
            Catch ex As Exception
                MessageBox.Show("Error displaying profile picture: " & ex.Message)
            End Try
        Else
            MessageBox.Show("Profile picture not found or is empty.")
        End If
    End Sub


    Private Sub FormNurse_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Set up blinking timer
        Timer1.Interval = 500 ' Blink every 500 milliseconds
        Timer1.Enabled = False ' Start disabled

        ' Automatically determine correct school year (starts in July)
        Dim currentDate As Date = DateTime.Now
        Dim schoolYearStart As Integer

        If currentDate.Month >= 6 Then ' July to December = start of new SY
            schoolYearStart = currentDate.Year
        Else ' January to June = still part of previous SY
            schoolYearStart = currentDate.Year - 1
        End If

        Dim schoolYearEnd As Integer = schoolYearStart + 1
        lbl_SchoolYear.Text = $"{schoolYearStart}-{schoolYearEnd}"

        ' Set up real-time clock
        currentTime = DateTime.Now
        Timer2.Interval = 1000
        Timer2.Start()

        ' Load profile picture if saved
        If My.Settings.ProfilePicturePath <> String.Empty Then
            Picture_Profile.Image = Image.FromFile(My.Settings.ProfilePicturePath)
        End If

        ' Load homepage profile picture data
        UpdateProfilePicture(FormHomePage.ProfilePictureData)

        ' Load dashboard data
        LoadStudentCounts()
        LoadEmployeeCounts()
        LoadConsultationCases()
        LoadDentalCases()
        LoadBMICategories()
        LoadInventoryCounts()
        LoadDispenseData()
        LoadAllTotal()
        LoadAllTotalEmployees()
        AllTotalCommonCases()
        AllTotalDentals()
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Automatically determine correct school year (starts in July)
        Dim currentDate As Date = DateTime.Now
        Dim schoolYearStart As Integer

        If currentDate.Month >= 6 Then
            schoolYearStart = currentDate.Year
        Else
            schoolYearStart = currentDate.Year - 1
        End If

        Dim schoolYearEnd As Integer = schoolYearStart + 1
        lbl_SchoolYear.Text = $"{schoolYearStart}-{schoolYearEnd}"
    End Sub


    Private Sub AllTotalDentals()
        GetCount("SELECT COUNT(*) FROM dental WHERE 
              StudentPatientID IN (SELECT patientID FROM studentsprofile WHERE Gender IN ('Male', 'Female')) 
              OR EmployeePatientID IN (SELECT patientID FROM employeeprofile WHERE eGender IN ('Male', 'Female'));",
              AllTotalDental)
    End Sub

    'wowowee
    'asdasdas
    Private Sub AllTotalCommonCases()
        GetCount("SELECT COUNT(*) FROM consultation WHERE 
              StudentPatientID IN (SELECT patientID FROM studentsprofile WHERE Gender IN ('Male', 'Female')) 
              OR EmployeePatientID IN (SELECT patientID FROM employeeprofile WHERE eGender IN ('Male', 'Female'));",
              AllCommonCases)
    End Sub


    Private Sub LoadAllTotalEmployees()
        GetCount("SELECT COUNT(*) FROM employeeprofile WHERE eGender IN ('Male', 'Female');", AllTotalEmployees)
    End Sub


    Private Sub LoadAllTotal()
        GetCount("SELECT COUNT(*) FROM studentsprofile WHERE Gender IN ('Male', 'Female');", AllTotal)
    End Sub


    Private Sub LoadStudentCounts()
        GetCount("SELECT COUNT(*) FROM studentsprofile WHERE Gender = 'Male';", TotalMaleStudents)
        GetCount("SELECT COUNT(*) FROM studentsprofile WHERE Gender = 'Female';", TotalFemaleStudents)
    End Sub

    Private Sub LoadEmployeeCounts()
        GetCount("SELECT COUNT(*) FROM employeeprofile WHERE eGender = 'Male';", TotalMaleEmployee)
        GetCount("SELECT COUNT(*) FROM employeeprofile WHERE eGender = 'Female';", TotalFemaleEmployee)
    End Sub

    Private Sub LoadConsultationCases()
        GetCount("SELECT COUNT(*) FROM consultation WHERE StudentPatientID IN (SELECT patientID FROM studentsprofile WHERE Gender = 'Male') OR EmployeePatientID IN (SELECT patientID FROM employeeprofile WHERE eGender = 'Male');", TotalMaleCases)
        GetCount("SELECT COUNT(*) FROM consultation WHERE StudentPatientID IN (SELECT patientID FROM studentsprofile WHERE Gender = 'Female') OR EmployeePatientID IN (SELECT patientID FROM employeeprofile WHERE eGender = 'Female');", TotalFemaleCases)
    End Sub

    Private Sub LoadDentalCases()
        GetCount("SELECT COUNT(*) FROM dental WHERE StudentPatientID IN (SELECT patientID FROM studentsprofile WHERE Gender = 'Male') OR EmployeePatientID IN (SELECT patientID FROM employeeprofile WHERE eGender = 'Male');", TotalMaleDental)
        GetCount("SELECT COUNT(*) FROM dental WHERE StudentPatientID IN (SELECT patientID FROM studentsprofile WHERE Gender = 'Female') OR EmployeePatientID IN (SELECT patientID FROM employeeprofile WHERE eGender = 'Female');", TotalFemaleDental)
    End Sub

    Private Sub LoadBMICategories()
        ' Male BMI categories
        GetCount("SELECT COUNT(*) FROM generalsurvey WHERE bmi < 18.5 AND StudentPatientID IN (SELECT patientID FROM studentsprofile WHERE Gender = 'Male');", UnderMale)
        GetCount("SELECT COUNT(*) FROM generalsurvey WHERE bmi BETWEEN 18.5 AND 24.9 AND StudentPatientID IN (SELECT patientID FROM studentsprofile WHERE Gender = 'Male');", NormalMale)
        GetCount("SELECT COUNT(*) FROM generalsurvey WHERE bmi BETWEEN 25 AND 29.9 AND StudentPatientID IN (SELECT patientID FROM studentsprofile WHERE Gender = 'Male');", OverMale)
        GetCount("SELECT COUNT(*) FROM generalsurvey WHERE bmi >= 30 AND StudentPatientID IN (SELECT patientID FROM studentsprofile WHERE Gender = 'Male');", ObeseMale)

        ' Female BMI categories
        GetCount("SELECT COUNT(*) FROM generalsurvey WHERE bmi < 18.5 AND StudentPatientID IN (SELECT patientID FROM studentsprofile WHERE Gender = 'Female');", UnderFemale)
        GetCount("SELECT COUNT(*) FROM generalsurvey WHERE bmi BETWEEN 18.5 AND 24.9 AND StudentPatientID IN (SELECT patientID FROM studentsprofile WHERE Gender = 'Female');", NormalFemale)
        GetCount("SELECT COUNT(*) FROM generalsurvey WHERE bmi BETWEEN 25 AND 29.9 AND StudentPatientID IN (SELECT patientID FROM studentsprofile WHERE Gender = 'Female');", OverFemale)
        GetCount("SELECT COUNT(*) FROM generalsurvey WHERE bmi >= 30 AND StudentPatientID IN (SELECT patientID FROM studentsprofile WHERE Gender = 'Female');", ObeseFemale)
    End Sub

    Private Sub LoadInventoryCounts()
        GetCount("SELECT COUNT(*) FROM inventory WHERE Category = 'Equipments/Appliances';", Equipment)
        GetCount("SELECT COUNT(*) FROM inventory WHERE Category = 'Medications';", Medications)
        GetCount("SELECT COUNT(*) FROM inventory WHERE Category = 'Materials';", Materials)
        GetCount("SELECT COUNT(*) FROM inventory WHERE Category = 'Physical';", Physical)
    End Sub

    Private Sub LoadDispenseData()
        GetCount("SELECT SUM(CAST(Dispense AS SIGNED)) FROM inventory;", TotalDispense)
    End Sub

    Private Sub Label9_Click(sender As Object, e As EventArgs) Handles Label9.Click
        ' Start or stop blinking when Label9 is clicked
        isBlinking = Not isBlinking
        Timer1.Enabled = isBlinking
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Label9.Visible = Not Label9.Visible
    End Sub



    Private Sub Picture_Profile_Click(sender As Object, e As EventArgs) Handles Picture_Profile.Click
        MessageBox.Show("This is your current profile picture!", "Profile", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub



    Private Sub PictureBox11_Click(sender As Object, e As EventArgs) Handles PictureBox11.Click
        Dim formNurse As New FormNurse
        formNurse.Show()
        Hide()
    End Sub

    Private Sub Panel5_Paint(sender As Object, e As PaintEventArgs) Handles Panel5.Paint

    End Sub





    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        ' Update current time each tick
        currentTime = DateTime.Now
        ' Trigger the Paint event to refresh the display
        PanelDateTimeCountdown.Invalidate()
    End Sub

    Private Sub PanelDateTimeCountdown_Paint(sender As Object, e As PaintEventArgs) Handles PanelDateTimeCountdown.Paint
        ' Set up graphics and font for drawing
        Dim g As Graphics = e.Graphics
        Dim font As New Font("Arial", 12, FontStyle.Bold) ' Bold font

        ' Format the current date and time
        Dim currentDateText As String = currentTime.ToString("dddd, MMMM dd, yyyy")
        Dim currentTimeText As String = currentTime.ToString("hh:mm:ss tt")

        ' Clear background and draw the current date and time
        g.Clear(Color.White) ' Clear background

        ' Use a SolidBrush with the desired RGB color
        Dim brush As New SolidBrush(Color.Black)

        ' Draw the current date and time with the brush
        g.DrawString(currentDateText, font, brush, 10, 10) ' Draw date
        g.DrawString(currentTimeText, font, brush, 10, 30) ' Draw time
    End Sub

    Private Sub lbl_SchoolYear_Click(sender As Object, e As EventArgs) Handles lbl_SchoolYear.Click

    End Sub


End Class




























