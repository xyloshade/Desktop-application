Imports System.Drawing
Imports System.Windows.Forms
Imports System.Drawing.Drawing2D

Public Class CustomCheckBox
    Inherits Control

    Private _checked As Boolean = False
    Private _checkColor As Color = Color.Green

    <System.ComponentModel.DefaultValue(False)> _
    Public Property Checked() As Boolean
        Get
            Return _checked
        End Get
        Set(ByVal value As Boolean)
            If _checked <> value Then
                _checked = value
                Me.Invalidate()
                OnCheckedChanged(EventArgs.Empty)
            End If
        End Set
    End Property

    <System.ComponentModel.Category("Appearance")> _
    <System.ComponentModel.Description("Gets or sets the color of the checkmark.")> _
    Public Property CheckColor() As Color
        Get
            Return _checkColor
        End Get
        Set(ByVal value As Color)
            If _checkColor <> value Then
                _checkColor = value
                Me.Invalidate()
            End If
        End Set
    End Property

    Public Event CheckedChanged As EventHandler

    Protected Overridable Sub OnCheckedChanged(ByVal e As EventArgs)
        RaiseEvent CheckedChanged(Me, e)
    End Sub

    Protected Overrides Sub OnMouseUp(ByVal e As MouseEventArgs)
        MyBase.OnMouseUp(e)
        If Me.ClientRectangle.Contains(e.Location) Then
            Me.Checked = Not Me.Checked
        End If
    End Sub

    Protected Overrides Sub OnPaintBackground(ByVal pevent As PaintEventArgs)
        MyBase.OnPaintBackground(pevent)
        If Me.BackColor = Color.Transparent Then
            If Me.Parent IsNot Nothing Then
                Dim parentGraphics As Graphics = pevent.Graphics
                pevent.Graphics.SetClip(pevent.ClipRectangle)
                pevent.Graphics.TranslateTransform(-Me.Left, -Me.Top)
                Using bmp As New Bitmap(Me.Parent.Width, Me.Parent.Height)
                    Me.Parent.DrawToBitmap(bmp, New Rectangle(0, 0, Me.Parent.Width, Me.Parent.Height))
                    pevent.Graphics.DrawImage(bmp, New Rectangle(0, 0, Me.Parent.Width, Me.Parent.Height))
                End Using
                pevent.Graphics.TranslateTransform(Me.Left, Me.Top)
            End If
        Else
            Using brush As New SolidBrush(Me.BackColor)
                pevent.Graphics.FillRectangle(brush, Me.ClientRectangle)
            End Using
        End If
    End Sub

    Public Sub New()
        Me.SetStyle(ControlStyles.ResizeRedraw, True)
        Me.SetStyle(ControlStyles.DoubleBuffer, True)
        Me.SetStyle(ControlStyles.UserPaint, True)
        Me.SetStyle(ControlStyles.AllPaintingInWmPaint, True)
        Me.SetStyle(ControlStyles.SupportsTransparentBackColor, True)

        Me.BackColor = Color.Transparent
        Me.ForeColor = Color.Black
        Me.Font = New Font("Arial", 10, FontStyle.Bold)
        Me.Size = New Size(120, 25)
    End Sub

    Protected Overrides Sub OnPaint(ByVal e As PaintEventArgs)
        MyBase.OnPaint(e)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

        Dim boxSize As Integer = Me.Height - 4
        If boxSize <= 0 Then boxSize = 1
        Dim boxRect As New Rectangle(2, 2, boxSize, boxSize)

        Using boxPen As New Pen(Color.Black, 1)
            g.DrawRectangle(boxPen, boxRect)
        End Using

        If Me.Checked Then
            Using checkPen As New Pen(Me.CheckColor, 2)
                Dim p1 As New Point(boxRect.Left + boxRect.Width \ 6, boxRect.Top + boxRect.Height \ 2)
                Dim p2 As New Point(boxRect.Left + boxRect.Width \ 2, boxRect.Bottom - boxRect.Height \ 4)
                Dim p3 As New Point(boxRect.Right - boxRect.Width \ 6, boxRect.Top + boxRect.Height \ 4)

                g.DrawLine(checkPen, p1, p2)
                g.DrawLine(checkPen, p2, p3)
            End Using
        End If

        ' Corrected text alignment using TextRenderer
        Dim textRect As New Rectangle(boxRect.Right + 8, 0, Me.Width - boxRect.Right - 8, Me.Height)
        Dim formatFlags As TextFormatFlags = TextFormatFlags.VerticalCenter Or TextFormatFlags.Left Or TextFormatFlags.WordEllipsis Or TextFormatFlags.NoPadding
        TextRenderer.DrawText(e.Graphics, Me.Text, Me.Font, textRect, Me.ForeColor, formatFlags)
    End Sub

    Public Overrides Function GetPreferredSize(ByVal proposedSize As Size) As Size
        Dim textSize As SizeF = TextRenderer.MeasureText(Me.Text, Me.Font)
        Dim minBoxSize As Integer = 20
        Dim desiredHeight As Integer = If(proposedSize.Height > minBoxSize, proposedSize.Height, minBoxSize)
        Dim desiredWidth As Integer = desiredHeight + 8 + CInt(textSize.Width) + 8

        Return New Size(desiredWidth, desiredHeight)
    End Function

    <System.ComponentModel.Browsable(True)> _
    <System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Always)> _
    Public Overrides Property Text() As String
        Get
            Return MyBase.Text
        End Get
        Set(ByVal value As String)
            MyBase.Text = value
            Me.Invalidate()
        End Set
    End Property

End Class