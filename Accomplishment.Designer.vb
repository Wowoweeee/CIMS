<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Accomplishment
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Accomplishment))
        Panel1 = New Panel()
        Label2 = New Label()
        PrintPreviewDialog1 = New PrintPreviewDialog()
        Panel2 = New Panel()
        pictureboxAccomplishment = New PictureBox()
        btnAdd = New Button()
        btnPrint = New Button()
        CType(pictureboxAccomplishment, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.White
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(0, 0)
        Panel1.TabIndex = 0
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.White
        Label2.Location = New Point(0, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(348, 21)
        Label2.TabIndex = 171
        Label2.Text = "SCHOOL CLINIC ACCOMPLISHMENT REPORT "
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
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Panel2.Location = New Point(0, 0)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1258, 26)
        Panel2.TabIndex = 234
        ' 
        ' pictureboxAccomplishment
        ' 
        pictureboxAccomplishment.Location = New Point(157, 27)
        pictureboxAccomplishment.Name = "pictureboxAccomplishment"
        pictureboxAccomplishment.Size = New Size(787, 628)
        pictureboxAccomplishment.TabIndex = 235
        pictureboxAccomplishment.TabStop = False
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
        btnAdd.TabIndex = 237
        btnAdd.Text = "Add"
        btnAdd.UseVisualStyleBackColor = False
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
        btnPrint.TabIndex = 236
        btnPrint.Text = "Print"
        btnPrint.UseVisualStyleBackColor = False
        ' 
        ' Accomplishment
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        Controls.Add(btnAdd)
        Controls.Add(btnPrint)
        Controls.Add(pictureboxAccomplishment)
        Controls.Add(Label2)
        Controls.Add(Panel1)
        Controls.Add(Panel2)
        Name = "Accomplishment"
        Size = New Size(1258, 753)
        CType(pictureboxAccomplishment, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents Panel2 As Panel
    Friend WithEvents pictureboxAccomplishment As PictureBox
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnPrint As Button

End Class
