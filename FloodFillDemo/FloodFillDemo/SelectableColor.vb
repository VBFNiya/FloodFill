Public Class SelectableColor

    Public Sub New(ByVal R As Byte, ByVal G As Byte, ByVal B As Byte)
        Me.Color = Color.FromArgb(R, G, B)
    End Sub

    Public ReadOnly Property Color As Color

    Public Overrides Function ToString() As String
        Return $"RGB({Me.Color.R.ToString}, {Me.Color.G.ToString}, {Me.Color.B.ToString})"
    End Function

End Class
