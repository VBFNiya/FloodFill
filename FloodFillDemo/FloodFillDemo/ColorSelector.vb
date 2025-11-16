Imports System.Collections.ObjectModel
Imports System.ComponentModel
Imports System.Net.Security

Public Class ColorSelector
    Inherits Control

    Public Event ColorSelected(sender As Object, e As ColorSelectedEventArgs)

    Private Const LEFT_TOP_MARGIN As Integer = 15
    Private Const BOX_WIDTH As Integer = 20
    Private Const BOX_HEIGHT As Integer = 20

    Private _colors As New ColorCollection

    Private _defaultColors As Color()

    Private _colorBoxes As ColorBox()

    Private _selectedColorBox As ColorBox

    Public Sub New()

        _defaultColors = New Color() {
            Color.FromArgb(255, 255, 255),
            Color.FromArgb(0, 0, 0),
            Color.FromArgb(255, 255, 0),
            Color.FromArgb(255, 0, 255),
            Color.FromArgb(0, 255, 255),
            Color.FromArgb(255, 0, 0),
            Color.FromArgb(0, 255, 0),
            Color.FromArgb(0, 0, 255)
}

        Me.CreateColorBoxes()
        Me.DoubleBuffered = True

        AddHandler _colors.CollectionChanged, AddressOf OnColorsCollectionChanged
    End Sub

    <DesignerSerializationVisibility(False)>
    <Browsable(False)>
    Public Property SelectedIndex As Integer
        Get
            If _selectedColorBox IsNot Nothing AndAlso _colorBoxes IsNot Nothing Then
                For i = 0 To _colorBoxes.Length
                    If _colorBoxes(i) Is _selectedColorBox Then Return i
                Next
            End If

            Return -1
        End Get
        Set(value As Integer)
            If value < 0 Then
                _selectedColorBox = Nothing
            Else
                _selectedColorBox = _colorBoxes(value)
            End If
        End Set
    End Property

    <Browsable(False)>
    Public ReadOnly Property SelectedColor As Color
        Get
            Return If(_selectedColorBox Is Nothing, Color.Empty, _selectedColorBox.Color)
        End Get
    End Property

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Content)>
    Public ReadOnly Property Colors As ColorCollection
        Get
            Return _colors
        End Get
    End Property
    Protected Overrides Sub OnMouseClick(e As MouseEventArgs)
        MyBase.OnMouseClick(e)

        Dim previousSelectedColor As Color = Me.SelectedColor

        For Each cb In _colorBoxes
            If cb.Rect.Contains(e.Location) Then
                _selectedColorBox = cb

                If previousSelectedColor <> _selectedColorBox.Color Then
                    RaiseEvent ColorSelected(Me, New ColorSelectedEventArgs(_selectedColorBox.Color))
                End If

                Me.Refresh()
                Return
            End If
        Next
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)

        Me.ArrangeColorBoxes()

        For Each cb In _colorBoxes
            Using b As New SolidBrush(cb.Color)
                e.Graphics.FillRectangle(b, cb.Rect)
            End Using

            ControlPaint.DrawBorder(e.Graphics, cb.Rect, Color.Black, ButtonBorderStyle.Solid)

            If cb Is _selectedColorBox Then
                ControlPaint.DrawBorder(e.Graphics, Rectangle.Inflate(cb.Rect, 5, 5), Color.Blue, ButtonBorderStyle.Solid)
                ControlPaint.DrawBorder(e.Graphics, Rectangle.Inflate(cb.Rect, 6, 6), Color.Blue, ButtonBorderStyle.Solid)
            End If

        Next

        ControlPaint.DrawBorder(e.Graphics, Me.ClientRectangle, Color.Black, ButtonBorderStyle.Outset)
    End Sub
    Private Sub ArrangeColorBoxes()

        Dim curX As Integer = LEFT_TOP_MARGIN
        Dim curY As Integer = LEFT_TOP_MARGIN

        For Each cb In _colorBoxes
            cb.Rect = New Rectangle(curX, curY, BOX_WIDTH, BOX_HEIGHT)

            curX += BOX_WIDTH + LEFT_TOP_MARGIN

            If curX + BOX_WIDTH > Me.Width Then
                curX = LEFT_TOP_MARGIN
                curY += BOX_HEIGHT + LEFT_TOP_MARGIN
            End If
        Next
    End Sub

    Private Sub CreateColorBoxes()
        Dim cb As New List(Of ColorBox)

        For Each c As Color In _defaultColors.Concat(Me.Colors)
            cb.Add(New ColorBox(c, New Rectangle(0, 0, 0, 0)))
        Next

        _colorBoxes = cb.ToArray()
    End Sub
    Private Sub OnColorsCollectionChanged(sender As Object, e As EventArgs)
        CreateColorBoxes()
        Me.Refresh()
    End Sub
End Class

Partial Public Class ColorSelector
    Private Class ColorBox
        Public Sub New(ByVal c As Color, ByVal rect As Rectangle)
            Me.Rect = rect
            Me.Color = c
        End Sub

        Public Property Rect As Rectangle
        Public ReadOnly Property Color As Color
    End Class
End Class

Public Class ColorSelectedEventArgs
    Inherits EventArgs

    Public ReadOnly Property Color As Color

    Public Sub New(ByVal color As Color)
        Me.Color = color
    End Sub
End Class

Public Class ColorCollection
    Inherits Collection(Of Color)

    Public Event CollectionChanged As EventHandler

    Protected Overrides Sub InsertItem(index As Integer, item As Color)
        MyBase.InsertItem(index, item)
        RaiseEvent CollectionChanged(Me, EventArgs.Empty)
    End Sub

    Protected Overrides Sub RemoveItem(index As Integer)
        MyBase.RemoveItem(index)
        RaiseEvent CollectionChanged(Me, EventArgs.Empty)
    End Sub

    Protected Overrides Sub SetItem(index As Integer, item As Color)
        MyBase.SetItem(index, item)
        RaiseEvent CollectionChanged(Me, EventArgs.Empty)
    End Sub

    Protected Overrides Sub ClearItems()
        MyBase.ClearItems()
        RaiseEvent CollectionChanged(Me, EventArgs.Empty)
    End Sub
End Class


