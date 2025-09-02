<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Consultation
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Consultation))
        Panel1 = New Panel()
        GroupBox1 = New GroupBox()
        GroupBox2 = New GroupBox()
        Label27 = New Label()
        btnReferral = New Button()
        Label25 = New Label()
        txt_CaseDetails = New RichTextBox()
        Label24 = New Label()
        ComboSeverity = New ComboBox()
        Label23 = New Label()
        Label22 = New Label()
        ComboGradeSec = New ComboBox()
        txtConsultationID = New TextBox()
        Label6 = New Label()
        btn_Treatment = New Button()
        Label20 = New Label()
        Label21 = New Label()
        Label16 = New Label()
        Label17 = New Label()
        Label18 = New Label()
        Label19 = New Label()
        Label14 = New Label()
        Label15 = New Label()
        Label13 = New Label()
        Label12 = New Label()
        btn_SaveConsultation = New Button()
        Label26 = New Label()
        DateConsult = New DateTimePicker()
        btn_UpdateConsultation = New Button()
        txtExaminedBy = New TextBox()
        Label10 = New Label()
        Label11 = New Label()
        comboCaseYear = New ComboBox()
        status_AbdominalPain = New CheckBox()
        status_Allergies = New CheckBox()
        status_Wounds = New CheckBox()
        status_Colds = New CheckBox()
        status_Toothache = New CheckBox()
        status_Headache = New CheckBox()
        status_Dysmenorrhea = New CheckBox()
        status_fever = New CheckBox()
        status_DifficultyOfBreathing = New CheckBox()
        status_Cough = New CheckBox()
        txtConsultNotes = New RichTextBox()
        txtTreatment = New RichTextBox()
        txtDiagnosis = New RichTextBox()
        Label9 = New Label()
        Label8 = New Label()
        Label7 = New Label()
        txtBP = New TextBox()
        txtTemperature = New TextBox()
        txtWeight = New TextBox()
        txtHeight = New TextBox()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        txtpatientID = New TextBox()
        Label1 = New Label()
        btn_ClearConsultation = New Button()
        btn_DeleteConsultation = New Button()
        Panel1.SuspendLayout()
        GroupBox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.White
        Panel1.Controls.Add(GroupBox1)
        Panel1.Location = New Point(4, 2)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(845, 531)
        Panel1.TabIndex = 0
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.White
        GroupBox1.Controls.Add(GroupBox2)
        GroupBox1.FlatStyle = FlatStyle.Flat
        GroupBox1.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox1.Location = New Point(2, 2)
        GroupBox1.Margin = New Padding(2)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Padding = New Padding(2)
        GroupBox1.Size = New Size(846, 515)
        GroupBox1.TabIndex = 25
        GroupBox1.TabStop = False
        GroupBox1.Text = "Consultation"
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left
        GroupBox2.BackColor = Color.White
        GroupBox2.Controls.Add(Label27)
        GroupBox2.Controls.Add(btnReferral)
        GroupBox2.Controls.Add(Label25)
        GroupBox2.Controls.Add(txt_CaseDetails)
        GroupBox2.Controls.Add(Label24)
        GroupBox2.Controls.Add(ComboSeverity)
        GroupBox2.Controls.Add(Label23)
        GroupBox2.Controls.Add(Label22)
        GroupBox2.Controls.Add(ComboGradeSec)
        GroupBox2.Controls.Add(txtConsultationID)
        GroupBox2.Controls.Add(Label6)
        GroupBox2.Controls.Add(btn_Treatment)
        GroupBox2.Controls.Add(Label20)
        GroupBox2.Controls.Add(Label21)
        GroupBox2.Controls.Add(Label16)
        GroupBox2.Controls.Add(Label17)
        GroupBox2.Controls.Add(Label18)
        GroupBox2.Controls.Add(Label19)
        GroupBox2.Controls.Add(Label14)
        GroupBox2.Controls.Add(Label15)
        GroupBox2.Controls.Add(Label13)
        GroupBox2.Controls.Add(Label12)
        GroupBox2.Controls.Add(btn_SaveConsultation)
        GroupBox2.Controls.Add(Label26)
        GroupBox2.Controls.Add(DateConsult)
        GroupBox2.Controls.Add(btn_UpdateConsultation)
        GroupBox2.Controls.Add(txtExaminedBy)
        GroupBox2.Controls.Add(Label10)
        GroupBox2.Controls.Add(Label11)
        GroupBox2.Controls.Add(comboCaseYear)
        GroupBox2.Controls.Add(status_AbdominalPain)
        GroupBox2.Controls.Add(status_Allergies)
        GroupBox2.Controls.Add(status_Wounds)
        GroupBox2.Controls.Add(status_Colds)
        GroupBox2.Controls.Add(status_Toothache)
        GroupBox2.Controls.Add(status_Headache)
        GroupBox2.Controls.Add(status_Dysmenorrhea)
        GroupBox2.Controls.Add(status_fever)
        GroupBox2.Controls.Add(status_DifficultyOfBreathing)
        GroupBox2.Controls.Add(status_Cough)
        GroupBox2.Controls.Add(txtConsultNotes)
        GroupBox2.Controls.Add(txtTreatment)
        GroupBox2.Controls.Add(txtDiagnosis)
        GroupBox2.Controls.Add(Label9)
        GroupBox2.Controls.Add(Label8)
        GroupBox2.Controls.Add(Label7)
        GroupBox2.Controls.Add(txtBP)
        GroupBox2.Controls.Add(txtTemperature)
        GroupBox2.Controls.Add(txtWeight)
        GroupBox2.Controls.Add(txtHeight)
        GroupBox2.Controls.Add(Label5)
        GroupBox2.Controls.Add(Label4)
        GroupBox2.Controls.Add(Label3)
        GroupBox2.Controls.Add(Label2)
        GroupBox2.Controls.Add(txtpatientID)
        GroupBox2.Controls.Add(Label1)
        GroupBox2.Controls.Add(btn_ClearConsultation)
        GroupBox2.Controls.Add(btn_DeleteConsultation)
        GroupBox2.Location = New Point(9, 18)
        GroupBox2.Margin = New Padding(2)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Padding = New Padding(2)
        GroupBox2.Size = New Size(829, 791)
        GroupBox2.TabIndex = 16
        GroupBox2.TabStop = False
        ' 
        ' Label27
        ' 
        Label27.AutoSize = True
        Label27.Font = New Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label27.Location = New Point(328, 64)
        Label27.Name = "Label27"
        Label27.Size = New Size(154, 16)
        Label27.TabIndex = 106
        Label27.Text = "Check Specific Case:"
        ' 
        ' btnReferral
        ' 
        btnReferral.FlatStyle = FlatStyle.Flat
        btnReferral.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        btnReferral.Location = New Point(416, 405)
        btnReferral.Margin = New Padding(3, 2, 3, 2)
        btnReferral.Name = "btnReferral"
        btnReferral.Size = New Size(111, 31)
        btnReferral.TabIndex = 39
        btnReferral.Text = "Referral"
        btnReferral.UseVisualStyleBackColor = True
        ' 
        ' Label25
        ' 
        Label25.AutoSize = True
        Label25.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label25.Location = New Point(133, 67)
        Label25.Margin = New Padding(2, 0, 2, 0)
        Label25.Name = "Label25"
        Label25.Size = New Size(39, 16)
        Label25.TabIndex = 105
        Label25.Text = "Date:"
        ' 
        ' txt_CaseDetails
        ' 
        txt_CaseDetails.Font = New Font("Microsoft Sans Serif", 9.75F)
        txt_CaseDetails.Location = New Point(591, 216)
        txt_CaseDetails.Margin = New Padding(2)
        txt_CaseDetails.Name = "txt_CaseDetails"
        txt_CaseDetails.Size = New Size(139, 57)
        txt_CaseDetails.TabIndex = 12
        txt_CaseDetails.Text = ""
        ' 
        ' Label24
        ' 
        Label24.AutoSize = True
        Label24.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label24.Location = New Point(501, 257)
        Label24.Margin = New Padding(2, 0, 2, 0)
        Label24.Name = "Label24"
        Label24.Size = New Size(90, 16)
        Label24.TabIndex = 103
        Label24.Text = "Case Details::"
        ' 
        ' ComboSeverity
        ' 
        ComboSeverity.Font = New Font("Microsoft Sans Serif", 9.75F)
        ComboSeverity.FormattingEnabled = True
        ComboSeverity.Items.AddRange(New Object() {"Mild", "Moderate", "Severe"})
        ComboSeverity.Location = New Point(591, 278)
        ComboSeverity.Name = "ComboSeverity"
        ComboSeverity.Size = New Size(139, 24)
        ComboSeverity.TabIndex = 13
        ' 
        ' Label23
        ' 
        Label23.AutoSize = True
        Label23.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label23.Location = New Point(524, 285)
        Label23.Margin = New Padding(2, 0, 2, 0)
        Label23.Name = "Label23"
        Label23.Size = New Size(62, 16)
        Label23.TabIndex = 101
        Label23.Text = "Severity::"
        ' 
        ' Label22
        ' 
        Label22.AutoSize = True
        Label22.Font = New Font("Microsoft Sans Serif", 2.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label22.Location = New Point(-1, 390)
        Label22.Margin = New Padding(2, 0, 2, 0)
        Label22.Name = "Label22"
        Label22.Size = New Size(836, 4)
        Label22.TabIndex = 100
        Label22.Text = resources.GetString("Label22.Text")
        ' 
        ' ComboGradeSec
        ' 
        ComboGradeSec.BackColor = Color.Gainsboro
        ComboGradeSec.Font = New Font("Microsoft Sans Serif", 9.75F)
        ComboGradeSec.FormattingEnabled = True
        ComboGradeSec.Items.AddRange(New Object() {"K-1", "K-2", "J-7", "J-8", "J-9", "J-10", "S-11", "S-12", "Adviser", "Guidance", "Director", "Guard", "Assistant", "Nurse", "Janitor"})
        ComboGradeSec.Location = New Point(173, 175)
        ComboGradeSec.Name = "ComboGradeSec"
        ComboGradeSec.Size = New Size(136, 24)
        ComboGradeSec.TabIndex = 4
        ' 
        ' txtConsultationID
        ' 
        txtConsultationID.BackColor = Color.Gainsboro
        txtConsultationID.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtConsultationID.Location = New Point(173, 117)
        txtConsultationID.Margin = New Padding(2)
        txtConsultationID.Name = "txtConsultationID"
        txtConsultationID.ReadOnly = True
        txtConsultationID.Size = New Size(142, 22)
        txtConsultationID.TabIndex = 1
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label6.Location = New Point(75, 120)
        Label6.Margin = New Padding(2, 0, 2, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(96, 16)
        Label6.TabIndex = 13
        Label6.Text = "Consultation ID"
        ' 
        ' btn_Treatment
        ' 
        btn_Treatment.FlatStyle = FlatStyle.Flat
        btn_Treatment.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        btn_Treatment.Location = New Point(299, 405)
        btn_Treatment.Margin = New Padding(3, 2, 3, 2)
        btn_Treatment.Name = "btn_Treatment"
        btn_Treatment.Size = New Size(111, 31)
        btn_Treatment.TabIndex = 38
        btn_Treatment.Text = "Treatment"
        btn_Treatment.UseVisualStyleBackColor = True
        ' 
        ' Label20
        ' 
        Label20.AutoSize = True
        Label20.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label20.Location = New Point(367, 292)
        Label20.Margin = New Padding(2, 0, 2, 0)
        Label20.Name = "Label20"
        Label20.Size = New Size(57, 16)
        Label20.TabIndex = 23
        Label20.Text = "Wounds"
        ' 
        ' Label21
        ' 
        Label21.AutoSize = True
        Label21.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label21.Location = New Point(367, 271)
        Label21.Margin = New Padding(2, 0, 2, 0)
        Label21.Name = "Label21"
        Label21.Size = New Size(72, 16)
        Label21.TabIndex = 22
        Label21.Text = "Toothache"
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label16.Location = New Point(368, 248)
        Label16.Margin = New Padding(2, 0, 2, 0)
        Label16.Name = "Label16"
        Label16.Size = New Size(71, 16)
        Label16.TabIndex = 21
        Label16.Text = "Headache"
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label17.Location = New Point(368, 225)
        Label17.Margin = New Padding(2, 0, 2, 0)
        Label17.Name = "Label17"
        Label17.Size = New Size(42, 16)
        Label17.TabIndex = 20
        Label17.Text = "Fever"
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label18.Location = New Point(367, 204)
        Label18.Margin = New Padding(2, 0, 2, 0)
        Label18.Name = "Label18"
        Label18.Size = New Size(96, 16)
        Label18.TabIndex = 19
        Label18.Text = "Dysmenorrhea"
        ' 
        ' Label19
        ' 
        Label19.AutoSize = True
        Label19.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label19.Location = New Point(367, 180)
        Label19.Margin = New Padding(2, 0, 2, 0)
        Label19.Name = "Label19"
        Label19.Size = New Size(130, 16)
        Label19.TabIndex = 18
        Label19.Text = "Difficulty of Breathing"
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label14.Location = New Point(367, 157)
        Label14.Margin = New Padding(2, 0, 2, 0)
        Label14.Name = "Label14"
        Label14.Size = New Size(46, 16)
        Label14.TabIndex = 17
        Label14.Text = "Cough"
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label15.Location = New Point(367, 135)
        Label15.Margin = New Padding(2, 0, 2, 0)
        Label15.Name = "Label15"
        Label15.Size = New Size(42, 16)
        Label15.TabIndex = 16
        Label15.Text = "Colds"
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label13.Location = New Point(367, 113)
        Label13.Margin = New Padding(2, 0, 2, 0)
        Label13.Name = "Label13"
        Label13.Size = New Size(60, 16)
        Label13.TabIndex = 15
        Label13.Text = "Allergies"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label12.Location = New Point(367, 88)
        Label12.Margin = New Padding(2, 0, 2, 0)
        Label12.Name = "Label12"
        Label12.Size = New Size(102, 16)
        Label12.TabIndex = 14
        Label12.Text = "Abdominal Pain"
        ' 
        ' btn_SaveConsultation
        ' 
        btn_SaveConsultation.FlatStyle = FlatStyle.Flat
        btn_SaveConsultation.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        btn_SaveConsultation.Location = New Point(61, 405)
        btn_SaveConsultation.Margin = New Padding(3, 2, 3, 2)
        btn_SaveConsultation.Name = "btn_SaveConsultation"
        btn_SaveConsultation.Size = New Size(111, 31)
        btn_SaveConsultation.TabIndex = 35
        btn_SaveConsultation.Text = "Save"
        btn_SaveConsultation.UseVisualStyleBackColor = True
        ' 
        ' Label26
        ' 
        Label26.AutoSize = True
        Label26.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label26.Location = New Point(53, 181)
        Label26.Margin = New Padding(2, 0, 2, 0)
        Label26.Name = "Label26"
        Label26.Size = New Size(117, 16)
        Label26.TabIndex = 85
        Label26.Text = "Grade or Position::"
        ' 
        ' DateConsult
        ' 
        DateConsult.CalendarMonthBackground = Color.White
        DateConsult.Cursor = Cursors.Hand
        DateConsult.Font = New Font("Microsoft Sans Serif", 9.75F)
        DateConsult.Format = DateTimePickerFormat.Short
        DateConsult.Location = New Point(173, 62)
        DateConsult.Margin = New Padding(2)
        DateConsult.Name = "DateConsult"
        DateConsult.Size = New Size(89, 22)
        DateConsult.TabIndex = 2
        ' 
        ' btn_UpdateConsultation
        ' 
        btn_UpdateConsultation.FlatStyle = FlatStyle.Flat
        btn_UpdateConsultation.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        btn_UpdateConsultation.Location = New Point(182, 405)
        btn_UpdateConsultation.Margin = New Padding(3, 2, 3, 2)
        btn_UpdateConsultation.Name = "btn_UpdateConsultation"
        btn_UpdateConsultation.Size = New Size(111, 31)
        btn_UpdateConsultation.TabIndex = 36
        btn_UpdateConsultation.Text = "Update"
        btn_UpdateConsultation.UseVisualStyleBackColor = True
        ' 
        ' txtExaminedBy
        ' 
        txtExaminedBy.BackColor = Color.Gainsboro
        txtExaminedBy.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtExaminedBy.Location = New Point(173, 309)
        txtExaminedBy.Margin = New Padding(2)
        txtExaminedBy.Name = "txtExaminedBy"
        txtExaminedBy.ReadOnly = True
        txtExaminedBy.Size = New Size(142, 22)
        txtExaminedBy.TabIndex = 34
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label10.Location = New Point(77, 312)
        Label10.Margin = New Padding(2, 0, 2, 0)
        Label10.Name = "Label10"
        Label10.Size = New Size(92, 16)
        Label10.TabIndex = 83
        Label10.Text = "Examined By::"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label11.Location = New Point(93, 151)
        Label11.Margin = New Padding(2, 0, 2, 0)
        Label11.Name = "Label11"
        Label11.Size = New Size(77, 16)
        Label11.TabIndex = 82
        Label11.Text = "Case Year::"
        ' 
        ' comboCaseYear
        ' 
        comboCaseYear.BackColor = Color.Gainsboro
        comboCaseYear.Font = New Font("Microsoft Sans Serif", 9.75F)
        comboCaseYear.FormattingEnabled = True
        comboCaseYear.Items.AddRange(New Object() {"2024-2025", "2025-2026", "2026-2027", "2027-2028", "2028-2029", "2029-2030"})
        comboCaseYear.Location = New Point(173, 146)
        comboCaseYear.Name = "comboCaseYear"
        comboCaseYear.Size = New Size(135, 24)
        comboCaseYear.TabIndex = 3
        ' 
        ' status_AbdominalPain
        ' 
        status_AbdominalPain.AutoSize = True
        status_AbdominalPain.BackColor = Color.White
        status_AbdominalPain.Font = New Font("Microsoft Sans Serif", 9.75F)
        status_AbdominalPain.Location = New Point(351, 91)
        status_AbdominalPain.Margin = New Padding(3, 2, 3, 2)
        status_AbdominalPain.Name = "status_AbdominalPain"
        status_AbdominalPain.Size = New Size(15, 14)
        status_AbdominalPain.TabIndex = 24
        status_AbdominalPain.UseVisualStyleBackColor = False
        ' 
        ' status_Allergies
        ' 
        status_Allergies.AutoSize = True
        status_Allergies.BackColor = Color.White
        status_Allergies.Font = New Font("Microsoft Sans Serif", 9.75F)
        status_Allergies.Location = New Point(351, 115)
        status_Allergies.Margin = New Padding(3, 2, 3, 2)
        status_Allergies.Name = "status_Allergies"
        status_Allergies.Size = New Size(15, 14)
        status_Allergies.TabIndex = 25
        status_Allergies.UseVisualStyleBackColor = False
        ' 
        ' status_Wounds
        ' 
        status_Wounds.AutoSize = True
        status_Wounds.BackColor = Color.White
        status_Wounds.Font = New Font("Microsoft Sans Serif", 9.75F)
        status_Wounds.Location = New Point(351, 294)
        status_Wounds.Margin = New Padding(3, 2, 3, 2)
        status_Wounds.Name = "status_Wounds"
        status_Wounds.Size = New Size(15, 14)
        status_Wounds.TabIndex = 33
        status_Wounds.UseVisualStyleBackColor = False
        ' 
        ' status_Colds
        ' 
        status_Colds.AutoSize = True
        status_Colds.BackColor = Color.White
        status_Colds.Font = New Font("Microsoft Sans Serif", 9.75F)
        status_Colds.Location = New Point(351, 138)
        status_Colds.Margin = New Padding(3, 2, 3, 2)
        status_Colds.Name = "status_Colds"
        status_Colds.Size = New Size(15, 14)
        status_Colds.TabIndex = 26
        status_Colds.UseVisualStyleBackColor = False
        ' 
        ' status_Toothache
        ' 
        status_Toothache.AutoSize = True
        status_Toothache.BackColor = Color.White
        status_Toothache.Font = New Font("Microsoft Sans Serif", 9.75F)
        status_Toothache.Location = New Point(351, 272)
        status_Toothache.Margin = New Padding(3, 2, 3, 2)
        status_Toothache.Name = "status_Toothache"
        status_Toothache.Size = New Size(15, 14)
        status_Toothache.TabIndex = 32
        status_Toothache.UseVisualStyleBackColor = False
        ' 
        ' status_Headache
        ' 
        status_Headache.AutoSize = True
        status_Headache.BackColor = Color.White
        status_Headache.Font = New Font("Microsoft Sans Serif", 9.75F)
        status_Headache.Location = New Point(351, 250)
        status_Headache.Margin = New Padding(3, 2, 3, 2)
        status_Headache.Name = "status_Headache"
        status_Headache.Size = New Size(15, 14)
        status_Headache.TabIndex = 31
        status_Headache.UseVisualStyleBackColor = False
        ' 
        ' status_Dysmenorrhea
        ' 
        status_Dysmenorrhea.AutoSize = True
        status_Dysmenorrhea.BackColor = Color.White
        status_Dysmenorrhea.Font = New Font("Microsoft Sans Serif", 9.75F)
        status_Dysmenorrhea.Location = New Point(351, 205)
        status_Dysmenorrhea.Margin = New Padding(3, 2, 3, 2)
        status_Dysmenorrhea.Name = "status_Dysmenorrhea"
        status_Dysmenorrhea.Size = New Size(15, 14)
        status_Dysmenorrhea.TabIndex = 29
        status_Dysmenorrhea.UseVisualStyleBackColor = False
        ' 
        ' status_fever
        ' 
        status_fever.AutoSize = True
        status_fever.BackColor = Color.White
        status_fever.Font = New Font("Microsoft Sans Serif", 9.75F)
        status_fever.Location = New Point(351, 228)
        status_fever.Margin = New Padding(3, 2, 3, 2)
        status_fever.Name = "status_fever"
        status_fever.Size = New Size(15, 14)
        status_fever.TabIndex = 30
        status_fever.UseVisualStyleBackColor = False
        ' 
        ' status_DifficultyOfBreathing
        ' 
        status_DifficultyOfBreathing.AutoSize = True
        status_DifficultyOfBreathing.BackColor = Color.White
        status_DifficultyOfBreathing.Font = New Font("Microsoft Sans Serif", 9.75F)
        status_DifficultyOfBreathing.Location = New Point(351, 183)
        status_DifficultyOfBreathing.Margin = New Padding(3, 2, 3, 2)
        status_DifficultyOfBreathing.Name = "status_DifficultyOfBreathing"
        status_DifficultyOfBreathing.Size = New Size(15, 14)
        status_DifficultyOfBreathing.TabIndex = 28
        status_DifficultyOfBreathing.UseVisualStyleBackColor = False
        ' 
        ' status_Cough
        ' 
        status_Cough.AutoSize = True
        status_Cough.BackColor = Color.White
        status_Cough.Font = New Font("Microsoft Sans Serif", 9.75F)
        status_Cough.Location = New Point(351, 160)
        status_Cough.Margin = New Padding(3, 2, 3, 2)
        status_Cough.Name = "status_Cough"
        status_Cough.Size = New Size(15, 14)
        status_Cough.TabIndex = 27
        status_Cough.UseVisualStyleBackColor = False
        ' 
        ' txtConsultNotes
        ' 
        txtConsultNotes.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtConsultNotes.Location = New Point(591, 113)
        txtConsultNotes.Margin = New Padding(2)
        txtConsultNotes.Name = "txtConsultNotes"
        txtConsultNotes.Size = New Size(139, 49)
        txtConsultNotes.TabIndex = 10
        txtConsultNotes.Text = ""
        ' 
        ' txtTreatment
        ' 
        txtTreatment.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtTreatment.Location = New Point(591, 164)
        txtTreatment.Margin = New Padding(2)
        txtTreatment.Name = "txtTreatment"
        txtTreatment.Size = New Size(139, 49)
        txtTreatment.TabIndex = 11
        txtTreatment.Text = ""
        ' 
        ' txtDiagnosis
        ' 
        txtDiagnosis.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtDiagnosis.Location = New Point(591, 65)
        txtDiagnosis.Margin = New Padding(2)
        txtDiagnosis.Name = "txtDiagnosis"
        txtDiagnosis.Size = New Size(139, 45)
        txtDiagnosis.TabIndex = 9
        txtDiagnosis.Text = ""
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label9.Location = New Point(539, 143)
        Label9.Margin = New Padding(2, 0, 2, 0)
        Label9.Name = "Label9"
        Label9.Size = New Size(49, 16)
        Label9.TabIndex = 19
        Label9.Text = "Notes::"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label8.Location = New Point(516, 194)
        Label8.Margin = New Padding(2, 0, 2, 0)
        Label8.Name = "Label8"
        Label8.Size = New Size(74, 16)
        Label8.TabIndex = 18
        Label8.Text = "Treatment::"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label7.Location = New Point(516, 91)
        Label7.Margin = New Padding(2, 0, 2, 0)
        Label7.Name = "Label7"
        Label7.Size = New Size(74, 16)
        Label7.TabIndex = 17
        Label7.Text = "Diagnosis::"
        ' 
        ' txtBP
        ' 
        txtBP.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtBP.Location = New Point(173, 282)
        txtBP.Margin = New Padding(2)
        txtBP.Name = "txtBP"
        txtBP.Size = New Size(110, 22)
        txtBP.TabIndex = 8
        ' 
        ' txtTemperature
        ' 
        txtTemperature.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtTemperature.Location = New Point(173, 255)
        txtTemperature.Margin = New Padding(2)
        txtTemperature.Name = "txtTemperature"
        txtTemperature.Size = New Size(110, 22)
        txtTemperature.TabIndex = 7
        ' 
        ' txtWeight
        ' 
        txtWeight.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtWeight.Location = New Point(173, 229)
        txtWeight.Margin = New Padding(2)
        txtWeight.Name = "txtWeight"
        txtWeight.Size = New Size(110, 22)
        txtWeight.TabIndex = 6
        ' 
        ' txtHeight
        ' 
        txtHeight.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtHeight.Location = New Point(173, 204)
        txtHeight.Margin = New Padding(2)
        txtHeight.Name = "txtHeight"
        txtHeight.Size = New Size(110, 22)
        txtHeight.TabIndex = 5
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label5.Location = New Point(64, 288)
        Label5.Margin = New Padding(2, 0, 2, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(106, 16)
        Label5.TabIndex = 8
        Label5.Text = "Blood Pressure::"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label4.Location = New Point(80, 260)
        Label4.Margin = New Padding(2, 0, 2, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(91, 16)
        Label4.TabIndex = 8
        Label4.Text = "Temperartue::"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label3.Location = New Point(84, 233)
        Label3.Margin = New Padding(2, 0, 2, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(86, 16)
        Label3.TabIndex = 3
        Label3.Text = "Weight in kg::"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label2.Location = New Point(83, 208)
        Label2.Margin = New Padding(2, 0, 2, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(86, 16)
        Label2.TabIndex = 2
        Label2.Text = "Height in cm::"
        ' 
        ' txtpatientID
        ' 
        txtpatientID.BackColor = Color.Gainsboro
        txtpatientID.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtpatientID.Location = New Point(173, 89)
        txtpatientID.Margin = New Padding(2)
        txtpatientID.Name = "txtpatientID"
        txtpatientID.ReadOnly = True
        txtpatientID.Size = New Size(142, 22)
        txtpatientID.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label1.Location = New Point(109, 94)
        Label1.Margin = New Padding(2, 0, 2, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(64, 16)
        Label1.TabIndex = 0
        Label1.Text = "Patient ID"
        ' 
        ' btn_ClearConsultation
        ' 
        btn_ClearConsultation.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        btn_ClearConsultation.Location = New Point(61, 405)
        btn_ClearConsultation.Margin = New Padding(3, 2, 3, 2)
        btn_ClearConsultation.Name = "btn_ClearConsultation"
        btn_ClearConsultation.Size = New Size(111, 31)
        btn_ClearConsultation.TabIndex = 28
        btn_ClearConsultation.Text = "Clear"
        btn_ClearConsultation.UseVisualStyleBackColor = True
        ' 
        ' btn_DeleteConsultation
        ' 
        btn_DeleteConsultation.Enabled = False
        btn_DeleteConsultation.FlatStyle = FlatStyle.Flat
        btn_DeleteConsultation.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        btn_DeleteConsultation.Location = New Point(182, 405)
        btn_DeleteConsultation.Margin = New Padding(3, 2, 3, 2)
        btn_DeleteConsultation.Name = "btn_DeleteConsultation"
        btn_DeleteConsultation.Size = New Size(111, 31)
        btn_DeleteConsultation.TabIndex = 37
        btn_DeleteConsultation.Text = "Delete"
        btn_DeleteConsultation.UseVisualStyleBackColor = True
        ' 
        ' Consultation
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(Panel1)
        Name = "Consultation"
        Size = New Size(852, 531)
        Panel1.ResumeLayout(False)
        GroupBox1.ResumeLayout(False)
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents btn_ClearConsultation As Button
    Friend WithEvents btn_SaveConsultation As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents Label26 As Label
    Friend WithEvents DateConsult As DateTimePicker
    Friend WithEvents txtExaminedBy As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents comboCaseYear As ComboBox
    Friend WithEvents status_AbdominalPain As CheckBox
    Friend WithEvents status_Allergies As CheckBox
    Friend WithEvents status_Wounds As CheckBox
    Friend WithEvents status_Colds As CheckBox
    Friend WithEvents status_Toothache As CheckBox
    Friend WithEvents status_Headache As CheckBox
    Friend WithEvents status_Dysmenorrhea As CheckBox
    Friend WithEvents status_fever As CheckBox
    Friend WithEvents status_DifficultyOfBreathing As CheckBox
    Friend WithEvents status_Cough As CheckBox
    Friend WithEvents txtConsultNotes As RichTextBox
    Friend WithEvents txtTreatment As RichTextBox
    Friend WithEvents txtDiagnosis As RichTextBox
    Friend WithEvents txtConsultationID As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txtBP As TextBox
    Friend WithEvents txtTemperature As TextBox
    Friend WithEvents txtWeight As TextBox
    Friend WithEvents txtHeight As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtpatientID As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btn_DeleteConsultation As Button
    Friend WithEvents btn_UpdateConsultation As Button
    Friend WithEvents Label20 As Label
    Friend WithEvents Label21 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents btn_Treatment As Button
    Friend WithEvents ComboGradeSec As ComboBox
    Friend WithEvents txt_CaseDetails As RichTextBox
    Friend WithEvents Label24 As Label
    Friend WithEvents ComboSeverity As ComboBox
    Friend WithEvents Label23 As Label
    Friend WithEvents Label25 As Label
    Friend WithEvents btnReferral As Button
    Friend WithEvents Label22 As Label
    Friend WithEvents Label27 As Label

End Class
