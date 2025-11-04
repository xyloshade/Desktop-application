Imports System.Windows.Forms
Imports System.Data.Odbc
Imports System.Data '
Imports System.Text
Imports System.Drawing
Imports System.Runtime.InteropServices
Imports System.Media

Public Class form_admin_accounts_management


    Private Sub form_admin_accounts_management_button_submit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_admin_accounts_management_button_submit.Click

        'VALIDATE ACCOUNT TYPE
        If form_admin_accounts_management_cb_account_type.Text = "Account Type" Then
            MessageBox.Show("Please choose an account type.", "Account Type", MessageBoxButtons.OK, MessageBoxIcon.Information)
            form_admin_accounts_management_cb_account_type.Focus()
            Return
        End If

        'VALIDATE FIRST NAME
        If String.IsNullOrEmpty(form_admin_accounts_management_tb_first_name.Text) Then
            MessageBox.Show("First name is required.", "First Name", MessageBoxButtons.OK, MessageBoxIcon.Information)
            form_admin_accounts_management_tb_first_name.Focus()
            Return
        End If


        'VALIDATE MIDDLE NAME
        If String.IsNullOrEmpty(form_admin_accounts_management_tb_middle_name.Text) Then
            MessageBox.Show("Middle name is required.", "Middle Name", MessageBoxButtons.OK, MessageBoxIcon.Information)
            form_admin_accounts_management_tb_middle_name.Focus()
            Return
        End If

        'VALIDATE LAST NAME
        If String.IsNullOrEmpty(form_admin_accounts_management_tb_last_name.Text) Then
            MessageBox.Show("Last name is required.", "Last Name", MessageBoxButtons.OK, MessageBoxIcon.Information)
            form_admin_accounts_management_tb_last_name.Focus()
            Return
        End If

        'VALIDATE USERNAME
        If String.IsNullOrEmpty(form_admin_accounts_management_tb_username.Text) Then
            MessageBox.Show("Username is required.", "Username", MessageBoxButtons.OK, MessageBoxIcon.Information)
            form_admin_accounts_management_tb_username.Focus()
            Return
        End If

        'VALIDATE PASSWORD
        If String.IsNullOrEmpty(form_admin_accounts_management_tb_password.Text) Then
            MessageBox.Show("Password is required.", "Password", MessageBoxButtons.OK, MessageBoxIcon.Information)
            form_admin_accounts_management_tb_password.Focus()
            Return
        End If

        'Database Account Creation
        Dim myCommand As Odbc.OdbcCommand = Nothing ' Initialize to Nothing

        Try
            ' --- Input Validation ---
            ' Check if ComboBox is still on default string

            ' --- Database Connection and Insertion Logic ---
            connectMe() ' Call your function to establish the database connection

            ' Check if the connection was successful
            If con Is Nothing OrElse con.State <> ConnectionState.Open Then
                MessageBox.Show("Cannot add account. Database connection failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            ' SQL query to insert a new row into the accounts_tbl
            ' Note: The 'id' column is auto-increment, so we don't include it in the INSERT statement.
            Dim sqlQuery As String = "INSERT INTO accounts_tbl (fname, mname, lname, username, password, acc_type) VALUES (?, ?, ?, ?, ?, ?)"

            myCommand = New Odbc.OdbcCommand(sqlQuery, con)

            ' Add parameters from the form's text boxes and combo box
            myCommand.Parameters.AddWithValue("?", form_admin_accounts_management_tb_first_name.Text)
            myCommand.Parameters.AddWithValue("?", form_admin_accounts_management_tb_middle_name.Text)
            myCommand.Parameters.AddWithValue("?", form_admin_accounts_management_tb_last_name.Text)
            myCommand.Parameters.AddWithValue("?", form_admin_accounts_management_tb_username.Text)
            myCommand.Parameters.AddWithValue("?", form_admin_accounts_management_tb_password.Text)
            myCommand.Parameters.AddWithValue("?", form_admin_accounts_management_cb_account_type.Text)

            ' Execute the query
            myCommand.ExecuteNonQuery()

            ' Display success message
            MessageBox.Show("Account successfully added!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' --- Clear the form fields for a new entry (optional) ---
            form_admin_accounts_management_tb_first_name.Clear()
            form_admin_accounts_management_tb_middle_name.Clear()
            form_admin_accounts_management_tb_last_name.Clear()
            form_admin_accounts_management_tb_username.Clear()
            form_admin_accounts_management_tb_password.Clear()
            form_admin_accounts_management_cb_account_type.SelectedIndex = -1 ' To clear the selection
            form_admin_accounts_management_cb_account_type.Text = "Account Type" ' Reset to default text

        Catch ex As Exception
            MessageBox.Show("An error occurred while adding the account: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ' Always close the connection
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try

    End Sub
End Class


