<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormProfile
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormProfile))
        txtPatientSearch = New TextBox()
        Label1 = New Label()
        Panel1 = New Panel()
        Label28 = New Label()
        btnPrint = New Button()
        DataGridView1 = New DataGridView()
        TabPage5 = New TabPage()
        TabPage4 = New TabPage()
        TabPage3 = New TabPage()
        TabPage2 = New TabPage()
        TabPage1 = New TabPage()
        ViewProfileControl = New TabControl()
        TabPage6 = New TabPage()
        PrintDialog1 = New PrintDialog()
        PrintPreviewDialog1 = New PrintPreviewDialog()
        btnNext = New Button()
        btnPrevious = New Button()
        Label2 = New Label()
        SearchEmployee = New TextBox()
        btnExportToWord = New Button()
        Panel1.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        ViewProfileControl.SuspendLayout()
        SuspendLayout()
        ' 
        ' txtPatientSearch
        ' 
        txtPatientSearch.Location = New Point(68, 87)
        txtPatientSearch.Margin = New Padding(2)
        txtPatientSearch.Name = "txtPatientSearch"
        txtPatientSearch.Size = New Size(242, 23)
        txtPatientSearch.TabIndex = 3
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.Black
        Label1.Location = New Point(12, 88)
        Label1.Margin = New Padding(2, 0, 2, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(55, 20)
        Label1.TabIndex = 8
        Label1.Text = "Search"
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Panel1.Controls.Add(Label28)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(0, 0)
        Panel1.Margin = New Padding(2)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1154, 64)
        Panel1.TabIndex = 9
        ' 
        ' Label28
        ' 
        Label28.AutoSize = True
        Label28.Font = New Font("Lucida Fax", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label28.ForeColor = Color.White
        Label28.Location = New Point(10, 16)
        Label28.Margin = New Padding(2, 0, 2, 0)
        Label28.Name = "Label28"
        Label28.Size = New Size(267, 32)
        Label28.TabIndex = 10
        Label28.Text = "PATIENT PROFILE"
        ' 
        ' btnPrint
        ' 
        btnPrint.FlatStyle = FlatStyle.Flat
        btnPrint.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnPrint.Location = New Point(989, 654)
        btnPrint.Margin = New Padding(2)
        btnPrint.Name = "btnPrint"
        btnPrint.Size = New Size(75, 34)
        btnPrint.TabIndex = 10
        btnPrint.Text = "Print"
        btnPrint.UseVisualStyleBackColor = True
        ' 
        ' DataGridView1
        ' 
        DataGridView1.AllowUserToAddRows = False
        DataGridView1.AllowUserToDeleteRows = False
        DataGridView1.BackgroundColor = Color.White
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(21, 128)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.ReadOnly = True
        DataGridView1.RowHeadersVisible = False
        DataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DataGridView1.Size = New Size(289, 522)
        DataGridView1.TabIndex = 11
        ' 
        ' TabPage5
        ' 
        TabPage5.BackColor = Color.White
        TabPage5.Location = New Point(4, 35)
        TabPage5.Name = "TabPage5"
        TabPage5.Padding = New Padding(3)
        TabPage5.Size = New Size(821, 528)
        TabPage5.TabIndex = 4
        TabPage5.Text = "Dental"
        ' 
        ' TabPage4
        ' 
        TabPage4.BackColor = Color.White
        TabPage4.Location = New Point(4, 35)
        TabPage4.Margin = New Padding(2)
        TabPage4.Name = "TabPage4"
        TabPage4.Padding = New Padding(2)
        TabPage4.Size = New Size(821, 528)
        TabPage4.TabIndex = 3
        TabPage4.Text = "Consultation"
        ' 
        ' TabPage3
        ' 
        TabPage3.BackColor = Color.White
        TabPage3.Location = New Point(4, 35)
        TabPage3.Margin = New Padding(2)
        TabPage3.Name = "TabPage3"
        TabPage3.Padding = New Padding(2)
        TabPage3.Size = New Size(821, 528)
        TabPage3.TabIndex = 2
        TabPage3.Text = "General Survey"
        ' 
        ' TabPage2
        ' 
        TabPage2.BackColor = Color.White
        TabPage2.Location = New Point(4, 35)
        TabPage2.Margin = New Padding(2)
        TabPage2.Name = "TabPage2"
        TabPage2.Padding = New Padding(2)
        TabPage2.Size = New Size(821, 528)
        TabPage2.TabIndex = 1
        TabPage2.Text = "Employee"
        ' 
        ' TabPage1
        ' 
        TabPage1.BackColor = Color.White
        TabPage1.Location = New Point(4, 35)
        TabPage1.Margin = New Padding(2)
        TabPage1.Name = "TabPage1"
        TabPage1.Padding = New Padding(2)
        TabPage1.Size = New Size(821, 528)
        TabPage1.TabIndex = 0
        TabPage1.Text = "Student"
        ' 
        ' ViewProfileControl
        ' 
        ViewProfileControl.Appearance = TabAppearance.FlatButtons
        ViewProfileControl.Controls.Add(TabPage1)
        ViewProfileControl.Controls.Add(TabPage2)
        ViewProfileControl.Controls.Add(TabPage3)
        ViewProfileControl.Controls.Add(TabPage4)
        ViewProfileControl.Controls.Add(TabPage5)
        ViewProfileControl.Controls.Add(TabPage6)
        ViewProfileControl.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        ViewProfileControl.Location = New Point(325, 87)
        ViewProfileControl.Margin = New Padding(2)
        ViewProfileControl.Name = "ViewProfileControl"
        ViewProfileControl.Padding = New Point(10, 6)
        ViewProfileControl.SelectedIndex = 0
        ViewProfileControl.Size = New Size(829, 567)
        ViewProfileControl.TabIndex = 7
        ' 
        ' TabPage6
        ' 
        TabPage6.BackColor = Color.White
        TabPage6.Location = New Point(4, 35)
        TabPage6.Name = "TabPage6"
        TabPage6.Padding = New Padding(3)
        TabPage6.Size = New Size(821, 528)
        TabPage6.TabIndex = 5
        TabPage6.Text = "Referral"
        ' 
        ' PrintDialog1
        ' 
        PrintDialog1.UseEXDialog = True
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
        ' btnNext
        ' 
        btnNext.FlatStyle = FlatStyle.Flat
        btnNext.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        btnNext.Location = New Point(235, 653)
        btnNext.Name = "btnNext"
        btnNext.Size = New Size(75, 31)
        btnNext.TabIndex = 15
        btnNext.Text = ">"
        btnNext.UseVisualStyleBackColor = True
        ' 
        ' btnPrevious
        ' 
        btnPrevious.FlatStyle = FlatStyle.Flat
        btnPrevious.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnPrevious.Location = New Point(21, 653)
        btnPrevious.Name = "btnPrevious"
        btnPrevious.Size = New Size(75, 31)
        btnPrevious.TabIndex = 14
        btnPrevious.Text = "<"
        btnPrevious.UseVisualStyleBackColor = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(10, 66)
        Label2.Name = "Label2"
        Label2.Size = New Size(637, 15)
        Label2.TabIndex = 16
        Label2.Text = "*Note: Please Search and Click Patient first before entering the consultation/ gensur/dental/ referral information."
        ' 
        ' SearchEmployee
        ' 
        SearchEmployee.Location = New Point(68, 87)
        SearchEmployee.Margin = New Padding(2)
        SearchEmployee.Name = "SearchEmployee"
        SearchEmployee.Size = New Size(242, 23)
        SearchEmployee.TabIndex = 17
        ' 
        ' btnExportToWord
        ' 
        btnExportToWord.FlatStyle = FlatStyle.Flat
        btnExportToWord.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnExportToWord.Location = New Point(989, 654)
        btnExportToWord.Margin = New Padding(2)
        btnExportToWord.Name = "btnExportToWord"
        btnExportToWord.Size = New Size(75, 34)
        btnExportToWord.TabIndex = 18
        btnExportToWord.Text = "Print"
        btnExportToWord.UseVisualStyleBackColor = True
        ' 
        ' FormProfile
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.White
        ClientSize = New Size(1154, 699)
        Controls.Add(btnExportToWord)
        Controls.Add(Label2)
        Controls.Add(btnNext)
        Controls.Add(btnPrevious)
        Controls.Add(DataGridView1)
        Controls.Add(Panel1)
        Controls.Add(Label1)
        Controls.Add(ViewProfileControl)
        Controls.Add(txtPatientSearch)
        Controls.Add(SearchEmployee)
        Controls.Add(btnPrint)
        Margin = New Padding(2)
        Name = "FormProfile"
        Text = "FormProfile"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ViewProfileControl.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents txtPatientSearch As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label28 As Label
    Friend WithEvents btnPrint As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents TabPage5 As TabPage
    Friend WithEvents TabPage4 As TabPage
    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents ViewProfileControl As TabControl
    Friend WithEvents TabPage6 As TabPage
    Friend WithEvents PrintDialog1 As PrintDialog
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents btnNext As Button
    Friend WithEvents btnPrevious As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents SearchEmployee As TextBox
    Friend WithEvents btnExportToWord As Button
End Class

