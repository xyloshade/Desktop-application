Imports System.Windows.Forms
Imports System.Data.Odbc
Imports System.Text
Imports System.Drawing
Imports System.Runtime.InteropServices
Imports System.Media
Imports System.Data

Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared

Public Class form_resident_check_sentiment_status

    Private _referenceNumber As String
    ' New: Variable to store the actual timestamp from the database
    Private _lastUpdatedTime As Date
    ' New: Timer object for real-time update
    Private WithEvents _timer As New Timer()

    ' NEW: Property to hold the reference to the parent form (form_resident)
    Private _parentFormInstance As Form
    Public Property ParentFormInstance() As Form
        Get
            Return _parentFormInstance
        End Get
        Set(ByVal value As Form)
            _parentFormInstance = value
        End Set
    End Property

    Public Property ReferenceNumber() As String
        Get
            Return _referenceNumber
        End Get
        Set(ByVal value As String)
            _referenceNumber = value
        End Set
    End Property

    Private Sub form_resident_check_sentiment_status_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        If String.IsNullOrEmpty(ReferenceNumber) Then
            MessageBox.Show("Error: No Reference Number was passed. Returning to the previous form.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
            Return
        End If

        ' Configure the subject label to wrap text (max 80 characters)
        With form_resident_check_sentiment_status_LABEL_subject_DISPLAY
            .AutoSize = False
            .MaximumSize = New Size(450, 0) ' Width limit, height unlimited
            .Size = New Size(450, 40) ' Initial size (2 lines worth)
            .AutoEllipsis = False ' Show full text, no "..."
        End With

        form_resident_check_sentiment_status_LABEL_ref_num_DISPLAY.Text = ReferenceNumber

        FetchAndDisplayStatus(ReferenceNumber)

        ' Start the timer if the status was updated
        If form_resident_check_sentiment_status_LABEL_last_updated_DISPLAY.Text <> "Not Yet Updated" Then
            _timer.Interval = 60000 ' 60,000 milliseconds = 1 minute
            _timer.Start()
        End If
    End Sub

    Private Sub form_resident_check_sentiment_status_FormClosed(ByVal sender As Object, ByVal e As FormClosedEventArgs) Handles MyBase.FormClosed
        ' Stop the timer when the form closes to free resources
        _timer.Stop()
    End Sub

    Private Sub _timer_Tick(ByVal sender As Object, ByVal e As EventArgs) Handles _timer.Tick
        ' Update the label display every minute
        UpdateTimeAgoDisplay()
    End Sub

    Private Sub UpdateTimeAgoDisplay()
        ' Always preserve the original date/time line
        Dim dateText As String = "On " & _lastUpdatedTime.ToString("MMMM dd, yyyy") & " At " & _lastUpdatedTime.ToString("hh:mm tt")
        Dim timeAgoText As String = FormatTimeAgo(_lastUpdatedTime)
        form_resident_check_sentiment_status_LABEL_last_updated_DISPLAY.Text = dateText & vbCrLf & timeAgoText
    End Sub

    Private Function FormatTimeAgo(ByVal lastTime As Date) As String
        Dim timeDifference As TimeSpan = Now.Subtract(lastTime)
        Dim parts As New System.Collections.Generic.List(Of String)

        Dim totalMinutes As Long = CLng(timeDifference.TotalMinutes)

        If totalMinutes < 1 Then
            Return "Less than a minute ago"
        End If

        Dim days As Integer = CInt(Math.Floor(timeDifference.TotalDays))
        Dim hours As Integer = timeDifference.Hours
        Dim minutes As Integer = timeDifference.Minutes

        If days > 0 Then
            hours = CInt(Math.Floor(timeDifference.TotalHours)) Mod 24
        End If

        If days > 0 Then
            parts.Add(days.ToString() & IIf(days <> 1, " Days", " Day"))
        End If

        If hours > 0 OrElse days > 0 Then
            parts.Add(hours.ToString() & IIf(hours <> 1, " Hours", " Hour"))
        End If

        If minutes > 0 OrElse parts.Count = 0 Then
            parts.Add(minutes.ToString() & IIf(minutes <> 1, " Minutes", " Minute"))
        End If

        If parts.Count = 1 Then
            Return parts(0) & " ago"
        ElseIf parts.Count = 2 Then
            Return parts(0) & " and " & parts(1) & " ago"
        ElseIf parts.Count = 3 Then
            Return parts(0) & ", " & parts(1) & ", and " & parts(2) & " ago"
        End If

        Return "Just now"

    End Function


    Private Sub FetchAndDisplayStatus(ByVal refNum As String)
        Try
            connectMe()

            ' 1. INITIAL QUERY TO sentiment_tbl - Added "message" field
            Dim sqlMainQuery As String = "SELECT id, name, date, subject, message, status FROM sentiment_tbl WHERE ref_num = ?"
            Dim name As String = ""
            Dim dateSubmitted As Date
            Dim subject As String = ""
            Dim message As String = ""
            Dim currentStatus As String = ""

            Dim mainReportId As Integer = -1
            Dim isUpdated As Boolean = False

            Using mainCmd As New OdbcCommand(sqlMainQuery, con)
                mainCmd.Parameters.AddWithValue("?", refNum)

                Using reader As OdbcDataReader = mainCmd.ExecuteReader()
                    If reader.Read() Then
                        mainReportId = CInt(reader("id"))
                        name = reader("name").ToString()
                        dateSubmitted = CDate(reader("date"))
                        subject = reader("subject").ToString()
                        message = reader("message").ToString()
                        currentStatus = reader("status").ToString()
                        _lastUpdatedTime = dateSubmitted ' Default to submission date
                    Else
                        MessageBox.Show("Reference Number not found.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                End Using
            End Using

            ' 2. LOG QUERY: Use the retrieved ID in the log table query
            Dim sqlLogQuery As String = "SELECT MAX(change_date) FROM sentiment_logs_tbl WHERE sentiment_id = ?"
            Dim lastUpdated As Object = Nothing

            If mainReportId <> -1 Then
                Using logCmd As New OdbcCommand(sqlLogQuery, con)
                    logCmd.Parameters.AddWithValue("?", mainReportId)
                    lastUpdated = logCmd.ExecuteScalar()
                End Using
            End If

            ' 3. STORE AND DISPLAY RESULTS
            form_resident_check_sentiment_status_LABEL_name_DISPLAY.Text = name
            form_resident_check_sentiment_status_LABEL_subject_DISPLAY.Text = subject
            form_resident_check_sentiment_status_tb_message.Text = message
            form_resident_check_sentiment_status_LABEL_current_status_DISPLAY.Text = currentStatus
            form_resident_check_sentiment_status_LABEL_date_submitted_DISPLAY.Text = dateSubmitted.ToString("MMMM dd, yyyy")

            If Not IsDBNull(lastUpdated) AndAlso lastUpdated IsNot Nothing Then
                ' A change log was found, store the last change time and mark as updated
                _lastUpdatedTime = CDate(lastUpdated)
                isUpdated = True
            End If

            If isUpdated Then
                ' If updated, show the date first, then time ago on next line
                Dim dateText As String = "On " & _lastUpdatedTime.ToString("MMMM dd, yyyy") & " At " & _lastUpdatedTime.ToString("hh:mm tt")
                Dim timeAgoText As String = FormatTimeAgo(_lastUpdatedTime)
                form_resident_check_sentiment_status_LABEL_last_updated_DISPLAY.Text = dateText & vbCrLf & timeAgoText
            Else
                ' If not updated, show the static text
                form_resident_check_sentiment_status_LABEL_last_updated_DISPLAY.Text = "Not Yet Updated"
            End If

        Catch ex As Exception
            MessageBox.Show("An error occurred while fetching data: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try
    End Sub

    Private Sub form_resident_check_sentiment_status_BUTTON_close_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        ' Show the parent form (form_resident) before closing this status form
        If Not _parentFormInstance Is Nothing Then
            _parentFormInstance.Show()
        End If
        Me.Close()
    End Sub

    Private Sub form_resident_check_sentiment_status_FormClosing(ByVal sender As Object, ByVal e As FormClosingEventArgs) Handles MyBase.FormClosing
        ' Show the parent form (form_resident) before this form actually closes
        If Not _parentFormInstance Is Nothing Then
            _parentFormInstance.Show()
        End If
    End Sub

    Private Sub form_resident_button_back_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_resident_button_back.Click
        ' Look for an existing instance of form_resident
        Dim targetForm As form_resident = Nothing
        For Each frm As Form In Application.OpenForms
            If TypeOf frm Is form_resident Then
                targetForm = CType(frm, form_resident)
                Exit For
            End If
        Next

        ' If not found, create a new instance
        If targetForm Is Nothing Then
            targetForm = New form_resident()
        End If

        ' Start fade-out of current form
        FormTransition.FadeOut(Me)

        ' Prepare target form for fade-in
        targetForm.Opacity = 0
        targetForm.Show()
        FormTransition.FadeIn(targetForm)
    End Sub

    Private Sub form_resident_button_PRINT_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_resident_button_PRINT.Click
        Try
            Dim rpt As New CrystalDecisions.CrystalReports.Engine.ReportDocument()

            ' Look for .rpt in both locations automatically (VB2008-compatible line continuations)
            Dim possiblePaths() As String = New String() { _
                System.IO.Path.Combine(Application.StartupPath, "PrintReferenceNumber.rpt"), _
                System.IO.Path.Combine(Application.StartupPath, "..\..\Forms\CrystalReport\PrintReferenceNumber.rpt") _
            }

            Dim rptPath As String = Nothing
            Dim p As String
            For Each p In possiblePaths
                Dim fullP As String = System.IO.Path.GetFullPath(p)
                If System.IO.File.Exists(fullP) Then
                    rptPath = fullP
                    Exit For
                End If
            Next

            If rptPath Is Nothing Then
                MessageBox.Show("Report file not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            rpt.Load(rptPath)

            If System.Drawing.Printing.PrinterSettings.InstalledPrinters.Count = 0 Then
                MessageBox.Show("No printer detected. Please connect a printer before printing.", _
                                "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            ' If your report requires DB credentials, set them here (uncomment and edit):
            ' rpt.SetDatabaseLogon("dbUser", "dbPassword", "localhost", "tnt_db")

            ' Print directly, no preview
            rpt.PrintToPrinter(1, False, 0, 0)

            'MessageBox.Show("Receipt sent to printer successfully.", "Print", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Printing failed: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub



    Private Sub Label3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label3.Click

    End Sub
End Class
