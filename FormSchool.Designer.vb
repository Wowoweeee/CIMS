
Imports MySql.Data.MySqlClient

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormSchool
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
        ViewSchoolControl = New TabControl()
        TabPage1 = New TabPage()
        TabPage2 = New TabPage()
        TabPage3 = New TabPage()
        TabPage4 = New TabPage()
        Panel1 = New Panel()
        Label28 = New Label()
        ViewSchoolControl.SuspendLayout()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' ViewSchoolControl
        ' 
        ViewSchoolControl.Appearance = TabAppearance.FlatButtons
        ViewSchoolControl.Controls.Add(TabPage1)
        ViewSchoolControl.Controls.Add(TabPage2)
        ViewSchoolControl.Controls.Add(TabPage3)
        ViewSchoolControl.Controls.Add(TabPage4)
        ViewSchoolControl.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        ViewSchoolControl.Location = New Point(11, 68)
        ViewSchoolControl.Margin = New Padding(2)
        ViewSchoolControl.Name = "ViewSchoolControl"
        ViewSchoolControl.Padding = New Point(10, 6)
        ViewSchoolControl.SelectedIndex = 0
        ViewSchoolControl.Size = New Size(1119, 680)
        ViewSchoolControl.TabIndex = 10
        ' 
        ' TabPage1
        ' 
        TabPage1.BackColor = Color.White
        TabPage1.Location = New Point(4, 35)
        TabPage1.Margin = New Padding(2)
        TabPage1.Name = "TabPage1"
        TabPage1.Padding = New Padding(2)
        TabPage1.Size = New Size(1111, 641)
        TabPage1.TabIndex = 0
        TabPage1.Text = "Services"
        ' 
        ' TabPage2
        ' 
        TabPage2.BackColor = Color.White
        TabPage2.Location = New Point(4, 35)
        TabPage2.Margin = New Padding(2)
        TabPage2.Name = "TabPage2"
        TabPage2.Padding = New Padding(2)
        TabPage2.Size = New Size(1111, 641)
        TabPage2.TabIndex = 1
        TabPage2.Text = "Accomplishment"
        ' 
        ' TabPage3
        ' 
        TabPage3.BackColor = Color.White
        TabPage3.Location = New Point(4, 35)
        TabPage3.Margin = New Padding(2)
        TabPage3.Name = "TabPage3"
        TabPage3.Padding = New Padding(2)
        TabPage3.Size = New Size(1111, 641)
        TabPage3.TabIndex = 2
        TabPage3.Text = "Recommendation/Challenges"
        ' 
        ' TabPage4
        ' 
        TabPage4.BackColor = Color.White
        TabPage4.Location = New Point(4, 35)
        TabPage4.Margin = New Padding(2)
        TabPage4.Name = "TabPage4"
        TabPage4.Padding = New Padding(2)
        TabPage4.Size = New Size(1111, 641)
        TabPage4.TabIndex = 3
        TabPage4.Text = "Health Nursing Program"
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Panel1.Controls.Add(Label28)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(0, 0)
        Panel1.Margin = New Padding(2)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1141, 64)
        Panel1.TabIndex = 11
        ' 
        ' Label28
        ' 
        Label28.AutoSize = True
        Label28.Font = New Font("Lucida Fax", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label28.ForeColor = Color.White
        Label28.Location = New Point(10, 13)
        Label28.Margin = New Padding(2, 0, 2, 0)
        Label28.Name = "Label28"
        Label28.Size = New Size(133, 32)
        Label28.TabIndex = 10
        Label28.Text = "SCHOOL"
        ' 
        ' FormSchool
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.White
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1141, 749)
        Controls.Add(Panel1)
        Controls.Add(ViewSchoolControl)
        Margin = New Padding(2)
        Name = "FormSchool"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form School"
        ViewSchoolControl.ResumeLayout(False)
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents ViewSchoolControl As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents TabPage4 As TabPage
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label28 As Label
    Friend WithEvents pictureHNP As PictureBox
End Class





















