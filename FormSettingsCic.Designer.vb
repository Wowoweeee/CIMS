<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormSettingsCic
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormSettingsCic))
        Panel1 = New Panel()
        Label28 = New Label()
        PrintDialog1 = New PrintDialog()
        PrintPreviewDialog1 = New PrintPreviewDialog()
        btn_AccountSettings = New Button()
        btnArchive = New Button()
        Btn_HelpCenter = New Button()
        btnGraduatedStudents = New Button()
        btnBackup = New Button()
        btnRestore = New Button()
        logoutCic = New Button()
        Panel1.SuspendLayout()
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
        Panel1.Size = New Size(298, 64)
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
        Label28.Size = New Size(130, 32)
        Label28.TabIndex = 10
        Label28.Text = "Settings"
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
        ' btn_AccountSettings
        ' 
        btn_AccountSettings.FlatStyle = FlatStyle.System
        btn_AccountSettings.Font = New Font("Segoe UI", 9.75F)
        btn_AccountSettings.Location = New Point(-2, 62)
        btn_AccountSettings.Name = "btn_AccountSettings"
        btn_AccountSettings.Size = New Size(302, 46)
        btn_AccountSettings.TabIndex = 12
        btn_AccountSettings.Text = "Account"
        btn_AccountSettings.UseVisualStyleBackColor = True
        ' 
        ' btnArchive
        ' 
        btnArchive.FlatStyle = FlatStyle.System
        btnArchive.Font = New Font("Segoe UI", 9.75F)
        btnArchive.Location = New Point(0, 106)
        btnArchive.Name = "btnArchive"
        btnArchive.Size = New Size(300, 46)
        btnArchive.TabIndex = 14
        btnArchive.Text = "Archive Graduated Students"
        btnArchive.UseVisualStyleBackColor = True
        ' 
        ' Btn_HelpCenter
        ' 
        Btn_HelpCenter.FlatStyle = FlatStyle.System
        Btn_HelpCenter.Font = New Font("Segoe UI", 9.75F)
        Btn_HelpCenter.Location = New Point(0, 194)
        Btn_HelpCenter.Name = "Btn_HelpCenter"
        Btn_HelpCenter.Size = New Size(300, 46)
        Btn_HelpCenter.TabIndex = 15
        Btn_HelpCenter.Text = "Help Center"
        Btn_HelpCenter.UseVisualStyleBackColor = True
        ' 
        ' btnGraduatedStudents
        ' 
        btnGraduatedStudents.FlatStyle = FlatStyle.System
        btnGraduatedStudents.Font = New Font("Segoe UI", 9.75F)
        btnGraduatedStudents.Location = New Point(0, 150)
        btnGraduatedStudents.Name = "btnGraduatedStudents"
        btnGraduatedStudents.Size = New Size(300, 46)
        btnGraduatedStudents.TabIndex = 16
        btnGraduatedStudents.Text = "View Graduated Students"
        btnGraduatedStudents.UseVisualStyleBackColor = True
        ' 
        ' btnBackup
        ' 
        btnBackup.FlatStyle = FlatStyle.System
        btnBackup.Font = New Font("Segoe UI", 9.75F)
        btnBackup.Location = New Point(0, 238)
        btnBackup.Name = "btnBackup"
        btnBackup.Size = New Size(300, 46)
        btnBackup.TabIndex = 17
        btnBackup.Text = "Back Up Database"
        btnBackup.UseVisualStyleBackColor = True
        ' 
        ' btnRestore
        ' 
        btnRestore.FlatStyle = FlatStyle.System
        btnRestore.Font = New Font("Segoe UI", 9.75F)
        btnRestore.Location = New Point(0, 282)
        btnRestore.Name = "btnRestore"
        btnRestore.Size = New Size(300, 46)
        btnRestore.TabIndex = 18
        btnRestore.Text = "Restore Database"
        btnRestore.UseVisualStyleBackColor = True
        ' 
        ' logoutCic
        ' 
        logoutCic.FlatStyle = FlatStyle.System
        logoutCic.Font = New Font("Segoe UI", 9.75F)
        logoutCic.Location = New Point(-1, 326)
        logoutCic.Name = "logoutCic"
        logoutCic.Size = New Size(300, 46)
        logoutCic.TabIndex = 19
        logoutCic.Text = "Logout"
        logoutCic.UseVisualStyleBackColor = True
        ' 
        ' FormSettingsCic
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.White
        ClientSize = New Size(298, 376)
        Controls.Add(logoutCic)
        Controls.Add(btnRestore)
        Controls.Add(btnBackup)
        Controls.Add(btnGraduatedStudents)
        Controls.Add(Btn_HelpCenter)
        Controls.Add(btnArchive)
        Controls.Add(btn_AccountSettings)
        Controls.Add(Panel1)
        Font = New Font("Segoe UI", 9.75F)
        Margin = New Padding(2)
        Name = "FormSettingsCic"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form Settings Cic"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
    End Sub
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label28 As Label
    Friend WithEvents PrintDialog1 As PrintDialog
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents btn_AccountSettings As Button
    Friend WithEvents btnArchive As Button
    Friend WithEvents Btn_HelpCenter As Button
    Friend WithEvents Btn_Database As Button
    Friend WithEvents btnGraduatedStudents As Button
    Friend WithEvents btnBackup As Button
    Friend WithEvents btnRestore As Button
    Friend WithEvents logoutCic As Button
End Class

