Imports System.Drawing
Imports System.Windows.Forms
Imports System.ComponentModel ' Added this import for the ToolboxItem attribute

<ToolboxItem(True)> Public Class MyGroupBox
    Inherits GroupBox

    Private _borderColor As Color = Color.Gray
    Private _borderThickness As Integer = 1

    ' Use the "Shadows" keyword to indicate that this Click event
    ' is intended to hide the base class's Click event.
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

    Protected Overrides Sub OnPaint(ByVal e As PaintEventArgs)
        ' Draw the background of the entire GroupBox first
        e.Graphics.FillRectangle(New SolidBrush(Me.BackColor), Me.ClientRectangle)

        Dim tSize As Size = TextRenderer.MeasureText(Me.Text, Me.Font)

        Dim borderRect As New Rectangle(Me.ClientRectangle.X, Me.ClientRectangle.Y + (tSize.Height / 2), Me.ClientRectangle.Width - 1, Me.ClientRectangle.Height - (tSize.Height / 2) - 1)

        Dim textRect As New Rectangle( _
            Me.ClientRectangle.X + 6, _
            Me.ClientRectangle.Y, _
            tSize.Width, _
            tSize.Height _
        )

        Using borderPen As New Pen(Me._borderColor, Me._borderThickness)
            e.Graphics.DrawRectangle(borderPen, borderRect)
        End Using

        e.Graphics.DrawString(Me.Text, Me.Font, New SolidBrush(Me.ForeColor), textRect.Location)
    End Sub

    Protected Overrides Sub OnClick(ByVal e As EventArgs)
        ' Raise the custom Click event for the entire GroupBox area.
        MyBase.OnClick(e)
        RaiseEvent Click(Me, e)
    End Sub

End Class
