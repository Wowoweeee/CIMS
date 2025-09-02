<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormInventorylist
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormInventorylist))
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        txt_search = New TextBox()
        PrintPreviewInventory = New PrintPreviewDialog()
        PrintInventory = New Printing.PrintDocument()
        Label15 = New Label()
        btn_Create = New Button()
        btn_Update = New Button()
        btn_Delete = New Button()
        ViewInventoryControl = New TabControl()
        TabPage1 = New TabPage()
        DataGridView1 = New DataGridView()
        TabPage2 = New TabPage()
        TabPage3 = New TabPage()
        TabPage4 = New TabPage()
        Label28 = New Label()
        Panel4 = New Panel()
        PanelDetails = New Panel()
        ViewInventoryControl.SuspendLayout()
        TabPage1.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        Panel4.SuspendLayout()
        SuspendLayout()
        ' 
        ' txt_search
        ' 
        txt_search.BackColor = Color.White
        txt_search.ForeColor = Color.Black
        txt_search.Location = New Point(54, 74)
        txt_search.Name = "txt_search"
        txt_search.Size = New Size(196, 23)
        txt_search.TabIndex = 84
        ' 
        ' PrintPreviewInventory
        ' 
        PrintPreviewInventory.AutoScrollMargin = New Size(0, 0)
        PrintPreviewInventory.AutoScrollMinSize = New Size(0, 0)
        PrintPreviewInventory.ClientSize = New Size(400, 300)
        PrintPreviewInventory.Document = PrintInventory
        PrintPreviewInventory.Enabled = True
        PrintPreviewInventory.Icon = CType(resources.GetObject("PrintPreviewInventory.Icon"), Icon)
        PrintPreviewInventory.Name = "PrintPreviewDialog1"
        PrintPreviewInventory.Visible = False
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.BackColor = Color.Transparent
        Label15.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label15.ForeColor = Color.Black
        Label15.Location = New Point(6, 79)
        Label15.Name = "Label15"
        Label15.Size = New Size(48, 17)
        Label15.TabIndex = 344
        Label15.Text = "Search"
        ' 
        ' btn_Create
        ' 
        btn_Create.BackColor = Color.Transparent
        btn_Create.FlatStyle = FlatStyle.Flat
        btn_Create.Font = New Font("Arial Unicode MS", 9.75F)
        btn_Create.ForeColor = Color.Black
        btn_Create.Location = New Point(254, 69)
        btn_Create.Name = "btn_Create"
        btn_Create.Size = New Size(89, 30)
        btn_Create.TabIndex = 345
        btn_Create.Text = "Add"
        btn_Create.UseVisualStyleBackColor = False
        ' 
        ' btn_Update
        ' 
        btn_Update.BackColor = Color.Transparent
        btn_Update.FlatStyle = FlatStyle.Flat
        btn_Update.Font = New Font("Arial Unicode MS", 9.75F)
        btn_Update.ForeColor = Color.Black
        btn_Update.Location = New Point(348, 68)
        btn_Update.Name = "btn_Update"
        btn_Update.Size = New Size(89, 31)
        btn_Update.TabIndex = 346
        btn_Update.Text = "Edit"
        btn_Update.UseVisualStyleBackColor = False
        ' 
        ' btn_Delete
        ' 
        btn_Delete.BackColor = Color.Transparent
        btn_Delete.FlatStyle = FlatStyle.Flat
        btn_Delete.Font = New Font("Arial Unicode MS", 9.75F)
        btn_Delete.ForeColor = Color.Black
        btn_Delete.Location = New Point(440, 68)
        btn_Delete.Name = "btn_Delete"
        btn_Delete.Size = New Size(89, 31)
        btn_Delete.TabIndex = 347
        btn_Delete.Text = "Delete"
        btn_Delete.UseVisualStyleBackColor = False
        ' 
        ' ViewInventoryControl
        ' 
        ViewInventoryControl.Appearance = TabAppearance.FlatButtons
        ViewInventoryControl.Controls.Add(TabPage1)
        ViewInventoryControl.Controls.Add(TabPage2)
        ViewInventoryControl.Controls.Add(TabPage3)
        ViewInventoryControl.Controls.Add(TabPage4)
        ViewInventoryControl.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        ViewInventoryControl.Location = New Point(8, 108)
        ViewInventoryControl.Name = "ViewInventoryControl"
        ViewInventoryControl.Padding = New Point(10, 6)
        ViewInventoryControl.SelectedIndex = 0
        ViewInventoryControl.Size = New Size(676, 558)
        ViewInventoryControl.TabIndex = 348
        ' 
        ' TabPage1
        ' 
        TabPage1.BackColor = Color.White
        TabPage1.Controls.Add(DataGridView1)
        TabPage1.Location = New Point(4, 35)
        TabPage1.Name = "TabPage1"
        TabPage1.Padding = New Padding(3)
        TabPage1.Size = New Size(668, 519)
        TabPage1.TabIndex = 0
        TabPage1.Text = "Equipments/Appliances"
        ' 
        ' DataGridView1
        ' 
        DataGridView1.AllowUserToAddRows = False
        DataGridView1.AllowUserToDeleteRows = False
        DataGridViewCellStyle2.ForeColor = Color.Black
        DataGridViewCellStyle2.SelectionBackColor = Color.Blue
        DataGridView1.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle2
        DataGridView1.BackgroundColor = Color.White
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(-10, 2)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.ReadOnly = True
        DataGridView1.RowHeadersVisible = False
        DataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DataGridView1.Size = New Size(682, 522)
        DataGridView1.TabIndex = 12
        ' 
        ' TabPage2
        ' 
        TabPage2.BackColor = Color.White
        TabPage2.Location = New Point(4, 35)
        TabPage2.Name = "TabPage2"
        TabPage2.Padding = New Padding(3)
        TabPage2.Size = New Size(668, 519)
        TabPage2.TabIndex = 1
        TabPage2.Text = "Medications"
        ' 
        ' TabPage3
        ' 
        TabPage3.BackColor = Color.White
        TabPage3.Location = New Point(4, 35)
        TabPage3.Name = "TabPage3"
        TabPage3.Padding = New Padding(3)
        TabPage3.Size = New Size(668, 519)
        TabPage3.TabIndex = 2
        TabPage3.Text = "Materials"
        ' 
        ' TabPage4
        ' 
        TabPage4.BackColor = Color.White
        TabPage4.Location = New Point(4, 35)
        TabPage4.Name = "TabPage4"
        TabPage4.Padding = New Padding(3)
        TabPage4.Size = New Size(668, 519)
        TabPage4.TabIndex = 3
        TabPage4.Text = "Physical"
        ' 
        ' Label28
        ' 
        Label28.AutoSize = True
        Label28.Font = New Font("Lucida Fax", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label28.ForeColor = Color.White
        Label28.Location = New Point(11, 15)
        Label28.Name = "Label28"
        Label28.Size = New Size(184, 32)
        Label28.TabIndex = 0
        Label28.Text = "INVENTORY"
        ' 
        ' Panel4
        ' 
        Panel4.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Panel4.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Panel4.BackgroundImageLayout = ImageLayout.Stretch
        Panel4.Controls.Add(Label28)
        Panel4.Location = New Point(2, 2)
        Panel4.Margin = New Padding(3, 2, 3, 2)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(1368, 54)
        Panel4.TabIndex = 349
        ' 
        ' PanelDetails
        ' 
        PanelDetails.BackColor = Color.White
        PanelDetails.Location = New Point(700, 109)
        PanelDetails.Name = "PanelDetails"
        PanelDetails.Size = New Size(365, 553)
        PanelDetails.TabIndex = 350
        ' 
        ' FormInventorylist
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1370, 749)
        Controls.Add(PanelDetails)
        Controls.Add(Panel4)
        Controls.Add(ViewInventoryControl)
        Controls.Add(btn_Delete)
        Controls.Add(btn_Update)
        Controls.Add(btn_Create)
        Controls.Add(Label15)
        Controls.Add(txt_search)
        ForeColor = Color.Black
        Name = "FormInventorylist"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Inventoryl List"
        ViewInventoryControl.ResumeLayout(False)
        TabPage1.ResumeLayout(False)
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        Panel4.ResumeLayout(False)
        Panel4.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents txt_Contactperson As TextBox
    Friend WithEvents txt_search As TextBox
    Friend WithEvents PrintPreviewInventory As PrintPreviewDialog
    Friend WithEvents PrintInventory As Printing.PrintDocument
    Friend WithEvents Label15 As Label
    Friend WithEvents btn_Create As Button
    Friend WithEvents btn_Update As Button
    Friend WithEvents btn_Delete As Button
    Friend WithEvents ViewInventoryControl As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents TabPage4 As TabPage
    Friend WithEvents Label28 As Label
    Friend WithEvents Panel4 As Panel
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents PanelDetails As Panel
End Class


