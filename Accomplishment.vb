Imports System.ComponentModel
Imports System.Drawing.Printing
Imports Microsoft.Office.Interop
Imports MySql.Data.MySqlClient

Public Class Accomplishment


    Private Sub Accomplishment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DisplayAccomplishment()

    End Sub
    Private Sub pictureboxServices_Paint(sender As Object, e As PaintEventArgs)
        DisplayAccomplishment()
    End Sub
    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles pictureboxAccomplishment.Click
        DisplayAccomplishment()
    End Sub


    Private Sub DisplayAccomplishment()

        Dim connStr As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT DateFrequency, Activities, Recipients, PreparedBy, NotedBy, ApprovedBy FROM accomplishmentreport"

        ' Load logo image
        Dim logo As Image = Nothing
        Try
            logo = Image.FromFile("C:\Users\HP\Desktop\CAPSTONE\Pictures Xavier\466366495_3949172501997742_4846865143780002922_n.jpg")
        Catch ex As Exception
            MessageBox.Show("Logo file not found: " & ex.Message)
            Return
        End Try

        Using conn As New MySqlConnection(connStr)
            conn.Open()
            Dim cmd As New MySqlCommand(query, conn)
            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            Dim preparedBy As String = ""
            Dim notedBy As String = ""
            Dim approvedBy As String = ""

            Dim data As New List(Of (datefreq As String, activities As String, recipients As String))()
            While reader.Read()
                If preparedBy = "" Then
                    preparedBy = reader("PreparedBy").ToString()
                    notedBy = reader("NotedBy").ToString()
                    approvedBy = reader("ApprovedBy").ToString()
                End If
                data.Add((reader("DateFrequency").ToString(),
                      reader("Activities").ToString(),
                      reader("Recipients").ToString()))
            End While
            reader.Close()
            conn.Close()

            ' Create bitmap
            Dim bmpWidth As Integer = pictureboxAccomplishment.Width
            Dim bmpHeight As Integer = Math.Max(pictureboxAccomplishment.Height, 200 + data.Count * 60 + 150)
            Dim bmp As New Bitmap(bmpWidth, bmpHeight)
            Dim g As Graphics = Graphics.FromImage(bmp)
            g.Clear(Color.White)

            ' Fonts
            Dim headerFontSmall As New Font("Arial", 9, FontStyle.Regular)
            Dim titleFont As New Font("Arial", 16, FontStyle.Bold)
            Dim headerFont As New Font("Arial", 11, FontStyle.Bold)
            Dim contentFont As New Font("Arial", 8)
            Dim boldFont As New Font("Arial", 8, FontStyle.Bold)
            Dim brush As New SolidBrush(Color.Black)
            Dim pen As New Pen(Color.Black, 1)

            ' --- Logo (top-left) ---
            Dim maxLogoSize As Integer = 220
            Dim scale As Double = Math.Min(maxLogoSize / logo.Width, maxLogoSize / logo.Height)
            Dim logoDrawWidth As Integer = CInt(logo.Width * scale)
            Dim logoDrawHeight As Integer = CInt(logo.Height * scale)
            g.DrawImage(logo, 10, 10, logoDrawWidth, logoDrawHeight)

            ' --- Header block (top-right corner) ---
            Dim headerText As String =
            "Republic of the Philippines" & vbCrLf &
            "Region-X" & vbCrLf &
            "DIVISION OF MISAMIS ORIENTAL" & vbCrLf &
            "Archdiocese of Cagayan de Oro" & vbCrLf &
            "XAVIER ACADEMY-INITAO" & vbCrLf &
            "Poblacion, Initao, Misamis Oriental"

            Dim headerSize As SizeF = g.MeasureString(headerText, headerFontSmall)
            Dim headerX As Single = bmpWidth - headerSize.Width - 20
            g.DrawString(headerText, headerFontSmall, brush, headerX, 10)

            ' --- Title (centered) ---
            Dim titleText As String = "SCHOOL CLINIC ACCOMPLISHMENT"
            Dim titleSize As SizeF = g.MeasureString(titleText, titleFont)
            Dim titleX As Single = (bmpWidth - titleSize.Width) / 2
            g.DrawString(titleText, titleFont, brush, titleX, 110)

            Dim y As Single = 160

            ' --- Table columns ---
            Dim x As Single = 10
            Dim colDateFreq As Single = 150
            Dim colActivities As Single = bmpWidth - 300
            Dim colRecipients As Single = 140
            Dim totalWidth As Single = colDateFreq + colActivities + colRecipients

            ' Header row
            g.FillRectangle(Brushes.LightGray, x, y, totalWidth, 25)
            g.DrawRectangle(pen, x, y, totalWidth, 25)
            g.DrawString("DATE / FREQUENCY", headerFont, brush, x + 5, y + 5)
            g.DrawString("ACTIVITIES", headerFont, brush, x + colDateFreq + 5, y + 5)
            g.DrawString("RECIPIENTS", headerFont, brush, x + colDateFreq + colActivities + 5, y + 5)
            y += 25

            ' --- Rows ---
            For Each row In data
                Dim dateHeight = g.MeasureString(row.datefreq, contentFont, CInt(colDateFreq - 10)).Height
                Dim actHeight = g.MeasureString(row.activities, contentFont, CInt(colActivities - 10)).Height
                Dim recHeight = g.MeasureString(row.recipients, contentFont, CInt(colRecipients - 10)).Height
                Dim rowHeight = Math.Max(dateHeight, Math.Max(actHeight, recHeight)) + 8

                g.DrawRectangle(pen, x, y, totalWidth, rowHeight)
                g.DrawLine(pen, x + colDateFreq, y, x + colDateFreq, y + rowHeight)
                g.DrawLine(pen, x + colDateFreq + colActivities, y, x + colDateFreq + colActivities, y + rowHeight)

                g.DrawString(row.datefreq, contentFont, brush, New RectangleF(x + 3, y + 3, colDateFreq - 6, rowHeight))
                g.DrawString(row.activities, contentFont, brush, New RectangleF(x + colDateFreq + 3, y + 3, colActivities - 6, rowHeight))
                g.DrawString(row.recipients, contentFont, brush, New RectangleF(x + colDateFreq + colActivities + 3, y + 3, colRecipients - 6, rowHeight))

                y += rowHeight
            Next

            ' --- Signatures section ---
            y += 40
            Dim lineWidth As Single = 200
            Dim spacing As Single = 50
            Dim startX As Single = 30

            ' Prepared by
            g.DrawLine(pen, startX, y, startX + lineWidth, y)
            g.DrawString("Prepared by: " & preparedBy, boldFont, brush, startX, y - 15)

            ' Noted by
            g.DrawLine(pen, startX + lineWidth + spacing, y, startX + lineWidth + spacing + lineWidth, y)
            g.DrawString("Noted by: " & notedBy, boldFont, brush, startX + lineWidth + spacing, y - 15)

            ' Approved by
            g.DrawLine(pen, startX + 2 * (lineWidth + spacing), y, startX + 2 * (lineWidth + spacing) + lineWidth, y)
            g.DrawString("Approved by: " & approvedBy, boldFont, brush, startX + 2 * (lineWidth + spacing), y - 15)

            ' Display result
            pictureboxAccomplishment.Image = bmp
            pictureboxAccomplishment.SizeMode = PictureBoxSizeMode.AutoSize

            ' Cleanup
            g.Dispose()
            headerFontSmall.Dispose()
            titleFont.Dispose()
            headerFont.Dispose()
            contentFont.Dispose()
            boldFont.Dispose()
            brush.Dispose()
            pen.Dispose()
            logo.Dispose()
        End Using
    End Sub





















    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim SchoolAdd As New AddSchool()
        SchoolAdd.Show()
    End Sub


    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        If pictureboxAccomplishment.Image Is Nothing Then
            MessageBox.Show("No image to print. Please load the accomplishments first.")
            Exit Sub
        End If

        Dim connStr As String = "server=localhost;userid=root;password=-gold123456789;database=XavierAcademy"
        Dim query As String = "SELECT DateFrequency, Activities, Recipients, PreparedBy, NotedBy, ApprovedBy FROM accomplishmentreport"

        Dim wordApp As Word.Application = Nothing
        Dim doc As Word.Document = Nothing

        Try
            wordApp = New Word.Application
            doc = wordApp.Documents.Add
            wordApp.Visible = True

            ' --- Add logo + school header in a table ---
            Dim headerTable As Word.Table = doc.Tables.Add(doc.Range(0, 0), 1, 2)
            headerTable.Borders.Enable = False

            ' --- Insert logo in left cell ---
            Dim logoPath As String = "C:\Users\HP\Desktop\CAPSTONE\Pictures Xavier\466366495_3949172501997742_4846865143780002922_n.jpg"
            If System.IO.File.Exists(logoPath) Then
                Try
                    Dim logoShape As Word.InlineShape = headerTable.Cell(1, 1).Range.InlineShapes.AddPicture(logoPath, False, True)

                    Dim maxLogoHeight As Single = 50
                    Dim scale As Single = maxLogoHeight / logoShape.Height
                    logoShape.Height = logoShape.Height * scale
                    logoShape.Width = logoShape.Width * scale

                    headerTable.Columns(1).Width = logoShape.Width + 10
                    headerTable.Columns(2).Width = doc.PageSetup.PageWidth - doc.PageSetup.LeftMargin - doc.PageSetup.RightMargin - headerTable.Columns(1).Width

                    headerTable.Cell(1, 1).Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter
                    headerTable.Cell(1, 1).VerticalAlignment = Word.WdCellVerticalAlignment.wdCellAlignVerticalCenter
                Catch ex As Exception
                    MessageBox.Show("Error adding logo: " & ex.Message)
                End Try
            End If

            ' --- Insert header text in right cell ---
            Dim headerRange As Word.Range = headerTable.Cell(1, 2).Range
            headerRange.Text = "Republic of the Philippines" & vbCrLf &
                       "Region-X" & vbCrLf &
                       "DIVISION OF MISAMIS ORIENTAL" & vbCrLf &
                       "Archdiocese of Cagayan de Oro" & vbCrLf &
                       "XAVIER ACADEMY-INITAO" & vbCrLf &
                       "Poblacion, Initao, Misamis Oriental"

            With headerRange.ParagraphFormat
                .Alignment = Word.WdParagraphAlignment.wdAlignParagraphRight
                .LeftIndent = 0
                .RightIndent = 0
                .SpaceAfter = 0
                .SpaceBefore = 0
            End With
            headerRange.Font.Size = 9
            headerRange.Font.Bold = True

            ' --- Add Title (Changed to Accomplishment Report) ---
            Dim titleRange As Word.Range = doc.Content
            titleRange.Collapse(Word.WdCollapseDirection.wdCollapseEnd)
            titleRange.InsertParagraphAfter()
            titleRange.Collapse(Word.WdCollapseDirection.wdCollapseEnd)

            titleRange.Text = "SCHOOL CLINIC ACCOMPLISHMENT REPORT" & vbCrLf & vbCrLf
            titleRange.Font.Size = 14
            titleRange.Font.Bold = True
            titleRange.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter

            ' --- Fetch data from database ---
            Using conn As New MySqlConnection(connStr)
                conn.Open()
                Dim cmd As New MySqlCommand(query, conn)
                Dim reader As MySqlDataReader = cmd.ExecuteReader()

                Dim preparedBy As String = ""
                Dim notedBy As String = ""
                Dim approvedBy As String = ""
                Dim dataList As New List(Of (datefreq As String, activities As String, recipients As String))()

                While reader.Read()
                    If preparedBy = "" Then
                        preparedBy = reader("PreparedBy").ToString()
                        notedBy = reader("NotedBy").ToString()
                        approvedBy = reader("ApprovedBy").ToString()
                    End If
                    dataList.Add((reader("DateFrequency").ToString(),
                                  reader("Activities").ToString(),
                                  reader("Recipients").ToString()))
                End While
                reader.Close()
                conn.Close()

                If dataList.Count = 0 Then
                    MessageBox.Show("No accomplishment records found in the database.")
                    Return
                End If

                ' --- Insert table ---
                Dim tableRange As Word.Range = doc.Content
                tableRange.Collapse(Word.WdCollapseDirection.wdCollapseEnd)

                Dim tbl As Word.Table = doc.Tables.Add(tableRange, dataList.Count + 1, 3)
                tbl.Borders.Enable = True

                tbl.Columns(1).Width = 120
                tbl.Columns(2).Width = 250
                tbl.Columns(3).Width = 120

                tbl.Cell(1, 1).Range.Text = "DATE / FREQUENCY"
                tbl.Cell(1, 2).Range.Text = "ACTIVITIES"
                tbl.Cell(1, 3).Range.Text = "RECIPIENTS"

                For c As Integer = 1 To 3
                    With tbl.Cell(1, c).Range
                        .Font.Bold = True
                        .Font.Size = 12
                        .ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter
                    End With
                    tbl.Cell(1, c).Shading.BackgroundPatternColor = Word.WdColor.wdColorGray25
                Next

                For i As Integer = 0 To dataList.Count - 1
                    Dim currentRow As Integer = i + 2
                    tbl.Cell(currentRow, 1).Range.Text = dataList(i).datefreq
                    tbl.Cell(currentRow, 2).Range.Text = dataList(i).activities
                    tbl.Cell(currentRow, 3).Range.Text = dataList(i).recipients

                    For c As Integer = 1 To 3
                        With tbl.Cell(currentRow, c).Range
                            .Font.Size = 10
                            .ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphLeft
                        End With
                    Next
                Next

                ' --- Add signatures (Straight Line Style) ---
                Dim footerRange As Word.Range = doc.Content
                footerRange.Collapse(Word.WdCollapseDirection.wdCollapseEnd)
                footerRange.InsertParagraphAfter()
                footerRange.Collapse(Word.WdCollapseDirection.wdCollapseEnd)

                Dim sigTable As Word.Table = doc.Tables.Add(footerRange, 2, 3)
                sigTable.Borders.Enable = False
                sigTable.Rows.Alignment = Word.WdRowAlignment.wdAlignRowCenter
                sigTable.AutoFitBehavior(Word.WdAutoFitBehavior.wdAutoFitFixed)

                Dim totalWidth As Single = doc.PageSetup.PageWidth - doc.PageSetup.LeftMargin - doc.PageSetup.RightMargin
                Dim colWidth As Single = totalWidth / 3

                For c As Integer = 1 To 3
                    sigTable.Columns(c).PreferredWidthType = Word.WdPreferredWidthType.wdPreferredWidthPoints
                    sigTable.Columns(c).PreferredWidth = colWidth
                Next

                sigTable.Cell(1, 1).Range.Text = "__________________________"
                sigTable.Cell(1, 2).Range.Text = "__________________________"
                sigTable.Cell(1, 3).Range.Text = "__________________________"

                sigTable.Cell(2, 1).Range.Text = "Prepared by: " & preparedBy
                sigTable.Cell(2, 2).Range.Text = "Noted by: " & notedBy
                sigTable.Cell(2, 3).Range.Text = "Approved by: " & approvedBy

                For r As Integer = 1 To 2
                    For c As Integer = 1 To 3
                        With sigTable.Cell(r, c).Range
                            .ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter
                            .ParagraphFormat.SpaceAfter = 0
                            .ParagraphFormat.SpaceBefore = 0
                            .Font.Size = 11
                            .Font.Bold = (r = 2)
                        End With
                    Next
                Next
            End Using

            MessageBox.Show("Accomplishment Report created successfully!")

        Catch ex As Exception
            MessageBox.Show("Error creating Accomplishment Report: " & ex.Message)

        Finally
            If doc IsNot Nothing Then
                System.Runtime.InteropServices.Marshal.ReleaseComObject(doc)
            End If
            If wordApp IsNot Nothing Then
                System.Runtime.InteropServices.Marshal.ReleaseComObject(wordApp)
            End If
        End Try
    End Sub

End Class