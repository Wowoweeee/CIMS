<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class NoOfPatients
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(NoOfPatients))
        Label1 = New Label()
        combo_schoolentry = New ComboBox()
        panelAllTotal = New Panel()
        Label6 = New Label()
        Label5 = New Label()
        TabControl1 = New TabControl()
        TabPage1 = New TabPage()
        Label15 = New Label()
        Label19 = New Label()
        Label4 = New Label()
        TotalDental = New Panel()
        Label8 = New Label()
        Label7 = New Label()
        panelNoteforAll = New Panel()
        PictureBox1 = New PictureBox()
        Label3 = New Label()
        Label2 = New Label()
        Label16 = New Label()
        TotalofReferralMaleFemale = New Panel()
        TotalGettingTreatment = New Panel()
        TotalConsultationMaleFemale = New Panel()
        MaleFemaleTotal = New Panel()
        TabPage2 = New TabPage()
        Label25 = New Label()
        Label31 = New Label()
        Label29 = New Label()
        Label28 = New Label()
        Label23 = New Label()
        Label21 = New Label()
        Label20 = New Label()
        Label13 = New Label()
        PictureBox2 = New PictureBox()
        Label9 = New Label()
        Label12 = New Label()
        Label14 = New Label()
        Label10 = New Label()
        TotalEmployee = New Panel()
        Label11 = New Label()
        EmployeeCommonCases = New Panel()
        Label22 = New Label()
        Label24 = New Label()
        EmployeeDental = New Panel()
        EmployeeTreated = New Panel()
        EmployeeReferred = New Panel()
        EmployeeNoteforAll = New Panel()
        Label18 = New Label()
        Label17 = New Label()
        btnPrint = New Button()
        PrintPreviewDialog1 = New PrintPreviewDialog()
        PrintDocument1 = New Printing.PrintDocument()
        PrintDialog1 = New PrintDialog()
        Label26 = New Label()
        Label27 = New Label()
        Label30 = New Label()
        Label32 = New Label()
        Label33 = New Label()
        panelAllTotal.SuspendLayout()
        TabControl1.SuspendLayout()
        TabPage1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        TabPage2.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        EmployeeCommonCases.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(529, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(101, 20)
        Label1.TabIndex = 39
        Label1.Text = "Selected Year"
        ' 
        ' combo_schoolentry
        ' 
        combo_schoolentry.BackColor = Color.White
        combo_schoolentry.FlatStyle = FlatStyle.Flat
        combo_schoolentry.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        combo_schoolentry.FormattingEnabled = True
        combo_schoolentry.Items.AddRange(New Object() {"2024-2025", "2025-2026", "2026-2027", "2027-2028", "2028-2029", "2030-2031", "2031-2032", "2032-2033", "2033-2034", "2034-2035", "2035-2036"})
        combo_schoolentry.Location = New Point(639, 7)
        combo_schoolentry.Name = "combo_schoolentry"
        combo_schoolentry.Size = New Size(121, 25)
        combo_schoolentry.TabIndex = 38
        combo_schoolentry.Text = "2024-2025"
        ' 
        ' panelAllTotal
        ' 
        panelAllTotal.BackColor = Color.White
        panelAllTotal.Controls.Add(Label6)
        panelAllTotal.Controls.Add(Label5)
        panelAllTotal.Controls.Add(TabControl1)
        panelAllTotal.Controls.Add(Label18)
        panelAllTotal.Controls.Add(Label17)
        panelAllTotal.Location = New Point(39, 33)
        panelAllTotal.Name = "panelAllTotal"
        panelAllTotal.Size = New Size(798, 499)
        panelAllTotal.TabIndex = 37
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 1.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(16, 425)
        Label6.Name = "Label6"
        Label6.Size = New Size(770, 3)
        Label6.TabIndex = 43
        Label6.Text = resources.GetString("Label6.Text")
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 1.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.Black
        Label5.Location = New Point(11, 484)
        Label5.Name = "Label5"
        Label5.Size = New Size(770, 3)
        Label5.TabIndex = 42
        Label5.Text = resources.GetString("Label5.Text")
        ' 
        ' TabControl1
        ' 
        TabControl1.Appearance = TabAppearance.FlatButtons
        TabControl1.Controls.Add(TabPage1)
        TabControl1.Controls.Add(TabPage2)
        TabControl1.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TabControl1.Location = New Point(10, 3)
        TabControl1.Name = "TabControl1"
        TabControl1.Padding = New Point(10, 6)
        TabControl1.SelectedIndex = 0
        TabControl1.Size = New Size(773, 459)
        TabControl1.TabIndex = 41
        ' 
        ' TabPage1
        ' 
        TabPage1.BackColor = Color.White
        TabPage1.Controls.Add(Label33)
        TabPage1.Controls.Add(Label32)
        TabPage1.Controls.Add(Label30)
        TabPage1.Controls.Add(Label27)
        TabPage1.Controls.Add(Label26)
        TabPage1.Controls.Add(Label15)
        TabPage1.Controls.Add(Label19)
        TabPage1.Controls.Add(Label4)
        TabPage1.Controls.Add(TotalDental)
        TabPage1.Controls.Add(Label8)
        TabPage1.Controls.Add(Label7)
        TabPage1.Controls.Add(panelNoteforAll)
        TabPage1.Controls.Add(PictureBox1)
        TabPage1.Controls.Add(Label3)
        TabPage1.Controls.Add(Label2)
        TabPage1.Controls.Add(Label16)
        TabPage1.Controls.Add(TotalofReferralMaleFemale)
        TabPage1.Controls.Add(TotalGettingTreatment)
        TabPage1.Controls.Add(TotalConsultationMaleFemale)
        TabPage1.Controls.Add(MaleFemaleTotal)
        TabPage1.Location = New Point(4, 35)
        TabPage1.Name = "TabPage1"
        TabPage1.Padding = New Padding(3)
        TabPage1.Size = New Size(765, 420)
        TabPage1.TabIndex = 0
        TabPage1.Text = "Students"
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Font = New Font("Segoe UI", 2.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label15.ForeColor = Color.Black
        Label15.Location = New Point(6, 60)
        Label15.Name = "Label15"
        Label15.Size = New Size(754, 8)
        Label15.TabIndex = 44
        Label15.Text = resources.GetString("Label15.Text")
        ' 
        ' Label19
        ' 
        Label19.AutoSize = True
        Label19.Font = New Font("Segoe UI", 2.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label19.ForeColor = Color.Black
        Label19.Location = New Point(6, 84)
        Label19.Name = "Label19"
        Label19.Size = New Size(754, 8)
        Label19.TabIndex = 43
        Label19.Text = resources.GetString("Label19.Text")
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        Label4.ForeColor = Color.Black
        Label4.Location = New Point(314, 66)
        Label4.Name = "Label4"
        Label4.Size = New Size(49, 17)
        Label4.TabIndex = 7
        Label4.Text = "Dental"
        ' 
        ' TotalDental
        ' 
        TotalDental.ForeColor = Color.Black
        TotalDental.Location = New Point(304, 91)
        TotalDental.Name = "TotalDental"
        TotalDental.Size = New Size(185, 293)
        TotalDental.TabIndex = 3
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        Label8.ForeColor = Color.Black
        Label8.Location = New Point(516, 160)
        Label8.Name = "Label8"
        Label8.Size = New Size(60, 17)
        Label8.TabIndex = 9
        Label8.Text = "Referred"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        Label7.ForeColor = Color.Black
        Label7.Location = New Point(514, 66)
        Label7.Name = "Label7"
        Label7.Size = New Size(54, 17)
        Label7.TabIndex = 8
        Label7.Text = "Treated"
        ' 
        ' panelNoteforAll
        ' 
        panelNoteforAll.ForeColor = Color.Black
        panelNoteforAll.Location = New Point(508, 252)
        panelNoteforAll.Name = "panelNoteforAll"
        panelNoteforAll.Size = New Size(251, 129)
        panelNoteforAll.TabIndex = 5
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(8, 7)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(100, 50)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 40
        PictureBox1.TabStop = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        Label3.ForeColor = Color.Black
        Label3.Location = New Point(161, 65)
        Label3.Name = "Label3"
        Label3.Size = New Size(102, 17)
        Label3.TabIndex = 6
        Label3.Text = "Common Cases"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        Label2.ForeColor = Color.Black
        Label2.Location = New Point(16, 63)
        Label2.Name = "Label2"
        Label2.Size = New Size(101, 17)
        Label2.TabIndex = 0
        Label2.Text = "General Survey"
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Font = New Font("Lucida Fax", 19.8000011F, FontStyle.Bold)
        Label16.ForeColor = Color.Black
        Label16.Location = New Point(233, 15)
        Label16.Name = "Label16"
        Label16.Size = New Size(342, 32)
        Label16.TabIndex = 22
        Label16.Text = "NUMBER OF STUDENTS"
        ' 
        ' TotalofReferralMaleFemale
        ' 
        TotalofReferralMaleFemale.ForeColor = Color.Black
        TotalofReferralMaleFemale.Location = New Point(507, 185)
        TotalofReferralMaleFemale.Name = "TotalofReferralMaleFemale"
        TotalofReferralMaleFemale.Size = New Size(252, 61)
        TotalofReferralMaleFemale.TabIndex = 4
        ' 
        ' TotalGettingTreatment
        ' 
        TotalGettingTreatment.ForeColor = Color.Black
        TotalGettingTreatment.Location = New Point(504, 91)
        TotalGettingTreatment.Name = "TotalGettingTreatment"
        TotalGettingTreatment.Size = New Size(255, 60)
        TotalGettingTreatment.TabIndex = 5
        ' 
        ' TotalConsultationMaleFemale
        ' 
        TotalConsultationMaleFemale.ForeColor = Color.Black
        TotalConsultationMaleFemale.Location = New Point(138, 90)
        TotalConsultationMaleFemale.Name = "TotalConsultationMaleFemale"
        TotalConsultationMaleFemale.Size = New Size(167, 335)
        TotalConsultationMaleFemale.TabIndex = 1
        ' 
        ' MaleFemaleTotal
        ' 
        MaleFemaleTotal.ForeColor = Color.Black
        MaleFemaleTotal.Location = New Point(6, 88)
        MaleFemaleTotal.Name = "MaleFemaleTotal"
        MaleFemaleTotal.Size = New Size(124, 293)
        MaleFemaleTotal.TabIndex = 0
        ' 
        ' TabPage2
        ' 
        TabPage2.BackColor = Color.White
        TabPage2.Controls.Add(Label25)
        TabPage2.Controls.Add(Label31)
        TabPage2.Controls.Add(Label29)
        TabPage2.Controls.Add(Label28)
        TabPage2.Controls.Add(Label23)
        TabPage2.Controls.Add(Label21)
        TabPage2.Controls.Add(Label20)
        TabPage2.Controls.Add(Label13)
        TabPage2.Controls.Add(PictureBox2)
        TabPage2.Controls.Add(Label9)
        TabPage2.Controls.Add(Label12)
        TabPage2.Controls.Add(Label14)
        TabPage2.Controls.Add(Label10)
        TabPage2.Controls.Add(TotalEmployee)
        TabPage2.Controls.Add(Label11)
        TabPage2.Controls.Add(EmployeeCommonCases)
        TabPage2.Controls.Add(EmployeeDental)
        TabPage2.Controls.Add(EmployeeTreated)
        TabPage2.Controls.Add(EmployeeReferred)
        TabPage2.Controls.Add(EmployeeNoteforAll)
        TabPage2.Location = New Point(4, 35)
        TabPage2.Name = "TabPage2"
        TabPage2.Padding = New Padding(3)
        TabPage2.Size = New Size(765, 420)
        TabPage2.TabIndex = 1
        TabPage2.Text = "Employee"
        ' 
        ' Label25
        ' 
        Label25.AutoSize = True
        Label25.Font = New Font("Segoe UI", 1.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label25.ForeColor = Color.Black
        Label25.Location = New Point(300, 65)
        Label25.Name = "Label25"
        Label25.Size = New Size(3, 363)
        Label25.TabIndex = 60
        Label25.Text = resources.GetString("Label25.Text")
        ' 
        ' Label31
        ' 
        Label31.AutoSize = True
        Label31.Font = New Font("Segoe UI", 1.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label31.ForeColor = Color.Black
        Label31.Location = New Point(7, 65)
        Label31.Name = "Label31"
        Label31.Size = New Size(3, 363)
        Label31.TabIndex = 59
        Label31.Text = resources.GetString("Label31.Text")
        ' 
        ' Label29
        ' 
        Label29.AutoSize = True
        Label29.Font = New Font("Segoe UI", 1.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label29.ForeColor = Color.Black
        Label29.Location = New Point(757, 65)
        Label29.Name = "Label29"
        Label29.Size = New Size(3, 363)
        Label29.TabIndex = 58
        Label29.Text = resources.GetString("Label29.Text")
        ' 
        ' Label28
        ' 
        Label28.AutoSize = True
        Label28.Font = New Font("Segoe UI", 1.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label28.ForeColor = Color.Black
        Label28.Location = New Point(500, 65)
        Label28.Name = "Label28"
        Label28.Size = New Size(3, 363)
        Label28.TabIndex = 58
        Label28.Text = resources.GetString("Label28.Text")
        ' 
        ' Label23
        ' 
        Label23.AutoSize = True
        Label23.Font = New Font("Segoe UI", 1.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label23.ForeColor = Color.Black
        Label23.Location = New Point(138, 65)
        Label23.Name = "Label23"
        Label23.Size = New Size(3, 363)
        Label23.TabIndex = 54
        Label23.Text = resources.GetString("Label23.Text")
        ' 
        ' Label21
        ' 
        Label21.AutoSize = True
        Label21.Font = New Font("Segoe UI", 2.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label21.ForeColor = Color.Black
        Label21.Location = New Point(6, 60)
        Label21.Name = "Label21"
        Label21.Size = New Size(754, 8)
        Label21.TabIndex = 52
        Label21.Text = resources.GetString("Label21.Text")
        ' 
        ' Label20
        ' 
        Label20.AutoSize = True
        Label20.Font = New Font("Segoe UI", 2.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label20.ForeColor = Color.Black
        Label20.Location = New Point(6, 84)
        Label20.Name = "Label20"
        Label20.Size = New Size(754, 8)
        Label20.TabIndex = 51
        Label20.Text = resources.GetString("Label20.Text")
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label13.ForeColor = Color.Black
        Label13.Location = New Point(516, 160)
        Label13.Name = "Label13"
        Label13.Size = New Size(60, 17)
        Label13.TabIndex = 9
        Label13.Text = "Referred"
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(8, 7)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(100, 50)
        PictureBox2.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox2.TabIndex = 42
        PictureBox2.TabStop = False
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label9.ForeColor = Color.Black
        Label9.Location = New Point(514, 66)
        Label9.Name = "Label9"
        Label9.Size = New Size(54, 17)
        Label9.TabIndex = 50
        Label9.Text = "Treated"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label12.ForeColor = Color.Black
        Label12.Location = New Point(16, 63)
        Label12.Name = "Label12"
        Label12.Size = New Size(101, 17)
        Label12.TabIndex = 41
        Label12.Text = "General Survey"
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Font = New Font("Lucida Fax", 19.8000011F, FontStyle.Bold)
        Label14.ForeColor = Color.Black
        Label14.Location = New Point(231, 15)
        Label14.Name = "Label14"
        Label14.Size = New Size(342, 32)
        Label14.TabIndex = 41
        Label14.Text = "NUMBER OF EMPLOYEE"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label10.ForeColor = Color.Black
        Label10.Location = New Point(314, 66)
        Label10.Name = "Label10"
        Label10.Size = New Size(49, 17)
        Label10.TabIndex = 49
        Label10.Text = "Dental"
        ' 
        ' TotalEmployee
        ' 
        TotalEmployee.ForeColor = Color.Black
        TotalEmployee.Location = New Point(6, 88)
        TotalEmployee.Name = "TotalEmployee"
        TotalEmployee.Size = New Size(124, 293)
        TotalEmployee.TabIndex = 42
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label11.ForeColor = Color.Black
        Label11.Location = New Point(161, 65)
        Label11.Name = "Label11"
        Label11.Size = New Size(102, 17)
        Label11.TabIndex = 48
        Label11.Text = "Common Cases"
        ' 
        ' EmployeeCommonCases
        ' 
        EmployeeCommonCases.Controls.Add(Label22)
        EmployeeCommonCases.Controls.Add(Label24)
        EmployeeCommonCases.ForeColor = Color.Black
        EmployeeCommonCases.Location = New Point(138, 90)
        EmployeeCommonCases.Name = "EmployeeCommonCases"
        EmployeeCommonCases.Size = New Size(167, 335)
        EmployeeCommonCases.TabIndex = 43
        ' 
        ' Label22
        ' 
        Label22.AutoSize = True
        Label22.Font = New Font("Segoe UI", 1.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label22.ForeColor = Color.Black
        Label22.Location = New Point(164, -23)
        Label22.Name = "Label22"
        Label22.Size = New Size(3, 363)
        Label22.TabIndex = 60
        Label22.Text = resources.GetString("Label22.Text")
        ' 
        ' Label24
        ' 
        Label24.AutoSize = True
        Label24.Font = New Font("Segoe UI", 1.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label24.ForeColor = Color.Black
        Label24.Location = New Point(13, -20)
        Label24.Name = "Label24"
        Label24.Size = New Size(3, 363)
        Label24.TabIndex = 56
        Label24.Text = resources.GetString("Label24.Text")
        ' 
        ' EmployeeDental
        ' 
        EmployeeDental.ForeColor = Color.Black
        EmployeeDental.Location = New Point(304, 91)
        EmployeeDental.Name = "EmployeeDental"
        EmployeeDental.Size = New Size(185, 293)
        EmployeeDental.TabIndex = 44
        ' 
        ' EmployeeTreated
        ' 
        EmployeeTreated.ForeColor = Color.Black
        EmployeeTreated.Location = New Point(504, 91)
        EmployeeTreated.Name = "EmployeeTreated"
        EmployeeTreated.Size = New Size(255, 60)
        EmployeeTreated.TabIndex = 46
        ' 
        ' EmployeeReferred
        ' 
        EmployeeReferred.ForeColor = Color.Black
        EmployeeReferred.Location = New Point(507, 185)
        EmployeeReferred.Name = "EmployeeReferred"
        EmployeeReferred.Size = New Size(252, 61)
        EmployeeReferred.TabIndex = 45
        ' 
        ' EmployeeNoteforAll
        ' 
        EmployeeNoteforAll.ForeColor = Color.Black
        EmployeeNoteforAll.Location = New Point(508, 252)
        EmployeeNoteforAll.Name = "EmployeeNoteforAll"
        EmployeeNoteforAll.Size = New Size(251, 129)
        EmployeeNoteforAll.TabIndex = 47
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.Font = New Font("Segoe UI", 1.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label18.Location = New Point(13, 421)
        Label18.Name = "Label18"
        Label18.Size = New Size(770, 3)
        Label18.TabIndex = 24
        Label18.Text = resources.GetString("Label18.Text")
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.Font = New Font("Lucida Fax", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label17.ForeColor = Color.Black
        Label17.Location = New Point(522, 465)
        Label17.Name = "Label17"
        Label17.Size = New Size(258, 15)
        Label17.TabIndex = 23
        Label17.Text = "Prepared By: Joed Brymon Llauderes"
        ' 
        ' btnPrint
        ' 
        btnPrint.BackColor = Color.White
        btnPrint.FlatStyle = FlatStyle.Flat
        btnPrint.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnPrint.ForeColor = Color.Black
        btnPrint.Location = New Point(761, 5)
        btnPrint.Name = "btnPrint"
        btnPrint.Size = New Size(75, 27)
        btnPrint.TabIndex = 40
        btnPrint.Text = "Print"
        btnPrint.UseVisualStyleBackColor = False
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
        ' Label26
        ' 
        Label26.AutoSize = True
        Label26.Font = New Font("Segoe UI", 1.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label26.ForeColor = Color.Black
        Label26.Location = New Point(7, 65)
        Label26.Name = "Label26"
        Label26.Size = New Size(3, 363)
        Label26.TabIndex = 55
        Label26.Text = resources.GetString("Label26.Text")
        ' 
        ' Label27
        ' 
        Label27.AutoSize = True
        Label27.Font = New Font("Segoe UI", 1.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label27.ForeColor = Color.Black
        Label27.Location = New Point(138, 65)
        Label27.Name = "Label27"
        Label27.Size = New Size(3, 363)
        Label27.TabIndex = 56
        Label27.Text = resources.GetString("Label27.Text")
        ' 
        ' Label30
        ' 
        Label30.AutoSize = True
        Label30.Font = New Font("Segoe UI", 1.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label30.ForeColor = Color.Black
        Label30.Location = New Point(300, 65)
        Label30.Name = "Label30"
        Label30.Size = New Size(3, 363)
        Label30.TabIndex = 57
        Label30.Text = resources.GetString("Label30.Text")
        ' 
        ' Label32
        ' 
        Label32.AutoSize = True
        Label32.Font = New Font("Segoe UI", 1.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label32.ForeColor = Color.Black
        Label32.Location = New Point(500, 65)
        Label32.Name = "Label32"
        Label32.Size = New Size(3, 363)
        Label32.TabIndex = 58
        Label32.Text = resources.GetString("Label32.Text")
        ' 
        ' Label33
        ' 
        Label33.AutoSize = True
        Label33.Font = New Font("Segoe UI", 1.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label33.ForeColor = Color.Black
        Label33.Location = New Point(757, 65)
        Label33.Name = "Label33"
        Label33.Size = New Size(3, 363)
        Label33.TabIndex = 59
        Label33.Text = resources.GetString("Label33.Text")
        ' 
        ' NoOfPatients
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Controls.Add(btnPrint)
        Controls.Add(Label1)
        Controls.Add(combo_schoolentry)
        Controls.Add(panelAllTotal)
        ForeColor = Color.White
        Name = "NoOfPatients"
        Size = New Size(1015, 553)
        panelAllTotal.ResumeLayout(False)
        panelAllTotal.PerformLayout()
        TabControl1.ResumeLayout(False)
        TabPage1.ResumeLayout(False)
        TabPage1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        TabPage2.ResumeLayout(False)
        TabPage2.PerformLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        EmployeeCommonCases.ResumeLayout(False)
        EmployeeCommonCases.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents combo_schoolentry As ComboBox
    Friend WithEvents panelAllTotal As Panel
    Friend WithEvents Label18 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btnPrint As Button
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents PrintDocument1 As Printing.PrintDocument
    Friend WithEvents PrintDialog1 As PrintDialog
    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TotalDental As Panel
    Friend WithEvents TotalConsultationMaleFemale As Panel
    Friend WithEvents TotalAgeGroupAndGrade As Panel
    Friend WithEvents TotalGettingTreatment As Panel
    Friend WithEvents TotalofReferralMaleFemale As Panel
    Friend WithEvents MaleFemaleTotal As Panel
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents Label2 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents panelNoteforAll As Panel
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents TotalEmployee As Panel
    Friend WithEvents Label11 As Label
    Friend WithEvents EmployeeCommonCases As Panel
    Friend WithEvents EmployeeDental As Panel
    Friend WithEvents EmployeeTreated As Panel
    Friend WithEvents EmployeeReferred As Panel
    Friend WithEvents Label13 As Label
    Friend WithEvents EmployeeNoteforAll As Panel
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label14 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Label23 As Label
    Friend WithEvents Label21 As Label
    Friend WithEvents Label20 As Label
    Friend WithEvents Label28 As Label
    Friend WithEvents Label24 As Label
    Friend WithEvents Label29 As Label
    Friend WithEvents Label31 As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents Label25 As Label
    Friend WithEvents Label33 As Label
    Friend WithEvents Label32 As Label
    Friend WithEvents Label30 As Label
    Friend WithEvents Label27 As Label
    Friend WithEvents Label26 As Label

End Class
