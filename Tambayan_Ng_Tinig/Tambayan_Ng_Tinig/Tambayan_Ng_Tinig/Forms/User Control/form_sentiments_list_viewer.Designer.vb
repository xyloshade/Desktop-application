<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class form_sentiments_list_viewer
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Me.form_sentiments_others_message_panel = New System.Windows.Forms.Panel
        Me.form_sentiments_complaints_message_panel = New System.Windows.Forms.Panel
        Me.form_sentiments_tabcontrol_complaints = New System.Windows.Forms.TabPage
        Me.form_sentiments_all_message_panel = New System.Windows.Forms.Panel
        Me.form_sentiments_tabcontrol_all_sentiments = New System.Windows.Forms.TabPage
        Me.form_sentiments_tabcontrol_feedbacks = New System.Windows.Forms.TabPage
        Me.form_sentiments_feedbacks_message_panel = New System.Windows.Forms.Panel
        Me.form_sentiments_tabcontrol_suggestions = New System.Windows.Forms.TabPage
        Me.form_sentiments_suggestions_message_panel = New System.Windows.Forms.Panel
        Me.form_sentiments_tabcontrol = New System.Windows.Forms.TabControl
        Me.form_sentiments_tabcontrol_others = New System.Windows.Forms.TabPage
        Me.PictureBox1 = New System.Windows.Forms.PictureBox
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.form_sentiments_gb_piechart = New Tambayan_Ng_Tinig.MyGroupBox
        Me.form_sentiments_listview_lbl_avgresponse = New System.Windows.Forms.Label
        Me.form_sentiments_MYGB_myprofile_menu = New Tambayan_Ng_Tinig.MyGroupBox
        Me.form_sentiments_MYGB_myprofile_menu_BTN_trashbin = New System.Windows.Forms.Button
        Me.form_sentiments_MYGB_myprofile_menu_BTN_myprofile = New System.Windows.Forms.Button
        Me.form_sentiments_MYGB_myprofile_menu_BTN_myactivitylogs = New System.Windows.Forms.Button
        Me.form_sentiments_MYGB_myprofile_menu_BTN_logout = New System.Windows.Forms.Button
        Me.form_sentiments_button_datasummary = New System.Windows.Forms.Button
        Me.form_sentiments_gb_overviewreport = New Tambayan_Ng_Tinig.MyGroupBox
        Me.form_sentiments_gb_onhold_percent_container = New Tambayan_Ng_Tinig.MyGroupBox
        Me.form_sentiments_label_onhold_percent_display = New System.Windows.Forms.Label
        Me.form_sentiments_label_onhold = New System.Windows.Forms.Label
        Me.form_sentiments_label_onhold_percent = New System.Windows.Forms.Label
        Me.form_sentiments_gb_onhold_no_container = New Tambayan_Ng_Tinig.MyGroupBox
        Me.form_sentiments_label_onhold_no_display = New System.Windows.Forms.Label
        Me.form_sentiments_label_onhold_no = New System.Windows.Forms.Label
        Me.form_sentiments_gb_denied_denied_container = New Tambayan_Ng_Tinig.MyGroupBox
        Me.form_sentiments_label_denied_percent_display = New System.Windows.Forms.Label
        Me.form_sentiments_label_denied = New System.Windows.Forms.Label
        Me.form_sentiments_label_denied_percent = New System.Windows.Forms.Label
        Me.form_sentiments_gb_resolved_percent_container = New Tambayan_Ng_Tinig.MyGroupBox
        Me.form_sentiments_label_resolved_percent_display = New System.Windows.Forms.Label
        Me.form_sentiments_gb_denied_no_container = New Tambayan_Ng_Tinig.MyGroupBox
        Me.form_sentiments_label_denied_no_display = New System.Windows.Forms.Label
        Me.form_sentiments_label_denied_no = New System.Windows.Forms.Label
        Me.form_sentiments_label_resolved = New System.Windows.Forms.Label
        Me.form_sentiments_label_resolved_percent = New System.Windows.Forms.Label
        Me.form_sentiments_gb_redirected_percent_container = New Tambayan_Ng_Tinig.MyGroupBox
        Me.form_sentiments_label_redirected_percent_display = New System.Windows.Forms.Label
        Me.form_sentiments_gb_resolved_no_container = New Tambayan_Ng_Tinig.MyGroupBox
        Me.form_sentiments_label_resolved_no_display = New System.Windows.Forms.Label
        Me.form_sentiments_label_resolved_no = New System.Windows.Forms.Label
        Me.form_sentiments_label_redirected = New System.Windows.Forms.Label
        Me.form_sentiments_label_redirected_percent = New System.Windows.Forms.Label
        Me.form_sentiments_gb_processing_percent_container = New Tambayan_Ng_Tinig.MyGroupBox
        Me.form_sentiments_label_processing_percent_display = New System.Windows.Forms.Label
        Me.form_sentiments_gb_redirected_no_container = New Tambayan_Ng_Tinig.MyGroupBox
        Me.form_sentiments_label_redirected_no_display = New System.Windows.Forms.Label
        Me.form_sentiments_label_redirected_no = New System.Windows.Forms.Label
        Me.form_sentiments_label_processing = New System.Windows.Forms.Label
        Me.form_sentiments_label_processing_percent = New System.Windows.Forms.Label
        Me.form_sentiments_gb_approved_percent_container = New Tambayan_Ng_Tinig.MyGroupBox
        Me.form_sentiments_label_approved_percent_display = New System.Windows.Forms.Label
        Me.form_sentiments_gb_processing_no_container = New Tambayan_Ng_Tinig.MyGroupBox
        Me.form_sentiments_label_processing_no_display = New System.Windows.Forms.Label
        Me.form_sentiments_label_processing_no = New System.Windows.Forms.Label
        Me.form_sentiments_label_approved = New System.Windows.Forms.Label
        Me.form_sentiments_label_approved_percent = New System.Windows.Forms.Label
        Me.form_sentiments_gb_acknowledged_percent_container = New Tambayan_Ng_Tinig.MyGroupBox
        Me.form_sentiments_label_acknowledged_percent_display = New System.Windows.Forms.Label
        Me.form_sentiments_gb_approved_no_container = New Tambayan_Ng_Tinig.MyGroupBox
        Me.form_sentiments_label_approved_no_display = New System.Windows.Forms.Label
        Me.form_sentiments_label_approved_no = New System.Windows.Forms.Label
        Me.form_sentiments_label_acknowledged = New System.Windows.Forms.Label
        Me.form_sentiments_label_acknowledged_percent = New System.Windows.Forms.Label
        Me.form_sentiments_gb_submitted_percent_container = New Tambayan_Ng_Tinig.MyGroupBox
        Me.form_sentiments_label_submitted_percent_display = New System.Windows.Forms.Label
        Me.form_sentiments_gb_acknowledged_no_container = New Tambayan_Ng_Tinig.MyGroupBox
        Me.form_sentiments_label_acknowledged_no_display = New System.Windows.Forms.Label
        Me.form_sentiments_label_acknowledged_no = New System.Windows.Forms.Label
        Me.form_sentiments_label_submitted_percent = New System.Windows.Forms.Label
        Me.form_sentiments_gb_submitted_no_container = New Tambayan_Ng_Tinig.MyGroupBox
        Me.form_sentiments_label_submitted_no_display = New System.Windows.Forms.Label
        Me.form_sentiments_label_submitted_no = New System.Windows.Forms.Label
        Me.form_sentiments_label_submitted = New System.Windows.Forms.Label
        Me.form_sentiments_label_overviewreport = New System.Windows.Forms.Label
        Me.form_sentiments_piechart_display = New System.Windows.Forms.PictureBox
        Me.form_sentiments_text_box_number_of_sentiment = New System.Windows.Forms.TextBox
        Me.form_sentiments_lbl_number_of_category = New System.Windows.Forms.Label
        Me.form_sentiments_mygb_search = New Tambayan_Ng_Tinig.MyGroupBox
        Me.PictureBox3 = New System.Windows.Forms.PictureBox
        Me.form_sentiments_button_removefilters = New System.Windows.Forms.Button
        Me.form_sentiments_button_myprofie = New System.Windows.Forms.Button
        Me.form_sentiments_txt_search = New System.Windows.Forms.TextBox
        Me.form_sentiments_mygb_filterframe = New Tambayan_Ng_Tinig.MyGroupBox
        Me.form_sentiments_check_box_onhold = New System.Windows.Forms.CheckBox
        Me.form_sentiments_check_box_denied = New System.Windows.Forms.CheckBox
        Me.form_sentiments_check_box_resolved = New System.Windows.Forms.CheckBox
        Me.form_sentiments_label_status_filter = New System.Windows.Forms.Label
        Me.form_sentiments_check_box_redirected = New System.Windows.Forms.CheckBox
        Me.form_sentiments_check_box_processing = New System.Windows.Forms.CheckBox
        Me.form_sentiments_check_box_submitted = New System.Windows.Forms.CheckBox
        Me.form_sentiments_check_box_status_approved = New System.Windows.Forms.CheckBox
        Me.form_sentiments_check_box_acknowledged = New System.Windows.Forms.CheckBox
        Me.form_sentiments_mygb_datefilterframe = New Tambayan_Ng_Tinig.MyGroupBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.form_sentiments_dtp_end = New System.Windows.Forms.DateTimePicker
        Me.form_sentiments_dtp_start = New System.Windows.Forms.DateTimePicker
        Me.form_sentiments_button_printreportsummary = New System.Windows.Forms.Button
        Me.form_sentiments_label_date_received = New System.Windows.Forms.Label
        Me.form_sentiments_tabcontrol_complaints.SuspendLayout()
        Me.form_sentiments_tabcontrol_all_sentiments.SuspendLayout()
        Me.form_sentiments_tabcontrol_feedbacks.SuspendLayout()
        Me.form_sentiments_tabcontrol_suggestions.SuspendLayout()
        Me.form_sentiments_tabcontrol.SuspendLayout()
        Me.form_sentiments_tabcontrol_others.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.form_sentiments_gb_piechart.SuspendLayout()
        Me.form_sentiments_MYGB_myprofile_menu.SuspendLayout()
        Me.form_sentiments_gb_overviewreport.SuspendLayout()
        Me.form_sentiments_gb_onhold_percent_container.SuspendLayout()
        Me.form_sentiments_gb_onhold_no_container.SuspendLayout()
        Me.form_sentiments_gb_denied_denied_container.SuspendLayout()
        Me.form_sentiments_gb_resolved_percent_container.SuspendLayout()
        Me.form_sentiments_gb_denied_no_container.SuspendLayout()
        Me.form_sentiments_gb_redirected_percent_container.SuspendLayout()
        Me.form_sentiments_gb_resolved_no_container.SuspendLayout()
        Me.form_sentiments_gb_processing_percent_container.SuspendLayout()
        Me.form_sentiments_gb_redirected_no_container.SuspendLayout()
        Me.form_sentiments_gb_approved_percent_container.SuspendLayout()
        Me.form_sentiments_gb_processing_no_container.SuspendLayout()
        Me.form_sentiments_gb_acknowledged_percent_container.SuspendLayout()
        Me.form_sentiments_gb_approved_no_container.SuspendLayout()
        Me.form_sentiments_gb_submitted_percent_container.SuspendLayout()
        Me.form_sentiments_gb_acknowledged_no_container.SuspendLayout()
        Me.form_sentiments_gb_submitted_no_container.SuspendLayout()
        CType(Me.form_sentiments_piechart_display, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.form_sentiments_mygb_search.SuspendLayout()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.form_sentiments_mygb_filterframe.SuspendLayout()
        Me.form_sentiments_mygb_datefilterframe.SuspendLayout()
        Me.SuspendLayout()
        '
        'form_sentiments_others_message_panel
        '
        Me.form_sentiments_others_message_panel.AutoScroll = True
        Me.form_sentiments_others_message_panel.Cursor = System.Windows.Forms.Cursors.Default
        Me.form_sentiments_others_message_panel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!)
        Me.form_sentiments_others_message_panel.Location = New System.Drawing.Point(3, 3)
        Me.form_sentiments_others_message_panel.Name = "form_sentiments_others_message_panel"
        Me.form_sentiments_others_message_panel.Size = New System.Drawing.Size(693, 613)
        Me.form_sentiments_others_message_panel.TabIndex = 2
        '
        'form_sentiments_complaints_message_panel
        '
        Me.form_sentiments_complaints_message_panel.AutoScroll = True
        Me.form_sentiments_complaints_message_panel.Cursor = System.Windows.Forms.Cursors.Default
        Me.form_sentiments_complaints_message_panel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_complaints_message_panel.Location = New System.Drawing.Point(3, 2)
        Me.form_sentiments_complaints_message_panel.Name = "form_sentiments_complaints_message_panel"
        Me.form_sentiments_complaints_message_panel.Size = New System.Drawing.Size(693, 613)
        Me.form_sentiments_complaints_message_panel.TabIndex = 2
        '
        'form_sentiments_tabcontrol_complaints
        '
        Me.form_sentiments_tabcontrol_complaints.Controls.Add(Me.form_sentiments_complaints_message_panel)
        Me.form_sentiments_tabcontrol_complaints.Location = New System.Drawing.Point(4, 32)
        Me.form_sentiments_tabcontrol_complaints.Name = "form_sentiments_tabcontrol_complaints"
        Me.form_sentiments_tabcontrol_complaints.Padding = New System.Windows.Forms.Padding(3)
        Me.form_sentiments_tabcontrol_complaints.Size = New System.Drawing.Size(698, 618)
        Me.form_sentiments_tabcontrol_complaints.TabIndex = 1
        Me.form_sentiments_tabcontrol_complaints.Text = "Complaint"
        Me.form_sentiments_tabcontrol_complaints.UseVisualStyleBackColor = True
        '
        'form_sentiments_all_message_panel
        '
        Me.form_sentiments_all_message_panel.AutoScroll = True
        Me.form_sentiments_all_message_panel.Cursor = System.Windows.Forms.Cursors.Default
        Me.form_sentiments_all_message_panel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_all_message_panel.Location = New System.Drawing.Point(3, 2)
        Me.form_sentiments_all_message_panel.Name = "form_sentiments_all_message_panel"
        Me.form_sentiments_all_message_panel.Size = New System.Drawing.Size(693, 613)
        Me.form_sentiments_all_message_panel.TabIndex = 0
        '
        'form_sentiments_tabcontrol_all_sentiments
        '
        Me.form_sentiments_tabcontrol_all_sentiments.Controls.Add(Me.form_sentiments_all_message_panel)
        Me.form_sentiments_tabcontrol_all_sentiments.Font = New System.Drawing.Font("Arial Narrow", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_tabcontrol_all_sentiments.Location = New System.Drawing.Point(4, 32)
        Me.form_sentiments_tabcontrol_all_sentiments.Name = "form_sentiments_tabcontrol_all_sentiments"
        Me.form_sentiments_tabcontrol_all_sentiments.Padding = New System.Windows.Forms.Padding(3)
        Me.form_sentiments_tabcontrol_all_sentiments.Size = New System.Drawing.Size(698, 618)
        Me.form_sentiments_tabcontrol_all_sentiments.TabIndex = 0
        Me.form_sentiments_tabcontrol_all_sentiments.Text = "All Sentiments"
        Me.form_sentiments_tabcontrol_all_sentiments.UseVisualStyleBackColor = True
        '
        'form_sentiments_tabcontrol_feedbacks
        '
        Me.form_sentiments_tabcontrol_feedbacks.Controls.Add(Me.form_sentiments_feedbacks_message_panel)
        Me.form_sentiments_tabcontrol_feedbacks.Location = New System.Drawing.Point(4, 32)
        Me.form_sentiments_tabcontrol_feedbacks.Name = "form_sentiments_tabcontrol_feedbacks"
        Me.form_sentiments_tabcontrol_feedbacks.Size = New System.Drawing.Size(698, 618)
        Me.form_sentiments_tabcontrol_feedbacks.TabIndex = 2
        Me.form_sentiments_tabcontrol_feedbacks.Text = "Feedback"
        Me.form_sentiments_tabcontrol_feedbacks.UseVisualStyleBackColor = True
        '
        'form_sentiments_feedbacks_message_panel
        '
        Me.form_sentiments_feedbacks_message_panel.AutoScroll = True
        Me.form_sentiments_feedbacks_message_panel.Cursor = System.Windows.Forms.Cursors.Default
        Me.form_sentiments_feedbacks_message_panel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!)
        Me.form_sentiments_feedbacks_message_panel.Location = New System.Drawing.Point(3, 3)
        Me.form_sentiments_feedbacks_message_panel.Name = "form_sentiments_feedbacks_message_panel"
        Me.form_sentiments_feedbacks_message_panel.Size = New System.Drawing.Size(693, 613)
        Me.form_sentiments_feedbacks_message_panel.TabIndex = 2
        '
        'form_sentiments_tabcontrol_suggestions
        '
        Me.form_sentiments_tabcontrol_suggestions.Controls.Add(Me.form_sentiments_suggestions_message_panel)
        Me.form_sentiments_tabcontrol_suggestions.Location = New System.Drawing.Point(4, 32)
        Me.form_sentiments_tabcontrol_suggestions.Name = "form_sentiments_tabcontrol_suggestions"
        Me.form_sentiments_tabcontrol_suggestions.Size = New System.Drawing.Size(698, 618)
        Me.form_sentiments_tabcontrol_suggestions.TabIndex = 3
        Me.form_sentiments_tabcontrol_suggestions.Text = "Suggestion"
        Me.form_sentiments_tabcontrol_suggestions.UseVisualStyleBackColor = True
        '
        'form_sentiments_suggestions_message_panel
        '
        Me.form_sentiments_suggestions_message_panel.AutoScroll = True
        Me.form_sentiments_suggestions_message_panel.Cursor = System.Windows.Forms.Cursors.Default
        Me.form_sentiments_suggestions_message_panel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!)
        Me.form_sentiments_suggestions_message_panel.Location = New System.Drawing.Point(4, 3)
        Me.form_sentiments_suggestions_message_panel.Name = "form_sentiments_suggestions_message_panel"
        Me.form_sentiments_suggestions_message_panel.Size = New System.Drawing.Size(693, 613)
        Me.form_sentiments_suggestions_message_panel.TabIndex = 2
        '
        'form_sentiments_tabcontrol
        '
        Me.form_sentiments_tabcontrol.Controls.Add(Me.form_sentiments_tabcontrol_all_sentiments)
        Me.form_sentiments_tabcontrol.Controls.Add(Me.form_sentiments_tabcontrol_complaints)
        Me.form_sentiments_tabcontrol.Controls.Add(Me.form_sentiments_tabcontrol_feedbacks)
        Me.form_sentiments_tabcontrol.Controls.Add(Me.form_sentiments_tabcontrol_suggestions)
        Me.form_sentiments_tabcontrol.Controls.Add(Me.form_sentiments_tabcontrol_others)
        Me.form_sentiments_tabcontrol.Cursor = System.Windows.Forms.Cursors.Hand
        Me.form_sentiments_tabcontrol.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_tabcontrol.ItemSize = New System.Drawing.Size(134, 28)
        Me.form_sentiments_tabcontrol.Location = New System.Drawing.Point(229, 57)
        Me.form_sentiments_tabcontrol.Name = "form_sentiments_tabcontrol"
        Me.form_sentiments_tabcontrol.SelectedIndex = 0
        Me.form_sentiments_tabcontrol.Size = New System.Drawing.Size(706, 654)
        Me.form_sentiments_tabcontrol.SizeMode = System.Windows.Forms.TabSizeMode.FillToRight
        Me.form_sentiments_tabcontrol.TabIndex = 34
        '
        'form_sentiments_tabcontrol_others
        '
        Me.form_sentiments_tabcontrol_others.Controls.Add(Me.form_sentiments_others_message_panel)
        Me.form_sentiments_tabcontrol_others.Location = New System.Drawing.Point(4, 32)
        Me.form_sentiments_tabcontrol_others.Name = "form_sentiments_tabcontrol_others"
        Me.form_sentiments_tabcontrol_others.Size = New System.Drawing.Size(698, 618)
        Me.form_sentiments_tabcontrol_others.TabIndex = 4
        Me.form_sentiments_tabcontrol_others.Text = "Others"
        Me.form_sentiments_tabcontrol_others.UseVisualStyleBackColor = True
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox1.BackgroundImage = Global.Tambayan_Ng_Tinig.My.Resources.Resources.tntlogo
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Location = New System.Drawing.Point(25, 20)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(170, 170)
        Me.PictureBox1.TabIndex = 39
        Me.PictureBox1.TabStop = False
        '
        'Timer1
        '
        Me.Timer1.Interval = 50
        '
        'form_sentiments_gb_piechart
        '
        Me.form_sentiments_gb_piechart.BackColor = System.Drawing.Color.NavajoWhite
        Me.form_sentiments_gb_piechart.BorderColor = System.Drawing.Color.Transparent
        Me.form_sentiments_gb_piechart.BorderThickness = 5
        Me.form_sentiments_gb_piechart.Controls.Add(Me.form_sentiments_listview_lbl_avgresponse)
        Me.form_sentiments_gb_piechart.Controls.Add(Me.form_sentiments_MYGB_myprofile_menu)
        Me.form_sentiments_gb_piechart.Controls.Add(Me.form_sentiments_button_datasummary)
        Me.form_sentiments_gb_piechart.Controls.Add(Me.form_sentiments_gb_overviewreport)
        Me.form_sentiments_gb_piechart.Controls.Add(Me.form_sentiments_piechart_display)
        Me.form_sentiments_gb_piechart.Controls.Add(Me.form_sentiments_text_box_number_of_sentiment)
        Me.form_sentiments_gb_piechart.Controls.Add(Me.form_sentiments_lbl_number_of_category)
        Me.form_sentiments_gb_piechart.Location = New System.Drawing.Point(935, 57)
        Me.form_sentiments_gb_piechart.Name = "form_sentiments_gb_piechart"
        Me.form_sentiments_gb_piechart.Size = New System.Drawing.Size(361, 654)
        Me.form_sentiments_gb_piechart.TabIndex = 36
        Me.form_sentiments_gb_piechart.TabStop = False
        '
        'form_sentiments_listview_lbl_avgresponse
        '
        Me.form_sentiments_listview_lbl_avgresponse.AutoSize = True
        Me.form_sentiments_listview_lbl_avgresponse.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_listview_lbl_avgresponse.Location = New System.Drawing.Point(45, 600)
        Me.form_sentiments_listview_lbl_avgresponse.Name = "form_sentiments_listview_lbl_avgresponse"
        Me.form_sentiments_listview_lbl_avgresponse.Size = New System.Drawing.Size(191, 20)
        Me.form_sentiments_listview_lbl_avgresponse.TabIndex = 31
        Me.form_sentiments_listview_lbl_avgresponse.Text = "Average Speed of Answering:"
        Me.form_sentiments_listview_lbl_avgresponse.Visible = False
        '
        'form_sentiments_MYGB_myprofile_menu
        '
        Me.form_sentiments_MYGB_myprofile_menu.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.form_sentiments_MYGB_myprofile_menu.BorderColor = System.Drawing.Color.Black
        Me.form_sentiments_MYGB_myprofile_menu.BorderThickness = 1
        Me.form_sentiments_MYGB_myprofile_menu.Controls.Add(Me.form_sentiments_MYGB_myprofile_menu_BTN_trashbin)
        Me.form_sentiments_MYGB_myprofile_menu.Controls.Add(Me.form_sentiments_MYGB_myprofile_menu_BTN_myprofile)
        Me.form_sentiments_MYGB_myprofile_menu.Controls.Add(Me.form_sentiments_MYGB_myprofile_menu_BTN_myactivitylogs)
        Me.form_sentiments_MYGB_myprofile_menu.Controls.Add(Me.form_sentiments_MYGB_myprofile_menu_BTN_logout)
        Me.form_sentiments_MYGB_myprofile_menu.Location = New System.Drawing.Point(158, 0)
        Me.form_sentiments_MYGB_myprofile_menu.Name = "form_sentiments_MYGB_myprofile_menu"
        Me.form_sentiments_MYGB_myprofile_menu.Size = New System.Drawing.Size(203, 181)
        Me.form_sentiments_MYGB_myprofile_menu.TabIndex = 30
        Me.form_sentiments_MYGB_myprofile_menu.TabStop = False
        Me.form_sentiments_MYGB_myprofile_menu.Visible = False
        '
        'form_sentiments_MYGB_myprofile_menu_BTN_trashbin
        '
        Me.form_sentiments_MYGB_myprofile_menu_BTN_trashbin.BackColor = System.Drawing.Color.Firebrick
        Me.form_sentiments_MYGB_myprofile_menu_BTN_trashbin.Cursor = System.Windows.Forms.Cursors.Hand
        Me.form_sentiments_MYGB_myprofile_menu_BTN_trashbin.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.form_sentiments_MYGB_myprofile_menu_BTN_trashbin.Font = New System.Drawing.Font("Arial", 8.25!)
        Me.form_sentiments_MYGB_myprofile_menu_BTN_trashbin.ForeColor = System.Drawing.SystemColors.Control
        Me.form_sentiments_MYGB_myprofile_menu_BTN_trashbin.Location = New System.Drawing.Point(31, 79)
        Me.form_sentiments_MYGB_myprofile_menu_BTN_trashbin.Name = "form_sentiments_MYGB_myprofile_menu_BTN_trashbin"
        Me.form_sentiments_MYGB_myprofile_menu_BTN_trashbin.Size = New System.Drawing.Size(145, 23)
        Me.form_sentiments_MYGB_myprofile_menu_BTN_trashbin.TabIndex = 3
        Me.form_sentiments_MYGB_myprofile_menu_BTN_trashbin.Text = "Trash Bin"
        Me.form_sentiments_MYGB_myprofile_menu_BTN_trashbin.UseVisualStyleBackColor = False
        Me.form_sentiments_MYGB_myprofile_menu_BTN_trashbin.Visible = False
        '
        'form_sentiments_MYGB_myprofile_menu_BTN_myprofile
        '
        Me.form_sentiments_MYGB_myprofile_menu_BTN_myprofile.BackColor = System.Drawing.Color.NavajoWhite
        Me.form_sentiments_MYGB_myprofile_menu_BTN_myprofile.Cursor = System.Windows.Forms.Cursors.Hand
        Me.form_sentiments_MYGB_myprofile_menu_BTN_myprofile.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.form_sentiments_MYGB_myprofile_menu_BTN_myprofile.Font = New System.Drawing.Font("Arial", 8.25!)
        Me.form_sentiments_MYGB_myprofile_menu_BTN_myprofile.Location = New System.Drawing.Point(31, 22)
        Me.form_sentiments_MYGB_myprofile_menu_BTN_myprofile.Name = "form_sentiments_MYGB_myprofile_menu_BTN_myprofile"
        Me.form_sentiments_MYGB_myprofile_menu_BTN_myprofile.Size = New System.Drawing.Size(145, 23)
        Me.form_sentiments_MYGB_myprofile_menu_BTN_myprofile.TabIndex = 2
        Me.form_sentiments_MYGB_myprofile_menu_BTN_myprofile.Text = "My Profile"
        Me.form_sentiments_MYGB_myprofile_menu_BTN_myprofile.UseVisualStyleBackColor = False
        '
        'form_sentiments_MYGB_myprofile_menu_BTN_myactivitylogs
        '
        Me.form_sentiments_MYGB_myprofile_menu_BTN_myactivitylogs.BackColor = System.Drawing.Color.NavajoWhite
        Me.form_sentiments_MYGB_myprofile_menu_BTN_myactivitylogs.Cursor = System.Windows.Forms.Cursors.Hand
        Me.form_sentiments_MYGB_myprofile_menu_BTN_myactivitylogs.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.form_sentiments_MYGB_myprofile_menu_BTN_myactivitylogs.Font = New System.Drawing.Font("Arial", 8.25!)
        Me.form_sentiments_MYGB_myprofile_menu_BTN_myactivitylogs.Location = New System.Drawing.Point(31, 50)
        Me.form_sentiments_MYGB_myprofile_menu_BTN_myactivitylogs.Name = "form_sentiments_MYGB_myprofile_menu_BTN_myactivitylogs"
        Me.form_sentiments_MYGB_myprofile_menu_BTN_myactivitylogs.Size = New System.Drawing.Size(145, 23)
        Me.form_sentiments_MYGB_myprofile_menu_BTN_myactivitylogs.TabIndex = 1
        Me.form_sentiments_MYGB_myprofile_menu_BTN_myactivitylogs.Text = "My Activity Logs"
        Me.form_sentiments_MYGB_myprofile_menu_BTN_myactivitylogs.UseVisualStyleBackColor = False
        '
        'form_sentiments_MYGB_myprofile_menu_BTN_logout
        '
        Me.form_sentiments_MYGB_myprofile_menu_BTN_logout.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.form_sentiments_MYGB_myprofile_menu_BTN_logout.Cursor = System.Windows.Forms.Cursors.Hand
        Me.form_sentiments_MYGB_myprofile_menu_BTN_logout.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.form_sentiments_MYGB_myprofile_menu_BTN_logout.Font = New System.Drawing.Font("Arial", 9.25!, System.Drawing.FontStyle.Bold)
        Me.form_sentiments_MYGB_myprofile_menu_BTN_logout.ForeColor = System.Drawing.Color.White
        Me.form_sentiments_MYGB_myprofile_menu_BTN_logout.Location = New System.Drawing.Point(31, 114)
        Me.form_sentiments_MYGB_myprofile_menu_BTN_logout.Name = "form_sentiments_MYGB_myprofile_menu_BTN_logout"
        Me.form_sentiments_MYGB_myprofile_menu_BTN_logout.Size = New System.Drawing.Size(145, 42)
        Me.form_sentiments_MYGB_myprofile_menu_BTN_logout.TabIndex = 0
        Me.form_sentiments_MYGB_myprofile_menu_BTN_logout.Text = "Log out"
        Me.form_sentiments_MYGB_myprofile_menu_BTN_logout.UseVisualStyleBackColor = False
        '
        'form_sentiments_button_datasummary
        '
        Me.form_sentiments_button_datasummary.BackgroundImage = Global.Tambayan_Ng_Tinig.My.Resources.Resources.list0_removebg_preview
        Me.form_sentiments_button_datasummary.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.form_sentiments_button_datasummary.Cursor = System.Windows.Forms.Cursors.Hand
        Me.form_sentiments_button_datasummary.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.form_sentiments_button_datasummary.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_button_datasummary.ForeColor = System.Drawing.Color.NavajoWhite
        Me.form_sentiments_button_datasummary.Location = New System.Drawing.Point(325, 5)
        Me.form_sentiments_button_datasummary.Name = "form_sentiments_button_datasummary"
        Me.form_sentiments_button_datasummary.Size = New System.Drawing.Size(30, 30)
        Me.form_sentiments_button_datasummary.TabIndex = 0
        Me.form_sentiments_button_datasummary.UseVisualStyleBackColor = True
        '
        'form_sentiments_gb_overviewreport
        '
        Me.form_sentiments_gb_overviewreport.BackColor = System.Drawing.Color.NavajoWhite
        Me.form_sentiments_gb_overviewreport.BorderColor = System.Drawing.Color.Transparent
        Me.form_sentiments_gb_overviewreport.BorderThickness = 0
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_gb_onhold_percent_container)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_label_onhold)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_label_onhold_percent)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_gb_onhold_no_container)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_label_onhold_no)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_gb_denied_denied_container)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_label_denied)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_label_denied_percent)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_gb_resolved_percent_container)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_gb_denied_no_container)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_label_denied_no)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_label_resolved)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_label_resolved_percent)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_gb_redirected_percent_container)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_gb_resolved_no_container)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_label_resolved_no)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_label_redirected)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_label_redirected_percent)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_gb_processing_percent_container)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_gb_redirected_no_container)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_label_redirected_no)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_label_processing)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_label_processing_percent)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_gb_approved_percent_container)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_gb_processing_no_container)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_label_processing_no)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_label_approved)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_label_approved_percent)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_gb_acknowledged_percent_container)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_gb_approved_no_container)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_label_approved_no)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_label_acknowledged)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_label_acknowledged_percent)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_gb_submitted_percent_container)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_gb_acknowledged_no_container)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_label_acknowledged_no)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_label_submitted_percent)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_gb_submitted_no_container)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_label_submitted_no)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_label_submitted)
        Me.form_sentiments_gb_overviewreport.Controls.Add(Me.form_sentiments_label_overviewreport)
        Me.form_sentiments_gb_overviewreport.Location = New System.Drawing.Point(6, 19)
        Me.form_sentiments_gb_overviewreport.Name = "form_sentiments_gb_overviewreport"
        Me.form_sentiments_gb_overviewreport.Size = New System.Drawing.Size(349, 521)
        Me.form_sentiments_gb_overviewreport.TabIndex = 28
        Me.form_sentiments_gb_overviewreport.TabStop = False
        '
        'form_sentiments_gb_onhold_percent_container
        '
        Me.form_sentiments_gb_onhold_percent_container.BorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.form_sentiments_gb_onhold_percent_container.BorderThickness = 1
        Me.form_sentiments_gb_onhold_percent_container.Controls.Add(Me.form_sentiments_label_onhold_percent_display)
        Me.form_sentiments_gb_onhold_percent_container.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_gb_onhold_percent_container.Location = New System.Drawing.Point(253, 296)
        Me.form_sentiments_gb_onhold_percent_container.Name = "form_sentiments_gb_onhold_percent_container"
        Me.form_sentiments_gb_onhold_percent_container.Size = New System.Drawing.Size(49, 26)
        Me.form_sentiments_gb_onhold_percent_container.TabIndex = 68
        Me.form_sentiments_gb_onhold_percent_container.TabStop = False
        '
        'form_sentiments_label_onhold_percent_display
        '
        Me.form_sentiments_label_onhold_percent_display.AutoSize = True
        Me.form_sentiments_label_onhold_percent_display.BackColor = System.Drawing.Color.Transparent
        Me.form_sentiments_label_onhold_percent_display.Location = New System.Drawing.Point(4, 5)
        Me.form_sentiments_label_onhold_percent_display.Name = "form_sentiments_label_onhold_percent_display"
        Me.form_sentiments_label_onhold_percent_display.Size = New System.Drawing.Size(42, 20)
        Me.form_sentiments_label_onhold_percent_display.TabIndex = 4
        Me.form_sentiments_label_onhold_percent_display.Text = "100%"
        '
        'form_sentiments_label_onhold
        '
        Me.form_sentiments_label_onhold.AutoSize = True
        Me.form_sentiments_label_onhold.BackColor = System.Drawing.Color.Transparent
        Me.form_sentiments_label_onhold.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_label_onhold.Location = New System.Drawing.Point(49, 272)
        Me.form_sentiments_label_onhold.Name = "form_sentiments_label_onhold"
        Me.form_sentiments_label_onhold.Size = New System.Drawing.Size(60, 20)
        Me.form_sentiments_label_onhold.TabIndex = 66
        Me.form_sentiments_label_onhold.Text = "On Hold"
        '
        'form_sentiments_label_onhold_percent
        '
        Me.form_sentiments_label_onhold_percent.AutoSize = True
        Me.form_sentiments_label_onhold_percent.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_label_onhold_percent.Location = New System.Drawing.Point(197, 302)
        Me.form_sentiments_label_onhold_percent.Name = "form_sentiments_label_onhold_percent"
        Me.form_sentiments_label_onhold_percent.Size = New System.Drawing.Size(63, 20)
        Me.form_sentiments_label_onhold_percent.TabIndex = 69
        Me.form_sentiments_label_onhold_percent.Text = "Percent: "
        '
        'form_sentiments_gb_onhold_no_container
        '
        Me.form_sentiments_gb_onhold_no_container.BorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.form_sentiments_gb_onhold_no_container.BorderThickness = 1
        Me.form_sentiments_gb_onhold_no_container.Controls.Add(Me.form_sentiments_label_onhold_no_display)
        Me.form_sentiments_gb_onhold_no_container.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_gb_onhold_no_container.Location = New System.Drawing.Point(106, 296)
        Me.form_sentiments_gb_onhold_no_container.Name = "form_sentiments_gb_onhold_no_container"
        Me.form_sentiments_gb_onhold_no_container.Size = New System.Drawing.Size(77, 26)
        Me.form_sentiments_gb_onhold_no_container.TabIndex = 67
        Me.form_sentiments_gb_onhold_no_container.TabStop = False
        '
        'form_sentiments_label_onhold_no_display
        '
        Me.form_sentiments_label_onhold_no_display.AutoSize = True
        Me.form_sentiments_label_onhold_no_display.BackColor = System.Drawing.Color.Transparent
        Me.form_sentiments_label_onhold_no_display.Location = New System.Drawing.Point(7, 5)
        Me.form_sentiments_label_onhold_no_display.Name = "form_sentiments_label_onhold_no_display"
        Me.form_sentiments_label_onhold_no_display.Size = New System.Drawing.Size(65, 20)
        Me.form_sentiments_label_onhold_no_display.TabIndex = 3
        Me.form_sentiments_label_onhold_no_display.Text = "99999999"
        Me.form_sentiments_label_onhold_no_display.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'form_sentiments_label_onhold_no
        '
        Me.form_sentiments_label_onhold_no.AutoSize = True
        Me.form_sentiments_label_onhold_no.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_label_onhold_no.Location = New System.Drawing.Point(73, 302)
        Me.form_sentiments_label_onhold_no.Name = "form_sentiments_label_onhold_no"
        Me.form_sentiments_label_onhold_no.Size = New System.Drawing.Size(38, 20)
        Me.form_sentiments_label_onhold_no.TabIndex = 65
        Me.form_sentiments_label_onhold_no.Text = "No.: "
        '
        'form_sentiments_gb_denied_denied_container
        '
        Me.form_sentiments_gb_denied_denied_container.BorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.form_sentiments_gb_denied_denied_container.BorderThickness = 1
        Me.form_sentiments_gb_denied_denied_container.Controls.Add(Me.form_sentiments_label_denied_percent_display)
        Me.form_sentiments_gb_denied_denied_container.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_gb_denied_denied_container.Location = New System.Drawing.Point(251, 466)
        Me.form_sentiments_gb_denied_denied_container.Name = "form_sentiments_gb_denied_denied_container"
        Me.form_sentiments_gb_denied_denied_container.Size = New System.Drawing.Size(49, 26)
        Me.form_sentiments_gb_denied_denied_container.TabIndex = 63
        Me.form_sentiments_gb_denied_denied_container.TabStop = False
        '
        'form_sentiments_label_denied_percent_display
        '
        Me.form_sentiments_label_denied_percent_display.AutoSize = True
        Me.form_sentiments_label_denied_percent_display.BackColor = System.Drawing.Color.Transparent
        Me.form_sentiments_label_denied_percent_display.Location = New System.Drawing.Point(4, 6)
        Me.form_sentiments_label_denied_percent_display.Name = "form_sentiments_label_denied_percent_display"
        Me.form_sentiments_label_denied_percent_display.Size = New System.Drawing.Size(42, 20)
        Me.form_sentiments_label_denied_percent_display.TabIndex = 7
        Me.form_sentiments_label_denied_percent_display.Text = "100%"
        '
        'form_sentiments_label_denied
        '
        Me.form_sentiments_label_denied.AutoSize = True
        Me.form_sentiments_label_denied.BackColor = System.Drawing.Color.Transparent
        Me.form_sentiments_label_denied.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_label_denied.Location = New System.Drawing.Point(49, 442)
        Me.form_sentiments_label_denied.Name = "form_sentiments_label_denied"
        Me.form_sentiments_label_denied.Size = New System.Drawing.Size(52, 20)
        Me.form_sentiments_label_denied.TabIndex = 60
        Me.form_sentiments_label_denied.Text = "Denied"
        '
        'form_sentiments_label_denied_percent
        '
        Me.form_sentiments_label_denied_percent.AutoSize = True
        Me.form_sentiments_label_denied_percent.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_label_denied_percent.Location = New System.Drawing.Point(195, 472)
        Me.form_sentiments_label_denied_percent.Name = "form_sentiments_label_denied_percent"
        Me.form_sentiments_label_denied_percent.Size = New System.Drawing.Size(63, 20)
        Me.form_sentiments_label_denied_percent.TabIndex = 64
        Me.form_sentiments_label_denied_percent.Text = "Percent: "
        '
        'form_sentiments_gb_resolved_percent_container
        '
        Me.form_sentiments_gb_resolved_percent_container.BorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.form_sentiments_gb_resolved_percent_container.BorderThickness = 1
        Me.form_sentiments_gb_resolved_percent_container.Controls.Add(Me.form_sentiments_label_resolved_percent_display)
        Me.form_sentiments_gb_resolved_percent_container.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_gb_resolved_percent_container.Location = New System.Drawing.Point(251, 409)
        Me.form_sentiments_gb_resolved_percent_container.Name = "form_sentiments_gb_resolved_percent_container"
        Me.form_sentiments_gb_resolved_percent_container.Size = New System.Drawing.Size(49, 26)
        Me.form_sentiments_gb_resolved_percent_container.TabIndex = 58
        Me.form_sentiments_gb_resolved_percent_container.TabStop = False
        '
        'form_sentiments_label_resolved_percent_display
        '
        Me.form_sentiments_label_resolved_percent_display.AutoSize = True
        Me.form_sentiments_label_resolved_percent_display.BackColor = System.Drawing.Color.Transparent
        Me.form_sentiments_label_resolved_percent_display.Location = New System.Drawing.Point(4, 5)
        Me.form_sentiments_label_resolved_percent_display.Name = "form_sentiments_label_resolved_percent_display"
        Me.form_sentiments_label_resolved_percent_display.Size = New System.Drawing.Size(42, 20)
        Me.form_sentiments_label_resolved_percent_display.TabIndex = 6
        Me.form_sentiments_label_resolved_percent_display.Text = "100%"
        '
        'form_sentiments_gb_denied_no_container
        '
        Me.form_sentiments_gb_denied_no_container.BorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.form_sentiments_gb_denied_no_container.BorderThickness = 1
        Me.form_sentiments_gb_denied_no_container.Controls.Add(Me.form_sentiments_label_denied_no_display)
        Me.form_sentiments_gb_denied_no_container.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_gb_denied_no_container.Location = New System.Drawing.Point(104, 466)
        Me.form_sentiments_gb_denied_no_container.Name = "form_sentiments_gb_denied_no_container"
        Me.form_sentiments_gb_denied_no_container.Size = New System.Drawing.Size(77, 26)
        Me.form_sentiments_gb_denied_no_container.TabIndex = 62
        Me.form_sentiments_gb_denied_no_container.TabStop = False
        '
        'form_sentiments_label_denied_no_display
        '
        Me.form_sentiments_label_denied_no_display.AutoSize = True
        Me.form_sentiments_label_denied_no_display.BackColor = System.Drawing.Color.Transparent
        Me.form_sentiments_label_denied_no_display.Location = New System.Drawing.Point(7, 5)
        Me.form_sentiments_label_denied_no_display.Name = "form_sentiments_label_denied_no_display"
        Me.form_sentiments_label_denied_no_display.Size = New System.Drawing.Size(65, 20)
        Me.form_sentiments_label_denied_no_display.TabIndex = 6
        Me.form_sentiments_label_denied_no_display.Text = "99999999"
        Me.form_sentiments_label_denied_no_display.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'form_sentiments_label_denied_no
        '
        Me.form_sentiments_label_denied_no.AutoSize = True
        Me.form_sentiments_label_denied_no.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_label_denied_no.Location = New System.Drawing.Point(71, 472)
        Me.form_sentiments_label_denied_no.Name = "form_sentiments_label_denied_no"
        Me.form_sentiments_label_denied_no.Size = New System.Drawing.Size(38, 20)
        Me.form_sentiments_label_denied_no.TabIndex = 61
        Me.form_sentiments_label_denied_no.Text = "No.: "
        '
        'form_sentiments_label_resolved
        '
        Me.form_sentiments_label_resolved.AutoSize = True
        Me.form_sentiments_label_resolved.BackColor = System.Drawing.Color.Transparent
        Me.form_sentiments_label_resolved.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_label_resolved.Location = New System.Drawing.Point(48, 385)
        Me.form_sentiments_label_resolved.Name = "form_sentiments_label_resolved"
        Me.form_sentiments_label_resolved.Size = New System.Drawing.Size(66, 20)
        Me.form_sentiments_label_resolved.TabIndex = 55
        Me.form_sentiments_label_resolved.Text = "Resolved"
        '
        'form_sentiments_label_resolved_percent
        '
        Me.form_sentiments_label_resolved_percent.AutoSize = True
        Me.form_sentiments_label_resolved_percent.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_label_resolved_percent.Location = New System.Drawing.Point(195, 415)
        Me.form_sentiments_label_resolved_percent.Name = "form_sentiments_label_resolved_percent"
        Me.form_sentiments_label_resolved_percent.Size = New System.Drawing.Size(63, 20)
        Me.form_sentiments_label_resolved_percent.TabIndex = 59
        Me.form_sentiments_label_resolved_percent.Text = "Percent: "
        '
        'form_sentiments_gb_redirected_percent_container
        '
        Me.form_sentiments_gb_redirected_percent_container.BorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.form_sentiments_gb_redirected_percent_container.BorderThickness = 1
        Me.form_sentiments_gb_redirected_percent_container.Controls.Add(Me.form_sentiments_label_redirected_percent_display)
        Me.form_sentiments_gb_redirected_percent_container.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_gb_redirected_percent_container.Location = New System.Drawing.Point(251, 352)
        Me.form_sentiments_gb_redirected_percent_container.Name = "form_sentiments_gb_redirected_percent_container"
        Me.form_sentiments_gb_redirected_percent_container.Size = New System.Drawing.Size(49, 26)
        Me.form_sentiments_gb_redirected_percent_container.TabIndex = 53
        Me.form_sentiments_gb_redirected_percent_container.TabStop = False
        '
        'form_sentiments_label_redirected_percent_display
        '
        Me.form_sentiments_label_redirected_percent_display.AutoSize = True
        Me.form_sentiments_label_redirected_percent_display.BackColor = System.Drawing.Color.Transparent
        Me.form_sentiments_label_redirected_percent_display.Location = New System.Drawing.Point(4, 5)
        Me.form_sentiments_label_redirected_percent_display.Name = "form_sentiments_label_redirected_percent_display"
        Me.form_sentiments_label_redirected_percent_display.Size = New System.Drawing.Size(42, 20)
        Me.form_sentiments_label_redirected_percent_display.TabIndex = 5
        Me.form_sentiments_label_redirected_percent_display.Text = "100%"
        '
        'form_sentiments_gb_resolved_no_container
        '
        Me.form_sentiments_gb_resolved_no_container.BorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.form_sentiments_gb_resolved_no_container.BorderThickness = 1
        Me.form_sentiments_gb_resolved_no_container.Controls.Add(Me.form_sentiments_label_resolved_no_display)
        Me.form_sentiments_gb_resolved_no_container.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_gb_resolved_no_container.Location = New System.Drawing.Point(104, 409)
        Me.form_sentiments_gb_resolved_no_container.Name = "form_sentiments_gb_resolved_no_container"
        Me.form_sentiments_gb_resolved_no_container.Size = New System.Drawing.Size(77, 26)
        Me.form_sentiments_gb_resolved_no_container.TabIndex = 57
        Me.form_sentiments_gb_resolved_no_container.TabStop = False
        '
        'form_sentiments_label_resolved_no_display
        '
        Me.form_sentiments_label_resolved_no_display.AutoSize = True
        Me.form_sentiments_label_resolved_no_display.BackColor = System.Drawing.Color.Transparent
        Me.form_sentiments_label_resolved_no_display.Location = New System.Drawing.Point(7, 5)
        Me.form_sentiments_label_resolved_no_display.Name = "form_sentiments_label_resolved_no_display"
        Me.form_sentiments_label_resolved_no_display.Size = New System.Drawing.Size(65, 20)
        Me.form_sentiments_label_resolved_no_display.TabIndex = 5
        Me.form_sentiments_label_resolved_no_display.Text = "99999999"
        Me.form_sentiments_label_resolved_no_display.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'form_sentiments_label_resolved_no
        '
        Me.form_sentiments_label_resolved_no.AutoSize = True
        Me.form_sentiments_label_resolved_no.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_label_resolved_no.Location = New System.Drawing.Point(71, 415)
        Me.form_sentiments_label_resolved_no.Name = "form_sentiments_label_resolved_no"
        Me.form_sentiments_label_resolved_no.Size = New System.Drawing.Size(38, 20)
        Me.form_sentiments_label_resolved_no.TabIndex = 56
        Me.form_sentiments_label_resolved_no.Text = "No.: "
        '
        'form_sentiments_label_redirected
        '
        Me.form_sentiments_label_redirected.AutoSize = True
        Me.form_sentiments_label_redirected.BackColor = System.Drawing.Color.Transparent
        Me.form_sentiments_label_redirected.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_label_redirected.Location = New System.Drawing.Point(48, 328)
        Me.form_sentiments_label_redirected.Name = "form_sentiments_label_redirected"
        Me.form_sentiments_label_redirected.Size = New System.Drawing.Size(75, 20)
        Me.form_sentiments_label_redirected.TabIndex = 50
        Me.form_sentiments_label_redirected.Text = "Redirected"
        '
        'form_sentiments_label_redirected_percent
        '
        Me.form_sentiments_label_redirected_percent.AutoSize = True
        Me.form_sentiments_label_redirected_percent.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_label_redirected_percent.Location = New System.Drawing.Point(195, 358)
        Me.form_sentiments_label_redirected_percent.Name = "form_sentiments_label_redirected_percent"
        Me.form_sentiments_label_redirected_percent.Size = New System.Drawing.Size(63, 20)
        Me.form_sentiments_label_redirected_percent.TabIndex = 54
        Me.form_sentiments_label_redirected_percent.Text = "Percent: "
        '
        'form_sentiments_gb_processing_percent_container
        '
        Me.form_sentiments_gb_processing_percent_container.BorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.form_sentiments_gb_processing_percent_container.BorderThickness = 1
        Me.form_sentiments_gb_processing_percent_container.Controls.Add(Me.form_sentiments_label_processing_percent_display)
        Me.form_sentiments_gb_processing_percent_container.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_gb_processing_percent_container.Location = New System.Drawing.Point(251, 240)
        Me.form_sentiments_gb_processing_percent_container.Name = "form_sentiments_gb_processing_percent_container"
        Me.form_sentiments_gb_processing_percent_container.Size = New System.Drawing.Size(49, 26)
        Me.form_sentiments_gb_processing_percent_container.TabIndex = 48
        Me.form_sentiments_gb_processing_percent_container.TabStop = False
        '
        'form_sentiments_label_processing_percent_display
        '
        Me.form_sentiments_label_processing_percent_display.AutoSize = True
        Me.form_sentiments_label_processing_percent_display.BackColor = System.Drawing.Color.Transparent
        Me.form_sentiments_label_processing_percent_display.Location = New System.Drawing.Point(4, 5)
        Me.form_sentiments_label_processing_percent_display.Name = "form_sentiments_label_processing_percent_display"
        Me.form_sentiments_label_processing_percent_display.Size = New System.Drawing.Size(42, 20)
        Me.form_sentiments_label_processing_percent_display.TabIndex = 4
        Me.form_sentiments_label_processing_percent_display.Text = "100%"
        '
        'form_sentiments_gb_redirected_no_container
        '
        Me.form_sentiments_gb_redirected_no_container.BorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.form_sentiments_gb_redirected_no_container.BorderThickness = 1
        Me.form_sentiments_gb_redirected_no_container.Controls.Add(Me.form_sentiments_label_redirected_no_display)
        Me.form_sentiments_gb_redirected_no_container.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_gb_redirected_no_container.Location = New System.Drawing.Point(104, 352)
        Me.form_sentiments_gb_redirected_no_container.Name = "form_sentiments_gb_redirected_no_container"
        Me.form_sentiments_gb_redirected_no_container.Size = New System.Drawing.Size(79, 26)
        Me.form_sentiments_gb_redirected_no_container.TabIndex = 52
        Me.form_sentiments_gb_redirected_no_container.TabStop = False
        '
        'form_sentiments_label_redirected_no_display
        '
        Me.form_sentiments_label_redirected_no_display.AutoSize = True
        Me.form_sentiments_label_redirected_no_display.BackColor = System.Drawing.Color.Transparent
        Me.form_sentiments_label_redirected_no_display.Location = New System.Drawing.Point(7, 5)
        Me.form_sentiments_label_redirected_no_display.Name = "form_sentiments_label_redirected_no_display"
        Me.form_sentiments_label_redirected_no_display.Size = New System.Drawing.Size(65, 20)
        Me.form_sentiments_label_redirected_no_display.TabIndex = 4
        Me.form_sentiments_label_redirected_no_display.Text = "99999999"
        Me.form_sentiments_label_redirected_no_display.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'form_sentiments_label_redirected_no
        '
        Me.form_sentiments_label_redirected_no.AutoSize = True
        Me.form_sentiments_label_redirected_no.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_label_redirected_no.Location = New System.Drawing.Point(71, 358)
        Me.form_sentiments_label_redirected_no.Name = "form_sentiments_label_redirected_no"
        Me.form_sentiments_label_redirected_no.Size = New System.Drawing.Size(38, 20)
        Me.form_sentiments_label_redirected_no.TabIndex = 51
        Me.form_sentiments_label_redirected_no.Text = "No.: "
        '
        'form_sentiments_label_processing
        '
        Me.form_sentiments_label_processing.AutoSize = True
        Me.form_sentiments_label_processing.BackColor = System.Drawing.Color.Transparent
        Me.form_sentiments_label_processing.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_label_processing.Location = New System.Drawing.Point(47, 216)
        Me.form_sentiments_label_processing.Name = "form_sentiments_label_processing"
        Me.form_sentiments_label_processing.Size = New System.Drawing.Size(79, 20)
        Me.form_sentiments_label_processing.TabIndex = 46
        Me.form_sentiments_label_processing.Text = "Processing"
        '
        'form_sentiments_label_processing_percent
        '
        Me.form_sentiments_label_processing_percent.AutoSize = True
        Me.form_sentiments_label_processing_percent.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_label_processing_percent.Location = New System.Drawing.Point(195, 246)
        Me.form_sentiments_label_processing_percent.Name = "form_sentiments_label_processing_percent"
        Me.form_sentiments_label_processing_percent.Size = New System.Drawing.Size(63, 20)
        Me.form_sentiments_label_processing_percent.TabIndex = 49
        Me.form_sentiments_label_processing_percent.Text = "Percent: "
        '
        'form_sentiments_gb_approved_percent_container
        '
        Me.form_sentiments_gb_approved_percent_container.BorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.form_sentiments_gb_approved_percent_container.BorderThickness = 1
        Me.form_sentiments_gb_approved_percent_container.Controls.Add(Me.form_sentiments_label_approved_percent_display)
        Me.form_sentiments_gb_approved_percent_container.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_gb_approved_percent_container.Location = New System.Drawing.Point(251, 184)
        Me.form_sentiments_gb_approved_percent_container.Name = "form_sentiments_gb_approved_percent_container"
        Me.form_sentiments_gb_approved_percent_container.Size = New System.Drawing.Size(49, 26)
        Me.form_sentiments_gb_approved_percent_container.TabIndex = 43
        Me.form_sentiments_gb_approved_percent_container.TabStop = False
        '
        'form_sentiments_label_approved_percent_display
        '
        Me.form_sentiments_label_approved_percent_display.AutoSize = True
        Me.form_sentiments_label_approved_percent_display.BackColor = System.Drawing.Color.Transparent
        Me.form_sentiments_label_approved_percent_display.Location = New System.Drawing.Point(4, 6)
        Me.form_sentiments_label_approved_percent_display.Name = "form_sentiments_label_approved_percent_display"
        Me.form_sentiments_label_approved_percent_display.Size = New System.Drawing.Size(42, 20)
        Me.form_sentiments_label_approved_percent_display.TabIndex = 3
        Me.form_sentiments_label_approved_percent_display.Text = "100%"
        '
        'form_sentiments_gb_processing_no_container
        '
        Me.form_sentiments_gb_processing_no_container.BorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.form_sentiments_gb_processing_no_container.BorderThickness = 1
        Me.form_sentiments_gb_processing_no_container.Controls.Add(Me.form_sentiments_label_processing_no_display)
        Me.form_sentiments_gb_processing_no_container.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_gb_processing_no_container.Location = New System.Drawing.Point(104, 240)
        Me.form_sentiments_gb_processing_no_container.Name = "form_sentiments_gb_processing_no_container"
        Me.form_sentiments_gb_processing_no_container.Size = New System.Drawing.Size(77, 26)
        Me.form_sentiments_gb_processing_no_container.TabIndex = 47
        Me.form_sentiments_gb_processing_no_container.TabStop = False
        '
        'form_sentiments_label_processing_no_display
        '
        Me.form_sentiments_label_processing_no_display.AutoSize = True
        Me.form_sentiments_label_processing_no_display.BackColor = System.Drawing.Color.Transparent
        Me.form_sentiments_label_processing_no_display.Location = New System.Drawing.Point(7, 5)
        Me.form_sentiments_label_processing_no_display.Name = "form_sentiments_label_processing_no_display"
        Me.form_sentiments_label_processing_no_display.Size = New System.Drawing.Size(65, 20)
        Me.form_sentiments_label_processing_no_display.TabIndex = 3
        Me.form_sentiments_label_processing_no_display.Text = "99999999"
        Me.form_sentiments_label_processing_no_display.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'form_sentiments_label_processing_no
        '
        Me.form_sentiments_label_processing_no.AutoSize = True
        Me.form_sentiments_label_processing_no.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_label_processing_no.Location = New System.Drawing.Point(71, 246)
        Me.form_sentiments_label_processing_no.Name = "form_sentiments_label_processing_no"
        Me.form_sentiments_label_processing_no.Size = New System.Drawing.Size(38, 20)
        Me.form_sentiments_label_processing_no.TabIndex = 45
        Me.form_sentiments_label_processing_no.Text = "No.: "
        '
        'form_sentiments_label_approved
        '
        Me.form_sentiments_label_approved.AutoSize = True
        Me.form_sentiments_label_approved.BackColor = System.Drawing.Color.Transparent
        Me.form_sentiments_label_approved.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_label_approved.Location = New System.Drawing.Point(47, 161)
        Me.form_sentiments_label_approved.Name = "form_sentiments_label_approved"
        Me.form_sentiments_label_approved.Size = New System.Drawing.Size(69, 20)
        Me.form_sentiments_label_approved.TabIndex = 40
        Me.form_sentiments_label_approved.Text = "Approved"
        '
        'form_sentiments_label_approved_percent
        '
        Me.form_sentiments_label_approved_percent.AutoSize = True
        Me.form_sentiments_label_approved_percent.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_label_approved_percent.Location = New System.Drawing.Point(195, 190)
        Me.form_sentiments_label_approved_percent.Name = "form_sentiments_label_approved_percent"
        Me.form_sentiments_label_approved_percent.Size = New System.Drawing.Size(63, 20)
        Me.form_sentiments_label_approved_percent.TabIndex = 44
        Me.form_sentiments_label_approved_percent.Text = "Percent: "
        '
        'form_sentiments_gb_acknowledged_percent_container
        '
        Me.form_sentiments_gb_acknowledged_percent_container.BorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.form_sentiments_gb_acknowledged_percent_container.BorderThickness = 1
        Me.form_sentiments_gb_acknowledged_percent_container.Controls.Add(Me.form_sentiments_label_acknowledged_percent_display)
        Me.form_sentiments_gb_acknowledged_percent_container.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_gb_acknowledged_percent_container.Location = New System.Drawing.Point(251, 129)
        Me.form_sentiments_gb_acknowledged_percent_container.Name = "form_sentiments_gb_acknowledged_percent_container"
        Me.form_sentiments_gb_acknowledged_percent_container.Size = New System.Drawing.Size(49, 26)
        Me.form_sentiments_gb_acknowledged_percent_container.TabIndex = 38
        Me.form_sentiments_gb_acknowledged_percent_container.TabStop = False
        '
        'form_sentiments_label_acknowledged_percent_display
        '
        Me.form_sentiments_label_acknowledged_percent_display.AutoSize = True
        Me.form_sentiments_label_acknowledged_percent_display.BackColor = System.Drawing.Color.Transparent
        Me.form_sentiments_label_acknowledged_percent_display.Location = New System.Drawing.Point(3, 7)
        Me.form_sentiments_label_acknowledged_percent_display.Name = "form_sentiments_label_acknowledged_percent_display"
        Me.form_sentiments_label_acknowledged_percent_display.Size = New System.Drawing.Size(42, 20)
        Me.form_sentiments_label_acknowledged_percent_display.TabIndex = 2
        Me.form_sentiments_label_acknowledged_percent_display.Text = "100%"
        '
        'form_sentiments_gb_approved_no_container
        '
        Me.form_sentiments_gb_approved_no_container.BorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.form_sentiments_gb_approved_no_container.BorderThickness = 1
        Me.form_sentiments_gb_approved_no_container.Controls.Add(Me.form_sentiments_label_approved_no_display)
        Me.form_sentiments_gb_approved_no_container.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_gb_approved_no_container.Location = New System.Drawing.Point(104, 184)
        Me.form_sentiments_gb_approved_no_container.Name = "form_sentiments_gb_approved_no_container"
        Me.form_sentiments_gb_approved_no_container.Size = New System.Drawing.Size(77, 26)
        Me.form_sentiments_gb_approved_no_container.TabIndex = 42
        Me.form_sentiments_gb_approved_no_container.TabStop = False
        '
        'form_sentiments_label_approved_no_display
        '
        Me.form_sentiments_label_approved_no_display.AutoSize = True
        Me.form_sentiments_label_approved_no_display.BackColor = System.Drawing.Color.Transparent
        Me.form_sentiments_label_approved_no_display.Location = New System.Drawing.Point(7, 6)
        Me.form_sentiments_label_approved_no_display.Name = "form_sentiments_label_approved_no_display"
        Me.form_sentiments_label_approved_no_display.Size = New System.Drawing.Size(65, 20)
        Me.form_sentiments_label_approved_no_display.TabIndex = 2
        Me.form_sentiments_label_approved_no_display.Text = "99999999"
        Me.form_sentiments_label_approved_no_display.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'form_sentiments_label_approved_no
        '
        Me.form_sentiments_label_approved_no.AutoSize = True
        Me.form_sentiments_label_approved_no.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_label_approved_no.Location = New System.Drawing.Point(71, 190)
        Me.form_sentiments_label_approved_no.Name = "form_sentiments_label_approved_no"
        Me.form_sentiments_label_approved_no.Size = New System.Drawing.Size(38, 20)
        Me.form_sentiments_label_approved_no.TabIndex = 41
        Me.form_sentiments_label_approved_no.Text = "No.: "
        '
        'form_sentiments_label_acknowledged
        '
        Me.form_sentiments_label_acknowledged.AutoSize = True
        Me.form_sentiments_label_acknowledged.BackColor = System.Drawing.Color.Transparent
        Me.form_sentiments_label_acknowledged.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_label_acknowledged.Location = New System.Drawing.Point(47, 105)
        Me.form_sentiments_label_acknowledged.Name = "form_sentiments_label_acknowledged"
        Me.form_sentiments_label_acknowledged.Size = New System.Drawing.Size(99, 20)
        Me.form_sentiments_label_acknowledged.TabIndex = 35
        Me.form_sentiments_label_acknowledged.Text = "Acknowledged"
        '
        'form_sentiments_label_acknowledged_percent
        '
        Me.form_sentiments_label_acknowledged_percent.AutoSize = True
        Me.form_sentiments_label_acknowledged_percent.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_label_acknowledged_percent.Location = New System.Drawing.Point(195, 135)
        Me.form_sentiments_label_acknowledged_percent.Name = "form_sentiments_label_acknowledged_percent"
        Me.form_sentiments_label_acknowledged_percent.Size = New System.Drawing.Size(63, 20)
        Me.form_sentiments_label_acknowledged_percent.TabIndex = 39
        Me.form_sentiments_label_acknowledged_percent.Text = "Percent: "
        '
        'form_sentiments_gb_submitted_percent_container
        '
        Me.form_sentiments_gb_submitted_percent_container.BorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.form_sentiments_gb_submitted_percent_container.BorderThickness = 1
        Me.form_sentiments_gb_submitted_percent_container.Controls.Add(Me.form_sentiments_label_submitted_percent_display)
        Me.form_sentiments_gb_submitted_percent_container.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_gb_submitted_percent_container.Location = New System.Drawing.Point(251, 72)
        Me.form_sentiments_gb_submitted_percent_container.Name = "form_sentiments_gb_submitted_percent_container"
        Me.form_sentiments_gb_submitted_percent_container.Size = New System.Drawing.Size(49, 26)
        Me.form_sentiments_gb_submitted_percent_container.TabIndex = 33
        Me.form_sentiments_gb_submitted_percent_container.TabStop = False
        '
        'form_sentiments_label_submitted_percent_display
        '
        Me.form_sentiments_label_submitted_percent_display.AutoSize = True
        Me.form_sentiments_label_submitted_percent_display.BackColor = System.Drawing.Color.Transparent
        Me.form_sentiments_label_submitted_percent_display.Location = New System.Drawing.Point(3, 5)
        Me.form_sentiments_label_submitted_percent_display.Name = "form_sentiments_label_submitted_percent_display"
        Me.form_sentiments_label_submitted_percent_display.Size = New System.Drawing.Size(42, 20)
        Me.form_sentiments_label_submitted_percent_display.TabIndex = 1
        Me.form_sentiments_label_submitted_percent_display.Text = "100%"
        '
        'form_sentiments_gb_acknowledged_no_container
        '
        Me.form_sentiments_gb_acknowledged_no_container.BorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.form_sentiments_gb_acknowledged_no_container.BorderThickness = 1
        Me.form_sentiments_gb_acknowledged_no_container.Controls.Add(Me.form_sentiments_label_acknowledged_no_display)
        Me.form_sentiments_gb_acknowledged_no_container.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_gb_acknowledged_no_container.Location = New System.Drawing.Point(104, 129)
        Me.form_sentiments_gb_acknowledged_no_container.Name = "form_sentiments_gb_acknowledged_no_container"
        Me.form_sentiments_gb_acknowledged_no_container.Size = New System.Drawing.Size(77, 26)
        Me.form_sentiments_gb_acknowledged_no_container.TabIndex = 37
        Me.form_sentiments_gb_acknowledged_no_container.TabStop = False
        '
        'form_sentiments_label_acknowledged_no_display
        '
        Me.form_sentiments_label_acknowledged_no_display.AutoSize = True
        Me.form_sentiments_label_acknowledged_no_display.BackColor = System.Drawing.Color.Transparent
        Me.form_sentiments_label_acknowledged_no_display.Location = New System.Drawing.Point(7, 5)
        Me.form_sentiments_label_acknowledged_no_display.Name = "form_sentiments_label_acknowledged_no_display"
        Me.form_sentiments_label_acknowledged_no_display.Size = New System.Drawing.Size(65, 20)
        Me.form_sentiments_label_acknowledged_no_display.TabIndex = 1
        Me.form_sentiments_label_acknowledged_no_display.Text = "99999999"
        Me.form_sentiments_label_acknowledged_no_display.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'form_sentiments_label_acknowledged_no
        '
        Me.form_sentiments_label_acknowledged_no.AutoSize = True
        Me.form_sentiments_label_acknowledged_no.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_label_acknowledged_no.Location = New System.Drawing.Point(71, 135)
        Me.form_sentiments_label_acknowledged_no.Name = "form_sentiments_label_acknowledged_no"
        Me.form_sentiments_label_acknowledged_no.Size = New System.Drawing.Size(38, 20)
        Me.form_sentiments_label_acknowledged_no.TabIndex = 36
        Me.form_sentiments_label_acknowledged_no.Text = "No.: "
        '
        'form_sentiments_label_submitted_percent
        '
        Me.form_sentiments_label_submitted_percent.AutoSize = True
        Me.form_sentiments_label_submitted_percent.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_label_submitted_percent.Location = New System.Drawing.Point(195, 78)
        Me.form_sentiments_label_submitted_percent.Name = "form_sentiments_label_submitted_percent"
        Me.form_sentiments_label_submitted_percent.Size = New System.Drawing.Size(63, 20)
        Me.form_sentiments_label_submitted_percent.TabIndex = 34
        Me.form_sentiments_label_submitted_percent.Text = "Percent: "
        '
        'form_sentiments_gb_submitted_no_container
        '
        Me.form_sentiments_gb_submitted_no_container.BorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(139, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.form_sentiments_gb_submitted_no_container.BorderThickness = 1
        Me.form_sentiments_gb_submitted_no_container.Controls.Add(Me.form_sentiments_label_submitted_no_display)
        Me.form_sentiments_gb_submitted_no_container.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_gb_submitted_no_container.Location = New System.Drawing.Point(104, 72)
        Me.form_sentiments_gb_submitted_no_container.Name = "form_sentiments_gb_submitted_no_container"
        Me.form_sentiments_gb_submitted_no_container.Size = New System.Drawing.Size(77, 26)
        Me.form_sentiments_gb_submitted_no_container.TabIndex = 32
        Me.form_sentiments_gb_submitted_no_container.TabStop = False
        '
        'form_sentiments_label_submitted_no_display
        '
        Me.form_sentiments_label_submitted_no_display.AutoSize = True
        Me.form_sentiments_label_submitted_no_display.BackColor = System.Drawing.Color.Transparent
        Me.form_sentiments_label_submitted_no_display.Location = New System.Drawing.Point(7, 5)
        Me.form_sentiments_label_submitted_no_display.Name = "form_sentiments_label_submitted_no_display"
        Me.form_sentiments_label_submitted_no_display.Size = New System.Drawing.Size(65, 20)
        Me.form_sentiments_label_submitted_no_display.TabIndex = 0
        Me.form_sentiments_label_submitted_no_display.Text = "99999999"
        Me.form_sentiments_label_submitted_no_display.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'form_sentiments_label_submitted_no
        '
        Me.form_sentiments_label_submitted_no.AutoSize = True
        Me.form_sentiments_label_submitted_no.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_label_submitted_no.Location = New System.Drawing.Point(71, 78)
        Me.form_sentiments_label_submitted_no.Name = "form_sentiments_label_submitted_no"
        Me.form_sentiments_label_submitted_no.Size = New System.Drawing.Size(38, 20)
        Me.form_sentiments_label_submitted_no.TabIndex = 31
        Me.form_sentiments_label_submitted_no.Text = "No.: "
        '
        'form_sentiments_label_submitted
        '
        Me.form_sentiments_label_submitted.AutoSize = True
        Me.form_sentiments_label_submitted.BackColor = System.Drawing.Color.Transparent
        Me.form_sentiments_label_submitted.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_label_submitted.Location = New System.Drawing.Point(47, 48)
        Me.form_sentiments_label_submitted.Name = "form_sentiments_label_submitted"
        Me.form_sentiments_label_submitted.Size = New System.Drawing.Size(73, 20)
        Me.form_sentiments_label_submitted.TabIndex = 30
        Me.form_sentiments_label_submitted.Text = "Submitted"
        '
        'form_sentiments_label_overviewreport
        '
        Me.form_sentiments_label_overviewreport.AutoSize = True
        Me.form_sentiments_label_overviewreport.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_label_overviewreport.Location = New System.Drawing.Point(16, 0)
        Me.form_sentiments_label_overviewreport.Name = "form_sentiments_label_overviewreport"
        Me.form_sentiments_label_overviewreport.Size = New System.Drawing.Size(110, 20)
        Me.form_sentiments_label_overviewreport.TabIndex = 29
        Me.form_sentiments_label_overviewreport.Text = "Overview Report"
        '
        'form_sentiments_piechart_display
        '
        Me.form_sentiments_piechart_display.Location = New System.Drawing.Point(20, 19)
        Me.form_sentiments_piechart_display.Name = "form_sentiments_piechart_display"
        Me.form_sentiments_piechart_display.Size = New System.Drawing.Size(329, 323)
        Me.form_sentiments_piechart_display.TabIndex = 1
        Me.form_sentiments_piechart_display.TabStop = False
        '
        'form_sentiments_text_box_number_of_sentiment
        '
        Me.form_sentiments_text_box_number_of_sentiment.BackColor = System.Drawing.Color.NavajoWhite
        Me.form_sentiments_text_box_number_of_sentiment.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.form_sentiments_text_box_number_of_sentiment.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_text_box_number_of_sentiment.Location = New System.Drawing.Point(217, 561)
        Me.form_sentiments_text_box_number_of_sentiment.Name = "form_sentiments_text_box_number_of_sentiment"
        Me.form_sentiments_text_box_number_of_sentiment.ReadOnly = True
        Me.form_sentiments_text_box_number_of_sentiment.Size = New System.Drawing.Size(100, 19)
        Me.form_sentiments_text_box_number_of_sentiment.TabIndex = 0
        Me.form_sentiments_text_box_number_of_sentiment.Visible = False
        '
        'form_sentiments_lbl_number_of_category
        '
        Me.form_sentiments_lbl_number_of_category.AutoSize = True
        Me.form_sentiments_lbl_number_of_category.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_lbl_number_of_category.Location = New System.Drawing.Point(45, 562)
        Me.form_sentiments_lbl_number_of_category.Name = "form_sentiments_lbl_number_of_category"
        Me.form_sentiments_lbl_number_of_category.Size = New System.Drawing.Size(159, 20)
        Me.form_sentiments_lbl_number_of_category.TabIndex = 0
        Me.form_sentiments_lbl_number_of_category.Text = "Total No. of Sentiments:"
        Me.form_sentiments_lbl_number_of_category.Visible = False
        '
        'form_sentiments_mygb_search
        '
        Me.form_sentiments_mygb_search.BackColor = System.Drawing.Color.NavajoWhite
        Me.form_sentiments_mygb_search.BorderColor = System.Drawing.Color.Transparent
        Me.form_sentiments_mygb_search.BorderThickness = 3
        Me.form_sentiments_mygb_search.Controls.Add(Me.PictureBox3)
        Me.form_sentiments_mygb_search.Controls.Add(Me.form_sentiments_button_removefilters)
        Me.form_sentiments_mygb_search.Controls.Add(Me.form_sentiments_button_myprofie)
        Me.form_sentiments_mygb_search.Controls.Add(Me.form_sentiments_txt_search)
        Me.form_sentiments_mygb_search.Location = New System.Drawing.Point(229, 17)
        Me.form_sentiments_mygb_search.Name = "form_sentiments_mygb_search"
        Me.form_sentiments_mygb_search.Size = New System.Drawing.Size(1067, 40)
        Me.form_sentiments_mygb_search.TabIndex = 37
        Me.form_sentiments_mygb_search.TabStop = False
        '
        'PictureBox3
        '
        Me.PictureBox3.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox3.BackgroundImage = Global.Tambayan_Ng_Tinig.My.Resources.Resources.search1
        Me.PictureBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox3.Location = New System.Drawing.Point(7, 5)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(30, 30)
        Me.PictureBox3.TabIndex = 34
        Me.PictureBox3.TabStop = False
        '
        'form_sentiments_button_removefilters
        '
        Me.form_sentiments_button_removefilters.BackColor = System.Drawing.Color.White
        Me.form_sentiments_button_removefilters.BackgroundImage = Global.Tambayan_Ng_Tinig.My.Resources.Resources.refresh_removebg_preview
        Me.form_sentiments_button_removefilters.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.form_sentiments_button_removefilters.Cursor = System.Windows.Forms.Cursors.Hand
        Me.form_sentiments_button_removefilters.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.form_sentiments_button_removefilters.ForeColor = System.Drawing.Color.Transparent
        Me.form_sentiments_button_removefilters.Location = New System.Drawing.Point(998, 7)
        Me.form_sentiments_button_removefilters.Name = "form_sentiments_button_removefilters"
        Me.form_sentiments_button_removefilters.Size = New System.Drawing.Size(25, 25)
        Me.form_sentiments_button_removefilters.TabIndex = 20
        Me.form_sentiments_button_removefilters.UseVisualStyleBackColor = False
        '
        'form_sentiments_button_myprofie
        '
        Me.form_sentiments_button_myprofie.BackColor = System.Drawing.Color.White
        Me.form_sentiments_button_myprofie.BackgroundImage = Global.Tambayan_Ng_Tinig.My.Resources.Resources.user_o
        Me.form_sentiments_button_myprofie.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.form_sentiments_button_myprofie.Cursor = System.Windows.Forms.Cursors.Hand
        Me.form_sentiments_button_myprofie.ForeColor = System.Drawing.Color.White
        Me.form_sentiments_button_myprofie.Location = New System.Drawing.Point(1032, 4)
        Me.form_sentiments_button_myprofie.Name = "form_sentiments_button_myprofie"
        Me.form_sentiments_button_myprofie.Size = New System.Drawing.Size(32, 32)
        Me.form_sentiments_button_myprofie.TabIndex = 27
        Me.form_sentiments_button_myprofie.UseVisualStyleBackColor = False
        '
        'form_sentiments_txt_search
        '
        Me.form_sentiments_txt_search.Font = New System.Drawing.Font("Arial Narrow", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_txt_search.Location = New System.Drawing.Point(43, 5)
        Me.form_sentiments_txt_search.Name = "form_sentiments_txt_search"
        Me.form_sentiments_txt_search.Size = New System.Drawing.Size(985, 30)
        Me.form_sentiments_txt_search.TabIndex = 5
        '
        'form_sentiments_mygb_filterframe
        '
        Me.form_sentiments_mygb_filterframe.BackColor = System.Drawing.Color.Transparent
        Me.form_sentiments_mygb_filterframe.BorderColor = System.Drawing.Color.Transparent
        Me.form_sentiments_mygb_filterframe.BorderThickness = 5
        Me.form_sentiments_mygb_filterframe.Controls.Add(Me.form_sentiments_check_box_onhold)
        Me.form_sentiments_mygb_filterframe.Controls.Add(Me.form_sentiments_check_box_denied)
        Me.form_sentiments_mygb_filterframe.Controls.Add(Me.form_sentiments_check_box_resolved)
        Me.form_sentiments_mygb_filterframe.Controls.Add(Me.form_sentiments_label_status_filter)
        Me.form_sentiments_mygb_filterframe.Controls.Add(Me.form_sentiments_check_box_redirected)
        Me.form_sentiments_mygb_filterframe.Controls.Add(Me.form_sentiments_check_box_processing)
        Me.form_sentiments_mygb_filterframe.Controls.Add(Me.form_sentiments_check_box_submitted)
        Me.form_sentiments_mygb_filterframe.Controls.Add(Me.form_sentiments_check_box_status_approved)
        Me.form_sentiments_mygb_filterframe.Controls.Add(Me.form_sentiments_check_box_acknowledged)
        Me.form_sentiments_mygb_filterframe.ForeColor = System.Drawing.Color.White
        Me.form_sentiments_mygb_filterframe.Location = New System.Drawing.Point(31, 201)
        Me.form_sentiments_mygb_filterframe.Name = "form_sentiments_mygb_filterframe"
        Me.form_sentiments_mygb_filterframe.Size = New System.Drawing.Size(165, 333)
        Me.form_sentiments_mygb_filterframe.TabIndex = 38
        Me.form_sentiments_mygb_filterframe.TabStop = False
        '
        'form_sentiments_check_box_onhold
        '
        Me.form_sentiments_check_box_onhold.AutoSize = True
        Me.form_sentiments_check_box_onhold.Cursor = System.Windows.Forms.Cursors.Hand
        Me.form_sentiments_check_box_onhold.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_check_box_onhold.Location = New System.Drawing.Point(4, 168)
        Me.form_sentiments_check_box_onhold.Name = "form_sentiments_check_box_onhold"
        Me.form_sentiments_check_box_onhold.Size = New System.Drawing.Size(77, 24)
        Me.form_sentiments_check_box_onhold.TabIndex = 50
        Me.form_sentiments_check_box_onhold.Text = "On Hold"
        Me.form_sentiments_check_box_onhold.UseVisualStyleBackColor = True
        '
        'form_sentiments_check_box_denied
        '
        Me.form_sentiments_check_box_denied.AutoSize = True
        Me.form_sentiments_check_box_denied.Cursor = System.Windows.Forms.Cursors.Hand
        Me.form_sentiments_check_box_denied.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_check_box_denied.Location = New System.Drawing.Point(4, 258)
        Me.form_sentiments_check_box_denied.Name = "form_sentiments_check_box_denied"
        Me.form_sentiments_check_box_denied.Size = New System.Drawing.Size(71, 24)
        Me.form_sentiments_check_box_denied.TabIndex = 49
        Me.form_sentiments_check_box_denied.Text = "Denied"
        Me.form_sentiments_check_box_denied.UseVisualStyleBackColor = True
        '
        'form_sentiments_check_box_resolved
        '
        Me.form_sentiments_check_box_resolved.AutoSize = True
        Me.form_sentiments_check_box_resolved.Cursor = System.Windows.Forms.Cursors.Hand
        Me.form_sentiments_check_box_resolved.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_check_box_resolved.Location = New System.Drawing.Point(4, 228)
        Me.form_sentiments_check_box_resolved.Name = "form_sentiments_check_box_resolved"
        Me.form_sentiments_check_box_resolved.Size = New System.Drawing.Size(86, 24)
        Me.form_sentiments_check_box_resolved.TabIndex = 48
        Me.form_sentiments_check_box_resolved.Text = "Resolved"
        Me.form_sentiments_check_box_resolved.UseVisualStyleBackColor = True
        '
        'form_sentiments_label_status_filter
        '
        Me.form_sentiments_label_status_filter.AutoSize = True
        Me.form_sentiments_label_status_filter.BackColor = System.Drawing.Color.Transparent
        Me.form_sentiments_label_status_filter.Cursor = System.Windows.Forms.Cursors.Hand
        Me.form_sentiments_label_status_filter.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_label_status_filter.ForeColor = System.Drawing.Color.White
        Me.form_sentiments_label_status_filter.Location = New System.Drawing.Point(-2, 17)
        Me.form_sentiments_label_status_filter.Name = "form_sentiments_label_status_filter"
        Me.form_sentiments_label_status_filter.Size = New System.Drawing.Size(84, 20)
        Me.form_sentiments_label_status_filter.TabIndex = 35
        Me.form_sentiments_label_status_filter.Text = "Status filter:"
        '
        'form_sentiments_check_box_redirected
        '
        Me.form_sentiments_check_box_redirected.AutoSize = True
        Me.form_sentiments_check_box_redirected.Cursor = System.Windows.Forms.Cursors.Hand
        Me.form_sentiments_check_box_redirected.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_check_box_redirected.Location = New System.Drawing.Point(4, 198)
        Me.form_sentiments_check_box_redirected.Name = "form_sentiments_check_box_redirected"
        Me.form_sentiments_check_box_redirected.Size = New System.Drawing.Size(94, 24)
        Me.form_sentiments_check_box_redirected.TabIndex = 47
        Me.form_sentiments_check_box_redirected.Text = "Redirected"
        Me.form_sentiments_check_box_redirected.UseVisualStyleBackColor = True
        '
        'form_sentiments_check_box_processing
        '
        Me.form_sentiments_check_box_processing.AutoSize = True
        Me.form_sentiments_check_box_processing.Cursor = System.Windows.Forms.Cursors.Hand
        Me.form_sentiments_check_box_processing.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_check_box_processing.Location = New System.Drawing.Point(4, 138)
        Me.form_sentiments_check_box_processing.Name = "form_sentiments_check_box_processing"
        Me.form_sentiments_check_box_processing.Size = New System.Drawing.Size(96, 24)
        Me.form_sentiments_check_box_processing.TabIndex = 46
        Me.form_sentiments_check_box_processing.Text = "Processing"
        Me.form_sentiments_check_box_processing.UseVisualStyleBackColor = True
        '
        'form_sentiments_check_box_submitted
        '
        Me.form_sentiments_check_box_submitted.AutoSize = True
        Me.form_sentiments_check_box_submitted.Cursor = System.Windows.Forms.Cursors.Hand
        Me.form_sentiments_check_box_submitted.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_check_box_submitted.Location = New System.Drawing.Point(4, 48)
        Me.form_sentiments_check_box_submitted.Name = "form_sentiments_check_box_submitted"
        Me.form_sentiments_check_box_submitted.Size = New System.Drawing.Size(88, 24)
        Me.form_sentiments_check_box_submitted.TabIndex = 43
        Me.form_sentiments_check_box_submitted.Text = "Submitted"
        Me.form_sentiments_check_box_submitted.UseVisualStyleBackColor = True
        '
        'form_sentiments_check_box_status_approved
        '
        Me.form_sentiments_check_box_status_approved.AutoSize = True
        Me.form_sentiments_check_box_status_approved.Cursor = System.Windows.Forms.Cursors.Hand
        Me.form_sentiments_check_box_status_approved.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_check_box_status_approved.Location = New System.Drawing.Point(4, 108)
        Me.form_sentiments_check_box_status_approved.Name = "form_sentiments_check_box_status_approved"
        Me.form_sentiments_check_box_status_approved.Size = New System.Drawing.Size(88, 24)
        Me.form_sentiments_check_box_status_approved.TabIndex = 45
        Me.form_sentiments_check_box_status_approved.Text = "Approved"
        Me.form_sentiments_check_box_status_approved.UseVisualStyleBackColor = True
        '
        'form_sentiments_check_box_acknowledged
        '
        Me.form_sentiments_check_box_acknowledged.AutoSize = True
        Me.form_sentiments_check_box_acknowledged.Cursor = System.Windows.Forms.Cursors.Hand
        Me.form_sentiments_check_box_acknowledged.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_check_box_acknowledged.Location = New System.Drawing.Point(4, 78)
        Me.form_sentiments_check_box_acknowledged.Name = "form_sentiments_check_box_acknowledged"
        Me.form_sentiments_check_box_acknowledged.Size = New System.Drawing.Size(118, 24)
        Me.form_sentiments_check_box_acknowledged.TabIndex = 44
        Me.form_sentiments_check_box_acknowledged.Text = "Acknowledged"
        Me.form_sentiments_check_box_acknowledged.UseVisualStyleBackColor = True
        '
        'form_sentiments_mygb_datefilterframe
        '
        Me.form_sentiments_mygb_datefilterframe.BackColor = System.Drawing.Color.Transparent
        Me.form_sentiments_mygb_datefilterframe.BorderColor = System.Drawing.Color.Transparent
        Me.form_sentiments_mygb_datefilterframe.BorderThickness = 5
        Me.form_sentiments_mygb_datefilterframe.Controls.Add(Me.Label2)
        Me.form_sentiments_mygb_datefilterframe.Controls.Add(Me.Label1)
        Me.form_sentiments_mygb_datefilterframe.Controls.Add(Me.form_sentiments_dtp_end)
        Me.form_sentiments_mygb_datefilterframe.Controls.Add(Me.form_sentiments_dtp_start)
        Me.form_sentiments_mygb_datefilterframe.Controls.Add(Me.form_sentiments_button_printreportsummary)
        Me.form_sentiments_mygb_datefilterframe.Controls.Add(Me.form_sentiments_label_date_received)
        Me.form_sentiments_mygb_datefilterframe.ForeColor = System.Drawing.Color.White
        Me.form_sentiments_mygb_datefilterframe.Location = New System.Drawing.Point(31, 528)
        Me.form_sentiments_mygb_datefilterframe.Name = "form_sentiments_mygb_datefilterframe"
        Me.form_sentiments_mygb_datefilterframe.Size = New System.Drawing.Size(165, 171)
        Me.form_sentiments_mygb_datefilterframe.TabIndex = 35
        Me.form_sentiments_mygb_datefilterframe.TabStop = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Label2.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(-4, 75)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(28, 20)
        Me.Label2.TabIndex = 54
        Me.Label2.Text = "To:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Label1.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(-3, 44)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(44, 20)
        Me.Label1.TabIndex = 53
        Me.Label1.Text = "From:"
        '
        'form_sentiments_dtp_end
        '
        Me.form_sentiments_dtp_end.CalendarMonthBackground = System.Drawing.Color.NavajoWhite
        Me.form_sentiments_dtp_end.CalendarTitleBackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.form_sentiments_dtp_end.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_dtp_end.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.form_sentiments_dtp_end.Location = New System.Drawing.Point(50, 71)
        Me.form_sentiments_dtp_end.Name = "form_sentiments_dtp_end"
        Me.form_sentiments_dtp_end.Size = New System.Drawing.Size(106, 26)
        Me.form_sentiments_dtp_end.TabIndex = 52
        '
        'form_sentiments_dtp_start
        '
        Me.form_sentiments_dtp_start.CalendarMonthBackground = System.Drawing.Color.NavajoWhite
        Me.form_sentiments_dtp_start.CalendarTitleBackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.form_sentiments_dtp_start.CustomFormat = ""
        Me.form_sentiments_dtp_start.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_dtp_start.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.form_sentiments_dtp_start.Location = New System.Drawing.Point(51, 39)
        Me.form_sentiments_dtp_start.MinDate = New Date(2025, 10, 1, 0, 0, 0, 0)
        Me.form_sentiments_dtp_start.Name = "form_sentiments_dtp_start"
        Me.form_sentiments_dtp_start.Size = New System.Drawing.Size(105, 26)
        Me.form_sentiments_dtp_start.TabIndex = 39
        Me.form_sentiments_dtp_start.Value = New Date(2025, 10, 25, 14, 10, 14, 0)
        '
        'form_sentiments_button_printreportsummary
        '
        Me.form_sentiments_button_printreportsummary.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.form_sentiments_button_printreportsummary.Cursor = System.Windows.Forms.Cursors.Hand
        Me.form_sentiments_button_printreportsummary.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.form_sentiments_button_printreportsummary.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_button_printreportsummary.ForeColor = System.Drawing.Color.White
        Me.form_sentiments_button_printreportsummary.Location = New System.Drawing.Point(17, 129)
        Me.form_sentiments_button_printreportsummary.Name = "form_sentiments_button_printreportsummary"
        Me.form_sentiments_button_printreportsummary.Size = New System.Drawing.Size(125, 37)
        Me.form_sentiments_button_printreportsummary.TabIndex = 37
        Me.form_sentiments_button_printreportsummary.Text = "Print"
        Me.form_sentiments_button_printreportsummary.UseVisualStyleBackColor = False
        '
        'form_sentiments_label_date_received
        '
        Me.form_sentiments_label_date_received.AutoSize = True
        Me.form_sentiments_label_date_received.BackColor = System.Drawing.Color.Transparent
        Me.form_sentiments_label_date_received.Cursor = System.Windows.Forms.Cursors.Hand
        Me.form_sentiments_label_date_received.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_sentiments_label_date_received.ForeColor = System.Drawing.Color.White
        Me.form_sentiments_label_date_received.Location = New System.Drawing.Point(-5, 6)
        Me.form_sentiments_label_date_received.Name = "form_sentiments_label_date_received"
        Me.form_sentiments_label_date_received.Size = New System.Drawing.Size(96, 20)
        Me.form_sentiments_label_date_received.TabIndex = 36
        Me.form_sentiments_label_date_received.Text = "Date received:"
        '
        'form_sentiments_list_viewer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.Tambayan_Ng_Tinig.My.Resources.Resources.bg0
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1320, 729)
        Me.Controls.Add(Me.form_sentiments_gb_piechart)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.form_sentiments_tabcontrol)
        Me.Controls.Add(Me.form_sentiments_mygb_search)
        Me.Controls.Add(Me.form_sentiments_mygb_filterframe)
        Me.Controls.Add(Me.form_sentiments_mygb_datefilterframe)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "form_sentiments_list_viewer"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "form_sentiments_list_viewer"
        Me.form_sentiments_tabcontrol_complaints.ResumeLayout(False)
        Me.form_sentiments_tabcontrol_all_sentiments.ResumeLayout(False)
        Me.form_sentiments_tabcontrol_feedbacks.ResumeLayout(False)
        Me.form_sentiments_tabcontrol_suggestions.ResumeLayout(False)
        Me.form_sentiments_tabcontrol.ResumeLayout(False)
        Me.form_sentiments_tabcontrol_others.ResumeLayout(False)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.form_sentiments_gb_piechart.ResumeLayout(False)
        Me.form_sentiments_gb_piechart.PerformLayout()
        Me.form_sentiments_MYGB_myprofile_menu.ResumeLayout(False)
        Me.form_sentiments_gb_overviewreport.ResumeLayout(False)
        Me.form_sentiments_gb_overviewreport.PerformLayout()
        Me.form_sentiments_gb_onhold_percent_container.ResumeLayout(False)
        Me.form_sentiments_gb_onhold_percent_container.PerformLayout()
        Me.form_sentiments_gb_onhold_no_container.ResumeLayout(False)
        Me.form_sentiments_gb_onhold_no_container.PerformLayout()
        Me.form_sentiments_gb_denied_denied_container.ResumeLayout(False)
        Me.form_sentiments_gb_denied_denied_container.PerformLayout()
        Me.form_sentiments_gb_resolved_percent_container.ResumeLayout(False)
        Me.form_sentiments_gb_resolved_percent_container.PerformLayout()
        Me.form_sentiments_gb_denied_no_container.ResumeLayout(False)
        Me.form_sentiments_gb_denied_no_container.PerformLayout()
        Me.form_sentiments_gb_redirected_percent_container.ResumeLayout(False)
        Me.form_sentiments_gb_redirected_percent_container.PerformLayout()
        Me.form_sentiments_gb_resolved_no_container.ResumeLayout(False)
        Me.form_sentiments_gb_resolved_no_container.PerformLayout()
        Me.form_sentiments_gb_processing_percent_container.ResumeLayout(False)
        Me.form_sentiments_gb_processing_percent_container.PerformLayout()
        Me.form_sentiments_gb_redirected_no_container.ResumeLayout(False)
        Me.form_sentiments_gb_redirected_no_container.PerformLayout()
        Me.form_sentiments_gb_approved_percent_container.ResumeLayout(False)
        Me.form_sentiments_gb_approved_percent_container.PerformLayout()
        Me.form_sentiments_gb_processing_no_container.ResumeLayout(False)
        Me.form_sentiments_gb_processing_no_container.PerformLayout()
        Me.form_sentiments_gb_acknowledged_percent_container.ResumeLayout(False)
        Me.form_sentiments_gb_acknowledged_percent_container.PerformLayout()
        Me.form_sentiments_gb_approved_no_container.ResumeLayout(False)
        Me.form_sentiments_gb_approved_no_container.PerformLayout()
        Me.form_sentiments_gb_submitted_percent_container.ResumeLayout(False)
        Me.form_sentiments_gb_submitted_percent_container.PerformLayout()
        Me.form_sentiments_gb_acknowledged_no_container.ResumeLayout(False)
        Me.form_sentiments_gb_acknowledged_no_container.PerformLayout()
        Me.form_sentiments_gb_submitted_no_container.ResumeLayout(False)
        Me.form_sentiments_gb_submitted_no_container.PerformLayout()
        CType(Me.form_sentiments_piechart_display, System.ComponentModel.ISupportInitialize).EndInit()
        Me.form_sentiments_mygb_search.ResumeLayout(False)
        Me.form_sentiments_mygb_search.PerformLayout()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.form_sentiments_mygb_filterframe.ResumeLayout(False)
        Me.form_sentiments_mygb_filterframe.PerformLayout()
        Me.form_sentiments_mygb_datefilterframe.ResumeLayout(False)
        Me.form_sentiments_mygb_datefilterframe.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents form_sentiments_label_onhold_percent As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_others_message_panel As System.Windows.Forms.Panel
    Friend WithEvents form_sentiments_button_datasummary As System.Windows.Forms.Button
    Friend WithEvents form_sentiments_label_onhold As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_gb_onhold_no_container As Tambayan_Ng_Tinig.MyGroupBox
    Friend WithEvents form_sentiments_label_onhold_no_display As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_label_onhold_no As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_listview_lbl_avgresponse As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_label_onhold_percent_display As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_MYGB_myprofile_menu As Tambayan_Ng_Tinig.MyGroupBox
    Friend WithEvents form_sentiments_MYGB_myprofile_menu_BTN_myprofile As System.Windows.Forms.Button
    Friend WithEvents form_sentiments_MYGB_myprofile_menu_BTN_myactivitylogs As System.Windows.Forms.Button
    Friend WithEvents form_sentiments_MYGB_myprofile_menu_BTN_logout As System.Windows.Forms.Button
    Friend WithEvents form_sentiments_gb_onhold_percent_container As Tambayan_Ng_Tinig.MyGroupBox
    Friend WithEvents form_sentiments_gb_piechart As Tambayan_Ng_Tinig.MyGroupBox
    Friend WithEvents form_sentiments_gb_overviewreport As Tambayan_Ng_Tinig.MyGroupBox
    Friend WithEvents form_sentiments_gb_denied_denied_container As Tambayan_Ng_Tinig.MyGroupBox
    Friend WithEvents form_sentiments_label_denied_percent_display As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_label_denied As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_label_denied_percent As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_gb_resolved_percent_container As Tambayan_Ng_Tinig.MyGroupBox
    Friend WithEvents form_sentiments_label_resolved_percent_display As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_gb_denied_no_container As Tambayan_Ng_Tinig.MyGroupBox
    Friend WithEvents form_sentiments_label_denied_no_display As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_label_denied_no As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_label_resolved As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_label_resolved_percent As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_gb_redirected_percent_container As Tambayan_Ng_Tinig.MyGroupBox
    Friend WithEvents form_sentiments_label_redirected_percent_display As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_gb_resolved_no_container As Tambayan_Ng_Tinig.MyGroupBox
    Friend WithEvents form_sentiments_label_resolved_no_display As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_label_resolved_no As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_label_redirected As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_label_redirected_percent As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_gb_processing_percent_container As Tambayan_Ng_Tinig.MyGroupBox
    Friend WithEvents form_sentiments_label_processing_percent_display As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_gb_redirected_no_container As Tambayan_Ng_Tinig.MyGroupBox
    Friend WithEvents form_sentiments_label_redirected_no_display As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_label_redirected_no As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_label_processing As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_label_processing_percent As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_gb_approved_percent_container As Tambayan_Ng_Tinig.MyGroupBox
    Friend WithEvents form_sentiments_label_approved_percent_display As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_gb_processing_no_container As Tambayan_Ng_Tinig.MyGroupBox
    Friend WithEvents form_sentiments_label_processing_no_display As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_label_processing_no As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_label_approved As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_label_approved_percent As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_gb_acknowledged_percent_container As Tambayan_Ng_Tinig.MyGroupBox
    Friend WithEvents form_sentiments_label_acknowledged_percent_display As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_gb_approved_no_container As Tambayan_Ng_Tinig.MyGroupBox
    Friend WithEvents form_sentiments_label_approved_no_display As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_label_approved_no As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_label_acknowledged As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_label_acknowledged_percent As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_gb_submitted_percent_container As Tambayan_Ng_Tinig.MyGroupBox
    Friend WithEvents form_sentiments_label_submitted_percent_display As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_gb_acknowledged_no_container As Tambayan_Ng_Tinig.MyGroupBox
    Friend WithEvents form_sentiments_label_acknowledged_no_display As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_label_acknowledged_no As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_label_submitted_percent As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_gb_submitted_no_container As Tambayan_Ng_Tinig.MyGroupBox
    Friend WithEvents form_sentiments_label_submitted_no_display As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_label_submitted_no As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_label_submitted As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_label_overviewreport As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_piechart_display As System.Windows.Forms.PictureBox
    Friend WithEvents form_sentiments_text_box_number_of_sentiment As System.Windows.Forms.TextBox
    Friend WithEvents form_sentiments_lbl_number_of_category As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_check_box_acknowledged As System.Windows.Forms.CheckBox
    Friend WithEvents form_sentiments_check_box_status_approved As System.Windows.Forms.CheckBox
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents form_sentiments_check_box_submitted As System.Windows.Forms.CheckBox
    Friend WithEvents form_sentiments_complaints_message_panel As System.Windows.Forms.Panel
    Friend WithEvents form_sentiments_tabcontrol_complaints As System.Windows.Forms.TabPage
    Friend WithEvents form_sentiments_all_message_panel As System.Windows.Forms.Panel
    Friend WithEvents form_sentiments_tabcontrol_all_sentiments As System.Windows.Forms.TabPage
    Friend WithEvents form_sentiments_tabcontrol_feedbacks As System.Windows.Forms.TabPage
    Friend WithEvents form_sentiments_feedbacks_message_panel As System.Windows.Forms.Panel
    Friend WithEvents form_sentiments_tabcontrol_suggestions As System.Windows.Forms.TabPage
    Friend WithEvents form_sentiments_suggestions_message_panel As System.Windows.Forms.Panel
    Friend WithEvents form_sentiments_tabcontrol As System.Windows.Forms.TabControl
    Friend WithEvents form_sentiments_tabcontrol_others As System.Windows.Forms.TabPage
    Friend WithEvents form_sentiments_mygb_search As Tambayan_Ng_Tinig.MyGroupBox
    Friend WithEvents PictureBox3 As System.Windows.Forms.PictureBox
    Friend WithEvents form_sentiments_button_removefilters As System.Windows.Forms.Button
    Friend WithEvents form_sentiments_button_myprofie As System.Windows.Forms.Button
    Friend WithEvents form_sentiments_txt_search As System.Windows.Forms.TextBox
    Friend WithEvents form_sentiments_check_box_onhold As System.Windows.Forms.CheckBox
    Friend WithEvents form_sentiments_check_box_denied As System.Windows.Forms.CheckBox
    Friend WithEvents form_sentiments_label_status_filter As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_check_box_resolved As System.Windows.Forms.CheckBox
    Friend WithEvents form_sentiments_check_box_redirected As System.Windows.Forms.CheckBox
    Friend WithEvents form_sentiments_mygb_filterframe As Tambayan_Ng_Tinig.MyGroupBox
    Friend WithEvents form_sentiments_check_box_processing As System.Windows.Forms.CheckBox
    Friend WithEvents form_sentiments_label_date_received As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_button_printreportsummary As System.Windows.Forms.Button
    Friend WithEvents form_sentiments_mygb_datefilterframe As Tambayan_Ng_Tinig.MyGroupBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents form_sentiments_dtp_end As System.Windows.Forms.DateTimePicker
    Friend WithEvents form_sentiments_dtp_start As System.Windows.Forms.DateTimePicker
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents form_sentiments_MYGB_myprofile_menu_BTN_trashbin As System.Windows.Forms.Button
End Class
