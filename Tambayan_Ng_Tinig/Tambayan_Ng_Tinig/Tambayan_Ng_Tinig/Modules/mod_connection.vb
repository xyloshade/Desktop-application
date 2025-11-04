Imports System.Data.Odbc
Imports System.Data ' This is needed for ConnectionState
Imports System.Windows.Forms

' This module uses the public 'con' and 'constring' variables
' that you have already declared in mod_pubvars.vb.

Module mod_connection

    Public Sub connectMe()
        Try
            ' This is the critical fix. We only try to set the connection string
            ' and open the connection if it's not already open.
            If con.State = ConnectionState.Closed Or con.State = ConnectionState.Broken Then
                ' Assign the new, more explicit connection string to the global variable.
                constring = "Driver=MySQL ODBC 9.1 ANSI Driver;Server=localhost;Database=tnt_db;User=root;Password=;Port=3306;"

                ' Set the ConnectionString property of the global 'con' object.
                con.ConnectionString = constring

                con.Open()
            End If
        Catch ex As Exception
            MessageBox.Show("Cannot Connect to Database. " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Module