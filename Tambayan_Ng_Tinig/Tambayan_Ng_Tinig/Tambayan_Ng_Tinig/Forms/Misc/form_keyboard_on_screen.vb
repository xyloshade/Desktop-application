Imports System.Drawing
Imports System.Windows.Forms
Imports System.Drawing.Drawing2D

'Created By: Sancho
'Date Started: 19 August 2025
'Date Finished: N/A

'DISCONTINUED ON SEPTEMBER

Public Class form_keyboard_on_screen
    Inherits Form

    Public MainResidentForm As form_resident

    Private Sub form_keyboard_on_screen_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.FormBorderStyle = FormBorderStyle.None
        Me.BackColor = Color.Magenta
        Me.TransparencyKey = Color.Magenta

        UpdateKeyLabels()
    End Sub

    'Keyboard Functions

    ' This single Sub handles the click event for ALL character buttons.
    Private Sub CharacterButton_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles _
        form_keyboard_button_q.Click, form_keyboard_button_w.Click, _
        form_keyboard_button_e.Click, form_keyboard_button_r.Click, _
        form_keyboard_button_t.Click, form_keyboard_button_y.Click, _
        form_keyboard_button_u.Click, form_keyboard_button_i.Click, _
        form_keyboard_button_o.Click, form_keyboard_button_p.Click, _
        form_keyboard_button_openbracket.Click, form_keyboard_button_closebracket.Click, _
        form_keyboard_button_backslash.Click, form_keyboard_button_a.Click, _
        form_keyboard_button_s.Click, form_keyboard_button_d.Click, _
        form_keyboard_button_f.Click, form_keyboard_button_g.Click, _
        form_keyboard_button_h.Click, form_keyboard_button_j.Click, _
        form_keyboard_button_k.Click, form_keyboard_button_l.Click, _
        form_keyboard_button_semicolon.Click, form_keyboard_button_apostrophe.Click, _
        form_keyboard_button_z.Click, form_keyboard_button_x.Click, _
        form_keyboard_button_c.Click, form_keyboard_button_v.Click, _
        form_keyboard_button_b.Click, form_keyboard_button_n.Click, _
        form_keyboard_button_m.Click, form_keyboard_button_comma.Click, _
        form_keyboard_button_period.Click, form_keyboard_button_slash.Click, _
        form_keyboard_button_spacebar.Click, form_keyboard_button_tilde.Click, _
        form_keyboard_button_1.Click, form_keyboard_button_2.Click, _
        form_keyboard_button_3.Click, form_keyboard_button_4.Click, _
        form_keyboard_button_5.Click, form_keyboard_button_6.Click, _
        form_keyboard_button_7.Click, form_keyboard_button_8.Click, _
        form_keyboard_button_9.Click, form_keyboard_button_0.Click, _
        form_keyboard_button_dash.Click, form_keyboard_button_equal.Click

        If Not MainResidentForm.activeTextBox Is Nothing Then
            Dim clickedButton As Button = CType(sender, Button)
            Dim baseChar As String

            Select Case clickedButton.Name
                Case "form_keyboard_button_tilde"
                    baseChar = "`"
                Case "form_keyboard_button_semicolon"
                    baseChar = ";"
                Case "form_keyboard_button_apostrophe"
                    baseChar = "'"
                Case "form_keyboard_button_comma"
                    baseChar = ","
                Case "form_keyboard_button_period"
                    baseChar = "."
                Case "form_keyboard_button_slash"
                    baseChar = "/"
                Case "form_keyboard_button_openbracket"
                    baseChar = "["
                Case "form_keyboard_button_closebracket"
                    baseChar = "]"
                Case "form_keyboard_button_backslash"
                    baseChar = "\"
                Case "form_keyboard_button_dash"
                    baseChar = "-"
                Case "form_keyboard_button_equal"
                    baseChar = "="
                Case "form_keyboard_button_spacebar"
                    baseChar = " "
                Case Else
                    baseChar = clickedButton.Name.Replace("form_keyboard_button_", "")
            End Select
            Dim characterToAdd As String = baseChar

            If isShiftPressed Then
                characterToAdd = GetShiftedChar(characterToAdd)
                isShiftPressed = False
                UpdateKeyLabels()
            End If

            ' --------------------------------------------------------------------------
            ' NEW: Validation Logic for Specific Textboxes
            ' --------------------------------------------------------------------------
            ' Check if the active textbox is the Contact No., Block, or Lot.
            'If MainResidentForm.activeTextBox Is MainResidentForm.form_resident_maskedtb_contact_no OrElse _
            'MainResidentForm.activeTextBox Is MainResidentForm.form_resident_tb_block OrElse _
            ' MainResidentForm.activeTextBox Is MainResidentForm.form_resident_tb_lot Then

            ' If so, check if the character to add is a digit.
            If Not Char.IsDigit(characterToAdd, 0) Then
                Return ' Do not add the character if it's not a digit
            End If

            ' Special check for the contact number length
            If MainResidentForm.activeTextBox Is MainResidentForm.form_resident_maskedtb_contact_no AndAlso _
               MainResidentForm.activeTextBox.TextLength >= 11 Then
                Return ' Do not add the character if it's already 11 digits long
            End If
        End If

            ' --------------------------------------------------------------------------
            ' Check for Subject Textbox length (Limited to 80 characters)
            ' --------------------------------------------------------------------------
            If MainResidentForm.activeTextBox Is MainResidentForm.form_resident_tb_subject AndAlso _
               MainResidentForm.activeTextBox.TextLength >= 80 Then
                Return ' Do not add the character if it's already 80 characters long
            End If

            ' Append the character to the textbox
        'MainResidentForm.activeTextBox.Text &= characterToAdd

            ' Reset focus and cursor position
            MainResidentForm.activeTextBox.Focus()
            MainResidentForm.activeTextBox.SelectionStart = MainResidentForm.activeTextBox.Text.Length
            MainResidentForm.activeTextBox.SelectionLength = 0
        ' End If
    End Sub

    ' Enter Button
    Private Sub form_keyboard_button_enter_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_keyboard_button_enter.Click
        MainResidentForm.form_resident_button_submit.PerformClick()
    End Sub

    ' Backspace Button (Tap and Hold Logic)

    ' This timer is for the backspace hold feature.
    Private isHoldingBackspace As Boolean = False

    ' The backspaceTimer is already declared by the designer.
    ' We only need to use it here.

    Private Sub form_keyboard_button_backspace_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles form_keyboard_button_backspace.MouseDown
        isHoldingBackspace = True

        If Not MainResidentForm.activeTextBox Is Nothing AndAlso MainResidentForm.activeTextBox.Text.Length > 0 Then
            MainResidentForm.activeTextBox.Text = MainResidentForm.activeTextBox.Text.Substring(0, MainResidentForm.activeTextBox.Text.Length - 1)
        End If

        ' The Focus() command is now outside the If block
        If Not MainResidentForm.activeTextBox Is Nothing Then
            MainResidentForm.activeTextBox.Focus()
            MainResidentForm.activeTextBox.SelectionStart = MainResidentForm.activeTextBox.Text.Length
            MainResidentForm.activeTextBox.SelectionLength = 0
        End If

        backspaceTimer.Interval = 500
        backspaceTimer.Start()
    End Sub

    Private Sub form_keyboard_button_backspace_MouseUp(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles form_keyboard_button_backspace.MouseUp
        isHoldingBackspace = False
        backspaceTimer.Stop()
    End Sub

    Private Sub backspaceTimer_Tick(ByVal sender As Object, ByVal e As System.EventArgs) Handles backspaceTimer.Tick
        If Not isHoldingBackspace Then
            Return
        End If

        If backspaceTimer.Interval = 500 Then
            backspaceTimer.Interval = 50
        End If

        If Not MainResidentForm.activeTextBox Is Nothing AndAlso MainResidentForm.activeTextBox.Text.Length > 0 Then
            MainResidentForm.activeTextBox.Text = MainResidentForm.activeTextBox.Text.Substring(0, MainResidentForm.activeTextBox.Text.Length - 1)

            ' NEW LINES: Put the focus back on the textbox
            MainResidentForm.activeTextBox.Focus()
            MainResidentForm.activeTextBox.SelectionStart = MainResidentForm.activeTextBox.Text.Length
            MainResidentForm.activeTextBox.SelectionLength = 0
        Else
            backspaceTimer.Stop()
        End If
    End Sub

    'Shift Buttons Function
    Public isShiftPressed As Boolean = False

    Private Sub UpdateKeyLabels()
        ' Change the text of the number/symbol buttons when shift is pressed
        form_keyboard_button_tilde.Text = IIf(isShiftPressed, "~", "`")
        form_keyboard_button_1.Text = IIf(isShiftPressed, "!", "1")
        form_keyboard_button_2.Text = IIf(isShiftPressed, "@", "2")
        form_keyboard_button_3.Text = IIf(isShiftPressed, "#", "3")
        form_keyboard_button_4.Text = IIf(isShiftPressed, "$", "4")
        form_keyboard_button_5.Text = IIf(isShiftPressed, "%", "5")
        form_keyboard_button_6.Text = IIf(isShiftPressed, "^", "6")
        form_keyboard_button_7.Text = IIf(isShiftPressed, "&&", "7")
        form_keyboard_button_8.Text = IIf(isShiftPressed, "*", "8")
        form_keyboard_button_9.Text = IIf(isShiftPressed, "(", "9")
        form_keyboard_button_0.Text = IIf(isShiftPressed, ")", "0")
        form_keyboard_button_dash.Text = IIf(isShiftPressed, "_", "-")
        form_keyboard_button_equal.Text = IIf(isShiftPressed, "+", "=")
        form_keyboard_button_openbracket.Text = IIf(isShiftPressed, "{", "[")
        form_keyboard_button_closebracket.Text = IIf(isShiftPressed, "}", "]")
        form_keyboard_button_backslash.Text = IIf(isShiftPressed, "|", "\")
        form_keyboard_button_semicolon.Text = IIf(isShiftPressed, ":", ";")
        form_keyboard_button_apostrophe.Text = IIf(isShiftPressed, """", "'")
        form_keyboard_button_comma.Text = IIf(isShiftPressed, "<", ",")
        form_keyboard_button_period.Text = IIf(isShiftPressed, ">", ".")
        form_keyboard_button_slash.Text = IIf(isShiftPressed, "?", "/")

        ' Change the text of the letter buttons
        If isShiftPressed Then
            form_keyboard_button_q.Text = "Q"
            form_keyboard_button_w.Text = "W"
            form_keyboard_button_e.Text = "E"
            form_keyboard_button_r.Text = "R"
            form_keyboard_button_t.Text = "T"
            form_keyboard_button_y.Text = "Y"
            form_keyboard_button_u.Text = "U"
            form_keyboard_button_i.Text = "I"
            form_keyboard_button_o.Text = "O"
            form_keyboard_button_p.Text = "P"
            form_keyboard_button_a.Text = "A"
            form_keyboard_button_s.Text = "S"
            form_keyboard_button_d.Text = "D"
            form_keyboard_button_f.Text = "F"
            form_keyboard_button_g.Text = "G"
            form_keyboard_button_h.Text = "H"
            form_keyboard_button_j.Text = "J"
            form_keyboard_button_k.Text = "K"
            form_keyboard_button_l.Text = "L"
            form_keyboard_button_z.Text = "Z"
            form_keyboard_button_x.Text = "X"
            form_keyboard_button_c.Text = "C"
            form_keyboard_button_v.Text = "V"
            form_keyboard_button_b.Text = "B"
            form_keyboard_button_n.Text = "N"
            form_keyboard_button_m.Text = "M"

            'Change the text and color of the shift buttons
            form_keyboard_button_leftshift.Text = "SHIFT"
            form_keyboard_button_leftshift.BackColor = Color.Orange
            form_keyboard_button_rightshift.Text = "SHIFT"
            form_keyboard_button_rightshift.BackColor = Color.Orange
        Else
            form_keyboard_button_q.Text = "q"
            form_keyboard_button_w.Text = "w"
            form_keyboard_button_e.Text = "e"
            form_keyboard_button_r.Text = "r"
            form_keyboard_button_t.Text = "t"
            form_keyboard_button_y.Text = "y"
            form_keyboard_button_u.Text = "u"
            form_keyboard_button_i.Text = "i"
            form_keyboard_button_o.Text = "o"
            form_keyboard_button_p.Text = "p"
            form_keyboard_button_a.Text = "a"
            form_keyboard_button_s.Text = "s"
            form_keyboard_button_d.Text = "d"
            form_keyboard_button_f.Text = "f"
            form_keyboard_button_g.Text = "g"
            form_keyboard_button_h.Text = "h"
            form_keyboard_button_j.Text = "j"
            form_keyboard_button_k.Text = "k"
            form_keyboard_button_l.Text = "l"
            form_keyboard_button_z.Text = "z"
            form_keyboard_button_x.Text = "x"
            form_keyboard_button_c.Text = "c"
            form_keyboard_button_v.Text = "v"
            form_keyboard_button_b.Text = "b"
            form_keyboard_button_n.Text = "n"
            form_keyboard_button_m.Text = "m"

            'Reset the text and color of the shift buttons
            form_keyboard_button_leftshift.Text = "Shift"
            form_keyboard_button_leftshift.BackColor = Color.FromKnownColor(KnownColor.Control) ' Resets to default gray
            form_keyboard_button_rightshift.Text = "Shift"
            form_keyboard_button_rightshift.BackColor = Color.FromKnownColor(KnownColor.Control)
        End If
    End Sub

    ' Left Shift
    Private Sub form_keyboard_button_leftshift_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles form_keyboard_button_leftshift.Click
        isShiftPressed = Not isShiftPressed
        UpdateKeyLabels()
    End Sub

    'Right Shift
    Private Sub form_keyboard_button_rightshift_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles form_keyboard_button_rightshift.Click
        isShiftPressed = Not isShiftPressed
        UpdateKeyLabels()
    End Sub

    ' Caps Lock
    Private Sub form_keyboard_button_capslock_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles form_keyboard_button_capslock.Click
        ' TODO: Implement caps lock functionality later
    End Sub

    'Caps Lock Function
    Private Function GetShiftedChar(ByVal normalChar As String) As String
        Select Case normalChar
            Case "`"
                Return "~"
            Case "1"
                Return "!"
            Case "2"
                Return "@"
            Case "3"
                Return "#"
            Case "4"
                Return "$"
            Case "5"
                Return "%"
            Case "6"
                Return "^"
            Case "7"
                Return "&"
            Case "8"
                Return "*"
            Case "9"
                Return "("
            Case "10"
                Return ")"
            Case "-"
                Return "_"
            Case "="
                Return "+"
            Case "["
                Return "{"
            Case "]"
                Return "}"
            Case ";"
                Return ":"
            Case "'"
                Return """"
            Case ","
                Return "<"
            Case "."
                Return ">"
            Case "/"
                Return "?"
            Case "\"
                Return "|"
                ' Add all other characters here
            Case Else
                ' If it's a letter, convert it to uppercase
                If Char.IsLetter(normalChar) Then
                    Return normalChar.ToUpper()
                Else
                    Return normalChar
                End If
        End Select
    End Function

    ' Make it moveable
    Private isDragging As Boolean = False
    Private lastMousePosition As Point

    ' Drag and drop functionality
    Private Sub form_keyboard_on_screen_draggrablepanel_MouseDown(ByVal sender As Object, ByVal e As MouseEventArgs) Handles form_keyboard_picturebox_drag.MouseDown
        If e.Button = MouseButtons.Left Then
            isDragging = True
            lastMousePosition = e.Location
        End If
    End Sub

    Private Sub form_keyboard_on_screen_draggrablepanel_MouseMove(ByVal sender As Object, ByVal e As MouseEventArgs) Handles form_keyboard_picturebox_drag.MouseMove
        If isDragging Then
            Dim newLocation As Point = Me.Location
            newLocation.Offset(e.Location.X - lastMousePosition.X, e.Location.Y - lastMousePosition.Y)

            Dim residentBounds As Rectangle = MainResidentForm.DesktopBounds

            If newLocation.X < residentBounds.Left Then
                newLocation.X = residentBounds.Left
            ElseIf newLocation.X + Me.Width > residentBounds.Right Then
                newLocation.X = residentBounds.Right - Me.Width
            End If

            If newLocation.Y < residentBounds.Top Then
                newLocation.Y = residentBounds.Top
            ElseIf newLocation.Y + Me.Height > residentBounds.Bottom Then
                newLocation.Y = residentBounds.Bottom - Me.Height
            End If

            Me.Location = newLocation
        End If
    End Sub

    Private Sub form_keyboard_on_screen_draggrablepanel_MouseUp(ByVal sender As Object, ByVal e As MouseEventArgs) Handles form_keyboard_picturebox_drag.MouseUp
        isDragging = False
    End Sub

End Class
