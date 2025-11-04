Imports System.Drawing
Imports System.Windows.Forms
Imports System.ComponentModel
Imports System.Drawing.Drawing2D

<ToolboxItem(True)> Public Class MyGroupBoxWithCornerRadius
    Inherits GroupBox

    Private _borderColor As Color = Color.Gray
    Private _borderThickness As Integer = 1
    Private _cornerRadius As Integer = 0 ' Set default CornerRadius to 0 as requested

    Public Shadows Event Click(ByVal sender As Object, ByVal e As EventArgs)

    Public Property BorderColor() As Color
        Get
            Return _borderColor
        End Get
        Set(ByVal value As Color)
            _borderColor = value
            Me.Invalidate()
        End Set
    End Property

    Public Property BorderThickness() As Integer
        Get
            Return _borderThickness
        End Get
        Set(ByVal value As Integer)
            _borderThickness = value
            Me.Invalidate()
        End Set
    End Property

    Public Property CornerRadius() As Integer
        Get
            Return _cornerRadius
        End Get
        Set(ByVal value As Integer)
            _cornerRadius = value
            Me.Invalidate()
        End Set
    End Property

    ' Use this constructor to set the control's drawing style
    Public Sub New()
        Me.SetStyle(ControlStyles.AllPaintingInWmPaint Or _
                    ControlStyles.UserPaint Or _
                    ControlStyles.OptimizedDoubleBuffer Or _
                    ControlStyles.ResizeRedraw, True)
    End Sub

    Protected Overrides Sub OnPaint(ByVal e As PaintEventArgs)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias

        ' Clear the entire canvas with the parent's background color
        e.Graphics.Clear(Me.Parent.BackColor)

        ' Get the size of the text
        Dim tSize As Size = TextRenderer.MeasureText(Me.Text, Me.Font)

        ' The main rectangle for the rounded shape, offset by half the border thickness
        ' to prevent clipping and ensure the border is fully visible.
        Dim rect As New Rectangle( _
            CInt(Me.ClientRectangle.X + Me._borderThickness / 2), _
            CInt(Me.ClientRectangle.Y + (tSize.Height / 2) + Me._borderThickness / 2), _
            CInt(Me.ClientRectangle.Width - Me._borderThickness - 1), _
            CInt(Me.ClientRectangle.Height - (tSize.Height / 2) - Me._borderThickness - 1) _
        )

        ' Ensure corner radius doesn't exceed half the control's height or width
        Dim actualRadius As Integer = Me.CornerRadius
        If actualRadius > rect.Height / 2 Then
            actualRadius = rect.Height / 2
        End If
        If actualRadius > rect.Width / 2 Then
            actualRadius = rect.Width / 2
        End If

        ' Use a single GraphicsPath for both the background fill and the border
        Using borderPath As GraphicsPath = GetRoundedRect(rect, actualRadius)
            ' Fill the path with the groupbox's BackColor. This is the fix.
            Using fillBrush As New SolidBrush(Me.BackColor)
                e.Graphics.FillPath(fillBrush, borderPath)
            End Using

            ' Draw the border on top of the filled area
            Using borderPen As New Pen(Me._borderColor, Me._borderThickness)
                e.Graphics.DrawPath(borderPen, borderPath)
            End Using
        End Using

        ' Draw the text on top
        Dim textRect As New Rectangle( _
            CInt(Me.ClientRectangle.X + 6), _
            CInt(Me.ClientRectangle.Y), _
            tSize.Width, _
            tSize.Height _
        )
        e.Graphics.DrawString(Me.Text, Me.Font, New SolidBrush(Me.ForeColor), textRect.Location)
    End Sub

    Private Function GetRoundedRect(ByVal rect As Rectangle, ByVal radius As Integer) As GraphicsPath
        ' Handle the case where the radius is 0
        If radius = 0 Then
            Dim nonRoundedPath As New GraphicsPath()
            nonRoundedPath.AddRectangle(rect)
            Return nonRoundedPath
        End If

        Dim path As New GraphicsPath()
        Dim d As Integer = radius * 2

        path.StartFigure()
        path.AddArc(New Rectangle(rect.X, rect.Y, d, d), 180, 90)
        path.AddLine(rect.X + radius, rect.Y, rect.X + rect.Width - radius, rect.Y)
        path.AddArc(New Rectangle(rect.X + rect.Width - d, rect.Y, d, d), 270, 90)
        path.AddLine(rect.X + rect.Width, rect.Y + radius, rect.X + rect.Width, rect.Y + rect.Height - radius)
        path.AddArc(New Rectangle(rect.X + rect.Width - d, rect.Y + rect.Height - d, d, d), 0, 90)
        path.AddLine(rect.X + rect.Width - radius, rect.Y + rect.Height, rect.X + radius, rect.Y + rect.Height)
        path.AddArc(New Rectangle(rect.X, rect.Y + rect.Height - d, d, d), 90, 90)
        path.AddLine(rect.X, rect.Y + rect.Height - radius, rect.X, rect.Y + radius)
        path.CloseFigure()

        Return path
    End Function

    Protected Overrides Sub OnClick(ByVal e As EventArgs)
        MyBase.OnClick(e)
        RaiseEvent Click(Me, e)
    End Sub
End Class
