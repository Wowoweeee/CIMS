<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormInventory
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormInventory))
        combo_Unit = New ComboBox()
        txt_Quantity = New TextBox()
        txt_ProductName = New TextBox()
        combo_Year = New ComboBox()
        combo_Month = New ComboBox()
        Label2 = New Label()
        Label1 = New Label()
        Label26 = New Label()
        Label8 = New Label()
        Label21 = New Label()
        Label6 = New Label()
        combo_GroupName = New ComboBox()
        Label5 = New Label()
        txt_Remarks = New RichTextBox()
        Panel1 = New Panel()
        Label18 = New Label()
        txtReceipt = New TextBox()
        Label4 = New Label()
        combo_Purchase = New ComboBox()
        txtok = New TextBox()
        Label17 = New Label()
        txtDispense = New TextBox()
        Label3 = New Label()
        comboExpDate = New ComboBox()
        txtnook = New TextBox()
        Label11 = New Label()
        Label15 = New Label()
        txt_InventoryID = New TextBox()
        Label23 = New Label()
        btn_UpdateInventory = New Button()
        btn_SaveInventory = New Button()
        Label12 = New Label()
        btn_ClearInventory = New Button()
        lblFetchDispensed = New Label()
        Label10 = New Label()
        txt_Released = New TextBox()
        Label14 = New Label()
        txt_PreparedBy = New TextBox()
        combo_ExpiryDate = New ComboBox()
        txt_NotOk = New TextBox()
        Label7 = New Label()
        Label9 = New Label()
        Label13 = New Label()
        txt_Ok = New TextBox()
        PrintDocument1 = New Printing.PrintDocument()
        Label16 = New Label()
        PictureBox1 = New PictureBox()
        Panel1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' combo_Unit
        ' 
        combo_Unit.Font = New Font("Microsoft Sans Serif", 9.75F)
        combo_Unit.FormattingEnabled = True
        combo_Unit.Items.AddRange(New Object() {"pcs", "tab", "box", "roll", "bot", "packs", "set"})
        combo_Unit.Location = New Point(143, 302)
        combo_Unit.Name = "combo_Unit"
        combo_Unit.Size = New Size(142, 24)
        combo_Unit.TabIndex = 5
        ' 
        ' txt_Quantity
        ' 
        txt_Quantity.Font = New Font("Microsoft Sans Serif", 9.75F)
        txt_Quantity.Location = New Point(145, 273)
        txt_Quantity.Name = "txt_Quantity"
        txt_Quantity.Size = New Size(142, 22)
        txt_Quantity.TabIndex = 4
        ' 
        ' txt_ProductName
        ' 
        txt_ProductName.Font = New Font("Microsoft Sans Serif", 9.75F)
        txt_ProductName.Location = New Point(145, 213)
        txt_ProductName.Name = "txt_ProductName"
        txt_ProductName.Size = New Size(140, 22)
        txt_ProductName.TabIndex = 3
        ' 
        ' combo_Year
        ' 
        combo_Year.Font = New Font("Microsoft Sans Serif", 9.75F)
        combo_Year.FormattingEnabled = True
        combo_Year.Items.AddRange(New Object() {"2020", "2021", "2022", "2023", "2024", "2025", "2026", "2027", "2028", "2029", "2030", "2031", "2032", "2033", "2034", "2035", "2036", "2037", "2038", "2039", "2040", "2041", "2042", "2043", "2044", "2045", "2046", "2047", "2048", "2049", "2050"})
        combo_Year.Location = New Point(144, 154)
        combo_Year.Name = "combo_Year"
        combo_Year.Size = New Size(142, 24)
        combo_Year.TabIndex = 1
        ' 
        ' combo_Month
        ' 
        combo_Month.Font = New Font("Microsoft Sans Serif", 9.75F)
        combo_Month.FormattingEnabled = True
        combo_Month.Items.AddRange(New Object() {"January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"})
        combo_Month.Location = New Point(143, 123)
        combo_Month.Name = "combo_Month"
        combo_Month.Size = New Size(142, 24)
        combo_Month.TabIndex = 0
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.White
        Label2.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        Label2.ForeColor = Color.Black
        Label2.Location = New Point(101, 307)
        Label2.Name = "Label2"
        Label2.Size = New Size(34, 17)
        Label2.TabIndex = 351
        Label2.Text = "Unit"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.White
        Label1.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        Label1.ForeColor = Color.Black
        Label1.Location = New Point(78, 276)
        Label1.Name = "Label1"
        Label1.Size = New Size(62, 17)
        Label1.TabIndex = 350
        Label1.Text = "Quantity"
        ' 
        ' Label26
        ' 
        Label26.AutoSize = True
        Label26.BackColor = Color.White
        Label26.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        Label26.ForeColor = Color.Black
        Label26.Location = New Point(75, 246)
        Label26.Name = "Label26"
        Label26.Size = New Size(63, 17)
        Label26.TabIndex = 349
        Label26.Text = "Purchase"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.BackColor = Color.White
        Label8.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        Label8.ForeColor = Color.Black
        Label8.Location = New Point(44, 185)
        Label8.Name = "Label8"
        Label8.Size = New Size(96, 17)
        Label8.TabIndex = 348
        Label8.Text = "Product Name"
        ' 
        ' Label21
        ' 
        Label21.AutoSize = True
        Label21.BackColor = Color.White
        Label21.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        Label21.ForeColor = Color.Black
        Label21.Location = New Point(76, 189)
        Label21.Name = "Label21"
        Label21.Size = New Size(64, 17)
        Label21.TabIndex = 347
        Label21.Text = "Category"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.White
        Label6.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        Label6.ForeColor = Color.Black
        Label6.Location = New Point(102, 156)
        Label6.Name = "Label6"
        Label6.Size = New Size(34, 17)
        Label6.TabIndex = 346
        Label6.Text = "Year"
        ' 
        ' combo_GroupName
        ' 
        combo_GroupName.Font = New Font("Microsoft Sans Serif", 9.75F)
        combo_GroupName.FormattingEnabled = True
        combo_GroupName.Items.AddRange(New Object() {"Equipments/Appliances", "Medications", "Materials", "Physical"})
        combo_GroupName.Location = New Point(144, 184)
        combo_GroupName.Name = "combo_GroupName"
        combo_GroupName.Size = New Size(142, 24)
        combo_GroupName.TabIndex = 2
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.White
        Label5.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        Label5.ForeColor = Color.Black
        Label5.Location = New Point(88, 125)
        Label5.Name = "Label5"
        Label5.Size = New Size(49, 17)
        Label5.TabIndex = 345
        Label5.Text = "Month"
        ' 
        ' txt_Remarks
        ' 
        txt_Remarks.Font = New Font("Microsoft Sans Serif", 9.75F)
        txt_Remarks.Location = New Point(420, 208)
        txt_Remarks.Name = "txt_Remarks"
        txt_Remarks.Size = New Size(143, 71)
        txt_Remarks.TabIndex = 6
        txt_Remarks.Text = ""
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.White
        Panel1.Controls.Add(Label18)
        Panel1.Controls.Add(txtReceipt)
        Panel1.Controls.Add(Label4)
        Panel1.Controls.Add(combo_Purchase)
        Panel1.Controls.Add(txtok)
        Panel1.Controls.Add(Label17)
        Panel1.Controls.Add(txtDispense)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(Label8)
        Panel1.Controls.Add(comboExpDate)
        Panel1.Controls.Add(txtnook)
        Panel1.Controls.Add(Label11)
        Panel1.Controls.Add(Label15)
        Panel1.Controls.Add(txt_Remarks)
        Panel1.Controls.Add(txt_InventoryID)
        Panel1.Controls.Add(Label23)
        Panel1.Controls.Add(btn_UpdateInventory)
        Panel1.Controls.Add(btn_SaveInventory)
        Panel1.Controls.Add(Label12)
        Panel1.Controls.Add(btn_ClearInventory)
        Panel1.Controls.Add(lblFetchDispensed)
        Panel1.Location = New Point(-1, 34)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(599, 453)
        Panel1.TabIndex = 369
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.BackColor = Color.White
        Label18.Font = New Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label18.ForeColor = Color.Black
        Label18.Location = New Point(13, 26)
        Label18.Name = "Label18"
        Label18.Size = New Size(374, 30)
        Label18.TabIndex = 358
        Label18.Text = "Ensure only a single number is entered when dispensing " & vbCrLf & "(no more than one numeric value)"
        ' 
        ' txtReceipt
        ' 
        txtReceipt.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtReceipt.Location = New Point(422, 177)
        txtReceipt.Name = "txtReceipt"
        txtReceipt.Size = New Size(141, 22)
        txtReceipt.TabIndex = 356
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.White
        Label4.Font = New Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold)
        Label4.ForeColor = Color.Black
        Label4.Location = New Point(300, 180)
        Label4.Name = "Label4"
        Label4.Size = New Size(119, 16)
        Label4.TabIndex = 355
        Label4.Text = "Receipt Number"
        ' 
        ' combo_Purchase
        ' 
        combo_Purchase.Font = New Font("Microsoft Sans Serif", 9.75F)
        combo_Purchase.FormattingEnabled = True
        combo_Purchase.Items.AddRange(New Object() {"Most Purchase", "Least Purchase"})
        combo_Purchase.Location = New Point(145, 208)
        combo_Purchase.Name = "combo_Purchase"
        combo_Purchase.Size = New Size(142, 24)
        combo_Purchase.TabIndex = 1
        ' 
        ' txtok
        ' 
        txtok.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtok.Location = New Point(144, 299)
        txtok.Name = "txtok"
        txtok.Size = New Size(140, 22)
        txtok.TabIndex = 2
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.BackColor = Color.White
        Label17.Font = New Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold)
        Label17.ForeColor = Color.Black
        Label17.Location = New Point(107, 303)
        Label17.Name = "Label17"
        Label17.Size = New Size(26, 16)
        Label17.TabIndex = 354
        Label17.Text = "Ok"
        ' 
        ' txtDispense
        ' 
        txtDispense.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtDispense.Location = New Point(422, 116)
        txtDispense.Name = "txtDispense"
        txtDispense.Size = New Size(141, 22)
        txtDispense.TabIndex = 4
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.White
        Label3.Font = New Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold)
        Label3.ForeColor = Color.Black
        Label3.Location = New Point(347, 120)
        Label3.Name = "Label3"
        Label3.Size = New Size(73, 16)
        Label3.TabIndex = 352
        Label3.Text = "Dispense"
        ' 
        ' comboExpDate
        ' 
        comboExpDate.Font = New Font("Microsoft Sans Serif", 9.75F)
        comboExpDate.FormattingEnabled = True
        comboExpDate.Items.AddRange(New Object() {"2024/01", "2024/02", "2024/03", "2024/04", "2024/05", "2024/06", "2024/07", "2024/08", "2024/09", "2024/10", "2024/11", "2024/12", "2025/01", "2025/02", "2025/03", "2025/04", "2025/05", "2025/06", "2025/07", "2025/08", "2025/09", "2025/10", "2025/11", "2025/12", "2026/01", "2026/02", "2026/03", "2026/04", "2026/05", "2026/06", "2026/07", "2026/08", "2026/09", "2026/10", "2026/11", "2026/12", "2027/01", "2027/02", "2027/03", "2027/04", "2027/05", "2027/06", "2027/07", "2027/08", "2027/09", "2027/10", "2027/11", "2027/12", "2028/01", "2028/02", "2028/03", "2028/04", "2028/05", "2028/06", "2028/07", "2028/08", "2028/09", "2028/10", "2028/11", "2028/12", "2029/01", "2029/02", "2029/03", "2029/04", "2029/05", "2029/06", "2029/07", "2029/08", "2029/09", "2029/10", "2029/11", "2029/12", "2030/01", "2030/02", "2030/03", "2030/04", "2030/05", "2030/06", "2030/07", "2030/08", "2030/09", "2030/10", "2030/11", "2030/12"})
        comboExpDate.Location = New Point(422, 145)
        comboExpDate.Name = "comboExpDate"
        comboExpDate.Size = New Size(143, 24)
        comboExpDate.TabIndex = 5
        ' 
        ' txtnook
        ' 
        txtnook.Font = New Font("Microsoft Sans Serif", 9.75F)
        txtnook.Location = New Point(422, 88)
        txtnook.Name = "txtnook"
        txtnook.Size = New Size(141, 22)
        txtnook.TabIndex = 3
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.BackColor = Color.White
        Label11.Font = New Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold)
        Label11.ForeColor = Color.Black
        Label11.Location = New Point(333, 149)
        Label11.Name = "Label11"
        Label11.Size = New Size(87, 16)
        Label11.TabIndex = 347
        Label11.Text = "Expiry Date"
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.BackColor = Color.White
        Label15.Font = New Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold)
        Label15.ForeColor = Color.Black
        Label15.Location = New Point(363, 91)
        Label15.Name = "Label15"
        Label15.Size = New Size(54, 16)
        Label15.TabIndex = 346
        Label15.Text = "Not Ok"
        ' 
        ' txt_InventoryID
        ' 
        txt_InventoryID.BackColor = Color.Gainsboro
        txt_InventoryID.Font = New Font("Microsoft Sans Serif", 9.75F)
        txt_InventoryID.Location = New Point(141, 59)
        txt_InventoryID.Name = "txt_InventoryID"
        txt_InventoryID.Size = New Size(140, 22)
        txt_InventoryID.TabIndex = 0
        ' 
        ' Label23
        ' 
        Label23.AutoSize = True
        Label23.BackColor = Color.White
        Label23.Font = New Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold)
        Label23.ForeColor = Color.Black
        Label23.Location = New Point(44, 65)
        Label23.Name = "Label23"
        Label23.Size = New Size(89, 16)
        Label23.TabIndex = 306
        Label23.Text = "Inventory ID"
        ' 
        ' btn_UpdateInventory
        ' 
        btn_UpdateInventory.BackColor = Color.White
        btn_UpdateInventory.FlatStyle = FlatStyle.Flat
        btn_UpdateInventory.Font = New Font("Arial", 11.25F, FontStyle.Bold)
        btn_UpdateInventory.Location = New Point(155, 363)
        btn_UpdateInventory.Name = "btn_UpdateInventory"
        btn_UpdateInventory.Size = New Size(89, 32)
        btn_UpdateInventory.TabIndex = 8
        btn_UpdateInventory.Text = " Update"
        btn_UpdateInventory.UseVisualStyleBackColor = False
        ' 
        ' btn_SaveInventory
        ' 
        btn_SaveInventory.BackColor = Color.White
        btn_SaveInventory.FlatStyle = FlatStyle.Flat
        btn_SaveInventory.Font = New Font("Arial", 11.25F, FontStyle.Bold)
        btn_SaveInventory.Location = New Point(60, 364)
        btn_SaveInventory.Name = "btn_SaveInventory"
        btn_SaveInventory.Size = New Size(89, 30)
        btn_SaveInventory.TabIndex = 7
        btn_SaveInventory.Text = "Save"
        btn_SaveInventory.UseVisualStyleBackColor = False
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.BackColor = Color.White
        Label12.Font = New Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold)
        Label12.ForeColor = Color.Black
        Label12.Location = New Point(354, 233)
        Label12.Name = "Label12"
        Label12.Size = New Size(69, 16)
        Label12.TabIndex = 313
        Label12.Text = "Remarks"
        ' 
        ' btn_ClearInventory
        ' 
        btn_ClearInventory.BackColor = Color.Transparent
        btn_ClearInventory.Font = New Font("Arial", 9.75F, FontStyle.Bold)
        btn_ClearInventory.Location = New Point(60, 364)
        btn_ClearInventory.Name = "btn_ClearInventory"
        btn_ClearInventory.Size = New Size(89, 31)
        btn_ClearInventory.TabIndex = 307
        btn_ClearInventory.Text = " Clear"
        btn_ClearInventory.UseVisualStyleBackColor = False
        ' 
        ' lblFetchDispensed
        ' 
        lblFetchDispensed.AutoSize = True
        lblFetchDispensed.BackColor = Color.White
        lblFetchDispensed.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Bold)
        lblFetchDispensed.ForeColor = Color.White
        lblFetchDispensed.Location = New Point(12, 438)
        lblFetchDispensed.Name = "lblFetchDispensed"
        lblFetchDispensed.Size = New Size(55, 20)
        lblFetchDispensed.TabIndex = 359
        lblFetchDispensed.Text = "Fetch"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.BackColor = Color.White
        Label10.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Label10.ForeColor = Color.Black
        Label10.Location = New Point(123, 341)
        Label10.Name = "Label10"
        Label10.Size = New Size(23, 15)
        Label10.TabIndex = 353
        Label10.Text = "Ok"
        ' 
        ' txt_Released
        ' 
        txt_Released.Location = New Point(383, 144)
        txt_Released.Name = "txt_Released"
        txt_Released.Size = New Size(119, 23)
        txt_Released.TabIndex = 368
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.BackColor = Color.White
        Label14.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Label14.ForeColor = Color.Black
        Label14.Location = New Point(323, 149)
        Label14.Name = "Label14"
        Label14.Size = New Size(57, 15)
        Label14.TabIndex = 367
        Label14.Text = "Released"
        ' 
        ' txt_PreparedBy
        ' 
        txt_PreparedBy.Location = New Point(383, 203)
        txt_PreparedBy.Name = "txt_PreparedBy"
        txt_PreparedBy.Size = New Size(119, 23)
        txt_PreparedBy.TabIndex = 366
        ' 
        ' combo_ExpiryDate
        ' 
        combo_ExpiryDate.FormattingEnabled = True
        combo_ExpiryDate.Items.AddRange(New Object() {"2024/     /01", "2024/     /02", "2024/     /03", "2024/     /04", "2024/     /05", "2024/     /06", "2024/     /07", "2024/     /08", "2024/     /09", "2024/     /10", "2024/     /11", "2024/     /12", "2025/     /01", "2025/     /02", "2025/     /03", "2025/     /04", "2025/     /05", "2025/     /06", "2025/     /07", "2025/     /08", "2025/     /09", "2025/     /10", "2025/     /11", "2025/     /12", "2026/     /01", "2026/     /02", "2026/     /03", "2026/     /04", "2026/     /05", "2026/     /06", "2026/     /07", "2026/     /08", "2026/     /09", "2026/     /10", "2026/     /11", "2026/     /12", "2027/     /01", "2027/     /02", "2027/     /03", "2027/     /04", "2027/     /05", "2027/     /06", "2027/     /07", "2027/     /08", "2027/     /09", "2027/     /10", "2027/     /11", "2027/     /12", "2028/     /01", "2028/     /02", "2028/     /03", "2028/     /04", "2028/     /05", "2028/     /06", "2028/     /07", "2028/     /08", "2028/     /09", "2028/     /10", "2028/     /11", "2028/     /12", "2029/     /01", "2029/     /02", "2029/     /03", "2029/     /04", "2029/     /05", "2029/     /06", "2029/     /07", "2029/     /08", "2029/     /09", "2029/     /10", "2029/     /11", "2029/     /12", "2030/     /01", "2030/     /02", "2030/     /03", "2030/     /04", "2030/     /05", "2030/     /06", "2030/     /07", "2030/     /08", "2030/     /09", "2030/     /10", "2030/     /11", "2030/     /12", "2031/     /01", "2031/     /02", "2031/     /03", "2031/     /04", "2031/     /05", "2031/     /06", "2031/     /07", "2031/     /08", "2031/     /09", "2031/     /10", "2031/     /11", "2031/     /12", "2032/     /01", "2032/     /02", "2032/     /03", "2032/     /04", "2032/     /05", "2032/     /06", "2032/     /07", "2032/     /08", "2032/     /09", "2032/     /10", "2032/     /11", "2032/     /12", "2033/     /01", "2033/     /02", "2033/     /03", "2033/     /04", "2033/     /05", "2033/     /06", "2033/     /07", "2033/     /08", "2033/     /09", "2033/     /10", "2033/     /11", "2033/     /12", "2034/     /01", "2034/     /02", "2034/     /03", "2034/     /04", "2034/     /05", "2034/     /06", "2034/     /07", "2034/     /08", "2034/     /09", "2034/     /10", "2034/     /11", "2034/     /12", "2035/     /01", "2035/     /02", "2035/     /03", "2035/     /04", "2035/     /05", "2035/     /06", "2035/     /07", "2035/     /08", "2035/     /09", "2035/     /10", "2035/     /11", "2035/     /12", "2036/     /01", "2036/     /02", "2036/     /03", "2036/     /04", "2036/     /05", "2036/     /06", "2036/     /07", "2036/     /08", "2036/     /09", "2036/     /10", "2036/     /11", "2036/     /12", "2037/     /01", "2037/     /02", "2037/     /03", "2037/     /04", "2037/     /05", "2037/     /06", "2037/     /07", "2037/     /08", "2037/     /09", "2037/     /10", "2037/     /11", "2037/     /12", "2038/     /01", "2038/     /02", "2038/     /03", "2038/     /04", "2038/     /05", "2038/     /06", "2038/     /07", "2038/     /08", "2038/     /09", "2038/     /10", "2038/     /11", "2038/     /12", "2039/     /01", "2039/     /02", "2039/     /03", "2039/     /04", "2039/     /05", "2039/     /06", "2039/     /07", "2039/     /08", "2039/     /09", "2039/     /10", "2039/     /11", "2039/     /12", "2040/     /01", "2040/     /02", "2040/     /03", "2040/     /04", "2040/     /05", "2040/     /06", "2040/     /07", "2040/     /08", "2040/     /09", "2040/     /10", "2040/     /11", "2040/     /12", "2041/     /01", "2041/     /02", "2041/     /03", "2041/     /04", "2041/     /05", "2041/     /06", "2041/     /07", "2041/     /08", "2041/     /09", "2041/     /10", "2041/     /11", "2041/     /12", "2042/     /01", "2042/     /02", "2042/     /03", "2042/     /04", "2042/     /05", "2042/     /06", "2042/     /07", "2042/     /08", "2042/     /09", "2042/     /10", "2042/     /11", "2042/     /12", "2043/     /01", "2043/     /02", "2043/     /03", "2043/     /04", "2043/     /05", "2043/     /06", "2043/     /07", "2043/     /08", "2043/     /09", "2043/     /10", "2043/     /11", "2043/     /12", "2044/     /01", "2044/     /02", "2044/     /03", "2044/     /04", "2044/     /05", "2044/     /06", "2044/     /07", "2044/     /08", "2044/     /09", "2044/     /10", "2044/     /11", "2044/     /12", "2045/     /01", "2045/     /02", "2045/     /03", "2045/     /04", "2045/     /05", "2045/     /06", "2045/     /07", "2045/     /08", "2045/     /09", "2045/     /10", "2045/     /11", "2045/     /12", "2046/     /01", "2046/     /02", "2046/     /03", "2046/     /04", "2046/     /05", "2046/     /06", "2046/     /07", "2046/     /08", "2046/     /09", "2046/     /10", "2046/     /11", "2046/     /12", "2047/     /01", "2047/     /02", "2047/     /03", "2047/     /04", "2047/     /05", "2047/     /06", "2047/     /07", "2047/     /08", "2047/     /09", "2047/     /10", "2047/     /11", "2047/     /12", "2048/     /01", "2048/     /02", "2048/     /03", "2048/     /04", "2048/     /05", "2048/     /06", "2048/     /07", "2048/     /08", "2048/     /09", "2048/     /10", "2048/     /11", "2048/     /12", "2049/     /01", "2049/     /02", "2049/     /03", "2049/     /04", "2049/     /05", "2049/     /06", "2049/     /07", "2049/     /08", "2049/     /09", "2049/     /10", "2049/     /11", "2049/     /12", "2050/     /01", "2050/     /02", "2050/     /03", "2050/     /04", "2050/     /05", "2050/     /06", "2050/     /07", "2050/     /08", "2050/     /09", "2050/     /10", "2050/     /11", "2050/     /12", ""})
        combo_ExpiryDate.Location = New Point(383, 173)
        combo_ExpiryDate.Name = "combo_ExpiryDate"
        combo_ExpiryDate.Size = New Size(121, 23)
        combo_ExpiryDate.TabIndex = 365
        ' 
        ' txt_NotOk
        ' 
        txt_NotOk.Location = New Point(383, 116)
        txt_NotOk.Name = "txt_NotOk"
        txt_NotOk.Size = New Size(119, 23)
        txt_NotOk.TabIndex = 364
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.BackColor = Color.White
        Label7.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Label7.ForeColor = Color.Black
        Label7.Location = New Point(305, 208)
        Label7.Name = "Label7"
        Label7.Size = New Size(75, 15)
        Label7.TabIndex = 355
        Label7.Text = "Prepared By"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.BackColor = Color.White
        Label9.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Label9.ForeColor = Color.Black
        Label9.Location = New Point(309, 178)
        Label9.Name = "Label9"
        Label9.Size = New Size(71, 15)
        Label9.TabIndex = 354
        Label9.Text = "Expiry Date"
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.BackColor = Color.White
        Label13.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Label13.ForeColor = Color.Black
        Label13.Location = New Point(333, 120)
        Label13.Name = "Label13"
        Label13.Size = New Size(47, 15)
        Label13.TabIndex = 352
        Label13.Text = "Not Ok"
        ' 
        ' txt_Ok
        ' 
        txt_Ok.Location = New Point(149, 335)
        txt_Ok.Name = "txt_Ok"
        txt_Ok.Size = New Size(119, 23)
        txt_Ok.TabIndex = 363
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        Label16.Font = New Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label16.ForeColor = Color.White
        Label16.Location = New Point(6, 5)
        Label16.Name = "Label16"
        Label16.Size = New Size(216, 25)
        Label16.TabIndex = 360
        Label16.Text = "INVENTORY FORM"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(232, 0)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(36, 34)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 370
        PictureBox1.TabStop = False
        ' 
        ' FormInventory
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(1), CByte(53), CByte(111))
        ClientSize = New Size(598, 480)
        Controls.Add(PictureBox1)
        Controls.Add(Label16)
        Controls.Add(combo_Unit)
        Controls.Add(txt_Quantity)
        Controls.Add(txt_ProductName)
        Controls.Add(combo_Year)
        Controls.Add(combo_Month)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(Label26)
        Controls.Add(Label21)
        Controls.Add(Label6)
        Controls.Add(combo_GroupName)
        Controls.Add(Label5)
        Controls.Add(Panel1)
        Controls.Add(Label10)
        Controls.Add(txt_Released)
        Controls.Add(Label14)
        Controls.Add(txt_PreparedBy)
        Controls.Add(combo_ExpiryDate)
        Controls.Add(txt_NotOk)
        Controls.Add(Label7)
        Controls.Add(Label9)
        Controls.Add(Label13)
        Controls.Add(txt_Ok)
        Name = "FormInventory"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form Inventory"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents combo_Unit As ComboBox
    Friend WithEvents txt_Quantity As TextBox
    Friend WithEvents txt_ProductName As TextBox
    Friend WithEvents combo_Year As ComboBox
    Friend WithEvents combo_Month As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label26 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label21 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents combo_GroupName As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txt_Remarks As RichTextBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents txt_InventoryID As TextBox
    Friend WithEvents Label23 As Label
    Friend WithEvents btn_SaveInventory As Button
    Friend WithEvents btn_ClearInventory As Button
    Friend WithEvents Label12 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents txt_Released As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents txt_PreparedBy As TextBox
    Friend WithEvents combo_ExpiryDate As ComboBox
    Friend WithEvents txt_NotOk As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents txt_Ok As TextBox
    Friend WithEvents txtDispense As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents comboExpDate As ComboBox
    Friend WithEvents txtnook As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents txtok As TextBox
    Friend WithEvents Label17 As Label
    Friend WithEvents btn_UpdateInventory As Button
    Friend WithEvents PrintDocument1 As Printing.PrintDocument
    Friend WithEvents combo_NewPurchase As TextBox
    Friend WithEvents combo_Purchase As ComboBox
    Friend WithEvents txtReceipt As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents lblFetchDispensed As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents PictureBox1 As PictureBox
End Class
