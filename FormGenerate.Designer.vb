<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormGenerate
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormGenerate))
        Panel1 = New Panel()
        Label28 = New Label()
        PrintDialog1 = New PrintDialog()
        PrintPreviewDialog1 = New PrintPreviewDialog()
        TabPage5 = New TabPage()
        TabPage4 = New TabPage()
        TabPage3 = New TabPage()
        TabPage2 = New TabPage()
        TabPage1 = New TabPage()
        ViewGenerateControl = New TabControl()
        Panel1.SuspendLayout()
        ViewGenerateControl.SuspendLayout()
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
        Panel1.Size = New Size(1093, 64)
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
        Label28.Size = New Size(291, 32)
        Label28.TabIndex = 10
        Label28.Text = "GENERATE REPORT"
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
        ' TabPage5
        ' 
        TabPage5.BackColor = Color.White
        TabPage5.Location = New Point(4, 33)
        TabPage5.Name = "TabPage5"
        TabPage5.Padding = New Padding(3)
        TabPage5.Size = New Size(1065, 598)
        TabPage5.TabIndex = 5
        TabPage5.Text = "Inventory"
        ' 
        ' TabPage4
        ' 
        TabPage4.BackColor = Color.White
        TabPage4.Location = New Point(4, 33)
        TabPage4.Margin = New Padding(2)
        TabPage4.Name = "TabPage4"
        TabPage4.Padding = New Padding(2)
        TabPage4.Size = New Size(1065, 598)
        TabPage4.TabIndex = 3
        TabPage4.Text = "Dental"
        ' 
        ' TabPage3
        ' 
        TabPage3.BackColor = Color.White
        TabPage3.Location = New Point(4, 33)
        TabPage3.Margin = New Padding(2)
        TabPage3.Name = "TabPage3"
        TabPage3.Padding = New Padding(2)
        TabPage3.Size = New Size(1065, 598)
        TabPage3.TabIndex = 2
        TabPage3.Text = "No. of Patients"
        ' 
        ' TabPage2
        ' 
        TabPage2.BackColor = Color.White
        TabPage2.Location = New Point(4, 33)
        TabPage2.Margin = New Padding(2)
        TabPage2.Name = "TabPage2"
        TabPage2.Padding = New Padding(2)
        TabPage2.Size = New Size(1065, 598)
        TabPage2.TabIndex = 1
        TabPage2.Text = "BMI"
        ' 
        ' TabPage1
        ' 
        TabPage1.BackColor = Color.White
        TabPage1.Location = New Point(4, 35)
        TabPage1.Margin = New Padding(2)
        TabPage1.Name = "TabPage1"
        TabPage1.Padding = New Padding(2)
        TabPage1.Size = New Size(1065, 596)
        TabPage1.TabIndex = 0
        TabPage1.Text = "Common Cases"
        ' 
        ' ViewGenerateControl
        ' 
        ViewGenerateControl.Appearance = TabAppearance.FlatButtons
        ViewGenerateControl.Controls.Add(TabPage1)
        ViewGenerateControl.Controls.Add(TabPage2)
        ViewGenerateControl.Controls.Add(TabPage3)
        ViewGenerateControl.Controls.Add(TabPage4)
        ViewGenerateControl.Controls.Add(TabPage5)
        ViewGenerateControl.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        ViewGenerateControl.Location = New Point(20, 87)
        ViewGenerateControl.Margin = New Padding(2)
        ViewGenerateControl.Name = "ViewGenerateControl"
        ViewGenerateControl.Padding = New Point(10, 6)
        ViewGenerateControl.SelectedIndex = 0
        ViewGenerateControl.Size = New Size(1073, 635)
        ViewGenerateControl.TabIndex = 7
        ' 
        ' FormGenerate
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.White
        ClientSize = New Size(1093, 749)
        Controls.Add(Panel1)
        Controls.Add(ViewGenerateControl)
        Margin = New Padding(2)
        Name = "FormGenerate"
        Text = "Form Generate"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ViewGenerateControl.ResumeLayout(False)
        ResumeLayout(False)
    End Sub
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label28 As Label
    Friend WithEvents PrintDialog1 As PrintDialog
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents TabPage5 As TabPage
    Friend WithEvents TabPage4 As TabPage
    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents ViewGenerateControl As TabControl
End Class

