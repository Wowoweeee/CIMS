Imports System.Drawing.Printing

Public Class FormSchool
    ' Declare the user controls
    Private Services As New Services()
    Private Accomplishment As New Accomplishment()
    Private RecCha As New RecCha()
    Private HNP As New HNP()

    ' Declare the PrintDocument
    Private WithEvents printDoc As New PrintDocument()

    ' Handle the TabControl's SelectedIndexChanged event
    Private Sub ViewSchoolControl_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ViewSchoolControl.SelectedIndexChanged
        ' Clear the current user control from all TabPages
        For Each tabPage As TabPage In ViewSchoolControl.TabPages
            tabPage.Controls.Clear()
        Next

        ' Add the corresponding user control to the selected TabPage
        Select Case ViewSchoolControl.SelectedIndex
            Case 0 ' First tab (Services)
                TabPage1.Controls.Add(Services)
            Case 1 ' Second tab (Accomplishment)
                TabPage2.Controls.Add(Accomplishment)
            Case 2 ' Third tab (RecCha)
                TabPage3.Controls.Add(RecCha)
            Case 3 ' Fourth tab (HNP)
                TabPage4.Controls.Add(HNP)
        End Select
    End Sub


    Private Sub ViewSchoolControl_DrawItem(sender As Object, e As DrawItemEventArgs) Handles ViewSchoolControl.DrawItem
        ' Get the selected tab index
        Dim selectedIndex As Integer = e.Index

        ' Define the color for the selected tab and the unselected tab
        Dim selectedColor As Brush = New SolidBrush(Color.FromArgb(1, 53, 111)) ' Background color for selected tab
        Dim unselectedColor As Brush = New SolidBrush(Color.White) ' Background color for unselected tab
        Dim selectedTextColor As Brush = New SolidBrush(Color.White) ' Text color for selected tab
        Dim unselectedTextColor As Brush = New SolidBrush(Color.Black) ' Text color for unselected tabZz

        ' Check if the current tab is selected
        If selectedIndex = ViewSchoolControl.SelectedIndex Then
            ' Highlight the selected tab with a custom background color and white text
            e.Graphics.FillRectangle(selectedColor, e.Bounds)
            e.Graphics.DrawString(ViewSchoolControl.TabPages(selectedIndex).Text, e.Font, selectedTextColor, e.Bounds.X + 10, e.Bounds.Y + 5)
        Else
            ' Fill unselected tabs with the default background color and black text
            e.Graphics.FillRectangle(unselectedColor, e.Bounds)
            e.Graphics.DrawString(ViewSchoolControl.TabPages(selectedIndex).Text, e.Font, unselectedTextColor, e.Bounds.X + 10, e.Bounds.Y + 5)
        End If
    End Sub

    Private Sub ViewSchoolControl_EnabledChanged(sender As Object, e As EventArgs) Handles ViewSchoolControl.EnabledChanged
        ' Ensure the DrawMode is set correctly when enabled
        ViewSchoolControl.DrawMode = TabDrawMode.OwnerDrawFixed
    End Sub

    Private Sub FormSchool_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Add the Services control to the first tab (TabPage1) by default
        TabPage1.Controls.Add(Services)

        ViewSchoolControl.SelectedIndex = 0 ' This will select TabPage1
        ViewSchoolControl.DrawMode = TabDrawMode.OwnerDrawFixed
        ViewSchoolControl.Invalidate()
    End Sub

    ' Print button click event
    Private Sub btn_Print_Click(sender As Object, e As EventArgs)
        ' Show the print preview
        Dim printPreviewDialog As New PrintPreviewDialog
        printPreviewDialog.Document = printDoc
        printPreviewDialog.ShowDialog
    End Sub

    ' PrintPage event for the PrintDocument
    Private Sub printDoc_PrintPage(sender As Object, e As PrintPageEventArgs) Handles printDoc.PrintPage
        ' Get the active TabPage based on the selected index
        Dim activeTab As TabPage = ViewSchoolControl.SelectedTab

        ' Find the Panel inside the active TabPage (for example, Panel2)
        Dim panelToPrint As Panel = Nothing

        ' Depending on the active tab, we will find the appropriate panel to print
        Select Case ViewSchoolControl.SelectedIndex
            Case 0 ' Services
                panelToPrint = Services.Controls.OfType(Of Panel)().FirstOrDefault()
            Case 1 ' Accomplishment
                panelToPrint = Accomplishment.Controls.OfType(Of Panel)().FirstOrDefault()
            Case 2 ' RecCha
                panelToPrint = RecCha.Controls.OfType(Of Panel)().FirstOrDefault()
            Case 3 ' HNP
                panelToPrint = HNP.Controls.OfType(Of Panel)().FirstOrDefault()
        End Select

        ' Check if the panel exists and paint it onto the print document
        If panelToPrint IsNot Nothing Then
            ' Create a bitmap to render the panel
            Dim panelBitmap As New Bitmap(panelToPrint.Width, panelToPrint.Height)
            panelToPrint.DrawToBitmap(panelBitmap, New Rectangle(0, 0, panelToPrint.Width, panelToPrint.Height))

            ' Draw the panel bitmap onto the print document
            e.Graphics.DrawImage(panelBitmap, 0, 0)
        End If
    End Sub

    Private Sub TabPage3_Click(sender As Object, e As EventArgs) Handles TabPage3.Click

    End Sub
End Class
