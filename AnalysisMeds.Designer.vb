<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class AnalysisMeds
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(AnalysisMeds))
        PrintPreviewDialog1 = New PrintPreviewDialog()
        PrintDocument1 = New Printing.PrintDocument()
        PrintDialog1 = New PrintDialog()
        Label4 = New Label()
        Panel3 = New Panel()
        Panel4 = New Panel()
        Label5 = New Label()
        panelInformation = New Panel()
        VScrollBar1 = New VScrollBar()
        btnPrint = New Button()
        combo_MedsYear = New ComboBox()
        PictureBoxMeds = New PictureBox()
        Panel5 = New Panel()
        Panel1 = New Panel()
        Label2 = New Label()
        Label1 = New Label()
        Panel2 = New Panel()
        Label3 = New Label()
        PrintDocument2 = New Printing.PrintDocument()
        PrintDocument3 = New Printing.PrintDocument()
        Panel3.SuspendLayout()
        Panel4.SuspendLayout()
        panelInformation.SuspendLayout()
        CType(PictureBoxMeds, ComponentModel.ISupportInitialize).BeginInit()
        Panel5.SuspendLayout()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        SuspendLayout()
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
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.White
        Label4.Location = New Point(17, 7)
        Label4.Name = "Label4"
        Label4.Size = New Size(203, 20)
        Label4.TabIndex = 30
        Label4.Text = "MEDICINES DISPENSE"
        Label4.TextAlign = ContentAlignment.TopCenter
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Panel3.Controls.Add(Panel4)
        Panel3.Controls.Add(Label4)
        Panel3.Location = New Point(4, 3)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(1047, 30)
        Panel3.TabIndex = 154
        ' 
        ' Panel4
        ' 
        Panel4.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Panel4.Controls.Add(Label5)
        Panel4.Location = New Point(2, 1)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(1047, 30)
        Panel4.TabIndex = 155
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.White
        Label5.Location = New Point(17, 7)
        Label5.Name = "Label5"
        Label5.Size = New Size(203, 20)
        Label5.TabIndex = 30
        Label5.Text = "MEDICINES DISPENSE"
        Label5.TextAlign = ContentAlignment.TopCenter
        ' 
        ' panelInformation
        ' 
        panelInformation.Controls.Add(VScrollBar1)
        panelInformation.Controls.Add(btnPrint)
        panelInformation.Controls.Add(combo_MedsYear)
        panelInformation.Location = New Point(601, 33)
        panelInformation.Name = "panelInformation"
        panelInformation.Size = New Size(443, 530)
        panelInformation.TabIndex = 155
        ' 
        ' VScrollBar1
        ' 
        VScrollBar1.Location = New Point(426, 0)
        VScrollBar1.Name = "VScrollBar1"
        VScrollBar1.Size = New Size(17, 1000)
        VScrollBar1.TabIndex = 146
        ' 
        ' btnPrint
        ' 
        btnPrint.BackColor = Color.White
        btnPrint.FlatStyle = FlatStyle.Flat
        btnPrint.Font = New Font("Segoe UI", 9.75F)
        btnPrint.Location = New Point(348, 0)
        btnPrint.Name = "btnPrint"
        btnPrint.Size = New Size(75, 28)
        btnPrint.TabIndex = 145
        btnPrint.Text = "Print"
        btnPrint.UseVisualStyleBackColor = False
        ' 
        ' combo_MedsYear
        ' 
        combo_MedsYear.FormattingEnabled = True
        combo_MedsYear.Location = New Point(270, 5)
        combo_MedsYear.Name = "combo_MedsYear"
        combo_MedsYear.Size = New Size(72, 23)
        combo_MedsYear.TabIndex = 0
        ' 
        ' PictureBoxMeds
        ' 
        PictureBoxMeds.Location = New Point(4, 54)
        PictureBoxMeds.Name = "PictureBoxMeds"
        PictureBoxMeds.Size = New Size(599, 391)
        PictureBoxMeds.TabIndex = 156
        PictureBoxMeds.TabStop = False
        ' 
        ' Panel5
        ' 
        Panel5.Controls.Add(Panel1)
        Panel5.Controls.Add(panelInformation)
        Panel5.Controls.Add(Label1)
        Panel5.Controls.Add(PictureBoxMeds)
        Panel5.Location = New Point(2, 3)
        Panel5.Name = "Panel5"
        Panel5.Size = New Size(1047, 573)
        Panel5.TabIndex = 156
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Panel1.Controls.Add(Label2)
        Panel1.Location = New Point(3, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1047, 30)
        Panel1.TabIndex = 156
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.White
        Label2.Location = New Point(17, 7)
        Label2.Name = "Label2"
        Label2.Size = New Size(203, 20)
        Label2.TabIndex = 30
        Label2.Text = "MEDICINES DISPENSE"
        Label2.TextAlign = ContentAlignment.TopCenter
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(24, 422)
        Label1.Name = "Label1"
        Label1.Size = New Size(571, 60)
        Label1.TabIndex = 0
        Label1.Text = resources.GetString("Label1.Text")
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Panel2.Controls.Add(Label3)
        Panel2.Location = New Point(2, 3)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1047, 30)
        Panel2.TabIndex = 157
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.White
        Label3.Location = New Point(17, 7)
        Label3.Name = "Label3"
        Label3.Size = New Size(203, 20)
        Label3.TabIndex = 30
        Label3.Text = "MEDICINES DISPENSE"
        Label3.TextAlign = ContentAlignment.TopCenter
        ' 
        ' AnalysisMeds
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        Controls.Add(Panel2)
        Controls.Add(Panel3)
        Controls.Add(Panel5)
        Name = "AnalysisMeds"
        Size = New Size(1053, 1661)
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        Panel4.ResumeLayout(False)
        Panel4.PerformLayout()
        panelInformation.ResumeLayout(False)
        CType(PictureBoxMeds, ComponentModel.ISupportInitialize).EndInit()
        Panel5.ResumeLayout(False)
        Panel5.PerformLayout()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        ResumeLayout(False)
    End Sub
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents PrintDocument1 As Printing.PrintDocument
    Friend WithEvents PrintDialog1 As PrintDialog
    Friend WithEvents Label4 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Label5 As Label
    Friend WithEvents panelInformation As Panel
    Friend WithEvents combo_MedsYear As ComboBox
    Friend WithEvents PictureBoxMeds As PictureBox
    Friend WithEvents VScrollBar1 As VScrollBar
    Friend WithEvents btnPrint As Button
    Friend WithEvents Panel5 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label3 As Label
    Friend WithEvents PrintDocument2 As Printing.PrintDocument
    Friend WithEvents PrintDocument3 As Printing.PrintDocument

End Class
