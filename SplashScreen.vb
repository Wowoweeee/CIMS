Public NotInheritable Class SplashScreen

    Private WithEvents Timer1 As New Timer()

    Private Sub SplashScreen_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        ' Make form borderless and white background
        Me.FormBorderStyle = FormBorderStyle.None
        Me.BackColor = Color.White

        ' Fix application title label
        If ApplicationTitle IsNot Nothing Then
            ApplicationTitle.Text = "Clinic Information Management System"
            ApplicationTitle.ForeColor = Color.Black
            ApplicationTitle.AutoSize = False
            ApplicationTitle.Width = Me.Width
            ApplicationTitle.TextAlign = ContentAlignment.MiddleCenter
            ApplicationTitle.Font = New Font("Segoe UI", 14, FontStyle.Bold)
        End If


        ' Start splash screen timer
        Timer1.Interval = 5000
        Timer1.Start()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Timer1.Stop()
        Me.Hide()

        Dim homepage As New FormHomePage()
        homepage.Show()
    End Sub

    Private Sub MainLayoutPanel_Paint(sender As Object, e As PaintEventArgs) Handles MainLayoutPanel.Paint

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub Version_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click

    End Sub
End Class
