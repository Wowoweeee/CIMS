<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class AnalysisNoOfPatients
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
        Panel1 = New Panel()
        ComboBox1 = New ComboBox()
        Panel6 = New Panel()
        combo_schoolentry = New ComboBox()
        Label5 = New Label()
        PictureBox_PatientCount = New PictureBox()
        Panel1.SuspendLayout()
        Panel6.SuspendLayout()
        CType(PictureBox_PatientCount, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.White
        Panel1.Controls.Add(ComboBox1)
        Panel1.Controls.Add(Panel6)
        Panel1.Location = New Point(3, 3)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1036, 556)
        Panel1.TabIndex = 35
        ' 
        ' ComboBox1
        ' 
        ComboBox1.BackColor = Color.White
        ComboBox1.FlatStyle = FlatStyle.Flat
        ComboBox1.Font = New Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        ComboBox1.FormattingEnabled = True
        ComboBox1.Items.AddRange(New Object() {"2020-2021", "2021-2022", "2022-2023", "2023-2024", "2024-2025", "2025-2026", "2026-2027", "2027-2028", "2028-2029", "2030-2031", "2031-2032", "2032-2033", "2033-2034", "2034-2035", "2035-2036"})
        ComboBox1.Location = New Point(-504, -124)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(121, 20)
        ComboBox1.TabIndex = 35
        ComboBox1.Text = "2024-2025"
        ' 
        ' Panel6
        ' 
        Panel6.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Panel6.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Panel6.Controls.Add(combo_schoolentry)
        Panel6.Controls.Add(Label5)
        Panel6.Controls.Add(PictureBox_PatientCount)
        Panel6.Location = New Point(3, 3)
        Panel6.Name = "Panel6"
        Panel6.Size = New Size(1138, 550)
        Panel6.TabIndex = 36
        ' 
        ' combo_schoolentry
        ' 
        combo_schoolentry.BackColor = Color.White
        combo_schoolentry.FlatStyle = FlatStyle.Flat
        combo_schoolentry.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        combo_schoolentry.FormattingEnabled = True
        combo_schoolentry.Items.AddRange(New Object() {"2020-2021", "2021-2022", "2022-2023", "2023-2024", "2024-2025", "2025-2026", "2026-2027", "2027-2028", "2028-2029", "2030-2031", "2031-2032", "2032-2033", "2033-2034", "2034-2035", "2035-2036"})
        combo_schoolentry.Location = New Point(513, 3)
        combo_schoolentry.Name = "combo_schoolentry"
        combo_schoolentry.Size = New Size(121, 25)
        combo_schoolentry.TabIndex = 37
        combo_schoolentry.Text = "2024-2025"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.White
        Label5.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.Black
        Label5.Location = New Point(3, 10)
        Label5.Name = "Label5"
        Label5.Size = New Size(218, 20)
        Label5.TabIndex = 30
        Label5.Text = "TOTAL NO. OF PATIENTS"
        Label5.TextAlign = ContentAlignment.TopCenter
        ' 
        ' PictureBox_PatientCount
        ' 
        PictureBox_PatientCount.BackColor = Color.White
        PictureBox_PatientCount.Location = New Point(-4, -10)
        PictureBox_PatientCount.Name = "PictureBox_PatientCount"
        PictureBox_PatientCount.Size = New Size(511, 350)
        PictureBox_PatientCount.TabIndex = 30
        PictureBox_PatientCount.TabStop = False
        ' 
        ' AnalysisNoOfPatients
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(Panel1)
        Name = "AnalysisNoOfPatients"
        Size = New Size(940, 561)
        Panel1.ResumeLayout(False)
        Panel6.ResumeLayout(False)
        Panel6.PerformLayout()
        CType(PictureBox_PatientCount, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub
    Friend WithEvents Panel1 As Panel
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents Panel6 As Panel
    Friend WithEvents Label5 As Label
    Friend WithEvents PictureBox_PatientCount As PictureBox
    Friend WithEvents combo_schoolentry As ComboBox

End Class
