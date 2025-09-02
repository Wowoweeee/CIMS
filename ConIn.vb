Imports System.Drawing.Printing
Imports System.Globalization
Imports System.Text
Imports System.Text.RegularExpressions
Imports MySql.Data.MySqlClient

Public Class ConIn
    ' Define your connection string
    Private connString As String = "server=localhost;userid=root;password=-gold123456789;database=xavieracademy"
    ' Flag to track if save has been done
    Private saved As Boolean = False

    Private _patientID As String
    Public Property ParentFormPatientss As Formpatientss

    Private _isPatientIDSet As Boolean = False ' Flag to track if PatientID has been set
    Public ParentFormPatients As Formpatientss
    Private originalQuantity As Integer = 0
    Private previousDispenseText As String = ""

    Public Property PatientID As String
        Get
            Return _patientID
        End Get
        Set(value As String)
            _patientID = value
            lblStudentPatientID.Text = value
            _isPatientIDSet = True ' Mark as set
        End Set
    End Property
    Private Sub CheckForExpiringItems()
        Dim today As Date = Date.Today
        Dim currentMonth As String = today.ToString("yyyy/MM") ' e.g., 2025/01
        Dim nextMonth As String = today.AddMonths(1).ToString("yyyy/MM") ' e.g., 2025/02

        ' String to collect all expiring items' details
        Dim expiringItems As New StringBuilder()

        ' Include ProductName in the query
        Dim query As String = "SELECT InventoryID, ProductName, ExpiryDate FROM inventory"
        Using connection As New MySqlConnection(connString)
            connection.Open()
            Using command As New MySqlCommand(query, connection)
                Using reader As MySqlDataReader = command.ExecuteReader()
                    While reader.Read()
                        ' Get the ExpiryDate and ProductName as strings
                        Dim expiryDateStr As String = If(IsDBNull(reader("ExpiryDate")), String.Empty, reader("ExpiryDate").ToString())
                        Dim productName As String = If(IsDBNull(reader("ProductName")), "Unknown Item", reader("ProductName").ToString())

                        ' Skip empty or NULL expiry dates
                        If String.IsNullOrWhiteSpace(expiryDateStr) Then
                            Continue While
                        End If

                        ' Check if the expiry date is in the current or next month
                        If expiryDateStr = currentMonth OrElse expiryDateStr = nextMonth Then
                            Dim inventoryID As Integer = Convert.ToInt32(reader("InventoryID"))
                            ' Append the expiring item to the string
                            expiringItems.AppendLine($"Inventory ID {inventoryID} ({productName}) is expiring soon!")
                        End If
                    End While
                End Using
            End Using
        End Using

        ' If there are any expiring items, display them in a MessageBox
        If expiringItems.Length > 0 Then
            MessageBox.Show(expiringItems.ToString(), "Warning: Expiring Items", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Else
            MessageBox.Show("No items are expiring in the next month.", "No Expiring Items", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub CheckIfAllCategoryConsumed()
        ' Queries for each category
        Dim queries As New Dictionary(Of String, String) From {
            {"Medications", "SELECT COUNT(*) FROM inventory WHERE Category = 'Medications' AND Quantity > 0"},
            {"Equipments/Appliances", "SELECT COUNT(*) FROM inventory WHERE Category = 'Equipments/Appliances' AND Quantity > 0"},
            {"Materials", "SELECT COUNT(*) FROM inventory WHERE Category = 'Materials' AND Quantity > 0"},
            {"Physical", "SELECT COUNT(*) FROM inventory WHERE Category = 'Physical' AND Quantity > 0"}
        }

        ' Check each category
        For Each category In queries.Keys
            Dim categoryCount As Integer = 0
            Dim query As String = queries(category)

            Try
                Using conn As New MySqlConnection(connString)
                    Using cmd As New MySqlCommand(query, conn)
                        conn.Open()
                        categoryCount = Convert.ToInt32(cmd.ExecuteScalar())
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Error checking " & category & ": " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End Try

            ' Show prompt if all items in the category are consumed
            If categoryCount = 0 Then
                MessageBox.Show("All items in the " & category & " category have been consumed.", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Additional logic for Medications category
                If category = "Medications" Then
                    ' Show the message to consume all medications
                    MessageBox.Show("You have consumed all the medications.", "Stock Notification", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    ' Ask for stock increase (3% or 5%)
                    Dim stockIncrease As DialogResult = MessageBox.Show("Would you like to increase the stock by 3% or 5%?", "Stock Increase", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                    If stockIncrease = DialogResult.Yes Then
                        ' Add your logic to increase stock by 3% or 5% (e.g., show input box to choose percentage)
                        Dim percentageIncrease As Double = 3 ' Default to 3% for now, can be updated
                        If MessageBox.Show("Increase stock by 5%?", "Stock Increase", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                            percentageIncrease = 5
                        End If

                        ' Placeholder for logic to update stock by the selected percentage
                        MessageBox.Show("Stock will be increased by " & percentageIncrease.ToString() & "%.", "Stock Updated", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        ' You can add the actual code to update the stock quantity here.
                    End If
                End If
            End If
        Next
    End Sub

    Private Function IsItemExpiringSoon(expiryDateStr As String) As Boolean
        Try
            Dim yearMonthParts = expiryDateStr.Split("/"c)
            Dim year As Integer = Integer.Parse(yearMonthParts(0))
            Dim month As Integer = Integer.Parse(yearMonthParts(1))

            ' Calculate the last day of the expiry month
            Dim expiryDate As New DateTime(year, month, DateTime.DaysInMonth(year, month))

            ' Check if the expiry date is within the next 14 days
            Return (expiryDate <= DateTime.Now.AddDays(14)) AndAlso (expiryDate >= DateTime.Now)
        Catch ex As Exception
            ' Handle parsing issues
            MessageBox.Show($"Error parsing date: {expiryDateStr}. Details: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function























    Private Sub ConIn_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If dgvInventory.Columns.Count = 0 Then
            ' Add columns to the DataGridView
            dgvInventory.Columns.Add("InventoryID", "Inventory ID")
            dgvInventory.Columns.Add("ProductName", "Product Name")
            dgvInventory.Columns.Add("Quantity", "Quantity")
            dgvInventory.Columns.Add("Dispense", "Dispensed")
            dgvInventory.Columns.Add("PatientID", "Patient ID") ' Add PatientID column here
        End If

        ' Disable row header (empty column on the left side)
        dgvInventory.RowHeadersVisible = False

        ' Load inventory details
        LoadInventoryDetails()
        CheckForExpiringItems()
    End Sub
    Private Sub LoadInventoryDetails()
        ' Clear existing rows
        dgvInventory.Rows.Clear()

        ' Query from inventory table with join to studentsprofile
        Dim query As String = "SELECT i.InventoryID, i.ProductName, i.Quantity, i.Dispense, s.PatientID " &
                          "FROM inventory i " &
                          "LEFT JOIN studentsprofile s ON i.PatientID = s.PatientID"

        Try
            Using conn As New MySqlConnection(connString)
                Using cmd As New MySqlCommand(query, conn)
                    conn.Open()
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim patientID As String = If(IsDBNull(reader("PatientID")), String.Empty, reader("PatientID").ToString())
                            dgvInventory.Rows.Add(
                            reader("InventoryID"),
                            reader("ProductName"),
                            reader("Quantity"),
                            reader("Dispense"),
                            patientID ' Ensure PatientID is handled properly
                        )
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading inventory details: " & ex.Message & vbCrLf & "Query: " & query, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dgvInventory_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvInventory.CellClick
        ' Ensure a valid row is selected and "saved" flag is false
        If e.RowIndex >= 0 AndAlso Not saved Then
            Dim row As DataGridViewRow = dgvInventory.Rows(e.RowIndex)

            ' Defensive programming: check for nulls or DBNulls before assigning
            If row.Cells("InventoryID").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("InventoryID").Value) Then
                lblInventoryID.Text = row.Cells("InventoryID").Value.ToString()
            End If

            If row.Cells("ProductName").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("ProductName").Value) Then
                lblProductName1.Text = row.Cells("ProductName").Value.ToString()
            End If

            If row.Cells("Quantity").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("Quantity").Value) Then
                lblQuantity.Text = row.Cells("Quantity").Value.ToString()
            End If

            If row.Cells("Dispense").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("Dispense").Value) Then
                lblDispensed.Text = row.Cells("Dispense").Value.ToString()
            End If

            ' Optional: check if PatientID exists before using it
            If dgvInventory.Columns.Contains("PatientID") AndAlso row.Cells("PatientID").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("PatientID").Value) Then
                If Not _isPatientIDSet Then
                    lblStudentPatientID.Text = row.Cells("PatientID").Value.ToString()
                    ' Assuming you meant to set _isPatientIDSet here:
                    _isPatientIDSet = True
                End If
            End If
        End If
    End Sub

    Private Sub dgvInventory_SelectionChanged(sender As Object, e As EventArgs) Handles dgvInventory.SelectionChanged
        ' Ensure we have a selected row and that save has been done
        If dgvInventory.CurrentRow IsNot Nothing AndAlso saved Then
            Dim selectedRow As DataGridViewRow = dgvInventory.CurrentRow
            Dim selectedID As String = selectedRow.Cells("InventoryID").Value.ToString()
            FetchSpecificRow(selectedID) ' Fetch the specific row data

            ' Update lblStudentPatientID based on the selected row
            If dgvInventory.Columns.Contains("PatientID") Then
                Dim patientID As String = selectedRow.Cells("PatientID").Value.ToString()
                If Not _isPatientIDSet Then ' Only set if it hasn't been set before
                    lblStudentPatientID.Text = patientID ' Update PatientID label
                    patientID = patientID ' Set the property
                End If
            End If
        End If
    End Sub
    Private currentLabelIndex As Integer = 1

    Private Sub btn_dispensed_Click(sender As Object, e As EventArgs) Handles btn_dispensed.Click
        Dim confirmation As DialogResult = MessageBox.Show("Are you sure you want to save?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If confirmation = DialogResult.Yes Then
            Dim dispensedAmount As Integer
            Dim dispenseDate As Date
            Dim currentQuantity As Integer = 0
            Dim newQuantity As Integer
            Dim selectedInventoryID As String

            Dim inputText As String = txtDispense.Text.Trim()

            ' Format: 2, (2-May-2025)
            Dim pattern As String = "^\s*(\d+),\s*\((\d+)-([a-zA-Z]+)-(\d{4})\)\s*$"
            Dim match As Match = Regex.Match(inputText, pattern)

            If Not Integer.TryParse(match.Groups(1).Value, dispensedAmount) OrElse dispensedAmount <= 0 Then
                MessageBox.Show("Invalid dispense amount.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Parse the month and year from the date portion
            Dim monthStr As String = match.Groups(3).Value
            Dim yearStr As String = match.Groups(4).Value
            Dim dateString As String = $"1-{monthStr}-{yearStr}"

            If Not Date.TryParseExact(dateString, "d-MMM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, dispenseDate) Then
                MessageBox.Show("Invalid date format.", "Date Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim selectedRow As DataGridViewRow = dgvInventory.CurrentRow
            If selectedRow Is Nothing Then
                MessageBox.Show("Please select a row to update.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            selectedInventoryID = selectedRow.Cells("InventoryID").Value.ToString()
            Dim existingDispenseText As String = ""

            ' Read current quantity and dispense field
            Try
                Using conn As New MySqlConnection(connString)
                    Using cmd As New MySqlCommand("SELECT Quantity, Dispense FROM inventory WHERE InventoryID = @InventoryID", conn)
                        cmd.Parameters.AddWithValue("@InventoryID", selectedInventoryID)
                        conn.Open()
                        Using reader As MySqlDataReader = cmd.ExecuteReader()
                            If reader.Read() Then
                                If Not Integer.TryParse(reader("Quantity").ToString(), currentQuantity) Then
                                    MessageBox.Show("Invalid Quantity format in database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                    Return
                                End If
                                existingDispenseText = reader("Dispense").ToString()
                            Else
                                MessageBox.Show("No data found for the selected inventory item.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                Return
                            End If
                        End Using
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Database read error: " & ex.Message)
                Return
            End Try

            ' Check stock
            If currentQuantity < dispensedAmount Then
                MessageBox.Show("Insufficient stock to dispense this amount.", "Stock Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            newQuantity = currentQuantity - dispensedAmount

            ' Format the new entry
            Dim newEntry As String = $"{dispensedAmount}, ({dispensedAmount}-{dispenseDate:MMM-yyyy})"
            Dim updatedDispenseText As String

            updatedDispenseText = existingDispenseText

            If Not String.IsNullOrWhiteSpace(updatedDispenseText) Then
                updatedDispenseText &= ", "
            End If

            updatedDispenseText &= newEntry


            ' Update the dispense column without recalculating total, as it’s handled by the database
            Try
                Using conn As New MySqlConnection(connString)
                    Using cmd As New MySqlCommand("UPDATE inventory SET Quantity = @Quantity, Dispense = @Dispense WHERE InventoryID = @InventoryID", conn)
                        cmd.Parameters.AddWithValue("@Quantity", newQuantity)
                        cmd.Parameters.AddWithValue("@Dispense", updatedDispenseText)
                        cmd.Parameters.AddWithValue("@InventoryID", selectedInventoryID)
                        conn.Open()

                        If cmd.ExecuteNonQuery() > 0 Then
                            MessageBox.Show("Record updated successfully!")
                            LoadInventoryDetails()
                            UpdateCurrentLabel(dispensedAmount)
                            txtDispense.Text = ""
                            saved = True
                        Else
                            MessageBox.Show("No records were updated.", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        End If
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Error updating record: " & ex.Message)
            End Try
        End If
    End Sub


    Private Sub txtDispense_TextChanged(sender As Object, e As EventArgs) Handles txtDispense.TextChanged
        Static isUpdating As Boolean = False
        If isUpdating Then Exit Sub

        ' Prevent empty input or non-numeric input
        Dim input As String = txtDispense.Text.Trim()

        ' Check if the input is empty or contains any non-numeric characters (not just empty or whitespaces)
        If String.IsNullOrWhiteSpace(input) OrElse Not IsNumeric(input) Then
            ' Optionally clear the TextBox or show a message to inform the user
            txtDispense.Clear()
            isUpdating = False
            Exit Sub
        End If

        ' Ensure only a single number is entered (no more than one numeric value)
        If input.Contains(",") OrElse input.Split(" "c).Length > 1 Then
            txtDispense.Clear()
            isUpdating = False
            Exit Sub
        End If

        isUpdating = True

        ' Get the current month and year in "MMM-yyyy" format
        Dim currentMonth As String = DateTime.Now.ToString("MMM") ' Gets short month name (e.g., May, Jun)
        Dim currentYear As String = DateTime.Now.ToString("yyyy") ' Gets the current year (e.g., 2025)

        ' Format the input as "(number-Month-Year)" (e.g., (10-May-2025))
        Dim formattedInput As String = $"({input}-{currentMonth}-{currentYear})"

        ' Directly append the formatted input without adding duplicates
        Dim existingText As String = txtDispense.Text

        ' Check if the text already contains the formatted input
        If existingText.Contains(formattedInput) Then
            isUpdating = False
            Exit Sub
        End If

        ' Append new dispense entry as is
        If String.IsNullOrWhiteSpace(existingText) Then
            existingText = formattedInput
        Else
            existingText &= ", " & formattedInput
        End If

        ' Update TextBox with formatted dispense value
        txtDispense.Text = existingText

        ' Move the cursor to the left side after updating the text
        txtDispense.SelectionStart = 0
        txtDispense.SelectionLength = 0

        ' Update the quantity based on the dispense

        isUpdating = False
    End Sub

    Private Sub UpdateQuantityAndDispense(dispenseText As String)
        ' Regex to extract dispense entries in the format (number-Month-Year)
        Dim pattern As String = "\((\d+)-([a-zA-Z]+)-(\d{4})\)"
        Dim dispenseTotal As Integer = 0

        ' Calculate total dispense amount
        For Each match As Match In Regex.Matches(dispenseText, pattern)
            If Integer.TryParse(match.Groups(1).Value, Nothing) Then
                dispenseTotal += Integer.Parse(match.Groups(1).Value)
            End If
        Next

        ' Fetch current quantity from the database (or a local cache if available)
        Dim currentQuantity As Integer = GetCurrentQuantityFromDatabase()

        ' Just update the UI for preview, DO NOT update the database here
        lblQuantity.Text = (currentQuantity - dispenseTotal).ToString()
    End Sub


    Private Function GetCurrentQuantityFromDatabase() As Integer
        ' Fetch the current quantity from the database using the current inventory ID
        ' You can adjust the database query to match your requirements.
        Dim currentQuantity As Integer = 0

        ' SQL query to fetch data for the specific InventoryID (assuming you're using InventoryID in your table)
        Dim query As String = "SELECT Quantity FROM inventory WHERE InventoryID = @InventoryID"

        Try
            Using conn As New MySqlConnection(connString)
                Using cmd As New MySqlCommand(query, conn)
                    ' Add parameter for InventoryID to the query
                    cmd.Parameters.AddWithValue("@InventoryID", lblInventoryID.Text)

                    conn.Open()
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            currentQuantity = If(Not IsDBNull(reader("Quantity")), Convert.ToInt32(reader("Quantity")), 0)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error fetching current quantity: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Return currentQuantity
    End Function

    Private Sub UpdateDatabaseDispense(newQuantity As Integer, dispenseText As String)
        ' Update the database with the new quantity and dispense information
        Dim query As String = "UPDATE inventory SET Quantity = @Quantity, Dispense = @Dispense WHERE InventoryID = @InventoryID"

        Try
            Using conn As New MySqlConnection(connString)
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Quantity", newQuantity)
                    cmd.Parameters.AddWithValue("@Dispense", dispenseText)
                    cmd.Parameters.AddWithValue("@InventoryID", lblInventoryID.Text)

                    conn.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error updating database: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function GetTotalDispense(dispenseText As String) As Integer
        Dim total As Integer = 0
        ' Update regex to match the format (e.g., (10-May-2024), (1-January-2025), etc.)
        Dim pattern As String = "\((\d+)-([a-zA-Z]+)-(\d{4})\)" ' Matches patterns like (10-May-2024), (1-January-2025), etc.

        For Each match As Match In Regex.Matches(dispenseText, pattern)
            Dim value As String = match.Groups(1).Value
            If Integer.TryParse(value, Nothing) Then
                total += Integer.Parse(value)
            End If
        Next

        Return total
    End Function

    Private Sub txtDispense_SelectedIndexChanged(sender As Object, e As EventArgs)
        ' Ensure a row is selected in the DataGridView
        Dim selectedRow = dgvInventory.CurrentRow
        If selectedRow IsNot Nothing AndAlso txtDispense.Text IsNot Nothing Then
            ' Get the selected value from the ComboBox
            Dim selectedValue = txtDispense.Text.ToString

            ' Update lblDispensed with the selected value
            lblDispensed.Text = selectedValue
        End If
    End Sub

    ' Update the specific label based on currentLabelIndex
    Private Sub UpdateCurrentLabel(dispensedAmount As Integer)
        Select Case currentLabelIndex
            Case 1
                lblDispensed.Text = "" & dispensedAmount.ToString()
            Case Else
                MessageBox.Show("No more labels available for update.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                currentLabelIndex = 1 ' Reset index after the last label
                Exit Sub
        End Select

        ' Move to the next label
        currentLabelIndex += 1
    End Sub

    Private updateStep As Integer = 1

    Private Sub FetchSpecificRow(inventoryID As String)
        ' SQL query to fetch data for the specific InventoryID
        Dim query As String = "SELECT InventoryID, ProductName, Quantity, Dispense FROM inventory WHERE InventoryID = @InventoryID"

        Try
            ' Open database connection
            Using conn As New MySqlConnection(connString)
                Using cmd As New MySqlCommand(query, conn)
                    ' Add parameter for InventoryID to the query
                    cmd.Parameters.AddWithValue("@InventoryID", inventoryID)

                    conn.Open() ' Open the connection
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        ' Loop through the results
                        While reader.Read()
                            ' Get ProductName for the current row
                            Dim productName As String = If(Not IsDBNull(reader("ProductName")), reader("ProductName").ToString(), "No Product Name")

                            ' Process each label based on the current updateStep
                            Select Case updateStep
                                Case 1
                                    ' Update label for the first step
                                    If String.IsNullOrEmpty(lblInventoryID.Text) Then
                                        lblInventoryID.Text = reader("InventoryID").ToString()
                                        lblProductName1.Text = productName
                                        lblQuantity.Text = If(Not IsDBNull(reader("Quantity")), reader("Quantity").ToString(), "0")
                                        lblDispensed.Text = If(Not IsDBNull(reader("Dispense")), reader("Dispense").ToString(), "0")
                                        lblProductName1.Visible = True
                                        lblDispensed.Visible = True
                                        lblName.Text = productName ' Set lblName text to the product name for step 1
                                        lblName.Visible = True ' Ensure lblName is visible
                                    End If
                                Case 2
                                    ' Update label for the second step
                                    If String.IsNullOrEmpty(lblInventoryID2.Text) Then
                                        lblInventoryID2.Text = reader("InventoryID").ToString()
                                        lblName.Text = productName ' Set lblName text to the product name for step 2
                                        lblName.Visible = True ' Ensure lblName is visible
                                        updateStep = 3 ' Move to the next step
                                    End If
                            End Select ' End of Select Case
                        End While ' End of While Loop
                    End Using
                End Using
            End Using
        Catch ex As Exception
            ' Handle any errors that occur during the fetch process
            MessageBox.Show("Error fetching row: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

















    Private Sub ResetLabels()
        ' Reset all labels
        lblInventoryID.Text = ""
        lblProductName1.Text = ""
        lblQuantity.Text = ""
        lblDispensed.Text = ""
        lblInventoryID2.Text = ""
    End Sub


    Private Sub btnReset_Click(sender As Object, e As EventArgs)
        ResetLabels()
    End Sub
    Private Sub btn_Print_Click(sender As Object, e As EventArgs) Handles btn_Print.Click
        Try
            ' Ensure the panel and its content are updated and visible
            panelDispensed.Refresh

            ' Create a bitmap of the panel's content
            Dim panelBitmap As New Bitmap(panelDispensed.Width, panelDispensed.Height)
            panelDispensed.DrawToBitmap(panelBitmap, New Rectangle(0, 0, panelDispensed.Width, panelDispensed.Height))

            ' Set up PrintDocument and assign the bitmap for printing
            AddHandler PrintDocument1.PrintPage, Sub(s, args)
                                                     ' Scale image if needed to fit the printable area
                                                     Dim scaleX As Single = args.MarginBounds.Width / panelBitmap.Width
                                                     Dim scaleY As Single = args.MarginBounds.Height / panelBitmap.Height
                                                     Dim scale = Math.Min(scaleX, scaleY)
                                                     Dim scaledWidth As Integer = panelBitmap.Width * scale
                                                     Dim scaledHeight As Integer = panelBitmap.Height * scale
                                                     args.Graphics.DrawImage(panelBitmap, args.MarginBounds.X, args.MarginBounds.Y, scaledWidth, scaledHeight)
                                                 End Sub

            ' Show the Print Preview dialog
            Using previewDialog As New PrintPreviewDialog
                previewDialog.Document = PrintDocument1
                previewDialog.ShowDialog
            End Using

        Catch ex As Exception
            MessageBox.Show("Error while printing: " & ex.Message, "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub txtPatientSearch_TextChanged(sender As Object, e As EventArgs) Handles txtPatientSearch.TextChanged
        ' Clear existing rows
        dgvInventory.Rows.Clear()

        ' SQL query to search for a name in the ProductName column
        Dim query As String = "SELECT InventoryID, ProductName, Quantity, Dispense FROM inventory WHERE ProductName LIKE @ProductName"

        Try
            Using conn As New MySqlConnection(connString)
                Using cmd As New MySqlCommand(query, conn)
                    ' Add parameter for search with wildcard
                    cmd.Parameters.AddWithValue("@ProductName", "%" & txtPatientSearch.Text.Trim() & "%")

                    conn.Open()
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        ' Populate the DataGridView with the search results
                        While reader.Read()
                            dgvInventory.Rows.Add(reader("InventoryID"), reader("ProductName"), reader("Quantity"), reader("Dispense"))
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error during search: " & ex.Message, "Search Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub





    Private Sub ShowDispenseHistory(inventoryID As String)
        Dim history As New StringBuilder()
        Dim query As String = "SELECT ProductName, Quantity, Dispense, PatientID FROM inventory WHERE InventoryID = @InventoryID"

        Try
            Using conn As New MySqlConnection(connString)
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@InventoryID", inventoryID)
                    conn.Open()
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Dim productName As String = reader("ProductName").ToString()
                            Dim quantity As String = reader("Quantity").ToString()
                            Dim dispenseText As String = reader("Dispense").ToString()
                            Dim patientID As String = If(IsDBNull(reader("PatientID")), "N/A", reader("PatientID").ToString())

                            history.AppendLine("📦 Dispense History")
                            history.AppendLine("────────────────────────────────────")
                            history.AppendLine("🆔 Inventory ID : " & inventoryID)
                            history.AppendLine("📌 Product Name : " & productName)
                            history.AppendLine("📦 Remaining Qty: " & quantity)
                            history.AppendLine("👤 Patient ID   : " & patientID)
                            history.AppendLine("────────────────────────────────────")
                            history.AppendLine("📝 Dispense Record(s):")

                            ' Check if there are multiple dispense records
                            If Not String.IsNullOrWhiteSpace(dispenseText) Then
                                Dim dispenseRecords() As String = dispenseText.Split(New String() {Environment.NewLine}, StringSplitOptions.None)

                                For Each record As String In dispenseRecords
                                    If Not String.IsNullOrWhiteSpace(record) Then
                                        history.AppendLine("➡️ " & record)
                                    End If
                                Next
                            Else
                                history.AppendLine("No dispense history found.")
                            End If
                        Else
                            history.AppendLine("Inventory record not found.")
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error fetching dispense history: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End Try

        ' Display the history in a styled message box
        MessageBox.Show(history.ToString(), "Dispense History", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub


    Private Sub HistoryListDispensed_Click(sender As Object, e As EventArgs) Handles HistoryListDispensed.Click
        Dim selectedRow As DataGridViewRow = dgvInventory.CurrentRow
        If selectedRow IsNot Nothing Then
            Dim selectedInventoryID As String = selectedRow.Cells("InventoryID").Value.ToString()
            ShowDispenseHistory(selectedInventoryID)
        Else
            MessageBox.Show("Please select an item to view its dispense history.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub lblDate_Click(sender As Object, e As EventArgs) Handles lblDate.Click
    End Sub

    Private Sub panelDispensed_Paint(sender As Object, e As PaintEventArgs) Handles panelDispensed.Paint

    End Sub
End Class
