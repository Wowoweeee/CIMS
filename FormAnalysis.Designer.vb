<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormAnalysis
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormAnalysis))
        Panel1 = New Panel()
        Label28 = New Label()
        btnPrint = New Button()
        PrintDialog1 = New PrintDialog()
        PrintPreviewDialog1 = New PrintPreviewDialog()
        TabPage6 = New TabPage()
        TabPage5 = New TabPage()
        TabPage4 = New TabPage()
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
        Panel1.Size = New Size(1093, 68)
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
        Label28.Size = New Size(152, 32)
        Label28.TabIndex = 10
        Label28.Text = "ANALYSIS"
        ' 
        ' btnPrint
        ' 
        btnPrint.Location = New Point(547, 26)
        btnPrint.Margin = New Padding(2)
        btnPrint.Name = "btnPrint"
        btnPrint.Size = New Size(75, 23)
        btnPrint.TabIndex = 10
        btnPrint.Text = "Print"
        btnPrint.UseVisualStyleBackColor = True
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
        ' TabPage6
        ' 
        TabPage6.BackColor = Color.White
        TabPage6.Location = New Point(4, 33)
        TabPage6.Name = "TabPage6"
        TabPage6.Padding = New Padding(3)
        TabPage6.Size = New Size(1065, 564)
        TabPage6.TabIndex = 6
        TabPage6.Text = "Inventory"
        ' 
        ' TabPage5
        ' 
        TabPage5.BackColor = Color.White
        TabPage5.Location = New Point(4, 33)
        TabPage5.Name = "TabPage5"
        TabPage5.Padding = New Padding(3)
        TabPage5.Size = New Size(1065, 564)
        TabPage5.TabIndex = 5
        TabPage5.Text = "Medicine Released"
        ' 
        ' TabPage4
        ' 
        TabPage4.BackColor = Color.White
        TabPage4.Location = New Point(4, 33)
        TabPage4.Margin = New Padding(2)
        TabPage4.Name = "TabPage4"
        TabPage4.Padding = New Padding(2)
        TabPage4.Size = New Size(1065, 564)
        TabPage4.TabIndex = 3
        TabPage4.Text = "Dental"
        ' 
        ' TabPage2
        ' 
        TabPage2.BackColor = Color.White
        TabPage2.Location = New Point(4, 33)
        TabPage2.Margin = New Padding(2)
        TabPage2.Name = "TabPage2"
        TabPage2.Padding = New Padding(2)
        TabPage2.Size = New Size(1065, 564)
        TabPage2.TabIndex = 1
        TabPage2.Text = "BMI"
        ' 
        ' TabPage1
        ' 
        TabPage1.BackColor = Color.White
        TabPage1.Location = New Point(4, 33)
        TabPage1.Margin = New Padding(2)
        TabPage1.Name = "TabPage1"
        TabPage1.Padding = New Padding(2)
        TabPage1.Size = New Size(1065, 564)
        TabPage1.TabIndex = 0
        TabPage1.Text = "Common Cases"
        ' 
        ' ViewGenerateControl
        ' 
        ViewGenerateControl.Appearance = TabAppearance.FlatButtons
        ViewGenerateControl.Controls.Add(TabPage1)
        ViewGenerateControl.Controls.Add(TabPage2)
        ViewGenerateControl.Controls.Add(TabPage4)
        ViewGenerateControl.Controls.Add(TabPage5)
        ViewGenerateControl.Controls.Add(TabPage6)
        ViewGenerateControl.Location = New Point(20, 87)
        ViewGenerateControl.Margin = New Padding(2)
        ViewGenerateControl.Name = "ViewGenerateControl"
        ViewGenerateControl.Padding = New Point(10, 6)
        ViewGenerateControl.SelectedIndex = 0
        ViewGenerateControl.Size = New Size(1073, 601)
        ViewGenerateControl.TabIndex = 7
        ' 
        ' FormAnalysis
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.White
        ClientSize = New Size(1093, 699)
        Controls.Add(Panel1)
        Controls.Add(btnPrint)
        Controls.Add(ViewGenerateControl)
        Margin = New Padding(2)
        Name = "FormAnalysis"
        Text = "Form Analysis"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ViewGenerateControl.ResumeLayout(False)
        ResumeLayout(False)
    End Sub
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label28 As Label
    Friend WithEvents btnPrint As Button
    Friend WithEvents PrintDialog1 As PrintDialog
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents TabPage6 As TabPage
    Friend WithEvents TabPage5 As TabPage
    Friend WithEvents TabPage4 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents ViewGenerateControl As TabControl
End Class

