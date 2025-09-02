Imports System.IO
Imports MySql.Data.MySqlClient

Public Class FormAdmin
    Dim conn As New MySqlConnection(("server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"))
    Dim i As Integer
    Dim dr As MySqlDataReader
    Private WithEvents TxtUser As TextBox
    Private WithEvents TxtPass As TextBox






    Public Sub DisableButton1()
    End Sub


    Private Sub FormAdmin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Clear existing columns if any
        DataGridView1.Columns.Clear()

        ' Add columns explicitly with names
        DataGridView1.Columns.Add("UserID", "User  ID") ' Add UserID column
        DataGridView1.Columns.Add("username", "Username")
        DataGridView1.Columns.Add("password", "Password")
        DataGridView1.Columns.Add("nurse_lName", "Last Name")
        DataGridView1.Columns.Add("nurse_fName", "First Name")
        DataGridView1.Columns.Add("nurse_mName", "Middle Name")
        DataGridView1.Columns.Add("nurse_contactNumber", "Contact Number")
        DataGridView1.Columns.Add("user_type", "User  Type")

        ' Add an image column for the profile picture
        Dim imageColumn As New DataGridViewImageColumn()
        imageColumn.Name = "ProfileImage"
        imageColumn.HeaderText = "Profile"
        imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom
        DataGridView1.Columns.Add(imageColumn)

        ' Load the data
        DVG_Load()
    End Sub

    Public Sub DVG_Load()
        DataGridView1.Rows.Clear()
        Try
            If conn.State = ConnectionState.Closed Then
                conn.Open()
            End If

            Dim cmd As New MySqlCommand("SELECT * FROM user", conn)
            dr = cmd.ExecuteReader()

            While dr.Read()
                Dim profileImage As Byte() = If(dr("profile") Is DBNull.Value, Nothing, CType(dr("profile"), Byte()))
                Dim image As Image = Nothing

                If profileImage IsNot Nothing Then
                    Using ms As New MemoryStream(profileImage)
                        image = Image.FromStream(ms)
                    End Using
                End If

                DataGridView1.Rows.Add(dr("UserID"), dr("username"), dr("password"),
                                   dr("nurse_lName"), dr("nurse_fName"),
                                   dr("nurse_mName"), dr("nurse_contactNumber"),
                                   dr("user_type"), image)
            End While
        Catch ex As Exception
            MessageBox.Show("Error loading data: " & ex.Message)
        Finally
            If dr IsNot Nothing AndAlso Not dr.IsClosed Then dr.Close()
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        ' Check if the clicked cell is a valid cell (not the header)
        If e.RowIndex >= 0 Then
            ' Get the selected row
            Dim selectedRow As DataGridViewRow = DataGridView1.Rows(e.RowIndex)

            ' Populate the text boxes with the selected row's data
            txt_UserID.Text = If(selectedRow.Cells("UserID").Value, "").ToString() ' Set UserID in the TextBox
            txt_username.Text = If(selectedRow.Cells("username").Value, "").ToString()
            txt_password.Text = If(selectedRow.Cells("password").Value, "").ToString()
            txt_nurse_lName.Text = If(selectedRow.Cells("nurse_lName").Value, "").ToString()
            txt_nurse_fName.Text = If(selectedRow.Cells("nurse_fName").Value, "").ToString()
            txt_nurse_mName.Text = If(selectedRow.Cells("nurse_mName").Value, "").ToString()
            txt_nurse_contactNumber.Text = If(selectedRow.Cells("nurse_contactNumber").Value, "").ToString()
            combo_user_type.Text = If(selectedRow.Cells("user_type").Value, "").ToString()

            ' If you want to display the profile image in PictureProfile
            If Not IsDBNull(selectedRow.Cells("ProfileImage").Value) AndAlso selectedRow.Cells("ProfileImage").Value IsNot Nothing Then
                PictureProfile.Image = CType(selectedRow.Cells("ProfileImage").Value, Image)
            Else
                PictureProfile.Image = Nothing
            End If
        End If
    End Sub
    Private Sub Btn_AdSave_Click(sender As Object, e As EventArgs) Handles btn_Adsave.Click
        Save()
        DVG_Load()
    End Sub

    Public Sub Save()
        Dim profile As Byte() = Nothing
        If PictureProfile.Image IsNot Nothing Then
            Using ms As New MemoryStream()
                Try
                    PictureProfile.Image.Save(ms, PictureProfile.Image.RawFormat)
                    profile = ms.ToArray()
                Catch ex As Exception
                    MessageBox.Show("Error saving image: " & ex.Message)
                    Return
                End Try
            End Using
        End If

        Try
            ' Validate required fields
            If String.IsNullOrEmpty(txt_username.Text) OrElse
           String.IsNullOrEmpty(txt_password.Text) OrElse
           String.IsNullOrEmpty(txt_nurse_lName.Text) OrElse
           String.IsNullOrEmpty(txt_nurse_fName.Text) OrElse
           String.IsNullOrEmpty(txt_nurse_mName.Text) OrElse
           String.IsNullOrEmpty(txt_nurse_contactNumber.Text) OrElse
           String.IsNullOrEmpty(combo_user_type.Text) Then
                MessageBox.Show("Please fill out all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            If conn.State = ConnectionState.Closed Then
                conn.Open()
            End If
            Dim cmd As New MySqlCommand("INSERT INTO `user` (`username`, `password`, `nurse_lName`, `nurse_fName`, `nurse_mName`, `nurse_contactNumber`, `user_type`, `profile`) VALUES (@username, @password, @nurse_lName, @nurse_fName, @nurse_mName, @nurse_contactNumber, @user_type, @profile)", conn)

            cmd.Parameters.AddWithValue("@username", txt_username.Text)
            cmd.Parameters.AddWithValue("@password", txt_password.Text)
            cmd.Parameters.AddWithValue("@nurse_lName", txt_nurse_lName.Text)
            cmd.Parameters.AddWithValue("@nurse_fName", txt_nurse_fName.Text)
            cmd.Parameters.AddWithValue("@nurse_mName", txt_nurse_mName.Text)
            cmd.Parameters.AddWithValue("@nurse_contactNumber", txt_nurse_contactNumber.Text)
            cmd.Parameters.AddWithValue("@user_type", combo_user_type.Text)
            cmd.Parameters.AddWithValue("@profile", If(profile Is Nothing, DBNull.Value, profile)) ' Corrected variable

            Dim i As Integer = cmd.ExecuteNonQuery()
            If i > 0 Then
                MessageBox.Show("Record Inserted Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                DVG_Load()
            Else
                MessageBox.Show("Record Insertion Failed!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MsgBox("Database error: " & ex.Message, MsgBoxStyle.Exclamation)
        Finally
            conn.Close()
        End Try
    End Sub



    Sub Edit()
        Dim profile As Byte() = Nothing
        If PictureProfile.Image IsNot Nothing Then
            Using ms As New MemoryStream()
                PictureProfile.Image.Save(ms, PictureProfile.Image.RawFormat)
                profile = ms.ToArray()
            End Using
        End If
        Try
            If conn.State = ConnectionState.Closed Then
                conn.Open()
            End If

            ' Ensure the UserID is not null
            Dim userIdValue = DataGridView1.CurrentRow?.Cells("UserID")?.Value
            If userIdValue Is Nothing Then
                MessageBox.Show("No User ID found for the selected row.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            ' Update query with profile field
            Dim cmd As New MySqlCommand("UPDATE `user` SET `username`=@username, `password`=@password, `nurse_lName`=@nurse_lName, `nurse_fName`=@nurse_fName, `nurse_mName`=@nurse_mName, `nurse_contactNumber`=@nurse_contactNumber, `user_type`=@user_type, `profile`=@profile WHERE `UserID`=@UserID", conn)
            cmd.Parameters.Clear()
            cmd.Parameters.AddWithValue("@username", txt_username.Text)
            cmd.Parameters.AddWithValue("@password", txt_password.Text)
            cmd.Parameters.AddWithValue("@nurse_lName", txt_nurse_lName.Text)
            cmd.Parameters.AddWithValue("@nurse_fName", txt_nurse_fName.Text)
            cmd.Parameters.AddWithValue("@nurse_mName", txt_nurse_mName.Text)
            cmd.Parameters.AddWithValue("@nurse_contactNumber", txt_nurse_contactNumber.Text)
            cmd.Parameters.AddWithValue("@user_type", combo_user_type.Text)
            cmd.Parameters.AddWithValue("@UserID", userIdValue) ' Get UserID from the selected row
            cmd.Parameters.AddWithValue("@profile", If(profile Is Nothing, DBNull.Value, profile)) ' Add the profile image if present

            i = cmd.ExecuteNonQuery()
            If i > 0 Then
                MessageBox.Show("Record Updated Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("Failed to Update Record!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            conn.Close()
        End Try
        clear()
        DVG_Load()
    End Sub
    Private Sub btn_Adedit_Click(sender As Object, e As EventArgs) Handles btn_Adedit.Click
        Edit()
    End Sub
    Private Sub PictureProfile_Click(sender As Object, e As EventArgs) Handles PictureProfile.Click
        Using openFileDialog As New OpenFileDialog()
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"
            If openFileDialog.ShowDialog() = DialogResult.OK Then
                Try
                    ' Ensure the file exists and is an image
                    If File.Exists(openFileDialog.FileName) Then
                        PictureProfile.Image = Image.FromFile(openFileDialog.FileName)
                    Else
                        MessageBox.Show("Invalid image file.")
                    End If
                Catch ex As Exception
                    MessageBox.Show("Error loading image: " & ex.Message)
                End Try
            End If
        End Using
    End Sub











    Public Sub clear()
        txt_username.Clear()
        txt_password.Clear()
        txt_nurse_lName.Clear()
        txt_nurse_fName.Clear()
        txt_nurse_mName.Clear()
        txt_nurse_contactNumber.Clear()
        combo_user_type.Text = ""
        txt_UserID.Clear()
        PictureProfile.Image = Nothing

    End Sub

    Private Sub btn_Adclear_Click(sender As Object, e As EventArgs) Handles btn_Adclear.Click
        clear()
    End Sub

























    Public Sub delete()
        If MsgBox("Are You Sure You Want To Delete This User", MsgBoxStyle.Question + vbYesNo) = vbYes Then
            Try
                If conn.State = ConnectionState.Closed Then
                    conn.Open()
                End If
                Dim cmd As New MySqlCommand("DELETE FROM `user` WHERE `username` = @username", conn)
                cmd.Parameters.Clear()
                cmd.Parameters.AddWithValue("@username", txt_username.Text)
                i = cmd.ExecuteNonQuery
                If i > 0 Then
                    MessageBox.Show("Record Delete Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Failed to Delete Record!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
            Finally
                conn.Close()
            End Try
            clear()
            DVG_Load()
        Else
            Return
        End If
    End Sub
    Private Sub btn_Addelete_Click(sender As Object, e As EventArgs) Handles btn_Addelete.Click
        delete()
    End Sub












    Private Sub txt_Adsearch_TextChanged(sender As Object, e As EventArgs) Handles txt_Adsearch.TextChanged
        DataGridView1.Rows.Clear()
        Try
            If conn.State = ConnectionState.Closed Then
                conn.Open()
            End If
            Dim cmd As New MySqlCommand("SELECT * FROM user WHERE username Like '%" & txt_Adsearch.Text & "%' OR nurse_lName Like '%" & txt_Adsearch.Text & "%'", conn)
            dr = cmd.ExecuteReader
            While dr.Read
                DataGridView1.Rows.Add(dr.Item("username"), dr.Item("password"), dr.Item("nurse_lName"), dr.Item("nurse_fName"), dr.Item("nurse_mName"), dr.Item("nurse_contactNumber"), dr.Item("user_type"))
            End While
            dr.Dispose()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub




















    Private Sub PictureBox4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
        Try
            If String.IsNullOrEmpty(txt_username.Text) OrElse
           String.IsNullOrEmpty(txt_password.Text) OrElse
           String.IsNullOrEmpty(txt_nurse_lName.Text) OrElse
           String.IsNullOrEmpty(txt_nurse_fName.Text) OrElse
           String.IsNullOrEmpty(txt_nurse_mName.Text) OrElse
           String.IsNullOrEmpty(txt_nurse_contactNumber.Text) OrElse
           String.IsNullOrEmpty(combo_user_type.Text) Then
                MessageBox.Show("Please fill out all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            If conn.State = ConnectionState.Closed Then
                conn.Open()
            End If
            Dim cmd As New MySqlCommand("INSERT INTO `user` (`username`, `password`, `nurse_lName`, `nurse_fName`, `nurse_mName`, `nurse_contactNumber`, `user_type`) VALUES (@username, @password, @nurse_lName, @nurse_fName, @nurse_mName, @nurse_contactNumber, @user_type)", conn)
            cmd.Parameters.AddWithValue("@username", txt_username.Text)
            cmd.Parameters.AddWithValue("@password", txt_password.Text)
            cmd.Parameters.AddWithValue("@nurse_lName", txt_nurse_lName.Text)
            cmd.Parameters.AddWithValue("@nurse_fName", txt_nurse_fName.Text)
            cmd.Parameters.AddWithValue("@nurse_mName", txt_nurse_mName.Text)
            cmd.Parameters.AddWithValue("@nurse_contactNumber", txt_nurse_contactNumber.Text)
            cmd.Parameters.AddWithValue("@user_type", combo_user_type.Text)

            Dim i As Integer = cmd.ExecuteNonQuery()
            If i > 0 Then
                MessageBox.Show("Record Inserted Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                DVG_load()
            Else
                MessageBox.Show("Record Insertion Failed!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Exclamation)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        Edit()
    End Sub

    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click
        delete()

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        clear()

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs)
        Dim result = MessageBox.Show("Are you sure you want to log out?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            If TxtUser IsNot Nothing Then
                TxtUser.Text = String.Empty
            End If
            If TxtPass IsNot Nothing Then
                TxtPass.Text = String.Empty
            End If
            MessageBox.Show("Logged out successfully.")
            Dim loginForm As New Login
            loginForm.Show()
            Hide()
        End If
    End Sub



End Class