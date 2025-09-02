<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Students
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Students))
        Panel1 = New Panel()
        cboStudentsProfile = New GroupBox()
        DateDOB = New TextBox()
        Label25 = New Label()
        status_Graduated = New CheckBox()
        Label8 = New Label()
        txtStudentID = New TextBox()
        combo_CivilStatus = New ComboBox()
        combo_Religion = New ComboBox()
        TCsHistory = New TabControl()
        TabPage1 = New TabPage()
        BtnAdd = New Button()
        Label26 = New Label()
        btn_UpdateStudent = New Button()
        btn_DeleteStudent = New Button()
        DataGridView1 = New DataGridView()
        txtGAddress = New TextBox()
        btn_SaveStudent = New Button()
        Label16 = New Label()
        Label17 = New Label()
        txtGConNum = New TextBox()
        txtGOccupation = New TextBox()
        Label18 = New Label()
        txtGuardianName = New TextBox()
        Label19 = New Label()
        txtMConNum = New TextBox()
        Label20 = New Label()
        Label21 = New Label()
        Label22 = New Label()
        txtPAddress = New TextBox()
        txtMOccupation = New TextBox()
        Label47 = New Label()
        txtMothersName = New TextBox()
        Label48 = New Label()
        Label49 = New Label()
        txtFConNum = New TextBox()
        txtFOccupation = New TextBox()
        Label50 = New Label()
        txtFathersName = New TextBox()
        Label51 = New Label()
        Label52 = New Label()
        btn_ClearStudent = New Button()
        TabPage2 = New TabPage()
        txtadNote = New RichTextBox()
        txthisOfSur = New RichTextBox()
        txthisOfDis = New RichTextBox()
        Label1 = New Label()
        Label15 = New Label()
        Label23 = New Label()
        Label24 = New Label()
        txtakallergy = New RichTextBox()
        Label14 = New Label()
        txtNationality = New TextBox()
        Label13 = New Label()
        txtPOB = New TextBox()
        Label12 = New Label()
        txtage = New TextBox()
        Label11 = New Label()
        Label10 = New Label()
        Label9 = New Label()
        rdoFemale = New RadioButton()
        gender = New Label()
        rdoMale = New RadioButton()
        txtContact = New TextBox()
        Label7 = New Label()
        txthomeAddress = New TextBox()
        Label6 = New Label()
        txtlName = New TextBox()
        Label5 = New Label()
        txtmName = New TextBox()
        Label4 = New Label()
        txtfName = New TextBox()
        Label3 = New Label()
        txtsPID = New TextBox()
        Label2 = New Label()
        Panel1.SuspendLayout()
        cboStudentsProfile.SuspendLayout()
        TCsHistory.SuspendLayout()
        TabPage1.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        TabPage2.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.White
        Panel1.Controls.Add(cboStudentsProfile)
        Panel1.Location = New Point(6, 3)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(769, 557)
        Panel1.TabIndex = 0
        ' 
        ' cboStudentsProfile
        ' 
        cboStudentsProfile.BackColor = Color.White
        cboStudentsProfile.Controls.Add(DateDOB)
        cboStudentsProfile.Controls.Add(Label25)
        cboStudentsProfile.Controls.Add(status_Graduated)
        cboStudentsProfile.Controls.Add(Label8)
        cboStudentsProfile.Controls.Add(txtStudentID)
        cboStudentsProfile.Controls.Add(combo_CivilStatus)
        cboStudentsProfile.Controls.Add(combo_Religion)
        cboStudentsProfile.Controls.Add(TCsHistory)
        cboStudentsProfile.Controls.Add(Label14)
        cboStudentsProfile.Controls.Add(txtNationality)
        cboStudentsProfile.Controls.Add(Label13)
        cboStudentsProfile.Controls.Add(txtPOB)
        cboStudentsProfile.Controls.Add(Label12)
        cboStudentsProfile.Controls.Add(txtage)
        cboStudentsProfile.Controls.Add(Label11)
        cboStudentsProfile.Controls.Add(Label10)
        cboStudentsProfile.Controls.Add(Label9)
        cboStudentsProfile.Controls.Add(rdoFemale)
        cboStudentsProfile.Controls.Add(gender)
        cboStudentsProfile.Controls.Add(rdoMale)
        cboStudentsProfile.Controls.Add(txtContact)
        cboStudentsProfile.Controls.Add(Label7)
        cboStudentsProfile.Controls.Add(txthomeAddress)
        cboStudentsProfile.Controls.Add(Label6)
        cboStudentsProfile.Controls.Add(txtlName)
        cboStudentsProfile.Controls.Add(Label5)
        cboStudentsProfile.Controls.Add(txtmName)
        cboStudentsProfile.Controls.Add(Label4)
        cboStudentsProfile.Controls.Add(txtfName)
        cboStudentsProfile.Controls.Add(Label3)
        cboStudentsProfile.Controls.Add(txtsPID)
        cboStudentsProfile.Controls.Add(Label2)
        cboStudentsProfile.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        cboStudentsProfile.Location = New Point(2, 2)
        cboStudentsProfile.Margin = New Padding(2)
        cboStudentsProfile.Name = "cboStudentsProfile"
        cboStudentsProfile.Padding = New Padding(2)
        cboStudentsProfile.Size = New Size(768, 537)
        cboStudentsProfile.TabIndex = 30
        cboStudentsProfile.TabStop = False
        cboStudentsProfile.Text = "Patient Student"
        ' 
        ' DateDOB
        ' 
        DateDOB.Font = New Font("Microsoft Sans Serif", 9.75F)
        DateDOB.Location = New Point(373, 129)
        DateDOB.Margin = New Padding(2)
        DateDOB.Name = "DateDOB"
        DateDOB.Size = New Size(146, 22)
        DateDOB.TabIndex = 11
        DateDOB.Text = "yyyy-MM-dd"
        ' 
        ' Label25
        ' 
        Label25.AutoSize = True
        Label25.Font = New Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label25.Location = New Point(653, 8)
        Label25.Name = "Label25"
        Label25.Size = New Size(77, 16)
        Label25.TabIndex = 74
        Label25.Text = "Graduated::"
        ' 
        ' status_Graduated
        ' 
        status_Graduated.AutoSize = True
        status_Graduated.Font = New Font("Microsoft Sans Serif", 10.2F)
        status_Graduated.Location = New Point(730, 10)
        status_Graduated.Margin = New Padding(3, 2, 3, 2)
        status_Graduated.Name = "status_Graduated"
        status_Graduated.Size = New Size(15, 14)
        status_Graduated.TabIndex = 73
        status_Graduated.UseVisualStyleBackColor = True
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label8.Location = New Point(575, 39)
        Label8.Margin = New Padding(2, 0, 2, 0)
        Label8.Name = "Label8"
        Label8.Size = New Size(40, 16)
        Label8.TabIndex = 36
        Label8.Text = "LRN::"
        ' 
        ' txtStudentID
        ' 
        txtStudentID.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtStudentID.Location = New Point(620, 36)
        txtStudentID.Margin = New Padding(2)
        txtStudentID.Name = "txtStudentID"
        txtStudentID.Size = New Size(134, 22)
        txtStudentID.TabIndex = 2
        ' 
        ' combo_CivilStatus
        ' 
        combo_CivilStatus.Font = New Font("Microsoft Sans Serif", 9.75F)
        combo_CivilStatus.FormattingEnabled = True
        combo_CivilStatus.Items.AddRange(New Object() {"Single", "Married"})
        combo_CivilStatus.Location = New Point(106, 128)
        combo_CivilStatus.Margin = New Padding(2)
        combo_CivilStatus.Name = "combo_CivilStatus"
        combo_CivilStatus.Size = New Size(156, 24)
        combo_CivilStatus.TabIndex = 10
        ' 
        ' combo_Religion
        ' 
        combo_Religion.Font = New Font("Microsoft Sans Serif", 9.75F)
        combo_Religion.FormattingEnabled = True
        combo_Religion.Items.AddRange(New Object() {"Roman Catholic", "INC", "IFI", "Born Again", "Seventh Day Adventist", "Islam"})
        combo_Religion.Location = New Point(373, 158)
        combo_Religion.Margin = New Padding(2)
        combo_Religion.Name = "combo_Religion"
        combo_Religion.Size = New Size(146, 24)
        combo_Religion.TabIndex = 14
        ' 
        ' TCsHistory
        ' 
        TCsHistory.Appearance = TabAppearance.FlatButtons
        TCsHistory.Controls.Add(TabPage1)
        TCsHistory.Controls.Add(TabPage2)
        TCsHistory.Location = New Point(3, 200)
        TCsHistory.Margin = New Padding(2)
        TCsHistory.Name = "TCsHistory"
        TCsHistory.Padding = New Point(10, 6)
        TCsHistory.SelectedIndex = 0
        TCsHistory.Size = New Size(1164, 311)
        TCsHistory.TabIndex = 29
        ' 
        ' TabPage1
        ' 
        TabPage1.BackColor = Color.White
        TabPage1.Controls.Add(BtnAdd)
        TabPage1.Controls.Add(Label26)
        TabPage1.Controls.Add(btn_UpdateStudent)
        TabPage1.Controls.Add(btn_DeleteStudent)
        TabPage1.Controls.Add(DataGridView1)
        TabPage1.Controls.Add(txtGAddress)
        TabPage1.Controls.Add(btn_SaveStudent)
        TabPage1.Controls.Add(Label16)
        TabPage1.Controls.Add(Label17)
        TabPage1.Controls.Add(txtGConNum)
        TabPage1.Controls.Add(txtGOccupation)
        TabPage1.Controls.Add(Label18)
        TabPage1.Controls.Add(txtGuardianName)
        TabPage1.Controls.Add(Label19)
        TabPage1.Controls.Add(txtMConNum)
        TabPage1.Controls.Add(Label20)
        TabPage1.Controls.Add(Label21)
        TabPage1.Controls.Add(Label22)
        TabPage1.Controls.Add(txtPAddress)
        TabPage1.Controls.Add(txtMOccupation)
        TabPage1.Controls.Add(Label47)
        TabPage1.Controls.Add(txtMothersName)
        TabPage1.Controls.Add(Label48)
        TabPage1.Controls.Add(Label49)
        TabPage1.Controls.Add(txtFConNum)
        TabPage1.Controls.Add(txtFOccupation)
        TabPage1.Controls.Add(Label50)
        TabPage1.Controls.Add(txtFathersName)
        TabPage1.Controls.Add(Label51)
        TabPage1.Controls.Add(Label52)
        TabPage1.Controls.Add(btn_ClearStudent)
        TabPage1.Location = New Point(4, 39)
        TabPage1.Margin = New Padding(2)
        TabPage1.Name = "TabPage1"
        TabPage1.Padding = New Padding(2)
        TabPage1.Size = New Size(1156, 268)
        TabPage1.TabIndex = 2
        TabPage1.Text = "Other Information"
        ' 
        ' BtnAdd
        ' 
        BtnAdd.BackColor = Color.White
        BtnAdd.BackgroundImageLayout = ImageLayout.Zoom
        BtnAdd.FlatStyle = FlatStyle.Flat
        BtnAdd.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        BtnAdd.Location = New Point(5, 231)
        BtnAdd.Margin = New Padding(3, 2, 3, 2)
        BtnAdd.Name = "BtnAdd"
        BtnAdd.Size = New Size(101, 31)
        BtnAdd.TabIndex = 71
        BtnAdd.Text = "Add"
        BtnAdd.UseVisualStyleBackColor = False
        ' 
        ' Label26
        ' 
        Label26.AutoSize = True
        Label26.Font = New Font("Microsoft Sans Serif", 2.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label26.Location = New Point(-13, 222)
        Label26.Margin = New Padding(2, 0, 2, 0)
        Label26.Name = "Label26"
        Label26.Size = New Size(836, 4)
        Label26.TabIndex = 17
        Label26.Text = resources.GetString("Label26.Text")
        ' 
        ' btn_UpdateStudent
        ' 
        btn_UpdateStudent.FlatStyle = FlatStyle.Flat
        btn_UpdateStudent.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        btn_UpdateStudent.Location = New Point(300, 231)
        btn_UpdateStudent.Margin = New Padding(3, 2, 3, 2)
        btn_UpdateStudent.Name = "btn_UpdateStudent"
        btn_UpdateStudent.Size = New Size(111, 31)
        btn_UpdateStudent.TabIndex = 19
        btn_UpdateStudent.Text = "Update"
        btn_UpdateStudent.UseVisualStyleBackColor = True
        ' 
        ' btn_DeleteStudent
        ' 
        btn_DeleteStudent.FlatStyle = FlatStyle.Flat
        btn_DeleteStudent.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        btn_DeleteStudent.Location = New Point(415, 231)
        btn_DeleteStudent.Margin = New Padding(3, 2, 3, 2)
        btn_DeleteStudent.Name = "btn_DeleteStudent"
        btn_DeleteStudent.Size = New Size(111, 31)
        btn_DeleteStudent.TabIndex = 20
        btn_DeleteStudent.Text = "Delete"
        btn_DeleteStudent.UseVisualStyleBackColor = True
        ' 
        ' DataGridView1
        ' 
        DataGridView1.AllowUserToAddRows = False
        DataGridView1.AllowUserToDeleteRows = False
        DataGridView1.BackgroundColor = Color.White
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(-265, -189)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.ReadOnly = True
        DataGridView1.RowHeadersVisible = False
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DataGridView1.Size = New Size(256, 403)
        DataGridView1.TabIndex = 37
        ' 
        ' txtGAddress
        ' 
        txtGAddress.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtGAddress.Location = New Point(76, 191)
        txtGAddress.Margin = New Padding(2)
        txtGAddress.Name = "txtGAddress"
        txtGAddress.Size = New Size(150, 22)
        txtGAddress.TabIndex = 11
        ' 
        ' btn_SaveStudent
        ' 
        btn_SaveStudent.FlatStyle = FlatStyle.Flat
        btn_SaveStudent.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        btn_SaveStudent.Location = New Point(183, 231)
        btn_SaveStudent.Margin = New Padding(3, 2, 3, 2)
        btn_SaveStudent.Name = "btn_SaveStudent"
        btn_SaveStudent.Size = New Size(111, 31)
        btn_SaveStudent.TabIndex = 18
        btn_SaveStudent.Text = "Save"
        btn_SaveStudent.UseVisualStyleBackColor = True
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label16.Location = New Point(14, 194)
        Label16.Margin = New Padding(2, 0, 2, 0)
        Label16.Name = "Label16"
        Label16.Size = New Size(64, 16)
        Label16.TabIndex = 15
        Label16.Text = "Address::"
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label17.Location = New Point(505, 157)
        Label17.Margin = New Padding(2, 0, 2, 0)
        Label17.Name = "Label17"
        Label17.Size = New Size(109, 16)
        Label17.TabIndex = 9
        Label17.Text = "Contact Number::"
        ' 
        ' txtGConNum
        ' 
        txtGConNum.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtGConNum.Location = New Point(619, 148)
        txtGConNum.Margin = New Padding(2)
        txtGConNum.Name = "txtGConNum"
        txtGConNum.Size = New Size(128, 22)
        txtGConNum.TabIndex = 10
        ' 
        ' txtGOccupation
        ' 
        txtGOccupation.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtGOccupation.Location = New Point(316, 151)
        txtGOccupation.Margin = New Padding(2)
        txtGOccupation.Name = "txtGOccupation"
        txtGOccupation.Size = New Size(183, 22)
        txtGOccupation.TabIndex = 8
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label18.Location = New Point(235, 158)
        Label18.Margin = New Padding(2, 0, 2, 0)
        Label18.Name = "Label18"
        Label18.Size = New Size(81, 16)
        Label18.TabIndex = 70
        Label18.Text = "Occupation::"
        ' 
        ' txtGuardianName
        ' 
        txtGuardianName.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtGuardianName.Location = New Point(76, 153)
        txtGuardianName.Margin = New Padding(2)
        txtGuardianName.Name = "txtGuardianName"
        txtGuardianName.Size = New Size(150, 22)
        txtGuardianName.TabIndex = 7
        ' 
        ' Label19
        ' 
        Label19.AutoSize = True
        Label19.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label19.Location = New Point(5, 162)
        Label19.Margin = New Padding(2, 0, 2, 0)
        Label19.Name = "Label19"
        Label19.Size = New Size(68, 16)
        Label19.TabIndex = 68
        Label19.Text = "Guardian::"
        ' 
        ' txtMConNum
        ' 
        txtMConNum.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtMConNum.Location = New Point(619, 77)
        txtMConNum.Margin = New Padding(2)
        txtMConNum.Name = "txtMConNum"
        txtMConNum.Size = New Size(128, 22)
        txtMConNum.TabIndex = 5
        ' 
        ' Label20
        ' 
        Label20.AutoSize = True
        Label20.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label20.Location = New Point(505, 84)
        Label20.Margin = New Padding(2, 0, 2, 0)
        Label20.Name = "Label20"
        Label20.Size = New Size(109, 16)
        Label20.TabIndex = 8
        Label20.Text = "Contact Number::"
        ' 
        ' Label21
        ' 
        Label21.AutoSize = True
        Label21.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label21.Location = New Point(235, 79)
        Label21.Margin = New Padding(2, 0, 2, 0)
        Label21.Name = "Label21"
        Label21.Size = New Size(81, 16)
        Label21.TabIndex = 4
        Label21.Text = "Occupation::"
        ' 
        ' Label22
        ' 
        Label22.AutoSize = True
        Label22.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label22.Location = New Point(235, 51)
        Label22.Margin = New Padding(2, 0, 2, 0)
        Label22.Name = "Label22"
        Label22.Size = New Size(81, 16)
        Label22.TabIndex = 3
        Label22.Text = "Occupation::"
        ' 
        ' txtPAddress
        ' 
        txtPAddress.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtPAddress.Location = New Point(76, 112)
        txtPAddress.Margin = New Padding(2)
        txtPAddress.Name = "txtPAddress"
        txtPAddress.Size = New Size(150, 22)
        txtPAddress.TabIndex = 6
        ' 
        ' txtMOccupation
        ' 
        txtMOccupation.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtMOccupation.Location = New Point(316, 76)
        txtMOccupation.Margin = New Padding(2)
        txtMOccupation.Name = "txtMOccupation"
        txtMOccupation.Size = New Size(183, 22)
        txtMOccupation.TabIndex = 4
        ' 
        ' Label47
        ' 
        Label47.AutoSize = True
        Label47.Font = New Font("Microsoft Sans Serif", 8.25F)
        Label47.Location = New Point(717, 182)
        Label47.Margin = New Padding(2, 0, 2, 0)
        Label47.Name = "Label47"
        Label47.Size = New Size(0, 13)
        Label47.TabIndex = 62
        ' 
        ' txtMothersName
        ' 
        txtMothersName.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtMothersName.Location = New Point(76, 78)
        txtMothersName.Margin = New Padding(2)
        txtMothersName.Name = "txtMothersName"
        txtMothersName.Size = New Size(150, 22)
        txtMothersName.TabIndex = 3
        ' 
        ' Label48
        ' 
        Label48.AutoSize = True
        Label48.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label48.Location = New Point(21, 85)
        Label48.Margin = New Padding(2, 0, 2, 0)
        Label48.Name = "Label48"
        Label48.Size = New Size(54, 16)
        Label48.TabIndex = 60
        Label48.Text = "Mother::"
        ' 
        ' Label49
        ' 
        Label49.AutoSize = True
        Label49.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label49.Location = New Point(505, 56)
        Label49.Margin = New Padding(2, 0, 2, 0)
        Label49.Name = "Label49"
        Label49.Size = New Size(109, 16)
        Label49.TabIndex = 7
        Label49.Text = "Contact Number::"
        ' 
        ' txtFConNum
        ' 
        txtFConNum.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtFConNum.Location = New Point(619, 46)
        txtFConNum.Margin = New Padding(2)
        txtFConNum.Name = "txtFConNum"
        txtFConNum.Size = New Size(128, 22)
        txtFConNum.TabIndex = 2
        ' 
        ' txtFOccupation
        ' 
        txtFOccupation.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtFOccupation.Location = New Point(316, 45)
        txtFOccupation.Margin = New Padding(2)
        txtFOccupation.Name = "txtFOccupation"
        txtFOccupation.Size = New Size(183, 22)
        txtFOccupation.TabIndex = 1
        ' 
        ' Label50
        ' 
        Label50.AutoSize = True
        Label50.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label50.Location = New Point(14, 119)
        Label50.Margin = New Padding(2, 0, 2, 0)
        Label50.Name = "Label50"
        Label50.Size = New Size(64, 16)
        Label50.TabIndex = 56
        Label50.Text = "Address::"
        ' 
        ' txtFathersName
        ' 
        txtFathersName.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtFathersName.Location = New Point(76, 47)
        txtFathersName.Margin = New Padding(2)
        txtFathersName.Name = "txtFathersName"
        txtFathersName.Size = New Size(150, 22)
        txtFathersName.TabIndex = 0
        ' 
        ' Label51
        ' 
        Label51.AutoSize = True
        Label51.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label51.Location = New Point(23, 57)
        Label51.Margin = New Padding(2, 0, 2, 0)
        Label51.Name = "Label51"
        Label51.Size = New Size(51, 16)
        Label51.TabIndex = 55
        Label51.Text = "Father::"
        ' 
        ' Label52
        ' 
        Label52.AutoSize = True
        Label52.Font = New Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label52.Location = New Point(18, 16)
        Label52.Margin = New Padding(2, 0, 2, 0)
        Label52.Name = "Label52"
        Label52.Size = New Size(159, 17)
        Label52.TabIndex = 52
        Label52.Text = "Incase of Emergency"
        ' 
        ' btn_ClearStudent
        ' 
        btn_ClearStudent.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btn_ClearStudent.Location = New Point(34, 231)
        btn_ClearStudent.Margin = New Padding(3, 2, 3, 2)
        btn_ClearStudent.Name = "btn_ClearStudent"
        btn_ClearStudent.Size = New Size(72, 31)
        btn_ClearStudent.TabIndex = 33
        btn_ClearStudent.Text = "Clear"
        btn_ClearStudent.UseVisualStyleBackColor = True
        ' 
        ' TabPage2
        ' 
        TabPage2.Controls.Add(txtadNote)
        TabPage2.Controls.Add(txthisOfSur)
        TabPage2.Controls.Add(txthisOfDis)
        TabPage2.Controls.Add(Label1)
        TabPage2.Controls.Add(Label15)
        TabPage2.Controls.Add(Label23)
        TabPage2.Controls.Add(Label24)
        TabPage2.Controls.Add(txtakallergy)
        TabPage2.Location = New Point(4, 39)
        TabPage2.Margin = New Padding(2)
        TabPage2.Name = "TabPage2"
        TabPage2.Padding = New Padding(2)
        TabPage2.Size = New Size(1156, 268)
        TabPage2.TabIndex = 3
        TabPage2.Text = "Health History"
        TabPage2.UseVisualStyleBackColor = True
        ' 
        ' txtadNote
        ' 
        txtadNote.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtadNote.Location = New Point(491, 132)
        txtadNote.Margin = New Padding(2)
        txtadNote.Name = "txtadNote"
        txtadNote.Size = New Size(203, 89)
        txtadNote.TabIndex = 3
        txtadNote.Text = ""
        ' 
        ' txthisOfSur
        ' 
        txthisOfSur.Font = New Font("Microsoft Sans Serif", 9.75F)
        txthisOfSur.Location = New Point(491, 19)
        txthisOfSur.Margin = New Padding(2)
        txthisOfSur.Name = "txthisOfSur"
        txthisOfSur.Size = New Size(203, 89)
        txthisOfSur.TabIndex = 1
        txthisOfSur.Text = ""
        ' 
        ' txthisOfDis
        ' 
        txthisOfDis.Font = New Font("Microsoft Sans Serif", 9.75F)
        txthisOfDis.Location = New Point(142, 132)
        txthisOfDis.Margin = New Padding(2)
        txthisOfDis.Name = "txthisOfDis"
        txthisOfDis.Size = New Size(203, 89)
        txthisOfDis.TabIndex = 2
        txthisOfDis.Text = ""
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label1.Location = New Point(375, 205)
        Label1.Margin = New Padding(2, 0, 2, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(112, 16)
        Label1.TabIndex = 53
        Label1.Text = "Additional Notes::"
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label15.Location = New Point(360, 88)
        Label15.Margin = New Padding(2, 0, 2, 0)
        Label15.Name = "Label15"
        Label15.Size = New Size(130, 16)
        Label15.TabIndex = 52
        Label15.Text = "History of Surgeries::"
        ' 
        ' Label23
        ' 
        Label23.AutoSize = True
        Label23.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label23.Location = New Point(11, 205)
        Label23.Margin = New Padding(2, 0, 2, 0)
        Label23.Name = "Label23"
        Label23.Size = New Size(130, 16)
        Label23.TabIndex = 51
        Label23.Text = "History of Diseases::"
        ' 
        ' Label24
        ' 
        Label24.AutoSize = True
        Label24.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label24.Location = New Point(4, 92)
        Label24.Margin = New Padding(2, 0, 2, 0)
        Label24.Name = "Label24"
        Label24.Size = New Size(134, 16)
        Label24.TabIndex = 50
        Label24.Text = "Any Known Allergies::"
        ' 
        ' txtakallergy
        ' 
        txtakallergy.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtakallergy.Location = New Point(142, 19)
        txtakallergy.Margin = New Padding(2)
        txtakallergy.Name = "txtakallergy"
        txtakallergy.Size = New Size(203, 89)
        txtakallergy.TabIndex = 0
        txtakallergy.Text = ""
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label14.Location = New Point(308, 166)
        Label14.Margin = New Padding(2, 0, 2, 0)
        Label14.Name = "Label14"
        Label14.Size = New Size(63, 16)
        Label14.TabIndex = 22
        Label14.Text = "Religion::"
        ' 
        ' txtNationality
        ' 
        txtNationality.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtNationality.Location = New Point(106, 163)
        txtNationality.Margin = New Padding(2)
        txtNationality.Name = "txtNationality"
        txtNationality.Size = New Size(156, 22)
        txtNationality.TabIndex = 13
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label13.Location = New Point(27, 165)
        Label13.Margin = New Padding(2, 0, 2, 0)
        Label13.Name = "Label13"
        Label13.Size = New Size(76, 16)
        Label13.TabIndex = 20
        Label13.Text = "Nationality::"
        ' 
        ' txtPOB
        ' 
        txtPOB.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtPOB.Location = New Point(620, 162)
        txtPOB.Margin = New Padding(2)
        txtPOB.Name = "txtPOB"
        txtPOB.Size = New Size(134, 22)
        txtPOB.TabIndex = 15
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label12.Location = New Point(528, 166)
        Label12.Margin = New Padding(2, 0, 2, 0)
        Label12.Name = "Label12"
        Label12.Size = New Size(91, 16)
        Label12.TabIndex = 24
        Label12.Text = "Place of Birth::"
        ' 
        ' txtage
        ' 
        txtage.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtage.Location = New Point(620, 131)
        txtage.Margin = New Padding(2)
        txtage.Name = "txtage"
        txtage.Size = New Size(134, 22)
        txtage.TabIndex = 12
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label11.Location = New Point(581, 133)
        Label11.Margin = New Padding(2, 0, 2, 0)
        Label11.Name = "Label11"
        Label11.Size = New Size(38, 16)
        Label11.TabIndex = 18
        Label11.Text = "Age::"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label10.Location = New Point(288, 133)
        Label10.Margin = New Padding(2, 0, 2, 0)
        Label10.Name = "Label10"
        Label10.Size = New Size(85, 16)
        Label10.TabIndex = 16
        Label10.Text = "Date of Birth::"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label9.Location = New Point(25, 133)
        Label9.Margin = New Padding(2, 0, 2, 0)
        Label9.Name = "Label9"
        Label9.Size = New Size(78, 16)
        Label9.TabIndex = 14
        Label9.Text = "Civil Status::"
        ' 
        ' rdoFemale
        ' 
        rdoFemale.AutoSize = True
        rdoFemale.Font = New Font("Microsoft Sans Serif", 9.75F)
        rdoFemale.Location = New Point(677, 96)
        rdoFemale.Margin = New Padding(2)
        rdoFemale.Name = "rdoFemale"
        rdoFemale.Size = New Size(71, 20)
        rdoFemale.TabIndex = 9
        rdoFemale.TabStop = True
        rdoFemale.Text = "Female"
        rdoFemale.UseVisualStyleBackColor = True
        ' 
        ' gender
        ' 
        gender.AutoSize = True
        gender.Font = New Font("Microsoft Sans Serif", 9.75F)
        gender.Location = New Point(558, 98)
        gender.Margin = New Padding(2, 0, 2, 0)
        gender.Name = "gender"
        gender.Size = New Size(58, 16)
        gender.TabIndex = 11
        gender.Text = "Gender::"
        ' 
        ' rdoMale
        ' 
        rdoMale.AutoSize = True
        rdoMale.Font = New Font("Microsoft Sans Serif", 9.75F)
        rdoMale.Location = New Point(620, 96)
        rdoMale.Margin = New Padding(2)
        rdoMale.Name = "rdoMale"
        rdoMale.Size = New Size(55, 20)
        rdoMale.TabIndex = 8
        rdoMale.TabStop = True
        rdoMale.Text = "Male"
        rdoMale.UseVisualStyleBackColor = True
        ' 
        ' txtContact
        ' 
        txtContact.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtContact.Location = New Point(373, 93)
        txtContact.Margin = New Padding(2)
        txtContact.Name = "txtContact"
        txtContact.Size = New Size(146, 22)
        txtContact.TabIndex = 7
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label7.Location = New Point(263, 99)
        Label7.Margin = New Padding(2, 0, 2, 0)
        Label7.Name = "Label7"
        Label7.Size = New Size(109, 16)
        Label7.TabIndex = 9
        Label7.Text = "Contact Number::"
        ' 
        ' txthomeAddress
        ' 
        txthomeAddress.Font = New Font("Microsoft Sans Serif", 9.75F)
        txthomeAddress.Location = New Point(105, 99)
        txthomeAddress.Margin = New Padding(2)
        txthomeAddress.Name = "txthomeAddress"
        txthomeAddress.Size = New Size(157, 22)
        txthomeAddress.TabIndex = 6
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label6.Location = New Point(2, 102)
        Label6.Margin = New Padding(2, 0, 2, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(104, 16)
        Label6.TabIndex = 8
        Label6.Text = "Home Address::"
        ' 
        ' txtlName
        ' 
        txtlName.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtlName.Location = New Point(620, 63)
        txtlName.Margin = New Padding(2)
        txtlName.Name = "txtlName"
        txtlName.Size = New Size(134, 22)
        txtlName.TabIndex = 5
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label5.Location = New Point(539, 66)
        Label5.Margin = New Padding(2, 0, 2, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(78, 16)
        Label5.TabIndex = 6
        Label5.Text = "Last Name::"
        ' 
        ' txtmName
        ' 
        txtmName.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtmName.Location = New Point(373, 61)
        txtmName.Margin = New Padding(2)
        txtmName.Name = "txtmName"
        txtmName.Size = New Size(146, 22)
        txtmName.TabIndex = 4
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label4.Location = New Point(276, 65)
        Label4.Margin = New Padding(2, 0, 2, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(94, 16)
        Label4.TabIndex = 4
        Label4.Text = "Middle Name::"
        ' 
        ' txtfName
        ' 
        txtfName.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtfName.Location = New Point(106, 68)
        txtfName.Margin = New Padding(2)
        txtfName.Name = "txtfName"
        txtfName.Size = New Size(157, 22)
        txtfName.TabIndex = 3
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label3.Location = New Point(25, 71)
        Label3.Margin = New Padding(2, 0, 2, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(78, 16)
        Label3.TabIndex = 2
        Label3.Text = "First Name::"
        ' 
        ' txtsPID
        ' 
        txtsPID.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtsPID.Location = New Point(106, 34)
        txtsPID.Margin = New Padding(2)
        txtsPID.Name = "txtsPID"
        txtsPID.Size = New Size(157, 22)
        txtsPID.TabIndex = 1
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label2.Location = New Point(31, 38)
        Label2.Margin = New Padding(2, 0, 2, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(73, 16)
        Label2.TabIndex = 7
        Label2.Text = "Patient ID ::"
        ' 
        ' Students
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(Panel1)
        Name = "Students"
        Size = New Size(776, 544)
        Panel1.ResumeLayout(False)
        cboStudentsProfile.ResumeLayout(False)
        cboStudentsProfile.PerformLayout()
        TCsHistory.ResumeLayout(False)
        TabPage1.ResumeLayout(False)
        TabPage1.PerformLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        TabPage2.ResumeLayout(False)
        TabPage2.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents cboStudentsProfile As GroupBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txtStudentID As TextBox
    Friend WithEvents combo_CivilStatus As ComboBox
    Friend WithEvents combo_Religion As ComboBox
    Friend WithEvents TCsHistory As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents btn_UpdateStudent As Button
    Friend WithEvents btn_ClearStudent As Button
    Friend WithEvents btn_DeleteStudent As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents txtGAddress As TextBox
    Friend WithEvents btn_SaveStudent As Button
    Friend WithEvents Label16 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents txtGConNum As TextBox
    Friend WithEvents txtGOccupation As TextBox
    Friend WithEvents Label18 As Label
    Friend WithEvents txtGuardianName As TextBox
    Friend WithEvents Label19 As Label
    Friend WithEvents txtMConNum As TextBox
    Friend WithEvents Label20 As Label
    Friend WithEvents Label21 As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents txtPAddress As TextBox
    Friend WithEvents txtMOccupation As TextBox
    Friend WithEvents Label47 As Label
    Friend WithEvents txtMothersName As TextBox
    Friend WithEvents Label48 As Label
    Friend WithEvents Label49 As Label
    Friend WithEvents txtFConNum As TextBox
    Friend WithEvents txtFOccupation As TextBox
    Friend WithEvents Label50 As Label
    Friend WithEvents txtFathersName As TextBox
    Friend WithEvents Label51 As Label
    Friend WithEvents Label52 As Label
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents txtadNote As RichTextBox
    Friend WithEvents txthisOfSur As RichTextBox
    Friend WithEvents txthisOfDis As RichTextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Label23 As Label
    Friend WithEvents Label24 As Label
    Friend WithEvents txtakallergy As RichTextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents txtNationality As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents txtPOB As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents txtage As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents rdoFemale As RadioButton
    Friend WithEvents gender As Label
    Friend WithEvents rdoMale As RadioButton
    Friend WithEvents txtContact As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txthomeAddress As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtlName As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtmName As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtfName As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtsPID As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label25 As Label
    Friend WithEvents status_Graduated As CheckBox
    Friend WithEvents DateDOB As TextBox
    Friend WithEvents Label26 As Label
    Friend WithEvents BtnAdd As Button

End Class
