<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Dentals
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Dentals))
        Panel1 = New Panel()
        GroupBox1 = New GroupBox()
        lbl_DentalID = New Label()
        GroupBox2 = New GroupBox()
        Label22 = New Label()
        Label12 = New Label()
        Label13 = New Label()
        Label14 = New Label()
        Label15 = New Label()
        Label10 = New Label()
        Label11 = New Label()
        Label9 = New Label()
        Label8 = New Label()
        Label5 = New Label()
        status_YesUrgent = New CheckBox()
        btn_UpdateDental = New Button()
        status_Examination = New CheckBox()
        btn_SaveDental = New Button()
        status_NoChipsCracks = New CheckBox()
        status_WithChipsCracks = New CheckBox()
        status_WithFillingsCrownsBridges = New CheckBox()
        status_NoFillingsCrownsBridges = New CheckBox()
        status_NoDecayCavity = New CheckBox()
        status_WithDecayCavity = New CheckBox()
        Label7 = New Label()
        txt_ExamineBy = New TextBox()
        Label21 = New Label()
        txt_Remarks = New RichTextBox()
        Label4 = New Label()
        Label3 = New Label()
        combo_Grade = New ComboBox()
        Label2 = New Label()
        combo_Entry = New ComboBox()
        txt_DentalID = New TextBox()
        DateDental = New DateTimePicker()
        Label6 = New Label()
        txtpatientID = New TextBox()
        Label1 = New Label()
        btn_ClearDental = New Button()
        btn_DeleteDental = New Button()
        Panel1.SuspendLayout()
        GroupBox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.White
        Panel1.Controls.Add(GroupBox1)
        Panel1.Location = New Point(2, 3)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(838, 531)
        Panel1.TabIndex = 0
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.White
        GroupBox1.Controls.Add(lbl_DentalID)
        GroupBox1.Controls.Add(GroupBox2)
        GroupBox1.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox1.ForeColor = Color.Black
        GroupBox1.Location = New Point(3, 3)
        GroupBox1.Margin = New Padding(3, 2, 3, 2)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Padding = New Padding(3, 2, 3, 2)
        GroupBox1.Size = New Size(835, 515)
        GroupBox1.TabIndex = 22
        GroupBox1.TabStop = False
        GroupBox1.Text = "Dental"
        ' 
        ' lbl_DentalID
        ' 
        lbl_DentalID.AutoSize = True
        lbl_DentalID.Location = New Point(197, 134)
        lbl_DentalID.Name = "lbl_DentalID"
        lbl_DentalID.Size = New Size(0, 20)
        lbl_DentalID.TabIndex = 17
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left
        GroupBox2.BackColor = Color.White
        GroupBox2.Controls.Add(Label22)
        GroupBox2.Controls.Add(Label12)
        GroupBox2.Controls.Add(Label13)
        GroupBox2.Controls.Add(Label14)
        GroupBox2.Controls.Add(Label15)
        GroupBox2.Controls.Add(Label10)
        GroupBox2.Controls.Add(Label11)
        GroupBox2.Controls.Add(Label9)
        GroupBox2.Controls.Add(Label8)
        GroupBox2.Controls.Add(Label5)
        GroupBox2.Controls.Add(status_YesUrgent)
        GroupBox2.Controls.Add(btn_UpdateDental)
        GroupBox2.Controls.Add(status_Examination)
        GroupBox2.Controls.Add(btn_SaveDental)
        GroupBox2.Controls.Add(status_NoChipsCracks)
        GroupBox2.Controls.Add(status_WithChipsCracks)
        GroupBox2.Controls.Add(status_WithFillingsCrownsBridges)
        GroupBox2.Controls.Add(status_NoFillingsCrownsBridges)
        GroupBox2.Controls.Add(status_NoDecayCavity)
        GroupBox2.Controls.Add(status_WithDecayCavity)
        GroupBox2.Controls.Add(Label7)
        GroupBox2.Controls.Add(txt_ExamineBy)
        GroupBox2.Controls.Add(Label21)
        GroupBox2.Controls.Add(txt_Remarks)
        GroupBox2.Controls.Add(Label4)
        GroupBox2.Controls.Add(Label3)
        GroupBox2.Controls.Add(combo_Grade)
        GroupBox2.Controls.Add(Label2)
        GroupBox2.Controls.Add(combo_Entry)
        GroupBox2.Controls.Add(txt_DentalID)
        GroupBox2.Controls.Add(DateDental)
        GroupBox2.Controls.Add(Label6)
        GroupBox2.Controls.Add(txtpatientID)
        GroupBox2.Controls.Add(Label1)
        GroupBox2.Controls.Add(btn_ClearDental)
        GroupBox2.Controls.Add(btn_DeleteDental)
        GroupBox2.Location = New Point(16, 17)
        GroupBox2.Margin = New Padding(3, 2, 3, 2)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Padding = New Padding(3, 2, 3, 2)
        GroupBox2.Size = New Size(1002, 767)
        GroupBox2.TabIndex = 16
        GroupBox2.TabStop = False
        ' 
        ' Label22
        ' 
        Label22.AutoSize = True
        Label22.Font = New Font("Microsoft Sans Serif", 2.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label22.Location = New Point(-16, 322)
        Label22.Margin = New Padding(2, 0, 2, 0)
        Label22.Name = "Label22"
        Label22.Size = New Size(836, 4)
        Label22.TabIndex = 170
        Label22.Text = resources.GetString("Label22.Text")
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label12.Location = New Point(339, 244)
        Label12.Name = "Label12"
        Label12.Size = New Size(154, 16)
        Label12.TabIndex = 79
        Label12.Text = "Need Urgent Treatment::"
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label13.Location = New Point(340, 221)
        Label13.Name = "Label13"
        Label13.Size = New Size(126, 16)
        Label13.TabIndex = 78
        Label13.Text = "No Chips or cracks::"
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label14.Location = New Point(339, 201)
        Label14.Name = "Label14"
        Label14.Size = New Size(134, 16)
        Label14.TabIndex = 77
        Label14.Text = "With Chips or cracks::"
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label15.Location = New Point(340, 179)
        Label15.Name = "Label15"
        Label15.Size = New Size(176, 16)
        Label15.TabIndex = 76
        Label15.Text = "No Fillings, crowns, bridges::"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label10.Location = New Point(339, 159)
        Label10.Name = "Label10"
        Label10.Size = New Size(184, 16)
        Label10.TabIndex = 75
        Label10.Text = "With Fillings, crowns, bridges::"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label11.Location = New Point(340, 137)
        Label11.Name = "Label11"
        Label11.Size = New Size(115, 16)
        Label11.TabIndex = 74
        Label11.Text = "No Decay/Cavity::"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label9.Location = New Point(339, 116)
        Label9.Name = "Label9"
        Label9.Size = New Size(123, 16)
        Label9.TabIndex = 73
        Label9.Text = "With Decay/Cavity::"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label8.Location = New Point(340, 95)
        Label8.Name = "Label8"
        Label8.Size = New Size(86, 16)
        Label8.TabIndex = 72
        Label8.Text = "Examination::"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label5.Location = New Point(88, 70)
        Label5.Name = "Label5"
        Label5.Size = New Size(42, 16)
        Label5.TabIndex = 71
        Label5.Text = "Date::"
        ' 
        ' status_YesUrgent
        ' 
        status_YesUrgent.AutoSize = True
        status_YesUrgent.BackColor = Color.White
        status_YesUrgent.Font = New Font("Microsoft Sans Serif", 10.2F)
        status_YesUrgent.Location = New Point(322, 245)
        status_YesUrgent.Margin = New Padding(3, 2, 3, 2)
        status_YesUrgent.Name = "status_YesUrgent"
        status_YesUrgent.Size = New Size(15, 14)
        status_YesUrgent.TabIndex = 10
        status_YesUrgent.UseVisualStyleBackColor = False
        ' 
        ' btn_UpdateDental
        ' 
        btn_UpdateDental.FlatStyle = FlatStyle.Flat
        btn_UpdateDental.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        btn_UpdateDental.Location = New Point(192, 343)
        btn_UpdateDental.Margin = New Padding(3, 2, 3, 2)
        btn_UpdateDental.Name = "btn_UpdateDental"
        btn_UpdateDental.Size = New Size(111, 31)
        btn_UpdateDental.TabIndex = 16
        btn_UpdateDental.Text = "Update"
        btn_UpdateDental.UseVisualStyleBackColor = True
        ' 
        ' status_Examination
        ' 
        status_Examination.AutoSize = True
        status_Examination.BackColor = Color.White
        status_Examination.Font = New Font("Microsoft Sans Serif", 10.2F)
        status_Examination.Location = New Point(322, 96)
        status_Examination.Margin = New Padding(3, 2, 3, 2)
        status_Examination.Name = "status_Examination"
        status_Examination.Size = New Size(15, 14)
        status_Examination.TabIndex = 3
        status_Examination.UseVisualStyleBackColor = False
        ' 
        ' btn_SaveDental
        ' 
        btn_SaveDental.FlatStyle = FlatStyle.Flat
        btn_SaveDental.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        btn_SaveDental.Location = New Point(75, 343)
        btn_SaveDental.Margin = New Padding(3, 2, 3, 2)
        btn_SaveDental.Name = "btn_SaveDental"
        btn_SaveDental.Size = New Size(111, 31)
        btn_SaveDental.TabIndex = 15
        btn_SaveDental.Text = "Save"
        btn_SaveDental.UseVisualStyleBackColor = True
        ' 
        ' status_NoChipsCracks
        ' 
        status_NoChipsCracks.AutoSize = True
        status_NoChipsCracks.BackColor = Color.White
        status_NoChipsCracks.Font = New Font("Microsoft Sans Serif", 10.2F)
        status_NoChipsCracks.Location = New Point(322, 222)
        status_NoChipsCracks.Margin = New Padding(3, 2, 3, 2)
        status_NoChipsCracks.Name = "status_NoChipsCracks"
        status_NoChipsCracks.Size = New Size(15, 14)
        status_NoChipsCracks.TabIndex = 9
        status_NoChipsCracks.UseVisualStyleBackColor = False
        ' 
        ' status_WithChipsCracks
        ' 
        status_WithChipsCracks.AutoSize = True
        status_WithChipsCracks.BackColor = Color.White
        status_WithChipsCracks.Font = New Font("Microsoft Sans Serif", 10.2F)
        status_WithChipsCracks.Location = New Point(322, 201)
        status_WithChipsCracks.Margin = New Padding(3, 2, 3, 2)
        status_WithChipsCracks.Name = "status_WithChipsCracks"
        status_WithChipsCracks.Size = New Size(15, 14)
        status_WithChipsCracks.TabIndex = 8
        status_WithChipsCracks.UseVisualStyleBackColor = False
        ' 
        ' status_WithFillingsCrownsBridges
        ' 
        status_WithFillingsCrownsBridges.AutoSize = True
        status_WithFillingsCrownsBridges.BackColor = Color.White
        status_WithFillingsCrownsBridges.Font = New Font("Microsoft Sans Serif", 10.2F)
        status_WithFillingsCrownsBridges.Location = New Point(322, 159)
        status_WithFillingsCrownsBridges.Margin = New Padding(3, 2, 3, 2)
        status_WithFillingsCrownsBridges.Name = "status_WithFillingsCrownsBridges"
        status_WithFillingsCrownsBridges.Size = New Size(15, 14)
        status_WithFillingsCrownsBridges.TabIndex = 6
        status_WithFillingsCrownsBridges.UseVisualStyleBackColor = False
        ' 
        ' status_NoFillingsCrownsBridges
        ' 
        status_NoFillingsCrownsBridges.AutoSize = True
        status_NoFillingsCrownsBridges.BackColor = Color.White
        status_NoFillingsCrownsBridges.Font = New Font("Microsoft Sans Serif", 10.2F)
        status_NoFillingsCrownsBridges.Location = New Point(322, 180)
        status_NoFillingsCrownsBridges.Margin = New Padding(3, 2, 3, 2)
        status_NoFillingsCrownsBridges.Name = "status_NoFillingsCrownsBridges"
        status_NoFillingsCrownsBridges.Size = New Size(15, 14)
        status_NoFillingsCrownsBridges.TabIndex = 7
        status_NoFillingsCrownsBridges.UseVisualStyleBackColor = False
        ' 
        ' status_NoDecayCavity
        ' 
        status_NoDecayCavity.AutoSize = True
        status_NoDecayCavity.BackColor = Color.White
        status_NoDecayCavity.Font = New Font("Microsoft Sans Serif", 10.2F)
        status_NoDecayCavity.Location = New Point(322, 138)
        status_NoDecayCavity.Margin = New Padding(3, 2, 3, 2)
        status_NoDecayCavity.Name = "status_NoDecayCavity"
        status_NoDecayCavity.Size = New Size(15, 14)
        status_NoDecayCavity.TabIndex = 5
        status_NoDecayCavity.UseVisualStyleBackColor = False
        ' 
        ' status_WithDecayCavity
        ' 
        status_WithDecayCavity.AutoSize = True
        status_WithDecayCavity.BackColor = Color.White
        status_WithDecayCavity.Font = New Font("Microsoft Sans Serif", 10.2F)
        status_WithDecayCavity.Location = New Point(322, 117)
        status_WithDecayCavity.Margin = New Padding(3, 2, 3, 2)
        status_WithDecayCavity.Name = "status_WithDecayCavity"
        status_WithDecayCavity.Size = New Size(15, 14)
        status_WithDecayCavity.TabIndex = 4
        status_WithDecayCavity.UseVisualStyleBackColor = False
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(288, 66)
        Label7.Name = "Label7"
        Label7.Size = New Size(256, 16)
        Label7.TabIndex = 61
        Label7.Text = "Check the correct tooth assessment:"
        ' 
        ' txt_ExamineBy
        ' 
        txt_ExamineBy.BackColor = Color.Gainsboro
        txt_ExamineBy.Font = New Font("Microsoft Sans Serif", 9.75F)
        txt_ExamineBy.Location = New Point(135, 215)
        txt_ExamineBy.Margin = New Padding(3, 2, 3, 2)
        txt_ExamineBy.Name = "txt_ExamineBy"
        txt_ExamineBy.ReadOnly = True
        txt_ExamineBy.Size = New Size(142, 22)
        txt_ExamineBy.TabIndex = 14
        ' 
        ' Label21
        ' 
        Label21.AutoSize = True
        Label21.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label21.Location = New Point(42, 217)
        Label21.Name = "Label21"
        Label21.Size = New Size(91, 16)
        Label21.TabIndex = 56
        Label21.Text = "Examined by::"
        ' 
        ' txt_Remarks
        ' 
        txt_Remarks.Font = New Font("Microsoft Sans Serif", 9.75F)
        txt_Remarks.Location = New Point(549, 108)
        txt_Remarks.Margin = New Padding(3, 2, 3, 2)
        txt_Remarks.Name = "txt_Remarks"
        txt_Remarks.Size = New Size(173, 130)
        txt_Remarks.TabIndex = 13
        txt_Remarks.Text = ""
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label4.Location = New Point(549, 87)
        Label4.Name = "Label4"
        Label4.Size = New Size(112, 16)
        Label4.TabIndex = 26
        Label4.Text = "Additional Notes::"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label3.Location = New Point(11, 189)
        Label3.Name = "Label3"
        Label3.Size = New Size(120, 16)
        Label3.TabIndex = 20
        Label3.Text = "Educational Level::"
        ' 
        ' combo_Grade
        ' 
        combo_Grade.BackColor = Color.Gainsboro
        combo_Grade.Font = New Font("Microsoft Sans Serif", 9.75F)
        combo_Grade.FormattingEnabled = True
        combo_Grade.Items.AddRange(New Object() {"Kinder", "Highschool", "Senior High"})
        combo_Grade.Location = New Point(134, 185)
        combo_Grade.Margin = New Padding(3, 2, 3, 2)
        combo_Grade.Name = "combo_Grade"
        combo_Grade.Size = New Size(125, 24)
        combo_Grade.TabIndex = 12
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label2.Location = New Point(46, 156)
        Label2.Name = "Label2"
        Label2.Size = New Size(85, 16)
        Label2.TabIndex = 18
        Label2.Text = "Dental Entry::"
        ' 
        ' combo_Entry
        ' 
        combo_Entry.BackColor = Color.Gainsboro
        combo_Entry.Font = New Font("Microsoft Sans Serif", 9.75F)
        combo_Entry.FormattingEnabled = True
        combo_Entry.Items.AddRange(New Object() {"2024-2025", "2025-2026", "2026-2027", "2027-2028", "2028-2029", "2029-2030", "2030-2031", "2031-2032", "2032-2033", "2033-2034", "2034-2035", "2035-2036", "2036-2037", "2037-2038", "2038-2039", "2039-2040"})
        combo_Entry.Location = New Point(134, 154)
        combo_Entry.Margin = New Padding(3, 2, 3, 2)
        combo_Entry.Name = "combo_Entry"
        combo_Entry.Size = New Size(125, 24)
        combo_Entry.TabIndex = 11
        ' 
        ' txt_DentalID
        ' 
        txt_DentalID.BackColor = Color.Gainsboro
        txt_DentalID.Font = New Font("Microsoft Sans Serif", 9.75F)
        txt_DentalID.Location = New Point(132, 94)
        txt_DentalID.Margin = New Padding(3, 2, 3, 2)
        txt_DentalID.Name = "txt_DentalID"
        txt_DentalID.ReadOnly = True
        txt_DentalID.Size = New Size(140, 22)
        txt_DentalID.TabIndex = 0
        ' 
        ' DateDental
        ' 
        DateDental.Font = New Font("Microsoft Sans Serif", 9.75F)
        DateDental.Format = DateTimePickerFormat.Short
        DateDental.Location = New Point(133, 66)
        DateDental.Margin = New Padding(3, 2, 3, 2)
        DateDental.Name = "DateDental"
        DateDental.Size = New Size(89, 22)
        DateDental.TabIndex = 2
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label6.Location = New Point(64, 98)
        Label6.Name = "Label6"
        Label6.Size = New Size(68, 16)
        Label6.TabIndex = 13
        Label6.Text = "Dental ID::"
        ' 
        ' txtpatientID
        ' 
        txtpatientID.BackColor = Color.Gainsboro
        txtpatientID.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtpatientID.Location = New Point(133, 123)
        txtpatientID.Margin = New Padding(3, 2, 3, 2)
        txtpatientID.Name = "txtpatientID"
        txtpatientID.ReadOnly = True
        txtpatientID.Size = New Size(140, 22)
        txtpatientID.TabIndex = 1
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label1.Location = New Point(61, 128)
        Label1.Name = "Label1"
        Label1.Size = New Size(70, 16)
        Label1.TabIndex = 0
        Label1.Text = "Patient ID::"
        ' 
        ' btn_ClearDental
        ' 
        btn_ClearDental.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        btn_ClearDental.Location = New Point(75, 343)
        btn_ClearDental.Margin = New Padding(3, 2, 3, 2)
        btn_ClearDental.Name = "btn_ClearDental"
        btn_ClearDental.Size = New Size(111, 31)
        btn_ClearDental.TabIndex = 24
        btn_ClearDental.Text = "Clear"
        btn_ClearDental.UseVisualStyleBackColor = True
        ' 
        ' btn_DeleteDental
        ' 
        btn_DeleteDental.Enabled = False
        btn_DeleteDental.FlatStyle = FlatStyle.Flat
        btn_DeleteDental.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold)
        btn_DeleteDental.Location = New Point(192, 343)
        btn_DeleteDental.Margin = New Padding(3, 2, 3, 2)
        btn_DeleteDental.Name = "btn_DeleteDental"
        btn_DeleteDental.Size = New Size(111, 31)
        btn_DeleteDental.TabIndex = 17
        btn_DeleteDental.Text = "Delete"
        btn_DeleteDental.UseVisualStyleBackColor = True
        ' 
        ' Dentals
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(Panel1)
        Name = "Dentals"
        Size = New Size(843, 537)
        Panel1.ResumeLayout(False)
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents btn_ClearDental As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lbl_DentalID As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents Label5 As Label
    Friend WithEvents status_YesUrgent As CheckBox
    Friend WithEvents status_Examination As CheckBox
    Friend WithEvents status_NoChipsCracks As CheckBox
    Friend WithEvents status_WithChipsCracks As CheckBox
    Friend WithEvents status_WithFillingsCrownsBridges As CheckBox
    Friend WithEvents status_NoFillingsCrownsBridges As CheckBox
    Friend WithEvents status_NoDecayCavity As CheckBox
    Friend WithEvents status_WithDecayCavity As CheckBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txt_ExamineBy As TextBox
    Friend WithEvents Label21 As Label
    Friend WithEvents txt_Remarks As RichTextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents combo_Grade As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents combo_Entry As ComboBox
    Friend WithEvents txt_DentalID As TextBox
    Friend WithEvents DateDental As DateTimePicker
    Friend WithEvents Label6 As Label
    Friend WithEvents txtpatientID As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btn_UpdateDental As Button
    Friend WithEvents btn_SaveDental As Button
    Friend WithEvents btn_DeleteDental As Button
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label22 As Label

End Class
