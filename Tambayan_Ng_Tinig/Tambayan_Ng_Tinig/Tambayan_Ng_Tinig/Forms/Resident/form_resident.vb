Imports System.Windows.Forms
Imports System.Data.Odbc
Imports System.Text
Imports System.Drawing
Imports System.Runtime.InteropServices
Imports System.Media
Imports System.Data
Imports System.Collections.Generic

'18 August 2025

Public Class form_resident

    ' Dictionary holding the guide for each subdivision
    Private addressGuides As Dictionary(Of String, String)
    Private originalGuide As String = ""
    Private typedText As String = ""
    Private guideText As String = ""

    '========================================================
    '                    INITIALIZATION
    '========================================================
    Private Sub form_resident_Load11(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        '--------------------------------------------------------
        ' UI SETUP
        '--------------------------------------------------------
        Try
            FormTransition.FadeIn(Me)
            Me.BackColor = Color.FromArgb(0, 51, 102)
            ' (other UI lines if you have them)
        Catch
        End Try

        '--------------------------------------------------------
        ' DATE + POPULATE STREETS/SUBDIVISIONS
        '--------------------------------------------------------
        Try
            form_resident_tb_date.Text = Now.ToString("MMMM dd, yyyy")
            'PopulateStreetAndSubdivisionComboBox()
        Catch
        End Try

        '--------------------------------------------------------
        ' COMBOBOX STYLE
        '--------------------------------------------------------
        Try
            cmbSubdivision.DropDownStyle = ComboBoxStyle.DropDownList
            cmbSubdivision.BackColor = Color.White
            cmbSubdivision.ForeColor = Color.Black
            cmbSubdivision.FlatStyle = FlatStyle.Flat
            lblGuide.ForeColor = Color.DarkRed
            lblGuide.Text = ""
        Catch
        End Try

        '--------------------------------------------------------
        ' SUBDIVISION POPULATION + addressGuides
        '--------------------------------------------------------
        Try
            If addressGuides Is Nothing Then
                addressGuides = New Dictionary(Of String, String)
            Else
                addressGuides.Clear()
            End If

            cmbSubdivision.Items.Clear()
            cmbSubdivision.Items.Add("Select Subdivision")

            If con.State = ConnectionState.Closed Then connectMe()

            Dim query As String = "SELECT subdivision_name, guide_text FROM subdivision_tbl ORDER BY subdivision_name ASC"
            Using cmd As New OdbcCommand(query, con)
                Using reader As OdbcDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        Dim subdivisionName As String = StrConv(reader("subdivision_name").ToString(), VbStrConv.ProperCase)
                        Dim guideText As String = ""
                        If Not IsDBNull(reader("guide_text")) Then guideText = reader("guide_text").ToString()

                        cmbSubdivision.Items.Add(subdivisionName)
                        If Not addressGuides.ContainsKey(subdivisionName) Then
                            addressGuides.Add(subdivisionName, guideText)
                        End If
                    End While
                End Using
            End Using

            cmbSubdivision.SelectedIndex = 0

        Catch ex As Exception
            MessageBox.Show("Error loading subdivisions: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then con.Close()
        End Try

        '--------------------------------------------------------
        ' PLACEHOLDERS (set Tag via AddGrayGuideToTextBox)
        ' IMPORTANT: keep Tag = "Enter address" but show instruction text below
        '--------------------------------------------------------
        Try
            AddGrayGuideToTextBox(form_resident_tb_name, "Enter full name")
            AddGrayGuideToTextBox(txt_address01, "Enter address")         ' <-- sets Tag = "Enter address"
            AddGrayGuideToTextBox(form_resident_tb_subject, "Enter subject")
            AddGrayGuideToTextBox(form_resident_tb_message, "Write your message")
        Catch ex As Exception
            MsgBox("Placeholder initialization failed: " & ex.Message, MsgBoxStyle.Exclamation)
        End Try

        '--------------------------------------------------------
        ' DEFAULT ADDRESS STATE: show instruction (NOT the Tag)
        ' We DO NOT change Tag; we only override Text so Tag remains "Enter address".
        '--------------------------------------------------------
        Try
            txt_address01.Enabled = False
            txt_address01.ForeColor = Color.Gray
            txt_address01.Text = "Select a subdivision first"   ' <<-- instruction visible on load
            lblGuide.Text = ""

            ' Ensure handler wired
            RemoveHandler cmbSubdivision.SelectedIndexChanged, AddressOf cmbSubdivision_SelectedIndexChanged
            AddHandler cmbSubdivision.SelectedIndexChanged, AddressOf cmbSubdivision_SelectedIndexChanged
        Catch ex As Exception
            MsgBox("Address guide initialization failed: " & ex.Message, MsgBoxStyle.Exclamation)
        End Try

    End Sub

    'KAILANGAN PA GAMITAN NG ACTIVATED SHT
    Private Sub form_resident_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Activated
        '  form_resident_tb_name.Focus()
    End Sub

    'TEXTBOX FIXES
    ' It prevents any character that is not a digit from being entered.

    Private Sub form_resident_tb_contact_no_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
        ' Check if the pressed key is a digit, a backspace, or a delete key.
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            ' If it's not a digit or a control key, cancel the key press.
            e.Handled = True
        End If
    End Sub

    'Subject Character Counter
    Private Sub form_resident_tb_subject_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_resident_tb_subject.TextChanged
        ' Check the length of the subject text
        Dim remainingChars As Integer = 80 - form_resident_tb_subject.TextLength

        ' Show or hide the label based on the character count
        If remainingChars <= 10 Then
            ' If 10 or fewer characters are left, make the label visible and update its text
            form_resident_label_subject_limit_onshow.Visible = True
            form_resident_label_subject_limit_onshow.Text = remainingChars.ToString()

            ' Change color to red if it's 5 or less
            If remainingChars <= 5 Then
                form_resident_label_subject_limit_onshow.ForeColor = Color.Red
            Else
                form_resident_label_subject_limit_onshow.ForeColor = Color.Black ' Or your default color
            End If
        Else
            ' If more than 10 characters are left, hide the label
            form_resident_label_subject_limit_onshow.Visible = False
        End If
    End Sub

    ' SUBMIT BUTTON
    Public Sub form_resident_button_submit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_resident_button_submit.Click
        ' --- VALIDATE NAME ---
        If IsEmptyOrGuide(form_resident_tb_name) Then
            MessageBox.Show("Please enter your full name.", "Name Required", MessageBoxButtons.OK, MessageBoxIcon.Information)
            form_resident_tb_name.Focus()
            Return
        End If

        ' --- VALIDATE CONTACT NUMBER ---
        form_resident_maskedtb_contact_no.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals
        Dim rawContactNo As String = form_resident_maskedtb_contact_no.Text.Trim()
        form_resident_maskedtb_contact_no.TextMaskFormat = MaskFormat.IncludePromptAndLiterals

        If String.IsNullOrEmpty(rawContactNo) Then
            MessageBox.Show("Please enter your 10-digit number (e.g., 9272921732).", "Contact Number", MessageBoxButtons.OK, MessageBoxIcon.Information)
            form_resident_maskedtb_contact_no.Focus()
            Return
        End If

        If rawContactNo.Length <> 10 Then
            MessageBox.Show("Error: Contact number must be exactly 10 numeric characters (e.g., 9984074281).", "Contact Number", MessageBoxButtons.OK, MessageBoxIcon.Information)
            form_resident_maskedtb_contact_no.Focus()
            Return
        End If

        ' --- VALIDATE SUBDIVISION ---
        If cmbSubdivision.Text = "Select Subdivision" Then
            MessageBox.Show("Please select a subdivision from the list.", "Subdivision Required", MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbSubdivision.Focus()
            Return
        End If

        ' --- VALIDATE ADDRESS ---
        If IsEmptyOrGuide(txt_address01) Then
            MessageBox.Show("Please enter your address.", "Address Required", MessageBoxButtons.OK, MessageBoxIcon.Information)
            txt_address01.Focus()
            Return
        End If

        ' --- VALIDATE SUBJECT ---
        If IsEmptyOrGuide(form_resident_tb_subject) Then
            MessageBox.Show("Please enter a subject.", "Subject Required", MessageBoxButtons.OK, MessageBoxIcon.Information)
            form_resident_tb_subject.Focus()
            Return
        End If

        ' --- VALIDATE MESSAGE ---
        If IsEmptyOrGuide(form_resident_tb_message) Then
            MessageBox.Show("Please write your message.", "Message Required", MessageBoxButtons.OK, MessageBoxIcon.Information)
            form_resident_tb_message.Focus()
            Return
        End If

        ' --- VALIDATE SUBJECT ---
        If String.IsNullOrEmpty(form_resident_tb_subject.Text) Then
            MessageBox.Show("Enter a subject.", "Subject", MessageBoxButtons.OK, MessageBoxIcon.Information)
            form_resident_tb_subject.Focus()
            Return
        End If

        Dim finalContactNumberForDB As String = "0" & rawContactNo

        ' Check if none of the radio buttons are selected
        If Not resident_form_rb_suggestion.Checked AndAlso _
           Not resident_form_rb_complaint.Checked AndAlso _
           Not resident_form_rb_feedback.Checked AndAlso _
           Not resident_form_rb_others.Checked Then
            MessageBox.Show("Please select a category.", "Category Required", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ' Optional: set focus to the first radio button
            resident_form_rb_suggestion.Focus()
            Return ' Stop submission
        End If

        ' --- VALIDATE MESSAGE ---
        If String.IsNullOrEmpty(form_resident_tb_message.Text) Then
            MessageBox.Show("Please enter a message.", "Description", MessageBoxButtons.OK, MessageBoxIcon.Information)
            form_resident_tb_message.Focus()
            Return
        End If

        ' --- DATABASE INSERTION ---
        Dim myConnection As OdbcConnection = Nothing
        Dim myCommand As OdbcCommand = Nothing
        Dim tagCategory As String = ""
        Dim messageTitle As String = ""
        Dim successMessage As String = ""
        Dim defaultStatus As String = "SUBMITTED"
        Dim nextRefNum As String = ""

        If resident_form_rb_suggestion.Checked Then
            tagCategory = "SUGGESTION"
            messageTitle = "Suggestion Submitted"
            successMessage = "Thank you for your suggestion! We have successfully received it."
        ElseIf resident_form_rb_complaint.Checked Then
            tagCategory = "COMPLAINT"
            messageTitle = "Complaint Submitted"
            successMessage = "Your complaint has been logged. We will look into the matter as soon as possible."
        ElseIf resident_form_rb_feedback.Checked Then
            tagCategory = "FEEDBACK"
            messageTitle = "Feedback Submitted"
            successMessage = "Your feedback is greatly appreciated. Thank you!"
        ElseIf resident_form_rb_others.Checked Then
            tagCategory = "OTHERS"
            messageTitle = "Form Submitted"
            successMessage = "Your submission has been successfully received."
        End If

        Dim selectedSubdivision As String = cmbSubdivision.Text
        Dim fullAddress As String = txt_address01.Text.Trim()

        Try
            connectMe()

            ' --- LOCK tables (same as before) ---
            Dim lockCommand As New OdbcCommand("LOCK TABLES sentiment_tbl WRITE, subdivision_tbl READ", con)
            lockCommand.ExecuteNonQuery()

            ' --- Generate formatted reference number ---
            Dim subName As String = selectedSubdivision.Trim()
            Dim subCode As String = ""
            Dim qSub As String = "SELECT subdivision_name FROM subdivision_tbl WHERE subdivision_name = ? LIMIT 1"
            Dim cmdSub As New OdbcCommand(qSub, con)
            cmdSub.Parameters.AddWithValue("?", subName)
            Dim rdrSub As OdbcDataReader = cmdSub.ExecuteReader()
            If rdrSub.Read() Then
                Dim fullName As String = rdrSub("subdivision_name").ToString().Trim().ToUpper()
                Dim words() As String = fullName.Split(New Char() {" "c, "-"c, "."c, "("c, ")"c, ","c}, StringSplitOptions.RemoveEmptyEntries)

                ' Build code from first letter of each word (up to 3 letters, only alphanumeric)
                Dim letterCount As Integer = 0
                For i As Integer = 0 To words.Length - 1
                    If letterCount >= 3 Then Exit For

                    If words(i).Length > 0 Then
                        Dim firstChar As Char = words(i)(0)

                        ' Only add if it's a letter or number
                        If Char.IsLetterOrDigit(firstChar) Then
                            subCode &= firstChar
                            letterCount += 1
                        End If
                    End If
                Next

                ' Fallback if no valid characters found
                If subCode = "" Then
                    For Each c As Char In fullName
                        If Char.IsLetterOrDigit(c) Then
                            subCode &= c
                            If subCode.Length >= 3 Then Exit For
                        End If
                    Next
                End If
            End If
            rdrSub.Close()

            ' Final fallback
            If subCode = "" Then subCode = "XXX"
            subCode = subCode.ToUpper()

            ' --- Category letter ---
            Dim categoryLetter As String = "X"
            Select Case tagCategory.ToUpper()
                Case "COMPLAINT"
                    categoryLetter = "C"
                Case "FEEDBACK"
                    categoryLetter = "F"
                Case "SUGGESTION"
                    categoryLetter = "S"
                Case "OTHERS"
                    categoryLetter = "O"
                Case Else
                    categoryLetter = "X"
            End Select

            ' --- Count existing per subdivision + category + year ---
            Dim yearPart As String = Now.Year.ToString()
            Dim countQuery As String = "SELECT COUNT(*) FROM sentiment_tbl WHERE subdivision = ? AND category = ? AND YEAR(date) = ?"
            Dim cmdCount As New OdbcCommand(countQuery, con)
            cmdCount.Parameters.AddWithValue("?", selectedSubdivision)
            cmdCount.Parameters.AddWithValue("?", tagCategory)
            cmdCount.Parameters.AddWithValue("?", yearPart)
            Dim obj As Object = cmdCount.ExecuteScalar()
            Dim existingCount As Integer = 0
            If Not IsDBNull(obj) AndAlso obj IsNot Nothing Then
                existingCount = Convert.ToInt32(obj)
            End If

            Dim nextIndex As Integer = existingCount + 1
            Dim indexPart As String = nextIndex.ToString("000")
            nextRefNum = "MZN-" & yearPart & "-" & subCode & "-" & categoryLetter & indexPart

            ' --- Insert into DB (exact same SQL you already had) ---
            Dim sqlQuery As String = _
                "INSERT INTO sentiment_tbl (ref_num, name, subdivision, address, contact_number, date, category, subject, message, status) VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?)"
            myCommand = New OdbcCommand(sqlQuery, con)
            myCommand.Parameters.AddWithValue("?", nextRefNum)
            myCommand.Parameters.AddWithValue("?", form_resident_tb_name.Text)
            myCommand.Parameters.AddWithValue("?", selectedSubdivision)
            myCommand.Parameters.AddWithValue("?", fullAddress)
            myCommand.Parameters.AddWithValue("?", finalContactNumberForDB)
            myCommand.Parameters.AddWithValue("?", Now.ToString("yyyy-MM-dd HH:mm:ss"))
            myCommand.Parameters.AddWithValue("?", tagCategory)
            myCommand.Parameters.AddWithValue("?", form_resident_tb_subject.Text)
            myCommand.Parameters.AddWithValue("?", form_resident_tb_message.Text)
            myCommand.Parameters.AddWithValue("?", defaultStatus)
            myCommand.ExecuteNonQuery()

            Dim unlockCommand As New OdbcCommand("UNLOCK TABLES", con)
            unlockCommand.ExecuteNonQuery()

            ' --- Show reference form ---
            Dim refForm As New form_resident_reference_number()
            refForm.ThankYouMessage = successMessage
            refForm.EntryNumber = nextRefNum
            refForm.Opacity = 0
            refForm.Show(Me)
            FormTransition.FadeIn(refForm)

            ' --- Sound ---
            Dim myPlayer As New SoundPlayer()
            myPlayer.SoundLocation = "C:\Windows\Media\Windows Notify.wav"
            myPlayer.Play()
        Catch ex As Exception
            MessageBox.Show("Error submitting sentiment: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try


        ' Restore placeholders for guided textboxes (recurses through containers)
        RestorePlaceholders(Me)
        cmbSubdivision.SelectedIndex = 0

    End Sub

    'Go to Login 
    Private Sub form_resident_btn_login_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_resident_btn_login.Click

        ' Create a new instance of the login form
        Dim loginForm As New form_login()

        ' Pass a reference of the current form (form_resident) to the login form
        loginForm.ResidentForm = Me

        ' Show the login form
        loginForm.Show()

        ' Hide the resident form
        Me.Hide()

    End Sub


    'August 19 2025 By: Sasncho
    'Show Keyboard on screen button
    Private keyboardForm As form_keyboard_on_screen

    Private Sub form_resident_button_show_keyboard_on_screen_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_resident_button_show_keyboard_on_screen.Click

        ' Check if the form instance is null or has been disposed
        If keyboardForm Is Nothing OrElse keyboardForm.IsDisposed Then
            ' Create a new instance if it's not open
            keyboardForm = New form_keyboard_on_screen()

            ' Pass a reference to the current form instance (Me) to the keyboard form
            keyboardForm.MainResidentForm = Me

            ' Show the form with the resident form as its owner
            keyboardForm.Show(Me)
        Else
            ' If the form is already open, show or hide it
            If Not keyboardForm.Visible Then
                keyboardForm.Show(Me) ' Make sure to set the owner again here to be safe
            Else
                keyboardForm.Hide()
            End If
        End If

        'Put the focus back on the active textbox
        If Not activeTextBox Is Nothing Then
            activeTextBox.Focus()
        End If

    End Sub

    'Keyboard function
    Public activeTextBox As System.Windows.Forms.TextBox

    ' A single handler for all textboxes
    Private Sub TextBox_GotFocus1(ByVal sender As Object, ByVal e As System.EventArgs) _
        Handles form_resident_tb_name.GotFocus, _
         form_resident_tb_subject.GotFocus, _
        form_resident_tb_message.GotFocus

        ' Store the currently active textbox
        activeTextBox = CType(sender, TextBox)

    End Sub

    ' Place this code in the KeyPress event handler for form_resident_tb_block
    Private Sub form_resident_tb_block_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
        ' Allow only digits (0-9) and the Backspace key.
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True ' This line prevents the key from being entered into the textbox
        End If
    End Sub

    ' Place this code in the KeyPress event handler for form_resident_tb_lot
    Private Sub form_resident_tb_lot_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
        ' Allow only digits (0-9) and the Backspace key.
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True ' This line prevents the key from being entered into the textbox
        End If
    End Sub

    Public Structure ExitCredentials
        Public Username As String
        Public Password As String
        Public Result As DialogResult
    End Structure

    Private isClosingProgrammatically As Boolean = False
    Private Sub form_resident_FormClosing(ByVal sender As Object, ByVal e As FormClosingEventArgs) Handles Me.FormClosing

        ' *** FIX 1: Check if the application is already shutting down programmatically ***
        If isClosingProgrammatically Then
            e.Cancel = False ' Allow the closure started by Application.Exit() to proceed
            Exit Sub         ' Skip all verification logic
        End If
        ' *** END FIX 1 ***

        ' Step 1: Prevent the form from closing immediately.
        e.Cancel = True

        ' Step 2: Open the custom dialog to request exit credentials.
        Dim exitCredentials As ExitCredentials = TwoInputExitDialog()

        ' Check for cancellation or empty input
        If exitCredentials.Result = DialogResult.Cancel OrElse exitCredentials.Username.Trim().Length = 0 OrElse exitCredentials.Password.Trim().Length = 0 Then
            MessageBox.Show("Exit cancelled or credentials not provided. Application remains open.", "Exit Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        ' Step 3: Check credentials against the database.
        ' Assuming 'con' is a global or accessible connection object
        Try
            connectMe() ' Assumed to open the global 'con' connection
        Catch ex As Exception
            MessageBox.Show("Cannot verify credentials: Database connection failed. " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            e.Cancel = True ' Keep the application open if connection fails
            Exit Sub
        End Try


        Dim useremail As String = exitCredentials.Username
        Dim password As String = exitCredentials.Password
        Dim credentialsMatch As Boolean = False

        ' Check if the provided credentials match any account (password or pin)
        Dim loginQuery As String = "SELECT uid FROM accounts_tbl WHERE (username = ? OR email = ?) AND (password = SHA2(?, 256) OR pin_code = ?)"

        Try
            Using cmdLogin As New OdbcCommand(loginQuery, con)
                ' Parameters are added in the order they appear in the SQL query:
                cmdLogin.Parameters.Add("?", Odbc.OdbcType.VarChar).Value = useremail
                cmdLogin.Parameters.Add("?", Odbc.OdbcType.VarChar).Value = useremail
                cmdLogin.Parameters.Add("?", Odbc.OdbcType.VarChar).Value = password
                cmdLogin.Parameters.Add("?", Odbc.OdbcType.VarChar).Value = password

                Using readerLogin As OdbcDataReader = cmdLogin.ExecuteReader()
                    If readerLogin.Read() Then
                        credentialsMatch = True
                    End If
                End Using
            End Using

            If credentialsMatch Then
                ' Step 4: Success - Close the application
                MessageBox.Show("Credentials verified. Closing application...", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' *** FIX 2: Set the flag before calling Application.Exit() ***
                isClosingProgrammatically = True
                Application.Exit()
                ' *** END FIX 2 ***
            Else
                ' Step 4: Failure - Do not close the application (e.Cancel = True already set)
                MessageBox.Show("Verification failed. Invalid username/email or password.", "Verification Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

        Catch ex As Exception
            MessageBox.Show("An error occurred during verification: " & ex.Message, "Verification Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ' Close the database connection regardless of success or failure
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try
    End Sub

    Private Function TwoInputExitDialog() As ExitCredentials ' Changed return type to custom structure
        Dim promptForm As New Form()
        Dim usernameLabel As New Label()
        Dim passwordLabel As New Label()
        Dim tbUsername As New TextBox()
        Dim tbPassword As New TextBox()
        Dim buttonOk As New Button()
        Dim buttonCancel As New Button()

        ' Form Setup
        With promptForm
            .Text = "Secure Application Exit"
            .FormBorderStyle = FormBorderStyle.FixedDialog
            .MinimizeBox = False
            .MaximizeBox = False
            .StartPosition = FormStartPosition.CenterScreen
            .ClientSize = New Size(320, 200)
            .AcceptButton = buttonOk
            .CancelButton = buttonCancel
        End With

        ' Username Label
        With usernameLabel
            .Text = "Username or Email:"
            .Location = New Point(10, 10)
            .AutoSize = True
        End With

        ' Username Text Box
        With tbUsername
            .Location = New Point(10, 30)
            .Size = New Size(280, 20)
        End With

        ' Password Label
        With passwordLabel
            .Text = "Password:"
            .Location = New Point(10, 65)
            .AutoSize = True
        End With

        ' Password Text Box
        With tbPassword
            .PasswordChar = "*"c ' Changed from Unicode "●"c to simple "*"c
            .Location = New Point(10, 85)
            .Size = New Size(280, 20)
        End With

        ' NOTE: Add keydown handler to tbPassword for Enter key to trigger OK
        ' FIX: Replaced anonymous method with a dedicated AddHandler call pointing to a named sub
        AddHandler tbPassword.KeyDown, AddressOf tbPassword_ExitDialog_KeyDown ' Tiyakin na ang sub na ito ay idedeklara sa class na ito

        ' OK Button Setup
        With buttonOk
            .Text = "Confirm Exit"
            .Location = New Point(100, 150)
            .Size = New Size(100, 30)
            .DialogResult = DialogResult.OK
        End With

        ' Cancel Button Setup
        With buttonCancel
            .Text = "Cancel"
            .Location = New Point(210, 150)
            .Size = New Size(80, 30)
            .DialogResult = DialogResult.Cancel
        End With

        ' Add Controls
        promptForm.Controls.Add(usernameLabel)
        promptForm.Controls.Add(tbUsername)
        promptForm.Controls.Add(passwordLabel)
        promptForm.Controls.Add(tbPassword)
        promptForm.Controls.Add(buttonOk)
        promptForm.Controls.Add(buttonCancel)

        ' Show the dialog and get the result
        Dim result As DialogResult = promptForm.ShowDialog()

        ' Remove the event handler to clean up the temporary form (good practice)
        RemoveHandler tbPassword.KeyDown, AddressOf tbPassword_ExitDialog_KeyDown

        ' FIX: Changed return to use the custom structure
        Dim credentials As New ExitCredentials
        credentials.Username = tbUsername.Text
        credentials.Password = tbPassword.Text
        credentials.Result = result

        ' Dispose the form to free resources
        promptForm.Dispose()

        Return credentials
    End Function

    Private Sub tbPassword_ExitDialog_KeyDown(ByVal sender As System.Object, ByVal e As KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            ' Find the buttonOk on the temporary form
            Dim tb As TextBox = CType(sender, TextBox)
            Dim frm As Form = CType(tb.Parent, Form)
            Dim btnOk As Button = CType(frm.AcceptButton, Button)

            If btnOk IsNot Nothing Then
                btnOk.PerformClick()
            End If
        End If
    End Sub

    Private Sub form_resident_BUTTON_checksentimentstatus_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Dim referenceNumberInput As String = Microsoft.VisualBasic.Interaction.InputBox( _
            "Enter Your Reference Number:", _
            "Check Status", _
            "Enter Ref. Number Here")

        If String.IsNullOrEmpty(referenceNumberInput) Then
            Return
        End If

        If Not IsNumeric(referenceNumberInput) Then
            MessageBox.Show("Invalid Reference Number. Please enter only numeric characters.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim refNum As String = referenceNumberInput
        Dim isRefNumFound As Boolean = False

        Try
            connectMe()

            Dim sqlQuery As String = "SELECT COUNT(*) FROM sentiment_tbl WHERE ref_num = ?"

            Using checkCmd As New OdbcCommand(sqlQuery, con)
                checkCmd.Parameters.AddWithValue("?", refNum)

                Dim count As Integer = CInt(checkCmd.ExecuteScalar())

                If count > 0 Then
                    isRefNumFound = True
                End If
            End Using

        Catch ex As Exception
            MessageBox.Show("Database Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try

        If isRefNumFound Then
            Dim statusForm As New form_resident_check_sentiment_status()
            statusForm.ReferenceNumber = refNum
            statusForm.ParentFormInstance = Me
            statusForm.Show()
            Me.Hide()
        Else
            MessageBox.Show("Reference Number not found. Please check your number and try again.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    'Private Sub form_resident_Load1(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load

    '    ' === ComboBox styling ===
    '    cmbSubdivision.DropDownStyle = ComboBoxStyle.DropDownList
    '    cmbSubdivision.BackColor = Color.White
    '    cmbSubdivision.ForeColor = Color.Black
    '    cmbSubdivision.FlatStyle = FlatStyle.Flat

    '    ' === Label styling ===
    '    lblGuide.ForeColor = Color.DarkRed
    '    lblGuide.Text = ""

    '    ' === Initialize the dictionary for subdivision guide texts ===
    '    addressGuides = New Dictionary(Of String, String)

    '    Try
    '        ' Ensure database connection
    '        If con.State = ConnectionState.Closed Then
    '            connectMe()
    '        End If

    '        ' Fetch subdivision names and guide texts from database
    '        Dim query As String = "SELECT subdivision_name, guide_text FROM subdivision_tbl ORDER BY subdivision_name ASC"
    '        Using cmd As New OdbcCommand(query, con)
    '            Using reader As OdbcDataReader = cmd.ExecuteReader()
    '                cmbSubdivision.Items.Clear()
    '                cmbSubdivision.Items.Add("Select Subdivision")

    '                While reader.Read()
    '                    Dim subdivisionName As String = StrConv(reader("subdivision_name").ToString(), VbStrConv.ProperCase)
    '                    Dim guideText As String = reader("guide_text").ToString()

    '                    ' Add to ComboBox and dictionary
    '                    cmbSubdivision.Items.Add(subdivisionName)
    '                    addressGuides(subdivisionName) = guideText
    '                End While
    '            End Using
    '        End Using

    '        ' Set default selected item
    '        If cmbSubdivision.Items.Count > 1 Then
    '            cmbSubdivision.SelectedIndex = 0
    '        End If

    '    Catch ex As Exception
    '        MessageBox.Show("Error loading subdivisions: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '    Finally
    '        ' Close DB connection
    '        If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
    '            con.Close()
    '        End If
    '    End Try

    '    ' === Event handler for combo change ===
    '    AddHandler cmbSubdivision.SelectedIndexChanged, AddressOf cmbSubdivision_SelectedIndexChanged
    'End Sub

    '========================================================
    '                SUBDIVISION SELECT HANDLER
    '========================================================
    Private Sub cmbSubdivision_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbSubdivision.SelectedIndexChanged
        Try
            ' If no items yet, nothing to do
            If cmbSubdivision.SelectedIndex = -1 Then Exit Sub

            ' If placeholder selected -> disable address and show instruction
            If cmbSubdivision.SelectedIndex = 0 OrElse cmbSubdivision.Text = "Select Subdivision" Then
                txt_address01.Enabled = False
                txt_address01.ForeColor = Color.Gray
                txt_address01.Text = "Select a subdivision first"
                lblGuide.Text = ""
                Exit Sub
            End If

            ' Real subdivision chosen -> enable address textbox
            txt_address01.Enabled = True

            ' Ensure Tag contains the real placeholder. If Tag missing, set it.
            If txt_address01.Tag Is Nothing Then
                txt_address01.Tag = "Enter address"
            End If
            Dim placeholder As String = txt_address01.Tag.ToString()

            ' Replace the instruction text with the real placeholder unless user already typed real text
            Dim currentText As String = If(txt_address01.Text, "").Trim()
            If currentText = "" OrElse currentText = "Select a subdivision first" OrElse currentText = placeholder Then
                txt_address01.Text = placeholder
                txt_address01.ForeColor = Color.Gray   ' leave gray until they focus
            Else
                ' user already has real input -> keep it and show black
                txt_address01.ForeColor = Color.Black
            End If

            ' Show guide if available
            If addressGuides IsNot Nothing AndAlso addressGuides.ContainsKey(cmbSubdivision.Text) Then
                lblGuide.Text = addressGuides(cmbSubdivision.Text)
            Else
                lblGuide.Text = ""
            End If

        Catch ex As Exception
            ' keep UI safe
            lblGuide.Text = ""
        End Try
    End Sub

    ' Always start typing from the beginning when entering the field
    Private Sub form_resident_maskedtb_contact_no_Enter(ByVal sender As Object, ByVal e As EventArgs) Handles form_resident_maskedtb_contact_no.Enter
        form_resident_maskedtb_contact_no.SelectionStart = 0
    End Sub

    ' Force cursor to position 0 when clicking anywhere in the MaskedTextBox
    Private Sub form_resident_maskedtb_contact_no_MouseDown(ByVal sender As Object, ByVal e As MouseEventArgs) Handles form_resident_maskedtb_contact_no.MouseDown
        form_resident_maskedtb_contact_no.SelectionStart = 0
    End Sub

    Private Sub Label16_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label16.Click
        ' Custom styled input box
        Dim referenceNumberInput As String = CustomInputBox("Enter Your Reference Number:", "Check Status")

        If String.IsNullOrEmpty(referenceNumberInput) Then
            Return
        End If

        ' ✅ Remove numeric-only validation (accepts full format like MZN-2025-HH-C001)
        Dim refNum As String = referenceNumberInput.Trim().ToUpper()
        Dim isRefNumFound As Boolean = False

        Try
            connectMe()

            Dim sqlQuery As String = "SELECT COUNT(*) FROM sentiment_tbl WHERE ref_num = ?"
            Dim checkCmd As New OdbcCommand(sqlQuery, con)
            checkCmd.Parameters.AddWithValue("?", refNum)

            Dim count As Integer = CInt(checkCmd.ExecuteScalar())
            If count > 0 Then
                isRefNumFound = True
            End If

        Catch ex As Exception
            MessageBox.Show("Database Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try

        If isRefNumFound Then
            Dim statusForm As New form_resident_check_sentiment_status()
            statusForm.ReferenceNumber = refNum
            statusForm.ParentFormInstance = Me
            statusForm.Show()
            Me.Hide()
        Else
            MessageBox.Show("Reference Number not found. Please check your number and try again.", _
                            "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    ' ===============================================================
    ' CUSTOM INPUT BOX – ARIAL 15.75pt
    ' ===============================================================
    Private Function CustomInputBox(ByVal prompt As String, ByVal title As String) As String
        Dim promptForm As New Form()
        Dim promptLabel As New Label()
        Dim textBox As New TextBox()
        Dim buttonOk As New Button()
        Dim buttonCancel As New Button()

        Dim unifiedFont As New Font("Arial", 15.75!, FontStyle.Regular)

        ' === Form ===
        With promptForm
            .Text = title
            .FormBorderStyle = FormBorderStyle.FixedDialog
            .MinimizeBox = False
            .MaximizeBox = False
            .StartPosition = FormStartPosition.CenterScreen
            .ClientSize = New Size(450, 220)
            .AcceptButton = buttonOk
            .CancelButton = buttonCancel
            .Font = unifiedFont
        End With

        ' === Label ===
        With promptLabel
            .Text = prompt
            .Location = New Point(10, 10)
            .AutoSize = True
            .MaximumSize = New Size(420, 0)
            .Font = unifiedFont
        End With

        ' === TextBox ===
        With textBox
            .Location = New Point(10, 80)
            .Size = New Size(420, 35)
            .Font = unifiedFont
        End With

        ' === OK Button ===
        With buttonOk
            .Text = "OK"
            .Location = New Point(220, 140)
            .Size = New Size(100, 40)
            .DialogResult = DialogResult.OK
            .Font = unifiedFont
        End With

        ' === Cancel Button ===
        With buttonCancel
            .Text = "Cancel"
            .Location = New Point(330, 140)
            .Size = New Size(100, 40)
            .DialogResult = DialogResult.Cancel
            .Font = unifiedFont
        End With

        promptForm.Controls.Add(promptLabel)
        promptForm.Controls.Add(textBox)
        promptForm.Controls.Add(buttonOk)
        promptForm.Controls.Add(buttonCancel)

        Dim result As DialogResult = promptForm.ShowDialog()
        Return If(result = DialogResult.OK, textBox.Text.Trim(), "")
    End Function

    ' === GRAYSCALE INPUT GUIDE FOR TEXTBOXES ===
    Private Sub AddGrayGuideToTextBox(ByVal tb As TextBox, ByVal guideText As String)
        tb.ForeColor = Color.Gray
        tb.Text = guideText

        ' Store the guide text in the Tag property
        tb.Tag = guideText

        ' Add event handlers manually
        AddHandler tb.GotFocus, AddressOf TextBox_GotFocus
        AddHandler tb.LostFocus, AddressOf TextBox_LostFocus
    End Sub

    Private Sub TextBox_GotFocus(ByVal sender As Object, ByVal e As EventArgs)
        Dim tb As TextBox = CType(sender, TextBox)
        If tb.ForeColor = Color.Gray AndAlso tb.Text = tb.Tag.ToString() Then
            tb.Text = ""
            tb.ForeColor = Color.Black
        End If
    End Sub

    Private Sub TextBox_LostFocus(ByVal sender As Object, ByVal e As EventArgs)
        Dim tb As TextBox = CType(sender, TextBox)
        If tb.Text Is Nothing Or tb.Text.Trim() = "" Then
            tb.ForeColor = Color.Gray
            tb.Text = tb.Tag.ToString()
        End If
    End Sub

    'Private Sub form_resident_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    '    AddGrayGuideToTextBox(form_resident_tb_name, "Enter full name")
    '    AddGrayGuideToTextBox(txt_address01, "Enter address")
    '    AddGrayGuideToTextBox(form_resident_tb_subject, "Enter subject")
    '    AddGrayGuideToTextBox(form_resident_tb_message, "Write your message")
    'End Sub

    Private Sub cmbSubdivision_SelectedIndexChanged12(ByVal sender As Object, ByVal e As EventArgs) Handles cmbSubdivision.SelectedIndexChanged
        ' Check if user selected the default placeholder
        If cmbSubdivision.SelectedIndex = 0 OrElse cmbSubdivision.Text = "Select Subdivision" Then
            lblGuide.Text = ""  ' Clear the guide label
            Exit Sub
        End If

        ' If the selected subdivision exists in the dictionary, show its guide
        If addressGuides.ContainsKey(cmbSubdivision.Text) Then
            lblGuide.Text = addressGuides(cmbSubdivision.Text)
        Else
            lblGuide.Text = ""  ' If not found, clear text to avoid old data showing
        End If
    End Sub

    ' --- Helpers: treat textbox with Tag guide as empty, restore placeholders ---
    Private Function IsEmptyOrGuide(ByVal tb As TextBox) As Boolean
        If tb Is Nothing Then Return True
        Dim txt As String = If(tb.Text, "").Trim()
        If tb.Tag IsNot Nothing AndAlso txt = tb.Tag.ToString() Then
            Return True
        End If
        Return txt.Length = 0
    End Function

    Private Sub RestorePlaceholders(Optional ByVal parent As Control = Nothing)
        If parent Is Nothing Then parent = Me

        For Each c As Control In parent.Controls
            If TypeOf c Is TextBox Then
                Dim tb As TextBox = CType(c, TextBox)

                ' === Skip the date textbox ===
                If tb.Name = "form_resident_tb_date" Then
                    Continue For
                End If

                ' === Restore placeholders ===
                If tb.Tag IsNot Nothing AndAlso tb.Tag.ToString() <> "" Then
                    tb.ForeColor = Color.Gray
                    tb.Text = tb.Tag.ToString()
                Else
                    tb.Text = ""
                    tb.ForeColor = Color.Black
                End If

            ElseIf TypeOf c Is MaskedTextBox Then
                Dim mtb As MaskedTextBox = CType(c, MaskedTextBox)
                Try
                    mtb.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals
                    mtb.Clear()
                    mtb.TextMaskFormat = MaskFormat.IncludePromptAndLiterals
                    mtb.SelectionStart = 0
                Catch ex As Exception
                    ' ignore errors
                End Try

            ElseIf TypeOf c Is ComboBox Then
                ' Optional: handle combo boxes if needed

            ElseIf c.HasChildren Then
                ' === Recurse through nested controls ===
                RestorePlaceholders(c)

            End If
            Me.ActiveControl = Nothing
        Next
    End Sub

    Private Sub cmbSubdivision_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles cmbSubdivision.KeyDown
        ' If user presses ENTER while dropdown is closed → move focus
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            If Not cmbSubdivision.DroppedDown Then
                txt_address01.Focus()
            End If
        End If

        ' If user presses DOWN ARROW → open dropdown manually (only once)
        If e.KeyCode = Keys.Down Then
            If Not cmbSubdivision.DroppedDown Then
                cmbSubdivision.DroppedDown = True
                e.SuppressKeyPress = True  ' prevent auto-enter
            Else
                e.SuppressKeyPress = False ' allow normal arrow navigation
            End If
        End If
    End Sub

    Private Sub cmbSubdivision_PreviewKeyDown(ByVal sender As Object, ByVal e As PreviewKeyDownEventArgs) Handles cmbSubdivision.PreviewKeyDown
        ' Mark arrow keys as input keys to allow proper navigation inside dropdown
        If e.KeyCode = Keys.Up OrElse e.KeyCode = Keys.Down Then
            e.IsInputKey = True
        End If
    End Sub

    Private Sub form_resident_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles _
        form_resident_tb_name.KeyDown, _
        form_resident_maskedtb_contact_no.KeyDown, _
        cmbSubdivision.KeyDown, _
        txt_address01.KeyDown, _
        form_resident_tb_subject.KeyDown

        ' === ENTER KEY SEQUENCE ===
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True

            If sender Is form_resident_tb_name Then
                form_resident_maskedtb_contact_no.Focus()

            ElseIf sender Is form_resident_maskedtb_contact_no Then
                cmbSubdivision.Focus()

            ElseIf sender Is cmbSubdivision Then
                ' Remove selection highlight
                cmbSubdivision.SelectionStart = 0
                cmbSubdivision.SelectionLength = 0
                ' Close dropdown if open, then move focus
                If cmbSubdivision.DroppedDown Then
                    cmbSubdivision.DroppedDown = False
                End If
                txt_address01.Focus()

            ElseIf sender Is txt_address01 Then
                form_resident_tb_subject.Focus()

            ElseIf sender Is form_resident_tb_subject Then
                form_resident_tb_message.Focus()
            End If
        End If
    End Sub

    ' This removes the highlight whenever the ComboBox gets focus
    Private Sub cmbSubdivision_Enter(ByVal sender As Object, ByVal e As EventArgs) Handles cmbSubdivision.Enter
        cmbSubdivision.SelectionStart = 0
        cmbSubdivision.SelectionLength = 0
    End Sub

    ' Prevent recursion
    Private isUpdating As Boolean = False

    Private Sub CapitalizeText(ByVal tb As TextBox)
        If isUpdating Then Return
        isUpdating = True

        Dim cursorPos As Integer = tb.SelectionStart
        Dim text As String = tb.Text
        Dim newText As New System.Text.StringBuilder(text.Length)

        Dim capitalizeNext As Boolean = True ' Capitalize first letter of text

        ' Determine which punctuation triggers capitalization
        Dim punctuation As String
        If tb Is txt_address01 Then
            punctuation = ".!?,"
        Else
            punctuation = ".!?"
        End If

        For i As Integer = 0 To text.Length - 1
            Dim c As Char = text(i)

            If capitalizeNext And Char.IsLetter(c) Then
                newText.Append(Char.ToUpper(c))
                capitalizeNext = False
            Else
                newText.Append(c)
            End If

            ' If punctuation found, next letter should be capitalized
            If punctuation.Contains(c) Then
                capitalizeNext = True
            End If

            ' Skip spaces and continue capitalization after punctuation
            If Not Char.IsWhiteSpace(c) AndAlso capitalizeNext And Not punctuation.Contains(c) Then
                capitalizeNext = False
            End If
        Next

        ' Only update text if changed to prevent cursor jump
        If tb.Text <> newText.ToString() Then
            tb.Text = newText.ToString()
            tb.SelectionStart = cursorPos
        End If

        isUpdating = False
    End Sub

    Private Sub form_resident_tb_name_TextChanged1(ByVal sender As Object, ByVal e As EventArgs) Handles form_resident_tb_name.TextChanged
        CapitalizeText(CType(sender, TextBox))
    End Sub

    Private Sub txt_address01_TextChanged2(ByVal sender As Object, ByVal e As EventArgs) Handles txt_address01.TextChanged
        CapitalizeText(CType(sender, TextBox))
    End Sub

    Private Sub form_resident_tb_subject_TextChanged3(ByVal sender As Object, ByVal e As EventArgs) Handles form_resident_tb_subject.TextChanged
        CapitalizeText(CType(sender, TextBox))
    End Sub

    Private Sub form_resident_tb_message_TextChanged4(ByVal sender As Object, ByVal e As EventArgs) Handles form_resident_tb_message.TextChanged
        CapitalizeText(CType(sender, TextBox))
    End Sub

    Private Function GenerateReferenceNumber(ByVal subdivisionName As String, ByVal category As String) As String
        Try
            connectMe()

            ' --- Static prefix and current year ---
            Dim prefix As String = "MZN"
            Dim yearPart As String = Now.Year.ToString()

            ' --- Auto-generate subdivision code from DB ---
            Dim subCode As String = GetSubdivisionShortCode(subdivisionName)

            ' --- Category letter ---
            Dim categoryLetter As String = ""
            Select Case category.ToUpper()
                Case "COMPLAINT"
                    categoryLetter = "C"
                Case "FEEDBACK"
                    categoryLetter = "F"
                Case "SUGGESTION"
                    categoryLetter = "S"
                Case "OTHERS"
                    categoryLetter = "O"
                Case Else
                    categoryLetter = "X"
            End Select

            ' --- Determine next index (unique per subdivision+category+year) ---
            Dim query As String = "SELECT COUNT(*) FROM sentiment_tbl WHERE subdivision = ? AND category = ? AND YEAR(date_submitted) = ?"
            Dim count As Integer = 0

            Using cmd As New Odbc.OdbcCommand(query, con)
                cmd.Parameters.AddWithValue("?", subdivisionName)
                cmd.Parameters.AddWithValue("?", category)
                cmd.Parameters.AddWithValue("?", yearPart)
                count = Convert.ToInt32(cmd.ExecuteScalar())
            End Using

            ' --- Build reference number ---
            Dim index As Integer = count + 1
            Dim refNum As String = prefix & "-" & yearPart & "-" & subCode & "-" & categoryLetter & index.ToString()

            Return refNum

        Catch ex As Exception
            MessageBox.Show("Error generating reference number: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return "MZN-" & Now.Year.ToString() & "-ERR-0"
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then con.Close()
        End Try
    End Function

    Private Function GetSubdivisionShortCode(ByVal subdivisionName As String) As String
        Try
            connectMe()

            Dim shortCode As String = ""

            ' --- Try to find an existing abbreviation or build dynamically ---
            Dim query As String = "SELECT subdivision_name FROM subdivision_tbl WHERE subdivision_name = ? LIMIT 1"
            Using cmd As New Odbc.OdbcCommand(query, con)
                cmd.Parameters.AddWithValue("?", subdivisionName)
                Dim reader As Odbc.OdbcDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    Dim name As String = reader("subdivision_name").ToString().Trim().ToUpper()

                    ' Generate a clean short code automatically:
                    ' Take first letter of each word (up to 3 letters max)
                    Dim words() As String = name.Split(New Char() {" "c, "-"c, "."c, "("c, ")"c, ","c}, StringSplitOptions.RemoveEmptyEntries)

                    ' Build code from first letter of each word (only letters/numbers)
                    Dim letterCount As Integer = 0
                    For i As Integer = 0 To words.Length - 1
                        If letterCount >= 3 Then Exit For ' Max 3 letters

                        If words(i).Length > 0 Then
                            ' Get first character of the word
                            Dim firstChar As Char = words(i)(0)

                            ' Only add if it's a letter or number (skip special chars)
                            If Char.IsLetterOrDigit(firstChar) Then
                                shortCode &= firstChar
                                letterCount += 1
                            End If
                        End If
                    Next

                    ' If we got less than expected, pad or handle single word
                    If shortCode.Length = 0 Then
                        ' Fallback for single word - take first 3 LETTERS/NUMBERS only
                        For Each c As Char In name
                            If Char.IsLetterOrDigit(c) Then
                                shortCode &= c
                                If shortCode.Length >= 3 Then Exit For
                            End If
                        Next
                    End If
                End If
                reader.Close()
            End Using

            ' --- Fallback if not found ---
            If shortCode = "" Then
                shortCode = "XXX"
            End If

            Return shortCode.ToUpper()

        Catch ex As Exception
            Return "XXX"
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then con.Close()
        End Try
    End Function

End Class