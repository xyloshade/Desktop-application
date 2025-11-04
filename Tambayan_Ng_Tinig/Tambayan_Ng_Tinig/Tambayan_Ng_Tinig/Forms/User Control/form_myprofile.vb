Imports System.Windows.Forms
Imports System.Data.Odbc
Imports System.Data
Imports System.Drawing
Imports System.Collections.Generic
Imports System.Globalization

Public Class form_myprofile

    Private _parentForm As Form
    Private _uid As Integer

    ' Accept ANY parent form (Secretary or Captain)
    Public Sub New(ByVal parent As Form, ByVal userId As Integer)
        InitializeComponent()
        _parentForm = parent
        _uid = userId
    End Sub

    Public Sub New()
        InitializeComponent()
    End Sub

    Public ReadOnly Property UserID() As Integer
        Get
            Return _uid
        End Get
    End Property

    Private Sub form_secretary_myprofile_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        Me.GetUserData()
        Me.SetPinCodeButtonText()
    End Sub

    Private Sub GetUserData()
        Dim reader As OdbcDataReader = Nothing

        Try
            connectMe()

            Dim query As String = "SELECT first_name, middle_name, last_name, username, email, contact_number, recovery_question, recovery_answer " & _
                                  "FROM accounts_tbl WHERE uid = ?"

            Using cmd As New OdbcCommand(query, con)
                ' Add the UserID parameter (ODBC uses positional ? — parameter name is ignored but required)
                cmd.Parameters.AddWithValue("@uid", Me.UserID)

                reader = cmd.ExecuteReader()

                If reader.Read() Then

                    ' 1. Construct Full Name
                    Dim firstName As String = ""
                    Dim middleName As String = ""
                    Dim lastName As String = ""

                    If Not IsDBNull(reader("first_name")) Then firstName = reader("first_name").ToString()
                    If Not IsDBNull(reader("middle_name")) Then middleName = reader("middle_name").ToString()
                    If Not IsDBNull(reader("last_name")) Then lastName = reader("last_name").ToString()

                    Dim fullName As String = firstName.Trim()
                    If middleName.Trim().Length > 0 Then
                        fullName &= " " & middleName.Substring(0, 1) & "."
                    End If
                    fullName &= " " & lastName.Trim()

                    Me.form_secretary_myprofile_label_name_display.Text = fullName.Trim()

                    ' 2. Username
                    Me.form_secretary_myprofile_label_username_display.Text = reader("username").ToString()

                    ' 3. Email
                    Me.form_secretary_myprofile_label_email_display.Text = reader("email").ToString()

                    ' 4. Contact Number
                    Me.form_secretary_myprofile_label_contactnumber_display.Text = reader("contact_number").ToString()

                    ' 5. Static Security Question display
                    Dim staticQuestion As String = "Who is your favorite music artist?"
                    Dim recoveryAnswer As String = ""

                    ' ✅ Safe handling to avoid null column crash
                    Try
                        If Not IsDBNull(reader("recovery_answer")) Then
                            recoveryAnswer = reader("recovery_answer").ToString().Trim()
                        End If
                    Catch ex As Exception
                        recoveryAnswer = ""
                    End Try

                    ' Always show static question
                    Me.form_secretary_myprofile_label_acc_recovery_question_display.Text = staticQuestion
                    Me.form_secretary_myprofile_label_acc_recovery_question_display.Visible = True

                    ' Button text depending on whether recovery answer exists
                    If recoveryAnswer = "" Then
                        Me.form_secretary_myprofile_button_changeorset_recoveryquestion.Text = "Answer"
                    Else
                        Me.form_secretary_myprofile_button_changeorset_recoveryquestion.Text = "Change"
                    End If

                Else
                    MessageBox.Show("Error: User data not found for ID: " & Me.UserID, "Data Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            End Using

        Catch ex As Exception
            MessageBox.Show("Database Error in GetUserData: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If reader IsNot Nothing Then reader.Close()
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub


    Private Sub SetPinCodeButtonText()
        If Me.DoesPinCodeExist() Then
            Me.form_secretary_myprofile_button_changeorset_pincode.Text = "Change PIN Code"
        Else
            ' Changed from "Set Pin Code" to "Insert Pin Code"
            Me.form_secretary_myprofile_button_changeorset_pincode.Text = "Set PIN Code"
        End If
    End Sub

    Public Sub SetRecoveryQuestionButtonText()
        If Me.DoesRecoveryQuestionExist() Then
            form_secretary_myprofile_button_changeorset_recoveryquestion.Text = "Change Question"
        Else
            form_secretary_myprofile_button_changeorset_recoveryquestion.Text = "Create Question"
        End If
    End Sub

    '======================================================= BUTTONS ======================================================================================================='
    Private Sub form_secretary_myprofile_button_change_username_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_secretary_myprofile_button_change_username.Click

        Dim currentPassword As String = ""
        Dim newUsername1 As String = ""
        Dim newUsername2 As String = ""
        Dim newUsername As String = ""
        Dim authSuccess As Boolean = False
        Dim validInput As Boolean = False

        Dim currentDisplayedUsername As String = Me.form_secretary_myprofile_label_username_display.Text.Trim()

        ' -------------------------------------------------------------------------
        ' STEP 1: AUTHENTICATION (No change)
        ' -------------------------------------------------------------------------
        Do While Not authSuccess
            currentPassword = Me.PasswordInputBox("Please enter your current password to authorize the change.", "Authorization Required")

            If String.IsNullOrEmpty(currentPassword) OrElse currentPassword.Trim().Length = 0 Then
                If MessageBox.Show("You did not enter your password. Do you want to **cancel** the username change process?", "Confirm Cancellation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    MessageBox.Show("Username change aborted.", "Change Aborted", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Exit Sub
                Else
                    Continue Do
                End If
            End If

            If Me.IsPasswordValid(currentPassword) Then
                authSuccess = True
            Else
                MessageBox.Show("Current password is incorrect. Please try again or press Cancel.", "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Continue Do
            End If
        Loop

        ' -------------------------------------------------------------------------
        ' STEP 2 & 3: DATA COLLECTION, VALIDATION, AND UPDATE (WITH LOOP)
        ' -------------------------------------------------------------------------
        Do While Not validInput

            ' 2A. Input New Username 1
            newUsername1 = InputBox("Authentication successful. Please enter your new desired username.", "New Username (Step 1 of 2)", "")
            newUsername = newUsername1.Trim()

            ' FIX 1: Check for Null/Empty OR only Whitespace
            If String.IsNullOrEmpty(newUsername1) OrElse newUsername1.Trim().Length = 0 Then
                If MessageBox.Show("You did not enter a username. Do you want to CANCEL the change process?", "Confirm Cancellation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    MessageBox.Show("Username change cancelled.", "Change Aborted", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Exit Sub
                Else
                    Continue Do ' Loop back to 2A (newUsername1 input)
                End If
            End If

            ' ***************************************************************
            ' *** MODIFIED 3B: CHECK IF SAME AS CURRENT (EXIT IMMEDIATELY) ***
            ' ***************************************************************
            If newUsername.Equals(currentDisplayedUsername, StringComparison.OrdinalIgnoreCase) Then
                MessageBox.Show("The username you entered is the same as your current username. No change will be made.", "No Change Made", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub ' <-- Exits the subroutine immediately
            End If

            ' 2B. Input New Username 2
            newUsername2 = InputBox("Please re-enter your new desired username for confirmation.", "New Username (Step 2 of 2)", "")

            ' FIX 2: Check for Null/Empty OR only Whitespace
            If String.IsNullOrEmpty(newUsername2) OrElse newUsername2.Trim().Length = 0 Then
                If MessageBox.Show("You did not re-enter the username for confirmation. Do you want to CANCEL the change process?", "Confirm Cancellation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    MessageBox.Show("Username change cancelled.", "Change Aborted", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Exit Sub
                Else
                    Continue Do ' Loop back to 2A (newUsername1 input)
                End If
            End If

            ' 3A. Check if fields match
            If newUsername.Trim() <> newUsername2.Trim() Then
                MessageBox.Show("The new usernames you entered do not match. Please try again.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Continue Do
            End If

            ' 3C. Check database for uniqueness (for ALL OTHER users)
            If Not Me.IsUsernameUnique(newUsername) Then
                MessageBox.Show("The username '" & newUsername & "' is already taken by another account. Please choose another.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Continue Do
            End If

            validInput = True

        Loop ' End of Do While Not validInput

        ' -------------------------------------------------------------------------
        ' STEP 4: DATABASE UPDATE (No change)
        ' -------------------------------------------------------------------------
        If Me.UpdateUsernameInDB(newUsername) Then
            MessageBox.Show("Username successfully updated to '" & newUsername & "'! You will see the change after this window closes.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.GetUserData()
        Else
            MessageBox.Show("Failed to update username due to a database error. Please try again.", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If

    End Sub

    Private Sub form_secretary_myprofile_button_change_email_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_secretary_myprofile_button_change_email.Click

        Dim currentPassword As String = ""
        Dim newEmail1 As String = ""
        Dim newEmail2 As String = ""
        Dim newEmail As String = ""
        Dim authSuccess As Boolean = False
        Dim validInput As Boolean = False

        Dim currentDisplayedEmail As String = Me.form_secretary_myprofile_label_email_display.Text.Trim()

        ' -------------------------------------------------------------------------
        ' STEP 1: AUTHENTICATION (No change)
        ' -------------------------------------------------------------------------
        Do While Not authSuccess
            currentPassword = Me.PasswordInputBox("Please enter your current password to authorize the email change.", "Authorization Required")

            If String.IsNullOrEmpty(currentPassword) OrElse currentPassword.Trim().Length = 0 Then
                If MessageBox.Show("You did not enter your password. Do you want to **cancel** the email change process?", "Confirm Cancellation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    MessageBox.Show("Email change aborted.", "Change Aborted", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Exit Sub
                Else
                    Continue Do ' Loop back to password prompt
                End If
            End If

            If Me.IsPasswordValid(currentPassword) Then
                authSuccess = True
            Else
                MessageBox.Show("Current password is incorrect. Please try again or press Cancel.", "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Continue Do
            End If
        Loop

        ' -------------------------------------------------------------------------
        ' STEP 2 & 3: DATA COLLECTION, VALIDATION, AND UPDATE (WITH LOOP)
        ' -------------------------------------------------------------------------
        Do While Not validInput

            ' 2A. Input New Email 1
            newEmail1 = InputBox("Authentication successful. Please enter your new desired email address.", "New Email (Step 1 of 2)", "")
            newEmail = newEmail1.Trim()

            ' FIX 1: Check for Empty/Cancel
            If String.IsNullOrEmpty(newEmail1) OrElse newEmail1.Trim().Length = 0 Then
                If MessageBox.Show("You did not enter an email address. Do you want to CANCEL the change process?", "Confirm Cancellation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    MessageBox.Show("Email change cancelled.", "Change Aborted", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Exit Sub
                Else
                    Continue Do ' Loop back to the start of email input (2A)
                End If
            End If

            ' ***************************************************************
            ' *** MODIFIED 3B: CHECK IF SAME AS CURRENT (EXIT IMMEDIATELY) ***
            ' ***************************************************************
            If newEmail.Equals(currentDisplayedEmail, StringComparison.OrdinalIgnoreCase) Then
                MessageBox.Show("The email you entered is the same as your current email. No change will be made.", "No Change Made", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub ' <-- Exits the subroutine immediately
            End If

            ' 2B. Input New Email 2
            newEmail2 = InputBox("Please re-enter your new desired email address for confirmation.", "New Email (Step 2 of 2)", "")

            ' FIX 2: Check for Empty/Cancel
            If String.IsNullOrEmpty(newEmail2) OrElse newEmail2.Trim().Length = 0 Then
                If MessageBox.Show("You did not re-enter the email address for confirmation. Do you want to CANCEL the change process?", "Confirm Cancellation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    MessageBox.Show("Email change cancelled.", "Change Aborted", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Exit Sub
                Else
                    Continue Do ' Loop back to the start of email input (2A)
                End If
            End If

            ' 3A. Check if fields match
            If newEmail.Trim() <> newEmail2.Trim() Then
                MessageBox.Show("The new email addresses you entered do not match. Please try again.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Continue Do
            End If

            ' 3C. Check database for uniqueness (for ALL OTHER users)
            If Not Me.IsEmailUnique(newEmail) Then
                MessageBox.Show("The email address '" & newEmail & "' is already registered to another account. Please choose another.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Continue Do
            End If

            validInput = True

        Loop ' End of Do While Not validInput

        ' -------------------------------------------------------------------------
        ' STEP 4: DATABASE UPDATE (No change)
        ' -------------------------------------------------------------------------
        If Me.UpdateEmailInDB(newEmail) Then
            MessageBox.Show("Email address successfully updated to '" & newEmail & "'!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.GetUserData()
        Else
            MessageBox.Show("Failed to update email due to a database error. Please try again.", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If

    End Sub

    Private Sub form_secretary_myprofile_button_change_contactnumber_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_secretary_myprofile_button_change_contactnumber.Click

        Dim newContactNo1 As String = ""
        Dim newContactNo2 As String = ""
        Dim newContactNo As String = ""
        Dim validInput As Boolean = False

        ' Get the currently displayed contact number for comparison
        Dim currentDisplayedContactNo As String = form_secretary_myprofile_label_contactnumber_display.Text.Trim()

        ' -------------------------------------------------------------------------
        ' STEP 1: DATA COLLECTION AND VALIDATION (WITH LOOP)
        ' -------------------------------------------------------------------------
        Do While Not validInput

            ' 1A. Input New Contact Number 1
            newContactNo1 = InputBox("Please enter your new 11-digit contact number. Only numbers 0-9 are allowed.", "New Contact Number (Step 1 of 2)", "")
            newContactNo = newContactNo1.Trim()

            ' 1. Check for Cancel/Empty Input
            If String.IsNullOrEmpty(newContactNo) OrElse newContactNo.Length = 0 Then
                If MessageBox.Show("You did not enter a contact number. Do you want to **cancel** the change process?", "Confirm Cancellation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    MessageBox.Show("Contact number change cancelled.", "Change Aborted", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Exit Sub
                Else
                    Continue Do ' Loop back to 1A
                End If
            End If

            ' 2. VALIDATION: Check if same as current contact number
            If newContactNo.Equals(currentDisplayedContactNo, StringComparison.OrdinalIgnoreCase) Then
                MessageBox.Show("The contact number you entered is the same as your current number. No change will be made.", "No Change Made", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub ' Exits immediately
            End If

            ' ***************************************************************
            ' *** NEW VALIDATION 3: Check if all characters are numeric ***
            ' ***************************************************************
            ' Note: IsNumeric is standard VB function, but it can sometimes accept symbols (like e, or currency).
            ' A more strict check would use regex or a loop, but IsNumeric is common in VB.NET.
            If Not IsNumeric(newContactNo) Then
                MessageBox.Show("The contact number must contain **only numeric digits (0-9)** and no spaces or letters. Please try again.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Continue Do ' Loop back to 1A
            End If

            ' ***************************************************************
            ' *** NEW VALIDATION 4: Check for exactly 11-digit length ***
            ' ***************************************************************
            If newContactNo.Length <> 11 Then
                MessageBox.Show("The contact number must be **exactly 11 digits long**. Please try again.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Continue Do ' Loop back to 1A
            End If

            ' 1B. Input New Contact Number 2
            newContactNo2 = InputBox("Please re-enter your new contact number for confirmation. Must be 11 numeric digits.", "New Contact Number (Step 2 of 2)", "")

            ' 5. Check for Cancel/Empty Input
            If String.IsNullOrEmpty(newContactNo2) OrElse newContactNo2.Trim().Length = 0 Then
                If MessageBox.Show("You did not re-enter the contact number for confirmation. Do you want to **cancel** the change process?", "Confirm Cancellation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    MessageBox.Show("Contact number change cancelled.", "Change Aborted", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Exit Sub
                Else
                    Continue Do ' Loop back to the start of contact number input (1A)
                End If
            End If

            ' 6. VALIDATION: Check for 11-digit length (second input)
            If newContactNo2.Trim().Length <> 11 Then
                MessageBox.Show("The re-entered contact number must be exactly 11 digits long. Please try again.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Continue Do ' Loop back to 1A
            End If

            ' 7. VALIDATION: Check if all characters are numeric (second input)
            If Not IsNumeric(newContactNo2.Trim()) Then
                MessageBox.Show("The re-entered contact number must contain only numeric digits (0-9). Please try again.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Continue Do ' Loop back to 1A
            End If

            ' 8. VALIDATION: Check if fields match
            If newContactNo.Trim() <> newContactNo2.Trim() Then
                MessageBox.Show("The new contact numbers you entered do not match. Please try again.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Continue Do
            End If

            ' All checks passed
            validInput = True

        Loop ' End of Do While Not validInput

        ' -------------------------------------------------------------------------
        ' STEP 2: DATABASE UPDATE (No Change)
        ' -------------------------------------------------------------------------

        If Me.UpdateContactNumberInDB(newContactNo) Then
            MessageBox.Show("Contact number successfully updated to '" & newContactNo & "'!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.GetUserData()
        Else
            MessageBox.Show("Failed to update contact number due to a database error. Please try again.", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If

    End Sub

    Private Sub form_secretary_myprofile_button_change_password_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_secretary_myprofile_button_change_password.Click

        Dim currentPassword As String = ""
        Dim newPassword1 As String = ""
        Dim newPassword2 As String = ""
        Dim newPassword As String = ""
        Dim authSuccess As Boolean = False
        Dim validInput As Boolean = False

        ' -------------------------------------------------------------------------
        ' STEP 1: AUTHENTICATION - Input Current Password (No Change)
        ' -------------------------------------------------------------------------
        Do While Not authSuccess

            currentPassword = Me.PasswordInputBox("Please enter your current password to authorize the password change.", "Authorization Required")

            If String.IsNullOrEmpty(currentPassword) OrElse currentPassword.Trim().Length = 0 Then
                If MessageBox.Show("You did not enter your password. Do you want to **cancel** the password change process?", "Confirm Cancellation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    MessageBox.Show("Password change aborted.", "Change Aborted", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Exit Sub
                Else
                    Continue Do
                End If
            End If

            If Me.IsPasswordValid(currentPassword) Then
                authSuccess = True
            Else
                MessageBox.Show("Current password is incorrect. Please try again or press Cancel.", "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Continue Do
            End If

        Loop

        ' -------------------------------------------------------------------------
        ' STEP 2 & 3: DATA COLLECTION, VALIDATION, AND UPDATE (No Change)
        ' -------------------------------------------------------------------------
        Do While Not validInput

            newPassword1 = Me.PasswordInputBox("Authentication successful. Enter your new desired password.", "New Password (Step 1 of 2)")
            newPassword = newPassword1.Trim()

            If String.IsNullOrEmpty(newPassword) OrElse newPassword.Length = 0 Then
                If MessageBox.Show("You did not enter a new password. Do you want to **cancel** the change process?", "Confirm Cancellation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    MessageBox.Show("Password change cancelled.", "Change Aborted", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Exit Sub
                Else
                    Continue Do
                End If
            End If

            If Me.IsPasswordValid(newPassword) Then
                MessageBox.Show("The new password cannot be the same as your current password. No change will be made.", "No Change Made", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If

            newPassword2 = Me.PasswordInputBox("Please re-enter your new password for confirmation.", "New Password (Step 2 of 2)")

            If String.IsNullOrEmpty(newPassword2) OrElse newPassword2.Trim().Length = 0 Then
                If MessageBox.Show("You did not re-enter the new password. Do you want to **cancel** the change process?", "Confirm Cancellation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    MessageBox.Show("Password change cancelled.", "Change Aborted", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Exit Sub
                Else
                    Continue Do
                End If
            End If

            If newPassword.Trim() <> newPassword2.Trim() Then
                MessageBox.Show("The new passwords you entered do not match. Please try again.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Continue Do
            End If

            validInput = True

        Loop

        ' -------------------------------------------------------------------------
        ' STEP 4: DATABASE UPDATE
        ' -------------------------------------------------------------------------
        If Me.UpdatePasswordInDB(newPassword) Then
            MessageBox.Show("Password successfully updated! Please remember your new login details.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            MessageBox.Show("Failed to update password due to a database error. Please try again.", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If

    End Sub

    Private Sub form_secretary_myprofile_button_changeorset_pincode_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_secretary_myprofile_button_changeorset_pincode.Click

        Dim currentPinCode As String = ""
        Dim newPinCode1 As String = ""
        Dim newPinCode2 As String = ""
        Dim newPinCode As String = ""
        Dim authSuccess As Boolean = False
        Dim validInput As Boolean = False
        Dim isSettingNew As Boolean = Not Me.DoesPinCodeExist() ' Determine if this is a 'set' or 'change' operation
        Dim inputAbort As Boolean = False ' Flag to abort the whole process

        ' -------------------------------------------------------------------------
        ' STEP 1: AUTHENTICATION - ONLY RUNS IF A PIN ALREADY EXISTS
        ' -------------------------------------------------------------------------
        If Not isSettingNew Then
            ' PIN already exists, we must authenticate the current PIN
            Do
                currentPinCode = Me.PasswordInputBox("Please enter your current PIN code to authorize the change (numbers only).", "PIN Authorization Required")
                currentPinCode = currentPinCode.Trim() ' Clean up input

                ' A. Check for Cancel/Empty
                If String.IsNullOrEmpty(currentPinCode) Then
                    If MessageBox.Show("You did not enter the current PIN. Do you want to **cancel** the PIN change process?", "Confirm Cancellation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                        inputAbort = True
                        Exit Do ' Exit authentication loop
                    Else
                        Continue Do ' Loop back to PIN prompt
                    End If
                End If

                ' B. Validate Format (Numeric only)
                If Not IsNumeric(currentPinCode) Then
                    MessageBox.Show("The PIN code must contain **only numbers (0-9)**. Please try again.", "Format Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Continue Do ' Loop back to PIN prompt
                End If

                ' C. Check for validity (Authentication)
                If Me.IsPinValid(currentPinCode) Then
                    authSuccess = True ' Exit the authorization loop
                Else
                    MessageBox.Show("Current PIN code is incorrect. Please try again or press Cancel.", "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Continue Do
                End If

            Loop While Not authSuccess

            If inputAbort Then Exit Sub ' Abort the entire subroutine

        End If

        ' -------------------------------------------------------------------------
        ' STEP 2 & 3: DATA COLLECTION, VALIDATION, AND UPDATE
        ' -------------------------------------------------------------------------
        Do While Not validInput

            Dim promptTitle As String = If(isSettingNew, "Set New PIN Code (Step 1 of 2)", "New PIN Code (Step 1 of 2)")
            newPinCode1 = Me.PasswordInputBox("Enter your new desired PIN code (numbers only).", promptTitle)
            newPinCode = newPinCode1.Trim()

            ' A. Check for Cancel/Empty
            If String.IsNullOrEmpty(newPinCode) Then
                If MessageBox.Show("You did not enter a new PIN code. Do you want to **cancel** the process?", "Confirm Cancellation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    MessageBox.Show("PIN operation cancelled.", "Change Aborted", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Exit Sub
                Else
                    Continue Do ' Loop back to 2A
                End If
            End If

            ' B. Validate Format (Numeric only)
            If Not IsNumeric(newPinCode) Then
                MessageBox.Show("The new PIN code must contain **only numbers (0-9)**. Please try again.", "Format Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Continue Do ' Loop back to new PIN prompt
            End If

            ' VALIDATION 1: Check if new PIN is the same as the current PIN (ONLY IF A PIN EXISTS)
            If Not isSettingNew AndAlso Me.IsPinValid(newPinCode) Then
                MessageBox.Show("The new PIN code cannot be the same as your current PIN. No change will be made.", "No Change Made", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub ' Exit immediately
            End If

            ' 2B. Input New PIN Code 2 (Confirmation)
            newPinCode2 = Me.PasswordInputBox("Please re-enter your new PIN code for confirmation.", "New PIN Code (Step 2 of 2)")
            newPinCode2 = newPinCode2.Trim()

            ' C. Check for Cancel/Empty on confirmation
            If String.IsNullOrEmpty(newPinCode2) Then
                If MessageBox.Show("You did not re-enter the new PIN code. Do you want to **cancel** the process?", "Confirm Cancellation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    MessageBox.Show("PIN operation cancelled.", "Change Aborted", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Exit Sub
                Else
                    Continue Do ' Loop back to the start of new PIN input (2A)
                End If
            End If

            ' D. Validate Format for confirmation input
            If Not IsNumeric(newPinCode2) Then
                MessageBox.Show("The confirmation PIN must contain **only numbers (0-9)**. Please restart the New PIN entry.", "Format Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Continue Do ' Loop back to the start of new PIN input (2A)
            End If

            ' VALIDATION 2: Check if fields match
            If newPinCode <> newPinCode2 Then
                MessageBox.Show("The new PIN codes you entered do not match. Please try again.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Continue Do
            End If

            ' All checks passed
            validInput = True

        Loop ' End of Do While Not validInput

        ' -------------------------------------------------------------------------
        ' STEP 4: DATABASE UPDATE
        ' -------------------------------------------------------------------------
        If Me.UpdatePinCodeInDB(newPinCode) Then
            MessageBox.Show("PIN code successfully updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.SetPinCodeButtonText() ' Refresh the button text to 'Change Pincode'

        Else
            MessageBox.Show("Failed to update PIN code due to a database error. Please try again.", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If

    End Sub

    Private Sub form_secretary_myprofile_button_changeorset_recoveryquestion_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_secretary_myprofile_button_changeorset_recoveryquestion.Click
        Dim staticQuestion As String = "Who is your favorite music artist?"
        Dim hasAnswer As Boolean = Me.DoesRecoveryQuestionExist()
        Dim promptTitle As String = If(hasAnswer, "Change Security Answer", "Set Security Answer")
        Dim newAnswer1 As String = ""
        Dim newAnswer2 As String = ""

        ' STEP 1: Input and confirm the answer (no question popup anymore)
        Do
            newAnswer1 = Me.PasswordInputBox("Enter your answer to: """ & staticQuestion & """", promptTitle & " (Step 1 of 2)")

            If newAnswer1 Is Nothing OrElse newAnswer1.Trim().Length = 0 Then
                If MessageBox.Show("You did not enter an answer. Do you want to cancel?", "Cancel?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    Exit Sub
                Else
                    Continue Do
                End If
            End If

            newAnswer2 = Me.PasswordInputBox("Please re-enter your answer for confirmation.", promptTitle & " (Step 2 of 2)")

            If newAnswer2 Is Nothing OrElse newAnswer2.Trim().Length = 0 Then
                MessageBox.Show("You did not confirm your answer. Please try again.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Continue Do
            End If

            If newAnswer1.Trim() <> newAnswer2.Trim() Then
                MessageBox.Show("The answers do not match. Please try again.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Continue Do
            End If

            Exit Do
        Loop

        ' STEP 2: Save the answer to the database
        Try
            connectMe()

            Dim query As String = "UPDATE accounts_tbl SET recovery_question = ?, recovery_answer = SHA2(?, 256) WHERE uid = ?"
            Using cmd As New OdbcCommand(query, con)
                cmd.Parameters.AddWithValue("question", staticQuestion)
                cmd.Parameters.AddWithValue("answer", newAnswer1.Trim())
                cmd.Parameters.AddWithValue("uid", Me.UserID)

                If cmd.ExecuteNonQuery() > 0 Then
                    MessageBox.Show("Your security answer has been saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Me.form_secretary_myprofile_label_acc_recovery_question_display.Text = staticQuestion
                    Me.form_secretary_myprofile_button_changeorset_recoveryquestion.Text = "Change"
                Else
                    MessageBox.Show("Failed to save your security answer. Please try again.", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End Using

        Catch ex As Exception
            MessageBox.Show("Database error while saving your answer: " & ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then con.Close()
        End Try

        ' Refresh the profile to show the correct button text
        Me.GetUserData()
    End Sub

    Private Sub form_secretary_myprofile_button_close_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_secretary_myprofile_button_close.Click
        ' Show the parent form again when closing
        If _parentForm IsNot Nothing Then
            _parentForm.Show()
            _parentForm.BringToFront()
        End If
        Me.Close()
    End Sub

    '==================================================== FUNCTIONS ================================================================='

    Private Function IsPasswordValid(ByVal enteredPassword As String) As Boolean

        Dim isValid As Boolean = False

        Try
            connectMe()

            ' Query checks if the user's stored password HASH (or pin_code) matches 
            ' the SHA256 HASH of the enteredPassword.
            ' This replicates the logic from your form_login.
            Dim query As String = "SELECT 1 FROM accounts_tbl WHERE uid = ? AND (password = SHA2(?, 256) OR pin_code = ?)"

            Using cmd As New OdbcCommand(query, con)
                ' Parameter 1: uid (for the current user)
                cmd.Parameters.AddWithValue("uid", Me.UserID)

                ' Parameter 2: Password (will be hashed by MySQL's SHA2(?, 256))
                cmd.Parameters.AddWithValue("password_hash", enteredPassword)

                ' Parameter 3: Pin Code (in case they typed the pin instead of the full password)
                cmd.Parameters.AddWithValue("pin_code", enteredPassword)

                Using reader As OdbcDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        isValid = True ' A matching row was found
                    End If
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error checking password in DB: " & ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            isValid = False
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then con.Close()
        End Try

        Return isValid

    End Function

    Private Function IsUsernameUnique(ByVal newUsername As String) As Boolean

        Dim count As Integer = 0
        Try
            connectMe()

            ' Check if any user *other than the current one* has this username
            Dim query As String = "SELECT COUNT(*) FROM accounts_tbl WHERE username = ? AND uid <> ?"

            Using cmd As New OdbcCommand(query, con)
                cmd.Parameters.AddWithValue("username", newUsername)
                cmd.Parameters.AddWithValue("uid", Me.UserID)

                count = CInt(cmd.ExecuteScalar())
            End Using

        Catch ex As Exception
            MessageBox.Show("Error checking username uniqueness: " & ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then con.Close()
        End Try

        Return count = 0 ' Unique if count is 0
    End Function

    Private Function UpdateUsernameInDB(ByVal newUsername As String) As Boolean

        Try
            connectMe()

            Dim query As String = "UPDATE accounts_tbl SET username = ? WHERE uid = ?"

            Using cmd As New OdbcCommand(query, con)

                cmd.Parameters.Add("newUsername", OdbcType.VarChar).Value = newUsername

                cmd.Parameters.Add("uid", OdbcType.Int).Value = Me.UserID

                Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                Return rowsAffected > 0

            End Using

        Catch ex As Exception

            Return False
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then con.Close()
        End Try

        Return False
    End Function

    Public Function PasswordInputBox(ByVal Prompt As String, ByVal Title As String) As String

        Dim promptForm As New Form()
        Dim promptLabel As New Label()
        Dim textBox As New TextBox()
        Dim buttonOk As New Button()
        Dim buttonCancel As New Button()

        ' Form Setup
        With promptForm
            .Text = Title
            .FormBorderStyle = FormBorderStyle.FixedDialog
            .MinimizeBox = False
            .MaximizeBox = False
            .StartPosition = FormStartPosition.CenterScreen
            .ClientSize = New Size(300, 150)
            .AcceptButton = buttonOk
            .CancelButton = buttonCancel
        End With

        ' Label Setup
        With promptLabel
            .Text = Prompt
            .Location = New Point(10, 10)
            .AutoSize = True
            .MaximumSize = New Size(280, 0) ' Allow wrapping
        End With

        ' TextBox Setup (THE KEY CHANGE IS HERE)
        With textBox
            .PasswordChar = "●"c ' Sets the password mask character to '●'
            .Location = New Point(10, 50)
            .Size = New Size(280, 20)
            .UseSystemPasswordChar = False ' Ensure PasswordChar is used
        End With

        ' Button Setup
        With buttonOk
            .Text = "OK"
            .Location = New Point(100, 95)
            .Size = New Size(80, 30)
            .DialogResult = DialogResult.OK
        End With

        With buttonCancel
            .Text = "Cancel"
            .Location = New Point(190, 95)
            .Size = New Size(80, 30)
            .DialogResult = DialogResult.Cancel
        End With

        ' Add Controls
        promptForm.Controls.Add(promptLabel)
        promptForm.Controls.Add(textBox)
        promptForm.Controls.Add(buttonOk)
        promptForm.Controls.Add(buttonCancel)

        ' Show the dialog and get the result
        Dim result As DialogResult = promptForm.ShowDialog()

        If result = DialogResult.OK Then
            Return textBox.Text ' Return the entered text
        Else
            Return "" ' Return empty string if cancelled
        End If

    End Function

    Private Function IsEmailUnique(ByVal newEmail As String) As Boolean

        Dim count As Integer = 0
        Try
            connectMe()

            ' Check if any user *other than the current one* has this email
            ' We assume email is stored in the accounts_tbl table
            Dim query As String = "SELECT COUNT(*) FROM accounts_tbl WHERE email = ? AND uid <> ?"

            Using cmd As New OdbcCommand(query, con)
                cmd.Parameters.Add("email", OdbcType.VarChar).Value = newEmail
                cmd.Parameters.Add("uid", OdbcType.Int).Value = Me.UserID

                count = CInt(cmd.ExecuteScalar())
            End Using

        Catch ex As Exception
            MessageBox.Show("Error checking email uniqueness: " & ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then con.Close()
        End Try

        Return count = 0 ' Unique if count is 0
    End Function

    Private Function UpdateEmailInDB(ByVal newEmail As String) As Boolean

        Try
            connectMe()

            Dim query As String = "UPDATE accounts_tbl SET email = ? WHERE uid = ?"

            Using cmd As New OdbcCommand(query, con)
                cmd.Parameters.Add("email", OdbcType.VarChar).Value = newEmail
                cmd.Parameters.Add("uid", OdbcType.Int).Value = Me.UserID

                Return cmd.ExecuteNonQuery() > 0

            End Using

        Catch ex As Exception
            ' Log error or show a specific message if required
            MessageBox.Show("Database error during email update: " & ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then con.Close()
        End Try
    End Function

    Private Function UpdateContactNumberInDB(ByVal newContactNo As String) As Boolean

        Try
            connectMe()

            ' Assuming contact number is stored in the accounts_tbl table
            Dim query As String = "UPDATE accounts_tbl SET contact_number = ? WHERE uid = ?"

            Using cmd As New OdbcCommand(query, con)
                cmd.Parameters.Add("contact_number", OdbcType.VarChar).Value = newContactNo
                cmd.Parameters.Add("uid", OdbcType.Int).Value = Me.UserID

                Return cmd.ExecuteNonQuery() > 0

            End Using

        Catch ex As Exception
            MessageBox.Show("Database error during contact number update: " & ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then con.Close()
        End Try
    End Function

    Private Function UpdatePasswordInDB(ByVal newPassword As String) As Boolean

        Try
            connectMe()

            ' *** MODIFIED QUERY: The password is set equal to the output of SHA2(?, 256) ***
            Dim query As String = "UPDATE accounts_tbl SET password = SHA2(?, 256) WHERE uid = ?"

            Using cmd As New OdbcCommand(query, con)
                ' We pass the RAW password string as the first parameter
                cmd.Parameters.Add("password", OdbcType.VarChar).Value = newPassword
                ' We pass the User ID as the second parameter
                cmd.Parameters.Add("uid", OdbcType.Int).Value = Me.UserID

                Return cmd.ExecuteNonQuery() > 0

            End Using

        Catch ex As Exception
            MessageBox.Show("Database error during password update: " & ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then con.Close()
        End Try
    End Function

    Private Function DoesPinCodeExist() As Boolean
        Try
            connectMe()

            Dim query As String = "SELECT COUNT(uid) FROM accounts_tbl WHERE uid = ? AND pin_code IS NOT NULL AND pin_code <> ''"
            Using cmd As New OdbcCommand(query, con)
                cmd.Parameters.Add("@uid", OdbcType.VarChar).Value = Me.UserID

                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                Return count > 0
            End Using

        Catch ex As Exception
            MessageBox.Show("Database error while checking PIN existence: " & ex.Message, _
                            "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then con.Close()
        End Try
    End Function

    Private Function IsPinValid(ByVal rawPinCode As String) As Boolean
        If String.IsNullOrEmpty(rawPinCode) Then Return False

        Try
            connectMe()

            Dim query As String = "SELECT COUNT(uid) FROM accounts_tbl WHERE uid = ? AND pin_code = SHA2(?, 256)"
            Using cmd As New OdbcCommand(query, con)
                ' Must match ? order: uid first, pin second
                cmd.Parameters.Add("@uid", OdbcType.VarChar).Value = Me.UserID
                cmd.Parameters.Add("@pin", OdbcType.VarChar).Value = rawPinCode.Trim()

                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                Return count > 0
            End Using

        Catch ex As Exception
            MessageBox.Show("Database error during PIN validation: " & ex.Message, _
                            "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then con.Close()
        End Try
    End Function

    Private Function UpdatePinCodeInDB(ByVal newPinCode As String) As Boolean
        Try
            connectMe()

            Dim query As String = "UPDATE accounts_tbl SET pin_code = SHA2(?, 256) WHERE uid = ?"
            Using cmd As New OdbcCommand(query, con)
                ' Must match order of ? placeholders: first PIN, then UID
                cmd.Parameters.Add("@pin", OdbcType.VarChar).Value = newPinCode.Trim()
                cmd.Parameters.Add("@uid", OdbcType.VarChar).Value = Me.UserID

                Return cmd.ExecuteNonQuery() > 0
            End Using

        Catch ex As Exception
            MessageBox.Show("Database error during PIN code update: " & ex.Message, _
                            "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then con.Close()
        End Try
    End Function

    Private Function DoesRecoveryQuestionExist() As Boolean
        Try
            connectMe()
            Dim query As String = "SELECT recovery_question, recovery_answer FROM accounts_tbl WHERE uid = ?"

            Using cmd As New OdbcCommand(query, con)
                cmd.Parameters.AddWithValue("uid", Me.UserID)
                Using reader As OdbcDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        Dim q As String = ""
                        Dim a As String = ""
                        If Not IsDBNull(reader("recovery_question")) Then q = reader("recovery_question").ToString().Trim()
                        If Not IsDBNull(reader("recovery_answer")) Then a = reader("recovery_answer").ToString().Trim()

                        ' Return True only if both question and answer exist
                        Return (q.Length > 0 AndAlso a.Length > 0)
                    End If
                End Using
            End Using

            Return False
        Catch ex As Exception
            MessageBox.Show("DB Error checking recovery answer: " & ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then con.Close()
        End Try
    End Function

    Private Sub form_secretary_myprofile_label_myprofile_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_secretary_myprofile_label_myprofile.Click

    End Sub

    Private Sub MyGroupBox1_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyGroupBox1.Enter

    End Sub
End Class