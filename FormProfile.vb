Imports System.Drawing.Printing
Imports Microsoft.Office.Interop
Imports MySql.Data.MySqlClient
Imports Word = Microsoft.Office.Interop.Word


Public Class FormProfile
    ' Create instances of PrintDocument and PrintPreviewDialog
    Private WithEvents printDoc As New PrintDocument()
    Private WithEvents printPreviewDialog As New PrintPreviewDialog()

    Private viewStudent As New ViewStudentControl()
    Private viewEmployee As New ViewEmployeeControl()
    Private viewGenSur As New ViewGenSurControl()
    Private viewConsultation As New ViewConsultationControl()
    Private viewDental As New ViewDentalControl()
    Private viewReferral As New ViewReferralControl()

    Private currentPage As Integer = 0
    Private pageSize As Integer = 20
    Private totalRecords As Integer = 0

    ' Database connection string
    Private connString As String = "server=localhost;userid=root;password=-gold123456789;database=xavieracademy"

    ' Track if a student or employee is selected
    Private isStudentSelected As Boolean = False
    Private isEmployeeSelected As Boolean = False
    Private selectedEmployeeID As String = String.Empty ' Change to String
    Private selectedStudentID As String = String.Empty ' Change to String

    Private Sub FormProfile_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DisplayControlInTab(viewStudent, TabPage1)
        LoadData()

        ViewProfileControl.SelectedIndex = 0 ' This will select TabPage1
        ViewProfileControl.DrawMode = TabDrawMode.OwnerDrawFixed
        ViewProfileControl.Invalidate()
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        AddHandler printDoc.PrintPage, AddressOf printDoc_PrintPage
        printPreviewDialog.Document = printDoc
        printPreviewDialog.ShowDialog() ' This will show the print preview
    End Sub

    Private Sub ExportToWord()
        Try
            ' Open Word application
            Dim wordApp As New Word.Application
            wordApp.Visible = True
            Dim doc As Word.Document = wordApp.Documents.Add()

            ' Capture active tab with high resolution
            Dim activeTabControl As TabPage = ViewProfileControl.SelectedTab
            If activeTabControl Is Nothing Then Exit Sub

            ' Render at higher DPI
            Dim scaleFactor As Integer = 3 ' Try 3 or 4 for sharper images
            Dim bmp As New Bitmap(activeTabControl.Width * scaleFactor, activeTabControl.Height * scaleFactor)

            Using g As Graphics = Graphics.FromImage(bmp)
                g.ScaleTransform(scaleFactor, scaleFactor)
                g.InterpolationMode = Drawing2D.InterpolationMode.HighQualityBicubic
                g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
                g.PixelOffsetMode = Drawing2D.PixelOffsetMode.HighQuality

                activeTabControl.DrawToBitmap(bmp, New Rectangle(0, 0, activeTabControl.Width, activeTabControl.Height))
            End Using



            ' Save bitmap temporarily in PNG format (better clarity)
            Dim tempPath As String = IO.Path.GetTempFileName().Replace(".tmp", ".png")
            bmp.Save(tempPath, Imaging.ImageFormat.Png)
            bmp.Dispose()

            ' Insert image into Word and scale it to fit page
            Dim rng As Word.Range = doc.Content
            rng.InlineShapes.AddPicture(tempPath, LinkToFile:=False, SaveWithDocument:=True)

            ' Adjust inserted image to page width for clarity
            Dim shape As Word.InlineShape = rng.InlineShapes(1)

            ' Scale width to fit page margins
            shape.Width = wordApp.ActiveDocument.PageSetup.PageWidth -
                      wordApp.ActiveDocument.PageSetup.LeftMargin -
                      wordApp.ActiveDocument.PageSetup.RightMargin

            ' Cleanup temp file
            If IO.File.Exists(tempPath) Then IO.File.Delete(tempPath)

        Catch ex As Exception
            MessageBox.Show("Error exporting to Word: " & ex.Message)
        End Try
    End Sub

    Private Sub btnExportToWord_Click(sender As Object, e As EventArgs) Handles btnExportToWord.Click
        Try
            ' Capture the active tab
            Dim activeTabControl As TabPage = ViewProfileControl.SelectedTab
            If activeTabControl Is Nothing Then Exit Sub

            Dim bmp As New Bitmap(activeTabControl.Width, activeTabControl.Height)
            activeTabControl.DrawToBitmap(bmp, New Rectangle(0, 0, activeTabControl.Width, activeTabControl.Height))

            ' Save the bitmap temporarily
            Dim tempPath As String = IO.Path.Combine(IO.Path.GetTempPath(), "StudentInfo.png")
            bmp.Save(tempPath, Imaging.ImageFormat.Png)
            bmp.Dispose()

            ' Open Word
            Dim wordApp As New Word.Application
            Dim wordDoc As Word.Document = wordApp.Documents.Add()

            ' Insert image
            Dim shape As Word.InlineShape = wordDoc.InlineShapes.AddPicture(tempPath, LinkToFile:=False, SaveWithDocument:=True)

            ' Scale image to fit full page width
            Dim pageWidth As Single = wordDoc.PageSetup.PageWidth
            Dim leftMargin As Single = wordDoc.PageSetup.LeftMargin
            Dim rightMargin As Single = wordDoc.PageSetup.RightMargin
            Dim maxWidth As Single = pageWidth - leftMargin - rightMargin

            ' Maintain aspect ratio
            Dim aspectRatio As Single = shape.Width / shape.Height
            shape.Width = maxWidth
            shape.Height = maxWidth / aspectRatio

            ' Align to top of the page
            Dim para As Word.Paragraph = shape.Range.Paragraphs(1)
            para.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter
            para.SpaceBefore = 0
            para.SpaceAfter = 0


            ' Center the image on page
            shape.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter

            ' Show Word
            wordApp.Visible = True

            ' Cleanup
            If IO.File.Exists(tempPath) Then IO.File.Delete(tempPath)

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub


    Private Sub printDoc_PrintPage(sender As Object, e As PrintPageEventArgs)
        Dim activeTabControl As TabPage = ViewProfileControl.SelectedTab
        If activeTabControl Is Nothing Then Exit Sub

        ' Capture the tab as bitmap
        Dim scaleFactor As Integer = 3
        Using bmp As New Bitmap(activeTabControl.Width * scaleFactor, activeTabControl.Height * scaleFactor)
            Using g As Graphics = Graphics.FromImage(bmp)
                g.ScaleTransform(scaleFactor, scaleFactor)
                g.InterpolationMode = Drawing2D.InterpolationMode.HighQualityBicubic
                g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
                g.PixelOffsetMode = Drawing2D.PixelOffsetMode.HighQuality

                activeTabControl.DrawToBitmap(bmp, New Rectangle(0, 0, activeTabControl.Width, activeTabControl.Height))
            End Using


            ' Target print area (margins)
            Dim printArea As Rectangle = e.MarginBounds

            ' Maintain aspect ratio
            Dim aspectRatio As Single = CSng(bmp.Width) / CSng(bmp.Height)
            Dim targetWidth As Integer = printArea.Width
            Dim targetHeight As Integer = CInt(targetWidth / aspectRatio)

            If targetHeight > printArea.Height Then
                targetHeight = printArea.Height
                targetWidth = CInt(targetHeight * aspectRatio)
            End If

            ' Center the image
            Dim posX As Integer = printArea.X + (printArea.Width - targetWidth) \ 2
            Dim posY As Integer = printArea.Y + (printArea.Height - targetHeight) \ 2

            ' High-quality rendering
            e.Graphics.InterpolationMode = Drawing2D.InterpolationMode.HighQualityBicubic
            e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
            e.Graphics.PixelOffsetMode = Drawing2D.PixelOffsetMode.HighQuality

            ' Draw resized & centered image
            e.Graphics.DrawImage(bmp, New Rectangle(posX, posY, targetWidth, targetHeight))
        End Using

        e.HasMorePages = False
    End Sub










    Private Sub LoadData(Optional loadEmployee As Boolean = False)
        Using conn As New MySqlConnection(connString)
            Dim query As String
            Dim countQuery As String

            If loadEmployee Then
                ' Query for Employee data
                query = "
            SELECT 
                ep.patientID AS ID, 
                ep.eLname AS Lname, 
                ep.eFname AS Fname, 
                ep.eMname AS Mname,
                ep.patientID AS EmployeePatientID,
                gs.EmployeePatientID AS GeneralSurveyID,
                c.EmployeePatientID AS ConsultationID,
                d.EmployeePatientID AS DentalID,
                r.EmployeePatientID AS ReferralID
            FROM employeeprofile ep
            LEFT JOIN generalsurvey gs ON ep.patientID = gs.EmployeePatientID
            LEFT JOIN consultation c ON ep.patientID = c.EmployeePatientID
            LEFT JOIN dental d ON ep.patientID = d.EmployeePatientID
            LEFT JOIN referral r ON ep.patientID = r.EmployeePatientID
            LIMIT @Offset, @PageSize"
            Else
                ' Query for Student data
                query = "
            SELECT 
                sp.patientID AS ID, 
                sp.Lname, 
                sp.Fname, 
                sp.Mname,
                NULL AS EmployeePatientID,
                gs.StudentPatientID AS GeneralSurveyID,
                c.StudentPatientID AS ConsultationID,
                d.StudentPatientID AS DentalID,
                r.StudentPatientID AS ReferralID
            FROM studentsprofile sp
            LEFT JOIN generalsurvey gs ON sp.patientID = gs.StudentPatientID
            LEFT JOIN consultation c ON sp.patientID = c.StudentPatientID
            LEFT JOIN dental d ON sp.patientID = d.StudentPatientID
            LEFT JOIN referral r ON sp.patientID = r.StudentPatientID
            LIMIT @Offset, @PageSize"
            End If

            countQuery = "SELECT COUNT(*) FROM " & If(loadEmployee, "employeeprofile", "studentsprofile")

            Using cmd As New MySqlCommand(countQuery, conn)
                conn.Open()
                totalRecords = Convert.ToInt32(cmd.ExecuteScalar())
            End Using

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@Offset", currentPage * pageSize)
                cmd.Parameters.AddWithValue("@PageSize", pageSize)
                Dim adapter As New MySqlDataAdapter(cmd)
                Dim table As New DataTable()
                adapter.Fill(table)
                DataGridView1.DataSource = table
            End Using

            UpdatePaginationButtons()
        End Using
    End Sub



    Private Sub btnPrevious_Click(sender As Object, e As EventArgs) Handles btnPrevious.Click
        If currentPage > 0 Then
            currentPage -= 1
            LoadData(isEmployeeSelected) ' Load data based on the current selection
        End If
    End Sub

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        If (currentPage + 1) * pageSize < totalRecords Then
            currentPage += 1
            LoadData(isEmployeeSelected) ' Load data based on the current selection
        End If
    End Sub

    Private Sub UpdatePaginationButtons()
        btnPrevious.Enabled = currentPage > 0
        btnNext.Enabled = (currentPage + 1) * pageSize < totalRecords
    End Sub

    Private Sub RestoreSelectedRow()
        If DataGridView1.Rows.Count = 0 Then Exit Sub ' Prevent errors if no data is loaded

        Dim idToRestore As String = If(isEmployeeSelected, selectedEmployeeID, selectedStudentID)
        If Not String.IsNullOrEmpty(idToRestore) Then
            For Each row As DataGridViewRow In DataGridView1.Rows
                If row.Cells("ID").Value.ToString() = idToRestore Then
                    row.Selected = True
                    DataGridView1.CurrentCell = row.Cells(0) ' Ensure selection is visible

                    ' Scroll so the selected row appears at the top
                    Try
                        DataGridView1.FirstDisplayedScrollingRowIndex = row.Index
                    Catch ex As Exception
                        ' In case of error, ignore (e.g., index out of range)
                    End Try

                    Exit Sub ' Exit once found
                End If
            Next
        End If
    End Sub
    Private Sub TabControl1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ViewProfileControl.SelectedIndexChanged
        currentPage = 0 ' Reset pagination
        Select Case ViewProfileControl.SelectedIndex
            Case 0 ' Student Tab
                isStudentSelected = True
                isEmployeeSelected = False
                LoadData(False) ' Load student data
                DisplayControlInTab(viewStudent, TabPage1)

                ' Delay selection until DataGridView1 is rendered
                BeginInvoke(New MethodInvoker(Sub() RestoreSelectedRow()))

                SearchEmployee.Visible = False
                txtPatientSearch.Visible = True

            Case 1 ' Employee Tab
                isEmployeeSelected = True
                isStudentSelected = False
                LoadData(True) ' Load employee data
                DisplayControlInTab(viewEmployee, TabPage2)

                ' Delay selection until DataGridView1 is rendered
                BeginInvoke(New MethodInvoker(Sub() RestoreSelectedRow()))

                txtPatientSearch.Visible = False
                SearchEmployee.Visible = True


            Case 2
                DisplayControlInTab(viewGenSur, TabPage3)
            Case 3
                DisplayControlInTab(viewConsultation, TabPage4)
            Case 4
                DisplayControlInTab(viewDental, TabPage5)
            Case 5
                DisplayControlInTab(viewReferral, TabPage6)
        End Select
    End Sub


    Private Sub ViewProfileControl_DrawItem(sender As Object, e As DrawItemEventArgs) Handles ViewProfileControl.DrawItem
        Dim selectedIndex As Integer = e.Index
        Dim selectedColor As Brush
        Dim unselectedColor As Brush = New SolidBrush(Color.White) ' Background color for unselected tab
        Dim selectedTextColor As Brush = New SolidBrush(Color.White) ' Text color for selected tab
        Dim unselectedTextColor As Brush = New SolidBrush(Color.Black) ' Text color for unselected tab

        ' Determine the color based on the selected ID type
        If selectedIndex = ViewProfileControl.SelectedIndex Then
            If isStudentSelected Then
                selectedColor = New SolidBrush(Color.DeepSkyBlue) ' Color for student-related tabs
            ElseIf isEmployeeSelected Then
                selectedColor = New SolidBrush(Color.DeepPink) ' Color for employee-related tabs
            Else
                selectedColor = New SolidBrush(Color.DeepSkyBlue) ' Default color if neither is selected
            End If

            e.Graphics.FillRectangle(selectedColor, e.Bounds)
            e.Graphics.DrawString(ViewProfileControl.TabPages(selectedIndex).Text, e.Font, selectedTextColor, e.Bounds.X + 10, e.Bounds.Y + 5)
        Else
            e.Graphics.FillRectangle(unselectedColor, e.Bounds)
            e.Graphics.DrawString(ViewProfileControl.TabPages(selectedIndex).Text, e.Font, unselectedTextColor, e.Bounds.X + 10, e.Bounds.Y + 5)
        End If
    End Sub

    Private Sub DisplayControlInTab(control As UserControl, tabPage As TabPage)
        If Not tabPage.Controls.Contains(control) Then
            control.Dock = DockStyle.Fill
            tabPage.Controls.Clear()
            tabPage.Controls.Add(control)
        End If
        control.BringToFront() ' Bring the control to the front if it already exists
    End Sub


    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex >= 0 AndAlso e.RowIndex < DataGridView1.Rows.Count Then
            Try
                Dim selectedID As String = DataGridView1.Rows(e.RowIndex).Cells("ID").Value.ToString()

                ' Store the selected ID based on the current tab
                If isEmployeeSelected Then
                    selectedEmployeeID = selectedID
                Else
                    selectedStudentID = selectedID
                End If

                ' Display either employee or student details
                If IsEmployee(selectedID) Then
                    DisplayEmployeeDetails(selectedID)
                Else
                    DisplayStudentDetails(selectedID)
                End If

                ' Display additional details
                DisplayGeneralSurveyDetails(selectedID)
                DisplayConsultationDetails(selectedID)
                DisplayDentalDetails(selectedID)
                DisplayReferralDetails(selectedID)

            Catch ex As Exception
                MessageBox.Show("Error retrieving ID: " & ex.Message)
            End Try
        End If
    End Sub

    Private Function IsEmployee(patientID As String) As Boolean
        Using conn As New MySqlConnection(connString)
            Dim query As String = "SELECT COUNT(*) FROM employeeprofile WHERE patientID = @patientID"
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@patientID", patientID)
                conn.Open()
                Dim result As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                Return result > 0 ' If result > 0, then it's an employee
            End Using
        End Using
    End Function

    Private Sub DisplayStudentDetails(selectedID As String)
        Using conn As New MySqlConnection(connString)
            Dim query As String = "
            SELECT 
                patientID, studentID, Lname, Fname, Mname, Gender, Age, HomeAddress, CivilStatus, Religion, Nationality, Contact, DateOfBirth,
                BirthOfPlace, FathersName, FConNum, FOccupation, MothersName, MConNum, MOccupation, PAddress, GuardianName, 
                GConNum, GOccupation, GAddress, akallergy, hisOfDis, hisOfSur, adNote, Graduated
            FROM studentsprofile 
            WHERE patientID = @patientID"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@patientID", selectedID)
                conn.Open()
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        viewStudent.UpdateStudentDetails(reader)
                    End If
                End Using
            End Using
        End Using
    End Sub

    Private Sub DisplayEmployeeDetails(selectedID As String)
        ' Query to get employee details
        Using conn As New MySqlConnection(connString)
            Dim query As String = "
            SELECT 
                patientID, employeeID, eLname, eFname, eMname, eGender, eAge, eHomeAddress, eCivilStatus, eReligion, eNationality, eContact, eDateOfBirth,
                eBirthOfPlace, IOEname, IOEconNum, IOErelationship, IOEoccupation, IOEaddress, eakallergy, eHisOfDis, eHisOfSur, eAdNote, position
            FROM employeeprofile 
            WHERE patientID = @patientID"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@patientID", selectedID)
                conn.Open()
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        viewEmployee.UpdateEmployeeDetails(reader)
                    End If
                End Using
            End Using
        End Using
    End Sub

    Private Sub DisplayGeneralSurveyDetails(selectedID As String)
        Using conn As New MySqlConnection(connString)
            Dim query As String = "
      SELECT 
            GenSurID, height, weight, bmi, temperature, bp, pulserate, bloodglucose, respirationrate, 
            oxygensaturation, visionR, visionL, visionglassesR, visionglassesL, hearingR, hearingL, osf, 
            examinedby, schoolentry, grade, section, height2, weight2, bmi2, temperature2, bp2, pulserate2, bloodglucose2, respirationrate2, 
            oxygensaturation2, visionR2, visionL2, visionglassesR2, visionglassesL2, hearingR2, hearingL2, osf2, 
            examinedby2, schoolentry2, grade2, section2, height3, weight3, bmi3, temperature3, bp3, pulserate3, bloodglucose3, respirationrate3, 
            oxygensaturation3, visionR3, visionL3, visionglassesR3, visionglassesL3, hearingR3, hearingL3, osf3, 
            examinedby3, schoolentry3, grade3, section3, height4, weight4, bmi4, temperature4, bp4, pulserate4, bloodglucose4, respirationrate4, 
            oxygensaturation4, visionR4, visionL4, visionglassesR4, visionglassesL4, hearingR4, hearingL4, osf4, 
            examinedby4, schoolentry4, grade4, section4, height5, weight5, bmi5, temperature5, bp5, pulserate5, bloodglucose5, respirationrate5, 
            oxygensaturation5, visionR5, visionL5, visionglassesR5, visionglassesL5, hearingR5, hearingL5, osf5, 
            examinedby5, schoolentry5, grade5, section5,   
            StudentPatientID, EmployeePatientID
        FROM generalsurvey 
        WHERE StudentPatientID = @patientID OR EmployeePatientID = @patientID"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@patientID", selectedID)
                conn.Open()
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        viewGenSur.UpdateGeneralSurveyDetails(reader)
                    Else
                        ' No data found, set default values
                        viewGenSur.SetGeneralSurveyDefaultValues()
                    End If
                End Using
            End Using
        End Using
    End Sub


    Private Sub DisplayConsultationDetails(selectedID As String)
        ' Query to get consultation details based on the selected ID
        Using conn As New MySqlConnection(connString)
            Dim query As String = "
SELECT 
    consultationID, visitDate, diagnosis, treatment, con_height, con_weight, con_temperature, 
    con_bp, con_note, AbdominalPain, Allergies, Colds, Cough, DifficultyOfBreathing, Dysmenorrhea, 
    Fever, Headache, Toothache, Wounds, CasesYear, ExaminedBy, GradeSec, CaseDetails, Severity,
    StudentPatientID, EmployeePatientID
FROM consultation 
WHERE StudentPatientID = @patientID OR EmployeePatientID = @patientID"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@patientID", selectedID)
                conn.Open()
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        ' Pass the data reader to update the consultation details
                        viewConsultation.UpdateConsultationDetails(reader)
                    Else
                        ' Set default values if no data is found
                        viewConsultation.SetConsultationDefaultValues()
                    End If
                End Using
            End Using
        End Using
    End Sub


    Private Sub DisplayDentalDetails(selectedID As String)
        ' Query to get dental details based on the selected ID
        Using conn As New MySqlConnection(connString)
            Dim query As String = "
 SELECT 
     DentalID, SchoolEntry, Grade, Examination, WithDecayCavity, NoDecayCavity, WithFillingsCrownsBridges, 
     NoFillingsCrownsBridges, WithChipsCracks, NoChipsCracks, YesUrgent, Remarks, ExaminedBy, Date,
  StudentPatientID, EmployeePatientID
 FROM dental 
 WHERE StudentPatientID = @patientID OR EmployeePatientID = @patientID"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@patientID", selectedID)
                conn.Open()
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        ' Update your view logic with the fetched data from the reader
                        viewDental.UpdateDentalDetails(reader)
                    Else
                        ' No data found, set default values
                        viewDental.SetDefaultValues()
                    End If
                End Using
            End Using
        End Using
    End Sub



    Private Sub DisplayReferralDetails(selectedID As String)
        ' Query to get referral details based on the selected ID (ConsultationID, StudentPatientID, or EmployeePatientID)
        Using conn As New MySqlConnection(connString)
            Dim query As String = "
SELECT 
    ReferralID, ConsultationID, UserID, DateOfReferral, `For`, ChiefComplaint, Age, NurseName, PatientName, Gender,
    Impression, DateOfDisposition, NotAccepted, HospitalAdmission, OPDTreatment, ERTreatment, Others, Remarks, 
    StudentPatientID, EmployeePatientID
FROM referral 
WHERE StudentPatientID = @patientID OR EmployeePatientID = @patientID"


            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@patientID", selectedID)
                conn.Open()
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        ' Update your view logic with the fetched data from the reader
                        viewReferral.UpdateReferralDetails(reader)
                    Else
                        ' No data found, set default values
                        viewReferral.SetReferralDefaultValues()
                    End If
                End Using
            End Using
        End Using
    End Sub
    Private Sub txtPatientSearch_TextChanged(sender As Object, e As EventArgs) Handles txtPatientSearch.TextChanged
        Dim filterText = txtPatientSearch.Text.Trim.ToLower

        ' Load data based on the selected tab before filtering
        LoadData(isEmployeeSelected)

        ' Get the refreshed DataTable
        Dim dt = TryCast(DataGridView1.DataSource, DataTable)

        If dt IsNot Nothing Then
            Dim dv = dt.DefaultView

            If Not String.IsNullOrEmpty(filterText) Then
                ' Apply filtering conditions based on whether we are looking for employees or students
                Dim filterConditions As New List(Of String)

                If isEmployeeSelected Then ' Filtering for employees
                    If dt.Columns.Contains("employeeID") Then filterConditions.Add($"CONVERT(employeeID, 'System.String') LIKE '%{filterText}%'")
                    If dt.Columns.Contains("eLname") Then filterConditions.Add($"eLname LIKE '%{filterText}%'")
                    If dt.Columns.Contains("eFname") Then filterConditions.Add($"eFname LIKE '%{filterText}%'")
                    If dt.Columns.Contains("eMname") Then filterConditions.Add($"eMname LIKE '%{filterText}%'")
                Else ' Filtering for students
                    If dt.Columns.Contains("studentID") Then filterConditions.Add($"CONVERT(studentID, 'System.String') LIKE '%{filterText}%'")
                    If dt.Columns.Contains("Lname") Then filterConditions.Add($"Lname LIKE '%{filterText}%'")
                    If dt.Columns.Contains("Fname") Then filterConditions.Add($"Fname LIKE '%{filterText}%'")
                    If dt.Columns.Contains("Mname") Then filterConditions.Add($"Mname LIKE '%{filterText}%'")
                End If

                ' Apply the filter to the DataView
                dv.RowFilter = String.Join(" OR ", filterConditions)
            Else
                ' Show all data when the search field is cleared
                dv.RowFilter = String.Empty
            End If

            ' Update the DataGridView with the filtered data
            DataGridView1.DataSource = dv
        Else
            MessageBox.Show("No data available to filter.")
        End If
    End Sub


    Private Sub SearchEmployee_TextChanged(sender As Object, e As EventArgs) Handles SearchEmployee.TextChanged
        Dim keyword As String = SearchEmployee.Text.Trim()

        Using conn As New MySqlConnection(connString)
            Dim query As String = "
            SELECT 
                ep.patientID AS ID, 
                ep.eLname AS Lname, 
                ep.eFname AS Fname, 
                ep.eMname AS Mname,
                ep.patientID AS EmployeePatientID,
                gs.EmployeePatientID AS GeneralSurveyID,
                c.EmployeePatientID AS ConsultationID,
                d.EmployeePatientID AS DentalID,
                r.EmployeePatientID AS ReferralID
            FROM employeeprofile ep
            LEFT JOIN generalsurvey gs ON ep.patientID = gs.EmployeePatientID
            LEFT JOIN consultation c ON ep.patientID = c.EmployeePatientID
            LEFT JOIN dental d ON ep.patientID = d.EmployeePatientID
            LEFT JOIN referral r ON ep.patientID = r.EmployeePatientID
            WHERE ep.eLname LIKE @keyword OR ep.eFname LIKE @keyword OR ep.eMname LIKE @keyword
            LIMIT 100"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@keyword", "%" & keyword & "%")
                Dim adapter As New MySqlDataAdapter(cmd)
                Dim table As New DataTable()
                adapter.Fill(table)
                DataGridView1.DataSource = table
            End Using
        End Using
    End Sub

End Class