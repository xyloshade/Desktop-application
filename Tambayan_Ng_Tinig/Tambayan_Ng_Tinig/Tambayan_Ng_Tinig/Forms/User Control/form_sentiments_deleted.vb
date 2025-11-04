Imports System.Windows.Forms
Imports System.Data.Odbc
Imports System.Data
Imports System.Drawing
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Text.RegularExpressions

Public Class form_sentiments_deleted

    Private _uid As Integer

    Public Sub New(ByVal uid As Integer)
        InitializeComponent()
        _uid = uid
    End Sub

    Public Sub New()
        InitializeComponent()
    End Sub

    '====================== GLOBAL VARIABLES ====================== 
    Private isSelectingMode As Boolean = False
    Private sentimentCheckBoxes As New List(Of CheckBox)
    ' add this line:
    Private originalLefts As New Dictionary(Of Control, Integer)

    'FORM LOAD
    Private Sub form_sentiments_deleted_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LoadDeletedSentiments()

        'Buttons enabled/disabled
        form_sentiments_deleted_BTN_PERMANENT_delete.Enabled = False
        form_sentiments_deleted_BTN_restore.Enabled = False
        form_sentiments_deleted_BTN_selectANDselectALL.Enabled = True
        form_sentiments_deleted_BTN_cancelselect.Visible = False
    End Sub

    '====================================== FILTERING ==============================================='


    '====================================== BUTTONS ================================================'

    Private Sub form_sentiments_deleted_BTN_clearsearchANDRefresh_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_sentiments_deleted_BTN_clearsearchANDrefresh.Click
        LoadDeletedSentiments()
    End Sub

    Private Sub form_sentiments_deleted_BTN_deleteALL_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_sentiments_deleted_BTN_deleteALL.Click
        Try
            If MessageBox.Show("Are you sure you want to permanently delete all items in the trash? This cannot be undone and cannot be RETRIEVABLE anymore once it is pressed.", _
                               "Confirm Delete All", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then

                connectMe()

                Dim query As String = "TRUNCATE TABLE sentiments_trash_tbl"
                Using cmd As New OdbcCommand(query, con)
                    cmd.ExecuteNonQuery()
                End Using

                MessageBox.Show("All deleted sentiments have been permanently removed.", _
                                "Trash Cleared", MessageBoxButtons.OK, MessageBoxIcon.Information)

                LoadDeletedSentiments()
            End If

        Catch ex As Exception
            MessageBox.Show("Error deleting all sentiments: " & ex.Message, _
                            "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    Private Sub form_sentiments_deleted_BTN_PERMANENT_delete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_sentiments_deleted_BTN_PERMANENT_delete.Click
        Try
            Dim selectedIds As New List(Of Integer)
            For Each cb As CheckBox In sentimentCheckBoxes
                If cb.Checked AndAlso cb.Tag IsNot Nothing Then
                    Dim id As Integer
                    If Integer.TryParse(cb.Tag.ToString(), id) Then
                        selectedIds.Add(id)
                    End If
                End If
            Next

            If selectedIds.Count = 0 Then
                MessageBox.Show("Please select at least one item to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            If MessageBox.Show("Are you sure you want to permanently delete the selected item(s)? This cannot be RETRIEVABLE anymore after permanently deleting it.", _
                               "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.No Then
                Return
            End If

            connectMe()

            For Each id As Integer In selectedIds
                Dim query As String = "DELETE FROM sentiments_trash_tbl WHERE deleted_id = ?"
                Using cmd As New OdbcCommand(query, con)
                    cmd.Parameters.AddWithValue("@id", id)
                    cmd.ExecuteNonQuery()
                End Using
            Next

            MessageBox.Show("Selected sentiment(s) permanently deleted.", _
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            LoadDeletedSentiments()

        Catch ex As Exception
            MessageBox.Show("Error deleting selected sentiments: " & ex.Message, _
                            "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    Private Sub form_sentiments_deleted_BTN_restore_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_sentiments_deleted_BTN_restore.Click
        Try
            Dim selectedIds As New List(Of Integer)

            ' Collect all selected IDs
            For Each chk As CheckBox In sentimentCheckBoxes
                If chk.Checked Then
                    Dim id As Integer
                    If Integer.TryParse(chk.Tag.ToString(), id) Then
                        selectedIds.Add(id)
                    End If
                End If
            Next

            If selectedIds.Count = 0 Then
                MessageBox.Show("No sentiments selected to restore.", "Restore", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Dim confirm As DialogResult = MessageBox.Show("Are you sure you want to restore the selected sentiment(s)?", "Confirm Restore", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If confirm = DialogResult.No Then Exit Sub

            connectMe()

            For Each id As Integer In selectedIds
                Dim trans As OdbcTransaction = con.BeginTransaction()
                Try
                    ' Move sentiment back to main table
                    Using cmdInsert As New OdbcCommand( _
                        "INSERT INTO sentiment_tbl (id, name, subdivision, address, contact_number, date, category, subject, message, ref_num, status, on_hold) " & _
                        "SELECT id, name, subdivision, address, contact_number, date, category, subject, message, ref_num, status, on_hold " & _
                        "FROM sentiments_trash_tbl WHERE deleted_id = ?", con, trans)
                        cmdInsert.Parameters.AddWithValue("@id", id)
                        cmdInsert.ExecuteNonQuery()
                    End Using

                    ' Log restore action
                    Using cmdLog As New OdbcCommand( _
                        "INSERT INTO sentiment_logs_tbl (sentiment_id, user_id, name, account_type, changed_field, change_date) VALUES (?, ?, ?, ?, ?, ?)", con, trans)
                        cmdLog.Parameters.AddWithValue("@sid", id)
                        cmdLog.Parameters.AddWithValue("@uid", _uid)
                        cmdLog.Parameters.AddWithValue("@name", "System")
                        cmdLog.Parameters.AddWithValue("@atype", "System")
                        cmdLog.Parameters.AddWithValue("@field", "Restored sentiment from Trash")
                        cmdLog.Parameters.AddWithValue("@date", Now.ToString("yyyy-MM-dd HH:mm:ss"))
                        cmdLog.ExecuteNonQuery()
                    End Using

                    ' Remove from trash
                    Using cmdDelete As New OdbcCommand("DELETE FROM sentiments_trash_tbl WHERE deleted_id = ?", con, trans)
                        cmdDelete.Parameters.AddWithValue("@id", id)
                        cmdDelete.ExecuteNonQuery()
                    End Using

                    trans.Commit()
                Catch ex As Exception
                    trans.Rollback()
                    MessageBox.Show("Failed to restore sentiment ID " & id & ": " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            Next

            MessageBox.Show("Selected sentiment(s) restored successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' === Exit select mode & refresh ===
            form_sentiments_deleted_BTN_cancelselect_Click(Nothing, EventArgs.Empty)
            LoadDeletedSentiments()

        Catch ex As Exception
            MessageBox.Show("Error restoring sentiments: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub


    '====================== SELECT / SELECT ALL ====================== 
    Private Sub form_sentiments_deleted_BTN_selectANDselectALL_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_sentiments_deleted_BTN_selectANDselectALL.Click
        If Not isSelectingMode Then
            isSelectingMode = True
            form_sentiments_deleted_BTN_selectANDselectALL.Text = "Select All"
            form_sentiments_deleted_BTN_cancelselect.Visible = True
            form_sentiments_deleted_BTN_cancelselect.Enabled = True

            ' Stop any stale timer and clear animations for a clean start
            slideTimer.Stop()
            slideAnimItems.Clear()

            For Each ctrl As Control In form_sentiments_deleted_logs_view_PANEL_sentimentsdisplay.Controls
                If TypeOf ctrl Is Panel Then
                    Dim card As Panel = CType(ctrl, Panel)
                    Dim content As Panel = GetContentPanelFromCard(card)
                    If content IsNot Nothing Then
                        Dim originalLeft As Integer = 35
                        If originalLefts.ContainsKey(content) Then originalLeft = originalLefts(content)

                        ' slide to the right target (original + distance)
                        StartSlideAnimation(content, originalLeft + SLIDE_DISTANCE)
                    End If

                    ' show checkboxes (instant grow)
                    For Each c As Control In card.Controls
                        If TypeOf c Is CheckBox Then
                            Dim chk As CheckBox = CType(c, CheckBox)
                            chk.Visible = True
                            StartCheckboxGrow(chk)
                        End If
                    Next
                End If
            Next
        Else
            Dim selectAll As Boolean = (form_sentiments_deleted_BTN_selectANDselectALL.Text = "Select All")
            For Each cb As CheckBox In sentimentCheckBoxes
                cb.Checked = selectAll
            Next
            form_sentiments_deleted_BTN_selectANDselectALL.Text = If(selectAll, "Unselect All", "Select All")
        End If
    End Sub

    '====================== CANCEL SELECT MODE ====================== 
    Private Sub form_sentiments_deleted_BTN_cancelselect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_sentiments_deleted_BTN_cancelselect.Click
        isSelectingMode = False
        form_sentiments_deleted_BTN_selectANDselectALL.Text = "Select"
        form_sentiments_deleted_BTN_cancelselect.Visible = False
        form_sentiments_deleted_BTN_cancelselect.Enabled = False
        form_sentiments_deleted_BTN_PERMANENT_delete.Enabled = False
        form_sentiments_deleted_BTN_restore.Enabled = False

        ' Stop timer and clear pending animations to avoid clashes
        slideTimer.Stop()
        slideAnimItems.Clear()

        For Each ctrl As Control In form_sentiments_deleted_logs_view_PANEL_sentimentsdisplay.Controls
            If TypeOf ctrl Is Panel Then
                Dim card As Panel = CType(ctrl, Panel)
                Dim content As Panel = GetContentPanelFromCard(card)
                If content IsNot Nothing Then
                    Dim originalLeft As Integer = 35
                    If originalLefts.ContainsKey(content) Then originalLeft = originalLefts(content)

                    ' Enqueue slide-back animation to the ORIGINAL baseline
                    StartSlideAnimation(content, originalLeft)
                End If

                ' hide checkboxes instantly (shrink/hide)
                For Each c As Control In card.Controls
                    If TypeOf c Is CheckBox Then
                        Dim chk As CheckBox = CType(c, CheckBox)
                        chk.Checked = False
                        HideCheckboxInstant(chk)
                    End If
                Next
            End If
        Next
    End Sub

    Private Sub form_sentiments_deleted_BTN_close_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles form_sentiments_deleted_BTN_close.Click
        Try
            ' Show the parent form if it exists
            If Me.Owner IsNot Nothing Then
                Me.Owner.Show()
            End If

            ' Close this Trash Bin form
            Me.Close()

        Catch ex As Exception
            MessageBox.Show("Error closing Trash Bin: " & ex.Message, _
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    '==========================================PANEL VIEW========================================================'

    ' ==========================================================
    ' LOAD DELETED SENTIMENTS (TRASH BIN)
    ' ==========================================================
    ' ==========================================================
    ' LOAD DELETED SENTIMENTS (TRASH BIN)
    ' ==========================================================
    Private Sub LoadDeletedSentiments()
        Try
            connectMe()

            sentimentCheckBoxes.Clear()
            form_sentiments_deleted_logs_view_PANEL_sentimentsdisplay.Controls.Clear()

            Dim query As String = _
                "SELECT deleted_id, name, category, subject, message, ref_num, status, on_hold, autodelete_date " & _
                "FROM sentiments_trash_tbl ORDER BY deleted_id DESC"

            Using cmd As New OdbcCommand(query, con)
                Using reader As OdbcDataReader = cmd.ExecuteReader()
                    Dim yOffset As Integer = 8
                    Dim spacing As Integer = 6
                    Dim hasRows As Boolean = False

                    While reader.Read()
                        hasRows = True

                        '====================== CARD PANEL ======================'
                        Dim sentimentPanel As New Panel()
                        sentimentPanel.Width = form_sentiments_deleted_logs_view_PANEL_sentimentsdisplay.ClientSize.Width - 12
                        sentimentPanel.Height = 80
                        sentimentPanel.Location = New Point(5, yOffset)
                        sentimentPanel.BackColor = Color.FromArgb(235, 225, 192)
                        sentimentPanel.BorderStyle = BorderStyle.FixedSingle
                        sentimentPanel.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
                        sentimentPanel.Cursor = Cursors.Hand
                        sentimentPanel.Tag = reader("deleted_id").ToString()  ' <<< IMPORTANT FIX for click!

                        ' ====================== CONTENT PANEL ======================
                        Dim contentPanel As New Panel()
                        contentPanel.Name = "contentPanel"
                        contentPanel.Width = sentimentPanel.Width - 40
                        contentPanel.Height = sentimentPanel.Height
                        contentPanel.Location = New Point(35, 0)
                        contentPanel.BackColor = Color.Transparent
                        contentPanel.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
                        sentimentPanel.Controls.Add(contentPanel)
                        originalLefts(contentPanel) = contentPanel.Left

                        '====================== DATA ======================'
                        Dim subjectText As String = If(IsDBNull(reader("subject")), "(No subject)", reader("subject").ToString().Trim())
                        Dim messageText As String = If(IsDBNull(reader("message")), "", reader("message").ToString().Trim())
                        Dim categoryText As String = If(IsDBNull(reader("category")), "(No category)", reader("category").ToString().Trim())
                        Dim statusText As String = If(IsDBNull(reader("status")), "(Unknown)", reader("status").ToString().Trim())
                        Dim onHold As Boolean = False
                        If Not IsDBNull(reader("on_hold")) Then onHold = Convert.ToBoolean(reader("on_hold"))
                        Dim deletedDate As String = ""
                        If Not IsDBNull(reader("autodelete_date")) Then
                            deletedDate = Convert.ToDateTime(reader("autodelete_date")).ToString("dd MMM yyyy", CultureInfo.InvariantCulture)
                        End If

                        '====================== LEFT SIDE LABELS ======================'
                        Dim lblSubject As New Label()
                        lblSubject.Font = New Font("Arial", 10, FontStyle.Bold)
                        lblSubject.ForeColor = Color.Firebrick
                        lblSubject.AutoSize = False
                        lblSubject.Location = New Point(10, 6)
                        lblSubject.Size = New Size(contentPanel.Width - 250, 20)
                        lblSubject.Text = subjectText
                        contentPanel.Controls.Add(lblSubject)

                        Dim lblMessage As New Label()
                        lblMessage.Font = New Font("Arial", 9, FontStyle.Italic)
                        lblMessage.ForeColor = Color.DimGray
                        lblMessage.AutoSize = False
                        lblMessage.Location = New Point(10, lblSubject.Bottom + 2)
                        lblMessage.Size = New Size(contentPanel.Width - 250, 18)
                        lblMessage.Text = If(messageText.Length > 120, messageText.Substring(0, 120) & "...", messageText)
                        contentPanel.Controls.Add(lblMessage)

                        Dim lblAutoDelete As New Label()
                        lblAutoDelete.Font = New Font("Arial", 8, FontStyle.Italic)
                        lblAutoDelete.ForeColor = Color.DarkRed
                        lblAutoDelete.AutoSize = True
                        lblAutoDelete.Text = "Auto-delete on: " & deletedDate
                        lblAutoDelete.Location = New Point(10, 58)
                        contentPanel.Controls.Add(lblAutoDelete)

                        '====================== RIGHT SIDE LABELS ======================'
                        Dim lblCategory As New Label()
                        lblCategory.Font = New Font("Arial", 9, FontStyle.Bold)
                        lblCategory.ForeColor = Color.FromArgb(44, 44, 44)
                        lblCategory.AutoSize = True
                        lblCategory.Text = categoryText.ToUpper()
                        contentPanel.Controls.Add(lblCategory)

                        Dim lblStatus As New Label()
                        lblStatus.Font = New Font("Arial", 9, FontStyle.Bold)
                        lblStatus.ForeColor = If(onHold, Color.DarkOrange, Color.DarkGreen)
                        lblStatus.AutoSize = True
                        lblStatus.Text = statusText.ToUpper() & If(onHold, " (ON HOLD)", "")
                        contentPanel.Controls.Add(lblStatus)

                        ' Align right side
                        contentPanel.PerformLayout()
                        lblCategory.Left = contentPanel.Width - lblCategory.Width - 10
                        lblCategory.Top = 6
                        lblStatus.Left = contentPanel.Width - lblStatus.Width - 10
                        lblStatus.Top = contentPanel.Height - lblStatus.Height - 8

                        '====================== CHECKBOX ======================'
                        Dim chk As New CheckBox()
                        chk.Tag = reader("deleted_id").ToString()
                        chk.Visible = isSelectingMode
                        chk.AutoSize = False
                        chk.Width = If(isSelectingMode, 22, 1)
                        chk.Height = 22
                        chk.FlatStyle = FlatStyle.Standard
                        chk.Location = New Point(5, (sentimentPanel.Height - chk.Height) \ 2)
                        sentimentPanel.Controls.Add(chk)
                        sentimentCheckBoxes.Add(chk)
                        AddHandler chk.CheckedChanged, AddressOf SentimentCheckbox_CheckedChanged

                        '====================== CLICK HANDLERS ======================'
                        AddHandler sentimentPanel.Click, AddressOf SentimentPanel_Click
                        AddHandler contentPanel.Click, AddressOf SentimentPanel_Click
                        For Each ctrl As Control In contentPanel.Controls
                            AddHandler ctrl.Click, AddressOf SentimentPanel_Click
                        Next

                        form_sentiments_deleted_logs_view_PANEL_sentimentsdisplay.Controls.Add(sentimentPanel)
                        yOffset += sentimentPanel.Height + spacing

                        '====================== HAND CURSOR FOR ALL INTERACTIVE ELEMENTS ======================'
                        sentimentPanel.Cursor = Cursors.Hand
                        contentPanel.Cursor = Cursors.Hand

                        For Each ctrl As Control In contentPanel.Controls
                            ctrl.Cursor = Cursors.Hand
                        Next

                    End While

                    If Not hasRows Then
                        Dim lblNoData As New Label()
                        lblNoData.Text = "No deleted sentiments found."
                        lblNoData.Font = New Font("Arial", 12, FontStyle.Bold)
                        lblNoData.ForeColor = Color.Gray
                        lblNoData.AutoSize = True
                        lblNoData.Location = New Point( _
                            (form_sentiments_deleted_logs_view_PANEL_sentimentsdisplay.Width - lblNoData.PreferredWidth) \ 2, _
                            (form_sentiments_deleted_logs_view_PANEL_sentimentsdisplay.Height - lblNoData.PreferredHeight) \ 2)
                        form_sentiments_deleted_logs_view_PANEL_sentimentsdisplay.Controls.Add(lblNoData)
                    End If
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading deleted sentiments: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con IsNot Nothing AndAlso con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub




    ' Place this handler somewhere in the class (not inside another method)
    Private Sub SentimentPanel_Click(ByVal sender As Object, ByVal e As EventArgs)
        Try
            ' Find the clicked control and climb up to the outer card (sentimentPanel)
            Dim ctl As Control = TryCast(sender, Control)
            If ctl Is Nothing Then Return

            ' climb until parent is the main container OR until we hit a Panel that is directly child of the container
            While ctl.Parent IsNot Nothing AndAlso ctl.Parent IsNot form_sentiments_deleted_logs_view_PANEL_sentimentsdisplay
                ctl = ctl.Parent
            End While

            ' Now ctl should be the card panel (or top-level child)
            Dim pnl As Panel = TryCast(ctl, Panel)
            If pnl Is Nothing Then Return

            ' If in selecting mode: toggle the card's checkbox instead of opening the viewer
            If isSelectingMode Then
                Dim chk As CheckBox = Nothing
                For Each c As Control In pnl.Controls
                    If TypeOf c Is CheckBox Then
                        chk = CType(c, CheckBox)
                        Exit For
                    End If
                Next

                If chk IsNot Nothing Then
                    ' Toggle checked state (will fire CheckedChanged handler to update UI/buttons)
                    chk.Checked = Not chk.Checked
                End If

                Return ' do not open viewer while selecting
            End If

            ' Normal mode -> open the message view using deleted_id saved in panel.Tag
            If pnl.Tag IsNot Nothing Then
                Dim id As Integer = 0
                Integer.TryParse(pnl.Tag.ToString(), id)
                If id > 0 Then
                    OpenMessageView(id)
                End If
            End If

        Catch ex As Exception
            MessageBox.Show("Error handling panel click: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' =========================================================
    ' Opens the message viewer for a deleted (trash) sentiment
    ' =========================================================
    Private Sub OpenMessageView(ByVal deletedID As Integer)
        Try
            ' Use the TRASH VIEW constructor: (parentForm, userId, fromTrash = True)
            Dim viewForm As New form_message_view(Me, _uid, True)
            ' Tell the viewer which deleted message to load
            viewForm.SetTrashMode(deletedID)
            ' Show this form again after exiting
            Me.Show()
            ' Hide this form while the viewer is open
            Me.Hide()

            ' show only the Back button for deleted view
            viewForm.form_message_view_mygb_ADMIN_BTN_back.Visible = True
            viewForm.form_message_view_mygb_secretary_controls.Visible = False
            viewForm.form_message_view_mygb_captain_controls.Visible = False

            ' load the deleted message from sentiments_trash_tbl
            viewForm.LoadDeletedMessage(deletedID)

            viewForm.Show()
            Me.Hide()
        Catch ex As Exception
            MessageBox.Show("Error opening message view: " & ex.Message, _
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ----------------------------
    ' Animation and helper fields
    ' ----------------------------
    Private Const SLIDE_DISTANCE As Integer = 25

    ' For checkbox width animation
    Private checkboxAnimationList As New List(Of CheckBox)
    Private WithEvents checkboxAnimTimer As New Timer() With {.Interval = 12} ' ~ smooth width growth

    ' For sliding content panels
    Private Class SlideAnimItem
        Public ctrl As Control
        Public targetLeft As Integer
        Public Sub New(ByVal c As Control, ByVal t As Integer)
            ctrl = c
            targetLeft = t
        End Sub
    End Class

    Private slideAnimItems As New List(Of SlideAnimItem)
    Private WithEvents slideTimer As New Timer() With {.Interval = 12} ' smooth slide

    ' Finds the inner content panel inside the card panel by Name = "contentPanel"
    Private Function GetContentPanelFromCard(ByVal card As Panel) As Panel
        For Each c As Control In card.Controls
            If TypeOf c Is Panel AndAlso c.Name = "contentPanel" Then
                Return CType(c, Panel)
            End If
        Next
        Return Nothing
    End Function

    ' Start a slide animation for a control to a target Left
    Private Sub StartSlideAnimation(ByVal ctrl As Control, ByVal targetLeft As Integer)
        ' Replace existing item if present
        For i As Integer = slideAnimItems.Count - 1 To 0 Step -1
            If slideAnimItems(i).ctrl Is ctrl Then
                slideAnimItems.RemoveAt(i)
            End If
        Next
        slideAnimItems.Add(New SlideAnimItem(ctrl, targetLeft))
        If Not slideTimer.Enabled Then slideTimer.Start()
    End Sub

    ' Timer tick: animate slides
    Private Sub slideTimer_Tick(ByVal sender As Object, ByVal e As EventArgs) Handles slideTimer.Tick
        Dim stillAnimating As Boolean = False

        For i As Integer = slideAnimItems.Count - 1 To 0 Step -1
            Dim item As SlideAnimItem = slideAnimItems(i)
            Dim c As Control = item.ctrl
            Dim cur As Integer = c.Left
            Dim target As Integer = item.targetLeft

            If cur <> target Then
                stillAnimating = True

                Dim diff As Integer = target - cur

                ' === compute positive step magnitude ===
                Dim stepSize As Integer = CInt(Math.Ceiling(Math.Abs(diff) * 0.25))
                If stepSize < 1 Then stepSize = 1

                ' === determine direction manually (NO Math.Sign) ===
                Dim delta As Integer
                If diff > 0 Then
                    delta = stepSize        ' move right
                Else
                    delta = -stepSize       ' move left
                End If

                ' === clamp to avoid overshooting ===
                If Math.Abs(delta) > Math.Abs(diff) Then
                    delta = diff
                End If

                c.Left = cur + delta
            Else
                ' reached target — remove from queue
                slideAnimItems.RemoveAt(i)
            End If
        Next

        If Not stillAnimating AndAlso slideAnimItems.Count = 0 Then
            slideTimer.Stop()
        End If
    End Sub

    ' Start checkbox width animation (grow to 22)
    Private Sub StartCheckboxGrow(ByVal chk As CheckBox)
        If Not checkboxAnimationList.Contains(chk) Then
            chk.Width = 1
            chk.AutoSize = False
            chk.Height = 22
            chk.Visible = True
            checkboxAnimationList.Add(chk)
            If Not checkboxAnimTimer.Enabled Then checkboxAnimTimer.Start()
        End If
    End Sub

    ' Shrink and hide checkboxes quickly (reverse)
    Private Sub HideCheckboxInstant(ByVal chk As CheckBox)
        chk.Visible = False
        chk.Width = 22
        If checkboxAnimationList.Contains(chk) Then checkboxAnimationList.Remove(chk)
    End Sub

    ' Timer tick: animate checkbox widths
    Private Sub checkboxAnimTimer_Tick(ByVal sender As Object, ByVal e As EventArgs) Handles checkboxAnimTimer.Tick
        Dim finishedAll As Boolean = True
        For i As Integer = checkboxAnimationList.Count - 1 To 0 Step -1
            Dim chk As CheckBox = checkboxAnimationList(i)
            If chk.Width < 22 Then
                chk.Width = Math.Min(22, chk.Width + 3)
                finishedAll = False
            Else
                ' reached full width, remove from list
                checkboxAnimationList.RemoveAt(i)
            End If
        Next

        If finishedAll OrElse checkboxAnimationList.Count = 0 Then
            checkboxAnimTimer.Stop()
        End If
    End Sub

    Private Function GetOriginalLeft(ByVal pnl As Panel) As Integer
        If pnl.Tag Is Nothing Then Return pnl.Left
        Dim val As Integer = 0
        If Integer.TryParse(pnl.Tag.ToString(), val) Then
            Return val
        End If
        Return pnl.Left
    End Function

    Private Sub SentimentCheckbox_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs)
        Try
            Dim chk As CheckBox = TryCast(sender, CheckBox)
            If chk Is Nothing Then Return

            ' Update parent panel background to indicate selection
            Dim pnl As Panel = Nothing
            If chk.Parent IsNot Nothing AndAlso TypeOf chk.Parent Is Panel Then
                pnl = CType(chk.Parent, Panel)
            End If

            If pnl IsNot Nothing Then
                If chk.Checked Then
                    ' darker background when selected
                    pnl.BackColor = Color.FromArgb(210, 195, 150) ' tweak RGB to taste
                Else
                    ' restore default
                    pnl.BackColor = Color.FromArgb(235, 225, 192)
                End If
            End If

            ' Update action buttons enabled state (manual loop for .Any compatibility)
            Dim anySelected As Boolean = False
            For Each cb As CheckBox In sentimentCheckBoxes
                If cb.Checked Then
                    anySelected = True
                    Exit For
                End If
            Next

            form_sentiments_deleted_BTN_PERMANENT_delete.Enabled = anySelected
            form_sentiments_deleted_BTN_restore.Enabled = anySelected

        Catch ex As Exception
            ' swallow or show for debugging
            MessageBox.Show("Error on checkbox change: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


End Class