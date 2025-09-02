<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class AnalysisInventory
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(AnalysisInventory))
        Panel1 = New Panel()
        Panel9 = New Panel()
        btnPrint = New Button()
        Panel_InventoryTable = New Panel()
        Panel_ButtonTitle = New Panel()
        PictureBox_InventoryAnalysis = New PictureBox()
        btn_MostPurchase = New Button()
        btn_MostStock = New Button()
        btn_OutOfStock = New Button()
        btn_TotalProduct = New Button()
        Label6 = New Label()
        Panel2 = New Panel()
        Panel3 = New Panel()
        PrintDialog1 = New PrintDialog()
        PrintPreviewDialog1 = New PrintPreviewDialog()
        PrintDocument1 = New Printing.PrintDocument()
        PrintPreviewDialog2 = New PrintPreviewDialog()
        Panel1.SuspendLayout()
        Panel9.SuspendLayout()
        CType(PictureBox_InventoryAnalysis, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.White
        Panel1.Controls.Add(Panel9)
        Panel1.Location = New Point(3, 3)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1171, 556)
        Panel1.TabIndex = 35
        ' 
        ' Panel9
        ' 
        Panel9.BackColor = Color.White
        Panel9.Controls.Add(btnPrint)
        Panel9.Controls.Add(Panel_InventoryTable)
        Panel9.Controls.Add(Panel_ButtonTitle)
        Panel9.Controls.Add(PictureBox_InventoryAnalysis)
        Panel9.Controls.Add(btn_MostPurchase)
        Panel9.Controls.Add(btn_MostStock)
        Panel9.Controls.Add(btn_OutOfStock)
        Panel9.Controls.Add(btn_TotalProduct)
        Panel9.Controls.Add(Label6)
        Panel9.Controls.Add(Panel2)
        Panel9.Controls.Add(Panel3)
        Panel9.Location = New Point(0, 0)
        Panel9.Name = "Panel9"
        Panel9.Size = New Size(1172, 556)
        Panel9.TabIndex = 36
        ' 
        ' btnPrint
        ' 
        btnPrint.BackColor = Color.White
        btnPrint.FlatStyle = FlatStyle.Flat
        btnPrint.Font = New Font("Segoe UI", 9.75F)
        btnPrint.Location = New Point(29, 285)
        btnPrint.Name = "btnPrint"
        btnPrint.Size = New Size(75, 28)
        btnPrint.TabIndex = 144
        btnPrint.Text = "Print"
        btnPrint.UseVisualStyleBackColor = False
        ' 
        ' Panel_InventoryTable
        ' 
        Panel_InventoryTable.BackColor = Color.Transparent
        Panel_InventoryTable.Location = New Point(132, 39)
        Panel_InventoryTable.Name = "Panel_InventoryTable"
        Panel_InventoryTable.Size = New Size(610, 466)
        Panel_InventoryTable.TabIndex = 141
        ' 
        ' Panel_ButtonTitle
        ' 
        Panel_ButtonTitle.BackColor = Color.Transparent
        Panel_ButtonTitle.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Panel_ButtonTitle.ForeColor = Color.Black
        Panel_ButtonTitle.Location = New Point(0, 35)
        Panel_ButtonTitle.Name = "Panel_ButtonTitle"
        Panel_ButtonTitle.Size = New Size(133, 36)
        Panel_ButtonTitle.TabIndex = 142
        ' 
        ' PictureBox_InventoryAnalysis
        ' 
        PictureBox_InventoryAnalysis.BackColor = Color.Transparent
        PictureBox_InventoryAnalysis.Location = New Point(680, 35)
        PictureBox_InventoryAnalysis.Name = "PictureBox_InventoryAnalysis"
        PictureBox_InventoryAnalysis.Size = New Size(341, 466)
        PictureBox_InventoryAnalysis.TabIndex = 30
        PictureBox_InventoryAnalysis.TabStop = False
        ' 
        ' btn_MostPurchase
        ' 
        btn_MostPurchase.BackColor = Color.Transparent
        btn_MostPurchase.BackgroundImage = CType(resources.GetObject("btn_MostPurchase.BackgroundImage"), Image)
        btn_MostPurchase.BackgroundImageLayout = ImageLayout.Zoom
        btn_MostPurchase.Cursor = Cursors.Hand
        btn_MostPurchase.FlatAppearance.BorderSize = 0
        btn_MostPurchase.FlatStyle = FlatStyle.Flat
        btn_MostPurchase.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btn_MostPurchase.Location = New Point(-5, 130)
        btn_MostPurchase.Name = "btn_MostPurchase"
        btn_MostPurchase.Size = New Size(131, 31)
        btn_MostPurchase.TabIndex = 140
        btn_MostPurchase.UseVisualStyleBackColor = False
        ' 
        ' btn_MostStock
        ' 
        btn_MostStock.BackColor = Color.Transparent
        btn_MostStock.BackgroundImage = CType(resources.GetObject("btn_MostStock.BackgroundImage"), Image)
        btn_MostStock.BackgroundImageLayout = ImageLayout.Zoom
        btn_MostStock.Cursor = Cursors.Hand
        btn_MostStock.FlatAppearance.BorderSize = 0
        btn_MostStock.FlatStyle = FlatStyle.Flat
        btn_MostStock.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btn_MostStock.Location = New Point(-6, 175)
        btn_MostStock.Name = "btn_MostStock"
        btn_MostStock.Size = New Size(132, 30)
        btn_MostStock.TabIndex = 139
        btn_MostStock.UseVisualStyleBackColor = False
        ' 
        ' btn_OutOfStock
        ' 
        btn_OutOfStock.BackColor = Color.Transparent
        btn_OutOfStock.BackgroundImage = CType(resources.GetObject("btn_OutOfStock.BackgroundImage"), Image)
        btn_OutOfStock.BackgroundImageLayout = ImageLayout.Zoom
        btn_OutOfStock.Cursor = Cursors.Hand
        btn_OutOfStock.FlatAppearance.BorderSize = 0
        btn_OutOfStock.FlatStyle = FlatStyle.Flat
        btn_OutOfStock.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btn_OutOfStock.Location = New Point(-3, 222)
        btn_OutOfStock.Name = "btn_OutOfStock"
        btn_OutOfStock.Size = New Size(129, 36)
        btn_OutOfStock.TabIndex = 135
        btn_OutOfStock.UseVisualStyleBackColor = False
        ' 
        ' btn_TotalProduct
        ' 
        btn_TotalProduct.BackColor = Color.Transparent
        btn_TotalProduct.BackgroundImage = CType(resources.GetObject("btn_TotalProduct.BackgroundImage"), Image)
        btn_TotalProduct.BackgroundImageLayout = ImageLayout.Zoom
        btn_TotalProduct.Cursor = Cursors.Hand
        btn_TotalProduct.FlatAppearance.BorderSize = 0
        btn_TotalProduct.FlatStyle = FlatStyle.Flat
        btn_TotalProduct.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btn_TotalProduct.Location = New Point(-4, 86)
        btn_TotalProduct.Name = "btn_TotalProduct"
        btn_TotalProduct.Size = New Size(130, 29)
        btn_TotalProduct.TabIndex = 134
        btn_TotalProduct.TextAlign = ContentAlignment.MiddleRight
        btn_TotalProduct.TextImageRelation = TextImageRelation.TextAboveImage
        btn_TotalProduct.UseVisualStyleBackColor = False
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Label6.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.White
        Label6.Location = New Point(1, 11)
        Label6.Name = "Label6"
        Label6.Size = New Size(204, 20)
        Label6.TabIndex = 30
        Label6.Text = "INVENTORY ANALYSIS"
        Label6.TextAlign = ContentAlignment.TopCenter
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Panel2.Location = New Point(-1, 8)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1170, 27)
        Panel2.TabIndex = 143
        ' 
        ' Panel3
        ' 
        Panel3.Location = New Point(1, 3)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(1174, 538)
        Panel3.TabIndex = 0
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
        ' PrintPreviewDialog2
        ' 
        PrintPreviewDialog2.AutoScrollMargin = New Size(0, 0)
        PrintPreviewDialog2.AutoScrollMinSize = New Size(0, 0)
        PrintPreviewDialog2.ClientSize = New Size(400, 300)
        PrintPreviewDialog2.Enabled = True
        PrintPreviewDialog2.Icon = CType(resources.GetObject("PrintPreviewDialog2.Icon"), Icon)
        PrintPreviewDialog2.Name = "PrintPreviewDialog2"
        PrintPreviewDialog2.Visible = False
        ' 
        ' AnalysisInventory
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        Controls.Add(Panel1)
        Name = "AnalysisInventory"
        Size = New Size(1178, 556)
        Panel1.ResumeLayout(False)
        Panel9.ResumeLayout(False)
        Panel9.PerformLayout()
        CType(PictureBox_InventoryAnalysis, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel9 As Panel
    Friend WithEvents Panel_InventoryTable As Panel
    Friend WithEvents Panel_ButtonTitle As Panel
    Friend WithEvents PictureBox_InventoryAnalysis As PictureBox
    Friend WithEvents btn_MostPurchase As Button
    Friend WithEvents btn_MostStock As Button
    Friend WithEvents btn_OutOfStock As Button
    Friend WithEvents btn_TotalProduct As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents btnPrint As Button
    Friend WithEvents PrintDialog1 As PrintDialog
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents PrintDocument1 As Printing.PrintDocument
    Friend WithEvents Panel3 As Panel
    Friend WithEvents PrintPreviewDialog2 As PrintPreviewDialog

End Class
