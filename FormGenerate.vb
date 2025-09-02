Imports System.Drawing.Printing

Public Class FormGenerate
    Private WithEvents printDoc As New PrintDocument()
    Private WithEvents printPreviewDialog As New PrintPreviewDialog()

    ' Instantiate your user controls
    Private CommonCase As New CommonCase()
    Private BMI As New BMI()
    Private NoOfPatients As New NoOfPatients()
    Private Dental As New Dental()
    Private Meds As New Meds()

    Private Sub FormGenerate_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Add TabPages to the TabControl
        AddTabPages()

        ViewGenerateControl.SelectedIndex = 0 ' This will select TabPage1
        ViewGenerateControl.DrawMode = TabDrawMode.OwnerDrawFixed
        ViewGenerateControl.Invalidate()
    End Sub

    Private Sub AddTabPages()
        ' Clear existing tabs if any
        ViewGenerateControl.TabPages.Clear()

        ' Add each TabPage and place the corresponding user control inside
        AddTabPage("Common Case", CommonCase)
        AddTabPage("BMI", BMI)
        AddTabPage("Number of Patients", NoOfPatients)
        AddTabPage("Dental", Dental)
        AddTabPage("Inventory", Meds)
    End Sub

    Private Sub AddTabPage(title As String, userControl As UserControl)
        ' Create a new TabPage
        Dim tabPage As New TabPage(title)

        ' Add the user control to the TabPage
        userControl.Dock = DockStyle.Fill
        tabPage.Controls.Add(userControl)

        ' Add the TabPage to the TabControl
        ViewGenerateControl.TabPages.Add(tabPage)
    End Sub

    Private Sub ViewGenerateControl_DrawItem(sender As Object, e As DrawItemEventArgs) Handles ViewGenerateControl.DrawItem
        ' Get the selected tab index
        Dim selectedIndex As Integer = e.Index

        ' Define the color for the selected tab and the unselected tab
        Dim selectedColor As Brush = New SolidBrush(Color.FromArgb(1, 53, 111)) ' Background color for selected tab
        Dim unselectedColor As Brush = New SolidBrush(Color.White) ' Background color for unselected tab
        Dim selectedTextColor As Brush = New SolidBrush(Color.White) ' Text color for selected tab
        Dim unselectedTextColor As Brush = New SolidBrush(Color.Black) ' Text color for unselected tabZz

        ' Check if the current tab is selected
        If selectedIndex = ViewGenerateControl.SelectedIndex Then
            ' Highlight the selected tab with a custom background color and white text
            e.Graphics.FillRectangle(selectedColor, e.Bounds)
            e.Graphics.DrawString(ViewGenerateControl.TabPages(selectedIndex).Text, e.Font, selectedTextColor, e.Bounds.X + 10, e.Bounds.Y + 5)
        Else
            ' Fill unselected tabs with the default background color and black text
            e.Graphics.FillRectangle(unselectedColor, e.Bounds)
            e.Graphics.DrawString(ViewGenerateControl.TabPages(selectedIndex).Text, e.Font, unselectedTextColor, e.Bounds.X + 10, e.Bounds.Y + 5)
        End If
    End Sub

    Private Sub ViewGenerateControl_EnabledChanged(sender As Object, e As EventArgs) Handles ViewGenerateControl.EnabledChanged
        ' Ensure the DrawMode is set correctly when enabled
        ViewGenerateControl.DrawMode = TabDrawMode.OwnerDrawFixed
    End Sub
    Private Sub TabControl1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ViewGenerateControl.SelectedIndexChanged
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs)
        ' Set up the print preview dialog and document
        printDoc.DefaultPageSettings.Landscape = False  ' Set orientation as needed
        AddHandler printDoc.PrintPage, AddressOf PrintDoc_PrintPage

        ' Show the print preview dialog
        printPreviewDialog.Document = printDoc
        printPreviewDialog.ShowDialog
    End Sub

    ' Handle the PrintPage event
    Private Sub PrintDoc_PrintPage(sender As Object, e As PrintPageEventArgs)
        ' Get the selected tab's panel (user control)
        Dim currentTabPage As TabPage = ViewGenerateControl.SelectedTab
        Dim userControl As UserControl = CType(currentTabPage.Controls(0), UserControl)

        ' Create a Bitmap to capture the user control's graphics
        Dim bmp As New Bitmap(userControl.Width, userControl.Height)
        userControl.DrawToBitmap(bmp, New Rectangle(0, 0, userControl.Width, userControl.Height))

        ' Draw the captured image to the print page
        e.Graphics.DrawImage(bmp, e.MarginBounds)
    End Sub


End Class
