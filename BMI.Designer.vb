<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class BMI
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(BMI))
        combo_schoolentry = New ComboBox()
        Label1 = New Label()
        Panel1 = New Panel()
        PanelBMIInformation = New Panel()
        Label11 = New Label()
        Label10 = New Label()
        Label17 = New Label()
        PictureBox1 = New PictureBox()
        Label16 = New Label()
        PanelBMI = New Panel()
        btnPrint = New Button()
        PrintPreviewDialog1 = New PrintPreviewDialog()
        PrintDocument1 = New Printing.PrintDocument()
        PrintDialog1 = New PrintDialog()
        Panel1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' combo_schoolentry
        ' 
        combo_schoolentry.BackColor = Color.White
        combo_schoolentry.FlatStyle = FlatStyle.Flat
        combo_schoolentry.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        combo_schoolentry.FormattingEnabled = True
        combo_schoolentry.Items.AddRange(New Object() {"2024-2025", "2025-2026", "2026-2027", "2027-2028", "2028-2029", "2030-2031", "2031-2032", "2032-2033", "2033-2034", "2034-2035", "2035-2036"})
        combo_schoolentry.Location = New Point(524, 11)
        combo_schoolentry.Name = "combo_schoolentry"
        combo_schoolentry.Size = New Size(121, 25)
        combo_schoolentry.TabIndex = 37
        combo_schoolentry.Text = "2024-2025"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(419, 14)
        Label1.Name = "Label1"
        Label1.Size = New Size(101, 20)
        Label1.TabIndex = 36
        Label1.Text = "Selected Year"
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.White
        Panel1.Controls.Add(PanelBMIInformation)
        Panel1.Controls.Add(Label11)
        Panel1.Controls.Add(Label10)
        Panel1.Controls.Add(Label17)
        Panel1.Controls.Add(PictureBox1)
        Panel1.Controls.Add(Label16)
        Panel1.Controls.Add(PanelBMI)
        Panel1.Location = New Point(43, 40)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(682, 442)
        Panel1.TabIndex = 35
        ' 
        ' PanelBMIInformation
        ' 
        PanelBMIInformation.BackColor = Color.White
        PanelBMIInformation.Location = New Point(16, 66)
        PanelBMIInformation.Name = "PanelBMIInformation"
        PanelBMIInformation.Size = New Size(659, 323)
        PanelBMIInformation.TabIndex = 59
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Segoe UI", 1.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label11.Location = New Point(0, 419)
        Label11.Name = "Label11"
        Label11.Size = New Size(902, 3)
        Label11.TabIndex = 30
        Label11.Text = resources.GetString("Label11.Text")
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Segoe UI", 1.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label10.Location = New Point(-28, 392)
        Label10.Name = "Label10"
        Label10.Size = New Size(902, 3)
        Label10.TabIndex = 29
        Label10.Text = resources.GetString("Label10.Text")
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.Font = New Font("Lucida Fax", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label17.Location = New Point(419, 404)
        Label17.Name = "Label17"
        Label17.Size = New Size(258, 15)
        Label17.TabIndex = 23
        Label17.Text = "Prepared By: Joed Brymon Llauderes"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(16, 10)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(100, 50)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 22
        PictureBox1.TabStop = False
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Font = New Font("Lucida Fax", 19.8000011F, FontStyle.Bold)
        Label16.Location = New Point(251, 28)
        Label16.Name = "Label16"
        Label16.Size = New Size(190, 32)
        Label16.TabIndex = 21
        Label16.Text = "BMI REPORT"
        ' 
        ' PanelBMI
        ' 
        PanelBMI.Location = New Point(192, 28)
        PanelBMI.Name = "PanelBMI"
        PanelBMI.Size = New Size(39, 32)
        PanelBMI.TabIndex = 57
        PanelBMI.Visible = False
        ' 
        ' btnPrint
        ' 
        btnPrint.BackColor = Color.White
        btnPrint.FlatStyle = FlatStyle.Flat
        btnPrint.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnPrint.Location = New Point(650, 11)
        btnPrint.Name = "btnPrint"
        btnPrint.Size = New Size(75, 25)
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
        ' BMI
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Controls.Add(btnPrint)
        Controls.Add(combo_schoolentry)
        Controls.Add(Label1)
        Controls.Add(Panel1)
        Name = "BMI"
        Size = New Size(1015, 553)
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents combo_schoolentry As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label17 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label16 As Label
    Friend WithEvents btnPrint As Button
    Friend WithEvents Label11 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents PanelBMIInformation As Panel
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents PrintDocument1 As Printing.PrintDocument
    Friend WithEvents PrintDialog1 As PrintDialog
    Friend WithEvents PanelBMI As Panel

End Class
