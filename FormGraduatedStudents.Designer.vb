<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormGraduatedStudents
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormGraduatedStudents))
        dvgGraduate = New DataGridView()
        lbl_SchoolYear = New Label()
        Label10 = New Label()
        Panel22 = New Panel()
        Panel21 = New Panel()
        btnRestore = New Button()
        btn_Delete = New Button()
        PictureBox1 = New PictureBox()
        btnPrint = New Button()
        PrintDialog1 = New PrintDialog()
        PrintDocument1 = New Printing.PrintDocument()
        PrintPreviewDialog1 = New PrintPreviewDialog()
        CType(dvgGraduate, ComponentModel.ISupportInitialize).BeginInit()
        Panel22.SuspendLayout()
        Panel21.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' dvgGraduate
        ' 
        dvgGraduate.AllowUserToAddRows = False
        dvgGraduate.AllowUserToDeleteRows = False
        dvgGraduate.BackgroundColor = Color.White
        dvgGraduate.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dvgGraduate.Location = New Point(-1, 99)
        dvgGraduate.Name = "dvgGraduate"
        dvgGraduate.ReadOnly = True
        dvgGraduate.RowHeadersVisible = False
        dvgGraduate.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dvgGraduate.Size = New Size(993, 641)
        dvgGraduate.TabIndex = 12
        ' 
        ' lbl_SchoolYear
        ' 
        lbl_SchoolYear.AutoSize = True
        lbl_SchoolYear.BackColor = Color.White
        lbl_SchoolYear.Font = New Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbl_SchoolYear.ForeColor = Color.Black
        lbl_SchoolYear.Location = New Point(12, 9)
        lbl_SchoolYear.Name = "lbl_SchoolYear"
        lbl_SchoolYear.Size = New Size(16, 24)
        lbl_SchoolYear.TabIndex = 25
        lbl_SchoolYear.Text = "."
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.BackColor = Color.White
        Label10.Font = New Font("Microsoft Sans Serif", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label10.ForeColor = Color.Black
        Label10.Location = New Point(158, 40)
        Label10.Name = "Label10"
        Label10.Size = New Size(195, 29)
        Label10.TabIndex = 24
        Label10.Text = "SCHOOL YEAR"
        ' 
        ' Panel22
        ' 
        Panel22.BackColor = Color.White
        Panel22.Controls.Add(lbl_SchoolYear)
        Panel22.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Panel22.Location = New Point(359, 32)
        Panel22.Name = "Panel22"
        Panel22.Size = New Size(194, 46)
        Panel22.TabIndex = 43
        ' 
        ' Panel21
        ' 
        Panel21.BackColor = Color.White
        Panel21.Controls.Add(btnRestore)
        Panel21.Controls.Add(btn_Delete)
        Panel21.Controls.Add(PictureBox1)
        Panel21.Controls.Add(btnPrint)
        Panel21.Controls.Add(Label10)
        Panel21.Controls.Add(Panel22)
        Panel21.Location = New Point(-1, -1)
        Panel21.Name = "Panel21"
        Panel21.Size = New Size(983, 708)
        Panel21.TabIndex = 49
        ' 
        ' btnRestore
        ' 
        btnRestore.BackColor = Color.White
        btnRestore.FlatStyle = FlatStyle.Flat
        btnRestore.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnRestore.Location = New Point(703, 37)
        btnRestore.Name = "btnRestore"
        btnRestore.Size = New Size(75, 33)
        btnRestore.TabIndex = 52
        btnRestore.Text = "Restore"
        btnRestore.UseVisualStyleBackColor = False
        ' 
        ' btn_Delete
        ' 
        btn_Delete.BackColor = Color.White
        btn_Delete.FlatStyle = FlatStyle.Flat
        btn_Delete.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btn_Delete.ForeColor = Color.White
        btn_Delete.Location = New Point(559, 37)
        btn_Delete.Name = "btn_Delete"
        btn_Delete.Size = New Size(75, 33)
        btn_Delete.TabIndex = 1
        btn_Delete.Text = "Delete All"
        btn_Delete.UseVisualStyleBackColor = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(35, 27)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(117, 53)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 51
        PictureBox1.TabStop = False
        ' 
        ' btnPrint
        ' 
        btnPrint.BackColor = Color.White
        btnPrint.FlatStyle = FlatStyle.Flat
        btnPrint.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnPrint.Location = New Point(782, 37)
        btnPrint.Name = "btnPrint"
        btnPrint.Size = New Size(75, 33)
        btnPrint.TabIndex = 50
        btnPrint.Text = "Print"
        btnPrint.UseVisualStyleBackColor = False
        ' 
        ' PrintDialog1
        ' 
        PrintDialog1.UseEXDialog = True
        ' 
        ' PrintDocument1
        ' 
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
        ' FormGraduatedStudents
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        ClientSize = New Size(979, 749)
        Controls.Add(dvgGraduate)
        Controls.Add(Panel21)
        Name = "FormGraduatedStudents"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FormGraduatedStudents"
        CType(dvgGraduate, ComponentModel.ISupportInitialize).EndInit()
        Panel22.ResumeLayout(False)
        Panel22.PerformLayout()
        Panel21.ResumeLayout(False)
        Panel21.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub
    Friend WithEvents dvgGraduate As DataGridView
    Friend WithEvents lbl_SchoolYear As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Panel22 As Panel
    Friend WithEvents Panel21 As Panel
    Friend WithEvents btnPrint As Button
    Friend WithEvents PrintDialog1 As PrintDialog
    Friend WithEvents PrintDocument1 As Printing.PrintDocument
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btn_Delete As Button
    Friend WithEvents btnRestore As Button
End Class
