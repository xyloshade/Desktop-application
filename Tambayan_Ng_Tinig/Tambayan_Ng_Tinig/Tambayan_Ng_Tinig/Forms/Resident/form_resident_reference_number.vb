Imports System.Windows.Forms
Imports System.Data.Odbc
Imports System.Text
Imports System.Drawing
Imports System.Runtime.InteropServices

Public Class form_resident_reference_number

    ' This is the missing property. It holds a reference to the main form.
    Private _mainResidentForm As form_resident

    ' A public property to expose the private variable with Get and Set blocks
    Public Property MainResidentForm() As form_resident
        Get
            Return _mainResidentForm
        End Get
        Set(ByVal value As form_resident)
            _mainResidentForm = value
        End Set
    End Property

    'FORM LOAD
    Private Sub form_resident_reference_number_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.BackColor = Color.FromArgb(0, 51, 102)

        ' Call the resize method when the form first loads to set the font size
        AdjustLabelFontSize()

    End Sub

    ' New event handler to call the resizing function whenever the form is resized
    Private Sub form_resident_reference_number_Resize(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Resize
        AdjustLabelFontSize()
    End Sub

    ' New method to automatically adjust the font size of the label
    Private Sub AdjustLabelFontSize()
        Dim label As Label = form_resident_reference_number_label_entry_number
        Dim panel As Control = form_resident_mygb_panel_for_reference

        If String.IsNullOrEmpty(label.Text) Then Exit Sub

        Dim text As String = label.Text

        ' Use actual panel dimensions with padding
        Dim targetWidth As Integer = panel.Width - 40  ' 20px padding on each side
        Dim targetHeight As Integer = panel.Height - 40 ' 20px padding top/bottom

        ' Start with a large base font size
        Dim baseFontSize As Single = 150.0F
        Dim minFontSize As Single = 16.0F
        Dim bestFontSize As Single = baseFontSize

        ' Create graphics to measure actual text size
        Using g As Graphics = panel.CreateGraphics()
            g.TextRenderingHint = Drawing.Text.TextRenderingHint.AntiAlias

            ' Binary search for optimal font size (faster than linear search)
            Dim low As Single = minFontSize
            Dim high As Single = baseFontSize

            While high - low > 0.5F
                Dim mid As Single = (low + high) / 2.0F

                Using testFont As New Font(label.Font.FontFamily, mid, FontStyle.Bold)
                    Dim textSize As SizeF = g.MeasureString(text, testFont)

                    If textSize.Width <= targetWidth AndAlso textSize.Height <= targetHeight Then
                        ' Font fits, try larger
                        low = mid
                        bestFontSize = mid
                    Else
                        ' Font too big, try smaller
                        high = mid
                    End If
                End Using
            End While

            ' Apply the best-fit font
            label.Font = New Font(label.Font.FontFamily, bestFontSize, FontStyle.Bold)

            ' Measure final size with chosen font
            Dim finalSize As SizeF = g.MeasureString(text, label.Font)

            ' Center the label within the panel
            Dim x As Integer = CInt((panel.Width - finalSize.Width) / 2)
            Dim y As Integer = CInt((panel.Height - finalSize.Height) / 2)

            ' Fine-tune vertical centering (text appears optically higher)
            y += CInt(finalSize.Height * 0.05) ' move down by ~5% of text height

            ' Apply perfect centering
            label.AutoSize = False
            label.Size = New Size(CInt(finalSize.Width) + 10, CInt(finalSize.Height) + 5)
            label.Location = New Point(x - 5, y - 2)
            label.TextAlign = ContentAlignment.MiddleCenter
        End Using
    End Sub

    ' Public properties to receive data from the main form
    Public Property ThankYouMessage() As String
        Get
            Return form_resident_reference_number_label_thankyou_message.Text
        End Get
        Set(ByVal value As String)
            form_resident_reference_number_label_thankyou_message.Text = value
        End Set
    End Property

    Public Property EntryNumber() As String
        Get
            Return form_resident_reference_number_label_entry_number.Text
        End Get
        Set(ByVal value As String)
            form_resident_reference_number_label_entry_number.Text = value
        End Set
    End Property

    ' Button to close the reference number form
    Private Sub form_resident_reference_number_button_close_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_resident_reference_number_button_close.Click
        ' Fade out the current form before closing
        FormTransition.FadeOut(Me)
    End Sub


End Class
