<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ConIn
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ConIn))
        dgvInventory = New DataGridView()
        btn_dispensed = New Button()
        panelDispensed = New Panel()
        FatherorMotherCnum = New Label()
        Label9 = New Label()
        lblStudentPatientID = New Label()
        Label3 = New Label()
        Label11 = New Label()
        lblNurse = New Label()
        Label10 = New Label()
        lblMiddle = New Label()
        lblLastName = New Label()
        lblNote = New Label()
        Label8 = New Label()
        lblInventoryID4 = New Label()
        lblInventoryID3 = New Label()
        lblInventoryID2 = New Label()
        lblDispensed = New Label()
        lblQuantity = New Label()
        Label6 = New Label()
        lblInventoryID = New Label()
        lblDate = New Label()
        lblProductName1 = New Label()
        lblGrade = New Label()
        lblName = New Label()
        Label5 = New Label()
        Label4 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        btn_Print = New Button()
        Label28 = New Label()
        Panel1 = New Panel()
        PictureBox16 = New PictureBox()
        Label7 = New Label()
        txtPatientSearch = New TextBox()
        PrintDocument1 = New Printing.PrintDocument()
        HistoryListDispensed = New Button()
        txtDispense = New TextBox()
        Label18 = New Label()
        CType(dgvInventory, ComponentModel.ISupportInitialize).BeginInit()
        panelDispensed.SuspendLayout()
        Panel1.SuspendLayout()
        CType(PictureBox16, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' dgvInventory
        ' 
        dgvInventory.BackgroundColor = Color.White
        dgvInventory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvInventory.GridColor = Color.Black
        dgvInventory.Location = New Point(28, 116)
        dgvInventory.Name = "dgvInventory"
        dgvInventory.ReadOnly = True
        dgvInventory.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvInventory.Size = New Size(414, 363)
        dgvInventory.TabIndex = 0
        ' 
        ' btn_dispensed
        ' 
        btn_dispensed.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        btn_dispensed.Location = New Point(252, 530)
        btn_dispensed.Margin = New Padding(3, 2, 3, 2)
        btn_dispensed.Name = "btn_dispensed"
        btn_dispensed.Size = New Size(96, 32)
        btn_dispensed.TabIndex = 99
        btn_dispensed.Text = "Dispensed"
        btn_dispensed.UseVisualStyleBackColor = True
        ' 
        ' panelDispensed
        ' 
        panelDispensed.BackColor = Color.White
        panelDispensed.Controls.Add(FatherorMotherCnum)
        panelDispensed.Controls.Add(Label9)
        panelDispensed.Controls.Add(lblStudentPatientID)
        panelDispensed.Controls.Add(Label3)
        panelDispensed.Controls.Add(Label11)
        panelDispensed.Controls.Add(lblNurse)
        panelDispensed.Controls.Add(Label10)
        panelDispensed.Controls.Add(lblMiddle)
        panelDispensed.Controls.Add(lblLastName)
        panelDispensed.Controls.Add(lblNote)
        panelDispensed.Controls.Add(Label8)
        panelDispensed.Controls.Add(lblInventoryID4)
        panelDispensed.Controls.Add(lblInventoryID3)
        panelDispensed.Controls.Add(lblInventoryID2)
        panelDispensed.Controls.Add(lblDispensed)
        panelDispensed.Controls.Add(lblQuantity)
        panelDispensed.Controls.Add(Label6)
        panelDispensed.Controls.Add(lblInventoryID)
        panelDispensed.Controls.Add(lblDate)
        panelDispensed.Controls.Add(lblProductName1)
        panelDispensed.Controls.Add(lblGrade)
        panelDispensed.Controls.Add(lblName)
        panelDispensed.Controls.Add(Label5)
        panelDispensed.Controls.Add(Label4)
        panelDispensed.Controls.Add(Label2)
        panelDispensed.Controls.Add(Label1)
        panelDispensed.Location = New Point(448, 74)
        panelDispensed.Name = "panelDispensed"
        panelDispensed.Size = New Size(365, 405)
        panelDispensed.TabIndex = 101
        ' 
        ' FatherorMotherCnum
        ' 
        FatherorMotherCnum.AutoSize = True
        FatherorMotherCnum.Font = New Font("Microsoft Sans Serif", 9.75F)
        FatherorMotherCnum.Location = New Point(208, 113)
        FatherorMotherCnum.Name = "FatherorMotherCnum"
        FatherorMotherCnum.Size = New Size(10, 16)
        FatherorMotherCnum.TabIndex = 134
        FatherorMotherCnum.Text = "."
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label9.Location = New Point(38, 113)
        Label9.Name = "Label9"
        Label9.Size = New Size(161, 16)
        Label9.TabIndex = 133
        Label9.Text = "Emergency Contact Num::"
        ' 
        ' lblStudentPatientID
        ' 
        lblStudentPatientID.AutoSize = True
        lblStudentPatientID.Font = New Font("Microsoft Sans Serif", 9.75F)
        lblStudentPatientID.Location = New Point(82, 12)
        lblStudentPatientID.Name = "lblStudentPatientID"
        lblStudentPatientID.Size = New Size(0, 16)
        lblStudentPatientID.TabIndex = 132
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label3.Location = New Point(6, 12)
        Label3.Name = "Label3"
        Label3.Size = New Size(70, 16)
        Label3.TabIndex = 131
        Label3.Text = "Patient ID::"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Segoe UI", 1.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label11.Location = New Point(130, 338)
        Label11.Name = "Label11"
        Label11.RightToLeft = RightToLeft.No
        Label11.Size = New Size(182, 3)
        Label11.TabIndex = 130
        Label11.Text = "____________________________________________________________________________________________________________________________________________________________________________________"
        ' 
        ' lblNurse
        ' 
        lblNurse.AutoSize = True
        lblNurse.Font = New Font("Microsoft Sans Serif", 9.75F)
        lblNurse.Location = New Point(141, 322)
        lblNurse.Name = "lblNurse"
        lblNurse.Size = New Size(0, 16)
        lblNurse.TabIndex = 129
        lblNurse.TextAlign = ContentAlignment.TopCenter
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label10.Location = New Point(185, 341)
        Label10.Name = "Label10"
        Label10.Size = New Size(77, 17)
        Label10.TabIndex = 128
        Label10.Text = "Nurse Clinic"
        ' 
        ' lblMiddle
        ' 
        lblMiddle.AutoSize = True
        lblMiddle.Font = New Font("Microsoft Sans Serif", 9.75F)
        lblMiddle.Location = New Point(283, 69)
        lblMiddle.Name = "lblMiddle"
        lblMiddle.Size = New Size(10, 16)
        lblMiddle.TabIndex = 127
        lblMiddle.Text = "."
        ' 
        ' lblLastName
        ' 
        lblLastName.AutoSize = True
        lblLastName.Font = New Font("Microsoft Sans Serif", 9.75F)
        lblLastName.Location = New Point(117, 69)
        lblLastName.Name = "lblLastName"
        lblLastName.Size = New Size(10, 16)
        lblLastName.TabIndex = 126
        lblLastName.Text = "."
        ' 
        ' lblNote
        ' 
        lblNote.AutoSize = True
        lblNote.Font = New Font("Microsoft Sans Serif", 9.75F)
        lblNote.Location = New Point(78, 231)
        lblNote.Name = "lblNote"
        lblNote.Size = New Size(0, 16)
        lblNote.TabIndex = 125
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label8.Location = New Point(22, 231)
        Label8.Name = "Label8"
        Label8.Size = New Size(39, 16)
        Label8.TabIndex = 124
        Label8.Text = "Note:"
        ' 
        ' lblInventoryID4
        ' 
        lblInventoryID4.AutoSize = True
        lblInventoryID4.Font = New Font("Microsoft Sans Serif", 9.75F)
        lblInventoryID4.Location = New Point(277, 72)
        lblInventoryID4.Name = "lblInventoryID4"
        lblInventoryID4.Size = New Size(0, 16)
        lblInventoryID4.TabIndex = 123
        lblInventoryID4.Visible = False
        ' 
        ' lblInventoryID3
        ' 
        lblInventoryID3.AutoSize = True
        lblInventoryID3.Font = New Font("Microsoft Sans Serif", 9.75F)
        lblInventoryID3.Location = New Point(277, 42)
        lblInventoryID3.Name = "lblInventoryID3"
        lblInventoryID3.Size = New Size(0, 16)
        lblInventoryID3.TabIndex = 122
        lblInventoryID3.Visible = False
        ' 
        ' lblInventoryID2
        ' 
        lblInventoryID2.AutoSize = True
        lblInventoryID2.Font = New Font("Microsoft Sans Serif", 9.75F)
        lblInventoryID2.Location = New Point(199, 42)
        lblInventoryID2.Name = "lblInventoryID2"
        lblInventoryID2.Size = New Size(0, 16)
        lblInventoryID2.TabIndex = 121
        lblInventoryID2.Visible = False
        ' 
        ' lblDispensed
        ' 
        lblDispensed.AutoSize = True
        lblDispensed.Font = New Font("Microsoft Sans Serif", 9.75F)
        lblDispensed.Location = New Point(240, 179)
        lblDispensed.Name = "lblDispensed"
        lblDispensed.Size = New Size(10, 16)
        lblDispensed.TabIndex = 114
        lblDispensed.Text = "."
        ' 
        ' lblQuantity
        ' 
        lblQuantity.AutoSize = True
        lblQuantity.Font = New Font("Microsoft Sans Serif", 9.75F)
        lblQuantity.Location = New Point(189, 148)
        lblQuantity.Name = "lblQuantity"
        lblQuantity.Size = New Size(0, 16)
        lblQuantity.TabIndex = 113
        lblQuantity.Visible = False
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label6.Location = New Point(38, 42)
        Label6.Name = "Label6"
        Label6.Size = New Size(0, 16)
        Label6.TabIndex = 112
        Label6.Visible = False
        ' 
        ' lblInventoryID
        ' 
        lblInventoryID.AutoSize = True
        lblInventoryID.Font = New Font("Microsoft Sans Serif", 9.75F)
        lblInventoryID.Location = New Point(119, 42)
        lblInventoryID.Name = "lblInventoryID"
        lblInventoryID.Size = New Size(0, 16)
        lblInventoryID.TabIndex = 111
        lblInventoryID.Visible = False
        ' 
        ' lblDate
        ' 
        lblDate.AutoSize = True
        lblDate.Font = New Font("Microsoft Sans Serif", 9.75F)
        lblDate.Location = New Point(217, 12)
        lblDate.Name = "lblDate"
        lblDate.Size = New Size(0, 16)
        lblDate.TabIndex = 110
        ' 
        ' lblProductName1
        ' 
        lblProductName1.AutoSize = True
        lblProductName1.Font = New Font("Microsoft Sans Serif", 9.75F)
        lblProductName1.Location = New Point(38, 179)
        lblProductName1.Name = "lblProductName1"
        lblProductName1.Size = New Size(10, 16)
        lblProductName1.TabIndex = 105
        lblProductName1.Text = "."
        ' 
        ' lblGrade
        ' 
        lblGrade.AutoSize = True
        lblGrade.Font = New Font("Microsoft Sans Serif", 9.75F)
        lblGrade.Location = New Point(146, 93)
        lblGrade.Name = "lblGrade"
        lblGrade.Size = New Size(0, 16)
        lblGrade.TabIndex = 104
        ' 
        ' lblName
        ' 
        lblName.AutoSize = True
        lblName.Font = New Font("Microsoft Sans Serif", 9.75F)
        lblName.Location = New Point(197, 68)
        lblName.Name = "lblName"
        lblName.Size = New Size(10, 16)
        lblName.TabIndex = 103
        lblName.Text = "."
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label5.Location = New Point(175, 12)
        Label5.Name = "Label5"
        Label5.Size = New Size(42, 16)
        Label5.TabIndex = 102
        Label5.Text = "Date::"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label4.Location = New Point(38, 93)
        Label4.Name = "Label4"
        Label4.Size = New Size(103, 16)
        Label4.TabIndex = 101
        Label4.Text = "Position/Grade::"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(18, 146)
        Label2.Name = "Label2"
        Label2.Size = New Size(149, 16)
        Label2.TabIndex = 1
        Label2.Text = "Medicine Dispensed"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label1.Location = New Point(40, 69)
        Label1.Name = "Label1"
        Label1.Size = New Size(50, 16)
        Label1.TabIndex = 0
        Label1.Text = "Name::"
        ' 
        ' btn_Print
        ' 
        btn_Print.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        btn_Print.Location = New Point(716, 521)
        btn_Print.Margin = New Padding(3, 2, 3, 2)
        btn_Print.Name = "btn_Print"
        btn_Print.Size = New Size(97, 33)
        btn_Print.TabIndex = 102
        btn_Print.Text = "Print"
        btn_Print.UseVisualStyleBackColor = True
        ' 
        ' Label28
        ' 
        Label28.AutoSize = True
        Label28.Font = New Font("Lucida Fax", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label28.ForeColor = Color.White
        Label28.Location = New Point(10, 16)
        Label28.Margin = New Padding(2, 0, 2, 0)
        Label28.Name = "Label28"
        Label28.Size = New Size(170, 32)
        Label28.TabIndex = 10
        Label28.Text = "DISPENSED"
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Panel1.Controls.Add(PictureBox16)
        Panel1.Controls.Add(Label28)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(0, 0)
        Panel1.Margin = New Padding(2)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(825, 64)
        Panel1.TabIndex = 103
        ' 
        ' PictureBox16
        ' 
        PictureBox16.Image = CType(resources.GetObject("PictureBox16.Image"), Image)
        PictureBox16.Location = New Point(185, 8)
        PictureBox16.Name = "PictureBox16"
        PictureBox16.Size = New Size(67, 49)
        PictureBox16.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox16.TabIndex = 47
        PictureBox16.TabStop = False
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = Color.Black
        Label7.Location = New Point(25, 89)
        Label7.Margin = New Padding(2, 0, 2, 0)
        Label7.Name = "Label7"
        Label7.Size = New Size(87, 20)
        Label7.TabIndex = 105
        Label7.Text = "Search Item"
        ' 
        ' txtPatientSearch
        ' 
        txtPatientSearch.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtPatientSearch.Location = New Point(112, 86)
        txtPatientSearch.Margin = New Padding(2)
        txtPatientSearch.Name = "txtPatientSearch"
        txtPatientSearch.Size = New Size(242, 25)
        txtPatientSearch.TabIndex = 104
        ' 
        ' HistoryListDispensed
        ' 
        HistoryListDispensed.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        HistoryListDispensed.Location = New Point(716, 484)
        HistoryListDispensed.Margin = New Padding(3, 2, 3, 2)
        HistoryListDispensed.Name = "HistoryListDispensed"
        HistoryListDispensed.Size = New Size(97, 33)
        HistoryListDispensed.TabIndex = 106
        HistoryListDispensed.Text = "History"
        HistoryListDispensed.UseVisualStyleBackColor = True
        ' 
        ' txtDispense
        ' 
        txtDispense.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtDispense.Location = New Point(252, 503)
        txtDispense.Name = "txtDispense"
        txtDispense.Size = New Size(113, 22)
        txtDispense.TabIndex = 107
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.BackColor = Color.White
        Label18.Font = New Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label18.ForeColor = Color.Black
        Label18.Location = New Point(28, 488)
        Label18.Name = "Label18"
        Label18.Size = New Size(374, 30)
        Label18.TabIndex = 359
        Label18.Text = "Ensure only a single number is entered when dispensing " & vbCrLf & "(no more than one numeric value)"
        ' 
        ' ConIn
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(825, 582)
        Controls.Add(txtDispense)
        Controls.Add(Label18)
        Controls.Add(HistoryListDispensed)
        Controls.Add(Label7)
        Controls.Add(txtPatientSearch)
        Controls.Add(Panel1)
        Controls.Add(btn_Print)
        Controls.Add(dgvInventory)
        Controls.Add(panelDispensed)
        Controls.Add(btn_dispensed)
        Name = "ConIn"
        StartPosition = FormStartPosition.CenterScreen
        Text = "ConIn"
        CType(dgvInventory, ComponentModel.ISupportInitialize).EndInit()
        panelDispensed.ResumeLayout(False)
        panelDispensed.PerformLayout()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox16, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dgvInventory As DataGridView
    Friend WithEvents btn_dispensed As Button
    Friend WithEvents panelDispensed As Panel
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents btn_Print As Button
    Friend WithEvents lblDate As Label
    Friend WithEvents lblProductName1 As Label
    Friend WithEvents lblGrade As Label
    Friend WithEvents lblName As Label
    Friend WithEvents lblInventoryID As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents lblQuantity As Label
    Friend WithEvents lblDispensed As Label
    Friend WithEvents Label28 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label7 As Label
    Friend WithEvents txtPatientSearch As TextBox
    Friend WithEvents PictureBox16 As PictureBox
    Friend WithEvents lblInventoryID4 As Label
    Friend WithEvents lblInventoryID3 As Label
    Friend WithEvents lblInventoryID2 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents lblNote As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents lblNurse As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents lblMiddle As Label
    Friend WithEvents lblLastName As Label
    Friend WithEvents PrintDocument1 As Printing.PrintDocument
    Friend WithEvents HistoryListDispensed As Button
    Friend WithEvents lblStudentPatientID As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents FatherorMotherCnum As Label
    Friend WithEvents txtDispense As TextBox
    Friend WithEvents Label18 As Label
End Class
