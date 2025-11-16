Imports System.IO

Public Class TestImage

    Public Sub New(ByVal imageFile As String)

        Me.ImgName = Path.GetFileNameWithoutExtension(imageFile)

        'Clone to make sure the internal FileStream
        'used to open the file is closed. FromFile leaves the stream
        'open until the Bitmap is disposed of.
        Me.Image = Bitmap.FromFile(imageFile).Clone()

    End Sub

    Public ReadOnly Property ImgName As String
    Public ReadOnly Property Image As Bitmap

    Public Overrides Function ToString() As String
        Return Me.ImgName
    End Function

End Class
