<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class AnalysisCommonCase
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(AnalysisCommonCase))
        Panel1 = New Panel()
        Panel10 = New Panel()
        PanelMildModrateSeveree = New Panel()
        Label4 = New Label()
        PanelCasesDetails = New Panel()
        Label3 = New Label()
        PanelCaseName = New Panel()
        PanelMildModrateSevere = New Panel()
        PanelCurrentMonthYear = New Panel()
        btnPrint = New Button()
        comboCases = New ComboBox()
        PictureBox1 = New PictureBox()
        comboBoxYear1 = New ComboBox()
        Panel3 = New Panel()
        Label2 = New Label()
        PictureBox6 = New PictureBox()
        Label24 = New Label()
        Label25 = New Label()
        Label26 = New Label()
        Panel2 = New Panel()
        Label27 = New Label()
        picturebox_Cases = New PictureBox()
        PanelDetails = New Panel()
        Label5 = New Label()
        PanelWeeklyMonthlyAnnualTotalCase = New Panel()
        PanelTotalConsultationStudentMaleFemale = New Panel()
        PanelTotalConsultationEmployeeMaleFemale = New Panel()
        PanelTenCaseWithTotal = New Panel()
        Label1 = New Label()
        PrintPreviewDialog1 = New PrintPreviewDialog()
        PrintDocument1 = New Printing.PrintDocument()
        PrintDialog1 = New PrintDialog()
        Panel1.SuspendLayout()
        Panel10.SuspendLayout()
        PanelMildModrateSeveree.SuspendLayout()
        PanelCasesDetails.SuspendLayout()
        PanelCaseName.SuspendLayout()
        PanelCurrentMonthYear.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        Panel3.SuspendLayout()
        CType(PictureBox6, ComponentModel.ISupportInitialize).BeginInit()
        Panel2.SuspendLayout()
        CType(picturebox_Cases, ComponentModel.ISupportInitialize).BeginInit()
        PanelDetails.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.White
        Panel1.Controls.Add(Panel10)
        Panel1.Location = New Point(3, 3)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1064, 560)
        Panel1.TabIndex = 35
        ' 
        ' Panel10
        ' 
        Panel10.BackColor = Color.White
        Panel10.Controls.Add(PanelMildModrateSeveree)
        Panel10.Controls.Add(PanelCasesDetails)
        Panel10.Controls.Add(PanelCaseName)
        Panel10.Controls.Add(PanelCurrentMonthYear)
        Panel10.Controls.Add(comboCases)
        Panel10.Controls.Add(PictureBox1)
        Panel10.Controls.Add(comboBoxYear1)
        Panel10.Controls.Add(Panel3)
        Panel10.Controls.Add(PictureBox6)
        Panel10.Controls.Add(Label24)
        Panel10.Controls.Add(Label25)
        Panel10.Controls.Add(Label26)
        Panel10.Controls.Add(Panel2)
        Panel10.Controls.Add(picturebox_Cases)
        Panel10.Controls.Add(PanelDetails)
        Panel10.Location = New Point(3, 3)
        Panel10.Name = "Panel10"
        Panel10.Size = New Size(1058, 557)
        Panel10.TabIndex = 42
        ' 
        ' PanelMildModrateSeveree
        ' 
        PanelMildModrateSeveree.BackColor = Color.White
        PanelMildModrateSeveree.Controls.Add(Label4)
        PanelMildModrateSeveree.Location = New Point(657, 103)
        PanelMildModrateSeveree.Name = "PanelMildModrateSeveree"
        PanelMildModrateSeveree.Size = New Size(388, 31)
        PanelMildModrateSeveree.TabIndex = 61
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(7, 26)
        Label4.Name = "Label4"
        Label4.Size = New Size(0, 15)
        Label4.TabIndex = 59
        ' 
        ' PanelCasesDetails
        ' 
        PanelCasesDetails.BackColor = Color.White
        PanelCasesDetails.Controls.Add(Label3)
        PanelCasesDetails.Location = New Point(646, 117)
        PanelCasesDetails.Name = "PanelCasesDetails"
        PanelCasesDetails.Size = New Size(388, 89)
        PanelCasesDetails.TabIndex = 60
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(7, 26)
        Label3.Name = "Label3"
        Label3.Size = New Size(0, 15)
        Label3.TabIndex = 59
        ' 
        ' PanelCaseName
        ' 
        PanelCaseName.BackColor = Color.White
        PanelCaseName.Controls.Add(PanelMildModrateSevere)
        PanelCaseName.Location = New Point(645, 72)
        PanelCaseName.Name = "PanelCaseName"
        PanelCaseName.Size = New Size(392, 28)
        PanelCaseName.TabIndex = 57
        ' 
        ' PanelMildModrateSevere
        ' 
        PanelMildModrateSevere.BackColor = Color.White
        PanelMildModrateSevere.Location = New Point(-1, 35)
        PanelMildModrateSevere.Name = "PanelMildModrateSevere"
        PanelMildModrateSevere.Size = New Size(392, 62)
        PanelMildModrateSevere.TabIndex = 58
        ' 
        ' PanelCurrentMonthYear
        ' 
        PanelCurrentMonthYear.BackColor = Color.White
        PanelCurrentMonthYear.Controls.Add(btnPrint)
        PanelCurrentMonthYear.Location = New Point(642, 31)
        PanelCurrentMonthYear.Name = "PanelCurrentMonthYear"
        PanelCurrentMonthYear.Size = New Size(419, 45)
        PanelCurrentMonthYear.TabIndex = 56
        ' 
        ' btnPrint
        ' 
        btnPrint.BackColor = Color.White
        btnPrint.FlatStyle = FlatStyle.Flat
        btnPrint.Font = New Font("Segoe UI", 9.75F)
        btnPrint.Location = New Point(367, 5)
        btnPrint.Name = "btnPrint"
        btnPrint.Size = New Size(46, 28)
        btnPrint.TabIndex = 59
        btnPrint.Text = "Print"
        btnPrint.UseVisualStyleBackColor = False
        ' 
        ' comboCases
        ' 
        comboCases.BackColor = Color.White
        comboCases.FlatStyle = FlatStyle.Flat
        comboCases.Font = New Font("Segoe UI", 9.75F)
        comboCases.FormattingEnabled = True
        comboCases.ItemHeight = 17
        comboCases.Items.AddRange(New Object() {"Abdominal Pain", "Allergies", "Colds", "Cough", "Difficulty of Breathing", "Dysmenorrhea", "Fever", "Headache", "Toothache", "Wounds"})
        comboCases.Location = New Point(463, 36)
        comboCases.Name = "comboCases"
        comboCases.Size = New Size(123, 25)
        comboCases.TabIndex = 54
        comboCases.Text = "Abdominal Pain"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = Color.Blue
        PictureBox1.Location = New Point(358, 40)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(10, 13)
        PictureBox1.TabIndex = 49
        PictureBox1.TabStop = False
        ' 
        ' comboBoxYear1
        ' 
        comboBoxYear1.BackColor = Color.White
        comboBoxYear1.FlatStyle = FlatStyle.Flat
        comboBoxYear1.Font = New Font("Segoe UI", 9.75F)
        comboBoxYear1.FormattingEnabled = True
        comboBoxYear1.ItemHeight = 17
        comboBoxYear1.Items.AddRange(New Object() {"Empty", "2024-2025", "2025-2026", "2026-2027", "2027-2028", "2028-2029", "2029-2030"})
        comboBoxYear1.Location = New Point(374, 35)
        comboBoxYear1.Name = "comboBoxYear1"
        comboBoxYear1.Size = New Size(83, 25)
        comboBoxYear1.TabIndex = 33
        comboBoxYear1.Text = "2025-2026"
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.White
        Panel3.Controls.Add(Label2)
        Panel3.Location = New Point(2, 32)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(643, 25)
        Panel3.TabIndex = 58
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold)
        Label2.ForeColor = Color.White
        Label2.Location = New Point(4, 9)
        Label2.Name = "Label2"
        Label2.Size = New Size(301, 16)
        Label2.TabIndex = 2
        Label2.Text = "COMMON CASES DURING SCHOOL DAYS"
        Label2.TextAlign = ContentAlignment.TopCenter
        ' 
        ' PictureBox6
        ' 
        PictureBox6.BackColor = Color.SeaShell
        PictureBox6.Image = CType(resources.GetObject("PictureBox6.Image"), Image)
        PictureBox6.Location = New Point(1, 417)
        PictureBox6.Name = "PictureBox6"
        PictureBox6.Size = New Size(644, 154)
        PictureBox6.TabIndex = 53
        PictureBox6.TabStop = False
        ' 
        ' Label24
        ' 
        Label24.AutoSize = True
        Label24.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label24.ForeColor = Color.White
        Label24.Location = New Point(28, 98)
        Label24.Name = "Label24"
        Label24.Size = New Size(0, 30)
        Label24.TabIndex = 27
        Label24.TextAlign = ContentAlignment.TopCenter
        ' 
        ' Label25
        ' 
        Label25.AutoSize = True
        Label25.Font = New Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label25.ForeColor = Color.White
        Label25.Location = New Point(3, 90)
        Label25.Name = "Label25"
        Label25.Size = New Size(0, 40)
        Label25.TabIndex = 3
        ' 
        ' Label26
        ' 
        Label26.AutoSize = True
        Label26.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label26.ForeColor = Color.White
        Label26.Location = New Point(16, 60)
        Label26.Name = "Label26"
        Label26.Size = New Size(0, 30)
        Label26.TabIndex = 26
        Label26.TextAlign = ContentAlignment.TopCenter
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Panel2.Controls.Add(Label27)
        Panel2.Location = New Point(-1, 1)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1062, 30)
        Panel2.TabIndex = 57
        ' 
        ' Label27
        ' 
        Label27.AutoSize = True
        Label27.BackColor = Color.Transparent
        Label27.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label27.ForeColor = Color.White
        Label27.Location = New Point(4, 9)
        Label27.Name = "Label27"
        Label27.Size = New Size(360, 20)
        Label27.TabIndex = 2
        Label27.Text = "COMMON CASES DURING SCHOOL DAYS"
        Label27.TextAlign = ContentAlignment.TopCenter
        ' 
        ' picturebox_Cases
        ' 
        picturebox_Cases.BackColor = Color.White
        picturebox_Cases.Location = New Point(1, 55)
        picturebox_Cases.Name = "picturebox_Cases"
        picturebox_Cases.Size = New Size(644, 384)
        picturebox_Cases.TabIndex = 47
        picturebox_Cases.TabStop = False
        ' 
        ' PanelDetails
        ' 
        PanelDetails.BackColor = Color.White
        PanelDetails.Controls.Add(Label5)
        PanelDetails.Controls.Add(PanelWeeklyMonthlyAnnualTotalCase)
        PanelDetails.Controls.Add(PanelTotalConsultationStudentMaleFemale)
        PanelDetails.Controls.Add(PanelTotalConsultationEmployeeMaleFemale)
        PanelDetails.Controls.Add(PanelTenCaseWithTotal)
        PanelDetails.Controls.Add(Label1)
        PanelDetails.Location = New Point(643, 208)
        PanelDetails.Name = "PanelDetails"
        PanelDetails.Size = New Size(415, 347)
        PanelDetails.TabIndex = 55
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Arial", 8.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(4, 300)
        Label5.Name = "Label5"
        Label5.Size = New Size(392, 42)
        Label5.TabIndex = 64
        Label5.Text = resources.GetString("Label5.Text")
        ' 
        ' PanelWeeklyMonthlyAnnualTotalCase
        ' 
        PanelWeeklyMonthlyAnnualTotalCase.BackColor = Color.White
        PanelWeeklyMonthlyAnnualTotalCase.Location = New Point(2, 229)
        PanelWeeklyMonthlyAnnualTotalCase.Name = "PanelWeeklyMonthlyAnnualTotalCase"
        PanelWeeklyMonthlyAnnualTotalCase.Size = New Size(389, 68)
        PanelWeeklyMonthlyAnnualTotalCase.TabIndex = 63
        ' 
        ' PanelTotalConsultationStudentMaleFemale
        ' 
        PanelTotalConsultationStudentMaleFemale.BackColor = Color.White
        PanelTotalConsultationStudentMaleFemale.Location = New Point(171, 12)
        PanelTotalConsultationStudentMaleFemale.Name = "PanelTotalConsultationStudentMaleFemale"
        PanelTotalConsultationStudentMaleFemale.Size = New Size(222, 122)
        PanelTotalConsultationStudentMaleFemale.TabIndex = 60
        ' 
        ' PanelTotalConsultationEmployeeMaleFemale
        ' 
        PanelTotalConsultationEmployeeMaleFemale.BackColor = Color.White
        PanelTotalConsultationEmployeeMaleFemale.Location = New Point(170, 135)
        PanelTotalConsultationEmployeeMaleFemale.Name = "PanelTotalConsultationEmployeeMaleFemale"
        PanelTotalConsultationEmployeeMaleFemale.Size = New Size(224, 96)
        PanelTotalConsultationEmployeeMaleFemale.TabIndex = 63
        ' 
        ' PanelTenCaseWithTotal
        ' 
        PanelTenCaseWithTotal.BackColor = Color.White
        PanelTenCaseWithTotal.Location = New Point(-2, 2)
        PanelTenCaseWithTotal.Name = "PanelTenCaseWithTotal"
        PanelTenCaseWithTotal.Size = New Size(213, 234)
        PanelTenCaseWithTotal.TabIndex = 59
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 1.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(0, 477)
        Label1.Name = "Label1"
        Label1.Size = New Size(0, 3)
        Label1.TabIndex = 40
        ' 
        ' PrintPreviewDialog1
        ' 
        PrintPreviewDialog1.AutoScrollMargin = New Size(0, 0)
        PrintPreviewDialog1.AutoScrollMinSize = New Size(0, 0)
        PrintPreviewDialog1.ClientSize = New Size(400, 300)
        PrintPreviewDialog1.Enabled = True
        PrintPreviewDialog1.Icon = CType(resources.GetObject("PrintPreviewDialog1.Icon"), Icon)
        PrintPreviewDialog1.Name = "PrintPreviewDialog1"
        PrintPreviewDialog1.Visible = False
        ' 
        ' PrintDocument1
        ' 
        ' 
        ' PrintDialog1
        ' 
        PrintDialog1.UseEXDialog = True
        ' 
        ' AnalysisCommonCase
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(Panel1)
        Name = "AnalysisCommonCase"
        Size = New Size(1064, 563)
        Panel1.ResumeLayout(False)
        Panel10.ResumeLayout(False)
        Panel10.PerformLayout()
        PanelMildModrateSeveree.ResumeLayout(False)
        PanelMildModrateSeveree.PerformLayout()
        PanelCasesDetails.ResumeLayout(False)
        PanelCasesDetails.PerformLayout()
        PanelCaseName.ResumeLayout(False)
        PanelCurrentMonthYear.ResumeLayout(False)
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        CType(PictureBox6, ComponentModel.ISupportInitialize).EndInit()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        CType(picturebox_Cases, ComponentModel.ISupportInitialize).EndInit()
        PanelDetails.ResumeLayout(False)
        PanelDetails.PerformLayout()
        ResumeLayout(False)
    End Sub
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel10 As Panel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents comboBoxYear1 As ComboBox
    Friend WithEvents picturebox_Cases As PictureBox
    Friend WithEvents Label24 As Label
    Friend WithEvents Label25 As Label
    Friend WithEvents Label26 As Label
    Friend WithEvents Label27 As Label
    Friend WithEvents PictureBox6 As PictureBox
    Friend WithEvents PanelDetails As Panel
    Friend WithEvents comboCases As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents lblSchoolYear As Label
    Friend WithEvents PanelCurrentMonthYear As Panel
    Friend WithEvents PanelTenCaseWithTotal As Panel
    Friend WithEvents PanelMildModrateSevere As Panel
    Friend WithEvents PanelCaseName As Panel
    Friend WithEvents PanelTotalConsultationStudentMaleFemale As Panel
    Friend WithEvents PanelTotalConsultationEmployeeMaleFemale As Panel
    Friend WithEvents PanelCasesDetails As Panel
    Friend WithEvents PanelWeeklyMonthlyAnnualTotalCase As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents btnPrint As Button
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents PrintDocument1 As Printing.PrintDocument
    Friend WithEvents PrintDialog1 As PrintDialog
    Friend WithEvents PanelMildModrateSeveree As Panel
    Friend WithEvents Label4 As Label

End Class
