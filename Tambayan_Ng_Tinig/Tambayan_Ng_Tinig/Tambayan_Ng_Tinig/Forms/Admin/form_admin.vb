Imports System.Windows.Forms
Imports System.Data.Odbc
Imports System.Data
Imports System.Text
Imports System.Drawing
Imports System.Collections.Generic

Public Class form_admin

    Private Declare Function HideCaret Lib "user32.dll" (ByVal hWnd As IntPtr) As Boolean

    ' This is the private field that will hold the reference to the login form
    Private _loginForm As form_login
    ' Declare a private field to hold the user ID
    Private ReadOnly _uid As Integer
    Private ReadOnly _logId As Integer
    Private messageView As form_message_view = Nothing

    Public ReadOnly Property UserID() As Integer
        Get
            Return _uid
        End Get
    End Property

    ' This is the new constructor that accepts a uid
    Public Sub New(ByVal uid As Integer, ByVal logId As Integer, ByVal loginForm As form_login)

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        ' Store the passed uid in the private field
        Me._uid = uid
        Me._logId = logId
        Me._loginForm = loginForm

        ' You can now use _uid anywhere in this form
        ' For example, to show it in a label:
        ' lbl_uid.Text = "User ID: " & _uid.ToString()
    End Sub

    ' This is the public property with explicit Get and Set blocks
    Public Property LoginForm() As form_login
        Get
            Return _loginForm
        End Get
        Set(ByVal value As form_login)
            _loginForm = value
        End Set
    End Property

    ' The default constructor is still needed for the designer to work properly
    Public Sub New()
        ' This call is required by the Windows Form Designer.
        InitializeComponent()
    End Sub

    Private isFormLoading As Boolean = True

    'Load Form
    Private Sub form_admin_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' Set the loading flag to prevent events from firing prematurely
        isFormLoading = True

        ' This code is for the Welcome Label.
        Dim myConnection As OdbcConnection = Nothing
        Dim myCommand As OdbcCommand = Nothing
        Dim myReader As OdbcDataReader = Nothing
        Dim lastName As String = "Unknown" ' Default value in case of error

        Try
            ' Call the connection function
            connectMe()

            ' Construct the SQL query to get the last_name based on the uid
            Dim sqlQuery As String = "SELECT last_name FROM accounts_tbl WHERE uid = ?"
            ' Create a new command object
            myCommand = New OdbcCommand(sqlQuery, con)
            myCommand.Parameters.AddWithValue("?", Me._uid)

            ' Execute the command and get the result
            myReader = myCommand.ExecuteReader()

            ' Check if a record was found
            If myReader.Read() Then
                lastName = myReader("last_name").ToString()
            End If

            ' Update the label text with the welcome message and the fetched last name
            form_admin_test_label.Text = "Welcome Admin, " & lastName & "!"
        Catch ex As Exception
            ' Handle any errors that may occur
            MessageBox.Show("An error occurred while loading user data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            form_admin_test_label.Text = "Welcome Admin, " ' Show an error message on the label
        Finally
            ' Always close the connection and reader
            If Not myReader Is Nothing Then myReader.Close()
            If Not con Is Nothing Then con.Close()
        End Try

        ' Set default selection to "Fill"
        form_admin_cb_autosizecolumnsmode_settings.SelectedItem = "Fill"

        ' Set default AutoSizeColumnsMode to "Fill"
        form_admin_datagridview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        ' Create the form_message_view instance only once
        If messageView Is Nothing Then
            messageView = New form_message_view(Me)
            messageView.Owner = Me
        End If

        ' Initialize the visibility of the view button
        form_admin_sentiments_mgmt_button_view.Visible = False
        form_admin_sentiments_mgmt_button_delete.Visible = False

        ' Set the correct group box to be visible
        form_admin_mygb_acc_mgmt.Visible = True
        form_admin_mygb_sentiments_mgmt.Visible = False
        form_admin_mygb_sentiments_logs_mgmt.Visible = False
        form_admin_mygb_subdivision_mgmt.Visible = False

        ' Ensure the account type filter starts at -ALL-
        If form_admin_cb_sentiments_logs_account_type.Items.Count > 0 Then
            form_admin_cb_sentiments_logs_account_type.SelectedItem = "-ALL-"
        End If

        ' Populate the ComboBox (this will set SelectedValue internally)
        PopulateAdminComboBox()

        ' Now loading is complete, allow events to fire
        isFormLoading = False

        ' Force-load the accounts table data
        LoadDataGrid("accounts_tbl")
        RenameHeaders(Not form_admin_checkbox_showfielddatabasename.Checked, "accounts_tbl")
    End Sub

    Private Sub form_admin_datagridview_DataBindingComplete(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewBindingCompleteEventArgs) Handles form_admin_datagridview.DataBindingComplete
        ' Check if the ComboBox has a selected value before attempting to use it
        If form_admin_combobox.SelectedValue IsNot Nothing Then
            Dim tableName As String = form_admin_combobox.SelectedValue.ToString()
            ' The checkbox controls whether we show friendly names or not
            RenameHeaders(Not form_admin_checkbox_showfielddatabasename.Checked, tableName)
        End If
    End Sub

    Private Sub form_admin_Shown(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Shown
        form_admin_acc_mgmt_tb_firstname.Focus()
        GetNextUserID()

        ' Populate Category ComboBox
        form_admin_cb_sentiment_management_sortby_category.Items.Add("-ALL-")
        form_admin_cb_sentiment_management_sortby_category.Items.Add("SUGGESTIONS")
        form_admin_cb_sentiment_management_sortby_category.Items.Add("COMPLAIN")
        form_admin_cb_sentiment_management_sortby_category.Items.Add("CONCERN")
        form_admin_cb_sentiment_management_sortby_category.Items.Add("FEEDBACK")
        form_admin_cb_sentiment_management_sortby_category.SelectedItem = "-ALL-"

        ' Populate Status ComboBox
        form_admin_cb_sentiment_management_sortby_status.Items.Add("-ALL-")
        form_admin_cb_sentiment_management_sortby_status.Items.Add("SUBMITTED")
        form_admin_cb_sentiment_management_sortby_status.Items.Add("ACKNOWLEDGED")
        form_admin_cb_sentiment_management_sortby_status.Items.Add("APPROVED")
        form_admin_cb_sentiment_management_sortby_status.Items.Add("PROCESSING")
        form_admin_cb_sentiment_management_sortby_status.Items.Add("REDIRECTED")
        form_admin_cb_sentiment_management_sortby_status.Items.Add("RESOLVED")
        form_admin_cb_sentiment_management_sortby_status.Items.Add("DENIED")
        form_admin_cb_sentiment_management_sortby_status.SelectedItem = "-ALL-"

        ' Populate Sentiment Logs Account Type ComboBox
        form_admin_cb_sentiments_logs_account_type.Items.Add("-ALL-")
        form_admin_cb_sentiments_logs_account_type.Items.Add("SECRETARY")
        form_admin_cb_sentiments_logs_account_type.Items.Add("CAPTAIN")
        form_admin_cb_sentiments_logs_account_type.Items.Add("ADMIN")
        form_admin_cb_sentiments_logs_account_type.SelectedItem = "-ALL-"

        ' Initialize the visibility of the reset button
        UpdateResetButtonVisibility()
    End Sub

    Private Sub form_admin_datagridview_SelectionChanged(ByVal sender As Object, ByVal e As EventArgs) Handles form_admin_datagridview.SelectionChanged
        ' Check if any rows are selected
        Dim isRowSelected As Boolean = form_admin_datagridview.SelectedRows.Count > 0

        form_admin_sentiments_mgmt_button_view.Visible = isRowSelected
        form_admin_sentiments_mgmt_button_delete.Visible = isRowSelected

        ' Show button if at least one row is selected
        If form_admin_datagridview.SelectedRows.Count > 0 Then
            form_admin_button_sentiments_logs_delete_log.Visible = True
        Else
            form_admin_button_sentiments_logs_delete_log.Visible = False
        End If
    End Sub

    Private Sub RenameHeaders(ByVal showFriendlyNames As Boolean, ByVal tableName As String)
        If form_admin_datagridview.Columns.Count = 0 Then
            Return
        End If

        Dim headerMap As New Dictionary(Of String, String)

        Select Case tableName
            Case "accounts_logs_tbl"
                headerMap.Add("id", "Log ID")
                headerMap.Add("name", "Name")
                headerMap.Add("account_type", "Account Type")
                headerMap.Add("log_in_time", "Log-in DateTime")
                headerMap.Add("log_out_time", "Log-out DateTime")

            Case "accounts_tbl"
                headerMap.Add("uid", "User ID")
                headerMap.Add("first_name", "First Name")
                headerMap.Add("middle_name", "Middle Name")
                headerMap.Add("last_name", "Last Name")
                headerMap.Add("contact_number", "Contact Number")
                headerMap.Add("birthdate", "Birth Date")
                headerMap.Add("username", "Username")
                headerMap.Add("password", "Password")
                headerMap.Add("pin_code", "Pin Code")
                headerMap.Add("email", "Email")
                headerMap.Add("account_type", "Account Type")
                headerMap.Add("creation_date", "Creation Date")
                headerMap.Add("user_status", "User Status")

            Case "sentiment_tbl"
                headerMap.Add("id", "Sentiment ID")
                headerMap.Add("name", "Name")
                headerMap.Add("address", "Address")
                headerMap.Add("contact_number", "Contact Number")
                headerMap.Add("date", "Date")
                headerMap.Add("category", "Category")
                headerMap.Add("subject", "Subject")
                headerMap.Add("message", "Message")
                headerMap.Add("ref_num", "Reference Number")
                headerMap.Add("status", "Status")

            Case "sentiment_logs_tbl"
                headerMap.Add("id", "Log ID")
                headerMap.Add("sentiment_id", "Sentiment ID")
                headerMap.Add("name", "Name")
                headerMap.Add("old_status", "Old Status")
                headerMap.Add("new_status", "New Status")
                headerMap.Add("category", "Category")
                headerMap.Add("change_date", "Change DateTime")

            Case "subdivision_tbl"
                headerMap.Add("subdivision_id", "Subdivision ID")
                headerMap.Add("subdivision_name", "Subdivision Name")
                headerMap.Add("guide_text", "Guide Text for Address Text Box")

        End Select

        For Each column As DataGridViewColumn In form_admin_datagridview.Columns
            If showFriendlyNames AndAlso headerMap.ContainsKey(column.Name) Then
                column.HeaderText = headerMap(column.Name)
            Else
                column.HeaderText = column.Name
            End If
        Next
    End Sub

    'Autopopulate Combobox above the datagridview
    Public Sub PopulateAdminComboBox()
        Dim query As String = "SHOW TABLES FROM tnt_db"

        'Ordering
        Dim orderedTables As New List(Of String)()
        orderedTables.Add("accounts_tbl")
        orderedTables.Add("accounts_logs_tbl")
        orderedTables.Add("sentiment_tbl")
        orderedTables.Add("sentiment_logs_tbl")
        orderedTables.Add("subdivision_tbl")

        Dim tableMapping As New Dictionary(Of String, String)()
        tableMapping.Add("accounts_logs_tbl", "Account Logs")
        tableMapping.Add("accounts_tbl", "Accounts")
        tableMapping.Add("sentiment_logs_tbl", "Sentiment Logs")
        tableMapping.Add("sentiment_tbl", "Sentiments")
        tableMapping.Add("subdivision_tbl", "Subdivisions")

        Try
            connectMe()

            If con.State = ConnectionState.Open Then
                ' Get a list of actual tables from the database
                Dim actualDbTables As New List(Of String)()
                Using cmd As New OdbcCommand(query, con)
                    Using reader As OdbcDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            actualDbTables.Add(reader(0).ToString())
                        End While
                    End Using
                End Using

                Dim dt As New DataTable()
                dt.Columns.Add("FriendlyName", GetType(String))
                dt.Columns.Add("TableName", GetType(String))

                ' Iterate through your desired order and only add tables that exist
                For Each dbTableName As String In orderedTables
                    If actualDbTables.Contains(dbTableName) Then
                        Dim friendlyName As String = If(tableMapping.ContainsKey(dbTableName), tableMapping(dbTableName), dbTableName)
                        dt.Rows.Add(friendlyName, dbTableName)
                    End If
                Next

                form_admin_combobox.DataSource = dt
                form_admin_combobox.DisplayMember = "FriendlyName"
                form_admin_combobox.ValueMember = "TableName"
                form_admin_combobox.SelectedValue = "accounts_tbl"
            End If

        Catch ex As Exception
            MessageBox.Show("Error loading tables: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                con.Close() ' This will be closed by the calling method's Finally block
            End If
        End Try
    End Sub

    ' Event handler to load data into the DataGridView
    Private Sub form_admin_combobox_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles form_admin_combobox.SelectedIndexChanged
        ' Don't process events during form loading
        If isFormLoading Then
            Exit Sub
        End If

        ' FIX: Check SelectedItem and cast to DataRowView to reliably get the table name.
        ' This prevents the "System.Data.DataRowView" error.
        If form_admin_combobox.SelectedItem IsNot Nothing AndAlso TypeOf form_admin_combobox.SelectedItem Is DataRowView Then
            Dim rowView As DataRowView = CType(form_admin_combobox.SelectedItem, DataRowView)
            Dim tableName As String = rowView("TableName").ToString()

            ' Hide all group boxes first for a clean state
            form_admin_mygb_acc_mgmt.Visible = False
            form_admin_mygb_sentiments_mgmt.Visible = False
            form_admin_mygb_sentiments_logs_mgmt.Visible = False
            form_admin_mygb_subdivision_mgmt.Visible = False

            If tableName = "accounts_tbl" Then
                form_admin_mygb_acc_mgmt.Visible = True
                ClearAccMGMTFields()
                GetNextUserID()
                form_admin_acc_mgmt_tb_firstname.Focus()
                RenameHeaders(Not form_admin_checkbox_showfielddatabasename.Checked, tableName)

            ElseIf tableName = "sentiment_tbl" Then
                form_admin_mygb_sentiments_mgmt.Visible = True
                UpdateSentimentDataGridView() ' Load sentiment data based on checkbox states
                RenameHeaders(Not form_admin_checkbox_showfielddatabasename.Checked, tableName)

            ElseIf tableName = "sentiment_logs_tbl" Then
                form_admin_mygb_sentiments_logs_mgmt.Visible = True
                ' Show the Sentiment Logs group box
                form_admin_mygb_sentiments_mgmt.Visible = True
                ' Load the Sentiment Logs with JOIN (custom view)
                LoadSentimentLogs()
                ' Default USERS filter to -ALL-
                form_admin_cb_sentiments_logs_account_type.SelectedItem = "-ALL-"
                LoadSentimentsLogsUsers("-ALL-")
                form_admin_datagridview.ClearSelection()
                form_admin_datagridview_sentiments_logs_users.ClearSelection()
                RenameHeaders(Not form_admin_checkbox_showfielddatabasename.Checked, tableName)

                form_admin_mygb_sentiments_mgmt.Visible = False

            ElseIf tableName = "subdivision_tbl" Then
                form_admin_mygb_subdivision_mgmt.Visible = True
                form_admin_mygb_subdivision_mgmt_button_add.Enabled = True
                form_admin_mygb_subdivision_mgmt_button_edit.Enabled = False
                form_admin_mygb_subdivision_mgmt_button_update.Enabled = False
                form_admin_mygb_subdivision_mgmt_delete_subdivision.Enabled = False
                ClearSubdivisionMGMTFields()
                GetNextSubdivisionID()
                RenameHeaders(Not form_admin_checkbox_showfielddatabasename.Checked, tableName)
            End If

            Try
                If con.State = ConnectionState.Closed Then
                    connectMe()
                End If

                ' Only run default query if not sentiment_logs_tbl or sentiment_tbl
                If tableName <> "sentiment_logs_tbl" AndAlso tableName <> "sentiment_tbl" Then
                    Dim query As String = "SELECT * FROM `" & tableName & "`"
                    Using da As New OdbcDataAdapter(query, con)
                        Dim dt As New DataTable()
                        da.Fill(dt)
                        form_admin_datagridview.DataSource = dt
                    End Using
                End If

            Catch ex As Exception
                MessageBox.Show("Error loading data from table: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                    con.Close()
                End If
            End Try
        End If
    End Sub

    ' Datagrid Function (click)
    Private Sub form_admin_datagridview_CellClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs) Handles form_admin_datagridview.CellClick
        ' Ensure a valid row was clicked
        If e.RowIndex >= 0 Then
            ' Get the selected row
            Dim row As DataGridViewRow = Me.form_admin_datagridview.Rows(e.RowIndex)

            ' Use SelectedValue to get the actual table name
            Select Case form_admin_combobox.SelectedValue.ToString()
                Case "accounts_tbl"
                    ' Check if the columns exist before accessing them
                    If Me.form_admin_datagridview.Columns.Contains("uid") AndAlso _
                       Me.form_admin_datagridview.Columns.Contains("first_name") AndAlso _
                       Me.form_admin_datagridview.Columns.Contains("middle_name") AndAlso _
                       Me.form_admin_datagridview.Columns.Contains("last_name") AndAlso _
                       Me.form_admin_datagridview.Columns.Contains("contact_number") AndAlso _
                       Me.form_admin_datagridview.Columns.Contains("birthdate") AndAlso _
                       Me.form_admin_datagridview.Columns.Contains("username") AndAlso _
                       Me.form_admin_datagridview.Columns.Contains("password") AndAlso _
                       Me.form_admin_datagridview.Columns.Contains("email") AndAlso _
                       Me.form_admin_datagridview.Columns.Contains("account_type") Then

                        ' Assign the data from the row to the corresponding text boxes and controls.
                        form_admin_acc_mgmt_tb_uid.Text = row.Cells("uid").Value.ToString()
                        form_admin_acc_mgmt_tb_firstname.Text = row.Cells("first_name").Value.ToString()
                        form_admin_acc_mgmt_tb_middlename.Text = row.Cells("middle_name").Value.ToString()
                        form_admin_acc_mgmt_tb_lastname.Text = row.Cells("last_name").Value.ToString()
                        form_admin_acc_mgmt_tb_contactno.Text = row.Cells("contact_number").Value.ToString()
                        form_admin_acc_mgmt_tb_username.Text = row.Cells("username").Value.ToString()
                        form_admin_acc_mgmt_tb_password.Text = row.Cells("password").Value.ToString()
                        form_admin_acc_mgmt_tb_email.Text = row.Cells("email").Value.ToString()

                        ' Special handling for the DateTimePicker and ComboBox
                        Dim birthdateValue As Object = row.Cells("birthdate").Value
                        If birthdateValue IsNot Nothing AndAlso IsDate(birthdateValue) Then
                            form_admin_acc_mgmt_dtp_birthdate.Value = Convert.ToDateTime(birthdateValue)
                        End If

                        Dim accTypeValue As String = row.Cells("account_type").Value.ToString()
                        If form_admin_acc_mgmt_cb_acctype.Items.Contains(accTypeValue) Then
                            form_admin_acc_mgmt_cb_acctype.SelectedItem = accTypeValue
                        Else
                            form_admin_acc_mgmt_cb_acctype.Text = accTypeValue
                        End If

                        'Enables/Disables the controls to prevent editing ===
                        'TextBoxes Etc.
                        form_admin_acc_mgmt_tb_firstname.Enabled = False
                        form_admin_acc_mgmt_tb_middlename.Enabled = False
                        form_admin_acc_mgmt_tb_lastname.Enabled = False
                        form_admin_acc_mgmt_tb_contactno.Enabled = False
                        form_admin_acc_mgmt_dtp_birthdate.Enabled = False
                        form_admin_acc_mgmt_tb_username.Enabled = False
                        form_admin_acc_mgmt_tb_password.Enabled = False
                        form_admin_acc_mgmt_tb_email.Enabled = False
                        form_admin_acc_mgmt_cb_acctype.Enabled = False
                        'Buttons
                        form_admin_acc_mgmt_button_add_account.Enabled = False
                        form_admin_acc_mgmt_button_edit_account.Enabled = True
                        form_admin_acc_mgmt_button_update_account.Enabled = False
                        form_admin_acc_mgmt_button_delete_account.Enabled = True
                        ' ===================================================
                    End If

                Case "subdivision_tbl"

                    form_admin_mygb_subdivision_mgmt_tb_subid.Text = row.Cells("subdivision_id").Value.ToString()
                    form_admin_mygb_subdivision_mgmt_tb_subname.Text = row.Cells("subdivision_name").Value.ToString()
                    form_admin_mygb_subdivision_mgmt_tb_sub_guide_text.Text = row.Cells("guide_text").Value.ToString()

                    form_admin_mygb_subdivision_mgmt_tb_subname.Enabled = False
                    form_admin_mygb_subdivision_mgmt_tb_sub_guide_text.Enabled = False
                    form_admin_mygb_subdivision_mgmt_button_add.Enabled = False
                    form_admin_mygb_subdivision_mgmt_button_edit.Enabled = True
                    form_admin_mygb_subdivision_mgmt_button_update.Enabled = False
                    form_admin_mygb_subdivision_mgmt_delete_subdivision.Enabled = True

            End Select
        End If
    End Sub

    Private Sub form_admin_checkbox_showfielddatabasename_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles form_admin_checkbox_showfielddatabasename.CheckedChanged
        Dim tableName As String = form_admin_combobox.SelectedValue.ToString()
        RenameHeaders(Not form_admin_checkbox_showfielddatabasename.Checked, tableName)
    End Sub

    Private Sub form_admin_mygb_acc_mgmtd_checkbox_showtabledatabasename_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) Handles form_admin_mygb_acc_mgmtd_checkbox_showtabledatabasename.CheckedChanged
        ' Store the currently selected table
        Dim selectedTable As String = ""
        If form_admin_combobox.SelectedValue IsNot Nothing Then
            selectedTable = form_admin_combobox.SelectedValue.ToString()
        End If

        If form_admin_mygb_acc_mgmtd_checkbox_showtabledatabasename.Checked Then
            form_admin_combobox.DisplayMember = "TableName"
        Else
            form_admin_combobox.DisplayMember = "FriendlyName"
        End If

        ' Restore the selected table
        If Not String.IsNullOrEmpty(selectedTable) Then
            Try
                form_admin_combobox.SelectedValue = selectedTable
            Catch ex As Exception
                ' Handle the case where the selected value is not found after changing the display member
            End Try
        End If
    End Sub

    '====================================================ACCOUNT MANAGEMENT================================================================='
    'USERID GetUserID
    Private Sub GetNextUserID()
        Dim nextID As Integer = 1 ' Default value if no records exist

        Try
            ' Ensure the connection is open
            If con.State = ConnectionState.Closed Then
                connectMe()
            End If

            ' Query to get the maximum uid from accounts_tbl
            Dim query As String = "SELECT MAX(uid) FROM accounts_tbl"

            Using cmd As New OdbcCommand(query, con)
                Dim result As Object = cmd.ExecuteScalar()

                ' Check if the result is not DBNull or Nothing
                If result IsNot Nothing AndAlso result IsNot DBNull.Value Then
                    ' Convert the result to an integer and add 1
                    nextID = Convert.ToInt32(result) + 1
                End If
            End Using

        Catch ex As Exception
            ' Handle any errors that may occur
            MessageBox.Show("Error getting next User ID: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try

        ' Set the textbox text to the calculated next ID
        form_admin_acc_mgmt_tb_uid.Text = nextID.ToString()
    End Sub

    Private Sub form_admin_tb_uid_GotFocus(ByVal sender As Object, ByVal e As EventArgs) Handles form_admin_acc_mgmt_tb_uid.GotFocus
        HideCaret(form_admin_acc_mgmt_tb_uid.Handle)
    End Sub

    'Buttons

    'Add Button
    Private Sub form_admin_acc_mgmt_button_add_account_Click(ByVal sender As Object, ByVal e As EventArgs) Handles form_admin_acc_mgmt_button_add_account.Click

        ' --- Validation Logic ---
        ' Check if First Name is empty or only whitespace
        If form_admin_acc_mgmt_tb_firstname.Text.Trim() = "" Then
            MessageBox.Show("Please enter a first name.", "Invalid First Name", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            form_admin_acc_mgmt_tb_firstname.Focus()
            Return
        End If

        ' Check if Last Name is empty or only whitespace
        If form_admin_acc_mgmt_tb_lastname.Text.Trim() = "" Then
            MessageBox.Show("Please enter a last name.", "Invalid Last Name", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            form_admin_acc_mgmt_tb_lastname.Focus()
            Return
        End If

        ' Check Contact Number
        If form_admin_acc_mgmt_tb_contactno.Text.Trim() = "" Then
            MessageBox.Show("Please enter a contact number.", "Invalid Contact Number", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            form_admin_acc_mgmt_tb_contactno.Focus()
            Return
        End If

        ' Validate Birth Date (must be 18 years or older)
        Dim today As DateTime = DateTime.Today
        Dim age As Integer = today.Year - form_admin_acc_mgmt_dtp_birthdate.Value.Year
        If form_admin_acc_mgmt_dtp_birthdate.Value.Date > today.AddYears(-age) Then
            age -= 1
        End If

        If age < 18 Then
            MessageBox.Show("Account holders must be at least 18 years old. Please enter a valid birth date.", "Invalid Birth Date", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            form_admin_acc_mgmt_dtp_birthdate.Focus()
            Return
        End If

        ' Check if Username is empty or only whitespace
        If form_admin_acc_mgmt_tb_username.Text.Trim() = "" Then
            MessageBox.Show("Please enter a username.", "Invalid Username", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            form_admin_acc_mgmt_tb_username.Focus()
            Return
        End If

        ' Check if Password is empty or only whitespace
        If form_admin_acc_mgmt_tb_password.Text.Trim() = "" Then
            MessageBox.Show("Please enter a password.", "Invalid Password", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            form_admin_acc_mgmt_tb_password.Focus()
            Return
        End If

        ' Check if Account Type is selected
        If form_admin_acc_mgmt_cb_acctype.SelectedItem Is Nothing OrElse form_admin_acc_mgmt_cb_acctype.SelectedItem.ToString() = "Select Type" Then
            MessageBox.Show("Please select an account type.", "Invalid Account Type", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            form_admin_acc_mgmt_cb_acctype.Focus()
            Return
        End If

        ' --- Database Insertion Logic ---
        ' If all validations pass, proceed with database insertion
        Dim myCommand As OdbcCommand = Nothing
        Dim sqlQuery As String = "INSERT INTO `accounts_tbl` (`uid`, `first_name`, `middle_name`, `last_name`, `contact_number`, `birthdate`, `username`, `password`, `email`, `account_type`, `creation_date`, `user_status`) VALUES (?, ?, ?, ?, ?, ?, ?, SHA2(?, 256), ?, ?, ?, ?)"

        Try
            connectMe()

            myCommand = New OdbcCommand(sqlQuery, con)
            myCommand.Parameters.AddWithValue("?", form_admin_acc_mgmt_tb_uid.Text)
            myCommand.Parameters.AddWithValue("?", form_admin_acc_mgmt_tb_firstname.Text)
            myCommand.Parameters.AddWithValue("?", form_admin_acc_mgmt_tb_middlename.Text)
            myCommand.Parameters.AddWithValue("?", form_admin_acc_mgmt_tb_lastname.Text)
            myCommand.Parameters.AddWithValue("?", form_admin_acc_mgmt_tb_contactno.Text)
            myCommand.Parameters.AddWithValue("?", form_admin_acc_mgmt_dtp_birthdate.Value.ToString("yyyy-MM-dd"))
            myCommand.Parameters.AddWithValue("?", form_admin_acc_mgmt_tb_username.Text)
            myCommand.Parameters.AddWithValue("?", form_admin_acc_mgmt_tb_password.Text)
            myCommand.Parameters.AddWithValue("?", form_admin_acc_mgmt_tb_email.Text)
            myCommand.Parameters.AddWithValue("?", form_admin_acc_mgmt_cb_acctype.SelectedItem.ToString())
            myCommand.Parameters.AddWithValue("?", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))
            myCommand.Parameters.AddWithValue("?", "OFFLINE")

            Dim rowsAffected As Integer = myCommand.ExecuteNonQuery()

            If rowsAffected > 0 Then
                MessageBox.Show("New account added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Reload the data grid view to show the new account
                form_admin_combobox_SelectedIndexChanged(Nothing, Nothing)
                ClearAccMGMTFields()
                GetNextUserID()

            Else
                MessageBox.Show("Account was not added. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception
            MessageBox.Show("An error occurred while adding the account: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If Not con Is Nothing Then con.Close()
        End Try
    End Sub

    Private Sub form_admin_acc_mgmt_button_edit_account_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_admin_acc_mgmt_button_edit_account.Click

        'Enables/Disables the controls to prevent editing ===
        'TextBoxes Etc.
        form_admin_acc_mgmt_tb_firstname.Enabled = True
        form_admin_acc_mgmt_tb_middlename.Enabled = True
        form_admin_acc_mgmt_tb_lastname.Enabled = True
        form_admin_acc_mgmt_tb_contactno.Enabled = True
        form_admin_acc_mgmt_dtp_birthdate.Enabled = True
        form_admin_acc_mgmt_tb_username.Enabled = True
        form_admin_acc_mgmt_tb_password.Enabled = True
        form_admin_acc_mgmt_tb_email.Enabled = True
        form_admin_acc_mgmt_cb_acctype.Enabled = True
        'Buttons
        form_admin_acc_mgmt_button_add_account.Enabled = False
        form_admin_acc_mgmt_button_edit_account.Enabled = False
        form_admin_acc_mgmt_button_update_account.Enabled = True
        form_admin_acc_mgmt_button_delete_account.Enabled = False
        ' ===================================================

        ' Set the focus back to the first name textbox
        form_admin_acc_mgmt_tb_firstname.Focus()
    End Sub

    'Clear Fields Button
    Private Sub form_admin_acc_mgmt_button_clear_fields_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_admin_acc_mgmt_button_clear_fields.Click
        ClearAccMGMTFields()
        form_admin_datagridview.ClearSelection()
        GetNextUserID()
    End Sub

    'Update Button
    Private Sub form_admin_acc_mgmt_button_update_account_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_admin_acc_mgmt_button_update_account.Click
        ' --- Validation Logic ---
        ' Check if First Name is empty or only whitespace
        If form_admin_acc_mgmt_tb_firstname.Text.Trim() = "" Then
            MessageBox.Show("Please enter a first name.", "Invalid First Name", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            form_admin_acc_mgmt_tb_firstname.Focus()
            Return
        End If

        ' Check if Last Name is empty or only whitespace
        If form_admin_acc_mgmt_tb_lastname.Text.Trim() = "" Then
            MessageBox.Show("Please enter a last name.", "Invalid Last Name", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            form_admin_acc_mgmt_tb_lastname.Focus()
            Return
        End If

        ' Check Contact Number
        If form_admin_acc_mgmt_tb_contactno.Text.Trim() = "" Then
            MessageBox.Show("Please enter a contact number.", "Invalid Contact Number", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            form_admin_acc_mgmt_tb_contactno.Focus()
            Return
        End If

        ' Validate Birth Date (must be 18 years or older)
        Dim today As DateTime = DateTime.Today
        Dim age As Integer = today.Year - form_admin_acc_mgmt_dtp_birthdate.Value.Year
        If form_admin_acc_mgmt_dtp_birthdate.Value.Date > today.AddYears(-age) Then
            age -= 1
        End If

        If age < 18 Then
            MessageBox.Show("Account holders must be at least 18 years old. Please enter a valid birth date.", "Invalid Birth Date", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            form_admin_acc_mgmt_dtp_birthdate.Focus()
            Return
        End If

        ' Check if Username is empty or only whitespace
        If form_admin_acc_mgmt_tb_username.Text.Trim() = "" Then
            MessageBox.Show("Please enter a username.", "Invalid Username", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            form_admin_acc_mgmt_tb_username.Focus()
            Return
        End If

        ' Check if Password is empty or only whitespace
        If form_admin_acc_mgmt_tb_password.Text.Trim() = "" Then
            MessageBox.Show("Please enter a password.", "Invalid Password", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            form_admin_acc_mgmt_tb_password.Focus()
            Return
        End If

        ' Check if Account Type is selected
        If form_admin_acc_mgmt_cb_acctype.SelectedItem Is Nothing OrElse form_admin_acc_mgmt_cb_acctype.SelectedItem.ToString() = "Select Type" Then
            MessageBox.Show("Please select an account type.", "Invalid Account Type", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            form_admin_acc_mgmt_cb_acctype.Focus()
            Return
        End If

        ' --- Add Confirmation Here ---
        Dim confirmResult As DialogResult = MessageBox.Show("Are you sure you want to update this account?", _
                                                            "Confirm Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        ' If the user clicks 'No', exit the subroutine
        If confirmResult = DialogResult.No Then
            Return
        End If

        ' --- Database Update Logic ---
        ' If all validations pass, proceed with database update
        Dim myCommand As OdbcCommand = Nothing
        Dim sqlQuery As String = "UPDATE `accounts_tbl` SET `first_name` = ?, `middle_name` = ?, `last_name` = ?, `contact_number` = ?, `birthdate` = ?, `username` = ?, `password` = SHA2(?, 256), `email` = ?, `account_type` = ? WHERE `uid` = ?"

        Try
            connectMe()

            myCommand = New OdbcCommand(sqlQuery, con)
            myCommand.Parameters.AddWithValue("?", form_admin_acc_mgmt_tb_firstname.Text)
            myCommand.Parameters.AddWithValue("?", form_admin_acc_mgmt_tb_middlename.Text)
            myCommand.Parameters.AddWithValue("?", form_admin_acc_mgmt_tb_lastname.Text)
            myCommand.Parameters.AddWithValue("?", form_admin_acc_mgmt_tb_contactno.Text)
            myCommand.Parameters.AddWithValue("?", form_admin_acc_mgmt_dtp_birthdate.Value.ToString("yyyy-MM-dd"))
            myCommand.Parameters.AddWithValue("?", form_admin_acc_mgmt_tb_username.Text)
            myCommand.Parameters.AddWithValue("?", form_admin_acc_mgmt_tb_password.Text)
            myCommand.Parameters.AddWithValue("?", form_admin_acc_mgmt_tb_email.Text)
            myCommand.Parameters.AddWithValue("?", form_admin_acc_mgmt_cb_acctype.SelectedItem.ToString())
            myCommand.Parameters.AddWithValue("?", form_admin_acc_mgmt_tb_uid.Text) ' The UID is used to identify the record to update

            Dim rowsAffected As Integer = myCommand.ExecuteNonQuery()

            If rowsAffected > 0 Then
                MessageBox.Show("Account updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Reload the data grid view to show the updated account
                form_admin_combobox_SelectedIndexChanged(Nothing, Nothing)

                ' Clear all input fields and reset the form
                ClearAccMGMTFields()
                GetNextUserID()
            Else
                MessageBox.Show("Account was not updated. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception
            MessageBox.Show("An error occurred while updating the account: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If Not con Is Nothing Then con.Close()
        End Try

    End Sub

    'Delete Button
    Private Sub form_admin_acc_mgmt_button_delete_account_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_admin_acc_mgmt_button_delete_account.Click
        ' Get the UID to be deleted
        Dim uidToDelete As String = form_admin_acc_mgmt_tb_uid.Text

        ' Check if a UID is selected
        If String.IsNullOrEmpty(uidToDelete) OrElse uidToDelete.Trim() = "" Then
            MessageBox.Show("Please select an account to delete.", "No Account Selected", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        ' Ask for confirmation before deleting
        Dim confirmResult As DialogResult
        confirmResult = MessageBox.Show("Are you sure you want to permanently delete this account? This action cannot be undone.", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        If confirmResult = DialogResult.Yes Then
            Dim myCommand As OdbcCommand = Nothing
            Dim sqlQuery As String = "DELETE FROM `accounts_tbl` WHERE `uid` = ?"

            Try
                connectMe()

                myCommand = New OdbcCommand(sqlQuery, con)
                myCommand.Parameters.AddWithValue("?", uidToDelete)

                Dim rowsAffected As Integer = myCommand.ExecuteNonQuery()

                If rowsAffected > 0 Then
                    MessageBox.Show("Account successfully deleted!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    ' Reload the data grid view and clear the form
                    form_admin_combobox_SelectedIndexChanged(Nothing, Nothing)
                    ClearAccMGMTFields()
                Else
                    MessageBox.Show("No account was deleted. The account may not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If

            Catch ex As Exception
                MessageBox.Show("An error occurred while deleting the account: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If Not con Is Nothing Then con.Close()
            End Try
        End If
    End Sub

    ' Function to clear the form fields and reset to default state
    Private Sub ClearAccMGMTFields()
        ' Clear all textboxes
        form_admin_acc_mgmt_tb_firstname.Text = ""
        form_admin_acc_mgmt_tb_middlename.Text = ""
        form_admin_acc_mgmt_tb_lastname.Text = ""
        form_admin_acc_mgmt_tb_contactno.Text = ""
        form_admin_acc_mgmt_tb_username.Text = ""
        form_admin_acc_mgmt_tb_password.Text = ""
        form_admin_acc_mgmt_tb_email.Text = ""

        ' Reset the DateTimePicker to the current date and time
        form_admin_acc_mgmt_dtp_birthdate.Value = DateTime.Now

        ' Reset the ComboBox to the default "Select Type" text
        form_admin_acc_mgmt_cb_acctype.SelectedItem = Nothing
        form_admin_acc_mgmt_cb_acctype.Text = "Select Type"

        'Enables/Disables the controls to prevent editing ===
        'TextBoxes Etc.
        form_admin_acc_mgmt_tb_firstname.Enabled = True
        form_admin_acc_mgmt_tb_middlename.Enabled = True
        form_admin_acc_mgmt_tb_lastname.Enabled = True
        form_admin_acc_mgmt_tb_contactno.Enabled = True
        form_admin_acc_mgmt_dtp_birthdate.Enabled = True
        form_admin_acc_mgmt_tb_username.Enabled = True
        form_admin_acc_mgmt_tb_password.Enabled = True
        form_admin_acc_mgmt_tb_email.Enabled = True
        form_admin_acc_mgmt_cb_acctype.Enabled = True
        'Buttons
        form_admin_acc_mgmt_button_add_account.Enabled = True
        form_admin_acc_mgmt_button_edit_account.Enabled = False
        form_admin_acc_mgmt_button_update_account.Enabled = False
        form_admin_acc_mgmt_button_delete_account.Enabled = False
        ' ===================================================

        ' Set the focus back to the first name textbox
        form_admin_acc_mgmt_tb_firstname.Focus()
        GetNextUserID()
    End Sub

    '===============================================================END========================================================================'


    '=====================================================SENTIMENT MANAGEMENT===================================================='

    ' Define a fixed column order
    Private ReadOnly fixedColumnOrder As String() = {"id", "name", "address", "contact_number", "date", "category", "subject", "message", "ref_num", "status"}

    ' Call this function whenever any sentiment checkbox changes
    Private Sub UpdateSentimentDataGridView()
        Dim columns As New List(Of String)

        If Me.form_admin_sentiments_mgmt_show_sentiment_id.Checked Then columns.Add("id")
        If Me.form_admin_sentiments_mgmt_show_name.Checked Then columns.Add("name")
        If Me.form_admin_sentiments_mgmt_show_address.Checked Then columns.Add("address")
        If Me.form_admin_sentiments_mgmt_show_contact_number.Checked Then columns.Add("contact_number")
        If Me.form_admin_sentiments_mgmt_show_date.Checked Then columns.Add("date")
        If Me.form_admin_sentiments_mgmt_show_category.Checked Then columns.Add("category")
        If Me.form_admin_sentiments_mgmt_show_subject.Checked Then columns.Add("subject")
        If Me.form_admin_sentiments_mgmt_show_message.Checked Then columns.Add("message")
        If Me.form_admin_sentiments_mgmt_show_reference_number.Checked Then columns.Add("ref_num")
        If Me.form_admin_sentiments_mgmt_show_status.Checked Then columns.Add("status")

        ' If user hid every column, clear grid and exit
        If columns.Count = 0 Then
            Me.form_admin_datagridview.DataSource = Nothing
            Exit Sub
        End If

        ' --- IMPORTANT: always include id in the selected columns for internal use ---
        Dim includeId As Boolean = True
        Dim selectedColumns As New List(Of String)
        ' Ensure "id" is present for programmatic access
        selectedColumns.Add("id")
        ' Add the rest of the user-chosen columns but avoid duplicate "id"
        Dim c As Integer
        For c = 0 To columns.Count - 1
            If columns(c).ToLower() <> "id" Then
                selectedColumns.Add(columns(c))
            End If
        Next

        Dim selectedColumnsSql As String = String.Join(", ", selectedColumns.ToArray())
        Dim query As String = "SELECT " & selectedColumnsSql & " FROM sentiment_tbl"

        ' Add filtering (category/status) same as before
        Dim categorySort As String = String.Empty
        Dim statusSort As String = String.Empty

        If form_admin_cb_sentiment_management_sortby_category IsNot Nothing AndAlso form_admin_cb_sentiment_management_sortby_category.SelectedItem IsNot Nothing Then
            categorySort = form_admin_cb_sentiment_management_sortby_category.SelectedItem.ToString()
        End If

        If form_admin_cb_sentiment_management_sortby_status IsNot Nothing AndAlso form_admin_cb_sentiment_management_sortby_status.SelectedItem IsNot Nothing Then
            statusSort = form_admin_cb_sentiment_management_sortby_status.SelectedItem.ToString()
        End If

        Dim whereClauses As New List(Of String)

        If categorySort <> "-ALL-" AndAlso Not String.IsNullOrEmpty(categorySort) Then
            whereClauses.Add("category = '" & categorySort & "'")
        End If

        If statusSort <> "-ALL-" AndAlso Not String.IsNullOrEmpty(statusSort) Then
            whereClauses.Add("status = '" & statusSort & "'")
        End If

        If whereClauses.Count > 0 Then
            query &= " WHERE " & String.Join(" AND ", whereClauses.ToArray())
        End If

        Dim orderByClauses As New List(Of String)

        If categorySort <> "-ALL-" AndAlso Not String.IsNullOrEmpty(categorySort) Then
            orderByClauses.Add("CASE WHEN category = '" & categorySort & "' THEN 0 ELSE 1 END")
            orderByClauses.Add("category")
        End If

        If statusSort <> "-ALL-" AndAlso Not String.IsNullOrEmpty(statusSort) Then
            orderByClauses.Add("CASE WHEN status = '" & statusSort & "' THEN 0 ELSE 1 END")
            orderByClauses.Add("status")
        End If

        If orderByClauses.Count > 0 Then
            query &= " ORDER BY " & String.Join(", ", orderByClauses.ToArray())
        End If

        Try
            connectMe()

            ' count for delete-all visibility (unchanged)
            Dim totalSentimentCount As Integer = 0
            Dim countQuery As String = "SELECT COUNT(*) FROM sentiment_tbl"
            Using countCmd As New Odbc.OdbcCommand(countQuery, con)
                totalSentimentCount = CInt(countCmd.ExecuteScalar())
            End Using
            form_admin_sentiments_mgmt_button_delete_all.Visible = (totalSentimentCount >= 2)

            Using da As New Odbc.OdbcDataAdapter(query, con)
                Dim dt As New DataTable()
                da.Fill(dt)
                Me.form_admin_datagridview.DataSource = dt
            End Using

            ' Reorder columns (your existing function)
            ReorderDataGridViewColumns()

            ' ---- KEY PART: set id column visibility according to the checkbox ----
            If Me.form_admin_datagridview.Columns.Contains("id") Then
                If Me.form_admin_sentiments_mgmt_show_sentiment_id.Checked Then
                    Me.form_admin_datagridview.Columns("id").Visible = True
                Else
                    Me.form_admin_datagridview.Columns("id").Visible = False
                End If
            End If

            ' Update headers (use sentiment_tbl)
            RenameHeaders(Not form_admin_checkbox_showfielddatabasename.Checked, "sentiment_tbl")

        Catch ex As Exception
            MessageBox.Show("Error loading sentiment data: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try
    End Sub


    Private Sub form_admin_cb_sentiment_management_sortby_category_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_admin_cb_sentiment_management_sortby_category.SelectedIndexChanged
        UpdateSentimentDataGridView()
        UpdateResetButtonVisibility()
    End Sub

    Private Sub form_admin_cb_sentiment_management_sortby_status_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_admin_cb_sentiment_management_sortby_status.SelectedIndexChanged
        UpdateSentimentDataGridView()
        UpdateResetButtonVisibility()
    End Sub

    Private Sub ReorderDataGridViewColumns()
        Dim visibleColumnCount As Integer = 0

        ' First, count the number of visible columns
        For Each column As DataGridViewColumn In Me.form_admin_datagridview.Columns
            If column.Visible Then
                visibleColumnCount += 1
            End If
        Next

        ' Iterate through the fixed column order
        For i As Integer = 0 To fixedColumnOrder.Length - 1
            Dim columnName As String = fixedColumnOrder(i)

            ' Find the column in the DataGridView
            If Me.form_admin_datagridview.Columns.Contains(columnName) Then
                Dim col As DataGridViewColumn = Me.form_admin_datagridview.Columns(columnName)

                ' Only set the DisplayIndex if the column is visible and the index is within bounds
                If col.Visible AndAlso i < visibleColumnCount Then
                    col.DisplayIndex = i
                End If
            End If
        Next
    End Sub

    ' Add these event handlers for all sentiment checkboxes
    Private Sub SentimentCheckbox_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) _
        Handles form_admin_sentiments_mgmt_show_sentiment_id.CheckedChanged, _
        form_admin_sentiments_mgmt_show_name.CheckedChanged, _
        form_admin_sentiments_mgmt_show_address.CheckedChanged, _
        form_admin_sentiments_mgmt_show_contact_number.CheckedChanged, _
        form_admin_sentiments_mgmt_show_date.CheckedChanged, _
        form_admin_sentiments_mgmt_show_category.CheckedChanged, _
        form_admin_sentiments_mgmt_show_subject.CheckedChanged, _
        form_admin_sentiments_mgmt_show_message.CheckedChanged, _
        form_admin_sentiments_mgmt_show_reference_number.CheckedChanged, _
        form_admin_sentiments_mgmt_show_status.CheckedChanged

        UpdateSentimentDataGridView()
        UpdateResetButtonVisibility()
    End Sub

    Private Sub form_admin_datagridview_CellDoubleClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs) Handles form_admin_datagridview.CellDoubleClick
        ' Ensure a valid row was double-clicked
        If e.RowIndex >= 0 AndAlso form_admin_combobox.SelectedValue.ToString() = "sentiment_tbl" Then
            ' Get the selected row
            Dim row As DataGridViewRow = Me.form_admin_datagridview.Rows(e.RowIndex)

            ' Check if the required columns exist before accessing them
            If Me.form_admin_datagridview.Columns.Contains("name") AndAlso _
               Me.form_admin_datagridview.Columns.Contains("address") AndAlso _
               Me.form_admin_datagridview.Columns.Contains("contact_number") AndAlso _
               Me.form_admin_datagridview.Columns.Contains("date") AndAlso _
               Me.form_admin_datagridview.Columns.Contains("subject") AndAlso _
               Me.form_admin_datagridview.Columns.Contains("message") AndAlso _
               Me.form_admin_datagridview.Columns.Contains("category") AndAlso _
               Me.form_admin_datagridview.Columns.Contains("id") Then ' Add check for 'id' column

                ' Retrieve the data from the row
                Dim name As String = ""
                Dim address As String = ""
                Dim contactNumber As String = ""
                Dim sentimentdate As String = ""
                Dim subject As String = ""
                Dim message As String = ""
                Dim category As String = ""
                Dim messageId As Integer = 0 ' Retrieve the message ID

                If row.Cells("name").Value IsNot Nothing Then
                    name = row.Cells("name").Value.ToString()
                End If

                If row.Cells("address").Value IsNot Nothing Then
                    address = row.Cells("address").Value.ToString()
                End If

                If row.Cells("contact_number").Value IsNot Nothing Then
                    contactNumber = row.Cells("contact_number").Value.ToString()
                End If

                If row.Cells("date").Value IsNot Nothing Then
                    sentimentdate = row.Cells("date").Value.ToString()
                End If

                If row.Cells("subject").Value IsNot Nothing Then
                    subject = row.Cells("subject").Value.ToString()
                End If

                If row.Cells("message").Value IsNot Nothing Then
                    message = row.Cells("message").Value.ToString()
                End If

                If row.Cells("category").Value IsNot Nothing Then
                    category = row.Cells("category").Value.ToString()
                End If

                If row.Cells("id").Value IsNot Nothing AndAlso Integer.TryParse(row.Cells("id").Value.ToString(), messageId) Then
                    messageId = Convert.ToInt32(row.Cells("id").Value)
                End If

                ' Create a MessageRowControl object
                Dim messageData As New MessageRowControl()
                messageData.SenderName = name
                messageData.subjectDate = Convert.ToDateTime(sentimentdate) ' Convert date string to DateTime
                messageData.subjectPreview = subject
                messageData.subjectCategory = category
                messageData.MessageId = messageId ' Set the message ID

                ' Create an instance of form_message_view, passing the form_admin instance
                If messageView Is Nothing OrElse messageView.IsDisposed Then
                    messageView = New form_message_view(Me)
                    messageView.Owner = Me
                End If

                ' Pass the MessageRowControl object to the form_message_view BEFORE showing it
                messageView.MessageData = messageData

                ' Update the content of the existing form_message_view instance
                UpdateMessageViewContent(messageView, messageData)

                ' Show the form_message_view if it's not visible
                If Not messageView.Visible Then
                    messageView.Show(Me) ' Show as a child of form_admin
                End If

            Else
                MessageBox.Show("Required columns are missing in the sentiment table.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End If
    End Sub

    Private Sub form_admin_sentiments_mgmt_button_view_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) _
       Handles form_admin_sentiments_mgmt_button_view.Click

        ' 1. Check if any row is selected
        If form_admin_datagridview.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a sentiment to view.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim selectedRow As DataGridViewRow = form_admin_datagridview.SelectedRows(0)
        Dim sentimentId As Integer = 0
        Dim nameValue As String = ""
        Dim subjectValue As String = ""
        Dim dateValue As String = ""

        ' Try getting ID directly from DataGridView if present
        If form_admin_datagridview.Columns.Contains("id") Then
            If selectedRow.Cells("id").Value IsNot Nothing AndAlso Integer.TryParse(selectedRow.Cells("id").Value.ToString(), sentimentId) Then
                ' ID found, proceed normally
            End If
        End If

        ' If ID is still 0, try fetching it from DB using name+subject+date
        If sentimentId = 0 Then
            If form_admin_datagridview.Columns.Contains("name") Then
                nameValue = selectedRow.Cells("name").Value.ToString().Trim()
            End If
            If form_admin_datagridview.Columns.Contains("subject") Then
                subjectValue = selectedRow.Cells("subject").Value.ToString().Trim()
            End If
            If form_admin_datagridview.Columns.Contains("date") Then
                dateValue = selectedRow.Cells("date").Value.ToString().Trim()
            End If

            Try
                connectMe()
                Dim idQuery As String = _
                    "SELECT id FROM sentiment_tbl WHERE name = ? AND subject = ? AND date = ? LIMIT 1"
                Using cmd As New Odbc.OdbcCommand(idQuery, con)
                    cmd.Parameters.AddWithValue("?", nameValue)
                    cmd.Parameters.AddWithValue("?", subjectValue)
                    cmd.Parameters.AddWithValue("?", dateValue)

                    Dim result As Object = cmd.ExecuteScalar()
                    If result IsNot Nothing Then
                        sentimentId = Convert.ToInt32(result)
                    Else
                        MessageBox.Show("Could not find sentiment ID from database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Exit Sub
                    End If
                End Using
            Catch ex As Exception
                MessageBox.Show("Error fetching sentiment ID: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            Finally
                If con.State = ConnectionState.Open Then con.Close()
            End Try
        End If

        ' 2. Load sentiment details by ID
        Try
            connectMe()

            Dim query As String = _
                "SELECT name, address, contact_number, date, subject, message, category, status " & _
                "FROM sentiment_tbl WHERE id = ? LIMIT 1"

            Using cmd As New Odbc.OdbcCommand(query, con)
                cmd.Parameters.AddWithValue("?", sentimentId)

                Using reader As Odbc.OdbcDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        ' --- Build MessageRowControl data ---
                        Dim messageData As New MessageRowControl()
                        If Not IsDBNull(reader("name")) Then messageData.SenderName = reader("name").ToString()
                        If Not IsDBNull(reader("date")) Then
                            messageData.subjectDate = Convert.ToDateTime(reader("date"))
                        Else
                            messageData.subjectDate = DateTime.Now
                        End If
                        If Not IsDBNull(reader("subject")) Then messageData.subjectPreview = reader("subject").ToString()
                        If Not IsDBNull(reader("category")) Then messageData.subjectCategory = reader("category").ToString()
                        messageData.MessageId = sentimentId

                        ' --- Prepare message view form ---
                        If messageView Is Nothing OrElse messageView.IsDisposed Then
                            messageView = New form_message_view(Me)
                            messageView.Owner = Me
                        End If

                        messageView.MessageData = messageData

                        ' --- Fill message view fields ---
                        If Not IsDBNull(reader("name")) Then messageView.form_message_view_label_name_load.Text = reader("name").ToString()
                        If Not IsDBNull(reader("date")) Then messageView.form_message_view_label_date_load.Text = Convert.ToDateTime(reader("date")).ToString("dd MMM yyyy @ hh:mm tt")
                        If Not IsDBNull(reader("subject")) Then messageView.form_message_view_label_subject_load.Text = reader("subject").ToString()
                        If Not IsDBNull(reader("category")) Then messageView.form_message_label_category_load.Text = reader("category").ToString()
                        If Not IsDBNull(reader("message")) Then messageView.form_message_view_textbox_load_message.Text = reader("message").ToString()
                        If Not IsDBNull(reader("address")) Then messageView.form_message_view_label_address_load.Text = reader("address").ToString()
                        If Not IsDBNull(reader("contact_number")) Then messageView.form_message_view_label_contact_no_load.Text = reader("contact_number").ToString()

                        ' --- Handle radio buttons (status) ---
                        messageView.form_message_view_rb_acknowledged_load.Checked = False
                        messageView.form_message_view_rb_approved_load.Checked = False
                        messageView.form_message_view_rb_processing_load.Checked = False
                        messageView.form_message_view_rb_resolved_load.Checked = False
                        messageView.form_message_view_rb_redirected_load.Checked = False
                        messageView.form_message_view_rb_denied_load.Checked = False

                        If Not IsDBNull(reader("status")) Then
                            Dim st As String = reader("status").ToString().ToUpper()
                            Select Case st
                                Case "ACKNOWLEDGED"
                                    messageView.form_message_view_rb_acknowledged_load.Checked = True
                                Case "APPROVED"
                                    messageView.form_message_view_rb_approved_load.Checked = True
                                Case "PROCESSING"
                                    messageView.form_message_view_rb_processing_load.Checked = True
                                Case "RESOLVED"
                                    messageView.form_message_view_rb_resolved_load.Checked = True
                                Case "REDIRECTED"
                                    messageView.form_message_view_rb_redirected_load.Checked = True
                                Case "DENIED"
                                    messageView.form_message_view_rb_denied_load.Checked = True
                            End Select
                        End If

                        ' --- UI finalization ---
                        messageView.form_message_view_textbox_load_message.SelectionLength = 0
                        messageView.ActiveControl = messageView.form_message_view_label_name_load
                        messageView.AdjustLabelFontSize()

                        ' --- Show or bring to front ---
                        If Not messageView.Visible Then
                            messageView.Show(Me)
                        Else
                            messageView.BringToFront()
                        End If
                    Else
                        MessageBox.Show("Sentiment not found for ID " & sentimentId.ToString(), "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading sentiment: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub


    ' Helper Sub to update the content of form_message_view
    Private Sub UpdateMessageViewContent(ByRef messageView As form_message_view, ByVal messageData As MessageRowControl)
        messageView.form_message_view_label_name_load.Text = messageData.SenderName
        messageView.form_message_view_label_date_load.Text = messageData.subjectDate.ToString("dd MMM yyyy @ HH:mm")
        messageView.form_message_view_label_subject_load.Text = messageData.subjectPreview
        messageView.form_message_label_category_load.Text = messageData.subjectCategory

        Try
            ' Get the full message details and the status from the database.
            Dim messageDetails As MessageDetails = messageView.GetFullMessageDetails(messageData.MessageId)

            messageView.form_message_view_textbox_load_message.Text = messageDetails.FullMessage
            messageView.form_message_view_label_address_load.Text = messageDetails.Address
            messageView.form_message_view_label_contact_no_load.Text = messageDetails.ContactNumber

            ' Set the correct radio button based on the status from the database.
            Select Case messageDetails.MessageStatus.ToUpper()
                Case "ACKNOWLEDGED"
                    messageView.form_message_view_rb_acknowledged_load.Checked = True
                Case "APPROVED"
                    messageView.form_message_view_rb_approved_load.Checked = True
                Case "PROCESSING"
                    messageView.form_message_view_rb_processing_load.Checked = True
                Case "RESOLVED"
                    messageView.form_message_view_rb_resolved_load.Checked = True
                Case "REDIRECTED"
                    messageView.form_message_view_rb_redirected_load.Checked = True
                Case "DENIED"
                    messageView.form_message_view_rb_denied_load.Checked = True
                Case Else
                    ' If the status doesn't match, maybe uncheck all? Or set a default.
            End Select

            messageView.form_message_view_textbox_load_message.SelectionLength = 0
            messageView.ActiveControl = messageView.form_message_view_label_name_load

        Catch ex As Exception
            MessageBox.Show("Failed to load message details: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            messageView.form_message_view_textbox_load_message.Text = "Could not load full message content."
        End Try

        messageView.AdjustLabelFontSize()
    End Sub

    Private Function VerifyCurrentUserPassword(ByVal password As String) As Boolean
        Dim isPasswordCorrect As Boolean = False
        Try
            connectMe()
            Dim query As String = "SELECT 1 FROM accounts_tbl WHERE uid = ? AND password = SHA2(?, 256)"
            Using cmd As New Odbc.OdbcCommand(query, con)
                cmd.Parameters.AddWithValue("?", Me._uid)
                cmd.Parameters.AddWithValue("?", password)
                Using reader As Odbc.OdbcDataReader = cmd.ExecuteReader()
                    If reader.HasRows Then
                        isPasswordCorrect = True
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred during password verification: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try
        Return isPasswordCorrect
    End Function

    Private Sub form_admin_sentiments_mgmt_button_delete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_admin_sentiments_mgmt_button_delete.Click
        ' 1. Check if a row is selected
        If form_admin_datagridview.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a sentiment to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        ' 2. Get the ID of the selected sentiment
        Dim selectedRow As DataGridViewRow = form_admin_datagridview.SelectedRows(0)
        Dim sentimentIdToDelete As Integer
        If Not Integer.TryParse(selectedRow.Cells("id").Value.ToString(), sentimentIdToDelete) Then
            MessageBox.Show("Could not determine the sentiment ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' 3. Show a confirmation dialog with a password prompt
        Dim enteredPassword As String = InputBox("Do you really want to delete this sentiment? This can't be undone." & vbCrLf & vbCrLf & "Type your password to confirm:", "Confirm Deletion")

        ' 4. Check if the user entered a password
        If String.IsNullOrEmpty(enteredPassword) Then
            Return ' User cancelled or entered nothing
        End If

        ' 5. Verify the password
        If Not VerifyCurrentUserPassword(enteredPassword) Then
            MessageBox.Show("Incorrect password. Deletion cancelled.", "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' 6. If password is correct, proceed with deletion
        Try
            connectMe()
            Dim deleteQuery As String = "DELETE FROM sentiment_tbl WHERE id = ?"
            Using cmd As New Odbc.OdbcCommand(deleteQuery, con)
                cmd.Parameters.AddWithValue("?", sentimentIdToDelete)
                cmd.ExecuteNonQuery()
            End Using
            MessageBox.Show("Sentiment and its related logs have been successfully deleted.", "Deletion Successful", MessageBoxButtons.OK, MessageBoxIcon.Information)
            UpdateSentimentDataGridView() ' Refresh the grid
        Catch ex As Exception
            MessageBox.Show("An error occurred during deletion: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try
    End Sub

    Private Sub form_admin_sentiments_mgmt_button_delete_all_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_admin_sentiments_mgmt_button_delete_all.Click
        ' 1. Show initial confirmation
        Dim confirmResult As DialogResult = MessageBox.Show("Are you sure you want to delete ALL sentiments? This action is irreversible and cannot be undone.", "Confirm Mass Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        If confirmResult = DialogResult.No Then
            Return ' User cancelled
        End If

        ' 2. Prompt for the first password
        Dim pass1 As String = InputBox("This is a critical action. Please type your password to proceed:", "Enter Password")
        If String.IsNullOrEmpty(pass1) Then
            Return ' User cancelled
        End If

        ' 3. Prompt for the second password
        Dim pass2 As String = InputBox("Please re-type your password to confirm:", "Confirm Password")
        If String.IsNullOrEmpty(pass2) Then
            Return ' User cancelled
        End If

        ' 4. Check if passwords match
        If pass1 <> pass2 Then
            MessageBox.Show("Passwords do not match. Deletion cancelled.", "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' 5. Verify the password against the database
        If Not VerifyCurrentUserPassword(pass1) Then
            MessageBox.Show("Incorrect password. Deletion cancelled.", "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' 6. If everything is correct, proceed with deletion
        Try
            connectMe()
            ' Using DELETE FROM will trigger ON DELETE CASCADE for foreign keys.
            Dim deleteQuery As String = "DELETE FROM sentiment_tbl"
            Using cmd As New Odbc.OdbcCommand(deleteQuery, con)
                cmd.ExecuteNonQuery()
            End Using
            MessageBox.Show("All sentiments and their related logs have been successfully deleted.", "Deletion Successful", MessageBoxButtons.OK, MessageBoxIcon.Information)
            UpdateSentimentDataGridView() ' Refresh the grid
        Catch ex As Exception
            MessageBox.Show("An error occurred during deletion: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try
    End Sub

    '========================================================END========================================================'

    '=================================================LOAD DATAGRIDVIEW CALLER====================================================

    'PWEDENG GAMITIN TO PARA MA CALL LAHAT EXAMPLE: LoadDataGrid("streets_tbl")
    Private Sub LoadDataGrid(ByVal tableName As String)
        Try
            If con.State = ConnectionState.Closed Then
                connectMe()
            End If

            Dim query As String = "SELECT * FROM `" & tableName & "`"

            Using da As New OdbcDataAdapter(query, con)
                Dim dt As New DataTable()
                da.Fill(dt)
                form_admin_datagridview.DataSource = dt
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading data from table: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try
        
        ' Call the header renaming function after the data is loaded
        RenameHeaders(Not form_admin_checkbox_showfielddatabasename.Checked, tableName)
    End Sub
    
    '========================================================END========================================================'

    '========================================================Sentiment Logs ========================================================'

    Private Sub form_admin_cb_sentiments_logs_account_type_SelectedIndexChanged( _
        ByVal sender As Object, ByVal e As EventArgs) _
        Handles form_admin_cb_sentiments_logs_account_type.SelectedIndexChanged

        ' Only trigger if main combobox is set to sentiment_logs_tbl
        If form_admin_combobox.SelectedValue Is Nothing OrElse _
        form_admin_combobox.SelectedValue.ToString() <> "sentiment_logs_tbl" Then
            Exit Sub
        End If

        Dim selectedType As String = form_admin_cb_sentiments_logs_account_type.SelectedItem.ToString()

        Try
            connectMe()

            Dim query As String
            If selectedType = "-ALL-" Then
                query = "SELECT uid, CONCAT_WS(' ', first_name, middle_name, last_name) AS FullName, account_type " & _
                        "FROM accounts_tbl ORDER BY FullName ASC"
            Else
                query = "SELECT uid, CONCAT_WS(' ', first_name, middle_name, last_name) AS FullName, account_type " & _
                        "FROM accounts_tbl WHERE account_type = ? ORDER BY FullName ASC"
            End If

            Using da As New Odbc.OdbcDataAdapter(query, con)
                If selectedType <> "-ALL-" Then
                    da.SelectCommand.Parameters.AddWithValue("?", selectedType)
                End If

                Dim dt As New DataTable()
                da.Fill(dt)
                form_admin_datagridview_sentiments_logs_users.DataSource = dt

                ' Rename headers
                If form_admin_datagridview_sentiments_logs_users.Columns.Contains("FullName") Then
                    form_admin_datagridview_sentiments_logs_users.Columns("FullName").HeaderText = "Name"
                End If

                If selectedType = "-ALL-" Then
                    If form_admin_datagridview_sentiments_logs_users.Columns.Contains("account_type") Then
                        form_admin_datagridview_sentiments_logs_users.Columns("account_type").HeaderText = "Account Type"
                        form_admin_datagridview_sentiments_logs_users.Columns("account_type").Visible = True
                    End If
                Else
                    If form_admin_datagridview_sentiments_logs_users.Columns.Contains("account_type") Then
                        form_admin_datagridview_sentiments_logs_users.Columns("account_type").Visible = False
                    End If
                End If

                ' Auto resize
                form_admin_datagridview_sentiments_logs_users.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

                '  Always clear selection after data load
                form_admin_datagridview_sentiments_logs_users.ClearSelection()
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading account users: " & ex.Message, "Database Error", _
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try
    End Sub

    Private Sub form_admin_datagridview_sentiments_logs_users_CellClick( _
        ByVal sender As Object, ByVal e As DataGridViewCellEventArgs) _
        Handles form_admin_datagridview_sentiments_logs_users.CellClick

        ' ✅ Ignore header clicks
        If e.RowIndex < 0 Then Exit Sub

        ' ✅ Get selected name (text from DataGridView only)
        Dim selectedName As String = ""
        If form_admin_datagridview_sentiments_logs_users.Columns.Contains("FullName") Then
            selectedName = form_admin_datagridview_sentiments_logs_users.Rows(e.RowIndex).Cells("FullName").Value.ToString().Trim()
        ElseIf form_admin_datagridview_sentiments_logs_users.Columns.Contains("Name") Then
            selectedName = form_admin_datagridview_sentiments_logs_users.Rows(e.RowIndex).Cells("Name").Value.ToString().Trim()
        End If

        If selectedName = "" Then Exit Sub

        ' ✅ Step 1: Get the UID directly from accounts_tbl
        Dim selectedUid As Integer = -1
        Try
            connectMe()
            Dim uidQuery As String = _
                "SELECT uid FROM accounts_tbl " & _
                "WHERE CONCAT_WS(' ', first_name, middle_name, last_name) = ? " & _
                "LIMIT 1"

            Using cmd As New Odbc.OdbcCommand(uidQuery, con)
                cmd.Parameters.AddWithValue("?", selectedName)
                Dim result As Object = cmd.ExecuteScalar()
                If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                    selectedUid = Convert.ToInt32(result)
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error retrieving UID: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then con.Close()
        End Try

        If selectedUid = -1 Then
            MessageBox.Show("Unable to find UID for user '" & selectedName & "'.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        ' ✅ Step 2: Get sentiment logs using that UID
        Try
            connectMe()

            Dim logsQuery As String = _
                "SELECT l.id AS log_id, " & _
                "CONCAT_WS(' ', a.first_name, a.middle_name, a.last_name) AS Name, " & _
                "s.subject, s.message, s.category, s.status, " & _
                "l.user_id, l.account_type, l.old_status, l.new_status, l.change_date " & _
                "FROM sentiment_logs_tbl l " & _
                "LEFT JOIN sentiment_tbl s ON l.sentiment_id = s.id " & _
                "LEFT JOIN accounts_tbl a ON l.user_id = a.uid " & _
                "WHERE l.user_id = ? " & _
                "ORDER BY l.id ASC"

            Using da As New Odbc.OdbcDataAdapter(logsQuery, con)
                da.SelectCommand.Parameters.AddWithValue("?", selectedUid)
                Dim dt As New DataTable()
                da.Fill(dt)
                form_admin_datagridview.DataSource = dt
            End Using

            RenameHeaders(Not form_admin_checkbox_showfielddatabasename.Checked, "sentiment_logs_tbl")
            form_admin_datagridview.ClearSelection()

        Catch ex As Exception
            MessageBox.Show("Error loading logs for UID " & selectedUid.ToString() & ": " & ex.Message, _
                        "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    Private Sub LoadSentimentsLogsUsers(ByVal selectedType As String)
        Try
            connectMe()

            Dim query As String

            If selectedType = "-ALL-" Then
                ' 🔥 Show all users with their account type
                query = "SELECT CONCAT_WS(' ', first_name, middle_name, last_name) AS FullName, " & _
                        "account_type FROM accounts_tbl ORDER BY FullName ASC"
            Else
                ' Show only users of the selected account type
                query = "SELECT CONCAT_WS(' ', first_name, middle_name, last_name) AS FullName " & _
                        "FROM accounts_tbl WHERE account_type = ? ORDER BY FullName ASC"
            End If

            Using da As New Odbc.OdbcDataAdapter(query, con)
                If selectedType <> "-ALL-" Then
                    da.SelectCommand.Parameters.AddWithValue("?", selectedType)
                End If

                Dim dt As New DataTable()
                da.Fill(dt)
                form_admin_datagridview_sentiments_logs_users.DataSource = dt

                ' Rename FullName -> Name
                If form_admin_datagridview_sentiments_logs_users.Columns.Contains("FullName") Then
                    form_admin_datagridview_sentiments_logs_users.Columns("FullName").HeaderText = "Name"
                End If

                ' If showing all, display account_type as Account Type
                If selectedType = "-ALL-" Then
                    If form_admin_datagridview_sentiments_logs_users.Columns.Contains("account_type") Then
                        form_admin_datagridview_sentiments_logs_users.Columns("account_type").HeaderText = "Account Type"
                        form_admin_datagridview_sentiments_logs_users.Columns("account_type").Visible = True
                    End If
                Else
                    ' Otherwise hide it
                    If form_admin_datagridview_sentiments_logs_users.Columns.Contains("account_type") Then
                        form_admin_datagridview_sentiments_logs_users.Columns("account_type").Visible = False
                    End If
                End If

                ' Auto resize
                form_admin_datagridview_sentiments_logs_users.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading users: " & ex.Message, "Database Error", _
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try
    End Sub

    Private Sub LoadSentimentLogs()
        Try
            connectMe()

            Dim query As String = _
                "SELECT l.id AS log_id, " & _
                "l.sentiment_id, " & _
                "CONCAT_WS(' ', a.first_name, a.middle_name, a.last_name) AS Name, " & _
                "s.subject, s.message, s.category, s.status, " & _
                "l.user_id, l.account_type, l.old_status, l.new_status, l.change_date " & _
                "FROM sentiment_logs_tbl l " & _
                "LEFT JOIN sentiment_tbl s ON l.sentiment_id = s.id " & _
                "LEFT JOIN accounts_tbl a ON l.user_id = a.uid " & _
                "ORDER BY l.id ASC"

            Using da As New Odbc.OdbcDataAdapter(query, con)
                Dim dt As New DataTable()
                da.Fill(dt)
                form_admin_datagridview.DataSource = dt

                ' Rename headers for readability
                If form_admin_datagridview.Columns.Contains("log_id") Then
                    form_admin_datagridview.Columns("log_id").HeaderText = "Log ID"
                End If
                If form_admin_datagridview.Columns.Contains("Name") Then
                    form_admin_datagridview.Columns("Name").HeaderText = "User"
                End If
                If form_admin_datagridview.Columns.Contains("subject") Then
                    form_admin_datagridview.Columns("subject").HeaderText = "Subject"
                End If
                If form_admin_datagridview.Columns.Contains("message") Then
                    form_admin_datagridview.Columns("message").HeaderText = "Message"
                End If
                If form_admin_datagridview.Columns.Contains("category") Then
                    form_admin_datagridview.Columns("category").HeaderText = "Category"
                End If
                If form_admin_datagridview.Columns.Contains("status") Then
                    form_admin_datagridview.Columns("status").HeaderText = "Status"
                End If
                If form_admin_datagridview.Columns.Contains("old_status") Then
                    form_admin_datagridview.Columns("old_status").HeaderText = "Old Status"
                End If
                If form_admin_datagridview.Columns.Contains("new_status") Then
                    form_admin_datagridview.Columns("new_status").HeaderText = "New Status"
                End If
                If form_admin_datagridview.Columns.Contains("change_date") Then
                    form_admin_datagridview.Columns("change_date").HeaderText = "Change Date/Time"
                End If

                ' Hide columns not needed in the UI
                If form_admin_datagridview.Columns.Contains("sentiment_id") Then
                    form_admin_datagridview.Columns("sentiment_id").Visible = False
                End If
                If form_admin_datagridview.Columns.Contains("user_id") Then
                    form_admin_datagridview.Columns("user_id").Visible = False
                End If
                If form_admin_datagridview.Columns.Contains("account_type") Then
                    form_admin_datagridview.Columns("account_type").Visible = False
                End If

                ' Resize columns
                form_admin_datagridview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

                ' Clear auto-selected first row
                form_admin_datagridview.ClearSelection()
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading sentiment logs: " & ex.Message, "Database Error", _
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try
    End Sub

     Private Sub form_admin_datagridview_RowsAdded( _
        ByVal sender As Object, ByVal e As DataGridViewRowsAddedEventArgs) _
        Handles form_admin_datagridview.RowsAdded

        form_admin_button_sentiments_logs_delete_all_logs.Visible = (form_admin_datagridview.Rows.Count >= 2)
    End Sub

    Private Sub form_admin_datagridview_RowsRemoved( _
        ByVal sender As Object, ByVal e As DataGridViewRowsRemovedEventArgs) _
        Handles form_admin_datagridview.RowsRemoved

        form_admin_button_sentiments_logs_delete_all_logs.Visible = (form_admin_datagridview.Rows.Count >= 2)
    End Sub

    Private Sub form_admin_button_sentiments_logs_delete_log_Click( _
        ByVal sender As Object, ByVal e As EventArgs) _
        Handles form_admin_button_sentiments_logs_delete_log.Click

        ' Ensure a row is selected
        If form_admin_datagridview.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a log to delete.", "No Selection", _
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Get selected row
        Dim selectedRow As DataGridViewRow = form_admin_datagridview.SelectedRows(0)

        ' Get IDs from hidden columns
        Dim logId As Integer = CInt(selectedRow.Cells("log_id").Value)
        Dim sentimentId As Integer = CInt(selectedRow.Cells("sentiment_id").Value)

        ' Show confirmation
        Dim confirmMessage As String = "⚠ Are you sure you want to delete Log ID " & logId & "?" & vbCrLf & _
                                    "This action cannot be undone."
        Dim confirmResult As DialogResult = MessageBox.Show(confirmMessage, "Confirm Deletion", _
                                                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        If confirmResult <> DialogResult.Yes Then
            Exit Sub
        End If

        ' Ask for password
        Dim passwordInput As String = InputBox("Please enter your password to confirm deletion:" & vbCrLf & _
                                            "⚠ This action cannot be undone.", "Password Confirmation")

        If String.IsNullOrEmpty(passwordInput) Then
            MessageBox.Show("Deletion cancelled. Password was not provided.", "Cancelled", _
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Try
            connectMe()

            ' Validate admin password
            Dim checkQuery As String = "SELECT COUNT(*) FROM accounts_tbl WHERE uid = ? AND password = SHA2(?, 256)"
            Dim validUser As Boolean = False

            Using cmd As New Odbc.OdbcCommand(checkQuery, con)
                cmd.Parameters.AddWithValue("?", Me._uid)   ' logged-in user ID
                cmd.Parameters.AddWithValue("?", passwordInput)
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                validUser = (count > 0)
            End Using

            If Not validUser Then
                MessageBox.Show("Invalid password. Deletion aborted.", "Authentication Failed", _
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            ' Delete the log
            Dim deleteQuery As String = "DELETE FROM sentiment_logs_tbl WHERE id = ?"
            Using cmd As New Odbc.OdbcCommand(deleteQuery, con)
                cmd.Parameters.AddWithValue("?", logId)
                cmd.ExecuteNonQuery()
            End Using

            ' Reset sentiment status
            Dim updateQuery As String = "UPDATE sentiment_tbl SET status = 'SUBMITTED' WHERE id = ?"
            Using cmd As New Odbc.OdbcCommand(updateQuery, con)
                cmd.Parameters.AddWithValue("?", sentimentId)
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Log deleted successfully and sentiment reset to SUBMITTED.", "Success", _
                            MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Refresh DataGridView
            LoadSentimentLogs()
            form_admin_datagridview.ClearSelection()

        Catch ex As Exception
            MessageBox.Show("Error deleting log: " & ex.Message, "Database Error", _
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try
    End Sub

    '========================================================END========================================================'

    '================================================== Subdivision Management ==========================================
    Private Sub form_admin_mygb_subdivision_mgmt_button_add_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_admin_mygb_subdivision_mgmt_button_add.Click
        ' --- Validation ---
        If form_admin_mygb_subdivision_mgmt_tb_subname.Text.Trim() = "" Then
            MessageBox.Show("Please enter a subdivision name.", "Invalid Subdivision Name", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            form_admin_mygb_subdivision_mgmt_tb_subname.Focus()
            Return
        End If

        Dim myCommand As OdbcCommand = Nothing
        Dim sqlQuery As String = "INSERT INTO `subdivision_tbl` (`subdivision_id`, `subdivision_name`, `guide_text`) VALUES (?, ?, ?)"

        Try
            connectMe()

            myCommand = New OdbcCommand(sqlQuery, con)
            myCommand.Parameters.AddWithValue("?", form_admin_mygb_subdivision_mgmt_tb_subid.Text)
            myCommand.Parameters.AddWithValue("?", form_admin_mygb_subdivision_mgmt_tb_subname.Text)
            myCommand.Parameters.AddWithValue("?", form_admin_mygb_subdivision_mgmt_tb_sub_guide_text.Text)

            Dim rowsAffected As Integer = myCommand.ExecuteNonQuery()

            If rowsAffected > 0 Then
                MessageBox.Show("New subdivision added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadDataGrid("subdivision_tbl")
                ClearSubdivisionMGMTFields()
                GetNextSubdivisionID()
            Else
                MessageBox.Show("Subdivision was not added. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception
            MessageBox.Show("An error occurred while adding the subdivision: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If Not con Is Nothing Then con.Close()
        End Try
    End Sub

    Private Sub form_admin_mygb_subdivision_mgmt_button_edit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_admin_mygb_subdivision_mgmt_button_edit.Click
        form_admin_mygb_subdivision_mgmt_tb_subname.Enabled = True
        form_admin_mygb_subdivision_mgmt_tb_sub_guide_text.Enabled = True
        form_admin_mygb_subdivision_mgmt_button_add.Enabled = False
        form_admin_mygb_subdivision_mgmt_button_edit.Enabled = False
        form_admin_mygb_subdivision_mgmt_button_update.Enabled = True
        form_admin_mygb_subdivision_mgmt_delete_subdivision.Enabled = False
        form_admin_mygb_subdivision_mgmt_tb_subname.Focus()
    End Sub

    Private Sub form_admin_mygb_subdivision_mgmt_button_update_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_admin_mygb_subdivision_mgmt_button_update.Click
        If form_admin_mygb_subdivision_mgmt_tb_subname.Text.Trim() = "" Then
            MessageBox.Show("Please enter a subdivision name.", "Invalid Subdivision Name", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            form_admin_mygb_subdivision_mgmt_tb_subname.Focus()
            Return
        End If

        Dim confirmResult As DialogResult = MessageBox.Show("Are you sure you want to update this subdivision?", "Confirm Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If confirmResult = DialogResult.No Then Return

        Dim myCommand As OdbcCommand = Nothing
        Dim sqlQuery As String = "UPDATE `subdivision_tbl` SET `subdivision_name` = ?, `guide_text` = ? WHERE `subdivision_id` = ?"

        Try
            connectMe()

            myCommand = New OdbcCommand(sqlQuery, con)
            myCommand.Parameters.AddWithValue("?", form_admin_mygb_subdivision_mgmt_tb_subname.Text)
            myCommand.Parameters.AddWithValue("?", form_admin_mygb_subdivision_mgmt_tb_sub_guide_text.Text)
            myCommand.Parameters.AddWithValue("?", form_admin_mygb_subdivision_mgmt_tb_subid.Text)

            Dim rowsAffected As Integer = myCommand.ExecuteNonQuery()
            If rowsAffected > 0 Then
                MessageBox.Show("Subdivision updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadDataGrid("subdivision_tbl")
                ClearSubdivisionMGMTFields()
                GetNextSubdivisionID()
            Else
                MessageBox.Show("Subdivision was not updated. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception
            MessageBox.Show("An error occurred while updating the subdivision: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If Not con Is Nothing Then con.Close()
        End Try
    End Sub

    Private Sub form_admin_mygb_subdivision_mgmt_button_clear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_admin_mygb_subdivision_mgmt_button_clear.Click
        ClearSubdivisionMGMTFields()
        GetNextSubdivisionID()
    End Sub

    Private Sub form_admin_mygb_subdivision_mgmt_delete_subdivision_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_admin_mygb_subdivision_mgmt_delete_subdivision.Click
        Dim subToDelete As String = form_admin_mygb_subdivision_mgmt_tb_subid.Text

        If String.IsNullOrEmpty(subToDelete) Then
            MessageBox.Show("Please select a subdivision to delete.", "No Subdivision Selected", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim confirmResult As DialogResult = MessageBox.Show("Are you sure you want to permanently delete this subdivision? This action cannot be undone.", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If confirmResult = DialogResult.No Then Return

        Dim myCommand As OdbcCommand = Nothing
        Dim sqlQuery As String = "DELETE FROM `subdivision_tbl` WHERE `subdivision_id` = ?"

        Try
            connectMe()
            myCommand = New OdbcCommand(sqlQuery, con)
            myCommand.Parameters.AddWithValue("?", subToDelete)

            Dim rowsAffected As Integer = myCommand.ExecuteNonQuery()
            If rowsAffected > 0 Then
                MessageBox.Show("Subdivision deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadDataGrid("subdivision_tbl")
                ClearSubdivisionMGMTFields()
            Else
                MessageBox.Show("No subdivision was deleted. It may not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("An error occurred while deleting the subdivision: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If Not con Is Nothing Then con.Close()
        End Try
    End Sub

    '================ Helper Subs =================
    Private Sub ClearSubdivisionMGMTFields()
        form_admin_mygb_subdivision_mgmt_tb_subid.Text = ""
        form_admin_mygb_subdivision_mgmt_tb_subname.Text = ""
        form_admin_mygb_subdivision_mgmt_tb_sub_guide_text.Text = ""
        form_admin_mygb_subdivision_mgmt_tb_subname.Enabled = True
        form_admin_mygb_subdivision_mgmt_tb_sub_guide_text.Enabled = True
        form_admin_mygb_subdivision_mgmt_button_add.Enabled = True
        form_admin_mygb_subdivision_mgmt_button_edit.Enabled = False
        form_admin_mygb_subdivision_mgmt_button_update.Enabled = False
        form_admin_mygb_subdivision_mgmt_delete_subdivision.Enabled = False
        form_admin_datagridview.ClearSelection()
        form_admin_mygb_subdivision_mgmt_tb_subname.Focus()
    End Sub

    Private Sub GetNextSubdivisionID()
        Dim nextID As Integer = 1
        Try
            If con.State = ConnectionState.Closed Then connectMe()
            Dim query As String = "SELECT MAX(subdivision_id) FROM subdivision_tbl"
            Using cmd As New OdbcCommand(query, con)
                Dim result As Object = cmd.ExecuteScalar()
                If result IsNot Nothing AndAlso result IsNot DBNull.Value Then
                    nextID = Convert.ToInt32(result) + 1
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error getting next Subdivision ID: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then con.Close()
        End Try
        form_admin_mygb_subdivision_mgmt_tb_subid.Text = nextID.ToString()
    End Sub
    '========================================================END ========================================================
    '=================================================FORM BUTTONS======================================================='
    'Logout Or When Closing Form
    Private Sub form_admin_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles MyBase.FormClosing
        Dim result As DialogResult = MessageBox.Show("Do you want to log out?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.No Then
            e.Cancel = True
        Else
            If Me._logId > 0 Then
                Try
                    connectMe()
                    Dim sqlQuery As String = "UPDATE accounts_logs_tbl SET log_out_time = ? WHERE id = ?"
                    Using myCommand As New OdbcCommand(sqlQuery, con)
                        myCommand.Parameters.AddWithValue("?", Now.ToString("yyyy-MM-dd HH:mm:ss"))
                        myCommand.Parameters.AddWithValue("?", Me._logId)
                        myCommand.ExecuteNonQuery()
                    End Using
                Catch ex As Exception
                    MessageBox.Show("An error occurred during logout: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Finally
                    If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                        con.Close()
                    End If
                End Try
            End If

            If _loginForm IsNot Nothing Then
                _loginForm.Show()
            End If
        End If
    End Sub

    Private Sub form_admin_linklabel_logout_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles form_admin_linklabel_logout.LinkClicked
        Me.Close()
    End Sub

    Private Sub form_admin_sentiments_mgmt_button_reset_checkbox_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_admin_sentiments_mgmt_button_reset_checkbox.Click

        ' Check all checkboxes
        ResetCheckboxes()

        ' Reset ComboBoxes to "-ALL-"
        form_admin_cb_sentiment_management_sortby_category.SelectedItem = "-ALL-"
        form_admin_cb_sentiment_management_sortby_status.SelectedItem = "-ALL-"

        ' Unselect any selected rows in the DataGridView
        form_admin_datagridview.ClearSelection()

        ' Update the DataGridView
        UpdateSentimentDataGridView()

        ' Hide the reset button
        form_admin_sentiments_mgmt_button_reset_checkbox.Visible = False
    End Sub

    Private Sub ResetCheckboxes()
    form_admin_sentiments_mgmt_show_sentiment_id.Checked = True
    form_admin_sentiments_mgmt_show_name.Checked = True
    form_admin_sentiments_mgmt_show_address.Checked = True
    form_admin_sentiments_mgmt_show_contact_number.Checked = True
    form_admin_sentiments_mgmt_show_date.Checked = True
    form_admin_sentiments_mgmt_show_category.Checked = True
    form_admin_sentiments_mgmt_show_subject.Checked = True
    form_admin_sentiments_mgmt_show_message.Checked = True
    form_admin_sentiments_mgmt_show_reference_number.Checked = True
    form_admin_sentiments_mgmt_show_status.Checked = True
    End Sub

    Private Sub form_admin_cb_autosizecolumnsmode_settings_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_admin_cb_autosizecolumnsmode_settings.SelectedIndexChanged
        ' Get the selected value from the ComboBox
        Dim selectedMode As String = form_admin_cb_autosizecolumnsmode_settings.SelectedItem.ToString()

        ' Set the AutoSizeColumnsMode of the DataGridView based on the selected value
        Select Case selectedMode
            Case "None"
                form_admin_datagridview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
            Case "Column Header"
                form_admin_datagridview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.ColumnHeader
            Case "All Cells Except Header"
                form_admin_datagridview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCellsExceptHeader
            Case "All Cells"
                form_admin_datagridview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
            Case "Displayed Cells Except Header"
                form_admin_datagridview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCellsExceptHeader
            Case "Displayed Cells"
                form_admin_datagridview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells
            Case "Fill"
                form_admin_datagridview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        End Select

        form_admin_datagridview.Refresh()
    End Sub

    Private Sub UpdateResetButtonVisibility()
        ' Check if any checkbox is unchecked or if any ComboBox is not at its default value
        Dim categoryComboBoxReady As Boolean = form_admin_cb_sentiment_management_sortby_category.IsHandleCreated
        Dim statusComboBoxReady As Boolean = form_admin_cb_sentiment_management_sortby_status.IsHandleCreated

        Dim categorySelectedValue As String = String.Empty
        Dim statusSelectedValue As String = String.Empty

        If categoryComboBoxReady AndAlso form_admin_cb_sentiment_management_sortby_category.SelectedItem IsNot Nothing Then
            categorySelectedValue = form_admin_cb_sentiment_management_sortby_category.SelectedItem.ToString()
        End If

        If statusComboBoxReady AndAlso form_admin_cb_sentiment_management_sortby_status.SelectedItem IsNot Nothing Then
            statusSelectedValue = form_admin_cb_sentiment_management_sortby_status.SelectedItem.ToString()
        End If

        If Not form_admin_sentiments_mgmt_show_sentiment_id.Checked OrElse _
           Not form_admin_sentiments_mgmt_show_name.Checked OrElse _
           Not form_admin_sentiments_mgmt_show_address.Checked OrElse _
           Not form_admin_sentiments_mgmt_show_contact_number.Checked OrElse _
           Not form_admin_sentiments_mgmt_show_date.Checked OrElse _
           Not form_admin_sentiments_mgmt_show_category.Checked OrElse _
           Not form_admin_sentiments_mgmt_show_subject.Checked OrElse _
           Not form_admin_sentiments_mgmt_show_message.Checked OrElse _
           Not form_admin_sentiments_mgmt_show_reference_number.Checked OrElse _
           Not form_admin_sentiments_mgmt_show_status.Checked OrElse _
           (categoryComboBoxReady AndAlso categorySelectedValue <> "-ALL-") OrElse _
           (statusComboBoxReady AndAlso statusSelectedValue <> "-ALL-") Then
            form_admin_sentiments_mgmt_button_reset_checkbox.Visible = True
        Else
            form_admin_sentiments_mgmt_button_reset_checkbox.Visible = False
        End If
    End Sub

End Class