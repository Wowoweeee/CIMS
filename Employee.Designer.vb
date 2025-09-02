
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Employee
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Employee))
        Panel1 = New Panel()
        cboEmployeeProfile = New GroupBox()
        DateeDOB = New TextBox()
        txteposition = New TextBox()
        Label6 = New Label()
        Label15 = New Label()
        txtEmployeeID = New TextBox()
        combo_eCivilStatus = New ComboBox()
        combo_eReligion = New ComboBox()
        TCeHistory = New TabControl()
        TabPage4 = New TabPage()
        Label22 = New Label()
        btn_UpdateEmployee = New Button()
        Label52 = New Label()
        btn_SaveEmployee = New Button()
        Label1 = New Label()
        txtIOErelationship = New TextBox()
        txtIOEAddress = New TextBox()
        Label16 = New Label()
        Label17 = New Label()
        txtIOEConNum = New TextBox()
        txtIOEOccupation = New TextBox()
        Label18 = New Label()
        txtIOEName = New TextBox()
        Label19 = New Label()
        btn_AddEmployee = New Button()
        btn_DeleteEmployee = New Button()
        TabPage1 = New TabPage()
        txteAdNote = New RichTextBox()
        txteHisOfSur = New RichTextBox()
        txteHisOfDis = New RichTextBox()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        txteakallergy = New RichTextBox()
        Label34 = New Label()
        txteNationality = New TextBox()
        Label35 = New Label()
        txtePOB = New TextBox()
        Label36 = New Label()
        txteage = New TextBox()
        Label37 = New Label()
        Label38 = New Label()
        Label39 = New Label()
        rdoeFemale = New RadioButton()
        Label40 = New Label()
        rdoeMale = New RadioButton()
        txteContact = New TextBox()
        Label41 = New Label()
        txtehomeAddress = New TextBox()
        Label42 = New Label()
        txteLname = New TextBox()
        Label43 = New Label()
        txteMname = New TextBox()
        Label44 = New Label()
        txteFname = New TextBox()
        Label45 = New Label()
        txtePID = New TextBox()
        Label46 = New Label()
        Panel1.SuspendLayout()
        cboEmployeeProfile.SuspendLayout()
        TCeHistory.SuspendLayout()
        TabPage4.SuspendLayout()
        TabPage1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.White
        Panel1.Controls.Add(cboEmployeeProfile)
        Panel1.Location = New Point(3, 3)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(770, 530)
        Panel1.TabIndex = 0
        ' 
        ' cboEmployeeProfile
        ' 
        cboEmployeeProfile.BackColor = Color.White
        cboEmployeeProfile.Controls.Add(DateeDOB)
        cboEmployeeProfile.Controls.Add(txteposition)
        cboEmployeeProfile.Controls.Add(Label6)
        cboEmployeeProfile.Controls.Add(Label15)
        cboEmployeeProfile.Controls.Add(txtEmployeeID)
        cboEmployeeProfile.Controls.Add(combo_eCivilStatus)
        cboEmployeeProfile.Controls.Add(combo_eReligion)
        cboEmployeeProfile.Controls.Add(TCeHistory)
        cboEmployeeProfile.Controls.Add(Label34)
        cboEmployeeProfile.Controls.Add(txteNationality)
        cboEmployeeProfile.Controls.Add(Label35)
        cboEmployeeProfile.Controls.Add(txtePOB)
        cboEmployeeProfile.Controls.Add(Label36)
        cboEmployeeProfile.Controls.Add(txteage)
        cboEmployeeProfile.Controls.Add(Label37)
        cboEmployeeProfile.Controls.Add(Label38)
        cboEmployeeProfile.Controls.Add(Label39)
        cboEmployeeProfile.Controls.Add(rdoeFemale)
        cboEmployeeProfile.Controls.Add(Label40)
        cboEmployeeProfile.Controls.Add(rdoeMale)
        cboEmployeeProfile.Controls.Add(txteContact)
        cboEmployeeProfile.Controls.Add(Label41)
        cboEmployeeProfile.Controls.Add(txtehomeAddress)
        cboEmployeeProfile.Controls.Add(Label42)
        cboEmployeeProfile.Controls.Add(txteLname)
        cboEmployeeProfile.Controls.Add(Label43)
        cboEmployeeProfile.Controls.Add(txteMname)
        cboEmployeeProfile.Controls.Add(Label44)
        cboEmployeeProfile.Controls.Add(txteFname)
        cboEmployeeProfile.Controls.Add(Label45)
        cboEmployeeProfile.Controls.Add(txtePID)
        cboEmployeeProfile.Controls.Add(Label46)
        cboEmployeeProfile.Font = New Font("Microsoft Sans Serif", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        cboEmployeeProfile.Location = New Point(-3, 2)
        cboEmployeeProfile.Margin = New Padding(2)
        cboEmployeeProfile.Name = "cboEmployeeProfile"
        cboEmployeeProfile.Padding = New Padding(2)
        cboEmployeeProfile.Size = New Size(776, 515)
        cboEmployeeProfile.TabIndex = 50
        cboEmployeeProfile.TabStop = False
        cboEmployeeProfile.Text = "Patient Employee"
        ' 
        ' DateeDOB
        ' 
        DateeDOB.Font = New Font("Microsoft Sans Serif", 9.75F)
        DateeDOB.Location = New Point(379, 108)
        DateeDOB.Margin = New Padding(2)
        DateeDOB.Name = "DateeDOB"
        DateeDOB.Size = New Size(155, 22)
        DateeDOB.TabIndex = 10
        DateeDOB.Text = "yyyy-MM-dd"
        ' 
        ' txteposition
        ' 
        txteposition.Font = New Font("Microsoft Sans Serif", 9.75F)
        txteposition.Location = New Point(379, 25)
        txteposition.Margin = New Padding(2)
        txteposition.Name = "txteposition"
        txteposition.Size = New Size(155, 22)
        txteposition.TabIndex = 7
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label6.Location = New Point(309, 27)
        Label6.Margin = New Padding(2, 0, 2, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(61, 16)
        Label6.TabIndex = 39
        Label6.Text = "Position::"
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label15.Location = New Point(583, 29)
        Label15.Margin = New Padding(2, 0, 2, 0)
        Label15.Name = "Label15"
        Label15.Size = New Size(29, 16)
        Label15.TabIndex = 38
        Label15.Text = "ID ::"
        ' 
        ' txtEmployeeID
        ' 
        txtEmployeeID.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtEmployeeID.Location = New Point(621, 26)
        txtEmployeeID.Margin = New Padding(2)
        txtEmployeeID.Name = "txtEmployeeID"
        txtEmployeeID.Size = New Size(155, 22)
        txtEmployeeID.TabIndex = 2
        ' 
        ' combo_eCivilStatus
        ' 
        combo_eCivilStatus.Font = New Font("Microsoft Sans Serif", 9.75F)
        combo_eCivilStatus.FormattingEnabled = True
        combo_eCivilStatus.Items.AddRange(New Object() {"Single", "Married", "Divorced", "Widowed", "Separated"})
        combo_eCivilStatus.Location = New Point(108, 109)
        combo_eCivilStatus.Margin = New Padding(2)
        combo_eCivilStatus.Name = "combo_eCivilStatus"
        combo_eCivilStatus.Size = New Size(152, 24)
        combo_eCivilStatus.TabIndex = 5
        ' 
        ' combo_eReligion
        ' 
        combo_eReligion.Font = New Font("Microsoft Sans Serif", 9.75F)
        combo_eReligion.FormattingEnabled = True
        combo_eReligion.Items.AddRange(New Object() {"Roman Catholic", "INC", "IFI", "Born Again", "Seventh Day Adventist", "Islam"})
        combo_eReligion.Location = New Point(620, 136)
        combo_eReligion.Margin = New Padding(2)
        combo_eReligion.Name = "combo_eReligion"
        combo_eReligion.Size = New Size(154, 24)
        combo_eReligion.TabIndex = 16
        ' 
        ' TCeHistory
        ' 
        TCeHistory.Appearance = TabAppearance.FlatButtons
        TCeHistory.Controls.Add(TabPage4)
        TCeHistory.Controls.Add(TabPage1)
        TCeHistory.Location = New Point(8, 189)
        TCeHistory.Margin = New Padding(2)
        TCeHistory.Name = "TCeHistory"
        TCeHistory.Padding = New Point(10, 6)
        TCeHistory.SelectedIndex = 0
        TCeHistory.Size = New Size(931, 281)
        TCeHistory.TabIndex = 30
        ' 
        ' TabPage4
        ' 
        TabPage4.BackColor = Color.White
        TabPage4.Controls.Add(Label22)
        TabPage4.Controls.Add(btn_UpdateEmployee)
        TabPage4.Controls.Add(Label52)
        TabPage4.Controls.Add(btn_SaveEmployee)
        TabPage4.Controls.Add(Label1)
        TabPage4.Controls.Add(txtIOErelationship)
        TabPage4.Controls.Add(txtIOEAddress)
        TabPage4.Controls.Add(Label16)
        TabPage4.Controls.Add(Label17)
        TabPage4.Controls.Add(txtIOEConNum)
        TabPage4.Controls.Add(txtIOEOccupation)
        TabPage4.Controls.Add(Label18)
        TabPage4.Controls.Add(txtIOEName)
        TabPage4.Controls.Add(Label19)
        TabPage4.Controls.Add(btn_AddEmployee)
        TabPage4.Controls.Add(btn_DeleteEmployee)
        TabPage4.Location = New Point(4, 36)
        TabPage4.Margin = New Padding(2)
        TabPage4.Name = "TabPage4"
        TabPage4.Padding = New Padding(2)
        TabPage4.Size = New Size(923, 241)
        TabPage4.TabIndex = 1
        TabPage4.Text = "Other Information"
        ' 
        ' Label22
        ' 
        Label22.AutoSize = True
        Label22.Font = New Font("Microsoft Sans Serif", 2.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label22.Location = New Point(-38, 133)
        Label22.Margin = New Padding(2, 0, 2, 0)
        Label22.Name = "Label22"
        Label22.Size = New Size(836, 4)
        Label22.TabIndex = 171
        Label22.Text = resources.GetString("Label22.Text")
        ' 
        ' btn_UpdateEmployee
        ' 
        btn_UpdateEmployee.FlatStyle = FlatStyle.Flat
        btn_UpdateEmployee.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        btn_UpdateEmployee.Location = New Point(360, 152)
        btn_UpdateEmployee.Margin = New Padding(2)
        btn_UpdateEmployee.Name = "btn_UpdateEmployee"
        btn_UpdateEmployee.Size = New Size(111, 31)
        btn_UpdateEmployee.TabIndex = 55
        btn_UpdateEmployee.Text = "Update"
        btn_UpdateEmployee.UseVisualStyleBackColor = True
        ' 
        ' Label52
        ' 
        Label52.AutoSize = True
        Label52.Font = New Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label52.Location = New Point(24, 13)
        Label52.Margin = New Padding(2, 0, 2, 0)
        Label52.Name = "Label52"
        Label52.Size = New Size(159, 17)
        Label52.TabIndex = 86
        Label52.Text = "Incase of Emergency"
        ' 
        ' btn_SaveEmployee
        ' 
        btn_SaveEmployee.FlatStyle = FlatStyle.Flat
        btn_SaveEmployee.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        btn_SaveEmployee.Location = New Point(245, 152)
        btn_SaveEmployee.Margin = New Padding(2)
        btn_SaveEmployee.Name = "btn_SaveEmployee"
        btn_SaveEmployee.Size = New Size(111, 31)
        btn_SaveEmployee.TabIndex = 52
        btn_SaveEmployee.Text = "Save"
        btn_SaveEmployee.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label1.Location = New Point(379, 69)
        Label1.Margin = New Padding(2, 0, 2, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(88, 16)
        Label1.TabIndex = 85
        Label1.Text = "Relationship::"
        ' 
        ' txtIOErelationship
        ' 
        txtIOErelationship.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtIOErelationship.Location = New Point(473, 66)
        txtIOErelationship.Margin = New Padding(2)
        txtIOErelationship.Name = "txtIOErelationship"
        txtIOErelationship.Size = New Size(215, 22)
        txtIOErelationship.TabIndex = 4
        ' 
        ' txtIOEAddress
        ' 
        txtIOEAddress.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtIOEAddress.Location = New Point(129, 98)
        txtIOEAddress.Margin = New Padding(2)
        txtIOEAddress.Name = "txtIOEAddress"
        txtIOEAddress.Size = New Size(219, 22)
        txtIOEAddress.TabIndex = 2
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label16.Location = New Point(60, 100)
        Label16.Margin = New Padding(2, 0, 2, 0)
        Label16.Name = "Label16"
        Label16.Size = New Size(64, 16)
        Label16.TabIndex = 82
        Label16.Text = "Address::"
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label17.Location = New Point(16, 72)
        Label17.Margin = New Padding(2, 0, 2, 0)
        Label17.Name = "Label17"
        Label17.Size = New Size(109, 16)
        Label17.TabIndex = 81
        Label17.Text = "Contact Number::"
        ' 
        ' txtIOEConNum
        ' 
        txtIOEConNum.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtIOEConNum.Location = New Point(129, 66)
        txtIOEConNum.Margin = New Padding(2)
        txtIOEConNum.Name = "txtIOEConNum"
        txtIOEConNum.Size = New Size(219, 22)
        txtIOEConNum.TabIndex = 1
        ' 
        ' txtIOEOccupation
        ' 
        txtIOEOccupation.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtIOEOccupation.Location = New Point(473, 41)
        txtIOEOccupation.Margin = New Padding(2)
        txtIOEOccupation.Name = "txtIOEOccupation"
        txtIOEOccupation.Size = New Size(215, 22)
        txtIOEOccupation.TabIndex = 3
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label18.Location = New Point(385, 44)
        Label18.Margin = New Padding(2, 0, 2, 0)
        Label18.Name = "Label18"
        Label18.Size = New Size(81, 16)
        Label18.TabIndex = 78
        Label18.Text = "Occupation::"
        ' 
        ' txtIOEName
        ' 
        txtIOEName.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtIOEName.Location = New Point(129, 41)
        txtIOEName.Margin = New Padding(2)
        txtIOEName.Name = "txtIOEName"
        txtIOEName.Size = New Size(219, 22)
        txtIOEName.TabIndex = 0
        ' 
        ' Label19
        ' 
        Label19.AutoSize = True
        Label19.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label19.Location = New Point(68, 43)
        Label19.Margin = New Padding(2, 0, 2, 0)
        Label19.Name = "Label19"
        Label19.Size = New Size(50, 16)
        Label19.TabIndex = 76
        Label19.Text = "Name::"
        ' 
        ' btn_AddEmployee
        ' 
        btn_AddEmployee.FlatStyle = FlatStyle.Flat
        btn_AddEmployee.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btn_AddEmployee.Location = New Point(16, 152)
        btn_AddEmployee.Margin = New Padding(2)
        btn_AddEmployee.Name = "btn_AddEmployee"
        btn_AddEmployee.Size = New Size(111, 31)
        btn_AddEmployee.TabIndex = 54
        btn_AddEmployee.Text = "Add"
        btn_AddEmployee.UseVisualStyleBackColor = True
        ' 
        ' btn_DeleteEmployee
        ' 
        btn_DeleteEmployee.FlatStyle = FlatStyle.Flat
        btn_DeleteEmployee.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        btn_DeleteEmployee.Location = New Point(474, 152)
        btn_DeleteEmployee.Margin = New Padding(2)
        btn_DeleteEmployee.Name = "btn_DeleteEmployee"
        btn_DeleteEmployee.Size = New Size(111, 31)
        btn_DeleteEmployee.TabIndex = 53
        btn_DeleteEmployee.Text = "Delete"
        btn_DeleteEmployee.UseVisualStyleBackColor = True
        ' 
        ' TabPage1
        ' 
        TabPage1.Controls.Add(txteAdNote)
        TabPage1.Controls.Add(txteHisOfSur)
        TabPage1.Controls.Add(txteHisOfDis)
        TabPage1.Controls.Add(Label5)
        TabPage1.Controls.Add(Label4)
        TabPage1.Controls.Add(Label3)
        TabPage1.Controls.Add(Label2)
        TabPage1.Controls.Add(txteakallergy)
        TabPage1.Location = New Point(4, 36)
        TabPage1.Margin = New Padding(2)
        TabPage1.Name = "TabPage1"
        TabPage1.Padding = New Padding(2)
        TabPage1.Size = New Size(923, 241)
        TabPage1.TabIndex = 2
        TabPage1.Text = "Health History"
        TabPage1.UseVisualStyleBackColor = True
        ' 
        ' txteAdNote
        ' 
        txteAdNote.Font = New Font("Microsoft Sans Serif", 9.75F)
        txteAdNote.Location = New Point(490, 102)
        txteAdNote.Margin = New Padding(2)
        txteAdNote.Name = "txteAdNote"
        txteAdNote.Size = New Size(222, 66)
        txteAdNote.TabIndex = 48
        txteAdNote.Text = ""
        ' 
        ' txteHisOfSur
        ' 
        txteHisOfSur.Font = New Font("Microsoft Sans Serif", 9.75F)
        txteHisOfSur.Location = New Point(490, 15)
        txteHisOfSur.Margin = New Padding(2)
        txteHisOfSur.Name = "txteHisOfSur"
        txteHisOfSur.Size = New Size(222, 66)
        txteHisOfSur.TabIndex = 47
        txteHisOfSur.Text = ""
        ' 
        ' txteHisOfDis
        ' 
        txteHisOfDis.Font = New Font("Microsoft Sans Serif", 9.75F)
        txteHisOfDis.Location = New Point(142, 102)
        txteHisOfDis.Margin = New Padding(2)
        txteHisOfDis.Name = "txteHisOfDis"
        txteHisOfDis.Size = New Size(208, 66)
        txteHisOfDis.TabIndex = 46
        txteHisOfDis.Text = ""
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label5.Location = New Point(374, 152)
        Label5.Margin = New Padding(2, 0, 2, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(112, 16)
        Label5.TabIndex = 45
        Label5.Text = "Additional Notes::"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label4.Location = New Point(356, 65)
        Label4.Margin = New Padding(2, 0, 2, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(130, 16)
        Label4.TabIndex = 43
        Label4.Text = "History of Surgeries::"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label3.Location = New Point(11, 152)
        Label3.Margin = New Padding(2, 0, 2, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(130, 16)
        Label3.TabIndex = 41
        Label3.Text = "History of Diseases::"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label2.Location = New Point(7, 65)
        Label2.Margin = New Padding(2, 0, 2, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(134, 16)
        Label2.TabIndex = 40
        Label2.Text = "Any Known Allergies::"
        ' 
        ' txteakallergy
        ' 
        txteakallergy.Font = New Font("Microsoft Sans Serif", 9.75F)
        txteakallergy.Location = New Point(142, 15)
        txteakallergy.Margin = New Padding(2)
        txteakallergy.Name = "txteakallergy"
        txteakallergy.Size = New Size(208, 66)
        txteakallergy.TabIndex = 0
        txteakallergy.Text = ""
        ' 
        ' Label34
        ' 
        Label34.AutoSize = True
        Label34.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label34.Location = New Point(553, 143)
        Label34.Margin = New Padding(2, 0, 2, 0)
        Label34.Name = "Label34"
        Label34.Size = New Size(63, 16)
        Label34.TabIndex = 25
        Label34.Text = "Religion::"
        ' 
        ' txteNationality
        ' 
        txteNationality.Font = New Font("Microsoft Sans Serif", 9.75F)
        txteNationality.Location = New Point(379, 139)
        txteNationality.Margin = New Padding(2)
        txteNationality.Name = "txteNationality"
        txteNationality.Size = New Size(155, 22)
        txteNationality.TabIndex = 11
        ' 
        ' Label35
        ' 
        Label35.AutoSize = True
        Label35.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label35.Location = New Point(294, 139)
        Label35.Margin = New Padding(2, 0, 2, 0)
        Label35.Name = "Label35"
        Label35.Size = New Size(76, 16)
        Label35.TabIndex = 23
        Label35.Text = "Nationality::"
        ' 
        ' txtePOB
        ' 
        txtePOB.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtePOB.Location = New Point(108, 139)
        txtePOB.Margin = New Padding(2)
        txtePOB.Name = "txtePOB"
        txtePOB.Size = New Size(152, 22)
        txtePOB.TabIndex = 6
        ' 
        ' Label36
        ' 
        Label36.AutoSize = True
        Label36.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label36.Location = New Point(13, 141)
        Label36.Margin = New Padding(2, 0, 2, 0)
        Label36.Name = "Label36"
        Label36.Size = New Size(91, 16)
        Label36.TabIndex = 21
        Label36.Text = "Place of Birth::"
        ' 
        ' txteage
        ' 
        txteage.Font = New Font("Microsoft Sans Serif", 9.75F)
        txteage.Location = New Point(619, 107)
        txteage.Margin = New Padding(2)
        txteage.Name = "txteage"
        txteage.Size = New Size(155, 22)
        txteage.TabIndex = 15
        ' 
        ' Label37
        ' 
        Label37.AutoSize = True
        Label37.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label37.Location = New Point(576, 111)
        Label37.Margin = New Padding(2, 0, 2, 0)
        Label37.Name = "Label37"
        Label37.Size = New Size(38, 16)
        Label37.TabIndex = 19
        Label37.Text = "Age::"
        ' 
        ' Label38
        ' 
        Label38.AutoSize = True
        Label38.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label38.Location = New Point(288, 111)
        Label38.Margin = New Padding(2, 0, 2, 0)
        Label38.Name = "Label38"
        Label38.Size = New Size(85, 16)
        Label38.TabIndex = 17
        Label38.Text = "Date of Birth::"
        ' 
        ' Label39
        ' 
        Label39.AutoSize = True
        Label39.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label39.Location = New Point(28, 111)
        Label39.Margin = New Padding(2, 0, 2, 0)
        Label39.Name = "Label39"
        Label39.Size = New Size(78, 16)
        Label39.TabIndex = 15
        Label39.Text = "Civil Status::"
        ' 
        ' rdoeFemale
        ' 
        rdoeFemale.AutoSize = True
        rdoeFemale.Font = New Font("Microsoft Sans Serif", 9.75F)
        rdoeFemale.Location = New Point(679, 83)
        rdoeFemale.Margin = New Padding(2)
        rdoeFemale.Name = "rdoeFemale"
        rdoeFemale.Size = New Size(71, 20)
        rdoeFemale.TabIndex = 14
        rdoeFemale.TabStop = True
        rdoeFemale.Text = "Female"
        rdoeFemale.UseVisualStyleBackColor = True
        ' 
        ' Label40
        ' 
        Label40.AutoSize = True
        Label40.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label40.Location = New Point(556, 85)
        Label40.Margin = New Padding(2, 0, 2, 0)
        Label40.Name = "Label40"
        Label40.Size = New Size(58, 16)
        Label40.TabIndex = 13
        Label40.Text = "Gender::"
        ' 
        ' rdoeMale
        ' 
        rdoeMale.AutoSize = True
        rdoeMale.Font = New Font("Microsoft Sans Serif", 9.75F)
        rdoeMale.Location = New Point(619, 83)
        rdoeMale.Margin = New Padding(2)
        rdoeMale.Name = "rdoeMale"
        rdoeMale.Size = New Size(55, 20)
        rdoeMale.TabIndex = 13
        rdoeMale.TabStop = True
        rdoeMale.Text = "Male"
        rdoeMale.UseVisualStyleBackColor = True
        ' 
        ' txteContact
        ' 
        txteContact.Font = New Font("Microsoft Sans Serif", 9.75F)
        txteContact.Location = New Point(379, 81)
        txteContact.Margin = New Padding(2)
        txteContact.Name = "txteContact"
        txteContact.Size = New Size(155, 22)
        txteContact.TabIndex = 9
        ' 
        ' Label41
        ' 
        Label41.AutoSize = True
        Label41.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label41.Location = New Point(266, 80)
        Label41.Margin = New Padding(2, 0, 2, 0)
        Label41.Name = "Label41"
        Label41.Size = New Size(109, 16)
        Label41.TabIndex = 10
        Label41.Text = "Contact Number::"
        ' 
        ' txtehomeAddress
        ' 
        txtehomeAddress.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtehomeAddress.Location = New Point(108, 82)
        txtehomeAddress.Margin = New Padding(2)
        txtehomeAddress.Name = "txtehomeAddress"
        txtehomeAddress.Size = New Size(151, 22)
        txtehomeAddress.TabIndex = 4
        ' 
        ' Label42
        ' 
        Label42.AutoSize = True
        Label42.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label42.Location = New Point(4, 85)
        Label42.Margin = New Padding(2, 0, 2, 0)
        Label42.Name = "Label42"
        Label42.Size = New Size(104, 16)
        Label42.TabIndex = 8
        Label42.Text = "Home Address::"
        ' 
        ' txteLname
        ' 
        txteLname.Font = New Font("Microsoft Sans Serif", 9.75F)
        txteLname.Location = New Point(620, 54)
        txteLname.Margin = New Padding(2)
        txteLname.Name = "txteLname"
        txteLname.Size = New Size(154, 22)
        txteLname.TabIndex = 12
        ' 
        ' Label43
        ' 
        Label43.AutoSize = True
        Label43.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label43.Location = New Point(540, 57)
        Label43.Margin = New Padding(2, 0, 2, 0)
        Label43.Name = "Label43"
        Label43.Size = New Size(78, 16)
        Label43.TabIndex = 6
        Label43.Text = "Last Name::"
        ' 
        ' txteMname
        ' 
        txteMname.Font = New Font("Microsoft Sans Serif", 9.75F)
        txteMname.Location = New Point(379, 53)
        txteMname.Margin = New Padding(2)
        txteMname.Name = "txteMname"
        txteMname.Size = New Size(155, 22)
        txteMname.TabIndex = 8
        ' 
        ' Label44
        ' 
        Label44.AutoSize = True
        Label44.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label44.Location = New Point(281, 53)
        Label44.Margin = New Padding(2, 0, 2, 0)
        Label44.Name = "Label44"
        Label44.Size = New Size(94, 16)
        Label44.TabIndex = 4
        Label44.Text = "Middle Name::"
        ' 
        ' txteFname
        ' 
        txteFname.Font = New Font("Microsoft Sans Serif", 9.75F)
        txteFname.Location = New Point(108, 54)
        txteFname.Margin = New Padding(2)
        txteFname.Name = "txteFname"
        txteFname.Size = New Size(152, 22)
        txteFname.TabIndex = 3
        ' 
        ' Label45
        ' 
        Label45.AutoSize = True
        Label45.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label45.Location = New Point(28, 57)
        Label45.Margin = New Padding(2, 0, 2, 0)
        Label45.Name = "Label45"
        Label45.Size = New Size(78, 16)
        Label45.TabIndex = 2
        Label45.Text = "First Name::"
        ' 
        ' txtePID
        ' 
        txtePID.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtePID.Location = New Point(108, 24)
        txtePID.Margin = New Padding(2)
        txtePID.Name = "txtePID"
        txtePID.Size = New Size(151, 22)
        txtePID.TabIndex = 0
        ' 
        ' Label46
        ' 
        Label46.AutoSize = True
        Label46.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label46.Location = New Point(35, 27)
        Label46.Margin = New Padding(2, 0, 2, 0)
        Label46.Name = "Label46"
        Label46.Size = New Size(70, 16)
        Label46.TabIndex = 0
        Label46.Text = "Patient ID::"
        ' 
        ' Employee
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(Panel1)
        Name = "Employee"
        Size = New Size(785, 533)
        Panel1.ResumeLayout(False)
        cboEmployeeProfile.ResumeLayout(False)
        cboEmployeeProfile.PerformLayout()
        TCeHistory.ResumeLayout(False)
        TabPage4.ResumeLayout(False)
        TabPage4.PerformLayout()
        TabPage1.ResumeLayout(False)
        TabPage1.PerformLayout()
        ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As Panel
    Friend WithEvents cboEmployeeProfile As GroupBox
    Friend WithEvents txteposition As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents txtEmployeeID As TextBox
    Friend WithEvents combo_eCivilStatus As ComboBox
    Friend WithEvents combo_eReligion As ComboBox
    Friend WithEvents TCeHistory As TabControl
    Friend WithEvents TabPage4 As TabPage
    Friend WithEvents btn_AddEmployee As Button
    Friend WithEvents btn_UpdateEmployee As Button
    Friend WithEvents Label52 As Label
    Friend WithEvents btn_SaveEmployee As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents btn_DeleteEmployee As Button
    Friend WithEvents txtIOErelationship As TextBox
    Friend WithEvents txtIOEAddress As TextBox
    Friend WithEvents Label16 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents txtIOEConNum As TextBox
    Friend WithEvents txtIOEOccupation As TextBox
    Friend WithEvents Label18 As Label
    Friend WithEvents txtIOEName As TextBox
    Friend WithEvents Label19 As Label
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents txteAdNote As RichTextBox
    Friend WithEvents txteHisOfSur As RichTextBox
    Friend WithEvents txteHisOfDis As RichTextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txteakallergy As RichTextBox
    Friend WithEvents Label34 As Label
    Friend WithEvents txteNationality As TextBox
    Friend WithEvents Label35 As Label
    Friend WithEvents txtePOB As TextBox
    Friend WithEvents Label36 As Label
    Friend WithEvents txteage As TextBox
    Friend WithEvents Label37 As Label
    Friend WithEvents Label38 As Label
    Friend WithEvents Label39 As Label
    Friend WithEvents rdoeFemale As RadioButton
    Friend WithEvents Label40 As Label
    Friend WithEvents rdoeMale As RadioButton
    Friend WithEvents txteContact As TextBox
    Friend WithEvents Label41 As Label
    Friend WithEvents txtehomeAddress As TextBox
    Friend WithEvents Label42 As Label
    Friend WithEvents txteLname As TextBox
    Friend WithEvents Label43 As Label
    Friend WithEvents txteMname As TextBox
    Friend WithEvents Label44 As Label
    Friend WithEvents txteFname As TextBox
    Friend WithEvents Label45 As Label
    Friend WithEvents txtePID As TextBox
    Friend WithEvents Label46 As Label
    Friend WithEvents DateeDOB As TextBox
    Friend WithEvents Label22 As Label

End Class
