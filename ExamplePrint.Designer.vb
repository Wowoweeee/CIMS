<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ExamplePrint
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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
        btnprint = New Button()
        btnAdd = New Button()
        Panel1 = New Panel()
        SuspendLayout()
        ' 
        ' btnprint
        ' 
        btnprint.FlatStyle = FlatStyle.Flat
        btnprint.Location = New Point(31, 25)
        btnprint.Name = "btnprint"
        btnprint.Size = New Size(82, 41)
        btnprint.TabIndex = 0
        btnprint.Text = "Print"
        btnprint.UseVisualStyleBackColor = True
        ' 
        ' btnAdd
        ' 
        btnAdd.BackColor = Color.White
        btnAdd.FlatStyle = FlatStyle.Flat
        btnAdd.Font = New Font("Microsoft Sans Serif", 11.25F)
        btnAdd.ForeColor = Color.Black
        btnAdd.Location = New Point(31, 84)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(82, 34)
        btnAdd.TabIndex = 233
        btnAdd.Text = "Add"
        btnAdd.UseVisualStyleBackColor = False
        ' 
        ' Panel1
        ' 
        Panel1.Location = New Point(133, 12)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(861, 643)
        Panel1.TabIndex = 234
        ' 
        ' ExamplePrint
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1221, 667)
        Controls.Add(Panel1)
        Controls.Add(btnAdd)
        Controls.Add(btnprint)
        Name = "ExamplePrint"
        Text = "ExamplePrint"
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnprint As Button
    Friend WithEvents btnAdd As Button
    Friend WithEvents Panel1 As Panel
End Class
