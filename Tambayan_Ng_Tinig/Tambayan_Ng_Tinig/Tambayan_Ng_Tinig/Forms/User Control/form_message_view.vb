Imports System.Windows.Forms
Imports System.Data.Odbc
Imports System.Data
Imports System.Drawing

Partial Public Class form_message_view
    Inherits Form

    Private ReadOnly _userID As Integer
    Private ReadOnly _accountType As String
    ' *** FIX: New private variable with 'Shadows' keyword. ***
    Private Shadows parentForm As Form

    Public Sub New(ByVal parent As Form, ByVal userId As Integer, ByVal accountType As String)
        InitializeComponent()
        Me.parentForm = parent
        Me._userID = userId
        Me._accountType = accountType
    End Sub

    ' === New constructor for Deleted (Trash Bin) access ===
    Public Sub New(ByVal parent As Form, ByVal userId As Integer, ByVal fromTrash As Boolean)
        InitializeComponent()
        Me.parentForm = parent
        Me._userID = userId
        Me._accountType = ""
        Me._isFromTrash = fromTrash   ' <<< ADD THIS
    End Sub

    Public Sub New(ByVal parent As Form, ByVal userId As Integer)
        InitializeComponent()
        Me.parentForm = parent
        Me._userID = userId
        Me._accountType = "" ' Will be filled from DB in Load event
    End Sub

    Public ReadOnly Property UserID() As Integer
        Get
            Return _userID
        End Get
    End Property

    Public ReadOnly Property AccountType() As String
        Get
            Return _accountType
        End Get
    End Property

    ' A private state variable to track if the status list is visible.
    Private isStatusListVisible As Boolean = False

    ' New: A variable to prevent the radio button change event from firing on load.
    Private isFormLoading As Boolean = True

    ' ============================
    ' TRASH MODE SUPPORT FIELDS
    ' ============================
    Private _isFromTrash As Boolean = False
    Private _trashMessageId As Integer = 0

    Public Sub SetTrashMode(ByVal deletedId As Integer)
        _isFromTrash = True
        _trashMessageId = deletedId
    End Sub

    ' NEW: A variable to track if the status has been changed.
    Private hasChanges As Boolean = False

    Private _originalSubject As String
    Private _originalStatus As String

    ' This is the corrected syntax for a property with a backing field.
    Private _messageData As MessageRowControl
    Public Property MessageData() As MessageRowControl
        Get
            Return _messageData
        End Get
        Set(ByVal value As MessageRowControl)
            _messageData = value
        End Set
    End Property

    ' The default constructor is required by the Windows Forms Designer.
    Public Sub New()
        InitializeComponent()
    End Sub

    ' *** FIX: New constructor to receive the parent form. ***
    Public Sub New(ByVal parent As Form)
        InitializeComponent()
        Me.parentForm = parent
    End Sub

    Private Sub form_message_view_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load

        ' Set the flag to indicate the form is loading.
        isFormLoading = True

        form_message_view_mygb_secretary_button_update1.Enabled = False
        hasChanges = False

        If _isFromTrash Then
            Try
                ' Hide captain & secretary controls
                form_message_view_mygb_secretary_controls.Visible = False
                form_message_view_mygb_captain_controls.Visible = False

                ' Show Deleted-only Back Button
                form_message_view_mygb_ADMIN_BTN_back.Visible = True

                ' Load message directly from trash table
                LoadDeletedMessage(_trashMessageId)

                'Hide status chooser
                form_message_mygb_status_list.Visible = False

                form_message_pb_status_downarrow.Visible = False
                form_message_pb_status_uparrow.Visible = False

                Me.ActiveControl = Nothing

                Exit Sub
            Catch
                Exit Sub
            End Try
        End If


        If Me.MessageData IsNot Nothing Then
            form_message_view_label_name_load.Text = Me.MessageData.SenderName
            form_message_view_label_date_load.Text = Me.MessageData.subjectDate.ToString("dddd, MMMM dd, yyyy @ hh:mm tt")
            form_message_view_label_subject_load.Text = Me.MessageData.subjectPreview
            form_message_label_category_load.Text = Me.MessageData.subjectCategory

            _originalSubject = Me.MessageData.subjectPreview

            Try
                ' Get the full message details and the status from the database.
                Dim messageDetails As MessageDetails = GetFullMessageDetails(Me.MessageData.MessageId)

                form_message_view_textbox_load_message.Text = messageDetails.FullMessage
                form_message_view_label_address_load.Text = messageDetails.Address
                form_message_view_label_contact_no_load.Text = messageDetails.ContactNumber

                AutoFitAddressLabel()

                ' ============ DISPLAY STATUS FROM DATABASE (CAPTAIN ONLY) ============

                ' Get the current status from database
                Dim currentStatus As String = messageDetails.MessageStatus.Trim().ToUpper()

                ' Check the account type from database
                Dim accountType As String = ""
                Try
                    connectMe()
                    Dim queryAcct As String = "SELECT account_type FROM accounts_tbl WHERE uid = ? LIMIT 1"
                    Using cmdAcct As New Odbc.OdbcCommand(queryAcct, con)
                        cmdAcct.Parameters.AddWithValue("uid", Me.UserID)
                        Dim result As Object = cmdAcct.ExecuteScalar()
                        If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                            accountType = result.ToString().ToUpper().Trim()
                        End If
                    End Using
                Catch ex As Exception
                    ' Handle error silently
                Finally
                    If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                        con.Close()
                    End If
                End Try

                ' Set the correct radio button based on the status from the database.
                Select Case messageDetails.MessageStatus.ToUpper()
                    Case "ACKNOWLEDGED"
                        form_message_view_rb_acknowledged_load.Checked = True
                    Case "APPROVED"
                        form_message_view_rb_approved_load.Checked = True
                    Case "PROCESSING"
                        form_message_view_rb_processing_load.Checked = True
                    Case "RESOLVED"
                        form_message_view_rb_resolved_load.Checked = True
                    Case "REDIRECTED"
                        form_message_view_rb_redirected_load.Checked = True
                    Case "DENIED"
                        form_message_view_rb_denied_load.Checked = True
                End Select

                _originalStatus = messageDetails.MessageStatus

                form_message_view_textbox_load_message.SelectionLength = 0
                Me.ActiveControl = form_message_view_label_name_load

                ' Fetch the latest status from sentiment_logs_tbl
                Dim latestStatus As String = GetLatestStatusFromLogs(Me.MessageData.MessageId)

                If Not String.IsNullOrEmpty(latestStatus) Then
                    Dim selectedRadioButton As RadioButton = GetSelectedRadioButton()
                    If selectedRadioButton IsNot Nothing AndAlso selectedRadioButton.Text.ToUpper() = latestStatus.ToUpper() Then
                        form_message_view_mygb_secretary_button_update1.Enabled = False
                        hasChanges = False
                    End If
                End If

            Catch ex As Exception
                MessageBox.Show("Failed to load message details: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                form_message_view_textbox_load_message.Text = "Could not load full message content."
            Finally
                isFormLoading = False
            End Try

            AdjustLabelFontSize()

            ' Initial UI state setup
            form_message_view_mygb_secretary_button_editandcancel.Text = "EDIT"
            form_message_view_label_subject_load.ReadOnly = True
            form_message_view_mygb_secretary_button_update1.Enabled = False
            form_message_mygb_status_clickable.Visible = False
            form_message_label_status_clickable.Visible = False
            form_message_mygb_status_list.Visible = False
            form_message_pb_status_downarrow.Visible = False
            form_message_pb_status_uparrow.Visible = False
            isStatusListVisible = False

            ' Record original positions/sizes (only once)
            If origContactTop = -1 Then
                origContactTop = form_message_view_label_contact_number.Top
                origContactValueTop = form_message_view_label_contact_no_load.Top
                origTransTop = form_message_view_label_transac_number.Top
                origTransValueTop = form_message_view_label_transac_no_load.Top
                origGroupBoxHeight = form_message_view_MYGB_resident_information.Height
            End If

        Else
            MessageBox.Show("No message data was passed to the viewer.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
        End If

        '================================================== SHOW CONTROLS BASED ON ACCOUNT_TYPE ===========================================
        Try
            connectMe()

            Dim query As String = "SELECT account_type FROM accounts_tbl WHERE uid = ? LIMIT 1"
            Using cmd As New Odbc.OdbcCommand(query, con)
                cmd.Parameters.AddWithValue("uid", Me.UserID)

                Dim result As Object = cmd.ExecuteScalar()
                Dim dbAccountType As String = ""

                If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                    dbAccountType = result.ToString()
                End If

                If UCase(Trim(dbAccountType)) = "CAPTAIN" Then
                    form_message_view_mygb_captain_controls.Visible = True
                    form_message_view_mygb_secretary_controls.Visible = False
                ElseIf UCase(Trim(dbAccountType)) = "SECRETARY" Then
                    form_message_view_mygb_captain_controls.Visible = False
                    form_message_view_mygb_secretary_controls.Visible = True
                Else
                    form_message_view_mygb_captain_controls.Visible = False
                    form_message_view_mygb_secretary_controls.Visible = False
                End If

                ' ✅ NEW SECTION — Disable buttons if category is FEEDBACK (VB2008-compatible)
                Try
                    Dim category As String = UCase(Trim(form_message_label_category_load.Text))
                    Dim acctType As String = UCase(Trim(dbAccountType))

                    If category = "FEEDBACK" Then
                        If acctType = "SECRETARY" Then
                            ' Disable secretary’s status radio buttons (VB2008-compatible array)
                            Dim rbList As RadioButton() = New RadioButton() { _
                                form_message_view_rb_approved_load, _
                                form_message_view_rb_processing_load, _
                                form_message_view_rb_resolved_load, _
                                form_message_view_rb_redirected_load _
                            }

                            For Each rb As RadioButton In rbList
                                rb.Enabled = False
                                rb.ForeColor = Color.Gray
                                rb.BackColor = Color.FromArgb(230, 230, 230) ' light gray background
                            Next

                            ' Disable secretary’s On Hold button
                            form_message_view_mygb_secretary_button_on_hold.Enabled = False
                            form_message_view_mygb_secretary_button_on_hold.BackColor = Color.LightGray
                            form_message_view_mygb_secretary_button_on_hold.ForeColor = Color.DarkGray

                        ElseIf acctType = "CAPTAIN" Then
                            ' Disable captain’s buttons
                            form_message_view_mygb_captain_controls_button_on_hold.Enabled = False
                            form_message_view_mygb_captain_controls_button_on_hold.BackColor = Color.LightGray
                            form_message_view_mygb_captain_controls_button_on_hold.ForeColor = Color.DarkGray

                            form_message_view_mygb_captain_controls_button_approve.Enabled = False
                            form_message_view_mygb_captain_controls_button_approve.BackColor = Color.LightGray
                            form_message_view_mygb_captain_controls_button_approve.ForeColor = Color.DarkGray
                        End If
                    End If

                Catch ex As Exception
                    ' Ignore errors silently
                End Try

                Try
                    Dim dbStatus As String = ""
                    Dim onHoldVal As Integer = 0

                    ' --- Get current status ---
                    Try
                        connectMe()
                        Dim qStatus As String = "SELECT status, on_hold FROM sentiment_tbl WHERE id = ? LIMIT 1"
                        Using cmdStatus As New Odbc.OdbcCommand(qStatus, con)
                            cmdStatus.Parameters.AddWithValue("id", Me.MessageData.MessageId)
                            Dim reader As Odbc.OdbcDataReader = cmdStatus.ExecuteReader()
                            If reader.Read() Then
                                dbStatus = reader("status").ToString()
                                If Not IsDBNull(reader("on_hold")) Then
                                    onHoldVal = Convert.ToInt32(reader("on_hold"))
                                End If
                            End If
                            reader.Close()
                        End Using
                    Finally
                        If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then con.Close()
                    End Try

                    ' --- Display logic ---
                    If Not String.IsNullOrEmpty(dbStatus) Then
                        ' ✅ Only show "ON HOLD" if status is PROCESSING and on_hold = 1
                        If dbStatus.Trim().ToUpper() = "PROCESSING" AndAlso onHoldVal = 1 Then
                            form_message_label_status_clickable.Text = "ON HOLD"
                        Else
                            form_message_label_status_clickable.Text = dbStatus.ToUpper()
                        End If
                    Else
                        form_message_label_status_clickable.Text = "NO STATUS"
                    End If

                    ' ✅ Make it visible for secretary
                    form_message_label_status_clickable.Visible = True
                    form_message_mygb_status_clickable.Visible = True

                Catch ex As Exception
                    form_message_label_status_clickable.Text = "ERROR"
                End Try

            End Using

        Catch ex As Exception
            MessageBox.Show("Error checking account type: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try

        '================================================== SET CAPTAIN ON HOLD BUTTON TEXT ===========================================
        Try
            connectMe()
            Dim queryOnHold As String = "SELECT on_hold FROM sentiment_tbl WHERE id = ? LIMIT 1"
            Using cmd As New Odbc.OdbcCommand(queryOnHold, con)
                cmd.Parameters.AddWithValue("id", Me.MessageData.MessageId)
                Dim result As Object = cmd.ExecuteScalar()
                If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                    Dim onHold As Integer = Convert.ToInt32(result)
                    form_message_view_mygb_captain_controls_button_on_hold.Text = If(onHold = 1, "REMOVE ON HOLD", "ON HOLD")
                    form_message_view_mygb_secretary_button_on_hold.Text = If(onHold = 1, "REMOVE ON HOLD", "ON HOLD")
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error checking On Hold status: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try

    End Sub

    ' This function gets the full message, address, contact number, AND status from the database.
    Friend Function GetFullMessageDetails(ByVal messageId As Integer) As MessageDetails
        Dim details As New MessageDetails()

        ' Temporary holders for the components
        Dim originalAddress As String = ""
        Dim subdivisionName As String = ""

        Try
            connectMe()

            ' THE QUERY IS MODIFIED: It now correctly selects the 'subdivision' column from the database.
            Dim query As String = "SELECT message, address, contact_number, status, ref_num, subdivision, on_hold FROM sentiment_tbl WHERE id = ?"
            Using cmd As New OdbcCommand(query, con)
                cmd.Parameters.AddWithValue("id", messageId)

                Dim reader As OdbcDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    details.FullMessage = reader("message").ToString()

                    ' 1. Retrieve the two address components
                    originalAddress = reader("address").ToString()
                    subdivisionName = reader("subdivision").ToString()

                    ' --- FIX FOR OLDER VB.NET VERSIONS (Replaces String.IsNullOrWhiteSpace) ---
                    ' Check if the subdivision is Null, Empty, or just made up of whitespace after trimming.
                    If String.IsNullOrEmpty(subdivisionName) OrElse subdivisionName.Trim().Length = 0 Then
                        ' If the subdivision is empty/null/whitespace, use only the main address
                        details.Address = originalAddress
                    Else
                        ' Combine the two fields: [original address], [subdivision]
                        details.Address = originalAddress & ", " & subdivisionName
                    End If

                    details.ContactNumber = reader("contact_number").ToString()
                    details.MessageStatus = reader("status").ToString()
                    details.OnHold = 0
                    If Not IsDBNull(reader("on_hold")) Then
                        details.OnHold = Convert.ToInt32(reader("on_hold"))
                    End If

                    ' TRANSACTION NUMBER (Kept separate and assigned to TransacNumber property)
                    details.TransacNumber = reader("ref_num").ToString()
                End If
                reader.Close()
            End Using
        Catch ex As Exception
            Throw New Exception("Database error while fetching message details: " & ex.Message, ex)
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try

        Return details
    End Function

    ' New: Function to get the latest status from sentiment_logs_tbl
    Private Function GetLatestStatusFromLogs(ByVal sentimentId As Integer) As String
        Dim latestStatus As String = ""

        Try
            connectMe()

            Dim query As String = "SELECT new_status FROM sentiment_logs_tbl WHERE sentiment_id = ? ORDER BY change_date DESC LIMIT 1"
            Using cmd As New OdbcCommand(query, con)
                cmd.Parameters.AddWithValue("sentiment_id", sentimentId)

                Dim reader As OdbcDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    latestStatus = reader("new_status").ToString()
                End If
                reader.Close()
            End Using
        Catch ex As Exception
            MessageBox.Show("Error fetching latest status from logs: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try

        Return latestStatus
    End Function

    ' New: Function to get the selected radio button
    Private Function GetSelectedRadioButton() As RadioButton
        Dim radioButtons() As RadioButton = { _
            form_message_view_rb_acknowledged_load, _
            form_message_view_rb_approved_load, _
            form_message_view_rb_processing_load, _
            form_message_view_rb_resolved_load, _
            form_message_view_rb_redirected_load, _
            form_message_view_rb_denied_load _
        }

        For Each rb As RadioButton In radioButtons
            If rb.Checked Then
                Return rb
            End If
        Next

        Return Nothing
    End Function

    ' This function automatically adjusts the font size of the category label.
    Friend Sub AdjustLabelFontSize()
        If String.IsNullOrEmpty(form_message_label_category_load.Text) Then
            Exit Sub
        End If

        Dim defaultFont As Font = New Font(form_message_label_category_load.Font.FontFamily, 100, FontStyle.Bold)
        Dim measuredSize As SizeF = TextRenderer.MeasureText(form_message_label_category_load.Text, defaultFont)

        'Dim widthScale As Single = form_message_mygb_category.Width / measuredSize.Width
        'Dim heightScale As Single = form_message_mygb_category.Height / measuredSize.Height

        'Dim scaleFactor As Single = Math.Min(widthScale, heightScale)
        'Dim desiredFontSize As Single = defaultFont.Size * scaleFactor

        'form_message_label_category_load.Font = New Font(form_message_label_category_load.Font.FontFamily, desiredFontSize, FontStyle.Bold)
        'form_message_mygb_category.PerformLayout()

        'form_message_label_category_load.Location = New Point( _
        ' (form_message_mygb_category.Width - form_message_label_category_load.Width) / 2, _
        '(form_message_mygb_category.Height - form_message_label_category_load.Height) / 2)
    End Sub

    Private Sub RadioButton_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles _
        form_message_view_rb_acknowledged_load.CheckedChanged, _
        form_message_view_rb_approved_load.CheckedChanged, _
        form_message_view_rb_processing_load.CheckedChanged, _
        form_message_view_rb_resolved_load.CheckedChanged, _
        form_message_view_rb_redirected_load.CheckedChanged, _
        form_message_view_rb_denied_load.CheckedChanged

        ' Only proceed if the form has finished loading.
        If Not isFormLoading Then
            Dim rb As RadioButton = CType(sender, RadioButton)

            ' Fetch the latest status from sentiment_logs_tbl
            Dim latestStatus As String = GetLatestStatusFromLogs(Me.MessageData.MessageId)

            If rb.Checked Then
                ' Only show the update button if the selected radio button's text does not match the latest status from the database
                If String.IsNullOrEmpty(latestStatus) OrElse rb.Text.ToUpper() <> latestStatus.ToUpper() Then
                    hasChanges = True
                    'form_message_view_mygb_secretary_button_update.Visible = True
                    ' REMOVED: HideStatusList()
                Else
                    hasChanges = False
                    'form_message_view_mygb_secretary_button_update.Visible = False
                End If
            End If
        End If
    End Sub

    ' The click handler now just toggles the list visibility and changes the color.
    Private Sub form_message_mygb_status_clickable_Click(ByVal sender As Object, ByVal e As EventArgs) _
    Handles form_message_mygb_status_clickable.Click, _
    form_message_label_status_clickable.Click, form_message_pb_status_downarrow.Click, _
    form_message_pb_status_uparrow.Click

        ' Only allow toggling if the edit controls are visible (i.e., we are in CANCEL/EDIT mode)
        If form_message_view_mygb_secretary_button_editandcancel.Text = "CANCEL" OrElse sender Is form_message_pb_status_downarrow OrElse sender Is form_message_pb_status_uparrow Then

            isStatusListVisible = Not isStatusListVisible
            form_message_mygb_status_list.Visible = isStatusListVisible

            If isStatusListVisible Then
                form_message_pb_status_downarrow.Visible = False
                form_message_pb_status_uparrow.Visible = True
                form_message_mygb_status_clickable.BackColor = Color.FromArgb(255, 170, 85)
            Else
                form_message_pb_status_downarrow.Visible = True ' Keep the down arrow visible for re-opening
                form_message_pb_status_uparrow.Visible = False
                form_message_mygb_status_clickable.BackColor = Color.FromKnownColor(KnownColor.Control)
            End If
        End If
    End Sub

    ' This is a helper function to centralize the logic for hiding the status list and reverting color.
    Private Sub HideStatusList()
        form_message_mygb_status_list.Visible = False
        form_message_pb_status_uparrow.Visible = False
        form_message_pb_status_downarrow.Visible = True ' Show the down arrow when list is closed

        ' Reset the background color of the clickable area
        form_message_mygb_status_clickable.BackColor = Color.LightGray ' Or whatever your default background color is

        isStatusListVisible = False
    End Sub

    ' Event handler for the update button.
    Private Sub form_message_customoblongbutton_update_Click(ByVal sender As Object, ByVal e As EventArgs)
        ' Find the currently checked radio button.
        Dim newStatus As String = ""
        Dim radioButtons() As RadioButton = { _
            form_message_view_rb_acknowledged_load, _
            form_message_view_rb_approved_load, _
            form_message_view_rb_processing_load, _
            form_message_view_rb_resolved_load, _
            form_message_view_rb_redirected_load, _
            form_message_view_rb_denied_load _
        }

        For Each rb As RadioButton In radioButtons
            If rb.Checked Then
                newStatus = rb.Text
                Exit For
            End If
        Next

        If Not String.IsNullOrEmpty(newStatus) Then
            ' Update the database with the new status.
            UpdateMessageStatusInDatabase(Me.MessageData.MessageId, newStatus)

            ' Reset the flags after a successful update.
            hasChanges = False
            'form_message_view_mygb_secretary_button_update.Visible = False
        End If
    End Sub

    Private Sub form_message_button_update_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        ' Find the currently checked radio button.
        Dim newStatus As String = ""
        Dim radioButtons() As RadioButton = { _
            form_message_view_rb_acknowledged_load, _
            form_message_view_rb_approved_load, _
            form_message_view_rb_processing_load, _
            form_message_view_rb_resolved_load, _
            form_message_view_rb_redirected_load, _
            form_message_view_rb_denied_load _
        }

        For Each rb As RadioButton In radioButtons
            If rb.Checked Then
                newStatus = rb.Text
                Exit For
            End If
        Next

        If Not String.IsNullOrEmpty(newStatus) Then
            ' Update the database with the new status.
            UpdateMessageStatusInDatabase(Me.MessageData.MessageId, newStatus)

            ' Reset the flags after a successful update.
            hasChanges = False
            'form_message_view_mygb_secretary_button_update.Visible = False
        End If
    End Sub

    ' Function to update the status in the database.
    Private Sub UpdateMessageStatusInDatabase(ByVal messageId As Integer, ByVal newStatus As String)
        Try
            connectMe()

            ' Get the current status from the radio buttons
            Dim currentStatus As String = ""
            Dim radioButtons() As RadioButton = { _
                form_message_view_rb_acknowledged_load, _
                form_message_view_rb_approved_load, _
                form_message_view_rb_processing_load, _
                form_message_view_rb_redirected_load, _
                form_message_view_rb_denied_load _
            }

            For Each rb As RadioButton In radioButtons
                If rb.Checked Then
                    currentStatus = rb.Text
                    Exit For
                End If
            Next

            ' Get the old status from the database
            Dim oldStatus As String = ""
            Dim querySelect As String = "SELECT status FROM sentiment_tbl WHERE id = ?"
            Using cmdSelect As New OdbcCommand(querySelect, con)
                cmdSelect.Parameters.AddWithValue("id", messageId)
                Dim reader As OdbcDataReader = cmdSelect.ExecuteReader()
                If reader.Read() Then
                    oldStatus = reader("status").ToString()
                End If
                reader.Close()
            End Using

            ' Update the sentiment_tbl with the new status
            Dim queryUpdate As String = "UPDATE sentiment_tbl SET status = ? WHERE id = ?"
            Using cmdUpdate As New OdbcCommand(queryUpdate, con)
                cmdUpdate.Parameters.AddWithValue("status", newStatus)
                cmdUpdate.Parameters.AddWithValue("id", messageId)
                cmdUpdate.ExecuteNonQuery()
            End Using

            ' Get the user information from accounts_tbl
            Dim userId As Integer = 0

            If TypeOf parentForm Is form_secretary Then
                userId = CType(parentForm, form_secretary).UserID
            ElseIf TypeOf parentForm Is form_admin Then
                userId = CType(parentForm, form_admin).UserID ' Assuming form_admin also has a UserID property
            End If

            Dim userName As String = ""
            Dim accountType As String = ""

            Dim queryUser As String = "SELECT first_name, last_name, account_type FROM accounts_tbl WHERE uid = ?"
            Using cmdUser As New OdbcCommand(queryUser, con)
                cmdUser.Parameters.AddWithValue("uid", userId)
                Dim readerUser As OdbcDataReader = cmdUser.ExecuteReader()
                If readerUser.Read() Then
                    userName = readerUser("first_name").ToString() & " " & readerUser("last_name").ToString()
                    accountType = readerUser("account_type").ToString()
                End If
                readerUser.Close()
            End Using

            ' Insert a new log entry into sentiment_logs_tbl
            Dim queryInsert As String = "INSERT INTO sentiment_logs_tbl (sentiment_id, user_id, name, account_type, old_status, new_status, change_date) VALUES (?, ?, ?, ?, ?, ?, ?)"
            Using cmdInsert As New OdbcCommand(queryInsert, con)
                cmdInsert.Parameters.AddWithValue("sentiment_id", messageId)
                cmdInsert.Parameters.AddWithValue("user_id", userId)
                cmdInsert.Parameters.AddWithValue("name", userName)
                cmdInsert.Parameters.AddWithValue("account_type", accountType)
                cmdInsert.Parameters.AddWithValue("old_status", oldStatus)
                cmdInsert.Parameters.AddWithValue("new_status", newStatus)
                cmdInsert.Parameters.AddWithValue("change_date", Now.ToString("yyyy-MM-dd HH:mm:ss"))
                cmdInsert.ExecuteNonQuery()
            End Using

            MessageBox.Show("Status updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Error updating database: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try
    End Sub

    '====================================================== BUTTON FUNCTION FOR SECRETARY ========================================================================'
    Private Sub form_message_view_mygb_secretary_button_editandcancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) _
    Handles form_message_view_mygb_secretary_button_editandcancel.Click

        ' Check the current state of the button
        If form_message_view_mygb_secretary_button_editandcancel.Text = "EDIT" Then
            ' --- 1. EDIT MODE ---

            ' 1. Enable Subject Editing
            form_message_view_label_subject_load.ReadOnly = False
            form_message_view_label_subject_load.Focus()

            ' 2. SHOW CLICKABLE STATUS MECHANISM
            form_message_mygb_status_clickable.Visible = True
            form_message_label_status_clickable.Visible = True

            ' Show the dropdown arrow which controls the status list visibility
            form_message_pb_status_downarrow.Visible = True

            ' 3. Change Button Text
            form_message_view_mygb_secretary_button_editandcancel.Text = "CANCEL"
            form_message_view_mygb_secretary_button_editandcancel.BackColor = Color.Firebrick

            ' 4. Show the dedicated Update/Save button and disabled delete button as well
            form_message_view_mygb_secretary_button_update1.Enabled = True
            form_message_view_mygb_secretary_button_delete.Enabled = False

        Else ' Button Text is "CANCEL"
            ' --- 2. CANCEL MODE (Revert all changes) ---

            ' 1. Revert Subject Text
            form_message_view_label_subject_load.Text = _originalSubject

            ' 2. Revert Status (and temporarily disable event checking)
            Dim radioButtons() As RadioButton = { _
                form_message_view_rb_acknowledged_load, _
                form_message_view_rb_approved_load, _
                form_message_view_rb_processing_load, _
                form_message_view_rb_resolved_load, _
                form_message_view_rb_redirected_load, _
                form_message_view_rb_denied_load _
            }

            isFormLoading = True
            For Each rb As RadioButton In radioButtons
                ' Use StringComparer.OrdinalIgnoreCase for case-insensitive comparison (safe practice)
                If String.Equals(rb.Text, _originalStatus, StringComparison.OrdinalIgnoreCase) Then
                    rb.Checked = True
                Else
                    rb.Checked = False
                End If
            Next
            isFormLoading = False ' Reset the flag

            ' 3. Lock the UI (Revert to read-only state)
            form_message_view_label_subject_load.ReadOnly = True ' Lock the subject field

            ' 4. RESET STATUS LIST UI (This hides the list and resets color/flag)
            form_message_mygb_status_list.Visible = False
            form_message_pb_status_uparrow.Visible = False
            form_message_pb_status_downarrow.Visible = False
            form_message_mygb_status_clickable.BackColor = Color.FromKnownColor(KnownColor.Control)
            isStatusListVisible = False

            ' 5. KEEP CLICKABLE STATUS MECHANISM VISIBLE (Secretary can always see status)
            form_message_mygb_status_clickable.Visible = True
            form_message_label_status_clickable.Visible = True

            ' 6. Change Button Text
            form_message_view_mygb_secretary_button_editandcancel.Text = "EDIT"
            form_message_view_mygb_secretary_button_editandcancel.BackColor = Color.FromArgb(238, 77, 45)

            ' 7. Hide the dedicated Update/Save button and Enable delete button
            form_message_view_mygb_secretary_button_update1.Enabled = False
            form_message_view_mygb_secretary_button_delete.Enabled = True

            ' Reset flags
            hasChanges = False
        End If
    End Sub

    Private Sub form_message_view_mygb_secretary_button_update1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) _
     Handles form_message_view_mygb_secretary_button_update1.Click

        ' 1. Get the new subject text (must be done first for validation)
        Dim newSubject As String = form_message_view_label_subject_load.Text.Trim()

        If String.IsNullOrEmpty(newSubject) Then
            MessageBox.Show("Subject cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' 2. Determine the POTENTIAL new status. 
        '    Initialize newStatus to NULL/empty string. 
        '    We will only assign a value if a radio button is checked.
        Dim potentialNewStatus As String = ""

        Dim radioButtons() As RadioButton = { _
            form_message_view_rb_acknowledged_load, _
            form_message_view_rb_approved_load, _
            form_message_view_rb_processing_load, _
            form_message_view_rb_resolved_load, _
            form_message_view_rb_redirected_load, _
            form_message_view_rb_denied_load _
        }

        For Each rb As RadioButton In radioButtons
            If rb.Checked Then
                potentialNewStatus = rb.Text
                Exit For
            End If
        Next

        ' --- Determine the status to use for the check ---
        ' If a radio button was checked, use that status.
        ' If no radio button was checked, the status is unchanged, so use the original status.
        Dim finalStatusForUpdate As String = IIf(String.IsNullOrEmpty(potentialNewStatus), Me._originalStatus, potentialNewStatus)


        ' ************************************************************
        ' ** FIX: Check for actual changes before updating **
        ' ************************************************************
        If newSubject = Me._originalSubject AndAlso finalStatusForUpdate = Me._originalStatus Then
            ' No changes were made to subject OR status. Just reset UI and exit.

            ' 3. RESET UI TO VIEW MODE (if necessary)
            form_message_view_label_subject_load.ReadOnly = True

            ' Hide status list and arrows
            form_message_mygb_status_list.Visible = False
            form_message_pb_status_uparrow.Visible = False
            form_message_pb_status_downarrow.Visible = False
            form_message_mygb_status_clickable.BackColor = Color.FromKnownColor(KnownColor.Control)
            isStatusListVisible = False

            ' KEEP CLICKABLE STATUS MECHANISM VISIBLE (Secretary can always see status)
            form_message_mygb_status_clickable.Visible = True
            form_message_label_status_clickable.Visible = True

            form_message_view_mygb_secretary_button_editandcancel.Text = "EDIT"
            form_message_view_mygb_secretary_button_update1.Enabled = False
            form_message_view_mygb_secretary_button_delete.Enabled = True
            Me.hasChanges = False

            MessageBox.Show("No changes detected.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub ' <-- SUCCESS! Ignored.
        End If

        ' 4. Call the unified update function (only proceeds if actual changes were detected)
        If UpdateMessageDetailsInDatabase(Me.MessageData.MessageId, newSubject, finalStatusForUpdate) Then

            ' 5. UPDATE SUCCESSFUL: Revert to read-only state and reset UI flags.

            ' a. Lock the subject field
            form_message_view_label_subject_load.ReadOnly = True

            ' b. Reset status UI state - hide list and arrows
            form_message_mygb_status_list.Visible = False
            form_message_pb_status_uparrow.Visible = False
            form_message_pb_status_downarrow.Visible = False
            form_message_mygb_status_clickable.BackColor = Color.FromKnownColor(KnownColor.Control)
            isStatusListVisible = False

            ' c. KEEP CLICKABLE STATUS MECHANISM VISIBLE and REFRESH IT
            form_message_mygb_status_clickable.Visible = True
            form_message_label_status_clickable.Visible = True

            ' d. Change "CANCEL" button back to "EDIT"
            form_message_view_mygb_secretary_button_editandcancel.Text = "EDIT"
            form_message_view_mygb_secretary_button_editandcancel.BackColor = Color.FromArgb(238, 77, 45)

            ' e. Hide the dedicated Update/Save button
            form_message_view_mygb_secretary_button_update1.Enabled = False
            form_message_view_mygb_secretary_button_delete.Enabled = True

            ' f. Reset flags for future interactions
            Me.hasChanges = False

            ' g. IMPORTANT: Update the original variables to the NEW successful values
            Me._originalSubject = newSubject
            Me._originalStatus = finalStatusForUpdate

            ' h. REFRESH THE FORM DATA (Secretary mode)
            RefreshFormData() ' True = Secretary mode (keep status label visible)

            ' *** CRITICAL FIX: Show message AFTER refresh, then recalculate layout again ***
            MessageBox.Show("Message updated successfully.", "Update Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' *** After MessageBox closes, recalculate layout one more time ***
            Application.DoEvents()
            AutoFitAddressLabel()

        Else
            ' Optional: Handle update failure here
            MessageBox.Show("Failed to update message in the database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub


    ' Function to update the Subject and/or Status in the database.
    Private Function UpdateMessageDetailsInDatabase(ByVal messageId As Integer, ByVal newSubject As String, ByVal newStatus As String) As Boolean
        Try
            connectMe()

            ' --- 1. Determine which fields have changed ---
            Dim subjectChanged As Boolean = (String.Compare(newSubject, _originalSubject, True) <> 0)
            Dim statusChanged As Boolean = (String.Compare(newStatus, _originalStatus, True) <> 0)

            If (Not subjectChanged) AndAlso (Not statusChanged) Then
                MessageBox.Show("No changes detected.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return True
            End If

            Dim currentTime As String = Now.ToString("yyyy-MM-dd HH:mm:ss")
            Dim userId As Integer = Me.UserID

            ' --- 2. Get User Name and Account Type safely ---
            Dim userName As String = ""
            Dim accountType As String = ""

            Dim queryUser As String = "SELECT first_name, last_name, account_type FROM accounts_tbl WHERE uid = ?"
            Using cmdUser As New OdbcCommand(queryUser, con)
                cmdUser.Parameters.AddWithValue("uid", userId)
                Dim readerUser As OdbcDataReader = cmdUser.ExecuteReader()
                If readerUser.Read() Then
                    userName = readerUser("first_name").ToString() & " " & readerUser("last_name").ToString()
                    accountType = readerUser("account_type").ToString()
                End If
                readerUser.Close()
            End Using

            ' --- 3. Update sentiment_tbl ---
            If subjectChanged AndAlso statusChanged Then
                Dim q As String = "UPDATE sentiment_tbl SET subject = ?, status = ? WHERE id = ?"
                Using cmd As New OdbcCommand(q, con)
                    cmd.Parameters.AddWithValue("subject", newSubject)
                    cmd.Parameters.AddWithValue("status", newStatus)
                    cmd.Parameters.AddWithValue("id", messageId)
                    cmd.ExecuteNonQuery()
                End Using
            ElseIf subjectChanged Then
                Dim q As String = "UPDATE sentiment_tbl SET subject = ? WHERE id = ?"
                Using cmd As New OdbcCommand(q, con)
                    cmd.Parameters.AddWithValue("subject", newSubject)
                    cmd.Parameters.AddWithValue("id", messageId)
                    cmd.ExecuteNonQuery()
                End Using
            ElseIf statusChanged Then
                Dim q As String = "UPDATE sentiment_tbl SET status = ? WHERE id = ?"
                Using cmd As New OdbcCommand(q, con)
                    cmd.Parameters.AddWithValue("status", newStatus)
                    cmd.Parameters.AddWithValue("id", messageId)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            ' --- 4. Insert logs ---
            If subjectChanged Then
                Dim qSub As String = "INSERT INTO sentiment_logs_tbl (sentiment_id, user_id, name, account_type, changed_field, old_value, new_value, change_date) VALUES (?, ?, ?, ?, ?, ?, ?, ?)"
                Using cmd As New OdbcCommand(qSub, con)
                    cmd.Parameters.AddWithValue("sentiment_id", messageId)
                    cmd.Parameters.AddWithValue("user_id", userId)
                    cmd.Parameters.AddWithValue("name", userName)
                    cmd.Parameters.AddWithValue("account_type", accountType)
                    cmd.Parameters.AddWithValue("changed_field", "Subject")
                    cmd.Parameters.AddWithValue("old_value", _originalSubject)
                    cmd.Parameters.AddWithValue("new_value", newSubject)
                    cmd.Parameters.AddWithValue("change_date", currentTime)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            If statusChanged Then
                Dim qStat As String = "INSERT INTO sentiment_logs_tbl (sentiment_id, user_id, name, account_type, changed_field, old_status, new_status, change_date) VALUES (?, ?, ?, ?, ?, ?, ?, ?)"
                Using cmd As New OdbcCommand(qStat, con)
                    cmd.Parameters.AddWithValue("sentiment_id", messageId)
                    cmd.Parameters.AddWithValue("user_id", userId)
                    cmd.Parameters.AddWithValue("name", userName)
                    cmd.Parameters.AddWithValue("account_type", accountType)
                    cmd.Parameters.AddWithValue("changed_field", "Status")
                    cmd.Parameters.AddWithValue("old_status", _originalStatus)
                    cmd.Parameters.AddWithValue("new_status", newStatus)
                    cmd.Parameters.AddWithValue("change_date", currentTime)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            ' --- 5. Refresh UI in parent form (VB2008 safe, no lambdas or With blocks) ---
            If TypeOf parentForm Is form_secretary Then
                Dim secForm As form_secretary = CType(parentForm, form_secretary)
                secForm.SearchMessages(secForm.form_secretary_txt_search.Text, secForm.GetCurrentCategory())
                secForm.UpdatePieChartAndTotalCount()

                Dim tempRow As New MessageRowControl()
                tempRow.MessageId = messageId
                tempRow.SenderName = Me.form_message_view_label_name_load.Text
                tempRow.subjectPreview = newSubject
                tempRow.subjectDate = Me.MessageData.subjectDate
                tempRow.subjectStatus = newStatus
                tempRow.subjectCategory = Me.form_message_label_category_load.Text
                secForm.UpdateMessageViewContent(Me, tempRow)

            ElseIf TypeOf parentForm Is form_captain Then
                Dim capForm As form_captain = CType(parentForm, form_captain)
                capForm.SearchMessages(capForm.form_captain_txt_search.Text, capForm.GetCurrentCategory())
                capForm.UpdatePieChartAndTotalCount()

                Dim tempRow As New MessageRowControl()
                tempRow.MessageId = messageId
                tempRow.SenderName = Me.form_message_view_label_name_load.Text
                tempRow.subjectPreview = newSubject
                tempRow.subjectDate = Me.MessageData.subjectDate
                tempRow.subjectStatus = newStatus
                tempRow.subjectCategory = Me.form_message_label_category_load.Text
                capForm.UpdateMessageViewContent(Me, tempRow)
            End If

            Return True

        Catch ex As Exception
            MessageBox.Show("Error updating database: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        Finally
            If Not con Is Nothing AndAlso con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try
    End Function

    Private Sub form_message_view_mygb_secretary_button_back_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) _
    Handles form_message_view_mygb_secretary_button_back.Click

        Try
            ' If the Edit/Cancel button is currently "CANCEL", perform its click first
            If form_message_view_mygb_secretary_button_editandcancel.Text.Trim().ToUpper() = "CANCEL" Then
                form_message_view_mygb_secretary_button_editandcancel.PerformClick()
                MessageBox.Show("Changes have been canceled. You can now go back.", "Action Completed", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

            ' If there are unsaved changes, confirm and revert UI if user agrees
            If hasChanges Then
                Dim result As DialogResult = MessageBox.Show("You have unsaved changes. Do you want to discard them?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If result = DialogResult.Yes Then
                    form_message_view_label_subject_load.Text = _originalSubject
                    isFormLoading = True

                    Dim radioButtons As New System.Collections.Generic.List(Of RadioButton)
                    radioButtons.Add(form_message_view_rb_acknowledged_load)
                    radioButtons.Add(form_message_view_rb_approved_load)
                    radioButtons.Add(form_message_view_rb_processing_load)
                    radioButtons.Add(form_message_view_rb_resolved_load)
                    radioButtons.Add(form_message_view_rb_redirected_load)
                    radioButtons.Add(form_message_view_rb_denied_load)

                    For Each rb As RadioButton In radioButtons
                        rb.Checked = (String.Compare(rb.Text, _originalStatus, True) = 0)
                    Next

                    isFormLoading = False
                    form_message_view_label_subject_load.ReadOnly = True
                    HideStatusList()
                    form_message_mygb_status_clickable.Visible = False
                    form_message_label_status_clickable.Visible = False
                    form_message_view_mygb_secretary_button_editandcancel.Text = "EDIT"
                    form_message_view_mygb_secretary_button_update1.Enabled = False
                    hasChanges = False
                Else
                    Exit Sub
                End If
            End If

            ' --- 6) Finally hide this form and restore parent to front ---
            Me.Hide()
            Application.DoEvents()

            If Not parentForm Is Nothing Then
                Try
                    parentForm.Show()
                    parentForm.WindowState = FormWindowState.Normal
                    parentForm.BringToFront()
                    parentForm.TopMost = True
                    parentForm.Focus()
                    parentForm.TopMost = False

                    If TypeOf parentForm Is form_sentiments_list_viewer Then
                        CType(parentForm, form_sentiments_list_viewer).form_sentiments_button_removefilters_Click(Nothing, EventArgs.Empty)
                    End If

                    ' --- 7. Refresh overview data and pie chart ---
                    Try
                        If parentForm.GetType().GetMethod("RefreshDataOverviewReport") IsNot Nothing Then
                            parentForm.GetType().GetMethod("RefreshDataOverviewReport").Invoke(parentForm, Nothing)
                        End If
                        If parentForm.GetType().GetMethod("DrawPieChart_OverviewReport") IsNot Nothing Then
                            parentForm.GetType().GetMethod("DrawPieChart_OverviewReport").Invoke(parentForm, Nothing)
                        End If
                    Catch ex As Exception
                        MessageBox.Show("Failed to refresh chart: " & ex.Message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End Try

                Catch ex As Exception
                    ' In case parent form can't be manipulated, just ignore
                End Try
            End If

        Catch ex As Exception
            MessageBox.Show("Error in Back button: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub form_message_view_mygb_secretary_button_delete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_message_view_mygb_secretary_button_delete.Click
        If Me.MessageData IsNot Nothing Then
            Dim result As DialogResult = MessageBox.Show("Do you want to delete this sentiment? This cannot be UNDONE.", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If result = DialogResult.Yes Then
                Try
                    connectMe()

                    ' --- 1. Get sentiment subject before deletion ---
                    Dim subject As String = ""
                    Using cmdSelect As New OdbcCommand("SELECT subject FROM sentiment_tbl WHERE id = ?", con)
                        cmdSelect.Parameters.AddWithValue("id", Me.MessageData.MessageId)
                        Using reader As OdbcDataReader = cmdSelect.ExecuteReader()
                            If reader.Read() Then
                                subject = reader("subject").ToString()
                            End If
                        End Using
                    End Using

                    ' --- 2. Get user details ---
                    Dim userName As String = ""
                    Dim accountType As String = ""
                    Using cmdUser As New OdbcCommand("SELECT first_name, last_name, account_type FROM accounts_tbl WHERE uid = ?", con)
                        cmdUser.Parameters.AddWithValue("uid", Me.UserID)
                        Using readerUser As OdbcDataReader = cmdUser.ExecuteReader()
                            If readerUser.Read() Then
                                userName = readerUser("first_name").ToString() & " " & readerUser("last_name").ToString()
                                accountType = readerUser("account_type").ToString()
                            End If
                        End Using
                    End Using

                    ' --- 3. Delete all previous logs for this sentiment ---
                    Using cmdDelLogs As New OdbcCommand("DELETE FROM sentiment_logs_tbl WHERE sentiment_id = ?", con)
                        cmdDelLogs.Parameters.AddWithValue("sentiment_id", Me.MessageData.MessageId)
                        cmdDelLogs.ExecuteNonQuery()
                    End Using

                    ' --- 4. Insert new log marking deletion ---
                    Using cmdInsert As New OdbcCommand("INSERT INTO sentiment_logs_tbl (sentiment_id, user_id, name, account_type, changed_field, change_date) VALUES (?, ?, ?, ?, ?, ?)", con)
                        cmdInsert.Parameters.AddWithValue("sentiment_id", Me.MessageData.MessageId)
                        cmdInsert.Parameters.AddWithValue("user_id", Me.UserID)
                        cmdInsert.Parameters.AddWithValue("name", userName)
                        cmdInsert.Parameters.AddWithValue("account_type", accountType)
                        cmdInsert.Parameters.AddWithValue("changed_field", "Deleted a sentiment: " & subject)
                        cmdInsert.Parameters.AddWithValue("change_date", Now.ToString("yyyy-MM-dd HH:mm:ss"))
                        cmdInsert.ExecuteNonQuery()
                    End Using

                    ' --- 5. Delete the sentiment record itself ---
                    Using cmdDelete As New OdbcCommand("DELETE FROM sentiment_tbl WHERE id = ?", con)
                        cmdDelete.Parameters.AddWithValue("id", Me.MessageData.MessageId)
                        cmdDelete.ExecuteNonQuery()
                    End Using

                    MessageBox.Show("Sentiment deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    ' --- 6. Refresh parent form_sentiments_list_viewer ---
                    If TypeOf Me.Owner Is form_sentiments_list_viewer Then
                        Dim parentForm As form_sentiments_list_viewer = CType(Me.Owner, form_sentiments_list_viewer)
                        parentForm.form_sentiments_button_removefilters_Click(Nothing, EventArgs.Empty)
                    End If

                    ' --- 7. Close this view ---
                    Me.Close()

                Catch ex As OdbcException
                    MessageBox.Show("A database error occurred: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Catch ex As Exception
                    MessageBox.Show("An unexpected error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End If
    End Sub

    '============================================================ CAPTAIN CONTROLS ========================================================================
    Private Sub form_message_view_mygb_captain_controls_button_approve_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_message_view_mygb_captain_controls_button_approve.Click
        If Me.MessageData IsNot Nothing Then
            Try
                Dim messageDetails As MessageDetails = GetFullMessageDetails(Me.MessageData.MessageId)
                Dim currentStatus As String = messageDetails.MessageStatus.Trim().ToUpper()
                Dim newStatus As String = "APPROVED"
                Dim currentSubject As String = form_message_view_label_subject_load.Text.Trim()

                ' --- 1. Only allow APPROVE if current status is ACKNOWLEDGED ---
                If currentStatus <> "ACKNOWLEDGED" Then
                    MessageBox.Show("Only messages with status 'ACKNOWLEDGED' can be approved.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                    Exit Sub
                End If

                ' --- 2. Confirm action ---
                Dim result As DialogResult = MessageBox.Show("Are you sure you want to 'APPROVE' this sentiment?", "Confirm Status Approve", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If result = DialogResult.Yes Then

                    ' --- 3. Update and log handled inside UpdateMessageDetailsInDatabase ---
                    If UpdateMessageDetailsInDatabase(Me.MessageData.MessageId, currentSubject, newStatus) Then
                        _originalStatus = newStatus
                        hasChanges = False ' Prevent Back button from thinking there are unsaved edits
                        MessageBox.Show("Sentiment status successfully updated to 'Approved'.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                        ' --- 4. AUTO-REFRESH: Reload the form to reflect changes ---
                        RefreshFormData()
                    End If
                End If

            Catch ex As Exception
                MessageBox.Show("Failed to approve sentiment: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Else
            MessageBox.Show("No sentiment selected to approve.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub


    Private Sub form_message_view_mygb_captain_controls_button_revert_to_submitted_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_message_view_mygb_captain_controls_button_revert_to_submitted.Click
        If Me.MessageData IsNot Nothing Then
            Try
                Dim messageId As Integer = Me.MessageData.MessageId
                Dim newStatus As String = "SUBMITTED"
                Dim messageDetails As MessageDetails = GetFullMessageDetails(messageId)
                Dim currentStatus As String = messageDetails.MessageStatus.Trim().ToUpper()
                Dim category As String = UCase(Trim(form_message_label_category_load.Text))

                ' ✅ ALLOW FEEDBACK: For FEEDBACK category, allow reverting from ACKNOWLEDGED
                ' For other categories, allow APPROVED or ACKNOWLEDGED
                If category = "FEEDBACK" Then
                    If currentStatus <> "ACKNOWLEDGED" Then
                        MessageBox.Show("FEEDBACK sentiments can only be reverted to 'SUBMITTED' from 'ACKNOWLEDGED' status.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                        Exit Sub
                    End If
                Else
                    ' *** Allow only APPROVED or ACKNOWLEDGED statuses to revert ***
                    If currentStatus <> "APPROVED" AndAlso currentStatus <> "ACKNOWLEDGED" Then
                        MessageBox.Show("Only sentiments with status 'APPROVED' or 'ACKNOWLEDGED' can be reverted to 'SUBMITTED'.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                        Exit Sub
                    End If
                End If

                ' Prevent reverting if already 'SUBMITTED'
                If currentStatus = newStatus Then
                    MessageBox.Show("This Sentiment is already set to 'Submitted'. No action needed.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Exit Sub
                End If

                ' Ask for confirmation
                Dim confirmResult As DialogResult = MessageBox.Show( _
                    "Are you sure you want to revert the status of this sentiment to 'SUBMITTED'?", _
                    "Confirm Status Revert", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                If confirmResult = DialogResult.Yes Then
                    Dim currentSubject As String = form_message_view_label_subject_load.Text.Trim()

                    ' Perform the database update
                    If UpdateMessageDetailsInDatabase(messageId, currentSubject, newStatus) Then
                        _originalStatus = newStatus
                        hasChanges = False

                        MessageBox.Show("Sentiment status successfully reverted to 'Submitted'.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                        ' --- AUTO-REFRESH: Reload the form to reflect changes ---
                        RefreshFormData()
                    End If
                End If

            Catch ex As Exception
                MessageBox.Show("Failed to revert sentiment status: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Else
            MessageBox.Show("No sentiment selected to revert.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub form_message_view_mygb_captain_controls_button_revert_to_acknowledged_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_message_view_mygb_captain_controls_button_revert_to_acknowledged.Click
        If Me.MessageData IsNot Nothing Then
            Try
                Dim messageId As Integer = Me.MessageData.MessageId
                Dim newStatus As String = "ACKNOWLEDGED"
                Dim messageDetails As MessageDetails = GetFullMessageDetails(messageId)
                Dim currentStatus As String = messageDetails.MessageStatus.Trim().ToUpper()
                Dim category As String = UCase(Trim(form_message_label_category_load.Text))

                ' ✅ ALLOW FEEDBACK: For FEEDBACK category, allow reverting only from SUBMITTED
                ' For other categories, allow APPROVED or SUBMITTED
                If category = "FEEDBACK" Then
                    If currentStatus <> "SUBMITTED" Then
                        MessageBox.Show("FEEDBACK sentiments can only be reverted to 'ACKNOWLEDGED' from 'SUBMITTED' status.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                        Exit Sub
                    End If
                Else
                    If currentStatus <> "APPROVED" AndAlso currentStatus <> "SUBMITTED" Then
                        MessageBox.Show("Only sentiments with status 'APPROVED' or 'SUBMITTED' can be reverted to 'ACKNOWLEDGED'.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                        Exit Sub
                    End If
                End If

                Dim confirmResult As DialogResult = MessageBox.Show("Are you sure you want to revert the status of this sentiment to 'ACKNOWLEDGED'?", "Confirm Status Revert", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If confirmResult = DialogResult.Yes Then
                    Dim currentSubject As String = form_message_view_label_subject_load.Text.Trim()

                    If UpdateMessageDetailsInDatabase(messageId, currentSubject, newStatus) Then
                        _originalStatus = newStatus
                        hasChanges = False
                        MessageBox.Show("Sentiment status successfully reverted to 'Acknowledged'.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                        ' --- AUTO-REFRESH: Reload the form to reflect changes ---
                        RefreshFormData()
                    End If
                End If
            Catch ex As Exception
                MessageBox.Show("Failed to revert sentiment status: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Else
            MessageBox.Show("No sentiment selected to revert.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub RefreshFormData()
        Try
            ' Set loading flag to prevent unwanted events during refresh
            isFormLoading = True

            ' *** CRITICAL: Reset positions to original state BEFORE recalculating ***
            If origContactTop <> -1 Then
                form_message_view_label_contact_number.Top = origContactTop
                form_message_view_label_contact_no_load.Top = origContactValueTop
                form_message_view_label_transac_number.Top = origTransTop
                form_message_view_label_transac_no_load.Top = origTransValueTop
                form_message_view_MYGB_resident_information.Height = origGroupBoxHeight
            End If

            ' Re-fetch the latest message details from database
            Dim messageDetails As MessageDetails = GetFullMessageDetails(Me.MessageData.MessageId)

            ' Update the UI with fresh data
            form_message_view_textbox_load_message.Text = messageDetails.FullMessage
            form_message_view_label_address_load.Text = messageDetails.Address
            form_message_view_label_contact_no_load.Text = messageDetails.ContactNumber

            ' *** NOW call AutoFitAddressLabel() after resetting to original positions ***
            AutoFitAddressLabel()

            ' --- DATE LABEL FORMAT (ALWAYS CORRECT) ---
            If messageDetails IsNot Nothing Then
                Try
                    form_message_view_label_date_load.Text = Me.MessageData.subjectDate.ToString("dddd, MMMM dd, yyyy @ hh:mm tt")
                Catch
                    If Me.MessageData IsNot Nothing Then
                        form_message_view_label_date_load.Text = Me.MessageData.subjectDate.ToString("dddd, MMMM dd, yyyy @ hh:mm tt")
                    End If
                End Try
            End If

            ' Update the radio buttons based on the current status
            Select Case messageDetails.MessageStatus.ToUpper()
                Case "ACKNOWLEDGED"
                    form_message_view_rb_acknowledged_load.Checked = True
                Case "APPROVED"
                    form_message_view_rb_approved_load.Checked = True
                Case "PROCESSING"
                    form_message_view_rb_processing_load.Checked = True
                Case "RESOLVED"
                    form_message_view_rb_resolved_load.Checked = True
                Case "REDIRECTED"
                    form_message_view_rb_redirected_load.Checked = True
                Case "DENIED"
                    form_message_view_rb_denied_load.Checked = True
                Case "SUBMITTED"
                    ' Uncheck all if no button for it
                    form_message_view_rb_acknowledged_load.Checked = False
                    form_message_view_rb_approved_load.Checked = False
                    form_message_view_rb_processing_load.Checked = False
                    form_message_view_rb_resolved_load.Checked = False
                    form_message_view_rb_redirected_load.Checked = False
                    form_message_view_rb_denied_load.Checked = False
            End Select

            ' --- UPDATE THE CLICKABLE STATUS LABEL ---
            form_message_label_status_clickable.Text = messageDetails.MessageStatus.ToUpper()

            Dim dbStatus As String = messageDetails.MessageStatus
            Dim onHoldVal2 As Integer = 0

            Try
                connectMe()
                Dim qStatus As String = "SELECT on_hold FROM sentiment_tbl WHERE id = ? LIMIT 1"
                Using cmdStatus As New Odbc.OdbcCommand(qStatus, con)
                    cmdStatus.Parameters.AddWithValue("id", Me.MessageData.MessageId)
                    Dim reader As Odbc.OdbcDataReader = cmdStatus.ExecuteReader()
                    If reader.Read() Then
                        If Not IsDBNull(reader("on_hold")) Then
                            onHoldVal2 = Convert.ToInt32(reader("on_hold"))
                        End If
                    End If
                    reader.Close()
                End Using
            Finally
                If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then con.Close()
            End Try

            If Not String.IsNullOrEmpty(dbStatus) Then
                If dbStatus.Trim().ToUpper() = "PROCESSING" AndAlso onHoldVal2 = 1 Then
                    form_message_label_status_clickable.Text = "ON HOLD"
                Else
                    form_message_label_status_clickable.Text = dbStatus.ToUpper()
                End If
            Else
                form_message_label_status_clickable.Text = "NO STATUS"
            End If

            ' Update the original status variable
            _originalStatus = messageDetails.MessageStatus

            ' --- RECHECK ON HOLD STATUS WHEN REFRESHING ---
            Try
                connectMe()
                Dim q As String = "SELECT on_hold FROM sentiment_tbl WHERE id = ? LIMIT 1"
                Using cmdOH As New Odbc.OdbcCommand(q, con)
                    cmdOH.Parameters.AddWithValue("?", Me.MessageData.MessageId)
                    Dim r As Object = cmdOH.ExecuteScalar()
                    If r IsNot Nothing AndAlso Not IsDBNull(r) Then
                        onHoldVal2 = Convert.ToInt32(r)

                        ' VB2008-compatible: use If...Then...Else instead of inline If(...)
                        If onHoldVal2 = 1 Then
                            form_message_view_mygb_captain_controls_button_on_hold.Text = "REMOVE ON HOLD"
                            form_message_view_mygb_secretary_button_on_hold.Text = "REMOVE ON HOLD"
                        Else
                            form_message_view_mygb_captain_controls_button_on_hold.Text = "ON HOLD"
                            form_message_view_mygb_secretary_button_on_hold.Text = "ON HOLD"
                        End If
                    End If
                End Using
            Finally
                If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then con.Close()
            End Try

            ' Reset UI state
            form_message_view_mygb_secretary_button_update1.Enabled = False
            hasChanges = False
            form_message_mygb_status_list.Visible = False
            isStatusListVisible = False
            form_message_pb_status_downarrow.Visible = False
            form_message_pb_status_uparrow.Visible = False
            form_message_mygb_status_clickable.BackColor = Color.FromKnownColor(KnownColor.Control)

        Catch ex As Exception
            MessageBox.Show("Failed to refresh form data: " & ex.Message, "Refresh Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            isFormLoading = False
        End Try
    End Sub

    Private Sub form_message_view_mygb_captain_controls_button_on_hold_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_message_view_mygb_captain_controls_button_on_hold.Click
        If Me.MessageData IsNot Nothing Then
            Try
                connectMe()

                ' ✅ 1. Check current message status first
                Dim currentStatus As String = ""
                Dim queryStatus As String = "SELECT status FROM sentiment_tbl WHERE id = ?"
                Using cmdStatus As New OdbcCommand(queryStatus, con)
                    cmdStatus.Parameters.AddWithValue("id", Me.MessageData.MessageId)
                    Dim readerStatus As OdbcDataReader = cmdStatus.ExecuteReader()
                    If readerStatus.Read() Then
                        currentStatus = readerStatus("status").ToString().Trim().ToUpper()
                    End If
                    readerStatus.Close()
                End Using

                ' ✅ 2. Allow only if status = PROCESS or PROCESSING
                If currentStatus <> "PROCESS" AndAlso currentStatus <> "PROCESSING" Then
                    MessageBox.Show("This sentiment cannot be placed On Hold. Status must be 'PROCESSING'.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If

                ' ✅ 3. Continue normal On Hold toggle logic
                Dim currentOnHold As Integer = 0
                Dim querySelect As String = "SELECT on_hold FROM sentiment_tbl WHERE id = ?"
                Using cmdSelect As New OdbcCommand(querySelect, con)
                    cmdSelect.Parameters.AddWithValue("id", Me.MessageData.MessageId)
                    Dim reader As OdbcDataReader = cmdSelect.ExecuteReader()
                    If reader.Read() Then
                        currentOnHold = Convert.ToInt32(reader("on_hold"))
                    End If
                    reader.Close()
                End Using

                ' Toggle the value (0 ↔ 1)
                Dim newOnHold As Integer = If(currentOnHold = 0, 1, 0)

                ' ✅ Update database
                Dim queryUpdate As String = "UPDATE sentiment_tbl SET on_hold = ? WHERE id = ?"
                Using cmd As New OdbcCommand(queryUpdate, con)
                    cmd.Parameters.AddWithValue("on_hold", newOnHold)
                    cmd.Parameters.AddWithValue("id", Me.MessageData.MessageId)
                    cmd.ExecuteNonQuery()
                End Using

                ' ✅ Insert log
                Dim currentTime As String = Now.ToString("yyyy-MM-dd HH:mm:ss")
                Dim userId As Integer = Me.UserID
                Dim userName As String = ""

                Dim queryUser As String = "SELECT first_name, last_name FROM accounts_tbl WHERE uid = ?"
                Using cmdUser As New OdbcCommand(queryUser, con)
                    cmdUser.Parameters.AddWithValue("uid", userId)
                    Dim readerUser As OdbcDataReader = cmdUser.ExecuteReader()
                    If readerUser.Read() Then
                        userName = readerUser("first_name").ToString() & " " & readerUser("last_name").ToString()
                    End If
                    readerUser.Close()
                End Using

                Dim queryInsert As String = "INSERT INTO sentiment_logs_tbl (sentiment_id, user_id, name, account_type, changed_field, old_value, new_value, change_date) VALUES (?, ?, ?, ?, ?, ?, ?, ?)"
                Using cmdInsert As New OdbcCommand(queryInsert, con)
                    cmdInsert.Parameters.AddWithValue("sentiment_id", Me.MessageData.MessageId)
                    cmdInsert.Parameters.AddWithValue("user_id", userId)
                    cmdInsert.Parameters.AddWithValue("name", userName)
                    cmdInsert.Parameters.AddWithValue("account_type", "CAPTAIN")
                    cmdInsert.Parameters.AddWithValue("changed_field", "On Hold")
                    cmdInsert.Parameters.AddWithValue("old_value", currentOnHold)
                    cmdInsert.Parameters.AddWithValue("new_value", newOnHold)
                    cmdInsert.Parameters.AddWithValue("change_date", currentTime)
                    cmdInsert.ExecuteNonQuery()
                End Using

                ' ✅ Update button text + feedback
                If newOnHold = 1 Then
                    form_message_view_mygb_captain_controls_button_on_hold.Text = "REMOVE ON HOLD"
                    RefreshFormData()
                    MessageBox.Show("Message placed On Hold. Log recorded.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    form_message_view_mygb_captain_controls_button_on_hold.Text = "ON HOLD"
                    RefreshFormData()
                    MessageBox.Show("Message removed from On Hold. Log recorded.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If

                ' ✅ 4. Refresh the parent form UI (so list immediately reflects changes)
                If TypeOf parentForm Is form_sentiments_list_viewer Then
                    Dim mainForm As form_sentiments_list_viewer = CType(parentForm, form_sentiments_list_viewer)
                    mainForm.SearchMessagesByDateRange()
                    mainForm.UpdatePieChartAndTotalCount()
                End If

            Catch ex As Exception
                MessageBox.Show("Failed to toggle On Hold: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                    con.Close()
                End If
            End Try
        End If
    End Sub

    Private Sub form_message_view_mygb_captain_controls_button_delete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_message_view_mygb_captain_controls_button_delete.Click
        form_message_view_mygb_secretary_button_delete_Click(sender, e) ' Just call the function from the secretary since it's just the same function...
    End Sub

    Private Sub form_message_view_mygb_secretary_button_on_hold_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_message_view_mygb_secretary_button_on_hold.Click
        If Me.MessageData IsNot Nothing Then
            Try
                connectMe()

                ' ✅ 1. Check current message status first
                Dim currentStatus As String = ""
                Dim queryStatus As String = "SELECT status FROM sentiment_tbl WHERE id = ?"
                Using cmdStatus As New OdbcCommand(queryStatus, con)
                    cmdStatus.Parameters.AddWithValue("id", Me.MessageData.MessageId)
                    Dim readerStatus As OdbcDataReader = cmdStatus.ExecuteReader()
                    If readerStatus.Read() Then
                        currentStatus = readerStatus("status").ToString().Trim().ToUpper()
                    End If
                    readerStatus.Close()
                End Using

                ' ✅ 2. Allow only if status = PROCESS or PROCESSING
                If currentStatus <> "PROCESS" AndAlso currentStatus <> "PROCESSING" Then
                    MessageBox.Show("This sentiment cannot be placed On Hold. Status must be 'PROCESSING'.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If

                ' ✅ 3. Continue normal On Hold toggle logic
                Dim currentOnHold As Integer = 0
                Dim querySelect As String = "SELECT on_hold FROM sentiment_tbl WHERE id = ?"
                Using cmdSelect As New OdbcCommand(querySelect, con)
                    cmdSelect.Parameters.AddWithValue("id", Me.MessageData.MessageId)
                    Dim reader As OdbcDataReader = cmdSelect.ExecuteReader()
                    If reader.Read() Then
                        currentOnHold = Convert.ToInt32(reader("on_hold"))
                    End If
                    reader.Close()
                End Using

                ' Toggle the value (0 ↔ 1)
                Dim newOnHold As Integer = If(currentOnHold = 0, 1, 0)

                ' ✅ Update database
                Dim queryUpdate As String = "UPDATE sentiment_tbl SET on_hold = ? WHERE id = ?"
                Using cmd As New OdbcCommand(queryUpdate, con)
                    cmd.Parameters.AddWithValue("on_hold", newOnHold)
                    cmd.Parameters.AddWithValue("id", Me.MessageData.MessageId)
                    cmd.ExecuteNonQuery()
                End Using

                ' ✅ Insert log
                Dim currentTime As String = Now.ToString("yyyy-MM-dd HH:mm:ss")
                Dim userId As Integer = Me.UserID
                Dim userName As String = ""

                Dim queryUser As String = "SELECT first_name, last_name FROM accounts_tbl WHERE uid = ?"
                Using cmdUser As New OdbcCommand(queryUser, con)
                    cmdUser.Parameters.AddWithValue("uid", userId)
                    Dim readerUser As OdbcDataReader = cmdUser.ExecuteReader()
                    If readerUser.Read() Then
                        userName = readerUser("first_name").ToString() & " " & readerUser("last_name").ToString()
                    End If
                    readerUser.Close()
                End Using

                Dim queryInsert As String = "INSERT INTO sentiment_logs_tbl (sentiment_id, user_id, name, account_type, changed_field, old_value, new_value, change_date) VALUES (?, ?, ?, ?, ?, ?, ?, ?)"
                Using cmdInsert As New OdbcCommand(queryInsert, con)
                    cmdInsert.Parameters.AddWithValue("sentiment_id", Me.MessageData.MessageId)
                    cmdInsert.Parameters.AddWithValue("user_id", userId)
                    cmdInsert.Parameters.AddWithValue("name", userName)
                    cmdInsert.Parameters.AddWithValue("account_type", "CAPTAIN")
                    cmdInsert.Parameters.AddWithValue("changed_field", "On Hold")
                    cmdInsert.Parameters.AddWithValue("old_value", currentOnHold)
                    cmdInsert.Parameters.AddWithValue("new_value", newOnHold)
                    cmdInsert.Parameters.AddWithValue("change_date", currentTime)
                    cmdInsert.ExecuteNonQuery()
                End Using

                ' ✅ Update button text + feedback
                If newOnHold = 1 Then
                    form_message_view_mygb_captain_controls_button_on_hold.Text = "REMOVE ON HOLD"
                    RefreshFormData()
                    MessageBox.Show("Message placed On Hold. Log recorded.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    form_message_view_mygb_captain_controls_button_on_hold.Text = "ON HOLD"
                    RefreshFormData()
                    MessageBox.Show("Message removed from On Hold. Log recorded.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If

                ' ✅ 4. Refresh the parent form UI (so list immediately reflects changes)
                If TypeOf parentForm Is form_sentiments_list_viewer Then
                    Dim mainForm As form_sentiments_list_viewer = CType(parentForm, form_sentiments_list_viewer)
                    mainForm.SearchMessagesByDateRange()
                    mainForm.UpdatePieChartAndTotalCount()
                End If

            Catch ex As Exception
                MessageBox.Show("Failed to toggle On Hold: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Finally
                If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                    con.Close()
                End If
            End Try
        End If
    End Sub

    '============================================================FOR CRYSTAL REPORT========================================================================='
    Private Function GetCurrentSentimentData(ByVal messageId As Integer, ByVal userId As Integer) As TambayanNgTinigDataSet
        Dim ds As New TambayanNgTinigDataSet()

        Try
            connectMe() ' Ensure your connection is open

            ' 1) Load the sentiment record
            ' NOTE: The SELECT * is assumed to include 'address', 'subdivision', AND 'on_hold'.
            Dim querySentiment As String = "SELECT * FROM sentiment_tbl WHERE id = ?"
            Using cmd As New Odbc.OdbcCommand(querySentiment, con)
                cmd.Parameters.AddWithValue("id", messageId)
                Using da As New Odbc.OdbcDataAdapter(cmd)
                    da.Fill(ds, "sentiment_tbl")
                End Using
            End Using

            ' 2) Load the account row for the current user
            Dim queryAccount As String = "SELECT uid, first_name, middle_name, last_name, account_type " & _
                                         "FROM accounts_tbl WHERE uid = ?"
            Using cmdAcc As New Odbc.OdbcCommand(queryAccount, con)
                cmdAcc.Parameters.AddWithValue("uid", userId)
                Using daAcc As New Odbc.OdbcDataAdapter(cmdAcc)
                    daAcc.Fill(ds, "accounts_tbl")
                End Using
            End Using

            ' 3) Add FullName column with prefix (Existing logic)
            If ds.Tables.Contains("accounts_tbl") Then
                Dim tblAcc As DataTable = ds.Tables("accounts_tbl")
                ' (FullName logic remains unchanged)
                If Not tblAcc.Columns.Contains("FullName") Then
                    tblAcc.Columns.Add("FullName", GetType(String))
                End If

                For Each r As DataRow In tblAcc.Rows
                    Dim f As String = If(IsDBNull(r("first_name")), "", r("first_name").ToString())
                    Dim m As String = If(IsDBNull(r("middle_name")), "", r("middle_name").ToString())
                    Dim l As String = If(IsDBNull(r("last_name")), "", r("last_name").ToString())

                    Dim middle As String = If(m.Trim() = "", "", m & " ")
                    Dim fullName As String = (f & " " & middle & l).Replace("  ", " ").Trim()

                    ' Prefix based on account_type
                    Dim acctType As String = If(IsDBNull(r("account_type")), "", r("account_type").ToString().ToUpper())
                    Select Case acctType
                        Case "SECRETARY"
                            fullName = "Sec. " & fullName
                        Case "CAPTAIN"
                            fullName = "Cap. " & fullName
                        Case "ADMIN"
                            fullName = "Admin " & fullName
                    End Select

                    r("FullName") = fullName
                Next
            End If

            ' 4) Add temporary DateFormatted column for sentiment_tbl (Existing logic)
            If ds.Tables.Contains("sentiment_tbl") Then
                Dim tblSent As DataTable = ds.Tables("sentiment_tbl")

                ' (DateFormatted logic remains unchanged)
                If Not tblSent.Columns.Contains("DateFormatted") Then
                    tblSent.Columns.Add("DateFormatted", GetType(String))
                End If

                For Each r As DataRow In tblSent.Rows
                    If Not IsDBNull(r("date")) Then
                        Dim dt As DateTime
                        If DateTime.TryParse(r("date").ToString(), dt) Then
                            r("DateFormatted") = dt.ToString("dd MMMM yyyy @ h:mm tt")
                        Else
                            r("DateFormatted") = r("date").ToString()
                        End If
                    End If
                Next

                ' ---------------------------------------------------------------------
                ' OVERWRITE 'address' COLUMN WITH COMBINED ADDRESS + SUBDIVISION
                ' ---------------------------------------------------------------------
                For Each r As DataRow In tblSent.Rows
                    ' Get the raw values. Use If to handle potential DBNulls.
                    Dim subdivisionName As String = If(IsDBNull(r("subdivision")), "", r("subdivision").ToString())
                    Dim originalAddress As String = If(IsDBNull(r("address")), "", r("address").ToString())

                    ' Trim whitespace for accurate checking
                    Dim trimmedSubdivision As String = subdivisionName.Trim()

                    Dim finalAddress As String = ""

                    ' Check if subdivision is empty, null, or only whitespace (VB.NET 2008 compatible check)
                    If String.IsNullOrEmpty(trimmedSubdivision) OrElse trimmedSubdivision.Length = 0 Then
                        finalAddress = originalAddress ' Use only the main address
                    Else
                        ' Combine the two fields: [original address], [subdivision]
                        finalAddress = originalAddress & ", " & trimmedSubdivision
                    End If

                    ' !!! OVERWRITE THE EXISTING 'address' COLUMN IN THE DATASET !!!
                    r("address") = finalAddress.Trim()
                Next
                ' ---------------------------------------------------------------------

                ' ---------------------------------------------------------------------
                ' ✅ NEW LOGIC: OVERRIDE STATUS TO "ON HOLD" IF on_hold = 1
                ' ---------------------------------------------------------------------
                For Each r As DataRow In tblSent.Rows
                    ' Check if on_hold column exists and has value 1
                    If Not IsDBNull(r("on_hold")) AndAlso CInt(r("on_hold")) = 1 Then
                        ' Override status to "ON HOLD"
                        r("status") = "ON HOLD"
                    End If
                    ' If on_hold = 0 or null, status remains unchanged (use original status)
                Next
                ' ---------------------------------------------------------------------
            End If

        Catch ex As Exception
            MessageBox.Show("Error loading sentiment data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try

        Return ds
    End Function

    Private Sub form_message_view_mygb_secretary_button_printsentiment_Click( _
        ByVal sender As System.Object, _
        ByVal e As System.EventArgs) _
        Handles form_message_view_mygb_secretary_button_printsentiment.Click

        If Me.MessageData IsNot Nothing Then
            Try
                ' Get the dataset for this message AND for the current user account
                Dim sentimentData As TambayanNgTinigDataSet = _
                    GetCurrentSentimentData(Me.MessageData.MessageId, Me.UserID)

                ' Create the report form and pass dataset + user id
                Dim reportViewerForm As New Form_PrintSingleSentiment()
                reportViewerForm.SentimentData = sentimentData
                reportViewerForm.UserID = Me.UserID

                ' Show report
                reportViewerForm.ShowDialog()

            Catch ex As Exception
                MessageBox.Show("Failed to generate report: " & ex.Message, _
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Else
            MessageBox.Show("No message selected to print.", _
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub form_message_view_mygb_captain_controls_button_print_sentiment_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_message_view_mygb_captain_controls_button_print_sentiment.Click
        If Me.MessageData IsNot Nothing Then
            Try
                ' Get the dataset for this message AND for the current user account
                Dim sentimentData As TambayanNgTinigDataSet = _
                    GetCurrentSentimentData(Me.MessageData.MessageId, Me.UserID)

                ' Create the report form and pass dataset + user id
                Dim reportViewerForm As New Form_PrintSingleSentiment()
                reportViewerForm.SentimentData = sentimentData
                reportViewerForm.UserID = Me.UserID

                ' Show report
                reportViewerForm.ShowDialog()

            Catch ex As Exception
                MessageBox.Show("Failed to generate report: " & ex.Message, _
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Else
            MessageBox.Show("No message selected to print.", _
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub form_message_view_mygb_captain_button_back_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_message_view_mygb_captain_button_back.Click
        Try
            ' --- 1. Check for unsaved changes ---
            If hasChanges Then
                Dim result As DialogResult = MessageBox.Show("You have unsaved changes. Do you want to discard them?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If result <> DialogResult.Yes Then Exit Sub
                form_message_view_label_subject_load.Text = _originalSubject
            End If

            ' --- 2. Hide the current message view form ---
            Me.Hide()
            Application.DoEvents()

            ' --- 3. Bring the parent form (Captain) truly to the front ---
            If Not parentForm Is Nothing Then
                parentForm.Show()
                parentForm.WindowState = FormWindowState.Normal
                parentForm.BringToFront()
                parentForm.TopMost = True
                parentForm.Focus()
                parentForm.Activate()
                Application.DoEvents()
                System.Threading.Thread.Sleep(50)
                parentForm.TopMost = False
                parentForm.Focus()

                If TypeOf parentForm Is form_sentiments_list_viewer Then
                    CType(parentForm, form_sentiments_list_viewer).form_sentiments_button_removefilters_Click(Nothing, EventArgs.Empty)
                End If

                ' --- 4. Refresh overview data and pie chart ---
                Try
                    If parentForm.GetType().GetMethod("RefreshDataOverviewReport") IsNot Nothing Then
                        parentForm.GetType().GetMethod("RefreshDataOverviewReport").Invoke(parentForm, Nothing)

                    End If
                    If parentForm.GetType().GetMethod("DrawPieChart_OverviewReport") IsNot Nothing Then
                        parentForm.GetType().GetMethod("DrawPieChart_OverviewReport").Invoke(parentForm, Nothing)

                    End If
                Catch ex As Exception
                    MessageBox.Show("Failed to refresh chart: " & ex.Message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End Try
            End If

        Catch ex As Exception
            MessageBox.Show("Error while returning to parent form: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Keep original positions so we can move things relative to them
    Private origContactTop As Integer = -1
    Private origContactValueTop As Integer = -1
    Private origTransTop As Integer = -1
    Private origTransValueTop As Integer = -1
    Private origGroupBoxHeight As Integer = -1

    ' ==============================================
    ' AUTO-FIT ADDRESS LABEL (with Transaction Auto-Fit)
    ' ==============================================
    Private Sub AutoFitAddressLabel()
        Try
            Dim lbl As Label = form_message_view_label_address_load
            Dim container As Control = form_message_view_MYGB_resident_information

            Dim leftMargin As Integer = lbl.Left - container.Left
            Dim rightMargin As Integer = 20

            lbl.UseCompatibleTextRendering = True
            lbl.AutoSize = True
            lbl.MaximumSize = New Size(container.ClientSize.Width - leftMargin - rightMargin, 0)
            lbl.Text = lbl.Text.Trim()

            lbl.PerformLayout()
            lbl.Refresh()
            container.PerformLayout()

            Dim addrBottom As Integer = lbl.Bottom
            Dim contactNewTop As Integer = addrBottom + 10

            If origContactTop <> -1 Then
                ' Position Contact Number label/value
                form_message_view_label_contact_number.Top = contactNewTop
                form_message_view_label_contact_no_load.Top = contactNewTop

                ' Get max height of contact controls
                Dim contactLabelHeight As Integer = form_message_view_label_contact_number.Height
                Dim contactValueHeight As Integer = form_message_view_label_contact_no_load.Height
                Dim maxContactHeight As Integer = Math.Max(contactLabelHeight, contactValueHeight)

                ' Position Transaction Number BELOW the contact controls
                Dim transNewTop As Integer = contactNewTop + maxContactHeight + 20
                form_message_view_label_transac_number.Top = transNewTop
                form_message_view_label_transac_no_load.Top = transNewTop + form_message_view_label_transac_number.Height + 5

            Else
                form_message_view_label_contact_number.Top = addrBottom + 10
                form_message_view_label_contact_no_load.Top = addrBottom + 10
                form_message_view_label_transac_number.Top = form_message_view_label_contact_number.Bottom + 20
                form_message_view_label_transac_no_load.Top = form_message_view_label_transac_number.Bottom + 5
            End If

            ' ===============================
            ' AUTO-FIT: Transaction number text width
            ' ===============================
            Dim transLbl As Label = form_message_view_label_transac_no_load
            Dim maxWidth As Integer = 524 - 40 ' 524 container width, 20px margin each side
            Dim txtSize As SizeF
            Dim g As Graphics = transLbl.CreateGraphics()
            txtSize = g.MeasureString(transLbl.Text, transLbl.Font)

            Dim shrinkFont As Font = transLbl.Font
            Do While txtSize.Width > maxWidth AndAlso shrinkFont.Size > 7
                shrinkFont = New Font(shrinkFont.FontFamily, shrinkFont.Size - 0.5F, shrinkFont.Style)
                txtSize = g.MeasureString(transLbl.Text, shrinkFont)
            Loop
            transLbl.Font = shrinkFont
            g.Dispose()

            ' ===============================
            ' Expand the group box if needed
            ' ===============================
            Dim neededBottom As Integer = form_message_view_label_transac_no_load.Bottom + 10
            If neededBottom > container.ClientSize.Height Then
                Dim extra As Integer = neededBottom - container.ClientSize.Height
                container.Height = container.Height + extra + 5
            End If

        Catch ex As Exception
            ' Silent fail-safe
        End Try
    End Sub


    ' ==============================================================
    ' Load a deleted sentiment message from sentiments_trash_tbl
    ' ==============================================================
    Public Sub LoadDeletedMessage(ByVal deletedId As Integer)
        Try
            connectMe()

            Dim q As String = "SELECT name, address, contact_number, subdivision, ref_num, subject, category, message, date, status, on_hold " & _
                              "FROM sentiments_trash_tbl WHERE deleted_id = ? LIMIT 1"

            Using cmd As New Odbc.OdbcCommand(q, con)
                cmd.Parameters.AddWithValue("?", deletedId)
                Dim r As Odbc.OdbcDataReader = cmd.ExecuteReader()

                If r.Read() Then

                    ' Name
                    form_message_view_label_name_load.Text = r("name").ToString()

                    ' Address (+ subdivision if exists)
                    form_message_view_label_address_load.Text = r("address").ToString() & _
                        If(IsDBNull(r("subdivision")), "", ", " & r("subdivision").ToString())

                    ' Contact number
                    form_message_view_label_contact_no_load.Text = r("contact_number").ToString()

                    ' Ref #
                    form_message_view_label_transac_no_load.Text = r("ref_num").ToString()

                    ' Subject
                    form_message_view_label_subject_load.Text = r("subject").ToString()

                    ' Category
                    form_message_label_category_load.Text = r("category").ToString()

                    ' STATUS (Processing / On Hold)
                    Dim rawStatus As String = r("status").ToString()
                    Dim onHoldFlag As Boolean = False

                    If Not IsDBNull(r("on_hold")) Then
                        onHoldFlag = (Convert.ToInt32(r("on_hold")) = 1)
                    End If

                    If rawStatus.ToUpper() = "PROCESSING" AndAlso onHoldFlag Then
                        form_message_label_status_clickable.Text = "ON HOLD"
                    Else
                        form_message_label_status_clickable.Text = rawStatus
                    End If

                    ' Message
                    form_message_view_textbox_load_message.Text = r("message").ToString()

                    ' Date
                    form_message_view_label_date_load.Text = _
                    Convert.ToDateTime(r("date")).ToString("dddd, MMMM dd, yyyy @ hh:mm tt")
                Else
                    MessageBox.Show("Deleted message not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If

                r.Close()
            End Using

            AutoFitAddressLabel()

        Catch ex As Exception
            MessageBox.Show("Error loading deleted message: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    Private Sub form_message_view_mygb_ADMIN_BTN_back_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_message_view_mygb_ADMIN_BTN_back.Click
        Try
            ' Return to Admin Form
            If Me.parentForm IsNot Nothing Then
                Me.parentForm.Show()
                Me.parentForm.BringToFront()
            End If

            Me.Close()

        Catch ex As Exception

        End Try
    End Sub

    Private Sub form_message_view_textbox_load_message_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub form_message_view_MYGB_resident_information_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub
End Class

' This class holds all the message details from the database.
Public Class MessageDetails
    Private m_FullMessage As String
    Public Property FullMessage() As String
        Get
            Return m_FullMessage
        End Get
        Set(ByVal value As String)
            m_FullMessage = value
        End Set
    End Property

    Private m_Address As String
    Public Property Address() As String
        Get
            Return m_Address
        End Get
        Set(ByVal value As String)
            m_Address = value
        End Set
    End Property

    Private m_ContactNumber As String
    Public Property ContactNumber() As String
        Get
            Return m_ContactNumber
        End Get
        Set(ByVal value As String)
            m_ContactNumber = value
        End Set
    End Property

    ' Property to hold the message status.
    Private m_MessageStatus As String
    Public Property MessageStatus() As String
        Get
            Return m_MessageStatus
        End Get
        Set(ByVal value As String)
            m_MessageStatus = value
        End Set
    End Property

    Private m_TransacNumber As String
    Public Property TransacNumber() As String
        Get
            Return m_TransacNumber
        End Get
        Set(ByVal value As String)
            m_TransacNumber = value
        End Set
    End Property

    Private m_OnHold As Integer
    Public Property OnHold() As Integer
        Get
            Return m_OnHold
        End Get
        Set(ByVal value As Integer)
            m_OnHold = value
        End Set
    End Property

End Class