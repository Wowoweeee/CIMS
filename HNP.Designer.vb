<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class HNP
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(HNP))
        Panel1 = New Panel()
        Panel2 = New Panel()
        Label1 = New Label()
        Label7 = New Label()
        Panel3 = New Panel()
        Label6 = New Label()
        PictureBox4 = New PictureBox()
        PictureBox3 = New PictureBox()
        PictureBox2 = New PictureBox()
        Panel2.SuspendLayout()
        Panel3.SuspendLayout()
        CType(PictureBox4, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.Location = New Point(3, 145)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1105, 501)
        Panel1.TabIndex = 0
        ' 
        ' Panel2
        ' 
        Panel2.Controls.Add(PictureBox4)
        Panel2.Controls.Add(PictureBox3)
        Panel2.Controls.Add(PictureBox2)
        Panel2.Controls.Add(Label1)
        Panel2.Controls.Add(Label7)
        Panel2.Location = New Point(5, 25)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1103, 124)
        Panel2.TabIndex = 1
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Arial Black", 8.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(320, 102)
        Label1.Name = "Label1"
        Label1.Size = New Size(184, 15)
        Label1.TabIndex = 9
        Label1.Text = "HEALTH NURSING PROGRAM"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI Semibold", 8.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(531, 4)
        Label7.Name = "Label7"
        Label7.Size = New Size(183, 78)
        Label7.TabIndex = 5
        Label7.Text = "Republic of the Philippines" & vbCrLf & "Region-X" & vbCrLf & "DIVISION OF MISAMIS ORIENTAL" & vbCrLf & "Archdiocese of Cagayan de Oro" & vbCrLf & "XAVIER ACADEMY-INITAO" & vbCrLf & "Poblacion, Initao, Misamis Oriental" & vbCrLf
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Panel3.Controls.Add(Label6)
        Panel3.Location = New Point(-74, -2)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(1258, 26)
        Panel3.TabIndex = 235
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Label6.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.White
        Label6.Location = New Point(82, 3)
        Label6.Name = "Label6"
        Label6.Size = New Size(219, 20)
        Label6.TabIndex = 196
        Label6.Text = "HEALTH NURSING PROGRAM"
        ' 
        ' PictureBox4
        ' 
        PictureBox4.Image = CType(resources.GetObject("PictureBox4.Image"), Image)
        PictureBox4.Location = New Point(128, 2)
        PictureBox4.Name = "PictureBox4"
        PictureBox4.Size = New Size(67, 66)
        PictureBox4.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox4.TabIndex = 12
        PictureBox4.TabStop = False
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), Image)
        PictureBox3.Location = New Point(62, 3)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(69, 66)
        PictureBox3.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox3.TabIndex = 11
        PictureBox3.TabStop = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(0, 3)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(67, 66)
        PictureBox2.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox2.TabIndex = 10
        PictureBox2.TabStop = False
        ' 
        ' HNP
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        Controls.Add(Panel3)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Name = "HNP"
        Size = New Size(1111, 693)
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        CType(PictureBox4, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label6 As Label
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox

End Class
