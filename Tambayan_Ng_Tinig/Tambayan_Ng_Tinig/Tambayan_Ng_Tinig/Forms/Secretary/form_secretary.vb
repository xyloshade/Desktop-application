Imports System.Windows.Forms
Imports System.Data.Odbc
Imports System.Data
Imports System.Drawing
Imports System.Collections.Generic
Imports System.Globalization

Public Class form_secretary

    Private ReadOnly _uid As Integer
    Private ReadOnly _logId As Integer
    Private _loginForm As form_login
    Private chartStatuses As New List(Of String)()
    Private chartTotals As New List(Of Integer)()

    Private messageView As form_message_view = Nothing

    Public Property LoginForm() As form_login
        Get
            Return _loginForm
        End Get
        Set(ByVal value As form_login)
            _loginForm = value
        End Set
    End Property

    Public ReadOnly Property UserID() As Integer
        Get
            Return _uid
        End Get
    End Property

    Public Sub New(ByVal uid As Integer, ByVal logId As Integer, ByVal loginForm As form_login)
        InitializeComponent()
        Me._uid = uid
        Me._logId = logId
        Me._loginForm = loginForm
    End Sub


    Private Sub form_secretary_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim currentYear As Integer = Date.Now.Year
        Dim startYear As Integer = 2025
   

        ' Set default date range: start = first day of current month, end = today
        form_secretary_dtp_start.Value = New DateTime(Now.Year, Now.Month, 1)
        form_secretary_dtp_end.Value = DateTime.Now

        ' Add -ALL- to Year ComboBox
        form_secretary_cb_year.Items.Clear()
        form_secretary_cb_year.Items.Add("-ALL YEARS-")
        For year As Integer = currentYear To startYear Step -1
            form_secretary_cb_year.Items.Add(year)
        Next
        form_secretary_cb_year.SelectedIndex = 0 ' Default = -ALL YEARS-

        ' Add -ALL- to Month ComboBox
        form_secretary_cb_month.Items.Clear()
        form_secretary_cb_month.Items.Add("-ALL MONTHS-")
        For month As Integer = 1 To 12
            form_secretary_cb_month.Items.Add(New DateTime(currentYear, month, 1).ToString("MMMM"))
        Next
        form_secretary_cb_month.SelectedIndex = 0 ' Default = -ALL MONTH-

        form_secretary_cb_year.DropDownStyle = ComboBoxStyle.DropDownList
        form_secretary_cb_month.DropDownStyle = ComboBoxStyle.DropDownList

        SearchMessages(form_secretary_txt_search.Text, GetCurrentCategory())
        Me.ActiveControl = form_secretary_txt_search

        UpdatePieChartAndTotalCount()
        SetReportVisibility()

        ' Default Mode = PIE CHART MODE
        isShowingPieChart = True
        form_secretary_button_datasummary.BackgroundImage = My.Resources.other_icons ' <-- shows the "switch to data summary" icon
        form_secretary_button_datasummary.BackgroundImageLayout = ImageLayout.Stretch

        ' Show only pie chart at start
        form_secretary_piechart_display.Visible = True
        form_secretary_gb_overviewreport.Visible = False
        form_secretary_lbl_number_of_category.Visible = True
        form_secretary_text_box_number_of_sentiment.Visible = True



        ' 1. Set the Mode to FixedWidth
        form_secretary_tabcontrol.SizeMode = TabSizeMode.Fixed

        ' 2. Call the resizing logic
        ResizeTabHeaders()


    End Sub

    Private isResizing As Boolean = False
    Private Sub ResizeTabHeaders()
        If form_secretary_tabcontrol.TabCount > 0 Then
            ' 1. Set the flag to TRUE to stop the Resize event from re-firing.
            isResizing = True

            Dim numTabs As Integer = form_secretary_tabcontrol.TabCount
            Dim totalWidth As Integer = form_secretary_tabcontrol.Width - 8
            Dim tabWidth As Integer = CInt(totalWidth / numTabs)

            ' 2. Change the property (this will fire the Resize event once)
            form_secretary_tabcontrol.ItemSize = New Size(tabWidth, form_secretary_tabcontrol.ItemSize.Height)

            ' 3. Reset the flag to FALSE so the event can fire normally next time.
            isResizing = False
        End If
    End Sub

    Private Sub form_secretary_tabcontrol_Resize(ByVal sender As Object, ByVal e As System.EventArgs) Handles form_secretary_tabcontrol.Resize
        ' Only run the resize logic if the flag is not set (i.e., not already running)
        If Not isResizing Then
            ResizeTabHeaders()
        End If
    End Sub


    Private Function GetLastNameByUID(ByVal uid As Integer) As String
        Dim lastName As String = ""
        Try
            connectMe()
            Dim query As String = "SELECT last_name FROM accounts_tbl WHERE uid = ? LIMIT 1"
            Using cmd As New Odbc.OdbcCommand(query, con)
                cmd.Parameters.AddWithValue("?", uid)
                Dim reader As Odbc.OdbcDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    lastName = reader("last_name").ToString()
                End If
            End Using
        Catch ex As Exception
            ' MessageBox.Show("An error occurred while retrieving the last name: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try
        Return lastName
    End Function

    Protected Overrides Sub OnVisibleChanged(ByVal e As System.EventArgs)
        MyBase.OnVisibleChanged(e)
        If Me.Visible Then
            SearchMessages(form_secretary_txt_search.Text, GetCurrentCategory())
            UpdatePieChartAndTotalCount()
        End If
    End Sub

    Private Sub form_secretary_txt_search_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_secretary_txt_search.TextChanged
        SearchMessages(form_secretary_txt_search.Text, GetCurrentCategory())
        UpdatePieChartAndTotalCount()
    End Sub



    Private Sub ComboBox_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) _
        Handles form_secretary_cb_year.SelectedIndexChanged, _
                form_secretary_cb_month.SelectedIndexChanged
        SearchMessages(form_secretary_txt_search.Text, GetCurrentCategory())
        UpdatePieChartAndTotalCount()
        Me.ActiveControl = form_secretary_txt_search
    End Sub

    Public Function GetCurrentCategory() As String
        Dim selectedTabName As String = form_secretary_tabcontrol.SelectedTab.Name
        Dim categoryToSearch As String = ""

        Select Case selectedTabName
            Case "form_secretary_tabcontrol_all_sentiments"
                categoryToSearch = ""
            Case "form_secretary_tabcontrol_complaints"
                categoryToSearch = "COMPLAINT"
            Case "form_secretary_tabcontrol_feedbacks"
                categoryToSearch = "FEEDBACK"
            Case "form_secretary_tabcontrol_suggestions"
                categoryToSearch = "SUGGESTION"
            Case "form_secretary_tabcontrol_others"
                categoryToSearch = "OTHERS"
        End Select
        Return categoryToSearch
    End Function

    Public Sub SearchMessages(ByVal searchText As String, Optional ByVal category As String = "")
        Try
            connectMe()

            Dim selectedTabName As String = form_secretary_tabcontrol.SelectedTab.Name
            Dim targetPanel As Panel = Nothing

            Select Case selectedTabName
                Case "form_secretary_tabcontrol_all_sentiments"
                    targetPanel = form_secretary_all_message_panel
                Case "form_secretary_tabcontrol_complaints"
                    targetPanel = form_secretary_complaints_message_panel
                Case "form_secretary_tabcontrol_feedbacks"
                    targetPanel = form_secretary_feedbacks_message_panel
                Case "form_secretary_tabcontrol_suggestions"
                    targetPanel = form_secretary_suggestions_message_panel
                Case "form_secretary_tabcontrol_others"
                    targetPanel = form_secretary_others_message_panel
            End Select

            If targetPanel Is Nothing Then Return

            ' ===================== BASE QUERY =====================
            Dim query As String = "SELECT id, name, subject, date, status, category, on_hold FROM sentiment_tbl WHERE 1=1 "
            Dim parameters As New List(Of Object)()

            ' CATEGORY FILTER
            If Not String.IsNullOrEmpty(category) Then
                query &= " AND LOWER(category) = ?"
                parameters.Add(category.ToLower())
            End If

            ' YEAR FILTER
            If form_secretary_cb_year.SelectedItem IsNot Nothing AndAlso form_secretary_cb_year.SelectedItem.ToString() <> "-ALL YEARS-" Then
                query &= " AND YEAR(date) = ?"
                parameters.Add(CInt(form_secretary_cb_year.SelectedItem))
            End If

            ' MONTH FILTER
            If form_secretary_cb_month.SelectedIndex > 0 Then
                query &= " AND MONTH(date) = ?"
                parameters.Add(form_secretary_cb_month.SelectedIndex)
            End If

            ' SEARCH FILTER
            If Not String.IsNullOrEmpty(searchText) Then
                query &= " AND (LOWER(name) LIKE ? OR LOWER(subject) LIKE ? OR LOWER(status) LIKE ? OR LOWER(category) LIKE ?)"
                Dim sPattern As String = "%" & searchText.ToLower() & "%"
                parameters.Add(sPattern)
                parameters.Add(sPattern)
                parameters.Add(sPattern)
                parameters.Add(sPattern)
            End If

            ' STATUS FILTERS
            Dim selectedStatuses As New List(Of String)()
            If form_secretary_check_box_submitted.Checked Then selectedStatuses.Add("SUBMITTED")
            If form_secretary_check_box_acknowledged.Checked Then selectedStatuses.Add("ACKNOWLEDGED")
            If form_secretary_check_box_status_approved.Checked Then selectedStatuses.Add("APPROVED")
            If form_secretary_check_box_processing.Checked Then selectedStatuses.Add("PROCESSING")
            If form_secretary_check_box_onhold.Checked Then selectedStatuses.Add("ON HOLD")
            If form_secretary_check_box_redirected.Checked Then selectedStatuses.Add("REDIRECTED")
            If form_secretary_check_box_resolved.Checked Then selectedStatuses.Add("RESOLVED")
            If form_secretary_check_box_denied.Checked Then selectedStatuses.Add("DENIED")

            ' FILTER LOGIC
            If selectedStatuses.Count > 0 Then
                query &= " AND ("
                Dim parts As New List(Of String)()

                For Each st As String In selectedStatuses
                    If st = "ON HOLD" Then
                        ' Only those where on_hold = 1
                        parts.Add("on_hold = 1")
                    Else
                        ' Only those where on_hold = 0 and matches this status
                        parts.Add("(status = ? AND on_hold = 0)")
                        parameters.Add(st)
                    End If
                Next

                query &= String.Join(" OR ", parts.ToArray()) & ")"
            End If

            ' ===================== SORTING LOGIC =====================
            If form_secretary_check_box_onhold.Checked Then
                ' If "On Hold" is checked, show On Hold first, then newest On Hold first
                query &= " ORDER BY on_hold DESC, date DESC"
            Else
                ' Otherwise, sort by date only (ignore on_hold priority)
                query &= " ORDER BY date DESC"
            End If

            ' ===================== EXECUTION + DISPLAY =====================
            Using cmd As New Odbc.OdbcCommand(query, con)
                For Each p As Object In parameters
                    cmd.Parameters.AddWithValue("?", p)
                Next

                Using reader As Odbc.OdbcDataReader = cmd.ExecuteReader()

                    '--- stop any old layout and drawing
                    targetPanel.SuspendLayout()
                    targetPanel.AutoScroll = False
                    targetPanel.Visible = False

                    '--- clear old rows safely
                    For Each c As Control In targetPanel.Controls
                        c.Dispose()
                    Next
                    targetPanel.Controls.Clear()

                    '--- add new rows
                    Do While reader.Read()
                        Dim msgRow As New MessageRowControl()

                        msgRow.MessageId = CInt(reader("id"))
                        msgRow.SenderName = reader("name").ToString()
                        msgRow.subjectPreview = reader("subject").ToString()
                        msgRow.subjectDate = CDate(reader("date"))

                        Dim realStatus As String
                        If Not IsDBNull(reader("on_hold")) AndAlso CInt(reader("on_hold")) = 1 Then
                            realStatus = "ON HOLD"
                        Else
                            realStatus = reader("status").ToString()
                        End If

                        msgRow.subjectStatus = realStatus
                        msgRow.subjectCategory = reader("category").ToString()
                        msgRow.IsOnHold = (Not IsDBNull(reader("on_hold")) AndAlso CInt(reader("on_hold")) = 1)

                        msgRow.Dock = DockStyle.Top
                        AddHandler msgRow.Click, AddressOf MessageRow_Click
                        targetPanel.Controls.Add(msgRow)
                        targetPanel.Controls.SetChildIndex(msgRow, 0)
                    Loop

                    '--- restore everything
                    targetPanel.ResumeLayout()
                    targetPanel.Visible = True
                    targetPanel.AutoScroll = True
                    targetPanel.Refresh()

                    '--- force scroll top AFTER layout settles
                    Application.DoEvents()
                    targetPanel.AutoScrollPosition = New Point(0, 0)

                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading search results: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try
    End Sub

    Private Sub MessageRow_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim clickedRow As MessageRowControl = CType(sender, MessageRowControl)

        ' Always create a fresh instance of form_message_view for the clicked message
        Dim messageView As New form_message_view(Me, Me.UserID, "SECRETARY")
        messageView.Owner = Me

        ' Pass the message data before showing
        messageView.MessageData = clickedRow

        ' 🔄 Force reload of the message details (simulate form load refresh)
        Try
            Dim msgDetails As MessageDetails = messageView.GetFullMessageDetails(clickedRow.MessageId)

            ' ✅ Load the basic message info
            messageView.form_message_view_label_name_load.Text = clickedRow.SenderName
            messageView.form_message_view_label_subject_load.Text = clickedRow.subjectPreview
            messageView.form_message_view_label_date_load.Text = clickedRow.subjectDate.ToString("dd MMM yyyy @ HH:mm")
            messageView.form_message_label_category_load.Text = clickedRow.subjectCategory
            messageView.form_message_view_textbox_load_message.Text = msgDetails.FullMessage
            messageView.form_message_view_label_address_load.Text = msgDetails.Address
            messageView.form_message_view_label_contact_no_load.Text = msgDetails.ContactNumber

            ' ✅ NEW: show the transaction number
            messageView.form_message_view_label_transac_no_load.Text = msgDetails.TransacNumber

            ' ✅ Status handling
            messageView.form_message_label_status_clickable.Text = msgDetails.MessageStatus.ToUpper()
            messageView.form_message_label_status_clickable.Visible = True
            messageView.form_message_mygb_status_clickable.Visible = True

        Catch ex As Exception
            MessageBox.Show("Failed to refresh message details: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        ' ✅ Show the form
        messageView.Show()
    End Sub



    ' Helper Sub to update the content of form_message_view
    Public Sub UpdateMessageViewContent(ByRef messageView As form_message_view, ByVal messageData As MessageRowControl)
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
            messageView.form_message_view_label_transac_no_load.Text = messageDetails.TransacNumber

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



    Private Sub form_secretary_tabcontrol_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_secretary_tabcontrol.SelectedIndexChanged
        form_secretary_check_box_submitted.Checked = False
        form_secretary_check_box_acknowledged.Checked = False
        form_secretary_check_box_status_approved.Checked = False
        form_secretary_check_box_processing.Checked = False
        form_secretary_check_box_onhold.Checked = False
        form_secretary_check_box_redirected.Checked = False
        form_secretary_check_box_resolved.Checked = False
        form_secretary_check_box_denied.Checked = False
        SearchMessages(form_secretary_txt_search.Text, GetCurrentCategory())
        UpdatePieChartAndTotalCount()
    End Sub

    Public Sub UpdatePieChartAndTotalCount()
        Try
            connectMe()

            Dim selectedCategory As String = GetCurrentCategory()
            Dim query As String = "SELECT status, on_hold, COUNT(*) AS Total FROM sentiment_tbl WHERE 1=1 "
            Dim parameters As New List(Of Object)()

            ' CATEGORY FILTER
            If Not String.IsNullOrEmpty(selectedCategory) AndAlso selectedCategory <> "All Sentiments" Then
                query &= " AND category = ?"
                parameters.Add(selectedCategory)
            End If

            ' MONTH FILTER
            If form_secretary_cb_month.SelectedIndex > 0 Then
                query &= " AND MONTH(date) = ?"
                parameters.Add(form_secretary_cb_month.SelectedIndex)
            End If

            ' YEAR FILTER
            If form_secretary_cb_year.SelectedItem IsNot Nothing AndAlso form_secretary_cb_year.SelectedItem.ToString() <> "-ALL YEARS-" Then
                query &= " AND YEAR(date) = ?"
                parameters.Add(CInt(form_secretary_cb_year.SelectedItem))
            End If

            query &= " GROUP BY status, on_hold"

            Dim statusCounts As New Dictionary(Of String, Integer)()
            Dim totalSentiments As Integer = 0

            Using cmd As New Odbc.OdbcCommand(query, con)
                Dim p As Object
                For Each p In parameters
                    cmd.Parameters.AddWithValue("?", p)
                Next

                Dim reader As Odbc.OdbcDataReader = cmd.ExecuteReader()
                Do While reader.Read()
                    Dim s As String = reader("status").ToString()
                    Dim onHold As Boolean = (Not IsDBNull(reader("on_hold")) AndAlso CInt(reader("on_hold")) = 1)
                    Dim count As Integer = CInt(reader("Total"))

                    ' FIX: Always treat on_hold=1 as "ON HOLD" status
                    Dim key As String
                    If onHold Then
                        key = "ON HOLD"
                    Else
                        key = s.ToUpper()
                    End If

                    ' Add to the correct status bucket
                    If statusCounts.ContainsKey(key) Then
                        statusCounts(key) += count
                    Else
                        statusCounts.Add(key, count)
                    End If

                    totalSentiments += count
                Loop
                reader.Close()
            End Using

            ' Update labels and chart
            UpdateStatusCountLabels(statusCounts, totalSentiments, selectedCategory)

        Catch ex As Exception
            MessageBox.Show("Error updating pie chart: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try
    End Sub

    Private Sub DrawPieChart(ByVal statuses As List(Of String), _
                             ByVal totals As List(Of Integer), _
                             ByVal selectedCategory As String)

        ' -------------------- No data --------------------
        If totals Is Nothing OrElse totals.Count = 0 Then
            If form_secretary_piechart_display.Image IsNot Nothing Then
                form_secretary_piechart_display.Image.Dispose()
                form_secretary_piechart_display.Image = Nothing
            End If
            form_secretary_piechart_display.Visible = False
            form_secretary_gb_overviewreport.Visible = False
            form_secretary_lbl_number_of_category.Visible = False
            form_secretary_text_box_number_of_sentiment.Visible = False
            Exit Sub
        End If

        ' -------------------- Desired visual order --------------------
        Dim desiredOrder As String() = { _
            "ACKNOWLEDGED", "APPROVED", "PROCESSING", "ON HOLD", _
            "RESOLVED", "DENIED", "REDIRECTED", "SUBMITTED" _
        }

        ' Build ordered lists according to desiredOrder (only items that exist)
        Dim orderedStatuses As New List(Of String)
        Dim orderedTotals As New List(Of Integer)
        Dim s As String
        Dim j As Integer
        For Each s In desiredOrder
            Dim idx As Integer = -1
            For j = 0 To statuses.Count - 1
                If statuses(j).ToUpper() = s Then
                    idx = j
                    Exit For
                End If
            Next
            If idx >= 0 Then
                orderedStatuses.Add(statuses(idx))
                orderedTotals.Add(totals(idx))
            End If
        Next

        If orderedTotals.Count = 0 Then
            For j = 0 To statuses.Count - 1
                orderedStatuses.Add(statuses(j))
                orderedTotals.Add(totals(j))
            Next
        End If

        ' -------------------- Compute total --------------------
        Dim totalSum As Integer = 0
        For j = 0 To orderedTotals.Count - 1
            totalSum += orderedTotals(j)
        Next

        If totalSum = 0 Then
            If form_secretary_piechart_display.Image IsNot Nothing Then
                form_secretary_piechart_display.Image.Dispose()
                form_secretary_piechart_display.Image = Nothing
            End If
            form_secretary_piechart_display.Visible = False
            form_secretary_gb_overviewreport.Visible = False
            form_secretary_lbl_number_of_category.Visible = False
            form_secretary_text_box_number_of_sentiment.Visible = False
            Exit Sub
        End If

        ' -------------------- Prepare bitmap --------------------
        If form_secretary_piechart_display.Image IsNot Nothing Then
            form_secretary_piechart_display.Image.Dispose()
            form_secretary_piechart_display.Image = Nothing
        End If

        Dim bmp As New Bitmap(form_secretary_piechart_display.Width, _
                              form_secretary_piechart_display.Height)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.Clear(form_secretary_piechart_display.BackColor)
            g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

            ' ---------- PIE area ----------
            Dim chartDiameter As Integer = 130
            Dim chartX As Integer = (form_secretary_piechart_display.Width - chartDiameter) \ 2
            Dim chartY As Integer = 40
            Dim pieRect As New Rectangle(chartX, chartY, chartDiameter, chartDiameter)

            ' ---------- colors ----------
            Dim statusColors As New Dictionary(Of String, Brush)
            statusColors.Add("SUBMITTED", New SolidBrush(Color.FromArgb(179, 179, 179)))
            statusColors.Add("ACKNOWLEDGED", New SolidBrush(Color.FromArgb(101, 142, 169)))
            statusColors.Add("APPROVED", New SolidBrush(Color.FromArgb(16, 89, 147)))
            statusColors.Add("PROCESSING", New SolidBrush(Color.FromArgb(249, 194, 59)))
            statusColors.Add("ON HOLD", New SolidBrush(Color.FromArgb(0, 0, 255)))
            statusColors.Add("REDIRECTED", New SolidBrush(Color.FromArgb(239, 126, 50)))
            statusColors.Add("RESOLVED", New SolidBrush(Color.FromArgb(64, 153, 76)))
            statusColors.Add("DENIED", New SolidBrush(Color.FromArgb(178, 38, 38)))

            ' ---------- DRAW PIE ----------
            Dim startAngle As Single = -90.0F   ' 12 o’clock
            For j = 0 To orderedTotals.Count - 1
                Dim sweepAngle As Single = (CSng(orderedTotals(j)) / CSng(totalSum)) * 360.0F
                Dim statusName As String = orderedStatuses(j).ToUpper()

                If statusColors.ContainsKey(statusName) Then
                    g.FillPie(statusColors(statusName), pieRect, startAngle, sweepAngle)
                Else
                    g.FillPie(Brushes.Gray, pieRect, startAngle, sweepAngle)
                End If

                startAngle += sweepAngle    ' clockwise to the right
            Next

            ' ---------- Title ----------
            Using titleFont As New Font("Arial", 11, FontStyle.Bold)
                Dim titleText As String = "DATA VISUALIZATION"
                Dim titleSize As SizeF = g.MeasureString(titleText, titleFont)
                Dim titleX As Integer = (bmp.Width - titleSize.Width) \ 2
                g.DrawString(titleText, titleFont, Brushes.Black, titleX, 10)
            End Using

            ' ---------- Legend ----------
            Using legendFont As New Font("Arial", 8, FontStyle.Bold)
                Dim circleSize As Integer = 9
                Dim spacingY As Integer = 15

                Dim legendItems As New List(Of String)
                For j = 0 To orderedTotals.Count - 1
                    Dim pct As Single = 0
                    If totalSum > 0 Then pct = (CSng(orderedTotals(j)) / CSng(totalSum)) * 100.0F
                    legendItems.Add(orderedStatuses(j).ToUpper() & " (" & Math.Round(pct, 1).ToString() & "%)")
                Next

                Dim totalLegendHeight As Integer = legendItems.Count * spacingY
                Dim maxLines As Integer = 7
                Dim fullHeight As Integer = maxLines * spacingY
                Dim offsetY As Integer = ((fullHeight - totalLegendHeight) \ 2)

                Dim legendY As Integer = pieRect.Bottom + 10 + offsetY
                Dim startXLegend As Integer = (bmp.Width - 160) \ 2

                For j = 0 To legendItems.Count - 1
                    Dim name As String = orderedStatuses(j).ToUpper()
                    Dim brushColor As Brush = Brushes.Gray
                    If statusColors.ContainsKey(name) Then brushColor = statusColors(name)

                    g.FillEllipse(brushColor, startXLegend, legendY, circleSize, circleSize)
                    g.DrawEllipse(Pens.Black, startXLegend, legendY, circleSize, circleSize)
                    g.DrawString(legendItems(j), legendFont, Brushes.Black, _
                                 startXLegend + circleSize + 5, legendY - 1)
                    legendY += spacingY
                Next
            End Using
        End Using

        ' -------------------- Apply image --------------------
        form_secretary_piechart_display.Image = bmp

        form_secretary_lbl_number_of_category.Visible = True
        form_secretary_text_box_number_of_sentiment.Visible = True

        If isShowingPieChart = True Then
            form_secretary_piechart_display.Visible = True
            form_secretary_gb_overviewreport.Visible = False
        Else
            form_secretary_piechart_display.Visible = False
            form_secretary_gb_overviewreport.Visible = True
        End If

        ' ---------- Label text ----------
        If String.IsNullOrEmpty(selectedCategory) Then
            form_secretary_lbl_number_of_category.Text = "Total No. of Sentiments:"
        Else
            Dim cultureInfo As New Globalization.CultureInfo("en-US")
            Dim textInfo As Globalization.TextInfo = cultureInfo.TextInfo
            Dim categoryName As String = textInfo.ToTitleCase(selectedCategory.ToLower())
            If categoryName = "Others" Then
                form_secretary_lbl_number_of_category.Text = "Total No. of " & categoryName & ":"
            Else
                form_secretary_lbl_number_of_category.Text = "Total No. of " & categoryName & "s:"
            End If
        End If

        form_secretary_text_box_number_of_sentiment.Text = totalSum.ToString()
    End Sub

    Private isShowingPieChart As Boolean = False

    ' Data Summary Button
    Private Sub form_secretary_button_datasummary_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_secretary_button_datasummary.Click
        ' --- Toggle the display mode ---
        isShowingPieChart = Not isShowingPieChart

        ' --- Check if there is any data available ---
        Dim hasData As Boolean = (form_secretary_text_box_number_of_sentiment.Text <> "") AndAlso (Val(form_secretary_text_box_number_of_sentiment.Text) > 0)

        ' --- Update button icon (always toggle) ---
        If isShowingPieChart = True Then
            ' PIE CHART MODE
            form_secretary_button_datasummary.BackgroundImage = My.Resources.other_icons
            form_secretary_button_datasummary.BackgroundImageLayout = ImageLayout.Stretch
        Else
            ' DATA SUMMARY MODE
            form_secretary_button_datasummary.BackgroundImage = My.Resources.pie_removebg_preview
            form_secretary_button_datasummary.BackgroundImageLayout = ImageLayout.Stretch
        End If

        ' --- If there's no data, don't show anything ---
        If Not hasData Then
            form_secretary_piechart_display.Visible = False
            form_secretary_gb_overviewreport.Visible = False
            Exit Sub
        End If

        ' --- Otherwise, toggle visibility normally ---
        If isShowingPieChart = True Then
            ' PIE CHART MODE
            form_secretary_piechart_display.Visible = True
            form_secretary_gb_overviewreport.Visible = False
        Else
            ' DATA SUMMARY MODE
            form_secretary_piechart_display.Visible = False
            form_secretary_gb_overviewreport.Visible = True
        End If
    End Sub

    Private Sub SetReportVisibility()
        Dim totalSentiments As Integer
        Dim hasData As Boolean = Integer.TryParse(form_secretary_text_box_number_of_sentiment.Text, totalSentiments) AndAlso totalSentiments > 0

        If Not hasData Then
            ' No data: hide both
            form_secretary_piechart_display.Visible = False
            form_secretary_gb_overviewreport.Visible = False
            Exit Sub
        End If

        If isShowingPieChart = True Then
            ' PIE CHART MODE (default)
            form_secretary_piechart_display.Visible = True
            form_secretary_gb_overviewreport.Visible = False
        Else
            ' DATA SUMMARY MODE
            form_secretary_piechart_display.Visible = False
            form_secretary_gb_overviewreport.Visible = True
        End If
    End Sub

    Public Sub UpdateStatusCountLabels( _
        ByVal statusCounts As Dictionary(Of String, Integer), _
        ByVal totalSentiments As Integer, _
        ByVal selectedCategory As String)

        ' --- Reset ---
        form_secretary_label_submitted_no_display.Text = "0"
        form_secretary_label_submitted_percent_display.Text = "0.0%"
        form_secretary_label_acknowledged_no_display.Text = "0"
        form_secretary_label_acknowledged_percent_display.Text = "0.0%"
        form_secretary_label_approved_no_display.Text = "0"
        form_secretary_label_approved_percent_display.Text = "0.0%"
        form_secretary_label_processing_no_display.Text = "0"
        form_secretary_label_processing_percent_display.Text = "0.0%"
        form_secretary_label_onhold_no_display.Text = "0"
        form_secretary_label_onhold_percent_display.Text = "0.0%"
        form_secretary_label_redirected_no_display.Text = "0"
        form_secretary_label_redirected_percent_display.Text = "0.0%"
        form_secretary_label_resolved_no_display.Text = "0"
        form_secretary_label_resolved_percent_display.Text = "0.0%"
        form_secretary_label_denied_no_display.Text = "0"
        form_secretary_label_denied_percent_display.Text = "0.0%"

        ' --- No data check ---
        If totalSentiments = 0 OrElse statusCounts Is Nothing Then
            form_secretary_text_box_number_of_sentiment.Text = "0"
            form_secretary_piechart_display.Visible = False
            form_secretary_gb_overviewreport.Visible = False
            form_secretary_lbl_number_of_category.Visible = False
            form_secretary_text_box_number_of_sentiment.Visible = False
            Exit Sub
        End If

        ' --- Setup arrays ---
        Dim statusList As String() = {"SUBMITTED", "ACKNOWLEDGED", "APPROVED", "PROCESSING", _
                                      "ON HOLD", "REDIRECTED", "RESOLVED", "DENIED"}

        Dim statusCheckboxes As CheckBox() = {form_secretary_check_box_submitted, form_secretary_check_box_acknowledged, _
                                              form_secretary_check_box_status_approved, form_secretary_check_box_processing, _
                                              form_secretary_check_box_onhold, form_secretary_check_box_redirected, _
                                              form_secretary_check_box_resolved, form_secretary_check_box_denied}

        Dim numberLabels As Label() = {form_secretary_label_submitted_no_display, form_secretary_label_acknowledged_no_display, _
                                       form_secretary_label_approved_no_display, form_secretary_label_processing_no_display, _
                                       form_secretary_label_onhold_no_display, form_secretary_label_redirected_no_display, _
                                       form_secretary_label_resolved_no_display, form_secretary_label_denied_no_display}

        Dim percentLabels As Label() = {form_secretary_label_submitted_percent_display, form_secretary_label_acknowledged_percent_display, _
                                        form_secretary_label_approved_percent_display, form_secretary_label_processing_percent_display, _
                                        form_secretary_label_onhold_percent_display, form_secretary_label_redirected_percent_display, _
                                        form_secretary_label_resolved_percent_display, form_secretary_label_denied_percent_display}

        ' --- Check filters ---
        Dim anyStatusChecked As Boolean = False
        Dim j As Integer
        For j = 0 To statusCheckboxes.Length - 1
            If statusCheckboxes(j).Checked Then
                anyStatusChecked = True
                Exit For
            End If
        Next

        ' --- Compute checked total ---
        Dim checkedTotalCount As Integer = 0
        Dim i As Integer
        For i = 0 To statusList.Length - 1
            Dim cnt As Integer = 0
            If statusCounts.ContainsKey(statusList(i)) Then cnt = statusCounts(statusList(i))
            If Not anyStatusChecked OrElse statusCheckboxes(i).Checked Then
                checkedTotalCount += cnt
            End If
        Next

        ' --- Hide all if filtered result is 0 ---
        If checkedTotalCount = 0 Then
            form_secretary_text_box_number_of_sentiment.Text = "0"
            form_secretary_piechart_display.Visible = False
            form_secretary_gb_overviewreport.Visible = False
            form_secretary_lbl_number_of_category.Visible = False
            form_secretary_text_box_number_of_sentiment.Visible = False
            Exit Sub
        End If

        ' --- Normal display ---
        Dim percentageBase As Integer = IIf(anyStatusChecked, checkedTotalCount, totalSentiments)
        Dim chartStatusesFiltered As New List(Of String)
        Dim chartTotalsFiltered As New List(Of Integer)

        For i = 0 To statusList.Length - 1
            Dim cnt As Integer = 0
            If statusCounts.ContainsKey(statusList(i)) Then cnt = statusCounts(statusList(i))

            If anyStatusChecked AndAlso Not statusCheckboxes(i).Checked Then
                numberLabels(i).Text = "0"
                percentLabels(i).Text = "0.0%"
            Else
                numberLabels(i).Text = cnt.ToString()
                Dim p As Double = 0
                If percentageBase > 0 Then
                    p = (CDbl(cnt) / CDbl(percentageBase)) * 100.0
                End If
                percentLabels(i).Text = Format(p, "0.0") & "%"
                If cnt > 0 Then
                    chartStatusesFiltered.Add(statusList(i))
                    chartTotalsFiltered.Add(cnt)
                End If
            End If
        Next

        form_secretary_text_box_number_of_sentiment.Text = checkedTotalCount.ToString()

        Dim displayCategory As String
        If String.IsNullOrEmpty(selectedCategory) Then
            displayCategory = "Sentiments"
        Else
            Dim cultureInfo As New Globalization.CultureInfo("en-US")
            displayCategory = cultureInfo.TextInfo.ToTitleCase(selectedCategory.ToLower())
            If displayCategory <> "Others" Then displayCategory &= "s"
        End If

        form_secretary_lbl_number_of_category.Text = "Total No. of " & displayCategory & ":"

        form_secretary_lbl_number_of_category.Visible = True
        form_secretary_text_box_number_of_sentiment.Visible = True

        ' --- If new data appears after being empty, restore visibility based on current mode ---
        If Val(form_secretary_text_box_number_of_sentiment.Text) > 0 Then
            If isShowingPieChart = True Then
                form_secretary_piechart_display.Visible = True
                form_secretary_gb_overviewreport.Visible = False
                form_secretary_button_datasummary.BackgroundImage = My.Resources.other_icons
            Else
                form_secretary_piechart_display.Visible = False
                form_secretary_gb_overviewreport.Visible = True
                form_secretary_button_datasummary.BackgroundImage = My.Resources.pie_removebg_preview
            End If
            form_secretary_button_datasummary.BackgroundImageLayout = ImageLayout.Stretch
        End If

        ' --- Draw Pie Chart first ---
        DrawPieChart(chartStatusesFiltered, chartTotalsFiltered, selectedCategory)

        ' --- Then apply visibility based on mode ---
        If isShowingPieChart = True Then
            form_secretary_piechart_display.Visible = True
            form_secretary_gb_overviewreport.Visible = False
        Else
            form_secretary_piechart_display.Visible = False
            form_secretary_gb_overviewreport.Visible = True
        End If

        ' --- Draw Pie Chart ---
        DrawPieChart(chartStatusesFiltered, chartTotalsFiltered, selectedCategory)
    End Sub

    Public Function GetReportStats() As TambayanNgTinigDataSet
        Dim ds As New TambayanNgTinigDataSet()
        Dim whereClauses As New List(Of String)
        Dim dateRangeString As String = ""
        Dim totalSentiments As Integer = 0
        Dim reportTypeString As String = ""
        Dim statusFilterString As String = ""

        Try
            connectMe()
            Dim cultureInfo As New System.Globalization.CultureInfo("en-US")

            ' ----------------------------
            ' CATEGORY FILTER (Tab)
            ' ----------------------------
            reportTypeString = form_secretary_tabcontrol.SelectedTab.Text
            Dim dbCategoryFilter As String = ""
            Select Case form_secretary_tabcontrol.SelectedIndex
                Case 1 : dbCategoryFilter = "COMPLAINT"
                Case 2 : dbCategoryFilter = "FEEDBACK"
                Case 3 : dbCategoryFilter = "SUGGESTION"
                Case 4 : dbCategoryFilter = "OTHERS"
                Case Else : dbCategoryFilter = ""
            End Select

            If dbCategoryFilter <> "" Then
                whereClauses.Add("s.category = '" & dbCategoryFilter & "'")
            End If

            ' ----------------------------
            ' DATE FILTERS
            ' ----------------------------
            Dim selectedYear As String = form_secretary_cb_year.Text
            Dim selectedMonth As String = form_secretary_cb_month.Text
            Dim hasYearFilter As Boolean = (selectedYear <> "-ALL YEARS-")
            Dim hasMonthFilter As Boolean = (selectedMonth <> "-ALL MONTHS-")

            If hasYearFilter AndAlso hasMonthFilter Then
                dateRangeString = selectedMonth & " of " & selectedYear
            ElseIf hasYearFilter Then
                dateRangeString = "Year " & selectedYear
            Else
                dateRangeString = "All Time"
            End If

            If hasYearFilter Then
                whereClauses.Add("YEAR(s.date) = " & selectedYear)
            End If

            If hasMonthFilter AndAlso selectedMonth <> "-ALL MONTHS-" Then
                Dim monthNum As Integer = DateTime.ParseExact(selectedMonth, "MMMM", cultureInfo, _
                    Globalization.DateTimeStyles.AllowWhiteSpaces Or Globalization.DateTimeStyles.AssumeLocal).Month
                whereClauses.Add("MONTH(s.date) = " & monthNum)
            End If

            ' ----------------------------
            ' STATUS FILTERS (Checkboxes)
            ' ----------------------------
            Dim statusCheckboxes As New Dictionary(Of String, CheckBox)
            statusCheckboxes.Add("SUBMITTED", form_secretary_check_box_submitted)
            statusCheckboxes.Add("ACKNOWLEDGED", form_secretary_check_box_acknowledged)
            statusCheckboxes.Add("APPROVED", form_secretary_check_box_status_approved)
            statusCheckboxes.Add("PROCESSING", form_secretary_check_box_processing)
            statusCheckboxes.Add("ON HOLD", form_secretary_check_box_onhold)
            statusCheckboxes.Add("REDIRECTED", form_secretary_check_box_redirected)
            statusCheckboxes.Add("RESOLVED", form_secretary_check_box_resolved)
            statusCheckboxes.Add("DENIED", form_secretary_check_box_denied)

            Dim checkedStatusSqlList As New List(Of String)
            Dim checkedStatusDisplay As New List(Of String)
            Dim totalChecked As Integer = 0

            Dim kvp As KeyValuePair(Of String, CheckBox)
            For Each kvp In statusCheckboxes
                If kvp.Value.Checked Then
                    totalChecked += 1
                    checkedStatusSqlList.Add("'" & kvp.Key & "'")
                    checkedStatusDisplay.Add(cultureInfo.TextInfo.ToTitleCase(kvp.Key.ToLower()))
                End If
            Next

            If totalChecked = 0 OrElse totalChecked = statusCheckboxes.Count Then
                statusFilterString = "All Statuses"
            ElseIf totalChecked = 1 Then
                statusFilterString = checkedStatusDisplay(0)
            Else
                Dim lastStatus As String = checkedStatusDisplay(checkedStatusDisplay.Count - 1)
                checkedStatusDisplay.RemoveAt(checkedStatusDisplay.Count - 1)
                statusFilterString = String.Join(", ", checkedStatusDisplay.ToArray()) & " and " & lastStatus
            End If

            ' ----------------------------
            ' WHERE CLAUSE (includes ON HOLD fix)
            ' ----------------------------
            If checkedStatusSqlList.Count > 0 AndAlso checkedStatusSqlList.Count < statusCheckboxes.Count Then
                Dim hasOnHold As Boolean = statusCheckboxes("ON HOLD").Checked

                If hasOnHold AndAlso checkedStatusSqlList.Count = 1 Then
                    ' ✅ Only ON HOLD selected
                    whereClauses.Add("s.on_hold = 1")
                ElseIf hasOnHold Then
                    ' ✅ ON HOLD + others
                    whereClauses.Add("(s.on_hold = 1 OR s.status IN (" & String.Join(", ", checkedStatusSqlList.ToArray()) & "))")
                Else
                    ' Normal case
                    whereClauses.Add("s.status IN (" & String.Join(", ", checkedStatusSqlList.ToArray()) & ")")
                End If
            End If

            Dim baseWhereClause As String = ""
            If whereClauses.Count > 0 Then
                baseWhereClause = " WHERE " & String.Join(" AND ", whereClauses.ToArray())
            End If

            ' ----------------------------
            ' STATUS COLUMN MAPPING (includes ON HOLD)
            ' ----------------------------
            Dim statusColumnMapping As New Dictionary(Of String, String)
            statusColumnMapping.Add("SUBMITTED", "submitted_total_n_perc")
            statusColumnMapping.Add("ACKNOWLEDGED", "acknowledged_total_n_perc")
            statusColumnMapping.Add("APPROVED", "approved_total_n_perc")
            statusColumnMapping.Add("PROCESSING", "processing_total_n_perc")
            statusColumnMapping.Add("ON HOLD", "onhold_total_n_perc") ' ✅ fixed key spacing
            statusColumnMapping.Add("REDIRECTED", "redirected_total_n_perc")
            statusColumnMapping.Add("RESOLVED", "resolved_total_n_perc")
            statusColumnMapping.Add("DENIED", "denied_total_n_perc")

            Dim allStatuses(statusColumnMapping.Count - 1) As String
            statusColumnMapping.Keys.CopyTo(allStatuses, 0)

            ' ----------------------------
            ' STATUS COUNTS
            ' ----------------------------
            Dim statusCounts As New Dictionary(Of String, Integer)
            Dim sKey As String
            For Each sKey In allStatuses
                statusCounts.Add(sKey, 0)
            Next

            ' ✅ Updated query: if a sentiment has on_hold = 1, treat it as "ON HOLD"
            Dim countQuery As String = _
                "SELECT " & _
                "CASE WHEN s.on_hold = 1 THEN 'ON HOLD' ELSE s.status END AS effective_status, " & _
                "COUNT(s.id) AS cnt " & _
                "FROM sentiment_tbl s " & baseWhereClause & " " & _
                "GROUP BY effective_status"

            Dim dtCounts As New DataTable()
            Using cmdCount As New Odbc.OdbcCommand(countQuery, con)
                Using daCount As New Odbc.OdbcDataAdapter(cmdCount)
                    daCount.Fill(dtCounts)
                End Using
            End Using

            Dim row As DataRow
            For Each row In dtCounts.Rows
                Dim statusKey As String = row("effective_status").ToString().ToUpper()
                Dim cnt As Integer = Convert.ToInt32(row("cnt"))

                ' Make sure the key exists and add the count
                If statusCounts.ContainsKey(statusKey) Then
                    statusCounts(statusKey) += cnt
                End If
            Next

            ' ✅ Compute total sentiments
            totalSentiments = 0
            Dim kvpp As KeyValuePair(Of String, Integer)
            For Each kvpp In statusCounts
                totalSentiments += kvpp.Value
            Next

            ' ----------------------------
            ' SUMMARY TABLE
            ' ----------------------------
            ds.ReportSummary.Clear()
            Dim summaryRow As DataRow = ds.ReportSummary.NewRow()
            For Each sKey In allStatuses
                Dim countVal As Integer = statusCounts(sKey)
                Dim columnKey As String = statusColumnMapping(sKey)
                Dim percentage As Double = 0.0
                If totalSentiments > 0 Then
                    percentage = (CDbl(countVal) / CDbl(totalSentiments)) * 100.0
                End If
                summaryRow(columnKey) = "Total of: " & countVal & " (" & percentage.ToString("F2") & "%)"
            Next
            summaryRow("total_sentiments") = totalSentiments
            ds.ReportSummary.Rows.Add(summaryRow)

            ' ----------------------------
            ' DETAILS TABLE (Report Header)
            ' ----------------------------
            ds.ReportDetails.Clear()
            Dim drDetail As DataRow = ds.ReportDetails.NewRow()
            drDetail("ReportType") = reportTypeString
            drDetail("DateRange") = dateRangeString
            drDetail("StatusFilter") = statusFilterString
            ds.ReportDetails.Rows.Add(drDetail)

            ' ----------------------------
            ' DETAILED LIST
            ' ----------------------------
            ds.ReportDetailedList.Clear()

            Dim detailQuery As String = _
                "SELECT " & _
                "s.ref_num, " & _
                "DATE_FORMAT(s.date, '%m-%d-%Y') AS date, " & _
                "s.subject, " & _
                "CASE WHEN s.on_hold = 1 THEN 'ON HOLD' ELSE s.status END AS status, " & _
                "COALESCE((SELECT DATE_FORMAT(MAX(l.change_date), '%m-%d-%Y') " & _
                "FROM sentiment_logs_tbl l WHERE l.sentiment_id = s.id), 'N/A') AS last_updated " & _
                "FROM sentiment_tbl s " & baseWhereClause & " " & _
                "ORDER BY s.date DESC"

            Using cmdDetail As New Odbc.OdbcCommand(detailQuery, con)
                Using daDetail As New Odbc.OdbcDataAdapter(cmdDetail)
                    daDetail.Fill(ds.ReportDetailedList)
                End Using
            End Using

            ' ----------------------------
            ' ACCOUNT INFO (Footer)
            ' ----------------------------
            Try
                ds.accounts_tbl.Clear()
                If Me.UserID > 0 Then
                    Dim accQuery As String = _
                        "SELECT uid, first_name, middle_name, last_name, account_type FROM accounts_tbl WHERE uid = ?"

                    Using cmdAcc As New Odbc.OdbcCommand(accQuery, con)
                        cmdAcc.Parameters.AddWithValue("?", Me.UserID)
                        Using daAcc As New Odbc.OdbcDataAdapter(cmdAcc)
                            daAcc.Fill(ds.accounts_tbl)
                        End Using
                    End Using

                    If ds.accounts_tbl.Rows.Count > 0 Then
                        Dim aar As DataRow
                        For Each aar In ds.accounts_tbl.Rows
                            Dim f As String = If(IsDBNull(aar("first_name")), "", aar("first_name").ToString())
                            Dim m As String = If(IsDBNull(aar("middle_name")), "", aar("middle_name").ToString())
                            Dim l As String = If(IsDBNull(aar("last_name")), "", aar("last_name").ToString())
                            Dim mid As String = If(m.Trim() = "", "", m & " ")
                            Dim fullName As String = (f & " " & mid & l).Replace("  ", " ").Trim()

                            Dim acctType As String = If(IsDBNull(aar("account_type")), "", aar("account_type").ToString().ToUpper())
                            Select Case acctType
                                Case "SECRETARY" : fullName = "Sec. " & fullName
                                Case "CAPTAIN" : fullName = "Cap. " & fullName
                                Case "ADMIN" : fullName = "Admin " & fullName
                            End Select
                            aar("FullName") = fullName
                        Next
                    End If
                End If
            Catch exAcc As Exception
                ' ignore
            End Try

            Return ds

        Catch ex As Exception
            MessageBox.Show("Error generating report data: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try
    End Function

    '==================================================== My Profile ========================================================================================='
    Private Sub form_secretary_button_myprofie_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_secretary_button_myprofie.Click
        ' Toggle visibility of the menu group box
        If form_secretary_MYGB_myprofile_menu.Visible = False Then
            form_secretary_MYGB_myprofile_menu.Visible = True
            form_secretary_MYGB_myprofile_menu.BringToFront()
        Else
            form_secretary_MYGB_myprofile_menu.Visible = False
        End If
    End Sub

    Private Sub form_secretary_MYGB_myprofile_menu_BTN_myprofile_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_secretary_MYGB_myprofile_menu_BTN_myprofile.Click
        ' Create a new instance of the profile form and pass the current form + user ID
        Dim profileForm As New form_myprofile(Me, Me.UserID)

        ' Show the profile form
        profileForm.Show()

        ' Hide the current Secretary form
        Me.Hide()

        'hide back the menu
        form_secretary_MYGB_myprofile_menu.Visible = False
    End Sub

    ' ==============================================================
    ' LOGOUT BUTTON CLICK - SECRETARY
    ' ==============================================================
    Private Sub form_secretary_MYGB_myprofile_menu_BTN_logout_Click( _
        ByVal sender As System.Object, ByVal e As System.EventArgs) _
        Handles form_secretary_MYGB_myprofile_menu_BTN_logout.Click

        Dim result As DialogResult = MessageBox.Show( _
            "Are you sure you want to logout?", _
            "Confirm Logout", _
            MessageBoxButtons.YesNo, _
            MessageBoxIcon.Question)

        If result = DialogResult.No Then
            Exit Sub
        End If

        ' --------------------------------------------------------------
        ' Update log_out_time
        ' --------------------------------------------------------------
        If Me._logId > 0 Then
            Try
                connectMe()
                Dim sqlQuery As String = _
                    "UPDATE accounts_logs_tbl SET log_out_time = NOW() WHERE id = ?"
                Using cmd As New Odbc.OdbcCommand(sqlQuery, con)
                    cmd.Parameters.AddWithValue("?", Me._logId)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                MessageBox.Show("An error occurred during logout: " & ex.Message, _
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If Not con Is Nothing AndAlso con.State = ConnectionState.Open Then
                    con.Close()
                End If
            End Try
        End If

        ' --------------------------------------------------------------
        ' Show Login Form and Close Current
        ' --------------------------------------------------------------
        Dim loginFormRef As form_login = Me.LoginForm
        If Not loginFormRef Is Nothing Then
            loginFormRef.Show()
            loginFormRef.ClearLoginFormFields()
            loginFormRef.form_login_tb_username.Focus()
        End If

        Me.Close()


    End Sub

    ' ==============================================================
    ' AUTO UPDATE LOG_OUT_TIME ON FORM CLOSED (Alt+F4 / crash)
    ' ==============================================================
    Private Sub form_secretary_FormClosed( _
        ByVal sender As Object, _
        ByVal e As FormClosedEventArgs) Handles Me.FormClosed

        Try
            If Me._logId > 0 Then
                connectMe()
                Dim sqlQuery As String = _
                    "UPDATE accounts_logs_tbl SET log_out_time = NOW() " & _
                    "WHERE id = ? AND log_out_time = '0000-00-00 00:00:00'"
                Using cmd As New Odbc.OdbcCommand(sqlQuery, con)
                    cmd.Parameters.AddWithValue("?", Me._logId)
                    cmd.ExecuteNonQuery()
                End Using
            End If
        Catch
            ' Silent fail (PC shutdown or lost DB connection)
        Finally
            If Not con Is Nothing AndAlso con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try
    End Sub

    Private Sub form_secretary_MYGB_myprofile_menu_BTN_myactivitylogs_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_secretary_MYGB_myprofile_menu_BTN_myactivitylogs.Click
        Dim sentimentFormLogs As New form_sentiment_logs_view(Me.UserID, Me)
        sentimentFormLogs.Show()
        Me.Hide()
        form_secretary_MYGB_myprofile_menu.Visible = False
    End Sub









    Public Sub SearchMessagesByDateRange()
        Try
            connectMe()

            ' Identify current category tab
            Dim selectedTabName As String = form_secretary_tabcontrol.SelectedTab.Name
            Dim targetPanel As Panel = Nothing

            Select Case selectedTabName
                Case "form_secretary_tabcontrol_all_sentiments"
                    targetPanel = form_secretary_all_message_panel
                Case "form_secretary_tabcontrol_complaints"
                    targetPanel = form_secretary_complaints_message_panel
                Case "form_secretary_tabcontrol_feedbacks"
                    targetPanel = form_secretary_feedbacks_message_panel
                Case "form_secretary_tabcontrol_suggestions"
                    targetPanel = form_secretary_suggestions_message_panel
                Case "form_secretary_tabcontrol_others"
                    targetPanel = form_secretary_others_message_panel
            End Select

            If targetPanel Is Nothing Then Return

            ' ========================= BASE QUERY =========================
            Dim query As String = "SELECT id, name, subject, date, status, category, on_hold FROM sentiment_tbl WHERE 1=1 "
            Dim parameters As New List(Of Object)()

            ' --------------------- CATEGORY FILTER ------------------------
            Dim category As String = GetCurrentCategory()
            If Not String.IsNullOrEmpty(category) Then
                query &= " AND LOWER(category) = ?"
                parameters.Add(category.ToLower())
            End If

            ' --------------------- DATE RANGE FILTER ----------------------
            Dim startDate As Date = form_secretary_dtp_start.Value.Date
            Dim endDate As Date = form_secretary_dtp_end.Value.Date.AddDays(1).AddSeconds(-1)
            query &= " AND date BETWEEN ? AND ?"
            parameters.Add(startDate)
            parameters.Add(endDate)

            ' --------------------- SEARCH FILTER --------------------------
            Dim searchText As String = form_secretary_txt_search.Text.Trim().ToLower()
            If Not String.IsNullOrEmpty(searchText) Then
                query &= " AND (LOWER(name) LIKE ? OR LOWER(subject) LIKE ? OR LOWER(status) LIKE ? OR LOWER(category) LIKE ?)"
                Dim sPattern As String = "%" & searchText & "%"
                parameters.Add(sPattern)
                parameters.Add(sPattern)
                parameters.Add(sPattern)
                parameters.Add(sPattern)
            End If

            ' --------------------- STATUS FILTERS --------------------------
            Dim selectedStatuses As New List(Of String)()
            If form_secretary_check_box_submitted.Checked Then selectedStatuses.Add("SUBMITTED")
            If form_secretary_check_box_acknowledged.Checked Then selectedStatuses.Add("ACKNOWLEDGED")
            If form_secretary_check_box_status_approved.Checked Then selectedStatuses.Add("APPROVED")
            If form_secretary_check_box_processing.Checked Then selectedStatuses.Add("PROCESSING")
            If form_secretary_check_box_onhold.Checked Then selectedStatuses.Add("ON HOLD")
            If form_secretary_check_box_redirected.Checked Then selectedStatuses.Add("REDIRECTED")
            If form_secretary_check_box_resolved.Checked Then selectedStatuses.Add("RESOLVED")
            If form_secretary_check_box_denied.Checked Then selectedStatuses.Add("DENIED")

            If selectedStatuses.Count > 0 Then
                query &= " AND ("
                Dim parts As New List(Of String)()
                For Each st As String In selectedStatuses
                    If st = "ON HOLD" Then
                        parts.Add("on_hold = 1")
                    Else
                        parts.Add("(status = ? AND on_hold = 0)")
                        parameters.Add(st)
                    End If
                Next
                query &= String.Join(" OR ", parts.ToArray()) & ")"
            End If

            ' --------------------- SORTING LOGIC --------------------------
            If form_secretary_check_box_onhold.Checked Then
                query &= " ORDER BY on_hold DESC, date DESC"
            Else
                query &= " ORDER BY date DESC"
            End If

            ' ===================== EXECUTION =====================
            Using cmd As New Odbc.OdbcCommand(query, con)
                For Each p As Object In parameters
                    cmd.Parameters.AddWithValue("?", p)
                Next

                Using reader As Odbc.OdbcDataReader = cmd.ExecuteReader()

                    ' --- Stop layout and clear old results ---
                    targetPanel.SuspendLayout()
                    targetPanel.AutoScroll = False
                    targetPanel.Visible = False

                    For Each c As Control In targetPanel.Controls
                        c.Dispose()
                    Next
                    targetPanel.Controls.Clear()

                    ' --- Add new filtered results ---
                    Do While reader.Read()
                        Dim msgRow As New MessageRowControl()

                        msgRow.MessageId = CInt(reader("id"))
                        msgRow.SenderName = reader("name").ToString()
                        msgRow.subjectPreview = reader("subject").ToString()
                        msgRow.subjectDate = CDate(reader("date"))

                        Dim realStatus As String
                        If Not IsDBNull(reader("on_hold")) AndAlso CInt(reader("on_hold")) = 1 Then
                            realStatus = "ON HOLD"
                        Else
                            realStatus = reader("status").ToString()
                        End If

                        msgRow.subjectStatus = realStatus
                        msgRow.subjectCategory = reader("category").ToString()
                        msgRow.IsOnHold = (Not IsDBNull(reader("on_hold")) AndAlso CInt(reader("on_hold")) = 1)

                        msgRow.Dock = DockStyle.Top
                        AddHandler msgRow.Click, AddressOf MessageRow_Click
                        targetPanel.Controls.Add(msgRow)
                        targetPanel.Controls.SetChildIndex(msgRow, 0)
                    Loop

                    ' --- Restore layout ---
                    targetPanel.ResumeLayout()
                    targetPanel.Visible = True
                    targetPanel.AutoScroll = True
                    targetPanel.Refresh()
                    Application.DoEvents()
                    targetPanel.AutoScrollPosition = New Point(0, 0)
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading DTP search results: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try
    End Sub


    Public Sub UpdatePieChartAndTotalCount_ByDTP()
        Try
            connectMe()

            Dim selectedCategory As String = GetCurrentCategory()
            Dim query As String = "SELECT status, on_hold, COUNT(*) AS Total FROM sentiment_tbl WHERE 1=1 "
            Dim parameters As New List(Of Object)()

            ' ------------------- CATEGORY FILTER -------------------
            If Not String.IsNullOrEmpty(selectedCategory) AndAlso selectedCategory <> "All Sentiments" Then
                query &= " AND category = ?"
                parameters.Add(selectedCategory)
            End If

            ' ------------------- DATE RANGE FILTER -------------------
            Dim startDate As Date = form_secretary_dtp_start.Value.Date
            Dim endDate As Date = form_secretary_dtp_end.Value.Date.AddDays(1).AddSeconds(-1)
            query &= " AND date BETWEEN ? AND ?"
            parameters.Add(startDate)
            parameters.Add(endDate)

            ' ------------------- EXECUTE QUERY -------------------
            query &= " GROUP BY status, on_hold"

            Dim statusCounts As New Dictionary(Of String, Integer)()
            Dim totalSentiments As Integer = 0

            Using cmd As New Odbc.OdbcCommand(query, con)
                For Each p As Object In parameters
                    cmd.Parameters.AddWithValue("?", p)
                Next

                Using reader As Odbc.OdbcDataReader = cmd.ExecuteReader()
                    Do While reader.Read()
                        Dim s As String = reader("status").ToString()
                        Dim onHold As Boolean = (Not IsDBNull(reader("on_hold")) AndAlso CInt(reader("on_hold")) = 1)
                        Dim count As Integer = CInt(reader("Total"))

                        ' Treat ON HOLD separately
                        Dim key As String
                        If onHold Then
                            key = "ON HOLD"
                        Else
                            key = s.ToUpper()
                        End If

                        ' Add or update count
                        If statusCounts.ContainsKey(key) Then
                            statusCounts(key) += count
                        Else
                            statusCounts.Add(key, count)
                        End If

                        totalSentiments += count
                    Loop
                End Using
            End Using

            ' ------------------- UPDATE DISPLAY -------------------
            UpdateStatusCountLabels(statusCounts, totalSentiments, selectedCategory)

        Catch ex As Exception
            MessageBox.Show("Error updating pie chart (DTP filter): " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try
    End Sub

    Public Function GetReportStats_Dtp() As TambayanNgTinigDataSet
        Dim ds As New TambayanNgTinigDataSet()
        Dim whereClauses As New List(Of String)
        Dim dateRangeString As String = ""
        Dim totalSentiments As Integer = 0
        Dim reportTypeString As String = ""
        Dim statusFilterString As String = ""

        Try
            connectMe()
            Dim cultureInfo As New System.Globalization.CultureInfo("en-US")

            ' ---------------------------- CATEGORY FILTER ----------------------------
            reportTypeString = form_secretary_tabcontrol.SelectedTab.Text
            Dim dbCategoryFilter As String = ""

            Select Case form_secretary_tabcontrol.SelectedIndex
                Case 1 : dbCategoryFilter = "COMPLAINT"
                Case 2 : dbCategoryFilter = "FEEDBACK"
                Case 3 : dbCategoryFilter = "SUGGESTION"
                Case 4 : dbCategoryFilter = "OTHERS"
                Case Else : dbCategoryFilter = ""
            End Select

            If dbCategoryFilter <> "" Then
                whereClauses.Add("s.category = '" & dbCategoryFilter & "'")
            End If

            ' ---------------------------- DATE RANGE FILTER ----------------------------
            Dim startDate As Date = form_secretary_dtp_start.Value.Date
            Dim endDate As Date = form_secretary_dtp_end.Value.Date.AddDays(1).AddSeconds(-1)

            dateRangeString = "From " & startDate.ToString("MMMM dd, yyyy") & " to " & endDate.ToString("MMMM dd, yyyy")
            whereClauses.Add("s.date BETWEEN '" & startDate.ToString("yyyy-MM-dd HH:mm:ss") & "' AND '" & endDate.ToString("yyyy-MM-dd HH:mm:ss") & "'")

            ' ---------------------------- STATUS FILTERS ----------------------------
            ' ---------------------------- STATUS FILTERS ----------------------------
            Dim checkedStatuses As New List(Of String)
            Dim checkedStatusDisplay As New List(Of String)

            If form_secretary_check_box_submitted.Checked Then
                checkedStatuses.Add("'SUBMITTED'")
                checkedStatusDisplay.Add("SUBMITTED")
            End If
            If form_secretary_check_box_acknowledged.Checked Then
                checkedStatuses.Add("'ACKNOWLEDGED'")
                checkedStatusDisplay.Add("ACKNOWLEDGED")
            End If
            If form_secretary_check_box_status_approved.Checked Then
                checkedStatuses.Add("'APPROVED'")
                checkedStatusDisplay.Add("APPROVED")
            End If
            If form_secretary_check_box_processing.Checked Then
                checkedStatuses.Add("'PROCESSING'")
                checkedStatusDisplay.Add("PROCESSING")
            End If
            If form_secretary_check_box_onhold.Checked Then
                checkedStatuses.Add("'ON HOLD'")
                checkedStatusDisplay.Add("ON HOLD")
            End If
            If form_secretary_check_box_redirected.Checked Then
                checkedStatuses.Add("'REDIRECTED'")
                checkedStatusDisplay.Add("REDIRECTED")
            End If
            If form_secretary_check_box_resolved.Checked Then
                checkedStatuses.Add("'RESOLVED'")
                checkedStatusDisplay.Add("RESOLVED")
            End If
            If form_secretary_check_box_denied.Checked Then
                checkedStatuses.Add("'DENIED'")
                checkedStatusDisplay.Add("DENIED")
            End If

            If checkedStatuses.Count > 0 Then
                ' Build WHERE clause for selected statuses
                Dim statusWhere As New List(Of String)
                For Each s As String In checkedStatusDisplay
                    If s = "ON HOLD" Then
                        statusWhere.Add("s.on_hold = 1")
                    Else
                        statusWhere.Add("s.status = '" & s & "'")
                    End If
                Next
                whereClauses.Add("(" & String.Join(" OR ", statusWhere.ToArray()) & ")")
            Else
                ' No statuses selected → treat as ALL statuses
                ' Do nothing here; let SQL return all
            End If


            ' ---------------------------- BUILD BASE WHERE CLAUSE ----------------------------
            Dim baseWhereClause As String = ""
            If whereClauses.Count > 0 Then
                baseWhereClause = " WHERE " & String.Join(" AND ", whereClauses.ToArray())
            End If


            ' ---------------------------- STATUS COUNTS ----------------------------
            Dim statusCounts As New Dictionary(Of String, Integer)
            statusCounts.Add("SUBMITTED", 0)
            statusCounts.Add("ACKNOWLEDGED", 0)
            statusCounts.Add("APPROVED", 0)
            statusCounts.Add("PROCESSING", 0)
            statusCounts.Add("ON HOLD", 0)
            statusCounts.Add("REDIRECTED", 0)
            statusCounts.Add("RESOLVED", 0)
            statusCounts.Add("DENIED", 0)

            Dim countQuery As String = _
                "SELECT CASE WHEN s.on_hold = 1 THEN 'ON HOLD' ELSE s.status END AS effective_status, " & _
                "COUNT(s.id) AS cnt FROM sentiment_tbl s " & baseWhereClause & " GROUP BY effective_status"

            Dim dtCounts As New DataTable()
            Using cmdCount As New Odbc.OdbcCommand(countQuery, con)
                Using daCount As New Odbc.OdbcDataAdapter(cmdCount)
                    daCount.Fill(dtCounts)
                End Using
            End Using

            For Each row As DataRow In dtCounts.Rows
                Dim statusKey As String = row("effective_status").ToString().ToUpper()
                Dim cnt As Integer = Convert.ToInt32(row("cnt"))
                If statusCounts.ContainsKey(statusKey) Then statusCounts(statusKey) += cnt
            Next

            totalSentiments = 0
            For Each kvp As KeyValuePair(Of String, Integer) In statusCounts
                totalSentiments += kvp.Value
            Next

            ' ---------------------------- SUMMARY TABLE ----------------------------
            ds.ReportSummary.Clear()
            Dim summaryRow As DataRow = ds.ReportSummary.NewRow()

            For Each sKey As String In statusCounts.Keys
                Dim countVal As Integer = statusCounts(sKey)
                Dim percentage As Double = 0
                If totalSentiments > 0 Then
                    percentage = (CDbl(countVal) / CDbl(totalSentiments)) * 100.0
                End If
                summaryRow(sKey.ToLower().Replace(" ", "") & "_total_n_perc") = _
                    "Total of: " & countVal & " (" & percentage.ToString("F2") & "%)"
            Next

            summaryRow("total_sentiments") = totalSentiments
            ds.ReportSummary.Rows.Add(summaryRow)

            ' ---------------------------- DETAILS TABLE ----------------------------
            ds.ReportDetails.Clear()
            Dim drDetail As DataRow = ds.ReportDetails.NewRow()
            drDetail("ReportType") = reportTypeString
            drDetail("DateRange") = dateRangeString
            drDetail("StatusFilter") = String.Join(", ", checkedStatusDisplay.ToArray()) ' <-- set before adding
            ds.ReportDetails.Rows.Add(drDetail)  ' <-- now add the row
            If checkedStatusDisplay.Count > 0 Then
                drDetail("StatusFilter") = String.Join(", ", checkedStatusDisplay.ToArray())
            Else
                drDetail("StatusFilter") = "All Status"
            End If

            ' ---------------------------- DETAILED LIST ----------------------------
            ds.ReportDetailedList.Clear()
            Dim detailQuery As String = _
                "SELECT s.ref_num, DATE_FORMAT(s.date, '%m-%d-%Y') AS date, s.subject, " & _
                "CASE WHEN s.on_hold = 1 THEN 'ON HOLD' ELSE s.status END AS status, " & _
                "COALESCE((SELECT DATE_FORMAT(MAX(l.change_date), '%m-%d-%Y') " & _
                "FROM sentiment_logs_tbl l WHERE l.sentiment_id = s.id), 'N/A') AS last_updated " & _
                "FROM sentiment_tbl s " & baseWhereClause & " ORDER BY s.date DESC"

            Using cmdDetail As New Odbc.OdbcCommand(detailQuery, con)
                Using daDetail As New Odbc.OdbcDataAdapter(cmdDetail)
                    daDetail.Fill(ds.ReportDetailedList)
                End Using
            End Using

            ' ---------------------------- ACCOUNT INFO ----------------------------
            ds.accounts_tbl.Clear()
            If Me.UserID > 0 Then
                Dim accQuery As String = "SELECT uid, first_name, middle_name, last_name, account_type FROM accounts_tbl WHERE uid = ?"
                Using cmdAcc As New Odbc.OdbcCommand(accQuery, con)
                    cmdAcc.Parameters.AddWithValue("?", Me.UserID)
                    Using daAcc As New Odbc.OdbcDataAdapter(cmdAcc)
                        daAcc.Fill(ds.accounts_tbl)
                    End Using
                End Using
            End If

            Return ds

        Catch ex As Exception
            MessageBox.Show("Error generating report data: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try
    End Function

    ' ==============================================
    ' FORM SECRETARY: DateTimePicker Robust Handling with Validation
    ' ==============================================

    Private Const MinDateAllowed As Date = #1/1/2025#
    Private ReadOnly MaxDateAllowed As Date = Date.Today

    Private isUpdatingDate As Boolean = False
    Private isUserEditing As Boolean = False

    ' -------------------------------
    ' START DateTimePicker Handlers
    ' -------------------------------
    Private Sub form_secretary_dtp_start_DropDown(ByVal sender As Object, ByVal e As EventArgs) Handles form_secretary_dtp_start.DropDown
        isUserEditing = True
    End Sub

    Private Sub form_secretary_dtp_start_CloseUp(ByVal sender As Object, ByVal e As EventArgs) Handles form_secretary_dtp_start.CloseUp
        isUserEditing = False
        ValidateAndUpdateDateRange()
    End Sub

    Private Sub form_secretary_dtp_start_Validated(ByVal sender As Object, ByVal e As EventArgs) Handles form_secretary_dtp_start.Validated
        If Not isUserEditing Then ValidateAndUpdateDateRange()
    End Sub

    Private Sub form_secretary_dtp_start_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles form_secretary_dtp_start.KeyDown
        If e.KeyCode = Keys.Left Or e.KeyCode = Keys.Right Then e.SuppressKeyPress = isUserEditing
    End Sub

    ' -------------------------------
    ' END DateTimePicker Handlers
    ' -------------------------------
    Private Sub form_secretary_dtp_end_DropDown1(ByVal sender As Object, ByVal e As EventArgs) Handles form_secretary_dtp_end.DropDown
        isUserEditing = True
    End Sub

    Private Sub form_secretary_dtp_end_CloseUp1(ByVal sender As Object, ByVal e As EventArgs) Handles form_secretary_dtp_end.CloseUp
        isUserEditing = False
        ValidateAndUpdateDateRange()
    End Sub

    Private Sub form_secretary_dtp_end_Validated1(ByVal sender As Object, ByVal e As EventArgs) Handles form_secretary_dtp_end.Validated
        If Not isUserEditing Then ValidateAndUpdateDateRange()
    End Sub

    Private Sub form_secretary_dtp_end_KeyDown1(ByVal sender As Object, ByVal e As KeyEventArgs) Handles form_secretary_dtp_end.KeyDown
        If e.KeyCode = Keys.Left Or e.KeyCode = Keys.Right Then e.SuppressKeyPress = isUserEditing
    End Sub

    ' -------------------------------
    ' DATE VALIDATION + UPDATE LOGIC
    ' -------------------------------
    Private Sub ValidateAndUpdateDateRange()
        If isUpdatingDate Then Exit Sub
        isUpdatingDate = True
        Try
            Dim startDate As Date = form_secretary_dtp_start.Value
            Dim endDate As Date = form_secretary_dtp_end.Value
            Dim resetRequired As Boolean = False
            Dim message As String = ""

            ' Validation rules
            If startDate < MinDateAllowed Then
                resetRequired = True
                message &= "Start date cannot be earlier than {MinDateAllowed.ToShortDateString()}." & vbCrLf
            End If



            If startDate > endDate Then
                resetRequired = True
                message &= "Start date cannot be after End date." & vbCrLf
            End If

            ' Reset defaults if invalid
            If resetRequired Then
                MessageBox.Show(message, "Invalid Date Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                form_secretary_dtp_start.Value = New Date(Date.Today.Year, Date.Today.Month, 1)
                form_secretary_dtp_end.Value = Date.Today
            End If

            ' Update charts/messages
            SearchMessagesByDateRange()
            UpdatePieChartAndTotalCount_ByDTP()
        Finally
            isUpdatingDate = False
        End Try
    End Sub

    ' -------------------------------
    ' INSTANT PRINT REPORT HANDLER
    ' -------------------------------
    Private Sub form_secretary_button_printreportsummary_Click(ByVal sender As Object, ByVal e As EventArgs) Handles form_secretary_button_printreportsummary.Click
        Try
            ValidateAndUpdateDateRange()
            Dim summaryData As DataSet = Me.GetReportStats_Dtp()

            If summaryData IsNot Nothing AndAlso summaryData.Tables.Contains("ReportDetailedList") AndAlso summaryData.Tables("ReportDetailedList").Rows.Count > 0 Then
                Dim summaryReport As New PrintSummaryReport()
                summaryReport.SetDataSource(summaryData)
                Dim reportViewerForm As New Form_PrintSummaryReport(summaryReport, Me.UserID)
                reportViewerForm.ShowDialog()
            Else
                MessageBox.Show("No data found for the selected filters. Report not generated.", "Report Error", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            MessageBox.Show("Failed to generate summary report: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ==============================================
    ' END DateTimePicker: Robust Handling to Prevent Auto Month Change
    ' ==============================================

    Private isEndUpdating As Boolean = False
    Private isEndUserEditing As Boolean = False

    ' --- Handle dropdown/opening of calendar ---
    Private Sub form_secretary_dtp_end_DropDown(ByVal sender As Object, ByVal e As EventArgs) Handles form_secretary_dtp_end.DropDown
        isEndUserEditing = True
    End Sub

    ' --- Handle calendar closing ---
    Private Sub form_secretary_dtp_end_CloseUp(ByVal sender As Object, ByVal e As EventArgs) Handles form_secretary_dtp_end.CloseUp
        isEndUserEditing = False
        ValidateEndDate()
    End Sub

    ' --- Handle manual typing ---
    Private Sub form_secretary_dtp_end_Validated(ByVal sender As Object, ByVal e As EventArgs) Handles form_secretary_dtp_end.Validated
        If Not isEndUserEditing Then ValidateEndDate()
    End Sub

    ' --- Suppress Left/Right arrow keys robustly ---
    Private Sub form_secretary_dtp_end_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles form_secretary_dtp_end.KeyDown
        ' Always suppress left/right keys to stop auto month spinning
        If e.KeyCode = Keys.Left Or e.KeyCode = Keys.Right Then
            e.SuppressKeyPress = True
            e.Handled = True
        End If
    End Sub




    ' --- Validation and update logic for dtp_end ---
    Private Sub ValidateEndDate()
        If isEndUpdating Then Exit Sub
        isEndUpdating = True
        Try
            Dim selectedDate As Date = form_secretary_dtp_end.Value
            Dim maxAllowed As Date = Date.Today
            Dim minAllowed As Date = #1/1/2025#

            Dim resetRequired As Boolean = False
            Dim message As String = ""

            ' Validation
            If selectedDate > maxAllowed Then
                resetRequired = True
                message &= "End date cannot be later than today ({maxAllowed.ToShortDateString()})." & vbCrLf
            End If

            If selectedDate < minAllowed Then
                resetRequired = True
                message &= "End date cannot be earlier than {minAllowed.ToShortDateString()}." & vbCrLf
            End If

            ' Reset if invalid
            If resetRequired Then
                MessageBox.Show(message, "Invalid End Date", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                form_secretary_dtp_end.Value = maxAllowed ' reset to today
            End If

            ' Optional: Update charts/messages
            SearchMessagesByDateRange()
            UpdatePieChartAndTotalCount_ByDTP()

        Finally
            isEndUpdating = False
        End Try
    End Sub

    Private Sub StatusCheckBoxes_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs) _
   Handles form_secretary_check_box_submitted.CheckedChanged, _
           form_secretary_check_box_acknowledged.CheckedChanged, _
           form_secretary_check_box_status_approved.CheckedChanged, _
           form_secretary_check_box_processing.CheckedChanged, _
           form_secretary_check_box_onhold.CheckedChanged, _
           form_secretary_check_box_redirected.CheckedChanged, _
           form_secretary_check_box_resolved.CheckedChanged, _
           form_secretary_check_box_denied.CheckedChanged

        ' Filter messages based on current search, category, DTP range, and checkboxes
        SearchMessagesByDateRange()

        ' Update charts based on the filtered data
        UpdatePieChartAndTotalCount_ByDTP()
    End Sub
    Private Sub form_secretary_button_removefilters_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_secretary_button_removefilters.Click

        form_secretary_dtp_start.MinDate = DateTimePicker.MinimumDateTime
        form_secretary_dtp_start.MaxDate = DateTimePicker.MaximumDateTime
        form_secretary_dtp_end.MinDate = DateTimePicker.MinimumDateTime
        form_secretary_dtp_end.MaxDate = DateTimePicker.MaximumDateTime

        ' Reset all status checkboxes
        form_secretary_check_box_submitted.Checked = False
        form_secretary_check_box_acknowledged.Checked = False
        form_secretary_check_box_status_approved.Checked = False
        form_secretary_check_box_processing.Checked = False
        form_secretary_check_box_onhold.Checked = False
        form_secretary_check_box_redirected.Checked = False
        form_secretary_check_box_resolved.Checked = False
        form_secretary_check_box_denied.Checked = False

        ' Reset search box
        form_secretary_txt_search.Text = ""

        ' Reset tab to All Sentiments
        form_secretary_tabcontrol.SelectedTab = form_secretary_tabcontrol_all_sentiments

        ' Reset year and month combo boxes
        form_secretary_cb_year.SelectedIndex = 0
        form_secretary_cb_month.SelectedIndex = 0

        ' Optionally reset DTP controls to default range
        form_secretary_dtp_start.Value = Date.Today.AddDays(-30) ' Example: last 30 days
        form_secretary_dtp_end.Value = Date.Today

        ' Refresh messages and charts with current DTP and all statuses
        SearchMessagesByDateRange()
        UpdatePieChartAndTotalCount_ByDTP()
    End Sub

End Class