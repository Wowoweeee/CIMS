<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Referral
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Referral))
        btn_UpdateReferral = New Button()
        GroupBox1 = New GroupBox()
        Panel2 = New Panel()
        Label22 = New Label()
        combo_Gender = New ComboBox()
        Label18 = New Label()
        Label19 = New Label()
        Label17 = New Label()
        Label16 = New Label()
        Label15 = New Label()
        txt_Age = New TextBox()
        btn_SaveReferral = New Button()
        Label14 = New Label()
        txt_Nurse = New TextBox()
        Label12 = New Label()
        txt_PatientName = New TextBox()
        Label13 = New Label()
        Label11 = New Label()
        UserID = New TextBox()
        txt_Remarks = New RichTextBox()
        Label9 = New Label()
        txt_Others = New RichTextBox()
        Label4 = New Label()
        date_DateDiscomposition = New DateTimePicker()
        Label3 = New Label()
        status_NotAccepted = New CheckBox()
        status_HospitalAdmission = New CheckBox()
        status_ERTreatment = New CheckBox()
        Label7 = New Label()
        status_OPDTreatment = New CheckBox()
        txt_For = New RichTextBox()
        txtConsultationID = New TextBox()
        Label10 = New Label()
        txt_Impression = New RichTextBox()
        txtPatientID = New TextBox()
        Label2 = New Label()
        txt_ReferralID = New TextBox()
        Label21 = New Label()
        Label5 = New Label()
        Label1 = New Label()
        Label23 = New Label()
        date_ReferralDate = New DateTimePicker()
        txt_ChiefComplaint = New RichTextBox()
        Label8 = New Label()
        btn_ClearReferral = New Button()
        btn_DeleteReferral = New Button()
        GroupBox1.SuspendLayout()
        Panel2.SuspendLayout()
        SuspendLayout()
        ' 
        ' btn_UpdateReferral
        ' 
        btn_UpdateReferral.BackColor = Color.Transparent
        btn_UpdateReferral.FlatStyle = FlatStyle.Flat
        btn_UpdateReferral.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        btn_UpdateReferral.Location = New Point(208, 367)
        btn_UpdateReferral.Name = "btn_UpdateReferral"
        btn_UpdateReferral.Size = New Size(111, 31)
        btn_UpdateReferral.TabIndex = 21
        btn_UpdateReferral.Text = "Update"
        btn_UpdateReferral.UseVisualStyleBackColor = False
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.White
        GroupBox1.Controls.Add(Panel2)
        GroupBox1.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox1.Location = New Point(3, 2)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(770, 554)
        GroupBox1.TabIndex = 142
        GroupBox1.TabStop = False
        GroupBox1.Text = "Referral"
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.White
        Panel2.Controls.Add(Label22)
        Panel2.Controls.Add(combo_Gender)
        Panel2.Controls.Add(Label18)
        Panel2.Controls.Add(Label19)
        Panel2.Controls.Add(Label17)
        Panel2.Controls.Add(Label16)
        Panel2.Controls.Add(btn_UpdateReferral)
        Panel2.Controls.Add(Label15)
        Panel2.Controls.Add(txt_Age)
        Panel2.Controls.Add(btn_SaveReferral)
        Panel2.Controls.Add(Label14)
        Panel2.Controls.Add(txt_Nurse)
        Panel2.Controls.Add(Label12)
        Panel2.Controls.Add(txt_PatientName)
        Panel2.Controls.Add(Label13)
        Panel2.Controls.Add(Label11)
        Panel2.Controls.Add(UserID)
        Panel2.Controls.Add(txt_Remarks)
        Panel2.Controls.Add(Label9)
        Panel2.Controls.Add(txt_Others)
        Panel2.Controls.Add(Label4)
        Panel2.Controls.Add(date_DateDiscomposition)
        Panel2.Controls.Add(Label3)
        Panel2.Controls.Add(status_NotAccepted)
        Panel2.Controls.Add(status_HospitalAdmission)
        Panel2.Controls.Add(status_ERTreatment)
        Panel2.Controls.Add(Label7)
        Panel2.Controls.Add(status_OPDTreatment)
        Panel2.Controls.Add(txt_For)
        Panel2.Controls.Add(txtConsultationID)
        Panel2.Controls.Add(Label10)
        Panel2.Controls.Add(txt_Impression)
        Panel2.Controls.Add(txtPatientID)
        Panel2.Controls.Add(Label2)
        Panel2.Controls.Add(txt_ReferralID)
        Panel2.Controls.Add(Label21)
        Panel2.Controls.Add(Label5)
        Panel2.Controls.Add(Label1)
        Panel2.Controls.Add(Label23)
        Panel2.Controls.Add(date_ReferralDate)
        Panel2.Controls.Add(txt_ChiefComplaint)
        Panel2.Controls.Add(Label8)
        Panel2.Controls.Add(btn_ClearReferral)
        Panel2.Controls.Add(btn_DeleteReferral)
        Panel2.Location = New Point(6, 18)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1012, 536)
        Panel2.TabIndex = 135
        ' 
        ' Label22
        ' 
        Label22.AutoSize = True
        Label22.Font = New Font("Microsoft Sans Serif", 2.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label22.Location = New Point(8, 350)
        Label22.Margin = New Padding(2, 0, 2, 0)
        Label22.Name = "Label22"
        Label22.Size = New Size(836, 4)
        Label22.TabIndex = 169
        Label22.Text = resources.GetString("Label22.Text")
        ' 
        ' combo_Gender
        ' 
        combo_Gender.BackColor = Color.Gainsboro
        combo_Gender.Font = New Font("Microsoft Sans Serif", 9.75F)
        combo_Gender.FormattingEnabled = True
        combo_Gender.Items.AddRange(New Object() {"Male", "Female"})
        combo_Gender.Location = New Point(101, 167)
        combo_Gender.Name = "combo_Gender"
        combo_Gender.Size = New Size(102, 24)
        combo_Gender.TabIndex = 8
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.BackColor = Color.Transparent
        Label18.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label18.ForeColor = Color.Black
        Label18.Location = New Point(48, 309)
        Label18.Name = "Label18"
        Label18.Size = New Size(96, 16)
        Label18.TabIndex = 167
        Label18.Text = "ER Treatment::"
        ' 
        ' Label19
        ' 
        Label19.AutoSize = True
        Label19.BackColor = Color.Transparent
        Label19.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label19.ForeColor = Color.Black
        Label19.Location = New Point(48, 285)
        Label19.Name = "Label19"
        Label19.Size = New Size(106, 16)
        Label19.TabIndex = 166
        Label19.Text = "OPD Treatment::"
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.BackColor = Color.Transparent
        Label17.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label17.ForeColor = Color.Black
        Label17.Location = New Point(49, 264)
        Label17.Name = "Label17"
        Label17.Size = New Size(129, 16)
        Label17.TabIndex = 165
        Label17.Text = "Hospital Admission::"
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.BackColor = Color.Transparent
        Label16.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label16.ForeColor = Color.Black
        Label16.Location = New Point(51, 240)
        Label16.Name = "Label16"
        Label16.Size = New Size(95, 16)
        Label16.TabIndex = 164
        Label16.Text = "Not Accepted::"
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.BackColor = Color.Transparent
        Label15.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label15.ForeColor = Color.Black
        Label15.Location = New Point(39, 171)
        Label15.Name = "Label15"
        Label15.Size = New Size(58, 16)
        Label15.TabIndex = 163
        Label15.Text = "Gender::"
        ' 
        ' txt_Age
        ' 
        txt_Age.BackColor = Color.Gainsboro
        txt_Age.Font = New Font("Microsoft Sans Serif", 9.75F)
        txt_Age.Location = New Point(101, 138)
        txt_Age.Name = "txt_Age"
        txt_Age.Size = New Size(103, 22)
        txt_Age.TabIndex = 7
        ' 
        ' btn_SaveReferral
        ' 
        btn_SaveReferral.BackColor = Color.Transparent
        btn_SaveReferral.FlatStyle = FlatStyle.Flat
        btn_SaveReferral.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        btn_SaveReferral.Location = New Point(91, 367)
        btn_SaveReferral.Name = "btn_SaveReferral"
        btn_SaveReferral.Size = New Size(111, 31)
        btn_SaveReferral.TabIndex = 20
        btn_SaveReferral.Text = "Save"
        btn_SaveReferral.UseVisualStyleBackColor = False
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.BackColor = Color.Transparent
        Label14.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label14.ForeColor = Color.Black
        Label14.Location = New Point(61, 144)
        Label14.Name = "Label14"
        Label14.Size = New Size(38, 16)
        Label14.TabIndex = 161
        Label14.Text = "Age::"
        ' 
        ' txt_Nurse
        ' 
        txt_Nurse.BackColor = Color.Gainsboro
        txt_Nurse.Font = New Font("Microsoft Sans Serif", 9.75F)
        txt_Nurse.Location = New Point(455, 309)
        txt_Nurse.Name = "txt_Nurse"
        txt_Nurse.Size = New Size(192, 22)
        txt_Nurse.TabIndex = 19
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.BackColor = Color.Transparent
        Label12.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label12.ForeColor = Color.Black
        Label12.Location = New Point(453, 291)
        Label12.Name = "Label12"
        Label12.Size = New Size(49, 16)
        Label12.TabIndex = 159
        Label12.Text = "Nurse::"
        ' 
        ' txt_PatientName
        ' 
        txt_PatientName.BackColor = Color.Gainsboro
        txt_PatientName.Font = New Font("Microsoft Sans Serif", 9.75F)
        txt_PatientName.Location = New Point(101, 111)
        txt_PatientName.Name = "txt_PatientName"
        txt_PatientName.Size = New Size(103, 22)
        txt_PatientName.TabIndex = 6
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.BackColor = Color.Transparent
        Label13.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label13.ForeColor = Color.Black
        Label13.Location = New Point(8, 114)
        Label13.Name = "Label13"
        Label13.Size = New Size(94, 16)
        Label13.TabIndex = 157
        Label13.Text = "Patient Name::"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.BackColor = Color.Transparent
        Label11.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label11.ForeColor = Color.Black
        Label11.Location = New Point(455, 14)
        Label11.Name = "Label11"
        Label11.Size = New Size(58, 16)
        Label11.TabIndex = 155
        Label11.Text = "User ID::"
        ' 
        ' UserID
        ' 
        UserID.BackColor = Color.Gainsboro
        UserID.Font = New Font("Microsoft Sans Serif", 9.75F)
        UserID.Location = New Point(517, 11)
        UserID.Name = "UserID"
        UserID.Size = New Size(154, 22)
        UserID.TabIndex = 3
        ' 
        ' txt_Remarks
        ' 
        txt_Remarks.Font = New Font("Microsoft Sans Serif", 9.75F)
        txt_Remarks.Location = New Point(453, 197)
        txt_Remarks.Name = "txt_Remarks"
        txt_Remarks.Size = New Size(234, 62)
        txt_Remarks.TabIndex = 18
        txt_Remarks.Text = ""
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.BackColor = Color.Transparent
        Label9.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label9.ForeColor = Color.Black
        Label9.Location = New Point(453, 181)
        Label9.Name = "Label9"
        Label9.Size = New Size(68, 16)
        Label9.TabIndex = 148
        Label9.Text = "Remarks::"
        ' 
        ' txt_Others
        ' 
        txt_Others.Font = New Font("Microsoft Sans Serif", 9.75F)
        txt_Others.Location = New Point(453, 111)
        txt_Others.Name = "txt_Others"
        txt_Others.Size = New Size(234, 62)
        txt_Others.TabIndex = 17
        txt_Others.Text = ""
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label4.ForeColor = Color.Black
        Label4.Location = New Point(453, 88)
        Label4.Name = "Label4"
        Label4.Size = New Size(52, 16)
        Label4.TabIndex = 149
        Label4.Text = "Others::"
        ' 
        ' date_DateDiscomposition
        ' 
        date_DateDiscomposition.CalendarFont = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        date_DateDiscomposition.Font = New Font("Microsoft Sans Serif", 9.75F)
        date_DateDiscomposition.Format = DateTimePickerFormat.Short
        date_DateDiscomposition.Location = New Point(518, 62)
        date_DateDiscomposition.Name = "date_DateDiscomposition"
        date_DateDiscomposition.Size = New Size(172, 22)
        date_DateDiscomposition.TabIndex = 5
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label3.ForeColor = Color.Black
        Label3.Location = New Point(391, 67)
        Label3.Name = "Label3"
        Label3.Size = New Size(126, 16)
        Label3.TabIndex = 150
        Label3.Text = "Date of Disposition::"
        ' 
        ' status_NotAccepted
        ' 
        status_NotAccepted.AutoSize = True
        status_NotAccepted.BackColor = Color.Transparent
        status_NotAccepted.Font = New Font("Microsoft Sans Serif", 9.75F)
        status_NotAccepted.Location = New Point(33, 242)
        status_NotAccepted.Margin = New Padding(3, 2, 3, 2)
        status_NotAccepted.Name = "status_NotAccepted"
        status_NotAccepted.Size = New Size(15, 14)
        status_NotAccepted.TabIndex = 10
        status_NotAccepted.UseVisualStyleBackColor = False
        ' 
        ' status_HospitalAdmission
        ' 
        status_HospitalAdmission.AutoSize = True
        status_HospitalAdmission.BackColor = Color.Transparent
        status_HospitalAdmission.Font = New Font("Microsoft Sans Serif", 9.75F)
        status_HospitalAdmission.Location = New Point(33, 264)
        status_HospitalAdmission.Margin = New Padding(3, 2, 3, 2)
        status_HospitalAdmission.Name = "status_HospitalAdmission"
        status_HospitalAdmission.Size = New Size(15, 14)
        status_HospitalAdmission.TabIndex = 11
        status_HospitalAdmission.UseVisualStyleBackColor = False
        ' 
        ' status_ERTreatment
        ' 
        status_ERTreatment.AutoSize = True
        status_ERTreatment.BackColor = Color.Transparent
        status_ERTreatment.Font = New Font("Microsoft Sans Serif", 9.75F)
        status_ERTreatment.Location = New Point(33, 309)
        status_ERTreatment.Margin = New Padding(3, 2, 3, 2)
        status_ERTreatment.Name = "status_ERTreatment"
        status_ERTreatment.Size = New Size(15, 14)
        status_ERTreatment.TabIndex = 13
        status_ERTreatment.UseVisualStyleBackColor = False
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.BackColor = Color.Transparent
        Label7.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label7.Location = New Point(35, 213)
        Label7.Name = "Label7"
        Label7.Size = New Size(103, 16)
        Label7.TabIndex = 9
        Label7.Text = "Disposition Slipt"
        ' 
        ' status_OPDTreatment
        ' 
        status_OPDTreatment.AutoSize = True
        status_OPDTreatment.BackColor = Color.Transparent
        status_OPDTreatment.Font = New Font("Microsoft Sans Serif", 9.75F)
        status_OPDTreatment.Location = New Point(33, 286)
        status_OPDTreatment.Margin = New Padding(3, 2, 3, 2)
        status_OPDTreatment.Name = "status_OPDTreatment"
        status_OPDTreatment.Size = New Size(15, 14)
        status_OPDTreatment.TabIndex = 12
        status_OPDTreatment.UseVisualStyleBackColor = False
        ' 
        ' txt_For
        ' 
        txt_For.Font = New Font("Microsoft Sans Serif", 9.75F)
        txt_For.Location = New Point(210, 111)
        txt_For.Name = "txt_For"
        txt_For.Size = New Size(226, 62)
        txt_For.TabIndex = 14
        txt_For.Text = ""
        ' 
        ' txtConsultationID
        ' 
        txtConsultationID.BackColor = Color.Gainsboro
        txtConsultationID.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtConsultationID.Location = New Point(132, 62)
        txtConsultationID.Name = "txtConsultationID"
        txtConsultationID.Size = New Size(154, 22)
        txtConsultationID.TabIndex = 2
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.BackColor = Color.Transparent
        Label10.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label10.ForeColor = Color.Black
        Label10.Location = New Point(27, 65)
        Label10.Name = "Label10"
        Label10.Size = New Size(102, 16)
        Label10.TabIndex = 140
        Label10.Text = "Consultation ID::"
        ' 
        ' txt_Impression
        ' 
        txt_Impression.Font = New Font("Microsoft Sans Serif", 9.75F)
        txt_Impression.Location = New Point(210, 273)
        txt_Impression.Name = "txt_Impression"
        txt_Impression.Size = New Size(226, 62)
        txt_Impression.TabIndex = 16
        txt_Impression.Text = ""
        ' 
        ' txtPatientID
        ' 
        txtPatientID.BackColor = Color.Gainsboro
        txtPatientID.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtPatientID.Location = New Point(132, 37)
        txtPatientID.Name = "txtPatientID"
        txtPatientID.ReadOnly = True
        txtPatientID.Size = New Size(154, 22)
        txtPatientID.TabIndex = 1
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label2.ForeColor = Color.Black
        Label2.Location = New Point(210, 95)
        Label2.Name = "Label2"
        Label2.Size = New Size(33, 16)
        Label2.TabIndex = 133
        Label2.Text = "For::"
        ' 
        ' txt_ReferralID
        ' 
        txt_ReferralID.BackColor = Color.Gainsboro
        txt_ReferralID.Font = New Font("Microsoft Sans Serif", 9.75F)
        txt_ReferralID.Location = New Point(132, 13)
        txt_ReferralID.Name = "txt_ReferralID"
        txt_ReferralID.ReadOnly = True
        txt_ReferralID.Size = New Size(154, 22)
        txt_ReferralID.TabIndex = 0
        ' 
        ' Label21
        ' 
        Label21.AutoSize = True
        Label21.BackColor = Color.Transparent
        Label21.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label21.ForeColor = Color.Black
        Label21.Location = New Point(407, 41)
        Label21.Name = "Label21"
        Label21.Size = New Size(107, 16)
        Label21.TabIndex = 120
        Label21.Text = "Date of Referral::"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label5.ForeColor = Color.Black
        Label5.Location = New Point(60, 40)
        Label5.Name = "Label5"
        Label5.Size = New Size(70, 16)
        Label5.TabIndex = 117
        Label5.Text = "Patient ID::"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label1.ForeColor = Color.Black
        Label1.Location = New Point(209, 257)
        Label1.Name = "Label1"
        Label1.Size = New Size(106, 16)
        Label1.TabIndex = 126
        Label1.Text = "Medical Advice::"
        ' 
        ' Label23
        ' 
        Label23.AutoSize = True
        Label23.BackColor = Color.Transparent
        Label23.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label23.ForeColor = Color.Black
        Label23.Location = New Point(54, 17)
        Label23.Name = "Label23"
        Label23.Size = New Size(77, 16)
        Label23.TabIndex = 121
        Label23.Text = "Referral ID::"
        ' 
        ' date_ReferralDate
        ' 
        date_ReferralDate.CalendarFont = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        date_ReferralDate.Font = New Font("Microsoft Sans Serif", 9.75F)
        date_ReferralDate.Format = DateTimePickerFormat.Short
        date_ReferralDate.Location = New Point(517, 37)
        date_ReferralDate.Name = "date_ReferralDate"
        date_ReferralDate.Size = New Size(172, 22)
        date_ReferralDate.TabIndex = 4
        ' 
        ' txt_ChiefComplaint
        ' 
        txt_ChiefComplaint.Font = New Font("Microsoft Sans Serif", 9.75F)
        txt_ChiefComplaint.Location = New Point(209, 197)
        txt_ChiefComplaint.Name = "txt_ChiefComplaint"
        txt_ChiefComplaint.Size = New Size(227, 62)
        txt_ChiefComplaint.TabIndex = 15
        txt_ChiefComplaint.Text = ""
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.BackColor = Color.Transparent
        Label8.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label8.ForeColor = Color.Black
        Label8.Location = New Point(209, 181)
        Label8.Name = "Label8"
        Label8.Size = New Size(106, 16)
        Label8.TabIndex = 124
        Label8.Text = "Chief Complaint::"
        ' 
        ' btn_ClearReferral
        ' 
        btn_ClearReferral.BackColor = Color.Transparent
        btn_ClearReferral.Font = New Font("Microsoft Sans Serif", 9.75F)
        btn_ClearReferral.Location = New Point(272, 299)
        btn_ClearReferral.Name = "btn_ClearReferral"
        btn_ClearReferral.Size = New Size(111, 31)
        btn_ClearReferral.TabIndex = 141
        btn_ClearReferral.Text = "Clear"
        btn_ClearReferral.UseVisualStyleBackColor = False
        ' 
        ' btn_DeleteReferral
        ' 
        btn_DeleteReferral.BackColor = Color.Transparent
        btn_DeleteReferral.Enabled = False
        btn_DeleteReferral.FlatStyle = FlatStyle.Flat
        btn_DeleteReferral.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        btn_DeleteReferral.Location = New Point(208, 367)
        btn_DeleteReferral.Name = "btn_DeleteReferral"
        btn_DeleteReferral.Size = New Size(111, 31)
        btn_DeleteReferral.TabIndex = 22
        btn_DeleteReferral.Text = "Delete"
        btn_DeleteReferral.UseVisualStyleBackColor = False
        ' 
        ' Referral
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(GroupBox1)
        Name = "Referral"
        Size = New Size(776, 559)
        GroupBox1.ResumeLayout(False)
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents btn_UpdateReferral As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label15 As Label
    Friend WithEvents txt_Age As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents txt_Nurse As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents txt_PatientName As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents UserID As TextBox
    Friend WithEvents txt_Remarks As RichTextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txt_Others As RichTextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents date_DateDiscomposition As DateTimePicker
    Friend WithEvents Label3 As Label
    Friend WithEvents status_NotAccepted As CheckBox
    Friend WithEvents status_HospitalAdmission As CheckBox
    Friend WithEvents status_ERTreatment As CheckBox
    Friend WithEvents Label7 As Label
    Friend WithEvents status_OPDTreatment As CheckBox
    Friend WithEvents txt_For As RichTextBox
    Friend WithEvents txtConsultationID As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents txt_Impression As RichTextBox
    Friend WithEvents txtPatientID As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txt_ReferralID As TextBox
    Friend WithEvents Label21 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label23 As Label
    Friend WithEvents date_ReferralDate As DateTimePicker
    Friend WithEvents txt_ChiefComplaint As RichTextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents btn_ClearReferral As Button
    Friend WithEvents btn_SaveReferral As Button
    Friend WithEvents btn_DeleteReferral As Button
    Friend WithEvents Label18 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents combo_Gender As ComboBox
    Friend WithEvents Label22 As Label

End Class
