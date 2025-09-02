Imports System.Text
Imports MySql.Data.MySqlClient

Public Class FormInventoryList
    Private connString As String = "server=localhost;userid=root;password=-gold123456789;database=xavieracademy"
    Private viewEquipments As New Equipments()
    Private viewMedicines As New Medicines()
    Private viewMaterials As New Materials()
    Private viewPhysical As New Physical()

    Private Sub FormInventoryList_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        DisplayControlInTab(viewEquipments, TabPage1)
        viewEquipments.LoadEquipmentsData() ' Load data initially for Equipments Tab
        ' Use the enhanced expiry checking method
        CheckForExpiringItemsWithAutoUpdate()

        ' Update any existing zero quantity items that weren't caught by expiry check
        UpdateZeroQuantityItems()

        RefreshDataGrid()
        NoAvailable()
        ViewInventoryControl.SelectedIndex = 0 ' This will select TabPage1
        ViewInventoryControl.DrawMode = TabDrawMode.OwnerDrawFixed
        ViewInventoryControl.Invalidate()

        RemoveHandler viewEquipments.dgvEquipments.CellClick, AddressOf DataGridView_CellClick
        RemoveHandler viewMedicines.dgvMedicines.CellClick, AddressOf DataGridView_CellClick
        RemoveHandler viewMaterials.dgvMaterials.CellClick, AddressOf DataGridView_CellClick
        RemoveHandler viewPhysical.dgvPhysical.CellClick, AddressOf DataGridView_CellClick

        ' Assign event handler to the currently active DataGridView
        Select Case ViewInventoryControl.SelectedIndex
            Case 0 : AddHandler viewEquipments.dgvEquipments.CellClick, AddressOf DataGridView_CellClick
            Case 1 : AddHandler viewMedicines.dgvMedicines.CellClick, AddressOf DataGridView_CellClick
            Case 2 : AddHandler viewMaterials.dgvMaterials.CellClick, AddressOf DataGridView_CellClick
            Case 3 : AddHandler viewPhysical.dgvPhysical.CellClick, AddressOf DataGridView_CellClick
        End Select
    End Sub

    Private Sub DisplayControlInTab(control As UserControl, tabPage As TabPage)
        tabPage.Controls.Clear()
        control.Dock = DockStyle.Fill
        tabPage.Controls.Add(control)
    End Sub

    Private Sub ViewInventoryControl_DrawItem(sender As Object, e As DrawItemEventArgs) Handles ViewInventoryControl.DrawItem
        ' Get the selected tab index
        Dim selectedIndex As Integer = e.Index

        ' Define the color for the selected tab and the unselected tab
        Dim selectedColor As Brush = New SolidBrush(Color.FromArgb(1, 53, 111)) ' Background color for selected tab
        Dim unselectedColor As Brush = New SolidBrush(Color.White) ' Background color for unselected tab
        Dim selectedTextColor As Brush = New SolidBrush(Color.White) ' Text color for selected tab
        Dim unselectedTextColor As Brush = New SolidBrush(Color.Black) ' Text color for unselected tabZz

        ' Check if the current tab is selected
        If selectedIndex = ViewInventoryControl.SelectedIndex Then
            ' Highlight the selected tab with a custom background color and white text
            e.Graphics.FillRectangle(selectedColor, e.Bounds)
            e.Graphics.DrawString(ViewInventoryControl.TabPages(selectedIndex).Text, e.Font, selectedTextColor, e.Bounds.X + 10, e.Bounds.Y + 5)
        Else
            ' Fill unselected tabs with the default background color and black text
            e.Graphics.FillRectangle(unselectedColor, e.Bounds)
            e.Graphics.DrawString(ViewInventoryControl.TabPages(selectedIndex).Text, e.Font, unselectedTextColor, e.Bounds.X + 10, e.Bounds.Y + 5)
        End If
    End Sub

    Private Sub ViewInventoryControl_EnabledChanged(sender As Object, e As EventArgs) Handles ViewInventoryControl.EnabledChanged
        ' Ensure the DrawMode is set correctly when enabled
        ViewInventoryControl.DrawMode = TabDrawMode.OwnerDrawFixed
    End Sub

    Private Sub ViewInventoryControl_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ViewInventoryControl.SelectedIndexChanged
        ' Remove existing handlers to avoid duplicate events
        AssignDataGridHandlers()

        Select Case ViewInventoryControl.SelectedIndex
            Case 0 ' Equipments Tab
                DisplayControlInTab(viewEquipments, TabPage1)
                viewEquipments.LoadEquipmentsData()
            Case 1 ' Medicines Tab
                DisplayControlInTab(viewMedicines, TabPage2)
                viewMedicines.LoadMedicinesData()
            Case 2 ' Materials Tab
                DisplayControlInTab(viewMaterials, TabPage3)
                viewMaterials.LoadMaterialsData()
            Case 3 ' Physical Tab
                DisplayControlInTab(viewPhysical, TabPage4)
                viewPhysical.LoadPhysicalData()
        End Select
    End Sub
    Private Sub NoAvailable()
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT Category, ProductName, Quantity FROM inventory WHERE Quantity = '0'"

        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()
                Dim cmd As New MySqlCommand(query, conn)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    Dim medsList As New List(Of String)

                    While reader.Read()
                        ' Add products with zero quantity to the medsList
                        Dim category As String = reader("Category").ToString()
                        Dim productName As String = reader("ProductName").ToString()
                        medsList.Add($"{category}: {productName}")
                    End While

                    If medsList.Count > 0 Then
                        Dim result As DialogResult = MessageBox.Show("Would you like to generate a restock letter for the products with zero quantity?", "Restock Letter", MessageBoxButtons.YesNo)

                        If result = DialogResult.Yes Then
                            GenerateRestockLetter(medsList, SessionData.LoggedInUserID)
                        End If
                    End If
                End Using
            Catch ex As Exception
                MessageBox.Show("An error occurred: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub GenerateRestockLetter(medsList As List(Of String), currentUserID As Integer)
        ' Fetch current user info
        Dim userInfo As DataTable = GetCurrentUserInfo(currentUserID)

        Dim nurseName As String = "Unknown Nurse"
        Dim nurseContact As String = "N/A"
        If userInfo.Rows.Count > 0 Then
            Dim row = userInfo.Rows(0)
            nurseName = $"{row("nurse_fName")} {row("nurse_mName")} {row("nurse_lName")}".Replace("  ", " ").Trim()
            nurseContact = row("nurse_contactNumber").ToString()
        End If

        ' Construct the restock letter
        Dim letterContent As New StringBuilder()
        letterContent.AppendLine("Xavier Academy at Initao")
        letterContent.AppendLine("Address: F8X4+RH8, Madiraga St, Poblacion, Initao, Misamis Oriental")
        letterContent.AppendLine("Phone: 09095695409")
        letterContent.AppendLine("Email: xaclinicinitao@gmail.com")
        letterContent.AppendLine("Website: www.xavieracademyinitao.com")
        letterContent.AppendLine()

        letterContent.AppendLine("Date: " & DateTime.Now.ToString("MMMM dd, yyyy"))
        letterContent.AppendLine()
        letterContent.AppendLine("Subject: Request for Restocking Out-of-Stock Products")
        letterContent.AppendLine()
        letterContent.AppendLine("Dear Supplier,")
        letterContent.AppendLine()
        letterContent.AppendLine("We hope this message finds you well. The following products are currently out of stock:")
        letterContent.AppendLine()

        For Each item As String In medsList
            letterContent.AppendLine("• " & item)
        Next

        letterContent.AppendLine()
        letterContent.AppendLine("We kindly request your assistance in restocking these items at your earliest convenience.")
        letterContent.AppendLine("Please contact us to confirm availability and delivery arrangements.")
        letterContent.AppendLine()
        letterContent.AppendLine("Thank you for your continued partnership and prompt attention to this matter.")
        letterContent.AppendLine()
        letterContent.AppendLine("Sincerely,")
        letterContent.AppendLine()
        letterContent.AppendLine(nurseName)
        letterContent.AppendLine("School Nurse")
        letterContent.AppendLine("Phone: " & nurseContact)
        letterContent.AppendLine("Email: jbllauderes@gmail.com")

        ' Create and display the letter form
        Dim letterForm As New Form()
        letterForm.Text = "Restock Letter - " & DateTime.Now.ToString("yyyy-MM-dd")
        letterForm.Size = New Size(800, 600)
        letterForm.StartPosition = FormStartPosition.CenterParent

        ' Create main panel
        Dim mainPanel As New Panel()
        mainPanel.Dock = DockStyle.Fill
        mainPanel.Padding = New Padding(20)
        letterForm.Controls.Add(mainPanel)

        ' Create text box for letter content
        Dim txtLetter As New TextBox()
        txtLetter.Multiline = True
        txtLetter.ReadOnly = True
        txtLetter.ScrollBars = ScrollBars.Vertical
        txtLetter.Font = New Font("Arial", 11)
        txtLetter.Text = letterContent.ToString()
        txtLetter.Dock = DockStyle.Fill
        txtLetter.BackColor = Color.White

        ' Create button panel
        Dim buttonPanel As New Panel()
        buttonPanel.Height = 50
        buttonPanel.Dock = DockStyle.Bottom

        ' Create Print button
        Dim btnPrint As New Button()
        btnPrint.Text = "Print Letter"
        btnPrint.Size = New Size(100, 35)
        btnPrint.Location = New Point(10, 7)
        btnPrint.BackColor = Color.FromArgb(1, 53, 111)
        btnPrint.ForeColor = Color.White
        btnPrint.FlatStyle = FlatStyle.Flat

        ' Create Save button
        Dim btnSave As New Button()
        btnSave.Text = "Save as Text"
        btnSave.Size = New Size(100, 35)
        btnSave.Location = New Point(120, 7)
        btnSave.BackColor = Color.FromArgb(0, 123, 255)
        btnSave.ForeColor = Color.White
        btnSave.FlatStyle = FlatStyle.Flat

        ' Create Close button
        Dim btnClose As New Button()
        btnClose.Text = "Close"
        btnClose.Size = New Size(100, 35)
        btnClose.Location = New Point(230, 7)
        btnClose.BackColor = Color.Gray
        btnClose.ForeColor = Color.White
        btnClose.FlatStyle = FlatStyle.Flat

        ' Add event handlers
        AddHandler btnPrint.Click, Sub(sender, e) PrintLetter(letterContent.ToString())
        AddHandler btnSave.Click, Sub(sender, e) SaveLetterToFile(letterContent.ToString())
        AddHandler btnClose.Click, Sub(sender, e) letterForm.Close()

        ' Add controls to panels
        buttonPanel.Controls.AddRange({btnPrint, btnSave, btnClose})
        mainPanel.Controls.AddRange({txtLetter, buttonPanel})

        ' Show the form
        letterForm.ShowDialog()
    End Sub

    Private Sub SaveLetterToFile(letterContent As String)
        Try
            Using saveDialog As New SaveFileDialog()
                saveDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*"
                saveDialog.DefaultExt = "txt"
                saveDialog.FileName = "RestockLetter_" & DateTime.Now.ToString("yyyy-MM-dd") & ".txt"

                If saveDialog.ShowDialog() = DialogResult.OK Then
                    System.IO.File.WriteAllText(saveDialog.FileName, letterContent)
                    MessageBox.Show("Letter saved successfully to: " & saveDialog.FileName,
                              "Save Successful", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error saving letter: " & ex.Message,
                      "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Function GetCurrentUserInfo(userId As Integer) As DataTable
        Dim dt As New DataTable()

        Dim query As String = "SELECT nurse_fName, nurse_mName, nurse_lName, nurse_contactNumber, username 
                           FROM user 
                           WHERE UserID = @UserID"

        Using connection As New MySqlConnection(connString)
            Using command As New MySqlCommand(query, connection)
                command.Parameters.AddWithValue("@UserID", userId)
                Using adapter As New MySqlDataAdapter(command)
                    adapter.Fill(dt)
                End Using
            End Using
        End Using

        Return dt
    End Function

    Private Sub PrintLetter(letterText As String)
        Dim printDoc As New Printing.PrintDocument()

        ' Set landscape orientation
        printDoc.DefaultPageSettings.Landscape = True

        ' Optional: Adjust margins if needed (for a wider printable area)
        printDoc.DefaultPageSettings.Margins = New Printing.Margins(50, 50, 50, 50)

        AddHandler printDoc.PrintPage,
        Sub(sender, e)
            Dim font As New Font("Arial", 12)
            Dim layoutArea As RectangleF = e.MarginBounds

            ' Draw the letter text within the landscape bounds
            e.Graphics.DrawString(letterText, font, Brushes.Black, layoutArea)
        End Sub

        ' Show the print dialog
        Using printDialog As New PrintDialog()
            printDialog.Document = printDoc
            If printDialog.ShowDialog() = DialogResult.OK Then
                printDoc.Print()
            End If
        End Using
    End Sub



    Private Sub CheckForExpiringItemsWithAutoUpdate()
        Dim today As Date = Date.Today
        Dim sevenDaysFromNow As Date = today.AddDays(7)
        Dim fourteenDaysFromNow As Date = today.AddDays(14)

        Dim notAvailableItems As New StringBuilder()
        Dim expirationWarnings As New StringBuilder()
        Dim autoZeroedItems As New StringBuilder()
        Dim itemsToUpdate As New List(Of Integer) ' Store IDs of items to zero out

        ' Query to get all items
        Dim query As String = "SELECT InventoryID, ProductName, ExpiryDate, Quantity, Remarks FROM inventory"

        Using connection As New MySqlConnection(connString)
            connection.Open()
            Using command As New MySqlCommand(query, connection)
                Using reader As MySqlDataReader = command.ExecuteReader()

                    While reader.Read()
                        Dim expiryDateStr As String = If(IsDBNull(reader("ExpiryDate")), String.Empty, reader("ExpiryDate").ToString())
                        Dim productName As String = If(IsDBNull(reader("ProductName")), "Unknown Item", reader("ProductName").ToString())
                        Dim quantity As Integer = If(IsDBNull(reader("Quantity")), 0, Convert.ToInt32(reader("Quantity")))
                        Dim inventoryID As Integer = Convert.ToInt32(reader("InventoryID"))
                        Dim currentRemarks As String = If(IsDBNull(reader("Remarks")), String.Empty, reader("Remarks").ToString())

                        ' Check for zero quantity first
                        If quantity = 0 Then
                            itemsToUpdate.Add(inventoryID)
                            ' For zero quantity items, show expiry date if available
                            If Not String.IsNullOrWhiteSpace(expiryDateStr) Then
                                Dim zeroExpiryDateOpt As Date? = ParseExpiryDate(expiryDateStr)
                                If zeroExpiryDateOpt.HasValue Then
                                    autoZeroedItems.AppendLine($"  • {productName} (ID: {inventoryID})")
                                    autoZeroedItems.AppendLine($"    Expiration Date: {zeroExpiryDateOpt.Value:dddd, MMMM dd, yyyy}")
                                    If zeroExpiryDateOpt.Value < today Then
                                        Dim daysPastExpiry As Integer = (today - zeroExpiryDateOpt.Value).Days
                                        autoZeroedItems.AppendLine($"    Reason: EXPIRED AND ZERO QUANTITY - Item expired on {zeroExpiryDateOpt.Value:dddd, MMMM dd, yyyy} ({daysPastExpiry} day(s) ago)")
                                    ElseIf zeroExpiryDateOpt.Value.Date = today.Date Then
                                        autoZeroedItems.AppendLine($"    Reason: EXPIRES TODAY AND ZERO QUANTITY - Item expires on {zeroExpiryDateOpt.Value:dddd, MMMM dd, yyyy}")
                                    Else
                                        Dim daysUntilExpiry As Integer = (zeroExpiryDateOpt.Value - today).Days
                                        autoZeroedItems.AppendLine($"    Reason: ZERO QUANTITY - Item expires on {zeroExpiryDateOpt.Value:dddd, MMMM dd, yyyy} (in {daysUntilExpiry} days)")
                                    End If
                                    autoZeroedItems.AppendLine($"    Action: Quantity set to 0, marked as unavailable")
                                    autoZeroedItems.AppendLine()
                                Else
                                    autoZeroedItems.AppendLine($"  • {productName} (ID: {inventoryID})")
                                    autoZeroedItems.AppendLine($"    Expiration Date: No expiry date available")
                                    autoZeroedItems.AppendLine($"    Reason: ZERO QUANTITY - Item is out of stock")
                                    autoZeroedItems.AppendLine($"    Action: Quantity set to 0, marked as unavailable")
                                    autoZeroedItems.AppendLine()
                                End If
                            Else
                                autoZeroedItems.AppendLine($"  • {productName} (ID: {inventoryID})")
                                autoZeroedItems.AppendLine($"    Expiration Date: No expiry date available")
                                autoZeroedItems.AppendLine($"    Reason: ZERO QUANTITY - Item is out of stock")
                                autoZeroedItems.AppendLine($"    Action: Quantity set to 0, marked as unavailable")
                                autoZeroedItems.AppendLine()
                            End If
                            Continue While
                        End If

                        ' Skip if no expiry date
                        If String.IsNullOrWhiteSpace(expiryDateStr) Then
                            Continue While
                        End If

                        Dim expiryDateOpt As Date? = ParseExpiryDate(expiryDateStr)
                        If expiryDateOpt.HasValue Then
                            Dim expiryDate As Date = expiryDateOpt.Value

                            ' UPDATED: Auto-zero items that expire within 7 days (including already expired)
                            If expiryDate <= sevenDaysFromNow AndAlso quantity > 0 Then
                                itemsToUpdate.Add(inventoryID)
                                autoZeroedItems.AppendLine($"  • {productName} (ID: {inventoryID})")
                                autoZeroedItems.AppendLine($"    Expiration Date: {expiryDate:dddd, MMMM dd, yyyy}")

                                If expiryDate < today Then
                                    Dim daysPastExpiry As Integer = (today - expiryDate).Days
                                    autoZeroedItems.AppendLine($"    Reason: EXPIRED - Item expired on {expiryDate:dddd, MMMM dd, yyyy} ({daysPastExpiry} day(s) ago)")
                                ElseIf expiryDate.Date = today.Date Then
                                    autoZeroedItems.AppendLine($"    Reason: EXPIRES TODAY - Item expires on {expiryDate:dddd, MMMM dd, yyyy}")
                                Else
                                    Dim daysUntilExpiry As Integer = (expiryDate - today).Days
                                    If daysUntilExpiry = 1 Then
                                        autoZeroedItems.AppendLine($"    Reason: EXPIRING SOON - Item expires on {expiryDate:dddd, MMMM dd, yyyy} (in 1 day)")
                                    Else
                                        autoZeroedItems.AppendLine($"    Reason: EXPIRING SOON - Item expires on {expiryDate:dddd, MMMM dd, yyyy} (in {daysUntilExpiry} days)")
                                    End If
                                End If
                                autoZeroedItems.AppendLine($"    Action: Quantity set to 0, marked as unavailable")
                                autoZeroedItems.AppendLine()

                                ' 14-day expiration warning (for items that expire between 7-14 days)
                            ElseIf expiryDate <= fourteenDaysFromNow AndAlso expiryDate > sevenDaysFromNow AndAlso quantity > 0 Then
                                expirationWarnings.AppendLine($"  • {productName} (ID: {inventoryID})")
                                expirationWarnings.AppendLine($"    Expiration Date: {expiryDate:dddd, MMMM dd, yyyy}")
                                Dim daysUntilExpiry As Integer = (expiryDate - today).Days

                                If daysUntilExpiry <= 7 Then
                                    expirationWarnings.AppendLine($"    Status: WARNING - Expires on {expiryDate:dddd, MMMM dd, yyyy} (within a week - {daysUntilExpiry} day(s))")
                                ElseIf daysUntilExpiry <= 14 Then
                                    expirationWarnings.AppendLine($"    Status: CAUTION - Expires on {expiryDate:dddd, MMMM dd, yyyy} (within 2 weeks - {daysUntilExpiry} day(s))")
                                End If

                                expirationWarnings.AppendLine($"    Current Quantity: {quantity} units available")
                                expirationWarnings.AppendLine($"    Recommendation: Plan for restocking before {expiryDate:dddd, MMMM dd, yyyy}")
                                expirationWarnings.AppendLine()
                            End If
                        End If
                    End While

                    ' Close the reader before executing updates
                    reader.Close()

                    ' Update quantities and clear fields for items expiring within 7 days or with zero quantity
                    If itemsToUpdate.Count > 0 Then
                        For Each id As Integer In itemsToUpdate
                            Dim updateQuery As String = "UPDATE inventory SET Quantity = 0, Remarks = 'Expired 0r 0 Quantity', Ok = NULL, NotOk = NULL, Receipt = NULL WHERE InventoryID = @InventoryID"
                            Using updateCommand As New MySqlCommand(updateQuery, connection)
                                updateCommand.Parameters.AddWithValue("@InventoryID", id)
                                updateCommand.ExecuteNonQuery()
                            End Using
                        Next
                    End If
                End Using
            End Using
        End Using

        ' Create single comprehensive message with better formatting
        Dim fullMessage As New StringBuilder()
        Dim messageTitle As String = "INVENTORY STATUS REPORT - " & today.ToString("dddd, MMMM dd, yyyy")
        Dim messageIcon As MessageBoxIcon = MessageBoxIcon.Information

        ' Add auto-zeroed items section
        If autoZeroedItems.Length > 0 Then
            fullMessage.AppendLine("EXPIRED/OUT OF STOCK ITEMS:")
            fullMessage.AppendLine("───────────────────────────────────────────────────────────────")
            fullMessage.AppendLine(autoZeroedItems.ToString())
            messageIcon = MessageBoxIcon.Warning
        End If

        ' Add expiration warnings section  
        If expirationWarnings.Length > 0 Then
            If fullMessage.Length > 0 Then
                fullMessage.AppendLine("═══════════════════════════════════════════════════════════════")
            End If
            fullMessage.AppendLine("                      EXPIRATION WARNINGS")
            fullMessage.AppendLine("═══════════════════════════════════════════════════════════════")
            fullMessage.AppendLine("The following items will expire within 8-14 days:")
            fullMessage.AppendLine("(Please plan for restocking)")
            fullMessage.AppendLine()
            fullMessage.AppendLine("ITEMS REQUIRING ATTENTION:")
            fullMessage.AppendLine("───────────────────────────────────────────────────────────────")
            fullMessage.AppendLine(expirationWarnings.ToString())
            If messageIcon = MessageBoxIcon.Information Then messageIcon = MessageBoxIcon.Warning
        End If

        ' Show message box with custom form for better readability
        If fullMessage.Length > 0 Then
            ShowLargeMessageBox(fullMessage.ToString(), messageTitle, messageIcon)

            ' Refresh grid if items were updated
            If autoZeroedItems.Length > 0 Then
                RefreshDataGrid()
            End If
        Else
            MessageBox.Show("═══════════════════════════════════════════════════════════════" & vbCrLf &
               "                 INVENTORY STATUS REPORT" & vbCrLf &
               "═══════════════════════════════════════════════════════════════" & vbCrLf & vbCrLf &
               "✓ All items are within acceptable expiry ranges." & vbCrLf &
               "✓ No expired or zero quantity items found." & vbCrLf &
               "✓ No items expiring within the next 14 days." & vbCrLf & vbCrLf &
               "Report Date: " & today.ToString("dddd, MMMM dd, yyyy"),
               "Inventory Status - All Clear",
               MessageBoxButtons.OK,
               MessageBoxIcon.Information)
        End If

        ' 🔹 ADDED: Automatically select first cell after ANY status message
        AutoSelectFirstGridRow()

    End Sub


    Private Sub AutoSelectFirstGridRow()
        Try
            Dim currentDataGridView As DataGridView = Nothing

            ' Get the current active DataGridView based on selected tab
            Select Case ViewInventoryControl.SelectedIndex
                Case 0 : currentDataGridView = viewEquipments.dgvEquipments
                Case 1 : currentDataGridView = viewMedicines.dgvMedicines
                Case 2 : currentDataGridView = viewMaterials.dgvMaterials
                Case 3 : currentDataGridView = viewPhysical.dgvPhysical
            End Select

            ' If we have a DataGridView and it has rows
            If currentDataGridView IsNot Nothing AndAlso currentDataGridView.Rows.Count > 0 Then
                ' Clear any existing selection
                currentDataGridView.ClearSelection()

                ' Select the first row and first cell
                currentDataGridView.CurrentCell = currentDataGridView.Rows(0).Cells(0)

                ' Manually trigger the CellClick event to refresh details panel
                DataGridView_CellClick(currentDataGridView, New DataGridViewCellEventArgs(0, 0))
            End If

        Catch ex As Exception
            ' Silently handle any errors to prevent disruption
            ' Could add logging here if needed
        End Try
    End Sub



    ' Add this new method to display large message boxes
    Private Sub ShowLargeMessageBox(message As String, title As String, icon As MessageBoxIcon)
        ' Create a custom form for better message display
        Dim msgForm As New Form()
        msgForm.Text = title
        msgForm.Size = New Size(800, 600)
        msgForm.StartPosition = FormStartPosition.CenterParent
        msgForm.MaximizeBox = False
        msgForm.MinimizeBox = False
        msgForm.FormBorderStyle = FormBorderStyle.FixedDialog

        ' Create main panel
        Dim mainPanel As New Panel()
        mainPanel.Dock = DockStyle.Fill
        mainPanel.Padding = New Padding(20)
        msgForm.Controls.Add(mainPanel)

        ' Create text box for message content
        Dim txtMessage As New TextBox()
        txtMessage.Multiline = True
        txtMessage.ReadOnly = True
        txtMessage.ScrollBars = ScrollBars.Vertical
        txtMessage.Font = New Font("Courier New", 10)
        txtMessage.Text = message
        txtMessage.Dock = DockStyle.Fill
        txtMessage.BackColor = Color.White
        txtMessage.WordWrap = True

        ' Create button panel
        Dim buttonPanel As New Panel()
        buttonPanel.Height = 50
        buttonPanel.Dock = DockStyle.Bottom

        ' Create OK button
        Dim btnOK As New Button()
        btnOK.Text = "OK"
        btnOK.Size = New Size(100, 35)
        btnOK.Anchor = AnchorStyles.None
        btnOK.Location = New Point((buttonPanel.Width - btnOK.Width) \ 2, 7)
        btnOK.BackColor = Color.FromArgb(1, 53, 111)
        btnOK.ForeColor = Color.White
        btnOK.FlatStyle = FlatStyle.Flat
        btnOK.DialogResult = DialogResult.OK

        ' Add event handler
        AddHandler btnOK.Click, Sub(sender, e) msgForm.Close()

        ' Add controls to panels
        buttonPanel.Controls.Add(btnOK)
        mainPanel.Controls.AddRange({txtMessage, buttonPanel})

        ' Show the form
        msgForm.ShowDialog()
    End Sub
    ' Add this method to handle manual updates for zero quantity items found in NoAvailable()
    Private Sub UpdateZeroQuantityItems()
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim updateQuery As String = "UPDATE inventory SET Remarks = 'Expired 0r 0 Quantity', Ok = NULL, NotOk = NULL, Receipt = NULL WHERE Quantity = 0 AND (Remarks IS NULL OR Remarks = '' OR Remarks != 'Expired 0r 0 Quantity')"

        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()
                Dim cmd As New MySqlCommand(updateQuery, conn)
                Dim rowsAffected As Integer = cmd.ExecuteNonQuery()

                If rowsAffected > 0 Then
                    MessageBox.Show($"{rowsAffected} zero quantity items have been updated with 'Expired 0r 0 Quantity' remarks.", "Zero Quantity Items Updated", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    RefreshDataGrid()
                End If
            Catch ex As Exception
                MessageBox.Show("Error updating zero quantity items: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    ' Also update the IsItemAvailableForDispensing function to reflect this change
    Public Function IsItemAvailableForDispensing(expiryDateStr As String, quantity As Integer) As Boolean
        ' Items with zero quantity are not available
        If quantity = 0 Then
            Return False
        End If

        If String.IsNullOrWhiteSpace(expiryDateStr) Then
            Return True ' Items without expiry date are available if quantity > 0
        End If

        Dim expiryDateOpt As Date? = ParseExpiryDate(expiryDateStr)
        If expiryDateOpt.HasValue Then
            Dim expiryDate As Date = expiryDateOpt.Value
            Dim sevenDaysFromNow As Date = Date.Today.AddDays(7)

            ' UPDATED: Not available if expiring within 7 days (since they get auto-zeroed)
            Return expiryDate > sevenDaysFromNow
        End If

        Return True ' If can't parse date, assume available if quantity > 0
    End Function
    ' Enhanced helper function to check if item is available for dispensing


    ' Method to check and update expired items (can be called periodically)
    Private Sub ProcessExpiredItems()
        Dim today As Date = Date.Today
        Dim sevenDaysAgo As Date = today.AddDays(-7)

        Dim query As String = "UPDATE inventory SET Quantity = 0 WHERE ExpiryDate IS NOT NULL AND STR_TO_DATE(CONCAT(ExpiryDate, '/01'), '%Y/%m/%d') < @SevenDaysAgo AND Quantity > 0"

        Using connection As New MySqlConnection(connString)
            Try
                connection.Open()
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@SevenDaysAgo", sevenDaysAgo.ToString("yyyy-MM-dd"))
                    Dim rowsAffected As Integer = command.ExecuteNonQuery()

                    If rowsAffected > 0 Then
                        MessageBox.Show($"{rowsAffected} expired items have been automatically set to quantity 0.", "Expired Items Updated", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        RefreshDataGrid()
                    End If
                End Using
            Catch ex As Exception
                MessageBox.Show("Error processing expired items: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub


    Private Function ParseExpiryDate(expiryDateStr As String) As Date?
        Try
            Dim yearMonthParts = expiryDateStr.Split("/"c)
            Dim year As Integer = Integer.Parse(yearMonthParts(0))
            Dim month As Integer = Integer.Parse(yearMonthParts(1))

            ' Last day of the month
            Dim lastDay As Integer = DateTime.DaysInMonth(year, month)
            Return New DateTime(year, month, lastDay)
        Catch
            Return Nothing
        End Try
    End Function


    Private Sub Btn_Create_Click(sender As Object, e As EventArgs) Handles btn_Create.Click
        Dim inventoryForm As New FormInventory()
        inventoryForm.IsUpdateMode = False

        ' Set the selected category based on the active tab
        Select Case ViewInventoryControl.SelectedIndex
            Case 0
                inventoryForm.SelectedCategory = "Equipments/Appliances"
            Case 1
                inventoryForm.SelectedCategory = "Medications"
            Case 2
                inventoryForm.SelectedCategory = "Materials"
            Case 3
                inventoryForm.SelectedCategory = "Physical"
        End Select

        AddHandler inventoryForm.InventoryUpdated, AddressOf RefreshDataGrid
        If inventoryForm.ShowDialog() = DialogResult.OK Then
            RefreshDataGrid() ' Refresh data grid after creating new inventory
        End If
    End Sub

    Public Function GetSelectedCategory() As String
        Select Case ViewInventoryControl.SelectedIndex
            Case 0
                Return "Equipments/Appliances"
            Case 1
                Return "Medications"
            Case 2
                Return "Materials"
            Case 3
                Return "Physical"
            Case Else
                Return String.Empty
        End Select
    End Function
    Private Sub Btn_Update_Click(sender As Object, e As EventArgs) Handles btn_Update.Click
        Dim selectedRow As DataGridViewRow = Nothing
        Select Case ViewInventoryControl.SelectedIndex
            Case 0 : selectedRow = viewEquipments.dgvEquipments.CurrentRow
            Case 1 : selectedRow = viewMedicines.dgvMedicines.CurrentRow
            Case 2 : selectedRow = viewMaterials.dgvMaterials.CurrentRow
            Case 3 : selectedRow = viewPhysical.dgvPhysical.CurrentRow
        End Select

        If selectedRow IsNot Nothing Then
            Dim inventoryID As Integer = Convert.ToInt32(selectedRow.Cells("InventoryID").Value)
            Dim inventoryForm As New FormInventory()
            inventoryForm.IsUpdateMode = True
            inventoryForm.LoadInventory(inventoryID)
            AddHandler inventoryForm.InventoryUpdated, AddressOf RefreshDataGrid
            If inventoryForm.ShowDialog() = DialogResult.OK Then
                RefreshDataGrid() ' Refresh data grid after updating inventory
            End If
        Else
            MessageBox.Show("Please select an inventory item to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub Btn_Delete_Click(sender As Object, e As EventArgs) Handles btn_Delete.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to delete this inventory item?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If result = DialogResult.Yes Then
            Dim selectedRow As DataGridViewRow = Nothing
            Select Case ViewInventoryControl.SelectedIndex
                Case 0 : selectedRow = viewEquipments.dgvEquipments.CurrentRow
                Case 1 : selectedRow = viewMedicines.dgvMedicines.CurrentRow
                Case 2 : selectedRow = viewMaterials.dgvMaterials.CurrentRow
                Case 3 : selectedRow = viewPhysical.dgvPhysical.CurrentRow
            End Select

            If selectedRow IsNot Nothing Then
                Try
                    Dim inventoryID As Integer = Convert.ToInt32(selectedRow.Cells("InventoryID").Value)
                    Dim query As String = "DELETE FROM inventory WHERE InventoryID = @InventoryID"
                    Using connection As New MySqlConnection(connString)
                        connection.Open()
                        Using command As New MySqlCommand(query, connection)
                            command.Parameters.AddWithValue("@InventoryID", inventoryID)
                            command.ExecuteNonQuery()
                        End Using
                    End Using
                    MessageBox.Show("Inventory item deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    RefreshDataGrid()
                Catch ex As Exception
                    MessageBox.Show("Error deleting inventory item: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            Else
                MessageBox.Show("Please select an inventory item to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End If
    End Sub

    Private Sub RefreshDataGrid()
        Select Case ViewInventoryControl.SelectedIndex
            Case 0
                viewEquipments.LoadEquipmentsData()
            Case 1
                viewMedicines.LoadMedicinesData()
            Case 2
                viewMaterials.LoadMaterialsData()
            Case 3
                viewPhysical.LoadPhysicalData()
        End Select
    End Sub
    Private Sub txt_search_TextChanged(sender As Object, e As EventArgs) Handles txt_search.TextChanged
        Dim searchTerm As String = txt_search.Text.Trim()
        Select Case ViewInventoryControl.SelectedIndex
            Case 0
                viewEquipments.LoadEquipmentsData(searchTerm)
            Case 1
                viewMedicines.LoadMedicinesData(searchTerm)
            Case 2
                viewMaterials.LoadMaterialsData(searchTerm)
            Case 3
                viewPhysical.LoadPhysicalData(searchTerm)
        End Select
    End Sub

    Private Sub DataGridView_CellClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Exit Sub

        Try
            ' Retrieve the DataGridView that triggered the event
            Dim dgv As DataGridView = TryCast(sender, DataGridView)
            If dgv Is Nothing Then Exit Sub

            ' Get the selected row
            Dim selectedRow As DataGridViewRow = dgv.Rows(e.RowIndex)

            ' Clear previous details from the panel to avoid stacking
            PanelDetails.Controls.Clear()

            ' Configure PanelDetails for a better UI experience
            With PanelDetails
                .BackColor = Color.FromArgb(248, 249, 250)
                .BorderStyle = BorderStyle.FixedSingle
                .AutoScroll = True
                .Padding = New Padding(20)
                .Visible = True
            End With

            ' Create main container panel
            Dim mainContainer As New Panel()
            mainContainer.AutoSize = True
            mainContainer.Dock = DockStyle.Top
            mainContainer.BackColor = Color.Transparent

            ' Add header
            CreateDetailHeader(mainContainer, "INVENTORY ITEM DETAILS")

            ' Create sections
            Dim yOffset As Integer = 60

            ' Basic Information Section
            yOffset = CreateSection(mainContainer, "BASIC INFORMATION", yOffset, selectedRow,
                               {"InventoryID", "ProductName", "Category", "Year", "Month"})

            ' Quantity & Status Section
            yOffset = CreateSection(mainContainer, "QUANTITY & STATUS", yOffset, selectedRow,
                               {"Quantity", "Unit", "Ok", "NotOk"})

            ' Expiry & Receipt Section
            yOffset = CreateSection(mainContainer, "EXPIRY & DOCUMENTATION", yOffset, selectedRow,
                               {"ExpiryDate", "Receipt", "Remarks"})

            ' Dispensing Information Section
            yOffset = CreateDispenseSection(mainContainer, "DISPENSING INFORMATION", yOffset, selectedRow)

            ' Add status indicators
            yOffset = CreateStatusIndicators(mainContainer, yOffset, selectedRow)

            PanelDetails.Controls.Add(mainContainer)

        Catch ex As Exception
            MessageBox.Show("An error occurred while displaying row details: " & vbCrLf & ex.Message,
                       "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub CreateDetailHeader(container As Panel, title As String)
        Dim headerPanel As New Panel()
        headerPanel.Size = New Size(container.Width - 40, 50)
        headerPanel.Location = New Point(0, 0)
        headerPanel.BackColor = Color.FromArgb(1, 53, 111)

        Dim headerLabel As New Label()
        headerLabel.Text = title
        headerLabel.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        headerLabel.ForeColor = Color.White
        headerLabel.TextAlign = ContentAlignment.MiddleCenter
        headerLabel.Dock = DockStyle.Fill

        headerPanel.Controls.Add(headerLabel)
        container.Controls.Add(headerPanel)
    End Sub

    Private Function CreateSection(container As Panel, sectionTitle As String, yOffset As Integer,
                              selectedRow As DataGridViewRow, columns As String()) As Integer
        ' Section header
        Dim sectionHeader As New Label()
        sectionHeader.Text = sectionTitle
        sectionHeader.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        sectionHeader.ForeColor = Color.FromArgb(1, 53, 111)
        sectionHeader.Location = New Point(10, yOffset)
        sectionHeader.AutoSize = True
        container.Controls.Add(sectionHeader)

        yOffset += 30

        ' Section content panel
        Dim sectionPanel As New Panel()
        sectionPanel.Location = New Point(10, yOffset)
        sectionPanel.Size = New Size(container.Width - 20, columns.Length * 35 + 20)
        sectionPanel.BackColor = Color.White
        sectionPanel.BorderStyle = BorderStyle.FixedSingle

        Dim itemY As Integer = 10
        For Each columnName In columns
            ' Check if the column exists in the DataGridView
            If selectedRow.DataGridView.Columns.Contains(columnName) Then
                Dim cellValue As String = If(IsDBNull(selectedRow.Cells(columnName).Value) OrElse
                                       selectedRow.Cells(columnName).Value Is Nothing,
                                       "N/A", selectedRow.Cells(columnName).Value.ToString().Trim())

                ' Create field container
                Dim fieldContainer As New Panel()
                fieldContainer.Location = New Point(10, itemY)
                fieldContainer.Size = New Size(sectionPanel.Width - 20, 25)
                fieldContainer.BackColor = Color.Transparent

                ' Field label
                Dim lblField As New Label()
                lblField.Text = GetFriendlyFieldName(columnName) & ":"
                lblField.Font = New Font("Segoe UI", 9, FontStyle.Bold)
                lblField.ForeColor = Color.FromArgb(52, 58, 64)
                lblField.Location = New Point(0, 3)
                lblField.Size = New Size(120, 20)

                ' Field value
                Dim lblValue As New Label()
                lblValue.Text = FormatFieldValue(columnName, cellValue)
                lblValue.Font = New Font("Segoe UI", 9)
                lblValue.ForeColor = GetValueColor(columnName, cellValue)
                lblValue.Location = New Point(125, 3)
                lblValue.Size = New Size(fieldContainer.Width - 130, 20)
                sectionPanel.Anchor = AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Top
                fieldContainer.Anchor = AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Top
                lblValue.Anchor = AnchorStyles.Left Or AnchorStyles.Right

                ' Add special formatting for certain fields
                If columnName = "Quantity" AndAlso cellValue = "0" Then
                    lblValue.BackColor = Color.LightCoral
                    lblValue.ForeColor = Color.DarkRed
                ElseIf columnName = "ExpiryDate" AndAlso Not String.IsNullOrEmpty(cellValue) AndAlso cellValue <> "N/A" Then
                    lblValue.BackColor = GetExpiryBackColor(cellValue)
                    If lblValue.BackColor <> Color.White Then
                        lblValue.ForeColor = Color.White
                    End If
                End If

                fieldContainer.Controls.AddRange({lblField, lblValue})
                sectionPanel.Controls.Add(fieldContainer)
                itemY += 30
            End If
        Next

        container.Controls.Add(sectionPanel)
        Return yOffset + sectionPanel.Height + 20
    End Function

    Private Function CreateDispenseSection(container As Panel, sectionTitle As String, yOffset As Integer,
                                     selectedRow As DataGridViewRow) As Integer
        ' Section header
        Dim sectionHeader As New Label()
        sectionHeader.Text = sectionTitle
        sectionHeader.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        sectionHeader.ForeColor = Color.FromArgb(1, 53, 111)
        sectionHeader.Location = New Point(10, yOffset)
        sectionHeader.AutoSize = True
        container.Controls.Add(sectionHeader)

        yOffset += 30

        ' Get dispense data
        Dim dispenseValue As String = If(IsDBNull(selectedRow.Cells("Dispense").Value) OrElse
                                   selectedRow.Cells("Dispense").Value Is Nothing,
                                   "", selectedRow.Cells("Dispense").Value.ToString().Trim())

        ' Section content panel
        Dim sectionPanel As New Panel()
        sectionPanel.Location = New Point(10, yOffset)
        sectionPanel.Size = New Size(container.Width - 20, 120)
        sectionPanel.BackColor = Color.White
        sectionPanel.BorderStyle = BorderStyle.FixedSingle

        ' Dispense history
        Dim lblDispenseHistory As New Label()
        lblDispenseHistory.Text = "Dispense History:"
        lblDispenseHistory.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        lblDispenseHistory.ForeColor = Color.FromArgb(52, 58, 64)
        lblDispenseHistory.Location = New Point(10, 10)
        lblDispenseHistory.AutoSize = True

        Dim lblDispenseValue As New Label()
        lblDispenseValue.Text = If(String.IsNullOrEmpty(dispenseValue), "No dispense records", dispenseValue)
        lblDispenseValue.Font = New Font("Segoe UI", 9)
        lblDispenseValue.ForeColor = Color.FromArgb(73, 80, 87)
        lblDispenseValue.Location = New Point(10, 35)
        lblDispenseValue.Size = New Size(sectionPanel.Width - 20, 25)

        ' Total dispense calculation
        Dim totalDispense As Integer = CalculateDispenseTotal(dispenseValue)
        Dim lblTotalDispense As New Label()
        lblTotalDispense.Text = "Total Dispensed:"
        lblTotalDispense.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        lblTotalDispense.ForeColor = Color.FromArgb(52, 58, 64)
        lblTotalDispense.Location = New Point(10, 70)
        lblTotalDispense.AutoSize = True

        Dim lblTotalValue As New Label()
        lblTotalValue.Text = totalDispense.ToString() & " units"
        lblTotalValue.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        lblTotalValue.ForeColor = If(totalDispense > 0, Color.FromArgb(40, 167, 69), Color.FromArgb(108, 117, 125))
        lblTotalValue.Location = New Point(120, 70)
        lblTotalValue.AutoSize = True

        sectionPanel.Controls.AddRange({lblDispenseHistory, lblDispenseValue, lblTotalDispense, lblTotalValue})
        container.Controls.Add(sectionPanel)

        Return yOffset + sectionPanel.Height + 20
    End Function

    Private Function CreateStatusIndicators(container As Panel, yOffset As Integer, selectedRow As DataGridViewRow) As Integer
        Dim statusPanel As New Panel()
        statusPanel.Location = New Point(10, yOffset)
        statusPanel.Size = New Size(container.Width - 20, 80)
        statusPanel.BackColor = Color.White
        statusPanel.BorderStyle = BorderStyle.FixedSingle

        ' Status header
        Dim statusHeader As New Label()
        statusHeader.Text = "ITEM STATUS"
        statusHeader.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        statusHeader.ForeColor = Color.FromArgb(1, 53, 111)
        statusHeader.Location = New Point(10, 10)
        statusHeader.AutoSize = True

        ' Get status information
        Dim quantity As Integer = If(IsDBNull(selectedRow.Cells("Quantity").Value), 0,
                                Convert.ToInt32(selectedRow.Cells("Quantity").Value))
        Dim expiryDateStr As String = If(IsDBNull(selectedRow.Cells("ExpiryDate").Value), "",
                                   selectedRow.Cells("ExpiryDate").Value.ToString())
        Dim isAvailable As Boolean = IsItemAvailableForDispensing(expiryDateStr, quantity)

        ' Status indicator
        Dim statusIndicator As New Label()
        statusIndicator.Location = New Point(10, 35)
        statusIndicator.Size = New Size(200, 30)
        statusIndicator.TextAlign = ContentAlignment.MiddleCenter
        statusIndicator.Font = New Font("Segoe UI", 9, FontStyle.Bold)

        If quantity = 0 Then
            statusIndicator.Text = "OUT OF STOCK"
            statusIndicator.BackColor = Color.FromArgb(220, 53, 69)
            statusIndicator.ForeColor = Color.White
        ElseIf Not isAvailable Then
            statusIndicator.Text = "EXPIRED/EXPIRING"
            statusIndicator.BackColor = Color.FromArgb(255, 193, 7)
            statusIndicator.ForeColor = Color.Black
        Else
            statusIndicator.Text = "AVAILABLE"
            statusIndicator.BackColor = Color.FromArgb(40, 167, 69)
            statusIndicator.ForeColor = Color.White
        End If

        ' Additional status info
        Dim statusInfo As New Label()
        statusInfo.Text = GetStatusDescription(quantity, expiryDateStr)
        statusInfo.Font = New Font("Segoe UI", 8)
        statusInfo.ForeColor = Color.FromArgb(108, 117, 125)
        statusInfo.Location = New Point(220, 35)
        statusInfo.Size = New Size(statusPanel.Width - 230, 30)

        statusPanel.Controls.AddRange({statusHeader, statusIndicator, statusInfo})
        container.Controls.Add(statusPanel)

        Return yOffset + statusPanel.Height + 20
    End Function

    Private Function GetFriendlyFieldName(fieldName As String) As String
        Select Case fieldName
            Case "InventoryID" : Return "Item ID"
            Case "ProductName" : Return "Product Name"
            Case "ExpiryDate" : Return "Expiry Date"
            Case "NotOk" : Return "Damaged"
            Case Else : Return fieldName
        End Select
    End Function

    Private Function FormatFieldValue(fieldName As String, value As String) As String
        Select Case fieldName
            Case "ExpiryDate"
                If Not String.IsNullOrEmpty(value) AndAlso value <> "N/A" Then
                    Dim expiryDate As Date? = ParseExpiryDate(value)
                    If expiryDate.HasValue Then
                        Return expiryDate.Value.ToString("MMMM yyyy") & " (" & value & ")"
                    End If
                End If
                Return value
            Case "Quantity"
                Return value & " units"
            Case Else
                Return value
        End Select
    End Function

    Private Function GetValueColor(fieldName As String, value As String) As Color
        Select Case fieldName
            Case "Quantity"
                If value = "0" Then Return Color.DarkRed
            Case "Remarks"
                If value.Contains("Expired") Then Return Color.DarkRed
        End Select
        Return Color.FromArgb(73, 80, 87)
    End Function

    Private Function GetExpiryBackColor(expiryDateStr As String) As Color
        If String.IsNullOrEmpty(expiryDateStr) OrElse expiryDateStr = "N/A" Then
            Return Color.White
        End If

        Dim expiryDate As Date? = ParseExpiryDate(expiryDateStr)
        If expiryDate.HasValue Then
            Dim today As Date = Date.Today
            Dim sevenDaysFromNow As Date = today.AddDays(7)
            Dim fourteenDaysFromNow As Date = today.AddDays(14)

            If expiryDate.Value < today Then
                Return Color.Red
            ElseIf expiryDate.Value <= sevenDaysFromNow Then
                Return Color.DarkOrange
            ElseIf expiryDate.Value <= fourteenDaysFromNow Then
                Return Color.Orange
            End If
        End If

        Return Color.White
    End Function

    Private Function GetStatusDescription(quantity As Integer, expiryDateStr As String) As String
        If quantity = 0 Then
            Return "Item is currently out of stock and needs restocking."
        End If

        If Not String.IsNullOrEmpty(expiryDateStr) AndAlso expiryDateStr <> "N/A" Then
            Dim expiryDate As Date? = ParseExpiryDate(expiryDateStr)
            If expiryDate.HasValue Then
                Dim daysUntilExpiry As Integer = (expiryDate.Value - Date.Today).Days
                If daysUntilExpiry < 0 Then
                    Return $"Item expired {Math.Abs(daysUntilExpiry)} day(s) ago."
                ElseIf daysUntilExpiry <= 7 Then
                    Return $"Item expires in {daysUntilExpiry} day(s)."
                ElseIf daysUntilExpiry <= 14 Then
                    Return $"Item expires in {daysUntilExpiry} day(s) - plan for restocking."
                Else
                    Return $"Item expires in {daysUntilExpiry} day(s)."
                End If
            End If
        End If

        Return $"{quantity} units available for dispensing."
    End Function
    Private Function CalculateDispenseTotal(dispenseString As String) As Integer
        Dim total As Integer = 0
        Dim values As String() = dispenseString.Split(New Char() {","c}, StringSplitOptions.RemoveEmptyEntries)

        For Each value As String In values
            Dim trimmedValue As String = value.Trim()
            Dim number As Integer

            ' Check if the trimmed value is a number
            If Integer.TryParse(trimmedValue, number) Then
                total += number
            End If
        Next
        Return total
    End Function

    Private Sub AssignDataGridHandlers()
        ' Remove existing handlers to avoid duplicate events
        RemoveHandler viewEquipments.dgvEquipments.CellClick, AddressOf DataGridView_CellClick
        RemoveHandler viewMedicines.dgvMedicines.CellClick, AddressOf DataGridView_CellClick
        RemoveHandler viewMaterials.dgvMaterials.CellClick, AddressOf DataGridView_CellClick
        RemoveHandler viewPhysical.dgvPhysical.CellClick, AddressOf DataGridView_CellClick

        ' Attach handlers based on the active tab
        Select Case ViewInventoryControl.SelectedIndex
            Case 0 : AddHandler viewEquipments.dgvEquipments.CellClick, AddressOf DataGridView_CellClick
            Case 1 : AddHandler viewMedicines.dgvMedicines.CellClick, AddressOf DataGridView_CellClick
            Case 2 : AddHandler viewMaterials.dgvMaterials.CellClick, AddressOf DataGridView_CellClick
            Case 3 : AddHandler viewPhysical.dgvPhysical.CellClick, AddressOf DataGridView_CellClick
        End Select
    End Sub
    Private Sub DataGridView_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        If e.RowIndex < 0 Then Exit Sub

        Try
            ' Retrieve the DataGridView that triggered the event
            Dim dgv As DataGridView = TryCast(sender, DataGridView)
            If dgv Is Nothing Then Exit Sub

            ' Get the selected row
            Dim selectedRow As DataGridViewRow = dgv.Rows(e.RowIndex)

            ' Clear previous details from the panel to avoid stacking
            PanelDetails.Controls.Clear()

            ' Configure PanelDetails for a better UI experience
            With PanelDetails
                .BackColor = Color.White
                .BorderStyle = BorderStyle.FixedSingle
                .AutoScroll = True
                .Padding = New Padding(15)
                .Visible = True ' Ensure the panel is visible
            End With

            ' Initialize vertical spacing for dynamic label placement
            Dim yPosition As Integer = 10

            ' Loop through each cell in the selected row to display data
            For Each cell As DataGridViewCell In selectedRow.Cells
                ' Retrieve column name and cell value
                Dim columnName As String = cell.OwningColumn.HeaderText
                Dim cellValue As String = If(IsDBNull(cell.Value) OrElse cell.Value Is Nothing, "N/A", cell.Value.ToString().Trim())

                ' Create a new label for the column name (Bold for emphasis)
                Dim lblColumn As New Label() With {
                .Text = columnName & ":",
                .AutoSize = True,
                .Location = New Point(10, yPosition),
                .Font = New Font("Arial", 10, FontStyle.Bold),
                .ForeColor = Color.DarkBlue
            }

                ' Create a separate label for the cell value (Normal font style)
                Dim lblValue As New Label() With {
                .Text = cellValue,
                .AutoSize = True,
                .Location = New Point(150, yPosition),
                .Font = New Font("Arial", 10, FontStyle.Regular),
                .ForeColor = Color.DarkBlue
            }

                ' Add labels to the PanelDetails
                PanelDetails.Controls.Add(lblColumn)
                PanelDetails.Controls.Add(lblValue)

                ' Increment yPosition to space out labels properly
                yPosition += 30
                If columnName = "Dispense" Then
                    Dim total As Integer = CalculateDispenseTotal(cellValue)

                    ' Label for "Total Dispense:"
                    Dim lblTotalColumn As New Label() With {
                        .Text = "Total Dispense:",
                        .AutoSize = True,
                        .Location = New Point(10, yPosition),
                        .Font = New Font("Arial", 10, FontStyle.Bold),
                        .ForeColor = Color.DarkBlue
                    }

                    ' Label for the total value (aligned like other values)
                    Dim lblTotalValue As New Label() With {
                        .Text = total.ToString(),
                        .AutoSize = True,
                        .Location = New Point(150, yPosition),
                        .Font = New Font("Arial", 10, FontStyle.Regular),
                        .ForeColor = Color.DarkBlue
                    }

                    PanelDetails.Controls.Add(lblTotalColumn)
                    PanelDetails.Controls.Add(lblTotalValue)
                    yPosition += 30
                End If


            Next

        Catch ex As Exception
            ' Display detailed error message if an exception occurs
            MessageBox.Show("An error occurred while displaying row details: " & vbCrLf & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


End Class

Partial Public Class Equipments
    Private connString As String = "server=localhost;userid=root;password=-gold123456789;database=xavieracademy"
    Public dgvEquipments As New DataGridView()

    Public Sub Equipments_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Initialize DataGridView properties
        dgvEquipments.Dock = DockStyle.Fill
        dgvEquipments.RowHeadersVisible = False
        dgvEquipments.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvEquipments.ReadOnly = True

        ' Add the DataGridView to the UserControl
        Controls.Add(dgvEquipments)

        ' Load data
        LoadEquipmentsData()
    End Sub

    Private Sub FormatExpiryDates()
        For Each row As DataGridViewRow In dgvEquipments.Rows
            If Not row.IsNewRow Then
                Dim expiryDateCell = row.Cells("ExpiryDate")
                Dim quantityCell = row.Cells("Quantity")
                Dim remarksCell = row.Cells("Remarks")

                If expiryDateCell.Value IsNot Nothing AndAlso quantityCell.Value IsNot Nothing Then
                    Dim expiryDateStr As String = expiryDateCell.Value.ToString()
                    Dim quantity As Integer = 0
                    Dim remarks As String = If(remarksCell.Value IsNot Nothing, remarksCell.Value.ToString(), "")

                    ' Get quantity value
                    Integer.TryParse(quantityCell.Value.ToString(), quantity)

                    ' PRIORITY: Check for zero quantity first (Light Red)
                    If quantity = 0 Then
                        ' Light red for zero quantity items
                        expiryDateCell.Style.BackColor = Color.LightCoral
                        expiryDateCell.Style.ForeColor = Color.DarkRed
                        row.DefaultCellStyle.BackColor = Color.MistyRose
                        ' Highlight the quantity cell too
                        quantityCell.Style.BackColor = Color.LightCoral
                        quantityCell.Style.ForeColor = Color.DarkRed
                        ' Highlight remarks if it contains the automatic text
                        If remarks = "Expired 0r 0 Quantity" Then
                            remarksCell.Style.BackColor = Color.LightCoral
                            remarksCell.Style.ForeColor = Color.DarkRed
                        End If
                        Continue For ' Skip expiry date checks for zero quantity items
                    End If

                    ' Only format expiry dates if there's an expiry date AND quantity > 0
                    If Not String.IsNullOrWhiteSpace(expiryDateStr) Then
                        Dim expiryDateOpt As Date? = ParseExpiryDate(expiryDateStr)

                        If expiryDateOpt.HasValue Then
                            Dim expiryDate As Date = expiryDateOpt.Value
                            Dim today As Date = Date.Today
                            Dim sevenDaysFromNow As Date = today.AddDays(7)
                            Dim fourteenDaysFromNow As Date = today.AddDays(14)

                            ' Apply color coding based on expiry rules (only for items with quantity > 0)
                            If expiryDate < today.AddDays(-7) Then
                                ' Dark red for items expired more than 7 days
                                expiryDateCell.Style.BackColor = Color.DarkRed
                                expiryDateCell.Style.ForeColor = Color.White
                                row.DefaultCellStyle.BackColor = Color.IndianRed
                                If remarks = "Expired 0r 0 Quantity" Then
                                    remarksCell.Style.BackColor = Color.DarkRed
                                    remarksCell.Style.ForeColor = Color.White
                                End If
                            ElseIf expiryDate < today Then
                                ' Red for recently expired items
                                expiryDateCell.Style.BackColor = Color.Red
                                expiryDateCell.Style.ForeColor = Color.White
                                row.DefaultCellStyle.BackColor = Color.LightCoral
                                If remarks = "Expired 0r 0 Quantity" Then
                                    remarksCell.Style.BackColor = Color.Red
                                    remarksCell.Style.ForeColor = Color.White
                                End If
                            ElseIf expiryDate <= sevenDaysFromNow Then
                                ' Dark orange for items expiring within 7 days
                                expiryDateCell.Style.BackColor = Color.DarkOrange
                                expiryDateCell.Style.ForeColor = Color.White
                                row.DefaultCellStyle.BackColor = Color.PeachPuff
                                If remarks = "Expired 0r 0 Quantity" Then
                                    remarksCell.Style.BackColor = Color.DarkOrange
                                    remarksCell.Style.ForeColor = Color.White
                                End If
                            ElseIf expiryDate <= fourteenDaysFromNow Then
                                ' Orange for expiration warnings (expiring within 14 days)
                                expiryDateCell.Style.BackColor = Color.Orange
                                expiryDateCell.Style.ForeColor = Color.Black
                                row.DefaultCellStyle.BackColor = Color.BlanchedAlmond
                            Else
                                ' Default colors for normal items
                                expiryDateCell.Style.BackColor = Color.White
                                expiryDateCell.Style.ForeColor = Color.Black
                                row.DefaultCellStyle.BackColor = Color.White
                            End If
                        End If
                    Else
                        ' No expiry date but has quantity
                        expiryDateCell.Style.BackColor = Color.White
                        expiryDateCell.Style.ForeColor = Color.Black
                        row.DefaultCellStyle.BackColor = Color.White
                    End If
                End If
            End If
        Next
    End Sub
    ' Updated color legend
    Public Function GetExpiryColorLegend() As String
        Return "Color Legend:" & vbCrLf &
       "• Light Red = Zero quantity (out of stock)" & vbCrLf &
       "• Dark Red = Expired >7 days" & vbCrLf &
       "• Red = Recently expired" & vbCrLf &
       "• Dark Orange = Expiring within 7 days" & vbCrLf &
       "• Orange = Expiration warning (expires within 14 days)" & vbCrLf &
       "• White = Normal items"
    End Function

    ' Alternative method to format ALL zero quantity items regardless of expiry
    Private Sub FormatZeroQuantityItems()
        For Each row As DataGridViewRow In dgvEquipments.Rows ' Change for each class
            If Not row.IsNewRow Then
                Dim quantityCell = row.Cells("Quantity")

                If quantityCell.Value IsNot Nothing Then
                    Dim quantity As Integer = 0
                    Integer.TryParse(quantityCell.Value.ToString(), quantity)

                    If quantity = 0 Then
                        ' Apply light red formatting to entire row for zero quantity
                        row.DefaultCellStyle.BackColor = Color.MistyRose
                        quantityCell.Style.BackColor = Color.LightCoral
                        quantityCell.Style.ForeColor = Color.DarkRed

                        ' Optional: Also highlight product name for visibility
                        If dgvEquipments.Columns.Contains("ProductName") Then
                            row.Cells("ProductName").Style.BackColor = Color.LightCoral
                            row.Cells("ProductName").Style.ForeColor = Color.DarkRed
                        End If
                    End If
                End If
            End If
        Next
    End Sub
    ' Helper function to parse expiry dates (add to each UserControl class)
    Private Function ParseExpiryDate(expiryDateStr As String) As Date?
        Try
            ' Handle different date formats
            If expiryDateStr.Contains("/") Then
                Dim parts = expiryDateStr.Split("/"c)
                If parts.Length >= 2 Then
                    Dim year As Integer = Integer.Parse(parts(0))
                    Dim month As Integer = Integer.Parse(parts(1))

                    ' If only year/month, assume last day of month
                    If parts.Length = 2 Then
                        Dim lastDay As Integer = DateTime.DaysInMonth(year, month)
                        Return New DateTime(year, month, lastDay)
                    ElseIf parts.Length = 3 Then
                        Dim day As Integer = Integer.Parse(parts(2))
                        Return New DateTime(year, month, day)
                    End If
                End If
            Else
                ' Try standard date parsing
                Dim result As Date
                If Date.TryParse(expiryDateStr, result) Then
                    Return result
                End If
            End If
        Catch ex As Exception
            ' Return Nothing if parsing fails
        End Try
        Return Nothing
    End Function

    ' Updated LoadData methods for each UserControl class
    Public Sub LoadEquipmentsData(Optional searchTerm As String = "")
        Using connection As New MySqlConnection(connString)
            Try
                connection.Open()
                Dim query As String = "SELECT * FROM inventory WHERE Category = 'Equipments/Appliances'"
                If Not String.IsNullOrEmpty(searchTerm) Then
                    query &= " AND ProductName LIKE @SearchTerm"
                End If
                Dim command As New MySqlCommand(query, connection)
                If Not String.IsNullOrEmpty(searchTerm) Then
                    command.Parameters.AddWithValue("@SearchTerm", "%" & searchTerm & "%")
                End If
                Dim adapter As New MySqlDataAdapter(command)
                Dim dataTable As New DataTable()

                adapter.Fill(dataTable)
                dgvEquipments.DataSource = dataTable

                ' Set column widths
                SetColumnWidths()

                ' Apply expiry date formatting
                FormatExpiryDates()

            Catch ex As Exception
                MessageBox.Show("Error loading equipments data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Sub SetColumnWidths()
        If dgvEquipments.Columns.Count > 0 Then
            dgvEquipments.Columns("Year").Width = 50
            dgvEquipments.Columns("Month").Width = 60
            dgvEquipments.Columns("Category").Width = 1
            dgvEquipments.Columns("ProductName").Width = 140
            dgvEquipments.Columns("Quantity").Width = 60
            dgvEquipments.Columns("Unit").Width = 50
            dgvEquipments.Columns("Ok").Width = 50
            dgvEquipments.Columns("NotOk").Width = 50
            dgvEquipments.Columns("Receipt").Width = 80
            dgvEquipments.Columns("Remarks").Width = 100
            dgvEquipments.Columns("Dispense").Width = 60
            dgvEquipments.Columns("ExpiryDate").Width = 100
        End If
    End Sub



End Class


Partial Public Class Medicines
    Private connString As String = "server=localhost;userid=root;password=-gold123456789;database=xavieracademy"
    Public dgvMedicines As New DataGridView()

    Public Sub Medicine_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvMedicines.Dock = DockStyle.Fill
        Controls.Add(dgvMedicines)
        dgvMedicines.RowHeadersVisible = False
        dgvMedicines.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvMedicines.ReadOnly = True
        LoadMedicinesData()
    End Sub

    Private Sub FormatExpiryDates()
        For Each row As DataGridViewRow In dgvMedicines.Rows
            If Not row.IsNewRow Then
                Dim expiryDateCell = row.Cells("ExpiryDate")
                Dim quantityCell = row.Cells("Quantity")
                Dim remarksCell = row.Cells("Remarks")

                If expiryDateCell.Value IsNot Nothing AndAlso quantityCell.Value IsNot Nothing Then
                    Dim expiryDateStr As String = expiryDateCell.Value.ToString()
                    Dim quantity As Integer = 0
                    Dim remarks As String = If(remarksCell.Value IsNot Nothing, remarksCell.Value.ToString(), "")

                    ' Get quantity value
                    Integer.TryParse(quantityCell.Value.ToString(), quantity)

                    ' PRIORITY: Check for zero quantity first (Light Red)
                    If quantity = 0 Then
                        ' Light red for zero quantity items
                        expiryDateCell.Style.BackColor = Color.LightCoral
                        expiryDateCell.Style.ForeColor = Color.DarkRed
                        row.DefaultCellStyle.BackColor = Color.MistyRose
                        ' Highlight the quantity cell too
                        quantityCell.Style.BackColor = Color.LightCoral
                        quantityCell.Style.ForeColor = Color.DarkRed
                        ' Highlight remarks if it contains the automatic text
                        If remarks = "Expired 0r 0 Quantity" Then
                            remarksCell.Style.BackColor = Color.LightCoral
                            remarksCell.Style.ForeColor = Color.DarkRed
                        End If
                        Continue For ' Skip expiry date checks for zero quantity items
                    End If

                    ' Only format expiry dates if there's an expiry date AND quantity > 0
                    If Not String.IsNullOrWhiteSpace(expiryDateStr) Then
                        Dim expiryDateOpt As Date? = ParseExpiryDate(expiryDateStr)

                        If expiryDateOpt.HasValue Then
                            Dim expiryDate As Date = expiryDateOpt.Value
                            Dim today As Date = Date.Today
                            Dim sevenDaysFromNow As Date = today.AddDays(7)
                            Dim fourteenDaysFromNow As Date = today.AddDays(14)

                            ' Apply color coding based on expiry rules (only for items with quantity > 0)
                            If expiryDate < today.AddDays(-7) Then
                                ' Dark red for items expired more than 7 days
                                expiryDateCell.Style.BackColor = Color.DarkRed
                                expiryDateCell.Style.ForeColor = Color.White
                                row.DefaultCellStyle.BackColor = Color.IndianRed
                                If remarks = "Expired 0r 0 Quantity" Then
                                    remarksCell.Style.BackColor = Color.DarkRed
                                    remarksCell.Style.ForeColor = Color.White
                                End If
                            ElseIf expiryDate < today Then
                                ' Red for recently expired items
                                expiryDateCell.Style.BackColor = Color.Red
                                expiryDateCell.Style.ForeColor = Color.White
                                row.DefaultCellStyle.BackColor = Color.LightCoral
                                If remarks = "Expired 0r 0 Quantity" Then
                                    remarksCell.Style.BackColor = Color.Red
                                    remarksCell.Style.ForeColor = Color.White
                                End If
                            ElseIf expiryDate <= sevenDaysFromNow Then
                                ' Dark orange for items expiring within 7 days
                                expiryDateCell.Style.BackColor = Color.DarkOrange
                                expiryDateCell.Style.ForeColor = Color.White
                                row.DefaultCellStyle.BackColor = Color.PeachPuff
                                If remarks = "Expired 0r 0 Quantity" Then
                                    remarksCell.Style.BackColor = Color.DarkOrange
                                    remarksCell.Style.ForeColor = Color.White
                                End If
                            ElseIf expiryDate <= fourteenDaysFromNow Then
                                ' Orange for expiration warnings (expiring within 14 days)
                                expiryDateCell.Style.BackColor = Color.Orange
                                expiryDateCell.Style.ForeColor = Color.Black
                                row.DefaultCellStyle.BackColor = Color.BlanchedAlmond
                            Else
                                ' Default colors for normal items
                                expiryDateCell.Style.BackColor = Color.White
                                expiryDateCell.Style.ForeColor = Color.Black
                                row.DefaultCellStyle.BackColor = Color.White
                            End If
                        End If
                    Else
                        ' No expiry date but has quantity
                        expiryDateCell.Style.BackColor = Color.White
                        expiryDateCell.Style.ForeColor = Color.Black
                        row.DefaultCellStyle.BackColor = Color.White
                    End If
                End If
            End If
        Next
    End Sub

    ' Updated color legend
    Public Function GetExpiryColorLegend() As String
        Return "Color Legend:" & vbCrLf &
       "• Light Red = Zero quantity (out of stock)" & vbCrLf &
       "• Dark Red = Expired >7 days" & vbCrLf &
       "• Red = Recently expired" & vbCrLf &
       "• Dark Orange = Expiring within 7 days" & vbCrLf &
       "• Orange = Expiration warning (expires within 14 days)" & vbCrLf &
       "• White = Normal items"
    End Function

    ' Alternative method to format ALL zero quantity items regardless of expiry
    Private Sub FormatZeroQuantityItems()
        For Each row As DataGridViewRow In dgvMedicines.Rows ' Change for each class
            If Not row.IsNewRow Then
                Dim quantityCell = row.Cells("Quantity")

                If quantityCell.Value IsNot Nothing Then
                    Dim quantity As Integer = 0
                    Integer.TryParse(quantityCell.Value.ToString(), quantity)

                    If quantity = 0 Then
                        ' Apply light red formatting to entire row for zero quantity
                        row.DefaultCellStyle.BackColor = Color.MistyRose
                        quantityCell.Style.BackColor = Color.LightCoral
                        quantityCell.Style.ForeColor = Color.DarkRed

                        ' Optional: Also highlight product name for visibility
                        If dgvMedicines.Columns.Contains("ProductName") Then
                            row.Cells("ProductName").Style.BackColor = Color.LightCoral
                            row.Cells("ProductName").Style.ForeColor = Color.DarkRed
                        End If
                    End If
                End If
            End If
        Next
    End Sub
    Private Function ParseExpiryDate(expiryDateStr As String) As Date?
        Try
            ' Handle different date formats
            If expiryDateStr.Contains("/") Then
                Dim parts = expiryDateStr.Split("/"c)
                If parts.Length >= 2 Then
                    Dim year As Integer = Integer.Parse(parts(0))
                    Dim month As Integer = Integer.Parse(parts(1))

                    ' If only year/month, assume last day of month
                    If parts.Length = 2 Then
                        Dim lastDay As Integer = DateTime.DaysInMonth(year, month)
                        Return New DateTime(year, month, lastDay)
                    ElseIf parts.Length = 3 Then
                        Dim day As Integer = Integer.Parse(parts(2))
                        Return New DateTime(year, month, day)
                    End If
                End If
            Else
                ' Try standard date parsing
                Dim result As Date
                If Date.TryParse(expiryDateStr, result) Then
                    Return result
                End If
            End If
        Catch ex As Exception
            ' Return Nothing if parsing fails
        End Try
        Return Nothing
    End Function
    Public Sub LoadMedicinesData(Optional searchTerm As String = "")
        Using connection As New MySqlConnection(connString)
            Try
                connection.Open()
                Dim query As String = "SELECT * FROM inventory WHERE Category = 'Medications'"
                If Not String.IsNullOrEmpty(searchTerm) Then
                    query &= " AND ProductName LIKE @SearchTerm"
                End If
                Dim command As New MySqlCommand(query, connection)
                If Not String.IsNullOrEmpty(searchTerm) Then
                    command.Parameters.AddWithValue("@SearchTerm", "%" & searchTerm & "%")
                End If
                Dim adapter As New MySqlDataAdapter(command)
                Dim dataTable As New DataTable()

                adapter.Fill(dataTable)
                dgvMedicines.DataSource = dataTable

                ' Set column widths
                SetColumnWidths()

                ' Apply expiry date formatting
                FormatExpiryDates()

            Catch ex As Exception
                MessageBox.Show("Error loading medicines data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub
    Private Sub SetColumnWidths()
        If dgvMedicines.Columns.Count > 0 Then
            dgvMedicines.Columns("Year").Width = 50
            dgvMedicines.Columns("Month").Width = 60
            dgvMedicines.Columns("Category").Width = 1
            dgvMedicines.Columns("ProductName").Width = 140
            dgvMedicines.Columns("Quantity").Width = 60
            dgvMedicines.Columns("Unit").Width = 50
            dgvMedicines.Columns("Ok").Width = 50
            dgvMedicines.Columns("NotOk").Width = 50
            dgvMedicines.Columns("Receipt").Width = 80
            dgvMedicines.Columns("Remarks").Width = 100
            dgvMedicines.Columns("Dispense").Width = 60
            dgvMedicines.Columns("ExpiryDate").Width = 100
        End If
    End Sub


End Class
Partial Public Class Materials
    Private connString As String = "server=localhost;userid=root;password=-gold123456789;database=xavieracademy"
    Public dgvMaterials As New DataGridView()

    Public Sub Materials_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvMaterials.Dock = DockStyle.Fill
        Controls.Add(dgvMaterials)
        dgvMaterials.RowHeadersVisible = False
        dgvMaterials.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvMaterials.ReadOnly = True
        LoadMaterialsData()
    End Sub
    Private Sub FormatExpiryDates()
        For Each row As DataGridViewRow In dgvMaterials.Rows
            If Not row.IsNewRow Then
                Dim expiryDateCell = row.Cells("ExpiryDate")
                Dim quantityCell = row.Cells("Quantity")
                Dim remarksCell = row.Cells("Remarks")

                If expiryDateCell.Value IsNot Nothing AndAlso quantityCell.Value IsNot Nothing Then
                    Dim expiryDateStr As String = expiryDateCell.Value.ToString()
                    Dim quantity As Integer = 0
                    Dim remarks As String = If(remarksCell.Value IsNot Nothing, remarksCell.Value.ToString(), "")

                    ' Get quantity value
                    Integer.TryParse(quantityCell.Value.ToString(), quantity)

                    ' PRIORITY: Check for zero quantity first (Light Red)
                    If quantity = 0 Then
                        ' Light red for zero quantity items
                        expiryDateCell.Style.BackColor = Color.LightCoral
                        expiryDateCell.Style.ForeColor = Color.DarkRed
                        row.DefaultCellStyle.BackColor = Color.MistyRose
                        ' Highlight the quantity cell too
                        quantityCell.Style.BackColor = Color.LightCoral
                        quantityCell.Style.ForeColor = Color.DarkRed
                        ' Highlight remarks if it contains the automatic text
                        If remarks = "Expired 0r 0 Quantity" Then
                            remarksCell.Style.BackColor = Color.LightCoral
                            remarksCell.Style.ForeColor = Color.DarkRed
                        End If
                        Continue For ' Skip expiry date checks for zero quantity items
                    End If

                    ' Only format expiry dates if there's an expiry date AND quantity > 0
                    If Not String.IsNullOrWhiteSpace(expiryDateStr) Then
                        Dim expiryDateOpt As Date? = ParseExpiryDate(expiryDateStr)

                        If expiryDateOpt.HasValue Then
                            Dim expiryDate As Date = expiryDateOpt.Value
                            Dim today As Date = Date.Today
                            Dim sevenDaysFromNow As Date = today.AddDays(7)
                            Dim fourteenDaysFromNow As Date = today.AddDays(14)

                            ' Apply color coding based on expiry rules (only for items with quantity > 0)
                            If expiryDate < today.AddDays(-7) Then
                                ' Dark red for items expired more than 7 days
                                expiryDateCell.Style.BackColor = Color.DarkRed
                                expiryDateCell.Style.ForeColor = Color.White
                                row.DefaultCellStyle.BackColor = Color.IndianRed
                                If remarks = "Expired 0r 0 Quantity" Then
                                    remarksCell.Style.BackColor = Color.DarkRed
                                    remarksCell.Style.ForeColor = Color.White
                                End If
                            ElseIf expiryDate < today Then
                                ' Red for recently expired items
                                expiryDateCell.Style.BackColor = Color.Red
                                expiryDateCell.Style.ForeColor = Color.White
                                row.DefaultCellStyle.BackColor = Color.LightCoral
                                If remarks = "Expired 0r 0 Quantity" Then
                                    remarksCell.Style.BackColor = Color.Red
                                    remarksCell.Style.ForeColor = Color.White
                                End If
                            ElseIf expiryDate <= sevenDaysFromNow Then
                                ' Dark orange for items expiring within 7 days
                                expiryDateCell.Style.BackColor = Color.DarkOrange
                                expiryDateCell.Style.ForeColor = Color.White
                                row.DefaultCellStyle.BackColor = Color.PeachPuff
                                If remarks = "Expired 0r 0 Quantity" Then
                                    remarksCell.Style.BackColor = Color.DarkOrange
                                    remarksCell.Style.ForeColor = Color.White
                                End If
                            ElseIf expiryDate <= fourteenDaysFromNow Then
                                ' Orange for expiration warnings (expiring within 14 days)
                                expiryDateCell.Style.BackColor = Color.Orange
                                expiryDateCell.Style.ForeColor = Color.Black
                                row.DefaultCellStyle.BackColor = Color.BlanchedAlmond
                            Else
                                ' Default colors for normal items
                                expiryDateCell.Style.BackColor = Color.White
                                expiryDateCell.Style.ForeColor = Color.Black
                                row.DefaultCellStyle.BackColor = Color.White
                            End If
                        End If
                    Else
                        ' No expiry date but has quantity
                        expiryDateCell.Style.BackColor = Color.White
                        expiryDateCell.Style.ForeColor = Color.Black
                        row.DefaultCellStyle.BackColor = Color.White
                    End If
                End If
            End If
        Next
    End Sub
    ' Updated color legend
    Public Function GetExpiryColorLegend() As String
        Return "Color Legend:" & vbCrLf &
       "• Light Red = Zero quantity (out of stock)" & vbCrLf &
       "• Dark Red = Expired >7 days" & vbCrLf &
       "• Red = Recently expired" & vbCrLf &
       "• Dark Orange = Expiring within 7 days" & vbCrLf &
       "• Orange = Expiration warning (expires within 14 days)" & vbCrLf &
       "• White = Normal items"
    End Function

    ' Alternative method to format ALL zero quantity items regardless of expiry
    Private Sub FormatZeroQuantityItems()
        For Each row As DataGridViewRow In dgvMaterials.Rows ' Change for each class
            If Not row.IsNewRow Then
                Dim quantityCell = row.Cells("Quantity")

                If quantityCell.Value IsNot Nothing Then
                    Dim quantity As Integer = 0
                    Integer.TryParse(quantityCell.Value.ToString(), quantity)

                    If quantity = 0 Then
                        ' Apply light red formatting to entire row for zero quantity
                        row.DefaultCellStyle.BackColor = Color.MistyRose
                        quantityCell.Style.BackColor = Color.LightCoral
                        quantityCell.Style.ForeColor = Color.DarkRed

                        ' Optional: Also highlight product name for visibility
                        If dgvMaterials.Columns.Contains("ProductName") Then
                            row.Cells("ProductName").Style.BackColor = Color.LightCoral
                            row.Cells("ProductName").Style.ForeColor = Color.DarkRed
                        End If
                    End If
                End If
            End If
        Next
    End Sub
    Private Function ParseExpiryDate(expiryDateStr As String) As Date?
        Try
            ' Handle different date formats
            If expiryDateStr.Contains("/") Then
                Dim parts = expiryDateStr.Split("/"c)
                If parts.Length >= 2 Then
                    Dim year As Integer = Integer.Parse(parts(0))
                    Dim month As Integer = Integer.Parse(parts(1))

                    ' If only year/month, assume last day of month
                    If parts.Length = 2 Then
                        Dim lastDay As Integer = DateTime.DaysInMonth(year, month)
                        Return New DateTime(year, month, lastDay)
                    ElseIf parts.Length = 3 Then
                        Dim day As Integer = Integer.Parse(parts(2))
                        Return New DateTime(year, month, day)
                    End If
                End If
            Else
                ' Try standard date parsing
                Dim result As Date
                If Date.TryParse(expiryDateStr, result) Then
                    Return result
                End If
            End If
        Catch ex As Exception
            ' Return Nothing if parsing fails
        End Try
        Return Nothing
    End Function

    Public Sub LoadMaterialsData(Optional searchTerm As String = "")
        Using connection As New MySqlConnection(connString)
            Try
                connection.Open()
                Dim query As String = "SELECT * FROM inventory WHERE Category = 'Materials'"
                If Not String.IsNullOrEmpty(searchTerm) Then
                    query &= " AND ProductName LIKE @SearchTerm"
                End If
                Dim command As New MySqlCommand(query, connection)
                If Not String.IsNullOrEmpty(searchTerm) Then
                    command.Parameters.AddWithValue("@SearchTerm", "%" & searchTerm & "%")
                End If
                Dim adapter As New MySqlDataAdapter(command)
                Dim dataTable As New DataTable()

                adapter.Fill(dataTable)
                dgvMaterials.DataSource = dataTable

                ' Set column widths
                SetColumnWidths()

                ' Apply expiry date formatting
                FormatExpiryDates()

            Catch ex As Exception
                MessageBox.Show("Error loading materials data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub
    Private Sub SetColumnWidths()
        If dgvMaterials.Columns.Count > 0 Then
            dgvMaterials.Columns("Year").Width = 50
            dgvMaterials.Columns("Month").Width = 60
            dgvMaterials.Columns("Category").Width = 1
            dgvMaterials.Columns("ProductName").Width = 140
            dgvMaterials.Columns("Quantity").Width = 60
            dgvMaterials.Columns("Unit").Width = 50
            dgvMaterials.Columns("Ok").Width = 50
            dgvMaterials.Columns("NotOk").Width = 50
            dgvMaterials.Columns("Receipt").Width = 80
            dgvMaterials.Columns("Remarks").Width = 100
            dgvMaterials.Columns("Dispense").Width = 60
            dgvMaterials.Columns("ExpiryDate").Width = 100
        End If
    End Sub
End Class

Partial Public Class Physical
    Private connString As String = "server=localhost;userid=root;password=-gold123456789;database=xavieracademy"
    Public dgvPhysical As New DataGridView()

    Public Sub Physical_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvPhysical.Dock = DockStyle.Fill
        Controls.Add(dgvPhysical)
        dgvPhysical.RowHeadersVisible = False
        dgvPhysical.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvPhysical.ReadOnly = True
        LoadPhysicalData()
    End Sub
    Private Sub FormatExpiryDates()
        For Each row As DataGridViewRow In dgvPhysical.Rows
            If Not row.IsNewRow Then
                Dim expiryDateCell = row.Cells("ExpiryDate")
                Dim quantityCell = row.Cells("Quantity")
                Dim remarksCell = row.Cells("Remarks")

                If expiryDateCell.Value IsNot Nothing AndAlso quantityCell.Value IsNot Nothing Then
                    Dim expiryDateStr As String = expiryDateCell.Value.ToString()
                    Dim quantity As Integer = 0
                    Dim remarks As String = If(remarksCell.Value IsNot Nothing, remarksCell.Value.ToString(), "")

                    ' Get quantity value
                    Integer.TryParse(quantityCell.Value.ToString(), quantity)

                    ' PRIORITY: Check for zero quantity first (Light Red)
                    If quantity = 0 Then
                        ' Light red for zero quantity items
                        expiryDateCell.Style.BackColor = Color.LightCoral
                        expiryDateCell.Style.ForeColor = Color.DarkRed
                        row.DefaultCellStyle.BackColor = Color.MistyRose
                        ' Highlight the quantity cell too
                        quantityCell.Style.BackColor = Color.LightCoral
                        quantityCell.Style.ForeColor = Color.DarkRed
                        ' Highlight remarks if it contains the automatic text
                        If remarks = "Expired 0r 0 Quantity" Then
                            remarksCell.Style.BackColor = Color.LightCoral
                            remarksCell.Style.ForeColor = Color.DarkRed
                        End If
                        Continue For ' Skip expiry date checks for zero quantity items
                    End If

                    ' Only format expiry dates if there's an expiry date AND quantity > 0
                    If Not String.IsNullOrWhiteSpace(expiryDateStr) Then
                        Dim expiryDateOpt As Date? = ParseExpiryDate(expiryDateStr)

                        If expiryDateOpt.HasValue Then
                            Dim expiryDate As Date = expiryDateOpt.Value
                            Dim today As Date = Date.Today
                            Dim sevenDaysFromNow As Date = today.AddDays(7)
                            Dim fourteenDaysFromNow As Date = today.AddDays(14)

                            ' Apply color coding based on expiry rules (only for items with quantity > 0)
                            If expiryDate < today.AddDays(-7) Then
                                ' Dark red for items expired more than 7 days
                                expiryDateCell.Style.BackColor = Color.DarkRed
                                expiryDateCell.Style.ForeColor = Color.White
                                row.DefaultCellStyle.BackColor = Color.IndianRed
                                If remarks = "Expired 0r 0 Quantity" Then
                                    remarksCell.Style.BackColor = Color.DarkRed
                                    remarksCell.Style.ForeColor = Color.White
                                End If
                            ElseIf expiryDate < today Then
                                ' Red for recently expired items
                                expiryDateCell.Style.BackColor = Color.Red
                                expiryDateCell.Style.ForeColor = Color.White
                                row.DefaultCellStyle.BackColor = Color.LightCoral
                                If remarks = "Expired 0r 0 Quantity" Then
                                    remarksCell.Style.BackColor = Color.Red
                                    remarksCell.Style.ForeColor = Color.White
                                End If
                            ElseIf expiryDate <= sevenDaysFromNow Then
                                ' Dark orange for items expiring within 7 days
                                expiryDateCell.Style.BackColor = Color.DarkOrange
                                expiryDateCell.Style.ForeColor = Color.White
                                row.DefaultCellStyle.BackColor = Color.PeachPuff
                                If remarks = "Expired 0r 0 Quantity" Then
                                    remarksCell.Style.BackColor = Color.DarkOrange
                                    remarksCell.Style.ForeColor = Color.White
                                End If
                            ElseIf expiryDate <= fourteenDaysFromNow Then
                                ' Orange for expiration warnings (expiring within 14 days)
                                expiryDateCell.Style.BackColor = Color.Orange
                                expiryDateCell.Style.ForeColor = Color.Black
                                row.DefaultCellStyle.BackColor = Color.BlanchedAlmond
                            Else
                                ' Default colors for normal items
                                expiryDateCell.Style.BackColor = Color.White
                                expiryDateCell.Style.ForeColor = Color.Black
                                row.DefaultCellStyle.BackColor = Color.White
                            End If
                        End If
                    Else
                        ' No expiry date but has quantity
                        expiryDateCell.Style.BackColor = Color.White
                        expiryDateCell.Style.ForeColor = Color.Black
                        row.DefaultCellStyle.BackColor = Color.White
                    End If
                End If
            End If
        Next
    End Sub
    ' Updated color legend
    Public Function GetExpiryColorLegend() As String
        Return "Color Legend:" & vbCrLf &
       "• Light Red = Zero quantity (out of stock)" & vbCrLf &
       "• Dark Red = Expired >7 days" & vbCrLf &
       "• Red = Recently expired" & vbCrLf &
       "• Dark Orange = Expiring within 7 days" & vbCrLf &
       "• Orange = Expiration warning (expires within 14 days)" & vbCrLf &
       "• White = Normal items"
    End Function

    ' Alternative method to format ALL zero quantity items regardless of expiry
    Private Sub FormatZeroQuantityItems()
        For Each row As DataGridViewRow In dgvPhysical.Rows ' Change for each class
            If Not row.IsNewRow Then
                Dim quantityCell = row.Cells("Quantity")

                If quantityCell.Value IsNot Nothing Then
                    Dim quantity As Integer = 0
                    Integer.TryParse(quantityCell.Value.ToString(), quantity)

                    If quantity = 0 Then
                        ' Apply light red formatting to entire row for zero quantity
                        row.DefaultCellStyle.BackColor = Color.MistyRose
                        quantityCell.Style.BackColor = Color.LightCoral
                        quantityCell.Style.ForeColor = Color.DarkRed

                        ' Optional: Also highlight product name for visibility
                        If dgvPhysical.Columns.Contains("ProductName") Then
                            row.Cells("ProductName").Style.BackColor = Color.LightCoral
                            row.Cells("ProductName").Style.ForeColor = Color.DarkRed
                        End If
                    End If
                End If
            End If
        Next
    End Sub

    Private Function ParseExpiryDate(expiryDateStr As String) As Date?
        Try
            ' Handle different date formats
            If expiryDateStr.Contains("/") Then
                Dim parts = expiryDateStr.Split("/"c)
                If parts.Length >= 2 Then
                    Dim year As Integer = Integer.Parse(parts(0))
                    Dim month As Integer = Integer.Parse(parts(1))

                    ' If only year/month, assume last day of month
                    If parts.Length = 2 Then
                        Dim lastDay As Integer = DateTime.DaysInMonth(year, month)
                        Return New DateTime(year, month, lastDay)
                    ElseIf parts.Length = 3 Then
                        Dim day As Integer = Integer.Parse(parts(2))
                        Return New DateTime(year, month, day)
                    End If
                End If
            Else
                ' Try standard date parsing
                Dim result As Date
                If Date.TryParse(expiryDateStr, result) Then
                    Return result
                End If
            End If
        Catch ex As Exception
            ' Return Nothing if parsing fails
        End Try
        Return Nothing
    End Function
    Public Sub LoadPhysicalData(Optional searchTerm As String = "")
        Using connection As New MySqlConnection(connString)
            Try
                connection.Open()
                Dim query As String = "SELECT * FROM inventory WHERE Category = 'Physical'"
                If Not String.IsNullOrEmpty(searchTerm) Then
                    query &= " AND ProductName LIKE @SearchTerm"
                End If
                Dim command As New MySqlCommand(query, connection)
                If Not String.IsNullOrEmpty(searchTerm) Then
                    command.Parameters.AddWithValue("@SearchTerm", "%" & searchTerm & "%")
                End If
                Dim adapter As New MySqlDataAdapter(command)
                Dim dataTable As New DataTable()

                adapter.Fill(dataTable)
                dgvPhysical.DataSource = dataTable

                ' Set column widths
                SetColumnWidths()

                ' Apply expiry date formatting
                FormatExpiryDates()

            Catch ex As Exception
                MessageBox.Show("Error loading physical data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub
    Private Sub SetColumnWidths()
        If dgvPhysical.Columns.Count > 0 Then
            dgvPhysical.Columns("Year").Width = 50
            dgvPhysical.Columns("Month").Width = 60
            dgvPhysical.Columns("Category").Width = 1
            dgvPhysical.Columns("ProductName").Width = 140
            dgvPhysical.Columns("Quantity").Width = 60
            dgvPhysical.Columns("Unit").Width = 50
            dgvPhysical.Columns("Ok").Width = 50
            dgvPhysical.Columns("NotOk").Width = 50
            dgvPhysical.Columns("Receipt").Width = 80
            dgvPhysical.Columns("Remarks").Width = 100
            dgvPhysical.Columns("Dispense").Width = 60
            dgvPhysical.Columns("ExpiryDate").Width = 100
        End If
    End Sub



    Private Sub GenerateAnalysisReport()
        Dim sb As New StringBuilder()
        Dim today As Date = Date.Today
        Dim sevenDaysFromNow As Date = today.AddDays(7)
        Dim fourteenDaysFromNow As Date = today.AddDays(14)

        Dim totalItems As Integer = 0
        Dim zeroQuantityItems As Integer = 0
        Dim expiredItems As Integer = 0
        Dim expiringWithin7Days As Integer = 0
        Dim expiringWithin14Days As Integer = 0

        Dim categoryCounts As New Dictionary(Of String, Integer)()

        Using conn As New MySqlConnection(connString)
            conn.Open()
            Dim query As String = "SELECT Category, Quantity, ExpiryDate FROM inventory"
            Using cmd As New MySqlCommand(query, conn)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        totalItems += 1

                        Dim category As String = If(IsDBNull(reader("Category")), "Unknown", reader("Category").ToString())
                        Dim quantity As Integer = If(IsDBNull(reader("Quantity")), 0, Convert.ToInt32(reader("Quantity")))
                        Dim expiryDateStr As String = If(IsDBNull(reader("ExpiryDate")), "", reader("ExpiryDate").ToString())

                        ' Count per category
                        If categoryCounts.ContainsKey(category) Then
                            categoryCounts(category) += 1
                        Else
                            categoryCounts(category) = 1
                        End If

                        ' Zero quantity count
                        If quantity = 0 Then
                            zeroQuantityItems += 1
                        End If

                        ' Expiry checks
                        Dim expiryDateOpt As Date? = ParseExpiryDate(expiryDateStr)
                        If expiryDateOpt.HasValue Then
                            Dim expiryDate As Date = expiryDateOpt.Value
                            If expiryDate < today Then
                                expiredItems += 1
                            ElseIf expiryDate <= sevenDaysFromNow Then
                                expiringWithin7Days += 1
                            ElseIf expiryDate <= fourteenDaysFromNow Then
                                expiringWithin14Days += 1
                            End If
                        End If
                    End While
                End Using
            End Using
        End Using

        ' Build report string
        sb.AppendLine("INVENTORY ANALYSIS REPORT")
        sb.AppendLine("Date: " & today.ToString("MMMM dd, yyyy"))
        sb.AppendLine(New String("-"c, 50))
        sb.AppendLine($"Total Inventory Items: {totalItems}")
        sb.AppendLine()

        sb.AppendLine("Items by Category:")
        For Each kvp In categoryCounts
            sb.AppendLine($"  - {kvp.Key}: {kvp.Value}")
        Next
        sb.AppendLine()

        sb.AppendLine($"Zero Quantity Items: {zeroQuantityItems}")
        sb.AppendLine($"Expired Items: {expiredItems}")
        sb.AppendLine($"Items Expiring Within 7 Days: {expiringWithin7Days}")
        sb.AppendLine($"Items Expiring Within 8-14 Days: {expiringWithin14Days}")
        sb.AppendLine(New String("-"c, 50))

    End Sub
End Class



