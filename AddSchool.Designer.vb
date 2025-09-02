<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AddSchool
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Panel1 = New Panel()
        Label18 = New Label()
        TabControl1 = New TabControl()
        TabPage1 = New TabPage()
        dgvServices = New DataGridView()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        txt_Approvedby = New RichTextBox()
        txt_ServiceID = New TextBox()
        txt_Notedby = New RichTextBox()
        txt_Preparedby = New RichTextBox()
        txt_Frequency = New RichTextBox()
        Label2 = New Label()
        Label23 = New Label()
        txt_Description = New RichTextBox()
        Label1 = New Label()
        Label8 = New Label()
        txt_SchoolClinicServices = New RichTextBox()
        SaveServices = New Button()
        DeleteServices = New Button()
        UpdateServices = New Button()
        TabPage2 = New TabPage()
        dvgAccomplishment = New DataGridView()
        RichTextBox1 = New RichTextBox()
        btn_Delete = New Button()
        Label6 = New Label()
        Label7 = New Label()
        Label9 = New Label()
        RichTextBox2 = New RichTextBox()
        RichTextBox3 = New RichTextBox()
        txt_FrequencyDate = New RichTextBox()
        Label10 = New Label()
        txt_Recipients = New RichTextBox()
        Label26 = New Label()
        txt_Activities = New RichTextBox()
        Label11 = New Label()
        Label21 = New Label()
        btn_UpdateAccomplishment = New Button()
        btn_SaveAccomplishment = New Button()
        txt_AccomplishmentID = New TextBox()
        TabPage3 = New TabPage()
        Label17 = New Label()
        Label12 = New Label()
        Label13 = New Label()
        Label14 = New Label()
        RichTextBox4 = New RichTextBox()
        RichTextBox5 = New RichTextBox()
        RichTextBox6 = New RichTextBox()
        Delete = New Button()
        Update = New Button()
        Save = New Button()
        txt_Challenges = New RichTextBox()
        Label15 = New Label()
        txt_Recommendation = New RichTextBox()
        Label16 = New Label()
        TextBox1 = New TextBox()
        dgvRecCha = New DataGridView()
        Panel1.SuspendLayout()
        TabControl1.SuspendLayout()
        TabPage1.SuspendLayout()
        CType(dgvServices, ComponentModel.ISupportInitialize).BeginInit()
        TabPage2.SuspendLayout()
        CType(dvgAccomplishment, ComponentModel.ISupportInitialize).BeginInit()
        TabPage3.SuspendLayout()
        CType(dgvRecCha, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Panel1.Controls.Add(Label18)
        Panel1.Location = New Point(2, 1)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(716, 60)
        Panel1.TabIndex = 0
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.BackColor = Color.Transparent
        Label18.Font = New Font("Arial", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label18.ForeColor = Color.White
        Label18.Location = New Point(10, 13)
        Label18.Name = "Label18"
        Label18.Size = New Size(589, 37)
        Label18.TabIndex = 211
        Label18.Text = "SCHOOL CLINIC INFORMATION CRUD"
        ' 
        ' TabControl1
        ' 
        TabControl1.Appearance = TabAppearance.FlatButtons
        TabControl1.Controls.Add(TabPage1)
        TabControl1.Controls.Add(TabPage2)
        TabControl1.Controls.Add(TabPage3)
        TabControl1.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TabControl1.Location = New Point(-2, 63)
        TabControl1.Name = "TabControl1"
        TabControl1.Padding = New Point(10, 6)
        TabControl1.SelectedIndex = 0
        TabControl1.Size = New Size(724, 572)
        TabControl1.TabIndex = 0
        ' 
        ' TabPage1
        ' 
        TabPage1.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        TabPage1.Controls.Add(dgvServices)
        TabPage1.Controls.Add(Label5)
        TabPage1.Controls.Add(Label4)
        TabPage1.Controls.Add(Label3)
        TabPage1.Controls.Add(txt_Approvedby)
        TabPage1.Controls.Add(txt_ServiceID)
        TabPage1.Controls.Add(txt_Notedby)
        TabPage1.Controls.Add(txt_Preparedby)
        TabPage1.Controls.Add(txt_Frequency)
        TabPage1.Controls.Add(Label2)
        TabPage1.Controls.Add(Label23)
        TabPage1.Controls.Add(txt_Description)
        TabPage1.Controls.Add(Label1)
        TabPage1.Controls.Add(Label8)
        TabPage1.Controls.Add(txt_SchoolClinicServices)
        TabPage1.Controls.Add(SaveServices)
        TabPage1.Controls.Add(DeleteServices)
        TabPage1.Controls.Add(UpdateServices)
        TabPage1.Location = New Point(4, 35)
        TabPage1.Name = "TabPage1"
        TabPage1.Padding = New Padding(3)
        TabPage1.Size = New Size(716, 533)
        TabPage1.TabIndex = 0
        TabPage1.Text = "Services"
        ' 
        ' dgvServices
        ' 
        dgvServices.AllowUserToAddRows = False
        dgvServices.AllowUserToDeleteRows = False
        dgvServices.BackgroundColor = Color.White
        dgvServices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvServices.Location = New Point(217, 6)
        dgvServices.Name = "dgvServices"
        dgvServices.ReadOnly = True
        dgvServices.RowHeadersVisible = False
        dgvServices.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvServices.Size = New Size(494, 465)
        dgvServices.TabIndex = 239
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        Label5.ForeColor = Color.White
        Label5.Location = New Point(14, 472)
        Label5.Name = "Label5"
        Label5.Size = New Size(96, 16)
        Label5.TabIndex = 238
        Label5.Text = "Approved By::"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        Label4.ForeColor = Color.White
        Label4.Location = New Point(13, 432)
        Label4.Name = "Label4"
        Label4.Size = New Size(72, 16)
        Label4.TabIndex = 237
        Label4.Text = "Noted By::"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        Label3.ForeColor = Color.White
        Label3.Location = New Point(12, 389)
        Label3.Name = "Label3"
        Label3.Size = New Size(94, 16)
        Label3.TabIndex = 236
        Label3.Text = "Prepared By::"
        ' 
        ' txt_Approvedby
        ' 
        txt_Approvedby.ForeColor = Color.Black
        txt_Approvedby.Location = New Point(13, 489)
        txt_Approvedby.Name = "txt_Approvedby"
        txt_Approvedby.Size = New Size(197, 23)
        txt_Approvedby.TabIndex = 5
        txt_Approvedby.Text = ""
        ' 
        ' txt_ServiceID
        ' 
        txt_ServiceID.Font = New Font("Microsoft Sans Serif", 8.25F)
        txt_ServiceID.ForeColor = Color.Black
        txt_ServiceID.Location = New Point(94, 11)
        txt_ServiceID.Name = "txt_ServiceID"
        txt_ServiceID.Size = New Size(115, 20)
        txt_ServiceID.TabIndex = 225
        ' 
        ' txt_Notedby
        ' 
        txt_Notedby.ForeColor = Color.Black
        txt_Notedby.Location = New Point(13, 448)
        txt_Notedby.Name = "txt_Notedby"
        txt_Notedby.Size = New Size(197, 23)
        txt_Notedby.TabIndex = 4
        txt_Notedby.Text = ""
        ' 
        ' txt_Preparedby
        ' 
        txt_Preparedby.ForeColor = Color.Black
        txt_Preparedby.Location = New Point(12, 407)
        txt_Preparedby.Name = "txt_Preparedby"
        txt_Preparedby.Size = New Size(197, 23)
        txt_Preparedby.TabIndex = 3
        txt_Preparedby.Text = ""
        ' 
        ' txt_Frequency
        ' 
        txt_Frequency.Location = New Point(10, 290)
        txt_Frequency.Name = "txt_Frequency"
        txt_Frequency.Size = New Size(200, 93)
        txt_Frequency.TabIndex = 2
        txt_Frequency.Text = ""
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        Label2.ForeColor = Color.White
        Label2.Location = New Point(11, 273)
        Label2.Name = "Label2"
        Label2.Size = New Size(74, 16)
        Label2.TabIndex = 231
        Label2.Text = "Frequency"
        ' 
        ' Label23
        ' 
        Label23.AutoSize = True
        Label23.BackColor = Color.Transparent
        Label23.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        Label23.ForeColor = Color.White
        Label23.Location = New Point(13, 15)
        Label23.Name = "Label23"
        Label23.Size = New Size(72, 16)
        Label23.TabIndex = 226
        Label23.Text = "Service ID"
        ' 
        ' txt_Description
        ' 
        txt_Description.Location = New Point(10, 174)
        txt_Description.Name = "txt_Description"
        txt_Description.Size = New Size(199, 93)
        txt_Description.TabIndex = 1
        txt_Description.Text = ""
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        Label1.ForeColor = Color.White
        Label1.Location = New Point(10, 157)
        Label1.Name = "Label1"
        Label1.Size = New Size(78, 16)
        Label1.TabIndex = 229
        Label1.Text = "Description"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.BackColor = Color.Transparent
        Label8.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        Label8.ForeColor = Color.White
        Label8.Location = New Point(11, 44)
        Label8.Name = "Label8"
        Label8.Size = New Size(149, 16)
        Label8.TabIndex = 227
        Label8.Text = "School Clinic Services"
        ' 
        ' txt_SchoolClinicServices
        ' 
        txt_SchoolClinicServices.ForeColor = Color.Black
        txt_SchoolClinicServices.Location = New Point(10, 61)
        txt_SchoolClinicServices.Name = "txt_SchoolClinicServices"
        txt_SchoolClinicServices.Size = New Size(199, 93)
        txt_SchoolClinicServices.TabIndex = 0
        txt_SchoolClinicServices.Text = ""
        ' 
        ' SaveServices
        ' 
        SaveServices.BackColor = Color.White
        SaveServices.FlatStyle = FlatStyle.Flat
        SaveServices.Font = New Font("Microsoft Sans Serif", 11.25F)
        SaveServices.ForeColor = Color.Black
        SaveServices.Location = New Point(219, 478)
        SaveServices.Name = "SaveServices"
        SaveServices.Size = New Size(77, 34)
        SaveServices.TabIndex = 6
        SaveServices.Text = "Save"
        SaveServices.UseVisualStyleBackColor = False
        ' 
        ' DeleteServices
        ' 
        DeleteServices.BackColor = Color.White
        DeleteServices.FlatStyle = FlatStyle.Flat
        DeleteServices.Font = New Font("Microsoft Sans Serif", 11.25F)
        DeleteServices.ForeColor = Color.Black
        DeleteServices.Location = New Point(384, 479)
        DeleteServices.Name = "DeleteServices"
        DeleteServices.Size = New Size(77, 33)
        DeleteServices.TabIndex = 8
        DeleteServices.Text = "Delete"
        DeleteServices.UseVisualStyleBackColor = False
        ' 
        ' UpdateServices
        ' 
        UpdateServices.BackColor = Color.White
        UpdateServices.FlatStyle = FlatStyle.Flat
        UpdateServices.Font = New Font("Microsoft Sans Serif", 11.25F)
        UpdateServices.ForeColor = Color.Black
        UpdateServices.Location = New Point(302, 479)
        UpdateServices.Name = "UpdateServices"
        UpdateServices.Size = New Size(76, 33)
        UpdateServices.TabIndex = 7
        UpdateServices.Text = "Update"
        UpdateServices.UseVisualStyleBackColor = False
        ' 
        ' TabPage2
        ' 
        TabPage2.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        TabPage2.Controls.Add(dvgAccomplishment)
        TabPage2.Controls.Add(RichTextBox1)
        TabPage2.Controls.Add(btn_Delete)
        TabPage2.Controls.Add(Label6)
        TabPage2.Controls.Add(Label7)
        TabPage2.Controls.Add(Label9)
        TabPage2.Controls.Add(RichTextBox2)
        TabPage2.Controls.Add(RichTextBox3)
        TabPage2.Controls.Add(txt_FrequencyDate)
        TabPage2.Controls.Add(Label10)
        TabPage2.Controls.Add(txt_Recipients)
        TabPage2.Controls.Add(Label26)
        TabPage2.Controls.Add(txt_Activities)
        TabPage2.Controls.Add(Label11)
        TabPage2.Controls.Add(Label21)
        TabPage2.Controls.Add(btn_UpdateAccomplishment)
        TabPage2.Controls.Add(btn_SaveAccomplishment)
        TabPage2.Controls.Add(txt_AccomplishmentID)
        TabPage2.Location = New Point(4, 35)
        TabPage2.Name = "TabPage2"
        TabPage2.Padding = New Padding(3)
        TabPage2.Size = New Size(716, 533)
        TabPage2.TabIndex = 1
        TabPage2.Text = "Accomplishment"
        ' 
        ' dvgAccomplishment
        ' 
        dvgAccomplishment.AllowUserToAddRows = False
        dvgAccomplishment.AllowUserToDeleteRows = False
        dvgAccomplishment.BackgroundColor = Color.White
        dvgAccomplishment.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dvgAccomplishment.Location = New Point(211, 3)
        dvgAccomplishment.Name = "dvgAccomplishment"
        dvgAccomplishment.ReadOnly = True
        dvgAccomplishment.RowHeadersVisible = False
        dvgAccomplishment.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dvgAccomplishment.Size = New Size(499, 465)
        dvgAccomplishment.TabIndex = 218
        ' 
        ' RichTextBox1
        ' 
        RichTextBox1.Location = New Point(8, 395)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.Size = New Size(197, 23)
        RichTextBox1.TabIndex = 3
        RichTextBox1.Text = ""
        ' 
        ' btn_Delete
        ' 
        btn_Delete.BackColor = Color.Transparent
        btn_Delete.Font = New Font("Microsoft Sans Serif", 8.25F)
        btn_Delete.ForeColor = Color.Black
        btn_Delete.Location = New Point(374, 471)
        btn_Delete.Name = "btn_Delete"
        btn_Delete.Size = New Size(75, 33)
        btn_Delete.TabIndex = 8
        btn_Delete.Text = "Delete"
        btn_Delete.UseVisualStyleBackColor = False
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Label6.Font = New Font("Arial", 8.25F, FontStyle.Bold)
        Label6.ForeColor = Color.White
        Label6.Location = New Point(6, 464)
        Label6.Name = "Label6"
        Label6.Size = New Size(80, 14)
        Label6.TabIndex = 190
        Label6.Text = "Approved By:"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Label7.Font = New Font("Arial", 8.25F, FontStyle.Bold)
        Label7.ForeColor = Color.White
        Label7.Location = New Point(6, 420)
        Label7.Name = "Label7"
        Label7.Size = New Size(61, 14)
        Label7.TabIndex = 189
        Label7.Text = "Noted By::"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Label9.Font = New Font("Arial", 8.25F, FontStyle.Bold)
        Label9.ForeColor = Color.White
        Label9.Location = New Point(8, 378)
        Label9.Name = "Label9"
        Label9.Size = New Size(80, 14)
        Label9.TabIndex = 188
        Label9.Text = "Prepared By::"
        ' 
        ' RichTextBox2
        ' 
        RichTextBox2.Location = New Point(8, 481)
        RichTextBox2.Name = "RichTextBox2"
        RichTextBox2.Size = New Size(197, 23)
        RichTextBox2.TabIndex = 5
        RichTextBox2.Text = ""
        ' 
        ' RichTextBox3
        ' 
        RichTextBox3.Location = New Point(8, 437)
        RichTextBox3.Name = "RichTextBox3"
        RichTextBox3.Size = New Size(197, 23)
        RichTextBox3.TabIndex = 4
        RichTextBox3.Text = ""
        ' 
        ' txt_FrequencyDate
        ' 
        txt_FrequencyDate.Location = New Point(6, 49)
        txt_FrequencyDate.Name = "txt_FrequencyDate"
        txt_FrequencyDate.Size = New Size(199, 93)
        txt_FrequencyDate.TabIndex = 0
        txt_FrequencyDate.Text = ""
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Label10.Font = New Font("Arial", 8.25F, FontStyle.Bold)
        Label10.ForeColor = Color.White
        Label10.Location = New Point(8, 260)
        Label10.Name = "Label10"
        Label10.Size = New Size(65, 14)
        Label10.TabIndex = 184
        Label10.Text = "Recipients"
        ' 
        ' txt_Recipients
        ' 
        txt_Recipients.Location = New Point(8, 277)
        txt_Recipients.Name = "txt_Recipients"
        txt_Recipients.Size = New Size(199, 93)
        txt_Recipients.TabIndex = 2
        txt_Recipients.Text = ""
        ' 
        ' Label26
        ' 
        Label26.AutoSize = True
        Label26.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Label26.Font = New Font("Arial", 8.25F, FontStyle.Bold)
        Label26.ForeColor = Color.White
        Label26.Location = New Point(6, 146)
        Label26.Name = "Label26"
        Label26.Size = New Size(58, 14)
        Label26.TabIndex = 182
        Label26.Text = "Activities"
        ' 
        ' txt_Activities
        ' 
        txt_Activities.Location = New Point(6, 163)
        txt_Activities.Name = "txt_Activities"
        txt_Activities.Size = New Size(199, 93)
        txt_Activities.TabIndex = 1
        txt_Activities.Text = ""
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Label11.Font = New Font("Arial", 8.25F, FontStyle.Bold)
        Label11.ForeColor = Color.White
        Label11.Location = New Point(9, 15)
        Label11.Name = "Label11"
        Label11.Size = New Size(17, 14)
        Label11.TabIndex = 179
        Label11.Text = "ID"
        ' 
        ' Label21
        ' 
        Label21.AutoSize = True
        Label21.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Label21.Font = New Font("Arial", 8.25F, FontStyle.Bold)
        Label21.ForeColor = Color.White
        Label21.Location = New Point(6, 32)
        Label21.Name = "Label21"
        Label21.Size = New Size(92, 14)
        Label21.TabIndex = 178
        Label21.Text = "Frequency Date"
        ' 
        ' btn_UpdateAccomplishment
        ' 
        btn_UpdateAccomplishment.BackColor = Color.Transparent
        btn_UpdateAccomplishment.Font = New Font("Microsoft Sans Serif", 8.25F)
        btn_UpdateAccomplishment.ForeColor = Color.Black
        btn_UpdateAccomplishment.Location = New Point(293, 471)
        btn_UpdateAccomplishment.Name = "btn_UpdateAccomplishment"
        btn_UpdateAccomplishment.Size = New Size(75, 33)
        btn_UpdateAccomplishment.TabIndex = 7
        btn_UpdateAccomplishment.Text = "Update"
        btn_UpdateAccomplishment.UseVisualStyleBackColor = False
        ' 
        ' btn_SaveAccomplishment
        ' 
        btn_SaveAccomplishment.BackColor = Color.Transparent
        btn_SaveAccomplishment.Font = New Font("Microsoft Sans Serif", 8.25F)
        btn_SaveAccomplishment.ForeColor = Color.Black
        btn_SaveAccomplishment.Location = New Point(212, 471)
        btn_SaveAccomplishment.Name = "btn_SaveAccomplishment"
        btn_SaveAccomplishment.Size = New Size(75, 33)
        btn_SaveAccomplishment.TabIndex = 6
        btn_SaveAccomplishment.Text = "Save"
        btn_SaveAccomplishment.UseVisualStyleBackColor = False
        ' 
        ' txt_AccomplishmentID
        ' 
        txt_AccomplishmentID.Location = New Point(32, 6)
        txt_AccomplishmentID.Name = "txt_AccomplishmentID"
        txt_AccomplishmentID.Size = New Size(83, 25)
        txt_AccomplishmentID.TabIndex = 175
        ' 
        ' TabPage3
        ' 
        TabPage3.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        TabPage3.Controls.Add(Label17)
        TabPage3.Controls.Add(Label12)
        TabPage3.Controls.Add(Label13)
        TabPage3.Controls.Add(Label14)
        TabPage3.Controls.Add(RichTextBox4)
        TabPage3.Controls.Add(RichTextBox5)
        TabPage3.Controls.Add(RichTextBox6)
        TabPage3.Controls.Add(Delete)
        TabPage3.Controls.Add(Update)
        TabPage3.Controls.Add(Save)
        TabPage3.Controls.Add(txt_Challenges)
        TabPage3.Controls.Add(Label15)
        TabPage3.Controls.Add(txt_Recommendation)
        TabPage3.Controls.Add(Label16)
        TabPage3.Controls.Add(TextBox1)
        TabPage3.Controls.Add(dgvRecCha)
        TabPage3.Location = New Point(4, 35)
        TabPage3.Name = "TabPage3"
        TabPage3.Padding = New Padding(3)
        TabPage3.Size = New Size(716, 533)
        TabPage3.TabIndex = 2
        TabPage3.Text = "Recommendation/Challenges,"
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.BackColor = Color.Transparent
        Label17.Font = New Font("Arial", 8.25F, FontStyle.Bold)
        Label17.ForeColor = Color.White
        Label17.Location = New Point(13, 11)
        Label17.Name = "Label17"
        Label17.Size = New Size(17, 14)
        Label17.TabIndex = 210
        Label17.Text = "ID"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.BackColor = Color.Transparent
        Label12.Font = New Font("Arial", 8.25F, FontStyle.Bold)
        Label12.ForeColor = Color.White
        Label12.Location = New Point(15, 474)
        Label12.Name = "Label12"
        Label12.Size = New Size(83, 14)
        Label12.TabIndex = 209
        Label12.Text = "Approved By::"
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.BackColor = Color.Transparent
        Label13.Font = New Font("Arial", 8.25F, FontStyle.Bold)
        Label13.ForeColor = Color.White
        Label13.Location = New Point(15, 426)
        Label13.Name = "Label13"
        Label13.Size = New Size(61, 14)
        Label13.TabIndex = 208
        Label13.Text = "Noted By::"
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.BackColor = Color.Transparent
        Label14.Font = New Font("Arial", 8.25F, FontStyle.Bold)
        Label14.ForeColor = Color.White
        Label14.Location = New Point(15, 377)
        Label14.Name = "Label14"
        Label14.Size = New Size(80, 14)
        Label14.TabIndex = 207
        Label14.Text = "Prepared By::"
        ' 
        ' RichTextBox4
        ' 
        RichTextBox4.ForeColor = Color.Black
        RichTextBox4.Location = New Point(15, 491)
        RichTextBox4.Name = "RichTextBox4"
        RichTextBox4.Size = New Size(197, 23)
        RichTextBox4.TabIndex = 4
        RichTextBox4.Text = ""
        ' 
        ' RichTextBox5
        ' 
        RichTextBox5.ForeColor = Color.Black
        RichTextBox5.Location = New Point(15, 442)
        RichTextBox5.Name = "RichTextBox5"
        RichTextBox5.Size = New Size(197, 23)
        RichTextBox5.TabIndex = 3
        RichTextBox5.Text = ""
        ' 
        ' RichTextBox6
        ' 
        RichTextBox6.ForeColor = Color.Black
        RichTextBox6.Location = New Point(15, 394)
        RichTextBox6.Name = "RichTextBox6"
        RichTextBox6.Size = New Size(197, 23)
        RichTextBox6.TabIndex = 2
        RichTextBox6.Text = ""
        ' 
        ' Delete
        ' 
        Delete.BackColor = Color.Transparent
        Delete.Font = New Font("Microsoft Sans Serif", 8.25F)
        Delete.ForeColor = Color.Black
        Delete.Location = New Point(399, 481)
        Delete.Name = "Delete"
        Delete.Size = New Size(77, 33)
        Delete.TabIndex = 7
        Delete.Text = "Delete"
        Delete.UseVisualStyleBackColor = False
        ' 
        ' Update
        ' 
        Update.BackColor = Color.Transparent
        Update.Font = New Font("Microsoft Sans Serif", 8.25F)
        Update.ForeColor = Color.Black
        Update.Location = New Point(317, 481)
        Update.Name = "Update"
        Update.Size = New Size(76, 33)
        Update.TabIndex = 6
        Update.Text = "Update"
        Update.UseVisualStyleBackColor = False
        ' 
        ' Save
        ' 
        Save.BackColor = Color.Transparent
        Save.Font = New Font("Microsoft Sans Serif", 8.25F)
        Save.ForeColor = Color.Black
        Save.Location = New Point(234, 480)
        Save.Name = "Save"
        Save.Size = New Size(77, 34)
        Save.TabIndex = 5
        Save.Text = "Save"
        Save.UseVisualStyleBackColor = False
        ' 
        ' txt_Challenges
        ' 
        txt_Challenges.Location = New Point(13, 239)
        txt_Challenges.Name = "txt_Challenges"
        txt_Challenges.Size = New Size(199, 134)
        txt_Challenges.TabIndex = 1
        txt_Challenges.Text = ""
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.BackColor = Color.Transparent
        Label15.Font = New Font("Arial", 8.25F, FontStyle.Bold)
        Label15.ForeColor = Color.White
        Label15.Location = New Point(10, 208)
        Label15.Name = "Label15"
        Label15.Size = New Size(179, 28)
        Label15.TabIndex = 198
        Label15.Text = "Challenges related to Health of " & vbCrLf & "Faculty, Staff and Students"
        ' 
        ' txt_Recommendation
        ' 
        txt_Recommendation.Location = New Point(10, 63)
        txt_Recommendation.Name = "txt_Recommendation"
        txt_Recommendation.Size = New Size(199, 140)
        txt_Recommendation.TabIndex = 0
        txt_Recommendation.Text = ""
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.BackColor = Color.Transparent
        Label16.Font = New Font("Arial", 8.25F, FontStyle.Bold)
        Label16.ForeColor = Color.White
        Label16.Location = New Point(10, 34)
        Label16.Name = "Label16"
        Label16.Size = New Size(157, 28)
        Label16.TabIndex = 196
        Label16.Text = "Recommendations for this " & vbCrLf & "School Year "
        ' 
        ' TextBox1
        ' 
        TextBox1.Font = New Font("Microsoft Sans Serif", 8.25F)
        TextBox1.ForeColor = Color.Black
        TextBox1.Location = New Point(34, 5)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(78, 20)
        TextBox1.TabIndex = 203
        ' 
        ' dgvRecCha
        ' 
        dgvRecCha.AllowUserToAddRows = False
        dgvRecCha.AllowUserToDeleteRows = False
        dgvRecCha.BackgroundColor = Color.White
        dgvRecCha.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvRecCha.Location = New Point(218, 6)
        dgvRecCha.Name = "dgvRecCha"
        dgvRecCha.ReadOnly = True
        dgvRecCha.RowHeadersVisible = False
        dgvRecCha.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvRecCha.Size = New Size(492, 459)
        dgvRecCha.TabIndex = 195
        ' 
        ' AddSchool
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(720, 618)
        Controls.Add(TabControl1)
        Controls.Add(Panel1)
        Name = "AddSchool"
        StartPosition = FormStartPosition.CenterScreen
        Text = "AddSchool"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        TabControl1.ResumeLayout(False)
        TabPage1.ResumeLayout(False)
        TabPage1.PerformLayout()
        CType(dgvServices, ComponentModel.ISupportInitialize).EndInit()
        TabPage2.ResumeLayout(False)
        TabPage2.PerformLayout()
        CType(dvgAccomplishment, ComponentModel.ISupportInitialize).EndInit()
        TabPage3.ResumeLayout(False)
        TabPage3.PerformLayout()
        CType(dgvRecCha, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents SaveServices As Button
    Friend WithEvents DeleteServices As Button
    Friend WithEvents UpdateServices As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txt_Approvedby As RichTextBox
    Friend WithEvents txt_ServiceID As TextBox
    Friend WithEvents txt_Notedby As RichTextBox
    Friend WithEvents txt_Preparedby As RichTextBox
    Friend WithEvents txt_Frequency As RichTextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label23 As Label
    Friend WithEvents txt_Description As RichTextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents txt_SchoolClinicServices As RichTextBox
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents btn_Delete As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents RichTextBox2 As RichTextBox
    Friend WithEvents RichTextBox3 As RichTextBox
    Friend WithEvents txt_FrequencyDate As RichTextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents txt_Recipients As RichTextBox
    Friend WithEvents Label26 As Label
    Friend WithEvents txt_Activities As RichTextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents Label21 As Label
    Friend WithEvents btn_UpdateAccomplishment As Button
    Friend WithEvents btn_SaveAccomplishment As Button
    Friend WithEvents txt_AccomplishmentID As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents RichTextBox4 As RichTextBox
    Friend WithEvents RichTextBox5 As RichTextBox
    Friend WithEvents RichTextBox6 As RichTextBox
    Friend WithEvents Delete As Button
    Friend WithEvents Update As Button
    Friend WithEvents Save As Button
    Friend WithEvents txt_Challenges As RichTextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents txt_Recommendation As RichTextBox
    Friend WithEvents Label16 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents dgvRecCha As DataGridView
    Friend WithEvents Label17 As Label
    Friend WithEvents dvgAccomplishment As DataGridView
    Friend WithEvents dgvServices As DataGridView
    Friend WithEvents Label18 As Label
End Class
