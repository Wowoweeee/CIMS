Imports MySql.Data.MySqlClient
Imports System.Drawing
Imports System.Drawing.Printing
Imports System.Text.RegularExpressions

Public Class AnalysisMeds
    Private drawnHeight As Integer = 0 ' For setting AutoScrollMinSize after paint
    Private updatedQuantities As New Dictionary(Of Integer, Integer)()

    Private Sub AnalysisMeds_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        panelInformation.AutoScroll = True
        combo_MedsYear.Items.Clear()
        For year As Integer = 2025 To 2035
            combo_MedsYear.Items.Add(year.ToString())
        Next
        combo_MedsYear.SelectedItem = DateTime.Now.Year.ToString()

        PictureBoxMeds.Invalidate()
        panelInformation.Invalidate()
    End Sub

    ' Call this method when you want to update the database with the changes
    Private Sub UpdateInventoryQuantities()
        Dim connectionString As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Using connection As New MySqlConnection(connectionString)
            Try
                connection.Open()

                ' Update the inventory quantities based on the changes stored in updatedQuantities
                For Each kvp In updatedQuantities
                    Dim inventoryID As Integer = kvp.Key
                    Dim newQuantity As Integer = kvp.Value

                    Dim updateQuery As String = "UPDATE inventory SET Quantity = @Quantity WHERE InventoryID = @InventoryID"
                    Dim updateCmd As New MySqlCommand(updateQuery, connection)
                    updateCmd.Parameters.AddWithValue("@Quantity", newQuantity)
                    updateCmd.Parameters.AddWithValue("@InventoryID", inventoryID)

                    updateCmd.ExecuteNonQuery()
                Next

                ' Clear the updated quantities after applying the changes
                updatedQuantities.Clear()

            Catch ex As Exception
                MessageBox.Show("Error updating inventory: " & ex.Message)
            End Try
        End Using
    End Sub
    Private Sub VScrollBar1_Scroll(sender As Object, e As ScrollEventArgs)
        panelInformation.AutoScroll = False ' Ensure manual scrolling
        panelInformation.AutoScrollPosition = New Point(0, VScrollBar1.Value)
    End Sub


    Private Sub combo_MedsYear_SelectedIndexChanged(sender As Object, e As EventArgs)
        ' Refresh both panel and chart
        PictureBoxMeds.Invalidate()
        panelInformation.Invalidate()
    End Sub
    Private Sub combo_MedsYear_SelectedIndexChanged_1(sender As Object, e As EventArgs) Handles combo_MedsYear.SelectedIndexChanged
        PictureBoxMeds.Invalidate()
        panelInformation.Invalidate()
    End Sub


    Private Sub PictureBoxMeds_Paint(sender As Object, e As PaintEventArgs) Handles PictureBoxMeds.Paint
        Dim year As Integer
        If Not Integer.TryParse(combo_MedsYear.Text, year) Then
            year = Date.Now.Year
        End If
        DrawMedicationChart(e.Graphics, year)
    End Sub

    Private Sub DrawMedicationChart(g As Graphics, selectedYear As Integer)
        Dim connectionString = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim connection As New MySqlConnection(connectionString)

        Dim monthlyCounts As New Dictionary(Of String, Integer) From {
        {"JAN", 0}, {"FEB", 0}, {"MAR", 0}, {"APR", 0},
        {"MAY", 0}, {"JUN", 0}, {"JUL", 0}, {"AUG", 0},
        {"SEP", 0}, {"OCT", 0}, {"NOV", 0}, {"DEC", 0}
    }

        Dim query = "SELECT Dispense FROM inventory"
        Dim cmd As New MySqlCommand(query, connection)

        Try
            connection.Open()
            Dim reader = cmd.ExecuteReader()
            While reader.Read()
                Dim dispenseData = reader("Dispense").ToString()
                Dim dispenseEntries = dispenseData.Split(New Char() {","c}, StringSplitOptions.RemoveEmptyEntries)

                For Each entry In dispenseEntries
                    Dim regex As New Regex("\((\d+)-([a-zA-Z]+)-(\d{4})\)")
                    Dim match = regex.Match(entry.Trim())
                    If match.Success Then
                        Dim monthText = match.Groups(2).Value.Trim()
                        Dim year = match.Groups(3).Value.Trim()
                        If year <> selectedYear.ToString() Then Continue For ' ✅ Filter by selected year
                        Dim dateString = $"{monthText} 1, {year}"
                        Dim parsedDate As Date
                        If Date.TryParse(dateString, parsedDate) Then
                            Dim monthAbbreviation = parsedDate.ToString("MMM").ToUpper()
                            If monthlyCounts.ContainsKey(monthAbbreviation) Then
                                Dim numberPart As Integer
                                If Integer.TryParse(match.Groups(1).Value, numberPart) Then
                                    monthlyCounts(monthAbbreviation) += numberPart
                                End If
                            End If
                        End If
                    End If
                Next
            End While
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            connection.Close()
        End Try

        ' Draw chart
        Dim barWidth = 25
        Dim spacing = 15
        Dim maxHeight = PictureBoxMeds.ClientSize.Height - 50
        Dim maxWidth = PictureBoxMeds.ClientSize.Width

        Dim maxValue = monthlyCounts.Values.Max()
        If maxValue = 0 Then maxValue = 1

        Dim totalBarSpace = (barWidth + spacing) * monthlyCounts.Count
        Dim startX = (maxWidth - totalBarSpace) \ 2
        Dim marginLeft = 40

        ' Draw Y-axis percentage lines
        For pct = 0 To 100 Step 10
            Dim y = maxHeight - CInt(pct / 100 * maxHeight)
            Dim labelY = If(pct = 100, y + 2, y - 8)
            g.DrawLine(New Pen(Color.LightGray), marginLeft, y, maxWidth, y)
            g.DrawString($"{pct}%", New Font("Arial", 8, FontStyle.Bold), Brushes.Black, 5, labelY)
        Next

        ' Draw bars
        For i = 0 To 11
            Dim month = monthlyCounts.Keys(i)
            Dim count = monthlyCounts(month)
            Dim barHeight As Integer = count / 100.0 * maxHeight
            If barHeight < 1 And count > 0 Then barHeight = 1

            Dim x = startX + i * (barWidth + spacing)
            Dim y = maxHeight - barHeight

            g.FillRectangle(Brushes.LightGreen, x, y, barWidth, barHeight)

            If count > 0 Then
                Dim text = count.ToString()
                Dim size = g.MeasureString(text, New Font("Arial", 8, FontStyle.Bold))
                Dim labelX = x + (barWidth - CInt(size.Width)) \ 2
                Dim labelY = y - CInt(size.Height) - 2
                If labelY < 0 Then labelY = 0
                g.DrawString(text, New Font("Arial", 8, FontStyle.Bold), Brushes.Black, labelX, labelY)
            End If

            g.DrawString(month, New Font("Arial", 9, FontStyle.Bold), Brushes.Black, x, maxHeight + 5)
        Next
    End Sub


    'INFORMTAITION


    Private Sub panelInformation_Paint_1(sender As Object, e As PaintEventArgs) Handles panelInformation.Paint
        e.Graphics.TranslateTransform(panelInformation.AutoScrollPosition.X, panelInformation.AutoScrollPosition.Y)

        Dim b = 10 ' Starting Y for content

        Dim selectedYear = combo_MedsYear.Text
        If String.IsNullOrWhiteSpace(selectedYear) Then
            selectedYear = Date.Now.Year.ToString
        End If

        Dim connectionString = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query = "SELECT ProductName, Dispense, Category FROM inventory"

        Dim monthMap As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase) From {
        {"JANUARY", "JAN"}, {"FEBRUARY", "FEB"}, {"MARCH", "MAR"}, {"APRIL", "APR"},
        {"MAY", "MAY"}, {"JUNE", "JUN"}, {"JULY", "JUL"}, {"AUGUST", "AUG"},
        {"SEPTEMBER", "SEP"}, {"SEPT", "SEP"}, {"OCTOBER", "OCT"},
        {"NOVEMBER", "NOV"}, {"DECEMBER", "DEC"}
    }

        Dim currentMonth = Date.Now.ToString("MMM").ToUpper
        Dim currentYear = Date.Now.Year
        Dim lastYear = currentYear - 1
        Dim twoYearsAgo = currentYear - 2

        Dim refDate = Date.Now.AddMonths(-1)
        Dim pastMonthText = refDate.ToString("MMM").ToUpper
        Dim pastMonthYear = refDate.Year

        Dim itemListCurrentMonth As New List(Of String)
        Dim itemListPastMonth As New Dictionary(Of String, Integer)
        Dim categoryCounter As New Dictionary(Of String, Integer)
        Dim itemCounterThisYear As New Dictionary(Of String, Integer)

        Dim totalDispensedThisYear = 0
        Dim totalDispensedLastYear = 0
        Dim totalDispensedTwoYearsAgo = 0
        Dim dataFound = False

        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Using cmd As New MySqlCommand(query, connection)
                    Using reader = cmd.ExecuteReader
                        While reader.Read
                            Dim productName = reader("ProductName").ToString
                            Dim dispenseData = reader("Dispense").ToString
                            Dim category = reader("Category").ToString

                            If Not String.IsNullOrWhiteSpace(dispenseData) Then
                                Dim dispenseEntries = dispenseData.Split(","c)
                                For Each entry In dispenseEntries
                                    Dim match = Regex.Match(entry.Trim, "\((\d+)-([a-zA-Z]+)-(\d{4})\)")
                                    If match.Success Then
                                        Dim qty = Integer.Parse(match.Groups(1).Value)
                                        Dim monthText = match.Groups(2).Value.Trim.ToUpper
                                        Dim yearValue = Integer.Parse(match.Groups(3).Value.Trim)

                                        If monthMap.ContainsKey(monthText) Then
                                            monthText = monthMap(monthText)
                                        End If

                                        If yearValue = Integer.Parse(selectedYear) Then
                                            dataFound = True
                                            totalDispensedThisYear += qty

                                            If itemCounterThisYear.ContainsKey(productName) Then
                                                itemCounterThisYear(productName) += qty
                                            Else
                                                itemCounterThisYear(productName) = qty
                                            End If
                                        End If

                                        If yearValue = lastYear Then
                                            totalDispensedLastYear += qty
                                        End If
                                        If yearValue = twoYearsAgo Then
                                            totalDispensedTwoYearsAgo += qty
                                        End If

                                        If monthText = currentMonth AndAlso yearValue = currentYear Then
                                            itemListCurrentMonth.Add($"• {productName} ({qty})")
                                        End If

                                        If monthText = pastMonthText AndAlso yearValue = pastMonthYear Then
                                            If itemListPastMonth.ContainsKey(productName) Then
                                                itemListPastMonth(productName) += qty
                                            Else
                                                itemListPastMonth(productName) = qty
                                            End If
                                        End If

                                        If categoryCounter.ContainsKey(category) Then
                                            categoryCounter(category) += qty
                                        Else
                                            categoryCounter(category) = qty
                                        End If
                                    End If
                                Next
                            End If
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading panel information: " & ex.Message)
        End Try

        ' ==== PROFESSIONAL DESIGN DRAWING ====
        Dim g = e.Graphics
        g.Clear(Color.White)

        Dim titleFont As New Font("Segoe UI", 10, FontStyle.Bold)
        Dim sectionFont As New Font("Segoe UI", 9, FontStyle.Bold)
        Dim regularFont As New Font("Segoe UI", 8.5F, FontStyle.Regular)
        Dim brushTitle As New SolidBrush(Color.DarkBlue)
        Dim brushSection As New SolidBrush(Color.Black)
        Dim brushItem As New SolidBrush(Color.DarkSlateGray)
        Dim penLine As New Pen(Color.LightGray, 1)

        Dim y = 10
        Dim xIndent = 15

        ' Title
        g.DrawString($"Medication Dispense Report ({selectedYear})", titleFont, brushTitle, 10, y)
        y += 25
        g.DrawLine(penLine, 10, y, panelInformation.Width - 10, y)
        y += 10

        g.DrawString($"Current Month: {currentMonth} {currentYear}", sectionFont, brushSection, 10, y)
        y += 25

        If dataFound Then
            g.DrawString("• Latest Dispensed Items:", sectionFont, brushSection, 10, y)
            y += 20
            For Each item In itemListCurrentMonth
                g.DrawString(item, regularFont, brushItem, xIndent, y)
                y += 18
            Next

            y += 10
            g.DrawLine(penLine, 10, y, panelInformation.Width - 10, y)
            y += 10

            g.DrawString($"• Top Dispensed Last Month ({pastMonthText} {pastMonthYear}):", sectionFont, brushSection, 10, y)
            y += 20
            For Each kvp In itemListPastMonth.OrderByDescending(Function(k) k.Value).Take(5)
                g.DrawString($"• {kvp.Key} ({kvp.Value})", regularFont, brushItem, xIndent, y)
                y += 18
            Next

            y += 10
            g.DrawLine(penLine, 10, y, panelInformation.Width - 10, y)
            y += 10

            g.DrawString("• Most Dispensed Category:", sectionFont, brushSection, 10, y)
            y += 20

            If categoryCounter.Count > 0 Then
                Dim mostCategory = categoryCounter.OrderByDescending(Function(k) k.Value).First
                g.DrawString($"• {mostCategory.Key} ({mostCategory.Value})", regularFont, brushItem, xIndent, y)
                y += 25

                ' Top Item Dispensed in the Year
                If itemCounterThisYear.Count > 0 Then
                    Dim topItem = itemCounterThisYear.OrderByDescending(Function(k) k.Value).First
                    g.DrawString("• Top Item Dispensed This Year:", sectionFont, brushSection, 10, y)
                    y += 20
                    g.DrawString($"• {topItem.Key} ({topItem.Value})", regularFont, brushItem, xIndent, y)
                    y += 25
                End If

                g.DrawLine(penLine, 10, y, panelInformation.Width - 10, y)
                y += 10

                Dim rightColumnX = panelInformation.Width \ 2 + 10 ' right side

                g.DrawString("• Yearly Totals:", sectionFont, brushSection, rightColumnX, y - 500) ' align with Top Item y
                g.DrawString($"• {selectedYear}: {totalDispensedThisYear}", regularFont, brushItem, rightColumnX + 10, y - 85)
                g.DrawString($"• {lastYear}: {totalDispensedLastYear}", regularFont, brushItem, rightColumnX + 10, y - 70)
                g.DrawString($"• {twoYearsAgo}: {totalDispensedTwoYearsAgo}", regularFont, brushItem, rightColumnX + 10, y - 55)
                ' Adjusted rightColumnX to be closer to center


                y += 30 ' only increment once
                ' Create a bold font version
                Dim boldFont As New Font(regularFont, FontStyle.Bold)

                Dim insightX = panelInformation.Width \ 2 + 10
                Dim insightY = 70 ' Adjust to align with where Latest Dispensed Items starts

                g.DrawString("Summary Insight:", sectionFont, brushSection, insightX, insightY)
                insightY += 20

                ' First bullet — split line for bold category
                g.DrawString("• ", regularFont, brushItem, insightX + 10, insightY)
                Dim bulletOffset = g.MeasureString("• ", regularFont).Width
                g.DrawString(mostCategory.Key, boldFont, brushItem, insightX + 10 + bulletOffset, insightY)
                Dim categoryOffset = g.MeasureString(mostCategory.Key, boldFont).Width
                g.DrawString("is the most", regularFont, brushItem, insightX + 10 + bulletOffset + categoryOffset - 2, insightY)
                insightY += 18
                g.DrawString("  dispensed category.", regularFont, brushItem, insightX + 10, insightY)

                ' Add more space before the second bullet
                insightY += 30  ' <<< More space added here

                ' Second bullet
                g.DrawString("• This suggests a common patient", regularFont, brushItem, insightX + 10, insightY)
                insightY += 18
                g.DrawString("  case related to this category.", regularFont, brushItem, insightX + 10, insightY)
                insightY += 20

                ' Third bullet
                g.DrawString("• Consider restocking this type", regularFont, brushItem, insightX + 10, insightY)
                insightY += 18
                g.DrawString("  of medication frequently.", regularFont, brushItem, insightX + 10, insightY)


            End If
        Else
            g.DrawString("No data available for the selected year.", sectionFont, Brushes.Red, 10, y)
        End If
        drawnHeight = b
    End Sub
    Private Sub PrintDocument1_PrintPage(sender As Object, e As PrintPageEventArgs) Handles PrintDocument1.PrintPage
        Dim g = e.Graphics
        g.PageUnit = GraphicsUnit.Point

        ' STEP 1: Backup original size of Panel5
        Dim originalPanel5Size As Size = Panel5.Size

        ' STEP 2: Resize Panel5 to ensure panelInformation (height 1000) is fully visible
        Dim requiredHeight As Integer = panelInformation.Location.Y + 1000 + 20
        If Panel5.Height < requiredHeight Then
            Panel5.Height = requiredHeight
        End If

        ' STEP 3: Draw Panel5 to bitmap
        Using panelBitmap As New Bitmap(Panel5.Width, Panel5.Height)
            Panel5.DrawToBitmap(panelBitmap, New Rectangle(0, 0, panelBitmap.Width, panelBitmap.Height))

            ' STEP 4: Restore original size
            Panel5.Size = originalPanel5Size

            ' STEP 5: Padding
            Dim padding As Single = 5
            Dim maxWidth As Single = e.PageBounds.Width - padding * 2
            Dim maxHeight As Single = e.PageBounds.Height - padding * 2

            ' STEP 6: Scaling
            Dim scaleX As Single = maxWidth / panelBitmap.Width
            Dim scaleY As Single = maxHeight / panelBitmap.Height
            Dim finalScale As Single = Math.Min(scaleX, scaleY) * 0.73F ' Adjust manually if needed

            Dim finalWidth As Single = panelBitmap.Width * finalScale
            Dim finalHeight As Single = panelBitmap.Height * finalScale

            Dim posX As Single = padding
            Dim posY As Single = padding

            ' STEP 7: Draw to graphics
            g.DrawImage(panelBitmap, posX, posY, finalWidth, finalHeight)

            ' STEP 8: Optional timestamp
            Dim printDate As String = "Printed on: " & Date.Now.ToString("yyyy-MM-dd HH:mm")
            Dim printFont As New Font("Arial", 8)
            g.DrawString(printDate, printFont, Brushes.Black, padding, e.PageBounds.Height - 40)
        End Using
    End Sub

    Private Sub btnPrint_Click_1(sender As Object, e As EventArgs) Handles btnPrint.Click
        btnPrint.Visible = False
        Application.DoEvents()

        ' Only one document needed now
        PrintPreviewDialog1.Document = PrintDocument1

        If PrintPreviewDialog1.ShowDialog = DialogResult.OK Then
            PrintDocument1.PrinterSettings = PrintDialog1.PrinterSettings
            PrintDocument1.Print()
        End If

        btnPrint.Visible = True
    End Sub


End Class
