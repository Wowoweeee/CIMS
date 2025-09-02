<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Dental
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Dental))
        Label1 = New Label()
        comboBoxYear = New ComboBox()
        PrintDocument1 = New Printing.PrintDocument()
        PrintDialog1 = New PrintDialog()
        PrintPreviewDialog1 = New PrintPreviewDialog()
        btnPrint = New Button()
        Label17 = New Label()
        Label16 = New Label()
        PictureBox1 = New PictureBox()
        Label2 = New Label()
        PanelDental = New Panel()
        Label10 = New Label()
        Label9 = New Label()
        Label8 = New Label()
        Label7 = New Label()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label15 = New Label()
        PanelDetails = New Panel()
        Label27 = New Label()
        Label18 = New Label()
        Label11 = New Label()
        pictureBoxDental = New Panel()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        PanelDental.SuspendLayout()
        PanelDetails.SuspendLayout()
        pictureBoxDental.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(553, 12)
        Label1.Name = "Label1"
        Label1.Size = New Size(101, 20)
        Label1.TabIndex = 41
        Label1.Text = "Selected Year"
        ' 
        ' comboBoxYear
        ' 
        comboBoxYear.FlatStyle = FlatStyle.Flat
        comboBoxYear.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        comboBoxYear.FormattingEnabled = True
        comboBoxYear.ItemHeight = 17
        comboBoxYear.Items.AddRange(New Object() {"2024-2025", "2025-2026", "2026-2027", "2027-2028", "2028-2029", "2029-2030"})
        comboBoxYear.Location = New Point(659, 11)
        comboBoxYear.Name = "comboBoxYear"
        comboBoxYear.Size = New Size(94, 25)
        comboBoxYear.TabIndex = 40
        comboBoxYear.Text = "2024-2025"
        ' 
        ' PrintDocument1
        ' 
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
        ' btnPrint
        ' 
        btnPrint.BackColor = Color.White
        btnPrint.FlatStyle = FlatStyle.Flat
        btnPrint.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnPrint.Location = New Point(759, 9)
        btnPrint.Name = "btnPrint"
        btnPrint.Size = New Size(75, 27)
        btnPrint.TabIndex = 42
        btnPrint.Text = "Print"
        btnPrint.UseVisualStyleBackColor = False
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.Font = New Font("Lucida Fax", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label17.Location = New Point(525, 464)
        Label17.Name = "Label17"
        Label17.Size = New Size(258, 15)
        Label17.TabIndex = 26
        Label17.Text = "Prepared By: Joed Brymon Llauderes"
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Font = New Font("Lucida Fax", 19.8000011F, FontStyle.Bold)
        Label16.Location = New Point(325, 12)
        Label16.Name = "Label16"
        Label16.Size = New Size(291, 32)
        Label16.TabIndex = 41
        Label16.Text = "STUDENTS DENTAL"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(0, 2)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(100, 50)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 42
        PictureBox1.TabStop = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 1.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(10, 461)
        Label2.Name = "Label2"
        Label2.Size = New Size(911, 3)
        Label2.TabIndex = 44
        Label2.Text = resources.GetString("Label2.Text")
        ' 
        ' PanelDental
        ' 
        PanelDental.Controls.Add(Label10)
        PanelDental.Controls.Add(Label9)
        PanelDental.Controls.Add(Label8)
        PanelDental.Controls.Add(Label7)
        PanelDental.Controls.Add(Label6)
        PanelDental.Controls.Add(Label5)
        PanelDental.Controls.Add(Label4)
        PanelDental.Controls.Add(Label3)
        PanelDental.Controls.Add(Label15)
        PanelDental.Location = New Point(16, 47)
        PanelDental.Name = "PanelDental"
        PanelDental.Size = New Size(761, 235)
        PanelDental.TabIndex = 45
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Segoe UI", 1.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label10.ForeColor = Color.Black
        Label10.Location = New Point(-18, 211)
        Label10.Name = "Label10"
        Label10.Size = New Size(926, 6)
        Label10.TabIndex = 53
        Label10.Text = resources.GetString("Label10.Text")
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 1.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label9.ForeColor = Color.Black
        Label9.Location = New Point(-17, 186)
        Label9.Name = "Label9"
        Label9.Size = New Size(926, 6)
        Label9.TabIndex = 52
        Label9.Text = resources.GetString("Label9.Text")
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 1.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = Color.Black
        Label8.Location = New Point(-16, 161)
        Label8.Name = "Label8"
        Label8.Size = New Size(926, 6)
        Label8.TabIndex = 51
        Label8.Text = resources.GetString("Label8.Text")
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 1.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = Color.Black
        Label7.Location = New Point(-16, 136)
        Label7.Name = "Label7"
        Label7.Size = New Size(926, 6)
        Label7.TabIndex = 50
        Label7.Text = resources.GetString("Label7.Text")
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 1.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.Black
        Label6.Location = New Point(-83, 114)
        Label6.Name = "Label6"
        Label6.Size = New Size(926, 6)
        Label6.TabIndex = 49
        Label6.Text = resources.GetString("Label6.Text")
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 1.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.Black
        Label5.Location = New Point(-16, 86)
        Label5.Name = "Label5"
        Label5.Size = New Size(926, 6)
        Label5.TabIndex = 48
        Label5.Text = resources.GetString("Label5.Text")
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 1.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.Black
        Label4.Location = New Point(-15, 60)
        Label4.Name = "Label4"
        Label4.Size = New Size(926, 6)
        Label4.TabIndex = 47
        Label4.Text = resources.GetString("Label4.Text")
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 1.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.Black
        Label3.Location = New Point(-15, 31)
        Label3.Name = "Label3"
        Label3.Size = New Size(926, 6)
        Label3.TabIndex = 46
        Label3.Text = resources.GetString("Label3.Text")
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Font = New Font("Segoe UI", 1.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label15.ForeColor = Color.Black
        Label15.Location = New Point(-16, 1)
        Label15.Name = "Label15"
        Label15.Size = New Size(926, 6)
        Label15.TabIndex = 45
        Label15.Text = resources.GetString("Label15.Text")
        ' 
        ' PanelDetails
        ' 
        PanelDetails.Controls.Add(Label27)
        PanelDetails.Location = New Point(16, 288)
        PanelDetails.Name = "PanelDetails"
        PanelDetails.Size = New Size(911, 170)
        PanelDetails.TabIndex = 46
        ' 
        ' Label27
        ' 
        Label27.AutoSize = True
        Label27.Font = New Font("Segoe UI", 1.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label27.ForeColor = Color.Black
        Label27.Location = New Point(178, -241)
        Label27.Name = "Label27"
        Label27.Size = New Size(3, 240)
        Label27.TabIndex = 57
        Label27.Text = resources.GetString("Label27.Text")
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.Font = New Font("Segoe UI", 1.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label18.Location = New Point(10, 481)
        Label18.Name = "Label18"
        Label18.Size = New Size(911, 3)
        Label18.TabIndex = 47
        Label18.Text = resources.GetString("Label18.Text")
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Segoe UI", 1.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label11.ForeColor = Color.Black
        Label11.Location = New Point(0, 281)
        Label11.Name = "Label11"
        Label11.Size = New Size(926, 6)
        Label11.TabIndex = 54
        Label11.Text = resources.GetString("Label11.Text")
        ' 
        ' pictureBoxDental
        ' 
        pictureBoxDental.BackColor = Color.White
        pictureBoxDental.Controls.Add(Label11)
        pictureBoxDental.Controls.Add(Label18)
        pictureBoxDental.Controls.Add(PanelDetails)
        pictureBoxDental.Controls.Add(PanelDental)
        pictureBoxDental.Controls.Add(Label2)
        pictureBoxDental.Controls.Add(PictureBox1)
        pictureBoxDental.Controls.Add(Label16)
        pictureBoxDental.Controls.Add(Label17)
        pictureBoxDental.Location = New Point(43, 38)
        pictureBoxDental.Name = "pictureBoxDental"
        pictureBoxDental.Size = New Size(926, 489)
        pictureBoxDental.TabIndex = 39
        ' 
        ' Dental
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Controls.Add(btnPrint)
        Controls.Add(Label1)
        Controls.Add(comboBoxYear)
        Controls.Add(pictureBoxDental)
        Name = "Dental"
        Size = New Size(1015, 553)
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        PanelDental.ResumeLayout(False)
        PanelDental.PerformLayout()
        PanelDetails.ResumeLayout(False)
        PanelDetails.PerformLayout()
        pictureBoxDental.ResumeLayout(False)
        pictureBoxDental.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents comboBoxYear As ComboBox
    Friend WithEvents PrintDocument1 As Printing.PrintDocument
    Friend WithEvents PrintDialog1 As PrintDialog
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents Label28 As Label
    Friend WithEvents btnPrint As Button
    Friend WithEvents Label17 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label2 As Label
    Friend WithEvents PanelDental As Panel
    Friend WithEvents Label10 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents PanelDetails As Panel
    Friend WithEvents Label27 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents pictureBoxDental As Panel

End Class
