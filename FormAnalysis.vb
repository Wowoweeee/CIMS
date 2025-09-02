Imports System.Drawing.Printing

Public Class FormAnalysis



    Sub childform(ByVal form As Form)

    End Sub


    Private WithEvents printDoc As New PrintDocument()
    Private WithEvents printPreviewDialog As New PrintPreviewDialog()

    ' Instantiate your user controls
    Private CommonCase As New AnalysisCommonCase()
    Private BMI As New AnalysisBMI()
    Private Dental As New AnalysisDental()
    Private Meds As New AnalysisMeds()
    Private Inventory As New AnalysisInventory()


    Private Sub FormGenerate_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        AddTabPages()
        ViewGenerateControl.SelectedIndex = 0 ' This will select TabPage1
        ViewGenerateControl.DrawMode = TabDrawMode.OwnerDrawFixed
        ViewGenerateControl.Invalidate()
    End Sub

    Private Sub AddTabPages()
        ViewGenerateControl.TabPages.Clear()
        AddTabPage("Common Case", CommonCase)
        AddTabPage("BMI", BMI)
        AddTabPage("Dental", Dental)
        AddTabPage("Medications", Meds)
        AddTabPage("Inventory", Inventory)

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

    Private Sub AddTabPage(title As String, userControl As UserControl)
        Dim tabPage As New TabPage(title)
        userControl.Dock = DockStyle.Fill
        tabPage.Controls.Add(userControl)
        ViewGenerateControl.TabPages.Add(tabPage)
    End Sub

    Private Sub TabControl1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ViewGenerateControl.SelectedIndexChanged
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        printDoc.DefaultPageSettings.Landscape = False
        AddHandler printDoc.PrintPage, AddressOf Me.PrintDoc_PrintPage
        printPreviewDialog.Document = printDoc
        printPreviewDialog.ShowDialog()
    End Sub
    Private Sub PrintDoc_PrintPage(sender As Object, e As PrintPageEventArgs)
        Dim currentTabPage As TabPage = ViewGenerateControl.SelectedTab
        Dim userControl As UserControl = CType(currentTabPage.Controls(0), UserControl)
        Dim bmp As New Bitmap(userControl.Width, userControl.Height)
        userControl.DrawToBitmap(bmp, New Rectangle(0, 0, userControl.Width, userControl.Height))
        e.Graphics.DrawImage(bmp, e.MarginBounds)
    End Sub

End Class
