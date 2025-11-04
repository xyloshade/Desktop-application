Imports System.Windows.Forms
Imports System.Data.Odbc
Imports System.Data
Imports System.Drawing
Imports System.Collections.Generic
Imports System.Globalization

Public Class form_sentiment_logs_view

    Private _uid As Integer
    Private _parentForm As Form

    ' Constructor: receives UID and parent form (secretary or captain)
    Public Sub New(ByVal userId As Integer, ByVal parent As Form)
        InitializeComponent()
        _uid = userId
        _parentForm = parent
    End Sub

    Private Sub form_secretary_sentiment_logs_view_button_close_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_secretary_sentiment_logs_view_button_close.Click
        ' Show back the parent form if available
        If _parentForm IsNot Nothing Then
            _parentForm.Show()
            _parentForm.BringToFront()
        End If

        ' Close this window
        Me.Close()
    End Sub

    Private Sub form_sentiment_logs_view_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LoadUserLogs()
    End Sub

    ' ==========================================================
    ' LOAD USER LOGS (WITH SENTIMENT SUBJECTS + ON HOLD HANDLING)
    ' ==========================================================
    Private Sub LoadUserLogs()
        Try
            connectMe()

            Dim query As String = _
                "SELECT sl.changed_field, sl.old_value, sl.new_value, sl.old_status, sl.new_status, sl.change_date, " & _
                "st.subject " & _
                "FROM sentiment_logs_tbl sl " & _
                "LEFT JOIN sentiment_tbl st ON sl.sentiment_id = st.id " & _
                "WHERE sl.user_id = ? " & _
                "ORDER BY sl.change_date DESC"

            Using cmd As New OdbcCommand(query, con)
                cmd.Parameters.AddWithValue("?", _uid)

                Using reader As OdbcDataReader = cmd.ExecuteReader()
                    form_sentiment_logs_view_PANEL_logsdisplay.Controls.Clear()

                    Dim yOffset As Integer = 10
                    Dim spacing As Integer = 10
                    Dim hasLogs As Boolean = False

                    While reader.Read()
                        hasLogs = True

                        ' Panel container
                        Dim logPanel As New Panel()
                        logPanel.Width = form_sentiment_logs_view_PANEL_logsdisplay.Width - 40
                        logPanel.BackColor = Color.FromArgb(235, 225, 192)
                        logPanel.BorderStyle = BorderStyle.FixedSingle
                        logPanel.Location = New Point(20, yOffset)
                        logPanel.Padding = New Padding(10)

                        ' Read data safely
                        Dim changedField As String = reader("changed_field").ToString().Trim()
                        Dim oldValue As String = If(IsDBNull(reader("old_value")), "", reader("old_value").ToString().Trim())
                        Dim newValue As String = If(IsDBNull(reader("new_value")), "", reader("new_value").ToString().Trim())
                        Dim oldStatus As String = If(IsDBNull(reader("old_status")), "", reader("old_status").ToString().Trim())
                        Dim newStatus As String = If(IsDBNull(reader("new_status")), "", reader("new_status").ToString().Trim())
                        Dim subjectText As String = If(IsDBNull(reader("subject")) OrElse reader("subject").ToString().Trim() = "", "(No subject found)", reader("subject").ToString().Trim())
                        Dim changeDate As DateTime = Convert.ToDateTime(reader("change_date"))
                        Dim formattedDate As String = changeDate.ToString("MMMM d, yyyy @ hh:mm tt", CultureInfo.InvariantCulture)

                        ' Labels
                        Dim lblHeader As New Label()
                        lblHeader.AutoSize = True
                        lblHeader.Font = New Font("Segoe UI Semibold", 10, FontStyle.Bold)
                        lblHeader.ForeColor = Color.OrangeRed
                        lblHeader.Location = New Point(10, 10)

                        Dim lblSubject As New Label()
                        lblSubject.AutoSize = True
                        lblSubject.Font = New Font("Segoe UI", 9, FontStyle.Regular)
                        lblSubject.ForeColor = Color.Black
                        lblSubject.Location = New Point(10, 40)

                        Dim lblDetails As New Label()
                        lblDetails.AutoSize = True
                        lblDetails.Font = New Font("Segoe UI", 9, FontStyle.Regular)
                        lblDetails.ForeColor = Color.Black
                        lblDetails.Location = New Point(10, 65)

                        ' =======================================================
                        ' Determine message type and content
                        ' =======================================================
                        If changedField.ToLower().Contains("deleted") Then
                            lblHeader.Text = "You Deleted A Sentiment   At " & formattedDate
                            lblSubject.Text = changedField
                            lblDetails.Text = ""

                        ElseIf changedField.ToLower() = "status" OrElse (oldStatus <> "" Or newStatus <> "") Then
                            lblHeader.Text = "You Changed A Sentiment Status   At " & formattedDate
                            lblSubject.Text = "Subject: " & subjectText
                            lblDetails.Text = oldStatus & "  ---->  " & newStatus

                        ElseIf changedField.ToLower() = "subject" Then
                            lblHeader.Text = "You Changed A Sentiment Subject   At " & formattedDate
                            lblSubject.Text = ""
                            lblDetails.Text = "From: " & oldValue & vbCrLf & "To: " & newValue
                            lblDetails.Location = New Point(10, 40)

                        Else
                            lblHeader.Text = "You Modified A Sentiment   At " & formattedDate
                            lblSubject.Text = "Subject: " & subjectText

                            If changedField.ToLower().Contains("hold") Then
                                If oldValue = "0" AndAlso newValue = "1" Then
                                    lblDetails.Text = "Set On Hold"
                                ElseIf oldValue = "1" AndAlso newValue = "0" Then
                                    lblDetails.Text = "Removed From Hold"
                                Else
                                    lblDetails.Text = oldValue & " ----> " & newValue
                                End If
                            Else
                                lblDetails.Text = oldValue & " ----> " & newValue
                            End If
                        End If

                        ' =======================================================
                        ' Add controls to panel
                        ' =======================================================
                        logPanel.Controls.Add(lblHeader)
                        If lblSubject.Text <> "" Then logPanel.Controls.Add(lblSubject)
                        logPanel.Controls.Add(lblDetails)

                        Dim panelHeight As Integer = lblDetails.Bottom + 15
                        logPanel.Height = Math.Max(110, panelHeight)

                        form_sentiment_logs_view_PANEL_logsdisplay.Controls.Add(logPanel)

                        yOffset += logPanel.Height + spacing
                    End While

                    ' =======================================================
                    ' Show "NO LOGS YET" message if empty
                    ' =======================================================
                    If Not hasLogs Then
                        Dim lblNoLogs As New Label()
                        lblNoLogs.Text = "NO LOGS YET"
                        lblNoLogs.Font = New Font("Segoe UI Semibold", 14, FontStyle.Bold)
                        lblNoLogs.ForeColor = Color.Gray
                        lblNoLogs.AutoSize = True
                        lblNoLogs.BackColor = Color.Transparent
                        lblNoLogs.Location = New Point( _
                            (form_sentiment_logs_view_PANEL_logsdisplay.Width - lblNoLogs.PreferredWidth) \ 2, _
                            (form_sentiment_logs_view_PANEL_logsdisplay.Height - lblNoLogs.PreferredHeight) \ 2)

                        form_sentiment_logs_view_PANEL_logsdisplay.Controls.Add(lblNoLogs)
                    End If
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading user logs: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

End Class