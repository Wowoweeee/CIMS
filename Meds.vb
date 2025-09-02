Imports MySql.Data.MySqlClient
Imports System.IO
Imports System.Drawing.Imaging
Imports System.Drawing.Printing

Public Class Meds
    Private connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"

    Private Sub Meds_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadYearsToComboBox()
        LoadInventoryData()
        AdjustDataGridViewColumns()
    End Sub


    ' Load inventory data into the DataGridView
    Private Sub LoadInventoryData()
        Using connection As New MySqlConnection(connectionString)
            Try
                connection.Open()
                ' Query to fetch the data from the inventory table
                Dim query As String = "SELECT InventoryID, Category, ProductName, Quantity, Unit, Ok, NotOk, Receipt, Remarks, Dispense, ExpiryDate FROM inventory"
                Using command As New MySqlCommand(query, connection)
                    Dim adapter As New MySqlDataAdapter(command)
                    Dim table As New DataTable()
                    adapter.Fill(table)
                    ' Convert the Dispense column to show the sum of numbers only
                    For Each row As DataRow In table.Rows
                        If Not IsDBNull(row("Dispense")) Then
                            Dim dispenseText As String = row("Dispense").ToString()
                            Dim total As Integer = 0

                            ' Split by comma
                            Dim parts As String() = dispenseText.Split(","c)

                            ' Try to parse every odd-indexed part as number
                            For Each part As String In parts
                                Dim trimmed = part.Trim()
                                Dim value As Integer
                                If Integer.TryParse(trimmed, value) Then
                                    total += value
                                End If
                            Next

                            ' Replace the text with the total
                            row("Dispense") = total
                        End If
                    Next

                    ' Sort the table by ProductName (you can adjust the column)
                    table.DefaultView.Sort = "ProductName ASC"

                    ' Assign the sorted and filtered data to the DataGridView
                    DataGridView1.DataSource = table
                End Using
            Catch ex As Exception
                MessageBox.Show("Error loading data: " & ex.Message)
            End Try
        End Using
    End Sub


    ' Adjust DataGridView column properties
    Private Sub AdjustDataGridViewColumns()
        ' Ensure there are columns to adjust
        If DataGridView1.Columns.Count > 0 Then
            With DataGridView1
                ' Set general properties
                .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
                .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
                .AllowUserToResizeColumns = True

                ' Adjust specific columns
                .Columns("InventoryID").Width = 70 ' Adjustment 1
                .Columns("InventoryID").HeaderText = "ID"
                .Columns("ProductName").Width = 200 ' Adjustment 2
                .Columns("ProductName").HeaderText = "Product Name"
                .Columns("Quantity").Width = 80 ' Adjustment 3
                .Columns("Quantity").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Columns("Dispense").Width = 80 ' Adjustment 8
                .Columns("Dispense").HeaderText = "Dispensed"
                .Columns("Unit").Width = 80 ' Adjustment 4
                .Columns("Unit").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Columns("Ok").Width = 60 ' Adjustment 5
                .Columns("Ok").HeaderText = "OK"
                .Columns("Ok").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Columns("NotOk").Width = 70 ' Adjustment 6
                .Columns("NotOk").HeaderText = "Not OK"
                .Columns("Receipt").Width = 70 ' Adjustment 6
                .Columns("Receipt").HeaderText = "Receipt"
                .Columns("Remarks").Width = 100 ' Adjustment 7
                .Columns("Remarks").HeaderText = "Remarks"
                .Columns("ExpiryDate").Width = 120 ' Adjustment 9
                .Columns("ExpiryDate").HeaderText = "Expiry Date"
            End With
        End If
    End Sub

    ' Handle double-click event on DataGridView rows
    Private Sub DataGridView1_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick

    End Sub


    Private Sub ComboYear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboYear.SelectedIndexChanged
        ' Check if a valid year is selected
        If ComboYear.SelectedItem IsNot Nothing Then
            Dim selectedYear As String = ComboYear.SelectedItem.ToString()

            ' Filter the data based on the selected year
            Using connection As New MySqlConnection(connectionString)
                Try
                    connection.Open()

                    ' Query to fetch data for the selected year
                    Dim query As String = "SELECT InventoryID, Category, ProductName, Quantity, Unit, Ok, NotOk, Remarks, Dispense, ExpiryDate, Receipt FROM inventory WHERE Year = @Year"
                    Using command As New MySqlCommand(query, connection)
                        command.Parameters.AddWithValue("@Year", selectedYear)

                        Dim adapter As New MySqlDataAdapter(command)
                        Dim table As New DataTable()
                        adapter.Fill(table)
                        ' Convert the Dispense column to show the sum of numbers only
                        For Each row As DataRow In table.Rows
                            If Not IsDBNull(row("Dispense")) Then
                                Dim dispenseText As String = row("Dispense").ToString()
                                Dim total As Integer = 0

                                ' Split by comma
                                Dim parts As String() = dispenseText.Split(","c)

                                ' Try to parse every odd-indexed part as number
                                For Each part As String In parts
                                    Dim trimmed = part.Trim()
                                    Dim value As Integer
                                    If Integer.TryParse(trimmed, value) Then
                                        total += value
                                    End If
                                Next

                                ' Replace the text with the total
                                row("Dispense") = total
                            End If
                        Next

                        ' Bind the filtered data to the DataGridView
                        DataGridView1.DataSource = table
                    End Using
                Catch ex As Exception
                    MessageBox.Show("Error loading data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End If
    End Sub
    Private Sub LoadYearsToComboBox()
        Using connection As New MySqlConnection(connectionString)
            Try
                connection.Open()
                Dim query As String = "SELECT DISTINCT Year FROM inventory ORDER BY Year"
                Using command As New MySqlCommand(query, connection)
                    Using reader As MySqlDataReader = command.ExecuteReader()
                        While reader.Read()
                            ComboYear.Items.Add(reader("Year").ToString())
                        End While
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Error loading years: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub




    Private currentRow As Integer = 0
    Private currentCategory As String = ""
    Private Sub PrintDocument1_PrintPage(sender As Object, e As PrintPageEventArgs) Handles PrintDocument1.PrintPage
        Dim g As Graphics = e.Graphics
        g.PageUnit = GraphicsUnit.Point

        Dim yPos As Single = e.PageSettings.HardMarginY
        Dim leftMargin As Single = e.PageSettings.HardMarginX
        Dim pageWidth As Single = e.PageBounds.Width
        Dim pageHeight As Single = e.PageBounds.Height
        Dim lineHeight As Single = g.MeasureString("Sample", New Font("Arial", 10)).Height

        Dim printableWidth As Single = pageWidth - leftMargin * 2

        ' Exclude the "Category" column from total width calculation
        Dim visibleColumns = DataGridView1.Columns.Cast(Of DataGridViewColumn)().
                         Where(Function(c) c.Visible AndAlso c.Name <> "Category").ToList()

        Dim scaleFactor As Single = (printableWidth / visibleColumns.Sum(Function(c) c.Width)) * 0.75

        ' Title
        g.DrawString("Inventory Report", New Font("Arial", 14, FontStyle.Bold), Brushes.Black, leftMargin, yPos)
        yPos += lineHeight * 2

        ' Fixed category order
        Dim categories As String() = {"Equipments/Appliances", "Materials", "Medications", "Physical"}

        For Each category In categories
            ' Get rows in this category
            Dim rowsInCategory = DataGridView1.Rows.Cast(Of DataGridViewRow)().
            Where(Function(r) Not r.IsNewRow AndAlso r.Cells("Category").Value IsNot Nothing AndAlso r.Cells("Category").Value.ToString() = category).
            ToList()

            If rowsInCategory.Count > 0 Then
                ' Draw category heading
                g.DrawString(category, New Font("Arial", 11, FontStyle.Bold), Brushes.Black, leftMargin, yPos)
                yPos += lineHeight

                ' Draw table headers (excluding "Category")
                Dim xPos As Single = leftMargin
                For Each column As DataGridViewColumn In visibleColumns
                    Dim scaledWidth As Single = column.Width * scaleFactor
                    g.DrawRectangle(Pens.Black, xPos, yPos, scaledWidth, lineHeight)
                    g.DrawString(column.HeaderText, New Font("Arial", 9, FontStyle.Bold), Brushes.Black, New RectangleF(xPos, yPos, scaledWidth, lineHeight))
                    xPos += scaledWidth
                Next
                yPos += lineHeight

                ' Draw rows
                For Each row As DataGridViewRow In rowsInCategory
                    Dim xPosRow As Single = leftMargin
                    For Each column As DataGridViewColumn In visibleColumns
                        Dim cell As DataGridViewCell = row.Cells(column.Index)
                        Dim scaledWidth As Single = column.Width * scaleFactor
                        Dim cellText As String = If(cell.Value IsNot Nothing, cell.Value.ToString(), "")
                        g.DrawRectangle(Pens.Black, xPosRow, yPos, scaledWidth, lineHeight)
                        g.DrawString(cellText, New Font("Arial", 9), Brushes.Black, New RectangleF(xPosRow, yPos, scaledWidth, lineHeight))
                        xPosRow += scaledWidth
                    Next
                    yPos += lineHeight

                    ' Page break check
                    If yPos + lineHeight > pageHeight - 50 Then
                        e.HasMorePages = True
                        Return
                    End If
                Next
                ' No spacing after category — removed yPos += lineHeight
            End If
        Next

        e.HasMorePages = False
    End Sub




    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        ' Hide the print button before printing
        btnPrint.Visible = False

        ' Clear selection to remove row highlighting
        DataGridView1.ClearSelection()

        ' Set the PrintPreviewDialog to show the document
        PrintPreviewDialog1.Document = PrintDocument1

        ' Show the preview automatically
        If PrintPreviewDialog1.ShowDialog() = DialogResult.OK Then
            ' If the user confirms the preview, proceed to print
            PrintDocument1.PrinterSettings = PrintDialog1.PrinterSettings
            currentRow = 0 ' Reset the current row before printing
            PrintDocument1.Print()
        End If

        ' Show the print button again after printing
        btnPrint.Visible = True
    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub
End Class
