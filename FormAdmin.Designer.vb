<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormAdmin
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormAdmin))
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        txt_username = New TextBox()
        txt_password = New TextBox()
        btn_Adclear = New Button()
        btn_Addelete = New Button()
        btn_Adedit = New Button()
        btn_Adsave = New Button()
        DataGridView1 = New DataGridView()
        Column1 = New DataGridViewTextBoxColumn()
        Column2 = New DataGridViewTextBoxColumn()
        Column3 = New DataGridViewTextBoxColumn()
        Column4 = New DataGridViewTextBoxColumn()
        Column5 = New DataGridViewTextBoxColumn()
        Column6 = New DataGridViewTextBoxColumn()
        Column7 = New DataGridViewTextBoxColumn()
        Column8 = New DataGridViewTextBoxColumn()
        txt_nurse_fName = New TextBox()
        txt_nurse_lName = New TextBox()
        Label4 = New Label()
        Label5 = New Label()
        Label7 = New Label()
        txt_nurse_contactNumber = New TextBox()
        txt_nurse_mName = New TextBox()
        Label8 = New Label()
        Label9 = New Label()
        txt_Adsearch = New TextBox()
        Label6 = New Label()
        combo_user_type = New ComboBox()
        txt_UserID = New TextBox()
        Label10 = New Label()
        PictureBox3 = New PictureBox()
        PictureBox1 = New PictureBox()
        PictureBox2 = New PictureBox()
        PictureBox4 = New PictureBox()
        Panel1 = New Panel()
        Label11 = New Label()
        PictureProfile = New PictureBox()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        CType(PictureProfile, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Label1.Font = New Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(0, 2)
        Label1.Name = "Label1"
        Label1.Size = New Size(338, 47)
        Label1.TabIndex = 1
        Label1.Text = "WELCOME ADMIN!"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        Label2.ForeColor = Color.White
        Label2.Location = New Point(35, 97)
        Label2.Name = "Label2"
        Label2.Size = New Size(80, 20)
        Label2.TabIndex = 2
        Label2.Text = "Username"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        Label3.ForeColor = Color.White
        Label3.Location = New Point(39, 135)
        Label3.Name = "Label3"
        Label3.Size = New Size(76, 20)
        Label3.TabIndex = 3
        Label3.Text = "Password"
        ' 
        ' txt_username
        ' 
        txt_username.Font = New Font("Segoe UI", 9.75F)
        txt_username.Location = New Point(123, 93)
        txt_username.Name = "txt_username"
        txt_username.Size = New Size(171, 25)
        txt_username.TabIndex = 4
        ' 
        ' txt_password
        ' 
        txt_password.Font = New Font("Segoe UI", 9.75F)
        txt_password.Location = New Point(124, 130)
        txt_password.Name = "txt_password"
        txt_password.Size = New Size(171, 25)
        txt_password.TabIndex = 5
        ' 
        ' btn_Adclear
        ' 
        btn_Adclear.BackColor = Color.Transparent
        btn_Adclear.Cursor = Cursors.Hand
        btn_Adclear.FlatStyle = FlatStyle.Flat
        btn_Adclear.Font = New Font("Trebuchet MS", 11.25F, FontStyle.Bold)
        btn_Adclear.ForeColor = Color.White
        btn_Adclear.Location = New Point(507, 264)
        btn_Adclear.Name = "btn_Adclear"
        btn_Adclear.Size = New Size(133, 55)
        btn_Adclear.TabIndex = 26
        btn_Adclear.Text = "Clear"
        btn_Adclear.UseVisualStyleBackColor = False
        ' 
        ' btn_Addelete
        ' 
        btn_Addelete.BackColor = Color.Transparent
        btn_Addelete.Cursor = Cursors.Hand
        btn_Addelete.FlatStyle = FlatStyle.Flat
        btn_Addelete.Font = New Font("Trebuchet MS", 11.25F, FontStyle.Bold)
        btn_Addelete.ForeColor = Color.White
        btn_Addelete.Location = New Point(368, 264)
        btn_Addelete.Name = "btn_Addelete"
        btn_Addelete.Size = New Size(133, 55)
        btn_Addelete.TabIndex = 25
        btn_Addelete.Text = "Delete"
        btn_Addelete.UseVisualStyleBackColor = False
        ' 
        ' btn_Adedit
        ' 
        btn_Adedit.BackColor = Color.Transparent
        btn_Adedit.Cursor = Cursors.Hand
        btn_Adedit.FlatStyle = FlatStyle.Flat
        btn_Adedit.Font = New Font("Trebuchet MS", 11.25F, FontStyle.Bold)
        btn_Adedit.ForeColor = Color.White
        btn_Adedit.Location = New Point(229, 264)
        btn_Adedit.Name = "btn_Adedit"
        btn_Adedit.Size = New Size(133, 55)
        btn_Adedit.TabIndex = 24
        btn_Adedit.Text = "Update"
        btn_Adedit.UseVisualStyleBackColor = False
        ' 
        ' btn_Adsave
        ' 
        btn_Adsave.BackColor = Color.Transparent
        btn_Adsave.Cursor = Cursors.Hand
        btn_Adsave.FlatStyle = FlatStyle.Flat
        btn_Adsave.Font = New Font("Trebuchet MS", 11.25F, FontStyle.Bold)
        btn_Adsave.ForeColor = Color.White
        btn_Adsave.Location = New Point(83, 264)
        btn_Adsave.Name = "btn_Adsave"
        btn_Adsave.Size = New Size(140, 55)
        btn_Adsave.TabIndex = 23
        btn_Adsave.Text = "Save "
        btn_Adsave.UseVisualStyleBackColor = False
        ' 
        ' DataGridView1
        ' 
        DataGridView1.AllowUserToAddRows = False
        DataGridView1.AllowUserToDeleteRows = False
        DataGridView1.BackgroundColor = Color.White
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {Column1, Column2, Column3, Column4, Column5, Column6, Column7, Column8})
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = SystemColors.Window
        DataGridViewCellStyle1.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle1.ForeColor = Color.Black
        DataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = DataGridViewTriState.False
        DataGridView1.DefaultCellStyle = DataGridViewCellStyle1
        DataGridView1.GridColor = Color.Black
        DataGridView1.Location = New Point(1, 325)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.ReadOnly = True
        DataGridView1.RowHeadersVisible = False
        DataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DataGridView1.Size = New Size(766, 163)
        DataGridView1.TabIndex = 27
        ' 
        ' Column1
        ' 
        Column1.HeaderText = "User Name"
        Column1.Name = "Column1"
        Column1.ReadOnly = True
        ' 
        ' Column2
        ' 
        Column2.HeaderText = "Password"
        Column2.Name = "Column2"
        Column2.ReadOnly = True
        ' 
        ' Column3
        ' 
        Column3.HeaderText = "Username"
        Column3.Name = "Column3"
        Column3.ReadOnly = True
        ' 
        ' Column4
        ' 
        Column4.HeaderText = "First Name"
        Column4.Name = "Column4"
        Column4.ReadOnly = True
        ' 
        ' Column5
        ' 
        Column5.HeaderText = "Middle Name"
        Column5.Name = "Column5"
        Column5.ReadOnly = True
        ' 
        ' Column6
        ' 
        Column6.HeaderText = "Contact Number"
        Column6.Name = "Column6"
        Column6.ReadOnly = True
        ' 
        ' Column7
        ' 
        Column7.HeaderText = "User Type"
        Column7.Name = "Column7"
        Column7.ReadOnly = True
        ' 
        ' Column8
        ' 
        Column8.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
        Column8.HeaderText = "User ID"
        Column8.Name = "Column8"
        Column8.ReadOnly = True
        Column8.Width = 64
        ' 
        ' txt_nurse_fName
        ' 
        txt_nurse_fName.Font = New Font("Segoe UI", 9.75F)
        txt_nurse_fName.Location = New Point(123, 217)
        txt_nurse_fName.Name = "txt_nurse_fName"
        txt_nurse_fName.Size = New Size(171, 25)
        txt_nurse_fName.TabIndex = 31
        ' 
        ' txt_nurse_lName
        ' 
        txt_nurse_lName.Font = New Font("Segoe UI", 9.75F)
        txt_nurse_lName.Location = New Point(125, 173)
        txt_nurse_lName.Name = "txt_nurse_lName"
        txt_nurse_lName.Size = New Size(171, 25)
        txt_nurse_lName.TabIndex = 30
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        Label4.ForeColor = Color.White
        Label4.Location = New Point(32, 222)
        Label4.Name = "Label4"
        Label4.Size = New Size(86, 20)
        Label4.TabIndex = 29
        Label4.Text = "First Name"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        Label5.ForeColor = Color.White
        Label5.Location = New Point(45, 177)
        Label5.Name = "Label5"
        Label5.Size = New Size(71, 20)
        Label5.TabIndex = 28
        Label5.Text = "Surname"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.BackColor = Color.Transparent
        Label7.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        Label7.ForeColor = Color.White
        Label7.Location = New Point(343, 131)
        Label7.Name = "Label7"
        Label7.Size = New Size(78, 20)
        Label7.TabIndex = 36
        Label7.Text = "User Type"
        ' 
        ' txt_nurse_contactNumber
        ' 
        txt_nurse_contactNumber.Font = New Font("Segoe UI", 9.75F)
        txt_nurse_contactNumber.Location = New Point(429, 89)
        txt_nurse_contactNumber.Name = "txt_nurse_contactNumber"
        txt_nurse_contactNumber.Size = New Size(159, 25)
        txt_nurse_contactNumber.TabIndex = 35
        ' 
        ' txt_nurse_mName
        ' 
        txt_nurse_mName.Font = New Font("Segoe UI", 9.75F)
        txt_nurse_mName.Location = New Point(431, 52)
        txt_nurse_mName.Name = "txt_nurse_mName"
        txt_nurse_mName.Size = New Size(159, 25)
        txt_nurse_mName.TabIndex = 34
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.BackColor = Color.Transparent
        Label8.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        Label8.ForeColor = Color.White
        Label8.Location = New Point(302, 92)
        Label8.Name = "Label8"
        Label8.Size = New Size(125, 20)
        Label8.TabIndex = 33
        Label8.Text = "Contact Number"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.BackColor = Color.Transparent
        Label9.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        Label9.ForeColor = Color.White
        Label9.Location = New Point(319, 55)
        Label9.Name = "Label9"
        Label9.Size = New Size(103, 20)
        Label9.TabIndex = 32
        Label9.Text = "Middle Name"
        ' 
        ' txt_Adsearch
        ' 
        txt_Adsearch.Font = New Font("Segoe UI", 9.75F)
        txt_Adsearch.Location = New Point(428, 223)
        txt_Adsearch.Name = "txt_Adsearch"
        txt_Adsearch.Size = New Size(162, 25)
        txt_Adsearch.TabIndex = 40
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        Label6.ForeColor = Color.White
        Label6.Location = New Point(324, 225)
        Label6.Name = "Label6"
        Label6.Size = New Size(91, 20)
        Label6.TabIndex = 39
        Label6.Text = "Search User"
        ' 
        ' combo_user_type
        ' 
        combo_user_type.Font = New Font("Segoe UI", 9.75F)
        combo_user_type.FormattingEnabled = True
        combo_user_type.Items.AddRange(New Object() {"nurse", "cic", "admin"})
        combo_user_type.Location = New Point(427, 131)
        combo_user_type.Name = "combo_user_type"
        combo_user_type.Size = New Size(163, 25)
        combo_user_type.TabIndex = 41
        ' 
        ' txt_UserID
        ' 
        txt_UserID.Font = New Font("Segoe UI", 9.75F)
        txt_UserID.Location = New Point(121, 56)
        txt_UserID.Name = "txt_UserID"
        txt_UserID.ReadOnly = True
        txt_UserID.Size = New Size(171, 25)
        txt_UserID.TabIndex = 42
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.BackColor = Color.Transparent
        Label10.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        Label10.ForeColor = Color.White
        Label10.Location = New Point(54, 59)
        Label10.Name = "Label10"
        Label10.Size = New Size(61, 20)
        Label10.TabIndex = 43
        Label10.Text = "User ID"
        ' 
        ' PictureBox3
        ' 
        PictureBox3.BackColor = Color.Transparent
        PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), Image)
        PictureBox3.Location = New Point(372, 271)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(34, 32)
        PictureBox3.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox3.TabIndex = 46
        PictureBox3.TabStop = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = Color.Transparent
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(511, 272)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(43, 32)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 47
        PictureBox1.TabStop = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = Color.Transparent
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(232, 271)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(34, 32)
        PictureBox2.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox2.TabIndex = 48
        PictureBox2.TabStop = False
        ' 
        ' PictureBox4
        ' 
        PictureBox4.BackColor = Color.Transparent
        PictureBox4.Image = CType(resources.GetObject("PictureBox4.Image"), Image)
        PictureBox4.Location = New Point(94, 272)
        PictureBox4.Name = "PictureBox4"
        PictureBox4.Size = New Size(34, 32)
        PictureBox4.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox4.TabIndex = 49
        PictureBox4.TabStop = False
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Panel1.Controls.Add(Label1)
        Panel1.ForeColor = Color.White
        Panel1.Location = New Point(0, 2)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(767, 49)
        Panel1.TabIndex = 51
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.BackColor = Color.Transparent
        Label11.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        Label11.ForeColor = Color.White
        Label11.Location = New Point(615, 59)
        Label11.Name = "Label11"
        Label11.Size = New Size(111, 20)
        Label11.TabIndex = 52
        Label11.Text = "Change Profile"
        ' 
        ' PictureProfile
        ' 
        PictureProfile.Image = CType(resources.GetObject("PictureProfile.Image"), Image)
        PictureProfile.Location = New Point(621, 88)
        PictureProfile.Name = "PictureProfile"
        PictureProfile.Size = New Size(100, 75)
        PictureProfile.SizeMode = PictureBoxSizeMode.Zoom
        PictureProfile.TabIndex = 53
        PictureProfile.TabStop = False
        ' 
        ' FormAdmin
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(764, 488)
        Controls.Add(PictureProfile)
        Controls.Add(Label11)
        Controls.Add(PictureBox4)
        Controls.Add(PictureBox2)
        Controls.Add(PictureBox1)
        Controls.Add(PictureBox3)
        Controls.Add(Label10)
        Controls.Add(txt_UserID)
        Controls.Add(combo_user_type)
        Controls.Add(txt_Adsearch)
        Controls.Add(Label6)
        Controls.Add(Label7)
        Controls.Add(txt_nurse_contactNumber)
        Controls.Add(txt_nurse_mName)
        Controls.Add(Label8)
        Controls.Add(Label9)
        Controls.Add(txt_nurse_fName)
        Controls.Add(txt_nurse_lName)
        Controls.Add(Label4)
        Controls.Add(Label5)
        Controls.Add(DataGridView1)
        Controls.Add(btn_Adclear)
        Controls.Add(btn_Addelete)
        Controls.Add(btn_Adedit)
        Controls.Add(btn_Adsave)
        Controls.Add(txt_password)
        Controls.Add(txt_username)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Panel1)
        ForeColor = Color.Black
        Name = "FormAdmin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Admin"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureProfile, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents logoutBtn3 As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txt_username As TextBox
    Friend WithEvents txt_password As TextBox
    Friend WithEvents btn_Adclear As Button
    Friend WithEvents btn_Addelete As Button
    Friend WithEvents btn_Adedit As Button
    Friend WithEvents btn_Adsave As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents txt_nurse_fName As TextBox
    Friend WithEvents txt_nurse_lName As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txt_user_type As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txt_nurse_contactNumber As TextBox
    Friend WithEvents txt_nurse_mName As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents txt_Adsearch As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents combo_user_type As ComboBox
    Friend WithEvents txt_UserID As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
    Friend WithEvents Column6 As DataGridViewTextBoxColumn
    Friend WithEvents Column7 As DataGridViewTextBoxColumn
    Friend WithEvents Column8 As DataGridViewTextBoxColumn
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label11 As Label
    Friend WithEvents PictureProfile As PictureBox
End Class



