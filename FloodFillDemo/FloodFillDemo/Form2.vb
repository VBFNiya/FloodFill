Public Class Form2
    Private Sub ColorSelector1_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub ColorSelector1_ColorSelected(sender As Object, e As ColorSelectedEventArgs)
        Me.BackColor = e.Color
    End Sub

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ColorSelector1.SelectedIndex = 3
    End Sub
End Class