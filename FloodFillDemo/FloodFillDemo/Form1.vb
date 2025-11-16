Imports System.IO

Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cmbImages.Items.AddRange(
                (From f In IO.Directory.GetFiles(Path.Combine(Application.StartupPath, "DemoImages"))
                 Select New TestImage(f)).ToArray)


        If cmbImages.Items.Count > 0 Then cmbImages.SelectedIndex = 0

    End Sub

    Private Sub cmbImages_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbImages.SelectedIndexChanged
        pboxMain.Image = DirectCast(cmbImages.SelectedItem, TestImage).Image.Clone()
    End Sub


    Private Sub PictureBox1_Resize(sender As Object, e As EventArgs) Handles pboxMain.Resize
        Dim titleBarHeight = Me.Height - Me.ClientSize.Height
        Dim x = Me.Width - Me.ClientSize.Width
        Dim margin As Integer = 10

        Me.Height = pboxMain.Top + pboxMain.Height + titleBarHeight + margin
        Me.Width = pboxMain.Left + pboxMain.Width + x + margin


    End Sub

    Private Sub pboxMain_MouseUp(sender As Object, e As MouseEventArgs) Handles pboxMain.MouseUp

        'Flood fill from the point where the mouse was clicked.
        Gfxfast.FloodFill(pboxMain.Image, e.X, e.Y, ColorSelector1.SelectedColor)

        pboxMain.Refresh()
    End Sub

End Class
