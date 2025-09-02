Imports System.Drawing.Printing
Imports MySql.Data.MySqlClient

Public Class AnalysisInventory
    Private Sub AnalysisInventory_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ShowAnalysis("Total Products")
        buttonTitle = "Total Products"
        Panel_ButtonTitle.Invalidate()
    End Sub



    'INVENTORY

    Dim connString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
    Private buttonTitle As String = ""
    Private WithEvents printDocument As New PrintDocument()
    Dim lastClickedButton As Button = Nothing

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btn_TotalProduct.Click
        ' Change the color of the clicked button
        ChangeButtonColor(sender)

        buttonTitle = "Total Products"
        ShowAnalysis(buttonTitle)
        RefreshInventoryGraph() ' Refresh the inventory graph
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles btn_MostPurchase.Click
        ' Change the color of the clicked button
        ChangeButtonColor(sender)

        buttonTitle = "Most Purchased"
        ShowAnalysis(buttonTitle)
        RefreshInventoryGraph()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btn_OutOfStock.Click
        ' Change the color of the clicked button
        ChangeButtonColor(sender)

        buttonTitle = "Out of Stock"
        ShowAnalysis(buttonTitle)
        RefreshInventoryGraph()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles btn_MostStock.Click
        ' Change the color of the clicked button
        ChangeButtonColor(sender)

        buttonTitle = "Most Stock"
        ShowAnalysis(buttonTitle)
        RefreshInventoryGraph()
    End Sub

    ' Function to change the color of the button and reset the previous one to white
    Private Sub ChangeButtonColor(clickedButton As Button)
        ' If there's a previously clicked button, reset its color to white
        If lastClickedButton IsNot Nothing Then
            lastClickedButton.BackColor = Color.White
        End If

        ' Change the color of the current button
        clickedButton.BackColor = Color.FromArgb(1, 53, 111)

        ' Store the current button as the last clicked button
        lastClickedButton = clickedButton
    End Sub


    ' Method to refresh the inventory graph
    Private Sub RefreshInventoryGraph()
        PictureBox_InventoryAnalysis.Invalidate() ' Invalidate to force repaint
        Panel_ButtonTitle.Invalidate() ' Invalidate to refresh button title panel if needed
    End Sub

    Private Sub PictureBox_InventoryAnalysis_Paint(sender As Object, e As PaintEventArgs) Handles PictureBox_InventoryAnalysis.Paint
        Dim values As Integer() = FetchInventoryData() ' Get inventory data
        Dim total As Integer = values.Sum() ' Calculate the total for percentage

        ' Define colors for each group
        Dim colors As Color() = {Color.LightBlue, Color.LightGreen, Color.LightCoral, Color.DarkOrange}

        ' Define the start angle for the first slice
        Dim startAngle As Single = 0
        Dim radius As Integer = Math.Min(PictureBox_InventoryAnalysis.Width, PictureBox_InventoryAnalysis.Height) / 3 - 10
        Dim centerX As Integer = PictureBox_InventoryAnalysis.Width / 2
        Dim centerY As Integer = PictureBox_InventoryAnalysis.Height / 1.4

        ' Increase the pie size
        Dim enlargedRadius As Integer = CInt(radius * 1.2) ' Increase radius by 20%

        ' Adjust pie position: move up (-20) and right (+20)
        Dim adjustedCenterX As Integer = centerX + 27
        Dim adjustedCenterY As Integer = centerY - 50

        ' Loop through the values to draw each pie slice
        For i As Integer = 0 To values.Length - 1
            If total > 0 Then ' Avoid division by zero
                Dim sweepAngle As Single = (values(i) / total) * 360 ' Calculate sweep angle based on percentage
                e.Graphics.FillPie(New SolidBrush(colors(i)), adjustedCenterX - enlargedRadius, adjustedCenterY - enlargedRadius, enlargedRadius * 2, enlargedRadius * 2, startAngle, sweepAngle)

                ' Calculate the position for the count text
                Dim midAngle As Single = startAngle + (sweepAngle / 2) ' Midpoint angle for the text
                Dim textX As Single = adjustedCenterX + (enlargedRadius / 2) * Math.Cos(midAngle * Math.PI / 180)
                Dim textY As Single = adjustedCenterY + (enlargedRadius / 2) * Math.Sin(midAngle * Math.PI / 180)

                ' Draw the count text in the center of the slice
                Dim text As String = values(i).ToString()
                Dim textFont As New Font("Arial", 13, FontStyle.Bold) ' Ensure the font is 13pt, bold, and Arial
                Dim textBrush As New SolidBrush(Color.Black) ' Use black color for the text

                ' Measure text size based on the correct font
                Dim textSize As SizeF = e.Graphics.MeasureString(text, textFont)

                ' Draw the text using the correct font
                e.Graphics.DrawString(text, textFont, textBrush, textX - textSize.Width / 2, textY - textSize.Height / 2)

                startAngle += sweepAngle ' Update start angle for the next slice
            End If
        Next




        ' Draw small colored boxes with labels in the top right corner
        Dim boxWidth As Integer = 15
        Dim boxHeight As Integer = 18
        Dim boxSpacing As Integer = 7 ' Space between the boxes
        Dim startX As Integer = PictureBox_InventoryAnalysis.Width - 230 ' Adjust right margin for label space
        Dim startY As Integer = 25 ' Top margin

        ' Define the font for the labels next to the colored boxes
        Dim customFont As New Font("Arial", 12, FontStyle.Bold) ' Slightly larger font for visibility
        Dim labelBrush As New SolidBrush(Color.Black) ' Define the brush for label color

        ' Group names
        Dim groupNames As String() = {"Equipments/Appliances", "Medications", "Materials", "Physical"}

        ' Loop to draw the colored boxes and labels
        For i As Integer = 0 To values.Length - 1
            ' Draw the colored box
            Dim boxX As Integer = startX
            Dim boxY As Integer = startY + (i * (boxHeight + boxSpacing))
            e.Graphics.FillRectangle(New SolidBrush(colors(i)), boxX, boxY, boxWidth, boxHeight)

            ' Draw the label next to the colored box
            Dim labelX As Integer = boxX + boxWidth + boxSpacing ' Position label to the right of the box
            Dim labelY As Integer = boxY ' Align label vertically with the box
            e.Graphics.DrawString($"{groupNames(i)}: {values(i)}", customFont, labelBrush, labelX, labelY) ' Include count in the label
        Next
    End Sub


    Private Function FetchInventoryData() As Integer()
        Dim groupNames As String() = {"Equipments/Appliances", "Medications", "Materials", "Physical"}
        Dim values As Integer() = New Integer(groupNames.Length - 1) {}

        Using connection As New MySqlConnection(connString)
            connection.Open()

            For i As Integer = 0 To groupNames.Length - 1
                Dim query As String = ""

                Select Case buttonTitle
                    Case "Total Products"
                        query = "SELECT COUNT(*) FROM inventory WHERE Category = @Category"
                    Case "Most Purchased"
                        query = "SELECT COUNT(*) AS TotalMostPurchase " &
                                "FROM inventory " &
                                "WHERE Purchase = 'Most Purchase' AND Category = @Category"

                    Case "Out of Stock"
                        query = "SELECT COUNT(*) FROM inventory WHERE Category = @Category AND Quantity = 0"
                    Case "Most Stock"
                        query = "SELECT SUM(Quantity) FROM inventory WHERE Category = @Category"
                    Case Else
                        ' Handle case where buttonTitle doesn't match any expected value
                        Debug.WriteLine($"Invalid button title: {buttonTitle}") ' Log invalid title
                        Return values ' Return default values (0) for all groups
                End Select

                If String.IsNullOrWhiteSpace(query) Then
                    Throw New InvalidOperationException("The SQL query has not been properly initialized.")
                End If

                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@Category", groupNames(i))
                    Dim result = command.ExecuteScalar()

                    ' Check if the result is DBNull and handle it
                    If IsDBNull(result) Then
                        values(i) = 0 ' Set the value to 0 if the result is NULL
                    Else
                        values(i) = Convert.ToInt32(result) ' Convert the result to Integer
                    End If
                End Using
            Next
        End Using

        Return values
    End Function


    Private Sub ShowAnalysis(analysisType As String)
        PictureBox_InventoryAnalysis.Invalidate() ' Redraw the PictureBox
        Panel_InventoryTable.Controls.Clear() ' Clear existing controls

        ' Define headers (Exclude "Category")
        Dim headers As String() = {"Product Name", "Qty", "Unit", "Ok", "Not Ok", "Remarks", "Category"}
        Dim headerHeight As Integer = 20 ' Increased header height for better visibility
        Dim labelHeight As Integer = 20 ' Increased label height for better visibility
        Dim query As String = ""

        ' Create the headers panel
        Dim panelHeaders As New Panel()
        panelHeaders.Size = New Size(Panel_InventoryTable.Width, headerHeight)
        panelHeaders.Location = New Point(0, 0)
        Dim panelData As New Panel()

        panelData.Size = New Size(Panel_InventoryTable.Width + 20, Panel_InventoryTable.Height - headerHeight) ' Extend width to hide scrollbars
        panelData.Location = New Point(0, headerHeight)
        panelData.AutoScroll = True
        panelData.VerticalScroll.Visible = False ' Ensure the scrollbar remains invisible
        panelData.HorizontalScroll.Visible = False

        AddHandler panelData.MouseWheel, Sub(sender As Object, e As MouseEventArgs)
                                             Dim scrollChange As Integer = e.Delta
                                             panelData.VerticalScroll.Value = Math.Max(0, Math.Min(panelData.VerticalScroll.Value - scrollChange, panelData.VerticalScroll.Maximum))
                                             panelData.PerformLayout() ' Update layout after scroll
                                         End Sub

        Select Case analysisType
            Case "Total Products"
                query = "SELECT ProductName, Quantity, Unit, Ok, NotOk, Remarks, Category FROM inventory ORDER BY ProductName ASC"
            Case "Most Purchased"
                query = "SELECT ProductName, SUM(Quantity) AS TotalQuantity, Unit, Ok, NotOk, Remarks, Category " &
                    "FROM inventory " &
                    "WHERE Purchase = 'Most Purchase' " &
                    "GROUP BY ProductName, Unit, Ok, NotOk, Remarks, Category " &
                    "ORDER BY TotalQuantity DESC"
            Case "Most Stock"
                query = "SELECT ProductName, Quantity, Unit, Ok, NotOk, Remarks, Category FROM inventory ORDER BY Quantity DESC"
            Case "Out of Stock"
                query = "SELECT ProductName, Quantity, Unit, Ok, NotOk, Remarks, Category FROM inventory WHERE Quantity = 0"
            Case Else
                MessageBox.Show("Invalid analysis type", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
        End Select

        If String.IsNullOrEmpty(query) Then
            MessageBox.Show("Query is empty or not set properly.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' Fetch data from database
        Using conn As New MySqlConnection(connString)
            Try
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    Dim reader As MySqlDataReader = cmd.ExecuteReader()

                    ' Setup column widths (Exclude "Category")
                    Dim columnWidths As Integer() = {180, 50, 50, 50, 65, 80, 130}

                    ' Create header labels
                    For col As Integer = 0 To headers.Length - 1
                        Dim lblHeader As New Label()
                        lblHeader.Text = headers(col)
                        lblHeader.Font = New Font("Arial", 10, FontStyle.Bold) ' Increased font size for headers
                        lblHeader.Size = New Size(columnWidths(col), headerHeight)
                        lblHeader.TextAlign = ContentAlignment.MiddleCenter
                        lblHeader.BorderStyle = BorderStyle.FixedSingle
                        lblHeader.Location = New Point(columnWidths.Take(col).Sum(), 0)
                        panelHeaders.Controls.Add(lblHeader)
                    Next

                    ' Create a list to hold rows for sorting
                    Dim dataRows As New List(Of List(Of Label))()

                    ' Add data rows to the list
                    While reader.Read()
                        ' Create a list for this row
                        Dim row As New List(Of Label)()
                        For col As Integer = 0 To headers.Length - 1
                            Dim lbl As New Label()
                            lbl.Text = reader(col).ToString()
                            lbl.Font = New Font("Arial", 9) ' Adjusted font size for data
                            lbl.Size = New Size(columnWidths(col), labelHeight)
                            lbl.TextAlign = ContentAlignment.MiddleCenter
                            lbl.BorderStyle = BorderStyle.FixedSingle
                            row.Add(lbl)
                        Next

                        dataRows.Add(row)
                    End While

                    Dim categoryOrder As New List(Of String) From {"Equipments/Appliances", "Medications", "Materials", "Physical"}
                    dataRows.Sort(Function(a, b)
                                      Dim categoryA As String = a(6).Text ' Category column
                                      Dim categoryB As String = b(6).Text
                                      Dim compareCategories As Integer = categoryOrder.IndexOf(categoryA).CompareTo(categoryOrder.IndexOf(categoryB))
                                      If compareCategories = 0 Then
                                          Return a(0).Text.CompareTo(b(0).Text)
                                      End If
                                      Return compareCategories
                                  End Function)

                    Dim categoryColors As New Dictionary(Of String, Color) From {
                                {"Equipments/Appliances", Color.LightBlue}, ' Changed to SkyBlue for better visibility
                                {"Medications", Color.LightGreen},
                                {"Materials", Color.LightCoral},
                                {"Physical", Color.DarkOrange}
                            }


                    Dim totalHeight As Integer = 0
                    For i As Integer = 0 To dataRows.Count - 1
                        Dim category As String = dataRows(i)(6).Text ' Assuming Category is the 7th column (index 6)

                        If categoryColors.ContainsKey(category) Then
                            For Each lbl As Label In dataRows(i)
                                lbl.BackColor = categoryColors(category)
                            Next
                        End If
                        For Each lbl As Label In dataRows(i)
                            lbl.Location = New Point(columnWidths.Take(dataRows(i).IndexOf(lbl)).Sum(), totalHeight)
                            panelData.Controls.Add(lbl)
                        Next
                        totalHeight += labelHeight ' Move to the next row
                    Next
                End Using
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using

        Panel_InventoryTable.Controls.Add(panelHeaders) ' Add headers to the main panel
        Panel_InventoryTable.Controls.Add(panelData) ' Add data rows to the main panel
    End Sub


    Private Sub Panel11_Paint(sender As Object, e As PaintEventArgs) Handles Panel_ButtonTitle.Paint
        Dim graphics As Graphics = e.Graphics
        If Not String.IsNullOrEmpty(buttonTitle) Then
            graphics.DrawString(buttonTitle, New Font("Arial", 10, FontStyle.Bold), Brushes.Black, New PointF(10, 10))
        End If
    End Sub










    ' Handling the PrintDocument's PrintPage event for drawing content
    Private Sub PrintDocument_PrintPage(sender As Object, e As PrintPageEventArgs) Handles printDocument.PrintPage
        ' Define margins and spacing between controls
        Dim margin As Integer = 20
        Dim spacing As Integer = 10
        Dim extraSpacingBelowTable As Integer = 30 ' extra space below the table before the graph

        ' Create Bitmaps to hold the contents of the controls
        Dim panelInventoryTableBitmap As New Bitmap(Panel_InventoryTable.Width, Panel_InventoryTable.Height)
        Dim pictureBoxInventoryAnalysisBitmap As New Bitmap(PictureBox_InventoryAnalysis.Width, PictureBox_InventoryAnalysis.Height)
        Dim panelButtonTitleBitmap As New Bitmap(Panel_ButtonTitle.Width, Panel_ButtonTitle.Height)

        ' Render the controls into Bitmaps
        Panel_InventoryTable.DrawToBitmap(panelInventoryTableBitmap, New Rectangle(0, 0, Panel_InventoryTable.Width, Panel_InventoryTable.Height))
        PictureBox_InventoryAnalysis.DrawToBitmap(pictureBoxInventoryAnalysisBitmap, New Rectangle(0, 0, PictureBox_InventoryAnalysis.Width, PictureBox_InventoryAnalysis.Height))
        Panel_ButtonTitle.DrawToBitmap(panelButtonTitleBitmap, New Rectangle(0, 0, Panel_ButtonTitle.Width, Panel_ButtonTitle.Height))

        ' Calculate total content height
        Dim totalHeight As Integer = panelButtonTitleBitmap.Height + panelInventoryTableBitmap.Height + extraSpacingBelowTable + pictureBoxInventoryAnalysisBitmap.Height + (2 * spacing)

        ' Scale down if total content is taller than the page
        If totalHeight > e.PageBounds.Height Then
            Dim scaleFactor As Single = e.PageBounds.Height / totalHeight
            panelInventoryTableBitmap = New Bitmap(panelInventoryTableBitmap, New Size(CInt(panelInventoryTableBitmap.Width * scaleFactor), CInt(panelInventoryTableBitmap.Height * scaleFactor)))
            pictureBoxInventoryAnalysisBitmap = New Bitmap(pictureBoxInventoryAnalysisBitmap, New Size(CInt(pictureBoxInventoryAnalysisBitmap.Width * scaleFactor), CInt(pictureBoxInventoryAnalysisBitmap.Height * scaleFactor)))
            panelButtonTitleBitmap = New Bitmap(panelButtonTitleBitmap, New Size(CInt(panelButtonTitleBitmap.Width * scaleFactor), CInt(panelButtonTitleBitmap.Height * scaleFactor)))
        End If

        ' Calculate Y positions dynamically
        Dim currentY As Integer = margin

        ' Draw title at the top
        e.Graphics.DrawImage(panelButtonTitleBitmap, margin, currentY)
        currentY += panelButtonTitleBitmap.Height + spacing

        ' Draw the inventory table in the middle
        e.Graphics.DrawImage(panelInventoryTableBitmap, margin, currentY)
        currentY += panelInventoryTableBitmap.Height + extraSpacingBelowTable

        ' Draw the analysis graph a bit lower
        e.Graphics.DrawImage(pictureBoxInventoryAnalysisBitmap, margin, currentY)

        ' Indicate that this is the only page
        e.HasMorePages = False
    End Sub

    ' Calling Print function with PrintPreviewDialog
    Private Sub PrintButton_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        ' Use the PrintPreviewDialog to show a preview before printing
        Dim previewDialog As New PrintPreviewDialog()
        previewDialog.Document = printDocument

        ' Show the preview dialog before printing
        previewDialog.ShowDialog()
    End Sub

    Private Sub PrintPreviewDialog1_Load(sender As Object, e As EventArgs) Handles PrintPreviewDialog1.Load

    End Sub

    Private Sub PictureBox_InventoryAnalysis_Click(sender As Object, e As EventArgs) Handles PictureBox_InventoryAnalysis.Click

    End Sub
End Class
