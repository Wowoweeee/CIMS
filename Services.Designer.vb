<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Services
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Services))
        Label6 = New Label()
        btnPrint = New Button()
        PrintPreviewDialog1 = New PrintPreviewDialog()
        btnAdd = New Button()
        Panel1 = New Panel()
        pictureboxServices = New PictureBox()
        CType(pictureboxServices, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Label6.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.White
        Label6.Location = New Point(3, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(204, 21)
        Label6.TabIndex = 226
        Label6.Text = "SCHOOL CLINIC SERVICES"
        ' 
        ' btnPrint
        ' 
        btnPrint.BackColor = Color.White
        btnPrint.FlatStyle = FlatStyle.Flat
        btnPrint.Font = New Font("Microsoft Sans Serif", 11.25F)
        btnPrint.ForeColor = Color.Black
        btnPrint.Location = New Point(3, 67)
        btnPrint.Name = "btnPrint"
        btnPrint.Size = New Size(148, 36)
        btnPrint.TabIndex = 230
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
        ' btnAdd
        ' 
        btnAdd.BackColor = Color.White
        btnAdd.FlatStyle = FlatStyle.Flat
        btnAdd.Font = New Font("Microsoft Sans Serif", 11.25F)
        btnAdd.ForeColor = Color.Black
        btnAdd.Location = New Point(3, 27)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(150, 34)
        btnAdd.TabIndex = 232
        btnAdd.Text = "Add"
        btnAdd.UseVisualStyleBackColor = False
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Panel1.Location = New Point(-20, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1131, 26)
        Panel1.TabIndex = 233
        ' 
        ' pictureboxServices
        ' 
        pictureboxServices.Location = New Point(157, 27)
        pictureboxServices.Name = "pictureboxServices"
        pictureboxServices.Size = New Size(787, 628)
        pictureboxServices.TabIndex = 234
        pictureboxServices.TabStop = False
        ' 
        ' Services
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        Controls.Add(pictureboxServices)
        Controls.Add(Label6)
        Controls.Add(Panel1)
        Controls.Add(btnAdd)
        Controls.Add(btnPrint)
        Name = "Services"
        Size = New Size(1111, 746)
        CType(pictureboxServices, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents Label6 As Label
    Friend WithEvents btnPrint As Button
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents btnAdd As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents pictureboxServices As PictureBox

End Class
