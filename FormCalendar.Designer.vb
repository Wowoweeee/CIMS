<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormCalendar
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormCalendar))
        Panel1 = New Panel()
        Label28 = New Label()
        Label29 = New Label()
        Label33 = New Label()
        RichTextBox1 = New RichTextBox()
        Label32 = New Label()
        btnNotification = New PictureBox()
        TabControl1 = New TabControl()
        TabPage1 = New TabPage()
        TabPage2 = New TabPage()
        Panel2 = New Panel()
        Label16 = New Label()
        Label12 = New Label()
        Label15 = New Label()
        Label17 = New Label()
        Label18 = New Label()
        Label19 = New Label()
        Label20 = New Label()
        Label21 = New Label()
        Label22 = New Label()
        Label23 = New Label()
        Label24 = New Label()
        Label25 = New Label()
        Label26 = New Label()
        Label27 = New Label()
        Label30 = New Label()
        TabPage3 = New TabPage()
        Panel3 = New Panel()
        Label31 = New Label()
        Label11 = New Label()
        Label13 = New Label()
        Label14 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        Label9 = New Label()
        Label10 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        PanelCalendar = New Panel()
        btnCalendarNext = New Button()
        btnCalendarPrevious = New Button()
        PanelClass = New Panel()
        MonthCalendar1 = New MonthCalendar()
        Panel1.SuspendLayout()
        CType(btnNotification, ComponentModel.ISupportInitialize).BeginInit()
        TabControl1.SuspendLayout()
        TabPage1.SuspendLayout()
        TabPage2.SuspendLayout()
        Panel2.SuspendLayout()
        TabPage3.SuspendLayout()
        Panel3.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Panel1.Controls.Add(Label28)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(0, 0)
        Panel1.Margin = New Padding(2)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1017, 68)
        Panel1.TabIndex = 37
        ' 
        ' Label28
        ' 
        Label28.AutoSize = True
        Label28.Font = New Font("Lucida Fax", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label28.ForeColor = Color.White
        Label28.Location = New Point(10, 16)
        Label28.Margin = New Padding(2, 0, 2, 0)
        Label28.Name = "Label28"
        Label28.Size = New Size(391, 32)
        Label28.TabIndex = 10
        Label28.Text = "CALENDAR OF ACTIVITIES"
        ' 
        ' Label29
        ' 
        Label29.AutoSize = True
        Label29.Location = New Point(640, 126)
        Label29.Name = "Label29"
        Label29.Size = New Size(0, 15)
        Label29.TabIndex = 51
        ' 
        ' Label33
        ' 
        Label33.AutoSize = True
        Label33.Font = New Font("Lucida Fax", 15.75F, FontStyle.Bold)
        Label33.Location = New Point(5, 3)
        Label33.Margin = New Padding(2, 0, 2, 0)
        Label33.Name = "Label33"
        Label33.Size = New Size(191, 24)
        Label33.TabIndex = 66
        Label33.Text = "SPECIAL EVENTS"
        ' 
        ' RichTextBox1
        ' 
        RichTextBox1.BorderStyle = BorderStyle.None
        RichTextBox1.Location = New Point(6, 30)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.Size = New Size(532, 372)
        RichTextBox1.TabIndex = 76
        RichTextBox1.Text = ""
        ' 
        ' Label32
        ' 
        Label32.AutoSize = True
        Label32.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label32.Location = New Point(8, 392)
        Label32.Name = "Label32"
        Label32.Size = New Size(130, 20)
        Label32.TabIndex = 77
        Label32.Text = "Add Events Above"
        ' 
        ' btnNotification
        ' 
        btnNotification.Image = CType(resources.GetObject("btnNotification.Image"), Image)
        btnNotification.Location = New Point(660, 3)
        btnNotification.Name = "btnNotification"
        btnNotification.Size = New Size(100, 50)
        btnNotification.SizeMode = PictureBoxSizeMode.Zoom
        btnNotification.TabIndex = 11
        btnNotification.TabStop = False
        ' 
        ' TabControl1
        ' 
        TabControl1.Appearance = TabAppearance.FlatButtons
        TabControl1.Controls.Add(TabPage1)
        TabControl1.Controls.Add(TabPage2)
        TabControl1.Controls.Add(TabPage3)
        TabControl1.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TabControl1.Location = New Point(576, 73)
        TabControl1.Name = "TabControl1"
        TabControl1.Padding = New Point(10, 6)
        TabControl1.SelectedIndex = 0
        TabControl1.Size = New Size(441, 455)
        TabControl1.TabIndex = 78
        ' 
        ' TabPage1
        ' 
        TabPage1.BackColor = Color.White
        TabPage1.Controls.Add(Label33)
        TabPage1.Controls.Add(Label32)
        TabPage1.Controls.Add(RichTextBox1)
        TabPage1.Controls.Add(MonthCalendar1)
        TabPage1.Location = New Point(4, 35)
        TabPage1.Name = "TabPage1"
        TabPage1.Padding = New Padding(3)
        TabPage1.Size = New Size(433, 416)
        TabPage1.TabIndex = 0
        TabPage1.Text = "Events"
        ' 
        ' TabPage2
        ' 
        TabPage2.Controls.Add(Panel2)
        TabPage2.Location = New Point(4, 35)
        TabPage2.Name = "TabPage2"
        TabPage2.Padding = New Padding(3)
        TabPage2.Size = New Size(433, 416)
        TabPage2.TabIndex = 1
        TabPage2.Text = "Services"
        TabPage2.UseVisualStyleBackColor = True
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.White
        Panel2.Controls.Add(Label16)
        Panel2.Controls.Add(btnNotification)
        Panel2.Controls.Add(Label12)
        Panel2.Controls.Add(Label15)
        Panel2.Controls.Add(Label17)
        Panel2.Controls.Add(Label18)
        Panel2.Controls.Add(Label19)
        Panel2.Controls.Add(Label20)
        Panel2.Controls.Add(Label21)
        Panel2.Controls.Add(Label22)
        Panel2.Controls.Add(Label23)
        Panel2.Controls.Add(Label24)
        Panel2.Controls.Add(Label25)
        Panel2.Controls.Add(Label26)
        Panel2.Controls.Add(Label27)
        Panel2.Controls.Add(Label30)
        Panel2.Location = New Point(6, 6)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(770, 411)
        Panel2.TabIndex = 78
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Font = New Font("Lucida Fax", 15.75F, FontStyle.Bold)
        Label16.Location = New Point(23, 14)
        Label16.Margin = New Padding(2, 0, 2, 0)
        Label16.Name = "Label16"
        Label16.Size = New Size(113, 24)
        Label16.TabIndex = 80
        Label16.Text = "SERVICES"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Location = New Point(51, 338)
        Label12.Name = "Label12"
        Label12.Size = New Size(114, 17)
        Label12.TabIndex = 94
        Label12.Text = "• Emergency Drills"
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        Label15.Location = New Point(40, 321)
        Label15.Name = "Label15"
        Label15.Size = New Size(158, 17)
        Label15.TabIndex = 93
        Label15.Text = "Unannounced/ Annually"
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.Location = New Point(51, 62)
        Label17.Name = "Label17"
        Label17.Size = New Size(132, 17)
        Label17.TabIndex = 92
        Label17.Text = "• Health Assessments"
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.Location = New Point(48, 296)
        Label18.Name = "Label18"
        Label18.Size = New Size(145, 17)
        Label18.TabIndex = 91
        Label18.Text = "• First Aid Management" & vbLf
        ' 
        ' Label19
        ' 
        Label19.AutoSize = True
        Label19.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        Label19.Location = New Point(37, 277)
        Label19.Name = "Label19"
        Label19.Size = New Size(270, 17)
        Label19.TabIndex = 90
        Label19.Text = "When necessary/ During Emergency Cases" & vbLf
        ' 
        ' Label20
        ' 
        Label20.AutoSize = True
        Label20.Location = New Point(51, 255)
        Label20.Name = "Label20"
        Label20.Size = New Size(115, 17)
        Label20.TabIndex = 89
        Label20.Text = "• Health Education" & vbLf
        ' 
        ' Label21
        ' 
        Label21.AutoSize = True
        Label21.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        Label21.Location = New Point(36, 238)
        Label21.Name = "Label21"
        Label21.Size = New Size(66, 17)
        Label21.TabIndex = 88
        Label21.Text = "Quarterly"
        ' 
        ' Label22
        ' 
        Label22.AutoSize = True
        Label22.Location = New Point(48, 218)
        Label22.Name = "Label22"
        Label22.Size = New Size(180, 17)
        Label22.TabIndex = 87
        Label22.Text = "• Rapid Classroom Inspection" & vbLf
        ' 
        ' Label23
        ' 
        Label23.AutoSize = True
        Label23.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        Label23.Location = New Point(36, 181)
        Label23.Name = "Label23"
        Label23.Size = New Size(365, 34)
        Label23.TabIndex = 86
        Label23.Text = "Done after a long vacation, between health examination, " & vbCrLf & "or when there is an impending or" & vbCrLf
        ' 
        ' Label24
        ' 
        Label24.AutoSize = True
        Label24.Location = New Point(51, 156)
        Label24.Name = "Label24"
        Label24.Size = New Size(97, 17)
        Label24.TabIndex = 85
        Label24.Text = "• Vision Testing" & vbLf
        ' 
        ' Label25
        ' 
        Label25.AutoSize = True
        Label25.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        Label25.Location = New Point(36, 135)
        Label25.Name = "Label25"
        Label25.Size = New Size(372, 17)
        Label25.TabIndex = 84
        Label25.Text = "Once a year, preferably at the beginning of the school year" & vbLf
        ' 
        ' Label26
        ' 
        Label26.AutoSize = True
        Label26.Location = New Point(51, 108)
        Label26.Name = "Label26"
        Label26.Size = New Size(209, 17)
        Label26.TabIndex = 83
        Label26.Text = "• Height and Weight Measurement"
        ' 
        ' Label27
        ' 
        Label27.AutoSize = True
        Label27.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        Label27.Location = New Point(36, 88)
        Label27.Name = "Label27"
        Label27.Size = New Size(216, 17)
        Label27.TabIndex = 82
        Label27.Text = "Beginning and end of school year"
        ' 
        ' Label30
        ' 
        Label30.AutoSize = True
        Label30.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        Label30.Location = New Point(36, 44)
        Label30.Name = "Label30"
        Label30.Size = New Size(80, 17)
        Label30.TabIndex = 81
        Label30.Text = "Once a Year"
        ' 
        ' TabPage3
        ' 
        TabPage3.Controls.Add(Panel3)
        TabPage3.Location = New Point(4, 35)
        TabPage3.Name = "TabPage3"
        TabPage3.Padding = New Padding(3)
        TabPage3.Size = New Size(433, 416)
        TabPage3.TabIndex = 2
        TabPage3.Text = "Accomplishment"
        TabPage3.UseVisualStyleBackColor = True
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.White
        Panel3.Controls.Add(Label31)
        Panel3.Controls.Add(Label11)
        Panel3.Controls.Add(Label13)
        Panel3.Controls.Add(Label14)
        Panel3.Controls.Add(Label7)
        Panel3.Controls.Add(Label8)
        Panel3.Controls.Add(Label9)
        Panel3.Controls.Add(Label10)
        Panel3.Controls.Add(Label5)
        Panel3.Controls.Add(Label6)
        Panel3.Controls.Add(Label3)
        Panel3.Controls.Add(Label4)
        Panel3.Controls.Add(Label2)
        Panel3.Controls.Add(Label1)
        Panel3.Location = New Point(6, 6)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(421, 418)
        Panel3.TabIndex = 0
        ' 
        ' Label31
        ' 
        Label31.AutoSize = True
        Label31.Font = New Font("Lucida Fax", 15.75F, FontStyle.Bold)
        Label31.Location = New Point(16, 13)
        Label31.Margin = New Padding(2, 0, 2, 0)
        Label31.Name = "Label31"
        Label31.Size = New Size(230, 24)
        Label31.TabIndex = 93
        Label31.Text = "ACCOMPLISHMENTS"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Location = New Point(54, 81)
        Label11.Name = "Label11"
        Label11.Size = New Size(278, 17)
        Label11.TabIndex = 92
        Label11.Text = "• Mo-Reach-Out (in partnership with Teachers)" & vbLf
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Location = New Point(54, 334)
        Label13.Name = "Label13"
        Label13.Size = New Size(192, 17)
        Label13.TabIndex = 91
        Label13.Text = "• Fill in the BOX ""Human Blingo"""
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        Label14.Location = New Point(39, 316)
        Label14.Name = "Label14"
        Label14.Size = New Size(188, 34)
        Label14.TabIndex = 90
        Label14.Text = "Every before Summative Test" & vbCrLf & vbCrLf
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(54, 292)
        Label7.Name = "Label7"
        Label7.Size = New Size(143, 17)
        Label7.TabIndex = 89
        Label7.Text = "• Message in the Bottle" & vbLf
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        Label8.Location = New Point(39, 274)
        Label8.Name = "Label8"
        Label8.Size = New Size(95, 34)
        Label8.TabIndex = 88
        Label8.Text = "Once a Month" & vbLf & vbLf
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(57, 235)
        Label9.Name = "Label9"
        Label9.Size = New Size(388, 34)
        Label9.TabIndex = 87
        Label9.Text = "• #BonXAI(in partnership with campus ministry and stakeholders) " & vbCrLf & "Online Platform" & vbCrLf
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        Label10.Location = New Point(42, 217)
        Label10.Name = "Label10"
        Label10.Size = New Size(84, 34)
        Label10.TabIndex = 86
        Label10.Text = "Every Friday" & vbLf & vbLf
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(54, 176)
        Label5.Name = "Label5"
        Label5.Size = New Size(363, 34)
        Label5.TabIndex = 85
        Label5.Text = "• Monitoring and Health Education During Quarantine Period" & vbCrLf & "• Mental Health Program (Pagduyog Projects)"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        Label6.Location = New Point(39, 155)
        Label6.Name = "Label6"
        Label6.Size = New Size(110, 34)
        Label6.TabIndex = 84
        Label6.Text = "When Necessary" & vbLf & vbLf
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(54, 128)
        Label3.Name = "Label3"
        Label3.Size = New Size(202, 17)
        Label3.TabIndex = 83
        Label3.Text = "• BMI and Vital Signs  Monitoring"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        Label4.Location = New Point(39, 108)
        Label4.Name = "Label4"
        Label4.Size = New Size(95, 17)
        Label4.TabIndex = 82
        Label4.Text = "Once a month"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(54, 66)
        Label2.Name = "Label2"
        Label2.Size = New Size(270, 17)
        Label2.TabIndex = 81
        Label2.Text = "• Mental Health Program(Pagduyog Projects)"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        Label1.Location = New Point(39, 46)
        Label1.Name = "Label1"
        Label1.Size = New Size(85, 17)
        Label1.TabIndex = 80
        Label1.Text = "Once a week"
        ' 
        ' PanelCalendar
        ' 
        PanelCalendar.Location = New Point(8, 225)
        PanelCalendar.Name = "PanelCalendar"
        PanelCalendar.Size = New Size(562, 419)
        PanelCalendar.TabIndex = 79
        ' 
        ' btnCalendarNext
        ' 
        btnCalendarNext.FlatStyle = FlatStyle.Flat
        btnCalendarNext.Font = New Font("Segoe UI", 11.25F)
        btnCalendarNext.Location = New Point(484, 646)
        btnCalendarNext.Name = "btnCalendarNext"
        btnCalendarNext.Size = New Size(85, 31)
        btnCalendarNext.TabIndex = 80
        btnCalendarNext.Text = "Next"
        btnCalendarNext.UseVisualStyleBackColor = True
        ' 
        ' btnCalendarPrevious
        ' 
        btnCalendarPrevious.FlatStyle = FlatStyle.Flat
        btnCalendarPrevious.Font = New Font("Segoe UI", 11.25F)
        btnCalendarPrevious.Location = New Point(8, 646)
        btnCalendarPrevious.Name = "btnCalendarPrevious"
        btnCalendarPrevious.Size = New Size(75, 31)
        btnCalendarPrevious.TabIndex = 81
        btnCalendarPrevious.Text = "Previous"
        btnCalendarPrevious.UseVisualStyleBackColor = True
        ' 
        ' PanelClass
        ' 
        PanelClass.Location = New Point(8, 73)
        PanelClass.Name = "PanelClass"
        PanelClass.Size = New Size(561, 146)
        PanelClass.TabIndex = 82
        ' 
        ' MonthCalendar1
        ' 
        MonthCalendar1.Location = New Point(60, 134)
        MonthCalendar1.Name = "MonthCalendar1"
        MonthCalendar1.TabIndex = 83
        ' 
        ' FormCalendar
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1017, 700)
        Controls.Add(PanelClass)
        Controls.Add(btnCalendarPrevious)
        Controls.Add(PanelCalendar)
        Controls.Add(TabControl1)
        Controls.Add(btnCalendarNext)
        Controls.Add(Label29)
        Controls.Add(Panel1)
        Name = "FormCalendar"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FormCalendar"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(btnNotification, ComponentModel.ISupportInitialize).EndInit()
        TabControl1.ResumeLayout(False)
        TabPage1.ResumeLayout(False)
        TabPage1.PerformLayout()
        TabPage2.ResumeLayout(False)
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        TabPage3.ResumeLayout(False)
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label28 As Label
    Friend WithEvents Label29 As Label
    Friend WithEvents Label33 As Label
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents Label32 As Label
    Friend WithEvents btnNotification As PictureBox
    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label16 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents Label20 As Label
    Friend WithEvents Label21 As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents Label23 As Label
    Friend WithEvents Label24 As Label
    Friend WithEvents Label25 As Label
    Friend WithEvents Label26 As Label
    Friend WithEvents Label27 As Label
    Friend WithEvents Label30 As Label
    Friend WithEvents PanelCalendar As Panel
    Friend WithEvents btnCalendarNext As Button
    Friend WithEvents btnCalendarPrevious As Button
    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label31 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents PanelClass As Panel
    Friend WithEvents MonthCalendar1 As MonthCalendar
End Class
