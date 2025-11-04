Imports System.Windows.Forms
Imports System.Data.Odbc
Imports System.Data
Imports System.Text
Imports System.Drawing
Imports System.Runtime.InteropServices
Imports System.Media

Public Class form_login

    Private Sub form_login_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' Set initial placeholders
        form_login_tb_username.Text = "Username/Email"
        form_login_tb_username.ForeColor = Color.Gray
        usernameTooltipVisible = True

        form_login_tb_password.Text = "Password"
        form_login_tb_password.ForeColor = Color.Gray
        form_login_tb_password.PasswordChar = ControlChars.NullChar
        passwordTooltipVisible = True

        ' Hide icons initially
        form_login_PB_show_password_icon.Visible = False
        form_login_PB_hide_password_icon.Visible = False
    End Sub

    Private Sub form_login_Shown(ByVal sender As Object, ByVal e As EventArgs) _
        Handles MyBase.Shown
        Me.ActiveControl = Nothing
    End Sub

    ' ==============================================================
    ' MAIN LOGIN BUTTON CLICK HANDLER
    ' ==============================================================
    Public Sub form_login_btn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_login_btn_login.Click
        Dim useremail As String = form_login_tb_username.Text.Trim()
        Dim password As String = form_login_tb_password.Text.Trim()

        If useremail = "" OrElse password = "" Then
            MessageBox.Show("Please enter both username/email and password.", _
                            "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        connectMe()
        If con.State <> ConnectionState.Open Then
            MessageBox.Show("Database connection failed.", "Error", _
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Try
            ' --------------------------------------------------------------
            ' Step 1: Get account info (if exists)
            ' --------------------------------------------------------------
            Dim query As String = _
                "SELECT uid, account_type, CONCAT_WS(' ', first_name, middle_name, last_name) AS full_name, " & _
                "failed_attempts, lockout_until FROM accounts_tbl WHERE (username = ? OR email = ?) LIMIT 1"

            Dim uid As Integer = 0
            Dim acctype As String = ""
            Dim fullName As String = ""
            Dim failedAttempts As Integer = 0
            Dim lockoutUntil As Object = Nothing

            Using cmd As New Odbc.OdbcCommand(query, con)
                cmd.Parameters.Add("?", Odbc.OdbcType.VarChar).Value = useremail
                cmd.Parameters.Add("?", Odbc.OdbcType.VarChar).Value = useremail

                Using reader As Odbc.OdbcDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        uid = CInt(reader("uid"))
                        acctype = reader("account_type").ToString()
                        fullName = reader("full_name").ToString()
                        failedAttempts = Convert.ToInt32(reader("failed_attempts"))
                        If Not IsDBNull(reader("lockout_until")) Then
                            lockoutUntil = Convert.ToDateTime(reader("lockout_until"))
                        End If
                    Else
                        MessageBox.Show("Account does not exist!", "Login", _
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                End Using
            End Using

            ' --------------------------------------------------------------
            ' Step 2: Check for active lockout
            ' --------------------------------------------------------------
            If Not lockoutUntil Is Nothing Then
                If DateTime.Now < CType(lockoutUntil, DateTime) Then
                    Dim remaining As Integer = _
                        CInt((CType(lockoutUntil, DateTime) - DateTime.Now).TotalSeconds)
                    MessageBox.Show("You are temporarily locked out for " & remaining & " more seconds.", _
                                    "Locked Out", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Return
                End If
            End If

            ' --------------------------------------------------------------
            ' Step 3: Attempt login
            ' --------------------------------------------------------------
            Dim loginQuery As String = _
                "SELECT uid FROM accounts_tbl WHERE (username = ? OR email = ?) " & _
                "AND (password = SHA2(?, 256) OR pin_code = ?)"
            Dim success As Boolean = False

            Using cmdLogin As New Odbc.OdbcCommand(loginQuery, con)
                cmdLogin.Parameters.Add("?", Odbc.OdbcType.VarChar).Value = useremail
                cmdLogin.Parameters.Add("?", Odbc.OdbcType.VarChar).Value = useremail
                cmdLogin.Parameters.Add("?", Odbc.OdbcType.VarChar).Value = password
                cmdLogin.Parameters.Add("?", Odbc.OdbcType.VarChar).Value = password

                Using readerLogin As Odbc.OdbcDataReader = cmdLogin.ExecuteReader()
                    If readerLogin.Read() Then
                        success = True
                    End If
                End Using
            End Using

            ' --------------------------------------------------------------
            ' Step 4: Handle success/failure
            ' --------------------------------------------------------------
            If success Then
                ' ======================================================
                ' 1️⃣ RESET FAILED ATTEMPTS
                ' ======================================================
                Dim resetQuery As String = _
                    "UPDATE accounts_tbl SET failed_attempts = 0, lockout_until = NULL WHERE uid = ?"
                Using cmdReset As New Odbc.OdbcCommand(resetQuery, con)
                    cmdReset.Parameters.Add("?", Odbc.OdbcType.Int).Value = uid
                    cmdReset.ExecuteNonQuery()
                End Using

                ' ======================================================
                ' 2️⃣ AUTO-FIX ANY OLD LOGS WITHOUT LOG_OUT_TIME
                ' ======================================================
                Try
                    Dim fixOldLogs As String = _
                        "UPDATE accounts_logs_tbl SET log_out_time = NOW() " & _
                        "WHERE name = ? AND log_out_time = '0000-00-00 00:00:00'"
                    Using cmdFix As New Odbc.OdbcCommand(fixOldLogs, con)
                        cmdFix.Parameters.AddWithValue("?", fullName)
                        cmdFix.ExecuteNonQuery()
                    End Using
                Catch exFix As Exception
                    ' Silent fail
                End Try

                ' ======================================================
                ' 3️⃣ INSERT NEW LOGIN RECORD
                ' ======================================================
                Dim logId As Integer = 0
                Dim insertLogQuery As String = _
                    "INSERT INTO accounts_logs_tbl (name, account_type, log_in_time) " & _
                    "VALUES (?, ?, ?)"
                Using cmdInsertLog As New Odbc.OdbcCommand(insertLogQuery, con)
                    cmdInsertLog.Parameters.AddWithValue("?", fullName)
                    cmdInsertLog.Parameters.AddWithValue("?", acctype)
                    cmdInsertLog.Parameters.AddWithValue("?", _
                        Now.ToString("yyyy-MM-dd HH:mm:ss"))
                    cmdInsertLog.ExecuteNonQuery()
                End Using

                ' ======================================================
                ' 4️⃣ RETRIEVE THE NEWLY INSERTED LOG ID
                ' ======================================================
                Try
                    Dim getIdQuery As String = _
                        "SELECT MAX(id) FROM accounts_logs_tbl WHERE name = ? AND account_type = ?"
                    Using cmdGetId As New Odbc.OdbcCommand(getIdQuery, con)
                        cmdGetId.Parameters.AddWithValue("?", fullName)
                        cmdGetId.Parameters.AddWithValue("?", acctype)
                        Dim result As Object = cmdGetId.ExecuteScalar()
                        If Not result Is Nothing AndAlso Not IsDBNull(result) Then
                            logId = Convert.ToInt32(result)
                        End If
                    End Using
                Catch exGetId As Exception
                    logId = 0
                End Try

                ' ======================================================
                ' 5️⃣ OPEN APPROPRIATE FORM WITH LOG ID
                ' ======================================================
                Select Case acctype.ToUpper()
                    Case "ADMIN"
                        Dim f As New form_admin(uid, logId, Me)
                        f.Show()
                    Case "CAPTAIN", "SECRETARY"
                        Dim f As New form_sentiments_list_viewer(uid, logId, Me)
                        f.Show()
                End Select

                Me.Hide()

            Else
                ' ======================================================
                ' LOGIN FAILED - INCREMENT ATTEMPTS
                ' ======================================================
                failedAttempts += 1
                Dim lockoutTime As Object = DBNull.Value

                If failedAttempts >= 5 Then
                    lockoutTime = DateTime.Now.AddMinutes(5)
                    MessageBox.Show("Too many failed attempts. Locked for 5 minutes.", _
                                    "Account Locked", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                Else
                    MessageBox.Show("Invalid password or PIN code!", _
                                    "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If

                ' Update DB with new failed count / lockout
                Dim updateQuery As String = _
                    "UPDATE accounts_tbl SET failed_attempts = ?, lockout_until = ? WHERE uid = ?"
                Using cmdUpdate As New Odbc.OdbcCommand(updateQuery, con)
                    cmdUpdate.Parameters.Add("?", Odbc.OdbcType.Int).Value = failedAttempts
                    If lockoutTime Is DBNull.Value Then
                        cmdUpdate.Parameters.Add("?", Odbc.OdbcType.DateTime).Value = DBNull.Value
                    Else
                        cmdUpdate.Parameters.Add("?", Odbc.OdbcType.DateTime).Value = lockoutTime
                    End If
                    cmdUpdate.Parameters.Add("?", Odbc.OdbcType.Int).Value = uid
                    cmdUpdate.ExecuteNonQuery()
                End Using
            End If

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Login", _
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If Not con Is Nothing AndAlso con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try
    End Sub

    ' A property to hold a reference to the main resident form
    Public ResidentForm As form_resident

    Private Sub form_login_button_minimize_app_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_login_button_minimize_app.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub

    Private Sub form_login_btn_gobackto_form_resident_Click(ByVal sender As System.Object, _
        ByVal e As System.EventArgs) Handles form_login_btn_gobackto_form_resident.Click
        Me.Hide()
        If ResidentForm IsNot Nothing Then
            ResidentForm.Show()
            ResidentForm.BringToFront()
        Else
            MessageBox.Show("Resident form not found.", "Navigation Error", _
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    ' ===========================
    ' USERNAME TEXTBOX - ENTER KEY HANDLER
    ' ===========================
    Private Sub form_login_tb_username_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles form_login_tb_username.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True ' Prevent the "ding" sound

            ' Check if username is filled (and not just the placeholder)
            If form_login_tb_username.Text.Trim() = "" OrElse usernameTooltipVisible Then
                MessageBox.Show("Please fill in your username or email.", "Username Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                form_login_tb_username.Focus()
            Else
                ' Username is filled, move to password field
                form_login_tb_password.Focus()
            End If
        End If
    End Sub

    ' ===========================
    ' PASSWORD TEXTBOX - ENTER KEY HANDLER
    ' ===========================
    Private Sub form_login_tb_password_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles form_login_tb_password.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True ' Prevent the "ding" sound

            ' Check if password is filled (and not just the placeholder)
            If form_login_tb_password.Text.Trim() = "" OrElse passwordTooltipVisible Then
                MessageBox.Show("Please fill in your password.", "Password Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                form_login_tb_password.Focus()
            Else
                ' Both username and password are filled, trigger login
                form_login_btn_Click(form_login_btn_login, EventArgs.Empty)
            End If
        End If
    End Sub

    Private Sub form_login_forgot_password_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles form_login_forgot_password.LinkClicked
        Me.ResetPassword()
    End Sub

    Private Sub ResetPassword()
        Dim usernameOrEmail As String = ""
        Dim storedUID As Integer = 0
        Dim storedAnswerHash As String = ""
        Dim staticQuestion As String = "Who is your favorite music artist?"

        Try
            connectMe()

            ' ============================================================
            ' STEP 1: ENTER USERNAME OR EMAIL
            ' ============================================================
            usernameOrEmail = CustomInputBox("Please enter your Username or Email to begin the recovery process.", _
                                             "Password Recovery - Step 1: Find Account", "")

            If usernameOrEmail Is Nothing OrElse usernameOrEmail.Trim().Length = 0 Then
                MessageBox.Show("Recovery cancelled.", "Recovery", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If

            ' ============================================================
            ' STEP 2: FIND ACCOUNT + SECURITY QUESTION EXISTENCE
            ' ============================================================
            Dim queryUser As String = "SELECT uid, recovery_question, recovery_answer FROM accounts_tbl WHERE (username = ? OR email = ?)"
            Using cmdUser As New OdbcCommand(queryUser, con)
                cmdUser.Parameters.AddWithValue("user1", usernameOrEmail.Trim())
                cmdUser.Parameters.AddWithValue("user2", usernameOrEmail.Trim())

                Using reader As OdbcDataReader = cmdUser.ExecuteReader()
                    If reader.Read() Then
                        storedUID = CInt(reader("uid"))

                        Dim recoveryQuestion As String = ""
                        Dim recoveryAnswer As String = ""

                        If Not IsDBNull(reader("recovery_question")) Then
                            recoveryQuestion = reader("recovery_question").ToString().Trim()
                        End If
                        If Not IsDBNull(reader("recovery_answer")) Then
                            recoveryAnswer = reader("recovery_answer").ToString().Trim()
                        End If
                        reader.Close()

                        ' ============================================================
                        ' STEP 3: VALIDATE SECURITY QUESTION / ANSWER
                        ' ============================================================
                        If recoveryQuestion = "" OrElse recoveryAnswer = "" Then
                            MessageBox.Show("You don't have a security question set. Please contact Admin.", _
                                            "Recovery Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Exit Sub
                        End If

                        ' Ask static question
                        Dim enteredAnswer As String = PasswordInputBox(staticQuestion, "Security Question (Step 2 of 3)")
                        If enteredAnswer Is Nothing OrElse enteredAnswer.Trim().Length = 0 Then
                            MessageBox.Show("Password recovery cancelled.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Exit Sub
                        End If

                        ' Check entered answer (compare hashed form)
                        Dim validAnswer As Boolean = False
                        Dim queryAnswerCheck As String = "SELECT 1 FROM accounts_tbl WHERE uid = ? AND recovery_answer = SHA2(?, 256)"
                        Using cmdAnswerCheck As New OdbcCommand(queryAnswerCheck, con)
                            cmdAnswerCheck.Parameters.AddWithValue("uid", storedUID)
                            cmdAnswerCheck.Parameters.AddWithValue("ans", enteredAnswer.Trim())
                            If cmdAnswerCheck.ExecuteScalar() IsNot Nothing Then
                                validAnswer = True
                            End If
                        End Using

                        If Not validAnswer Then
                            MessageBox.Show("The answer you entered is incorrect. Password recovery failed.", _
                                            "Validation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            Exit Sub
                        End If

                        ' ============================================================
                        ' STEP 4: ENTER NEW PASSWORD
                        ' ============================================================
                        Dim newPass1 As String = ""
                        Dim newPass2 As String = ""
                        Dim passwordMatch As Boolean = False

                        Do
                            newPass1 = PasswordInputBox("Security answer validated. Enter your new password:", _
                                                        "Set New Password (Step 3 of 3)")
                            If newPass1 Is Nothing OrElse newPass1.Trim().Length = 0 Then Exit Sub

                            newPass2 = PasswordInputBox("Re-enter your new password for confirmation:", "Confirm New Password")
                            If newPass2 Is Nothing OrElse newPass2.Trim().Length = 0 Then Exit Sub

                            If newPass1.Trim() <> newPass2.Trim() Then
                                MessageBox.Show("The new passwords do not match. Please try again.", _
                                                "Password Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                Continue Do
                            End If

                            passwordMatch = True
                        Loop While Not passwordMatch

                        ' ============================================================
                        ' STEP 5: UPDATE PASSWORD
                        ' ============================================================
                        Dim queryUpdate As String = "UPDATE accounts_tbl SET password = SHA2(?, 256) WHERE uid = ?"
                        Using cmdUpdate As New OdbcCommand(queryUpdate, con)
                            cmdUpdate.Parameters.AddWithValue("newPass", newPass1.Trim())
                            cmdUpdate.Parameters.AddWithValue("uid", storedUID)

                            If cmdUpdate.ExecuteNonQuery() > 0 Then
                                MessageBox.Show("Your password has been successfully reset! You can now log in with your new password.", _
                                                "Password Reset Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Else
                                MessageBox.Show("Failed to update password in the database.", "Update Error", _
                                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                            End If
                        End Using

                    Else
                        MessageBox.Show("Account not found for the entered username.", _
                                        "Recovery Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("An unexpected error occurred during password recovery: " & ex.Message, _
                            "Recovery Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub



    Public Function CustomInputBox(ByVal prompt As String, ByVal title As String, Optional ByVal defaultText As String = "", Optional ByVal fontSize As Single = 15) As String
        ' Create form
        Dim frm As New Form()
        frm.Width = 500
        frm.Height = 220  ' increased height
        frm.Text = title
        frm.FormBorderStyle = FormBorderStyle.FixedDialog
        frm.StartPosition = FormStartPosition.CenterScreen
        frm.MinimizeBox = False
        frm.MaximizeBox = False

        ' Label for prompt
        Dim lbl As New Label()
        lbl.Left = 20
        lbl.Top = 20
        lbl.Width = 440
        lbl.Height = 60  ' increased height for multi-line
        lbl.Text = prompt
        lbl.Font = New Font("Arial", fontSize, FontStyle.Regular)
        lbl.AutoSize = False
        lbl.TextAlign = ContentAlignment.MiddleLeft

        ' TextBox for input
        Dim txt As New TextBox()
        txt.Left = 20
        txt.Top = 90  ' move down to avoid label overlap
        txt.Width = 440
        txt.Height = 30
        txt.Text = defaultText
        txt.Font = New Font("Arial", fontSize, FontStyle.Regular)

        ' OK button
        Dim btnOk As New Button()
        btnOk.Text = "OK"
        btnOk.Width = 100
        btnOk.Height = 35
        btnOk.Left = 260
        btnOk.Top = 140
        btnOk.DialogResult = DialogResult.OK
        btnOk.Font = New Font("Arial", fontSize, FontStyle.Regular)

        ' Cancel button
        Dim btnCancel As New Button()
        btnCancel.Text = "Cancel"
        btnCancel.Width = 100
        btnCancel.Height = 35
        btnCancel.Left = 370
        btnCancel.Top = 140
        btnCancel.DialogResult = DialogResult.Cancel
        btnCancel.Font = New Font("Arial", fontSize, FontStyle.Regular)

        ' Add controls
        frm.Controls.Add(lbl)
        frm.Controls.Add(txt)
        frm.Controls.Add(btnOk)
        frm.Controls.Add(btnCancel)

        ' Set default buttons
        frm.AcceptButton = btnOk
        frm.CancelButton = btnCancel

        ' Show form
        If frm.ShowDialog() = DialogResult.OK Then
            Return txt.Text
        Else
            Return Nothing
        End If
    End Function

    Public Function PasswordInputBox(ByVal Prompt As String, ByVal Title As String) As String
        Dim promptForm As New Form()
        Dim promptLabel As New Label()
        Dim textBox As New TextBox()
        Dim buttonOk As New Button()
        Dim buttonCancel As New Button()

        Dim unifiedFont As New Font("Arial", 15.75!, FontStyle.Regular)

        ' Form Setup
        With promptForm
            .Text = Title
            .FormBorderStyle = FormBorderStyle.FixedDialog
            .MinimizeBox = False
            .MaximizeBox = False
            .StartPosition = FormStartPosition.CenterScreen
            .ClientSize = New Size(420, 220)
            .AcceptButton = buttonOk
            .CancelButton = buttonCancel
            .Font = unifiedFont
        End With

        ' Label Setup
        With promptLabel
            .Text = Prompt
            .Location = New Point(10, 10)
            .AutoSize = True
            .MaximumSize = New Size(400, 0)
            .Font = unifiedFont
        End With

        ' TextBox Setup
        With textBox
            .PasswordChar = "●"c
            .Location = New Point(10, 80)
            .Size = New Size(390, 35)
            .UseSystemPasswordChar = False
            .Font = unifiedFont
        End With

        ' OK Button
        With buttonOk
            .Text = "OK"
            .Location = New Point(190, 140)
            .Size = New Size(100, 40)
            .DialogResult = DialogResult.OK
            .Font = unifiedFont
        End With

        ' Cancel Button
        With buttonCancel
            .Text = "Cancel"
            .Location = New Point(300, 140)
            .Size = New Size(100, 40)
            .DialogResult = DialogResult.Cancel
            .Font = unifiedFont
        End With

        ' Add Controls
        promptForm.Controls.Add(promptLabel)
        promptForm.Controls.Add(textBox)
        promptForm.Controls.Add(buttonOk)
        promptForm.Controls.Add(buttonCancel)

        ' Show Dialog
        Dim result As DialogResult = promptForm.ShowDialog()

        If result = DialogResult.OK Then
            Return textBox.Text
        Else
            Return ""
        End If
    End Function

    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, ByVal keyData As Keys) As Boolean
        If keyData = (Keys.Alt Or Keys.F4) Then
            ' Simulate clicking the Exit button
            form_login_button_exit_app.PerformClick()
            Return True ' suppress default close
        End If
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    Private Sub form_login_button_exit_app_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) _
        Handles form_login_button_exit_app.Click

        Dim result As DialogResult = MessageBox.Show("Do you want to exit the application?", _
                                                     "Confirm Exit", _
                                                     MessageBoxButtons.YesNo, _
                                                     MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            End
        Else
            Return
        End If

    End Sub

    Public Sub ClearLoginFormFields()
        ' Reset Username
        form_login_tb_username.Text = "Username/Email"
        form_login_tb_username.ForeColor = Color.Gray
        usernameTooltipVisible = True

        ' Reset Password
        form_login_tb_password.Text = "Password"
        form_login_tb_password.ForeColor = Color.Gray
        form_login_tb_password.PasswordChar = ControlChars.NullChar
        passwordTooltipVisible = True
        isPasswordVisible = False

        ' Hide password icons
        form_login_PB_show_password_icon.Visible = False
        form_login_PB_hide_password_icon.Visible = False
    End Sub

    '===================================================== LOGIN UI ===========================================================================
    ' ===========================
    ' PLACEHOLDER / TOOLTIP LOGIC
    ' ===========================

    ' State flags
    Private usernameTooltipVisible As Boolean = True
    Private passwordTooltipVisible As Boolean = True
    Private isPasswordVisible As Boolean = False
    Private isClearingText As Boolean = False

    ' ---------------------------
    ' USERNAME TEXTBOX (UNCHANGED)
    ' ---------------------------
    Private Sub form_login_tb_username_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles form_login_tb_username.GotFocus
        If usernameTooltipVisible Then
            form_login_tb_username.Text = ""
            form_login_tb_username.ForeColor = Color.Black
            usernameTooltipVisible = False
        End If
    End Sub

    Private Sub form_login_tb_username_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles form_login_tb_username.LostFocus
        If form_login_tb_username.Text.Trim() = "" Then
            form_login_tb_username.Text = "Username or Email"
            form_login_tb_username.ForeColor = Color.Gray
            usernameTooltipVisible = True
        End If
    End Sub

    Private Sub form_login_tb_username_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles form_login_tb_username.TextChanged
        ' Nothing special here for username
    End Sub

    ' ---------------------------
    ' PASSWORD TEXTBOX
    ' ---------------------------
    Private Sub form_login_tb_password_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles form_login_tb_password.GotFocus
        ' Clear placeholder only if it's currently showing
        If passwordTooltipVisible Then
            isClearingText = True

            passwordTooltipVisible = False
            form_login_tb_password.PasswordChar = ControlChars.NullChar
            form_login_tb_password.Text = ""                    ' Remove "Password"
            form_login_tb_password.ForeColor = Color.Black

            isClearingText = False
        End If

        ' Always start masked when focusing after reset
        If Not isPasswordVisible Then
            form_login_tb_password.PasswordChar = "●"c
        End If

        ' Hide icons if empty
        If form_login_tb_password.Text.Trim() = "" Then
            form_login_PB_show_password_icon.Visible = False
            form_login_PB_hide_password_icon.Visible = False
        End If
    End Sub

    Private Sub form_login_tb_password_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles form_login_tb_password.LostFocus
        ' Only restore placeholder when textbox is empty
        If form_login_tb_password.Text.Trim() = "" Then
            form_login_tb_password.PasswordChar = ControlChars.NullChar
            form_login_tb_password.Text = "Password"
            form_login_tb_password.ForeColor = Color.Gray

            passwordTooltipVisible = True
            isPasswordVisible = False

            form_login_PB_show_password_icon.Visible = False
            form_login_PB_hide_password_icon.Visible = False
        End If
    End Sub

    Private Sub form_login_tb_password_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles form_login_tb_password.TextChanged
        ' Ignore clearing or placeholder mode
        If isClearingText OrElse passwordTooltipVisible Then Exit Sub

        ' ===========================
        ' When user deletes everything
        ' ===========================
        If form_login_tb_password.Text.Trim() = "" Then
            ' Reset everything back to default "hidden" state
            isPasswordVisible = False
            form_login_tb_password.PasswordChar = "●"c

            ' Hide icons entirely (so user must click show again)
            form_login_PB_show_password_icon.Visible = False
            form_login_PB_hide_password_icon.Visible = False

            Exit Sub
        End If

        ' ===========================
        ' Normal typing behavior
        ' ===========================
        If form_login_tb_password.TextLength > 0 Then
            ' Show proper icon
            If isPasswordVisible Then
                form_login_PB_show_password_icon.Visible = False
                form_login_PB_hide_password_icon.Visible = True
            Else
                form_login_PB_show_password_icon.Visible = True
                form_login_PB_hide_password_icon.Visible = False
            End If
        End If
    End Sub

    ' ---------------------------
    ' PASSWORD ICONS
    ' ---------------------------
    Private Sub form_login_PB_show_password_icon_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles form_login_PB_show_password_icon.Click
        form_login_tb_password.PasswordChar = ControlChars.NullChar
        form_login_PB_show_password_icon.Visible = False
        form_login_PB_hide_password_icon.Visible = True
        isPasswordVisible = True
    End Sub

    Private Sub form_login_PB_hide_password_icon_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles form_login_PB_hide_password_icon.Click
        form_login_tb_password.PasswordChar = "●"c
        form_login_PB_hide_password_icon.Visible = False
        form_login_PB_show_password_icon.Visible = True
        isPasswordVisible = False
    End Sub
End Class
