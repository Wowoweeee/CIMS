Imports MySql.Data.MySqlClient
Imports System.Globalization
Imports System.IO
Imports System.Text.RegularExpressions

Public Class FormInventory
    Private connectionString As String = "Server=localhost;Database=XavierAcademy;userid=root;Password=-gold123456789;"
    Private inventoryID As Integer
    Public Property IsUpdateMode As Boolean = False

    Public Event InventoryUpdated()
    Private manualRemarksEdited As Boolean = False

    Private Sub ResetRemarksManualFlag()
        manualRemarksEdited = False
    End Sub
    ' Method to validate medication entries
    Private Function ValidateMedicationEntry(category As String, expiryDate As String, quantity As Integer) As String
        If category.ToLower() = "medications" Then
            If quantity > 0 AndAlso String.IsNullOrWhiteSpace(expiryDate) Then
                Return "Medications with quantity greater than 0 must have an expiry date."
            End If
        End If
        Return String.Empty ' No validation errors
    End Function

    ' Method to automatically set remarks based on quantity and expiry
    Private Function GetAutoRemarks(quantity As Integer, expiryDate As String, category As String) As String
        ' If zero quantity, return expired/zero quantity
        If quantity = 0 Then
            Return "Expired/0Quantity"
        End If

        ' If quantity > 0, check expiry date
        If Not String.IsNullOrWhiteSpace(expiryDate) Then
            Dim expiryDateOpt As Date? = ParseExpiryDate(expiryDate)
            If expiryDateOpt.HasValue Then
                Dim expiry As Date = expiryDateOpt.Value
                Dim sevenDaysFromNow As Date = Date.Today.AddDays(7)

                ' If expiring within 7 days, it will be auto-zeroed
                If expiry <= sevenDaysFromNow Then
                    Return "Expired/0Quantity"
                End If
            End If
        End If

        ' If quantity > 0 and not expiring soon, mark as available
        Return "Available"
    End Function

    ' Helper function to parse expiry dates
    Private Function ParseExpiryDate(expiryDateStr As String) As Date?
        Try
            ' Handle different date formats
            If expiryDateStr.Contains("/") Then
                Dim parts = expiryDateStr.Split("/"c)
                If parts.Length >= 2 Then
                    ' Try different date format patterns
                    ' Pattern 1: YYYY/MM/DD
                    If parts.Length = 3 AndAlso parts(0).Length = 4 Then
                        Dim year As Integer = Integer.Parse(parts(0))
                        Dim month As Integer = Integer.Parse(parts(1))
                        Dim day As Integer = Integer.Parse(parts(2))
                        Return New DateTime(year, month, day)
                    End If

                    ' Pattern 2: MM/DD/YYYY
                    If parts.Length = 3 AndAlso parts(2).Length = 4 Then
                        Dim month As Integer = Integer.Parse(parts(0))
                        Dim day As Integer = Integer.Parse(parts(1))
                        Dim year As Integer = Integer.Parse(parts(2))
                        Return New DateTime(year, month, day)
                    End If

                    ' Pattern 3: YYYY/MM (legacy format) - assume last day of month
                    If parts.Length = 2 Then
                        Dim year As Integer = Integer.Parse(parts(0))
                        Dim month As Integer = Integer.Parse(parts(1))
                        Dim lastDay As Integer = DateTime.DaysInMonth(year, month)
                        Return New DateTime(year, month, lastDay)
                    End If
                End If
            Else
                ' Try standard date parsing for other formats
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

    ' Event handler for when quantity changes - auto-update remarks
    Private Sub txt_Quantity_TextChanged(sender As Object, e As EventArgs) Handles txt_Quantity.TextChanged
        UpdateRemarksAutomatically()
    End Sub

    ' Event handler for when category changes - auto-update remarks and validate
    Private Sub combo_GroupName_SelectedIndexChanged(sender As Object, e As EventArgs) Handles combo_GroupName.SelectedIndexChanged
        UpdateRemarksAutomatically()
    End Sub

    ' Event handler for when expiry date changes - auto-update remarks
    Private Sub comboExpDate_SelectedIndexChanged(sender As Object, e As EventArgs) Handles comboExpDate.SelectedIndexChanged
        UpdateRemarksAutomatically()
    End Sub

    ' Method to automatically update remarks based on current form values
    Private Sub UpdateRemarksAutomatically()
        Try
            If manualRemarksEdited Then
                ' User manually edited remarks, do not overwrite
                Return
            End If

            ' Get current form values
            Dim category As String = If(combo_GroupName.SelectedItem IsNot Nothing, combo_GroupName.SelectedItem.ToString(), "")
            Dim quantityStr As String = txt_Quantity.Text.Trim()
            Dim expiryDate As String = If(comboExpDate.SelectedItem IsNot Nothing, comboExpDate.SelectedItem.ToString(), "")

            ' Only update if we have a quantity value
            If Not String.IsNullOrWhiteSpace(quantityStr) AndAlso IsNumeric(quantityStr) Then
                Dim quantity As Integer = Integer.Parse(quantityStr)

                ' Get total dispense to calculate final quantity
                Dim totalDispense As Integer = GetTotalDispense(txtDispense.Text)
                Dim finalQuantity As Integer = quantity - totalDispense
                If finalQuantity < 0 Then finalQuantity = 0

                ' Auto-set remarks based on final quantity and expiry
                Dim autoRemarks As String = GetAutoRemarks(finalQuantity, expiryDate, category)

                ' Update remarks textbox programmatically
                isUpdatingRemarks = True
                txt_Remarks.Text = autoRemarks
                isUpdatingRemarks = False
            End If
        Catch ex As Exception
            ' Handle any parsing errors silently
        End Try
    End Sub
    ' Load inventory data into the form for update
    Friend Sub LoadInventory(inventoryID As Integer)
        txtDispense.Text = "" ' Always leave txtDispense empty for new entry
        Me.inventoryID = inventoryID
        IsUpdateMode = True

        Using connection As New MySqlConnection(connectionString)
            Try
                connection.Open()
                Dim query As String = "SELECT * FROM inventory WHERE InventoryID = @InventoryID"
                Dim command As New MySqlCommand(query, connection)
                command.Parameters.AddWithValue("@InventoryID", inventoryID)

                Using reader As MySqlDataReader = command.ExecuteReader()
                    If reader.Read() Then
                        combo_Month.SelectedItem = reader("Month").ToString()
                        combo_Year.SelectedItem = reader("Year").ToString()
                        txt_ProductName.Text = reader("ProductName").ToString()
                        combo_Purchase.SelectedItem = reader("Purchase").ToString()
                        txt_Quantity.Text = reader("Quantity").ToString()
                        combo_GroupName.SelectedItem = reader("Category").ToString()
                        combo_Unit.SelectedItem = reader("Unit").ToString()
                        txtok.Text = reader("Ok").ToString()
                        txtnook.Text = reader("NotOk").ToString()
                        txtReceipt.Text = reader("Receipt").ToString()
                        comboExpDate.SelectedItem = reader("ExpiryDate").ToString()
                        isUpdatingRemarks = True
                        txt_Remarks.Text = reader("Remarks").ToString()
                        isUpdatingRemarks = False
                        ' Store old dispense data AFTER reading
                        lblFetchDispensed.Text = reader("Dispense").ToString()

                        ' Reset manual editing flag when loading existing data
                        ResetRemarksManualFlag()
                    End If
                End Using
            Catch ex As Exception
                MessageBox.Show("Error loading inventory: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub btn_SaveInventory_Click(sender As Object, e As EventArgs) Handles btn_SaveInventory.Click
        ' Validate numeric fields (only if they are not empty)
        Dim receipt As String = txtReceipt.Text.Trim() ' Store receipt as string

        ' Check if Quantity is valid
        Dim originalQty As Integer
        If Not IsNumericInput(txt_Quantity.Text) OrElse Not TryParseInteger(txt_Quantity.Text, originalQty) Then
            MessageBox.Show("Quantity must be a valid number!", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Get the total dispense value
        Dim totalDispense As Integer = GetTotalDispense(txtDispense.Text)
        Dim finalQty As Integer = originalQty - totalDispense

        ' Avoid negative quantity
        If finalQty < 0 Then finalQty = 0

        ' Get form values for validation
        Dim category As String = If(combo_GroupName.SelectedItem IsNot Nothing, combo_GroupName.SelectedItem.ToString(), "")
        Dim expiryDate As String = If(comboExpDate.SelectedItem IsNot Nothing, comboExpDate.SelectedItem.ToString(), "")

        ' Validate medication entries
        Dim validationError As String = ValidateMedicationEntry(category, expiryDate, finalQty)
        If Not String.IsNullOrEmpty(validationError) Then
            MessageBox.Show(validationError, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Automatically set remarks
        ' Before saving/updating, only auto-set remarks if user has NOT manually edited
        If Not manualRemarksEdited Then
            Dim autoRemarks As String = GetAutoRemarks(finalQty, expiryDate, category)
            txt_Remarks.Text = autoRemarks
        End If
        ' Check if Receipt is valid only if it's not empty
        If Not String.IsNullOrEmpty(receipt) AndAlso (Not IsNumericInput(receipt) OrElse receipt.Length > 30) Then
            MessageBox.Show("Receipt Number must be a valid number and up to 30 digits!", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Using connection As New MySqlConnection(connectionString)
            Try
                connection.Open()
                Dim query As String = "INSERT INTO inventory (Month, Year, Category, ProductName, Quantity, Unit, Ok, NotOk, Receipt, Remarks, Dispense, ExpiryDate, Purchase) " &
                    "VALUES (@Month, @Year, @Category, @ProductName, @Quantity, @Unit, @Ok, @NotOk, @Receipt, @Remarks, @Dispense, @ExpiryDate, @Purchase)"
                Dim command As New MySqlCommand(query, connection)
                command.Parameters.AddWithValue("@Month", combo_Month.SelectedItem)
                command.Parameters.AddWithValue("@Year", combo_Year.SelectedItem)
                command.Parameters.AddWithValue("@Category", combo_GroupName.SelectedItem)
                command.Parameters.AddWithValue("@ProductName", txt_ProductName.Text)
                command.Parameters.AddWithValue("@Quantity", finalQty)
                command.Parameters.AddWithValue("@Unit", combo_Unit.SelectedItem)
                command.Parameters.AddWithValue("@Ok", txtok.Text)
                command.Parameters.AddWithValue("@NotOk", txtnook.Text)
                command.Parameters.AddWithValue("@Receipt", If(String.IsNullOrEmpty(receipt), DBNull.Value, receipt))
                command.Parameters.AddWithValue("@Remarks", txt_Remarks.Text)
                command.Parameters.AddWithValue("@Dispense", If(String.IsNullOrEmpty(txtDispense.Text), DBNull.Value, txtDispense.Text))
                command.Parameters.AddWithValue("@ExpiryDate", comboExpDate.SelectedItem)
                command.Parameters.AddWithValue("@Purchase", combo_Purchase.SelectedItem)

                command.ExecuteNonQuery()
                MessageBox.Show("Inventory saved successfully!")
                RaiseEvent InventoryUpdated()
                ResetRemarksManualFlag()
                ' Close the form after save
                Me.Close()

            Catch ex As Exception
                MessageBox.Show("Error saving inventory: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub btn_UpdateInventory_Click(sender As Object, e As EventArgs) Handles btn_UpdateInventory.Click
        ' Validate numeric fields (only if they are not empty)
        Dim receipt As String = txtReceipt.Text.Trim() ' Store receipt as string

        ' Check if Quantity is valid
        Dim originalQty As Integer
        If Not IsNumericInput(txt_Quantity.Text) OrElse Not TryParseInteger(txt_Quantity.Text, originalQty) Then
            MessageBox.Show("Quantity must be a valid number!", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Get the total dispense value
        Dim totalDispense As Integer = GetTotalDispense(txtDispense.Text)

        ' ❗Prevent dispensing 0 only if user typed something in the txtDispense
        If Not String.IsNullOrWhiteSpace(txtDispense.Text.Trim()) AndAlso totalDispense = 0 Then
            MessageBox.Show("Cannot dispense 0 quantity!", "Invalid Dispense", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim finalQty As Integer = originalQty - totalDispense

        ' Avoid negative quantity
        If finalQty < 0 Then finalQty = 0

        ' Get form values for validation
        Dim category As String = If(combo_GroupName.SelectedItem IsNot Nothing, combo_GroupName.SelectedItem.ToString(), "")
        Dim expiryDate As String = If(comboExpDate.SelectedItem IsNot Nothing, comboExpDate.SelectedItem.ToString(), "")

        ' Validate medication entries
        Dim validationError As String = ValidateMedicationEntry(category, expiryDate, finalQty)
        If Not String.IsNullOrEmpty(validationError) Then
            MessageBox.Show(validationError, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If Not manualRemarksEdited Then
            Dim autoRemarks As String = GetAutoRemarks(finalQty, expiryDate, category)
            txt_Remarks.Text = autoRemarks
        End If

        ' Check if Receipt is valid only if it's not empty
        If Not String.IsNullOrEmpty(receipt) AndAlso (Not IsNumericInput(receipt) OrElse receipt.Length > 30) Then
            MessageBox.Show("Receipt Number must be a valid number and up to 30 digits!", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim newDispense As String = txtDispense.Text.Trim()
        Dim oldDispense As String = lblFetchDispensed.Text.Trim()
        Dim updatedDispense As String

        If Not String.IsNullOrEmpty(newDispense) Then
            If String.IsNullOrEmpty(oldDispense) Then
                updatedDispense = newDispense
            Else
                updatedDispense = oldDispense & ", " & newDispense
            End If
        Else
            updatedDispense = oldDispense ' Keep old if nothing new
        End If

        ' Clear txtDispense after appending
        txtDispense.Text = ""

        Using connection As New MySqlConnection(connectionString)
            Try
                connection.Open()
                Dim query As String = "UPDATE inventory SET " &
                    "Month = @Month, Year = @Year, Category = @Category, ProductName = @ProductName, Quantity = @Quantity, Unit = @Unit, " &
                    "Ok = @Ok, NotOk = @NotOk, Remarks = @Remarks, Dispense = @Dispense, ExpiryDate = @ExpiryDate, Receipt = @Receipt," &
                    "Purchase = @Purchase WHERE InventoryID = @InventoryID"

                Dim command As New MySqlCommand(query, connection)
                command.Parameters.AddWithValue("@Month", combo_Month.SelectedItem)
                command.Parameters.AddWithValue("@Year", combo_Year.SelectedItem)
                command.Parameters.AddWithValue("@Category", combo_GroupName.SelectedItem)
                command.Parameters.AddWithValue("@ProductName", txt_ProductName.Text)
                command.Parameters.AddWithValue("@Quantity", finalQty)
                command.Parameters.AddWithValue("@Unit", combo_Unit.SelectedItem)
                command.Parameters.AddWithValue("@Ok", txtok.Text)
                command.Parameters.AddWithValue("@NotOk", txtnook.Text)
                command.Parameters.AddWithValue("@Receipt", If(String.IsNullOrEmpty(receipt), DBNull.Value, receipt))
                command.Parameters.AddWithValue("@Remarks", txt_Remarks.Text)
                command.Parameters.AddWithValue("@Dispense", updatedDispense)
                command.Parameters.AddWithValue("@ExpiryDate", comboExpDate.SelectedItem)
                command.Parameters.AddWithValue("@Purchase", combo_Purchase.SelectedItem)
                command.Parameters.AddWithValue("@InventoryID", inventoryID)

                command.ExecuteNonQuery()
                MessageBox.Show("Inventory updated successfully!")
                RaiseEvent InventoryUpdated()

                ' Close the form after update
                Me.Close()

            Catch ex As Exception
                MessageBox.Show("Error updating inventory: " & ex.Message)
            End Try
        End Using
    End Sub

    ' Rest of your existing methods remain the same...
    Private Function IsNumericInput(input As String) As Boolean
        Return Not String.IsNullOrWhiteSpace(input) AndAlso input.All(AddressOf Char.IsDigit)
    End Function

    Private Function TryParseInteger(input As String, ByRef result As Integer) As Boolean
        Return Integer.TryParse(input, result)
    End Function

    Private Sub txtReceipt_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtReceipt.KeyPress
        ' Allow only numeric input
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtReceipt_TextChanged(sender As Object, e As EventArgs) Handles txtReceipt.TextChanged
        ' Limit the length of the receipt number to 30 digits
        If txtReceipt.Text.Length > 30 Then
            txtReceipt.Text = txtReceipt.Text.Substring(0, 30)
            txtReceipt.SelectionStart = txtReceipt.Text.Length ' Set cursor to the end
        End If
    End Sub

    ' Clear form fields
    Private Sub btn_ClearInventory_Click(sender As Object, e As EventArgs) Handles btn_ClearInventory.Click
        ClearInventory()
    End Sub

    ' Reset the form controls
    Private Sub ClearInventory()
        txt_ProductName.Text = String.Empty
        txt_Quantity.Text = String.Empty
        txtok.Text = String.Empty
        txtnook.Text = String.Empty
        txtDispense.Text = String.Empty
        txt_Remarks.Text = String.Empty
        txtReceipt.Text = String.Empty

        combo_Month.SelectedIndex = -1
        combo_Year.SelectedIndex = -1
        combo_Purchase.SelectedIndex = -1
        combo_Unit.SelectedIndex = -1
        comboExpDate.SelectedIndex = -1
        combo_GroupName.SelectedIndex = -1

        ' Reset manual editing flag when clearing form
        ResetRemarksManualFlag()
    End Sub

    Public Property SelectedCategory As String

    Private originalQuantity As Integer = 0
    Private previousDispenseText As String = ""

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
            ' Update remarks when dispense changes
            UpdateRemarksAutomatically()
            Exit Sub
        End If

        ' Ensure only a single number is entered (no more than one numeric value)
        If input.Contains(",") OrElse input.Split(" "c).Length > 1 Then
            txtDispense.Clear()
            isUpdating = False
            UpdateRemarksAutomatically()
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

        ' Keep the quantity unchanged unless the dispense value has actually changed
        If previousDispenseText <> existingText Then
            ' Update quantity based on dispense values only if it hasn't been updated yet
            Dim totalDispensed As Integer = GetTotalDispense(existingText)
            Dim remainingQuantity As Integer = originalQuantity - totalDispensed

            ' Update the previous dispense text for comparison
            previousDispenseText = existingText

            ' Update remarks when dispense changes
            UpdateRemarksAutomatically()
        End If

        isUpdating = False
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

    Private Sub FormInventory_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        btn_SaveInventory.Enabled = Not IsUpdateMode
        btn_UpdateInventory.Enabled = IsUpdateMode

        If Not IsUpdateMode Then
            combo_Month.SelectedItem = MonthName(DateTime.Now.Month)
            combo_Year.SelectedItem = DateTime.Now.Year.ToString()
            combo_GroupName.SelectedItem = SelectedCategory
            ' Reset manual flag for new entries
            ResetRemarksManualFlag()
        End If
    End Sub
    Private isUpdatingRemarks As Boolean = False
    Private Sub txt_Remarks_TextChanged(sender As Object, e As EventArgs) Handles txt_Remarks.TextChanged
        ' If the change is caused by code (UpdateRemarksAutomatically), ignore
        ' Otherwise, mark manual edit flag true
        If Not isUpdatingRemarks Then
            manualRemarksEdited = True
        End If
    End Sub


End Class