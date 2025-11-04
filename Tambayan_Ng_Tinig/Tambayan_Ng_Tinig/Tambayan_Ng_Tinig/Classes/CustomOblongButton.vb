'19 Aug 2025
'Created By Sancho
'Customized Oblong Button, kasi need sundin yung concept ng system aspossible hwahawhwahhaw
Imports System.Drawing
Imports System.Windows.Forms
Imports System.ComponentModel
Imports System.Drawing.Drawing2D

<ToolboxItem(True)> Public Class CustomOblongButton
    Inherits Button

    Private _borderColor As Color = Color.Black
    Private _borderThickness As Integer = 2
    Private buttonPressed As Boolean = False

    <Category("Appearance"), Description("The color of the button's border.")> Public Property BorderColor() As Color
        Get
            Return _borderColor
        End Get
        Set(ByVal value As Color)
            _borderColor = value
            Me.Invalidate()
        End Set
    End Property

    <Category("Appearance"), Description("The thickness of the button's border.")> Public Property BorderThickness() As Integer
        Get
            Return _borderThickness
        End Get
        Set(ByVal value As Integer)
            If value >= 0 Then
                _borderThickness = value
                Me.Invalidate()
            End If
        End Set
    End Property

    Protected Overrides Sub OnPaint(ByVal e As PaintEventArgs)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias

        Dim offset As Integer = 0
        Dim innerOffset As Integer = 0
        If buttonPressed Then
            offset = 1
            innerOffset = -1 ' Negative offset to "zoom in"
        End If

        ' Main button rectangle
        Dim rect As New Rectangle(offset, offset, Me.Width - 1 - (offset * 2), Me.Height - 1 - (offset * 2))
        Dim borderRadius As Integer = Me.Height / 2
        Dim path As New GraphicsPath()
        path.AddArc(rect.Left, rect.Top, borderRadius * 2, rect.Height, 90, 180)
        path.AddArc(rect.Right - borderRadius * 2, rect.Top, borderRadius * 2, rect.Height, 270, 180)
        path.CloseFigure()

        Me.Region = New Region(path)

        ' Draw the main button's background and border
        Using backBrush As New SolidBrush(Me.BackColor)
            e.Graphics.FillPath(backBrush, path)
        End Using

        Using borderPen As New Pen(_borderColor, _borderThickness)
            e.Graphics.DrawPath(borderPen, path)
        End Using

        ' Draw the inner content (text and image) with the "zoom in" effect
        Dim sf As New StringFormat()
        sf.Alignment = StringAlignment.Center
        sf.LineAlignment = StringAlignment.Center

        Using textBrush As New SolidBrush(Me.ForeColor)
            Dim textRect As New Rectangle(innerOffset, innerOffset, Me.Width - (innerOffset * 2), Me.Height - (innerOffset * 2))
            e.Graphics.DrawString(Me.Text, Me.Font, textBrush, textRect, sf)
        End Using

        ' Draw the shadow on the edge
        If buttonPressed Then
            Using shadowPen As New Pen(Color.FromArgb(100, Color.Black), 2)
                e.Graphics.DrawPath(shadowPen, path)
            End Using
        End If
    End Sub

    Protected Overrides Sub OnMouseDown(ByVal e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        buttonPressed = True
        Me.Invalidate()
    End Sub

    Protected Overrides Sub OnMouseUp(ByVal e As MouseEventArgs)
        MyBase.OnMouseUp(e)
        buttonPressed = False
        Me.Invalidate()
    End Sub

    Protected Overrides Sub OnMouseEnter(ByVal e As EventArgs)
        MyBase.OnMouseEnter(e)
        Me.Cursor = Cursors.Hand
    End Sub

    Protected Overrides Sub OnMouseLeave(ByVal e As EventArgs)
        MyBase.OnMouseLeave(e)
        buttonPressed = False ' Reset state if mouse leaves while pressed
        Me.Invalidate()
    End Sub

    Protected Overrides Sub OnResize(ByVal EventArgs As EventArgs)
        MyBase.OnResize(EventArgs)
        Me.Invalidate()
    End Sub
End Class