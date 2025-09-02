<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class AnalysisBMI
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(AnalysisBMI))
        Panel1 = New Panel()
        Panel8 = New Panel()
        PanelBMIInformation = New Panel()
        btnPrint = New Button()
        Label1 = New Label()
        combo_schoolentry = New ComboBox()
        PanelBMI = New Panel()
        Label37 = New Label()
        Label34 = New Label()
        Label35 = New Label()
        Label36 = New Label()
        Panel2 = New Panel()
        Panel3 = New Panel()
        Label3 = New Label()
        Label2 = New Label()
        Label8 = New Label()
        PrintDocument1 = New Printing.PrintDocument()
        PrintPreviewDialog1 = New PrintPreviewDialog()
        PrintDialog1 = New PrintDialog()
        Panel1.SuspendLayout()
        Panel8.SuspendLayout()
        PanelBMIInformation.SuspendLayout()
        PanelBMI.SuspendLayout()
        Panel3.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.White
        Panel1.Controls.Add(Panel8)
        Panel1.Location = New Point(3, 3)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1069, 556)
        Panel1.TabIndex = 35
        ' 
        ' Panel8
        ' 
        Panel8.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Panel8.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Panel8.BackColor = Color.White
        Panel8.Controls.Add(PanelBMIInformation)
        Panel8.Controls.Add(combo_schoolentry)
        Panel8.Controls.Add(PanelBMI)
        Panel8.Controls.Add(Panel2)
        Panel8.Controls.Add(Panel3)
        Panel8.Font = New Font("Microsoft Sans Serif", 9.75F)
        Panel8.Location = New Point(3, 3)
        Panel8.Name = "Panel8"
        Panel8.Size = New Size(1063, 520)
        Panel8.TabIndex = 33
        ' 
        ' PanelBMIInformation
        ' 
        PanelBMIInformation.BackColor = Color.White
        PanelBMIInformation.Controls.Add(btnPrint)
        PanelBMIInformation.Controls.Add(Label1)
        PanelBMIInformation.Location = New Point(379, 27)
        PanelBMIInformation.Name = "PanelBMIInformation"
        PanelBMIInformation.Size = New Size(683, 474)
        PanelBMIInformation.TabIndex = 58
        ' 
        ' btnPrint
        ' 
        btnPrint.BackColor = Color.White
        btnPrint.FlatStyle = FlatStyle.Flat
        btnPrint.Font = New Font("Segoe UI", 9.75F)
        btnPrint.Location = New Point(615, 4)
        btnPrint.Name = "btnPrint"
        btnPrint.Size = New Size(63, 30)
        btnPrint.TabIndex = 40
        btnPrint.Text = "Print"
        btnPrint.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(17, 342)
        Label1.Name = "Label1"
        Label1.Size = New Size(593, 45)
        Label1.TabIndex = 0
        Label1.Text = resources.GetString("Label1.Text")
        ' 
        ' combo_schoolentry
        ' 
        combo_schoolentry.BackColor = Color.White
        combo_schoolentry.FlatStyle = FlatStyle.Flat
        combo_schoolentry.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        combo_schoolentry.FormattingEnabled = True
        combo_schoolentry.Items.AddRange(New Object() {"2024-2025", "2025-2026", "2026-2027", "2027-2028", "2028-2029", "2030-2031", "2031-2032", "2032-2033", "2033-2034", "2034-2035", "2035-2036"})
        combo_schoolentry.Location = New Point(253, 26)
        combo_schoolentry.Name = "combo_schoolentry"
        combo_schoolentry.Size = New Size(121, 25)
        combo_schoolentry.TabIndex = 33
        combo_schoolentry.Text = "2024-2025"
        ' 
        ' PanelBMI
        ' 
        PanelBMI.BackColor = Color.White
        PanelBMI.Controls.Add(Label37)
        PanelBMI.Controls.Add(Label34)
        PanelBMI.Controls.Add(Label35)
        PanelBMI.Controls.Add(Label36)
        PanelBMI.Location = New Point(16, 45)
        PanelBMI.Name = "PanelBMI"
        PanelBMI.Size = New Size(357, 409)
        PanelBMI.TabIndex = 56
        ' 
        ' Label37
        ' 
        Label37.AutoSize = True
        Label37.BackColor = Color.White
        Label37.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label37.ForeColor = Color.Black
        Label37.Location = New Point(29, 386)
        Label37.Name = "Label37"
        Label37.Size = New Size(82, 16)
        Label37.TabIndex = 52
        Label37.Text = "Underweight"
        ' 
        ' Label34
        ' 
        Label34.AutoSize = True
        Label34.BackColor = Color.White
        Label34.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label34.ForeColor = Color.Black
        Label34.Location = New Point(307, 386)
        Label34.Name = "Label34"
        Label34.Size = New Size(48, 16)
        Label34.TabIndex = 55
        Label34.Text = "Obese"
        ' 
        ' Label35
        ' 
        Label35.AutoSize = True
        Label35.BackColor = Color.White
        Label35.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label35.ForeColor = Color.Black
        Label35.Location = New Point(216, 386)
        Label35.Name = "Label35"
        Label35.Size = New Size(74, 16)
        Label35.TabIndex = 54
        Label35.Text = "Overweight"
        ' 
        ' Label36
        ' 
        Label36.AutoSize = True
        Label36.BackColor = Color.White
        Label36.Font = New Font("Microsoft Sans Serif", 9.75F)
        Label36.ForeColor = Color.Black
        Label36.Location = New Point(118, 386)
        Label36.Name = "Label36"
        Label36.Size = New Size(89, 16)
        Label36.TabIndex = 53
        Label36.Text = "Normalweight"
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.White
        Panel2.Location = New Point(18, 45)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(353, 409)
        Panel2.TabIndex = 59
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Panel3.Controls.Add(Label3)
        Panel3.Controls.Add(Label2)
        Panel3.Controls.Add(Label8)
        Panel3.Location = New Point(-2, 0)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(1062, 25)
        Panel3.TabIndex = 60
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Label3.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.White
        Label3.Location = New Point(5, 2)
        Label3.Name = "Label3"
        Label3.Size = New Size(134, 20)
        Label3.TabIndex = 32
        Label3.Text = "BMI ANALYSIS"
        Label3.TextAlign = ContentAlignment.TopCenter
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Label2.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.White
        Label2.Location = New Point(5, 1)
        Label2.Name = "Label2"
        Label2.Size = New Size(134, 20)
        Label2.TabIndex = 31
        Label2.Text = "BMI ANALYSIS"
        Label2.TextAlign = ContentAlignment.TopCenter
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Label8.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = Color.White
        Label8.Location = New Point(5, 1)
        Label8.Name = "Label8"
        Label8.Size = New Size(134, 20)
        Label8.TabIndex = 30
        Label8.Text = "BMI ANALYSIS"
        Label8.TextAlign = ContentAlignment.TopCenter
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
        ' PrintDialog1
        ' 
        PrintDialog1.UseEXDialog = True
        ' 
        ' AnalysisBMI
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(Panel1)
        Name = "AnalysisBMI"
        Size = New Size(1072, 556)
        Panel1.ResumeLayout(False)
        Panel8.ResumeLayout(False)
        PanelBMIInformation.ResumeLayout(False)
        PanelBMIInformation.PerformLayout()
        PanelBMI.ResumeLayout(False)
        PanelBMI.PerformLayout()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        ResumeLayout(False)
    End Sub
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel8 As Panel
    Friend WithEvents PanelBMIInformation As Panel
    Friend WithEvents Label34 As Label
    Friend WithEvents combo_schoolentry As ComboBox
    Friend WithEvents Label35 As Label
    Friend WithEvents Label36 As Label
    Friend WithEvents Label37 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents PanelBMI As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents btnPrint As Button
    Friend WithEvents PrintDocument1 As Printing.PrintDocument
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents PrintDialog1 As PrintDialog
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label

End Class
