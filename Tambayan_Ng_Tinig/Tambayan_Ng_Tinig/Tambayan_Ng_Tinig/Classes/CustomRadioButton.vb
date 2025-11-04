Imports System.Windows.Forms
Imports System.Drawing
Imports System.Drawing.Drawing2D

Public Class CustomRadioButton
    Inherits RadioButton

    Private _circleSize As Integer = 15
    Private _checkedColor As Color = Color.Black

    Public Property CircleSize() As Integer
        Get
            Return _circleSize
        End Get
        Set(ByVal value As Integer)
            _circleSize = If(value > 0, value, 15)
            Me.Invalidate()
        End Set
    End Property

    Public Property CheckedColor() As Color
        Get
            Return _checkedColor
        End Get
        Set(ByVal value As Color)
            _checkedColor = value
            Me.Invalidate()
        End Set
    End Property

    Protected Overrides Sub OnPaint(ByVal e As PaintEventArgs)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        MyBase.OnPaintBackground(e)

        Dim yPos As Integer = (Me.Height - _circleSize) \ 2

        Using pen As New Pen(Me.ForeColor, 2)
            e.Graphics.DrawEllipse(pen, 1, yPos, _circleSize, _circleSize)
        End Using

        If Me.Checked Then
            Using brush As New SolidBrush(_checkedColor)
                Dim checkSize As Integer = _circleSize - 6
                Dim checkYPos As Integer = (Me.Height - checkSize) \ 2
                e.Graphics.FillEllipse(brush, 4, checkYPos, checkSize, checkSize)
            End Using
        End If

        Dim textXPos As Integer = _circleSize + 6
        Dim textRect As New Rectangle(textXPos, 0, Me.Width - textXPos, Me.Height)
        TextRenderer.DrawText(e.Graphics, Me.Text, Me.Font, textRect, Me.ForeColor, TextFormatFlags.VerticalCenter)
    End Sub

    Protected Overrides Sub SetBoundsCore(ByVal x As Integer, ByVal y As Integer, ByVal width As Integer, ByVal height As Integer, ByVal specified As BoundsSpecified)
        ' Calculate the preferred size based on the circle and text.
        Dim textSize As Size = TextRenderer.MeasureText(Me.Text, Me.Font)
        Dim requiredWidth As Integer = _circleSize + 6 + textSize.Width
        Dim requiredHeight As Integer = Math.Max(_circleSize + 2, textSize.Height)

        ' Apply the calculated size, ensuring we don't go smaller than required.
        MyBase.SetBoundsCore(x, y, Math.Max(width, requiredWidth), Math.Max(height, requiredHeight), specified)
    End Sub

End Class