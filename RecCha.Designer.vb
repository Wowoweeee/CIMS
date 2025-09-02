<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class RecCha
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(RecCha))
        Label6 = New Label()
        PrintPreviewDialog1 = New PrintPreviewDialog()
        Panel1 = New Panel()
        pictureboxRecCha = New PictureBox()
        btnAdd = New Button()
        btnPrint = New Button()
        CType(pictureboxRecCha, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Label6.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.White
        Label6.Location = New Point(2, 1)
        Label6.Name = "Label6"
        Label6.Size = New Size(368, 20)
        Label6.TabIndex = 195
        Label6.Text = "SCHOOL CLINIC RECOMMENDATION/CHALLENGES"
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
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Panel1.Location = New Point(-23, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1134, 24)
        Panel1.TabIndex = 234
        ' 
        ' pictureboxRecCha
        ' 
        pictureboxRecCha.Location = New Point(156, 27)
        pictureboxRecCha.Name = "pictureboxRecCha"
        pictureboxRecCha.Size = New Size(787, 628)
        pictureboxRecCha.TabIndex = 237
        pictureboxRecCha.TabStop = False
        ' 
        ' btnAdd
        ' 
        btnAdd.BackColor = Color.White
        btnAdd.FlatStyle = FlatStyle.Flat
        btnAdd.Font = New Font("Microsoft Sans Serif", 11.25F)
        btnAdd.ForeColor = Color.Black
        btnAdd.Location = New Point(2, 27)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(150, 34)
        btnAdd.TabIndex = 236
        btnAdd.Text = "Add"
        btnAdd.UseVisualStyleBackColor = False
        ' 
        ' btnPrint
        ' 
        btnPrint.BackColor = Color.White
        btnPrint.FlatStyle = FlatStyle.Flat
        btnPrint.Font = New Font("Microsoft Sans Serif", 11.25F)
        btnPrint.ForeColor = Color.Black
        btnPrint.Location = New Point(2, 67)
        btnPrint.Name = "btnPrint"
        btnPrint.Size = New Size(148, 36)
        btnPrint.TabIndex = 235
        btnPrint.Text = "Print"
        btnPrint.UseVisualStyleBackColor = False
        ' 
        ' RecCha
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        Controls.Add(pictureboxRecCha)
        Controls.Add(btnAdd)
        Controls.Add(btnPrint)
        Controls.Add(Label6)
        Controls.Add(Panel1)
        Name = "RecCha"
        Size = New Size(1111, 748)
        CType(pictureboxRecCha, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label6 As Label
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents Panel1 As Panel
    Friend WithEvents pictureboxRecCha As PictureBox
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnPrint As Button

End Class
