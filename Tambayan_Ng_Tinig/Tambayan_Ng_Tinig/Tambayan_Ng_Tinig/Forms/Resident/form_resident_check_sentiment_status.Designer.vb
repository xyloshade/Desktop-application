<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class form_resident_check_sentiment_status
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
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Label13 = New System.Windows.Forms.Label
        Me.Label19 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.form_resident_button_back = New Tambayan_Ng_Tinig.CustomOblongButton
        Me.MyGroupBox1 = New Tambayan_Ng_Tinig.MyGroupBox
        Me.form_resident_check_sentiment_status_tb_message = New System.Windows.Forms.TextBox
        Me.form_resident_button_show_keyboard_on_screen = New System.Windows.Forms.Button
        Me.form_resident_gb_info = New Tambayan_Ng_Tinig.MyGroupBox
        Me.form_resident_button_PRINT = New Tambayan_Ng_Tinig.CustomOblongButton
        Me.form_resident_check_sentiment_status_LABEL_last_updated_DISPLAY = New System.Windows.Forms.Label
        Me.form_resident_label_subject_limit_onshow = New System.Windows.Forms.Label
        Me.form_resident_check_sentiment_status_LABEL_current_status_DISPLAY = New System.Windows.Forms.Label
        Me.form_resident_check_sentiment_status_LABEL_subject_DISPLAY = New System.Windows.Forms.Label
        Me.form_resident_check_sentiment_status_LABEL_current_status = New System.Windows.Forms.Label
        Me.form_resident_check_sentiment_status_LABEL_date_submitted_DISPLAY = New System.Windows.Forms.Label
        Me.form_resident_check_sentiment_status_LABEL_last_updated = New System.Windows.Forms.Label
        Me.form_resident_check_sentiment_status_LABEL_name_DISPLAY = New System.Windows.Forms.Label
        Me.form_resident_check_sentiment_status_LABEL_name = New System.Windows.Forms.Label
        Me.form_resident_check_sentiment_status_LABEL_ref_num_DISPLAY = New System.Windows.Forms.Label
        Me.form_resident_check_sentiment_status_LABEL_subject = New System.Windows.Forms.Label
        Me.form_resident_check_sentiment_status_LABEL_ref_num = New System.Windows.Forms.Label
        Me.form_resident_check_sentiment_status_LABEL_date_submitted = New System.Windows.Forms.Label
        Me.Label17 = New System.Windows.Forms.Label
        Me.PictureBox1 = New System.Windows.Forms.PictureBox
        Me.Label15 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label20 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label12 = New System.Windows.Forms.Label
        Me.Label21 = New System.Windows.Forms.Label
        Me.Panel1.SuspendLayout()
        Me.MyGroupBox1.SuspendLayout()
        Me.form_resident_gb_info.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.BlanchedAlmond
        Me.Panel1.Controls.Add(Me.Label19)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.form_resident_button_back)
        Me.Panel1.Controls.Add(Me.MyGroupBox1)
        Me.Panel1.Controls.Add(Me.form_resident_gb_info)
        Me.Panel1.Location = New System.Drawing.Point(12, 144)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1296, 573)
        Me.Panel1.TabIndex = 17
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.BackColor = System.Drawing.Color.Transparent
        Me.Label13.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold)
        Me.Label13.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.Label13.Location = New System.Drawing.Point(14, 12)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(202, 22)
        Me.Label13.TabIndex = 16
        Me.Label13.Text = "Resident Information"
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label19.ForeColor = System.Drawing.Color.Black
        Me.Label19.Location = New System.Drawing.Point(970, 65)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(153, 15)
        Me.Label19.TabIndex = 27
        Me.Label19.Text = "(MENSAHE NG SALOOBIN)"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold)
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(947, 43)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(192, 22)
        Me.Label2.TabIndex = 25
        Me.Label2.Text = "Sentiment Message"
        '
        'form_resident_button_back
        '
        Me.form_resident_button_back.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.form_resident_button_back.BorderColor = System.Drawing.Color.Transparent
        Me.form_resident_button_back.BorderThickness = 5
        Me.form_resident_button_back.Cursor = System.Windows.Forms.Cursors.Hand
        Me.form_resident_button_back.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold)
        Me.form_resident_button_back.ForeColor = System.Drawing.Color.White
        Me.form_resident_button_back.Location = New System.Drawing.Point(252, 512)
        Me.form_resident_button_back.Name = "form_resident_button_back"
        Me.form_resident_button_back.Size = New System.Drawing.Size(435, 43)
        Me.form_resident_button_back.TabIndex = 14
        Me.form_resident_button_back.Text = "Back"
        Me.form_resident_button_back.UseVisualStyleBackColor = False
        '
        'MyGroupBox1
        '
        Me.MyGroupBox1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.MyGroupBox1.BorderThickness = 1
        Me.MyGroupBox1.Controls.Add(Me.form_resident_check_sentiment_status_tb_message)
        Me.MyGroupBox1.Controls.Add(Me.form_resident_button_show_keyboard_on_screen)
        Me.MyGroupBox1.Location = New System.Drawing.Point(801, 93)
        Me.MyGroupBox1.Name = "MyGroupBox1"
        Me.MyGroupBox1.Size = New System.Drawing.Size(476, 466)
        Me.MyGroupBox1.TabIndex = 14
        Me.MyGroupBox1.TabStop = False
        '
        'form_resident_check_sentiment_status_tb_message
        '
        Me.form_resident_check_sentiment_status_tb_message.BackColor = System.Drawing.Color.White
        Me.form_resident_check_sentiment_status_tb_message.Font = New System.Drawing.Font("Arial Narrow", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_resident_check_sentiment_status_tb_message.Location = New System.Drawing.Point(5, 6)
        Me.form_resident_check_sentiment_status_tb_message.Multiline = True
        Me.form_resident_check_sentiment_status_tb_message.Name = "form_resident_check_sentiment_status_tb_message"
        Me.form_resident_check_sentiment_status_tb_message.ReadOnly = True
        Me.form_resident_check_sentiment_status_tb_message.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.form_resident_check_sentiment_status_tb_message.Size = New System.Drawing.Size(466, 453)
        Me.form_resident_check_sentiment_status_tb_message.TabIndex = 11
        '
        'form_resident_button_show_keyboard_on_screen
        '
        Me.form_resident_button_show_keyboard_on_screen.BackColor = System.Drawing.SystemColors.Window
        Me.form_resident_button_show_keyboard_on_screen.BackgroundImage = Global.Tambayan_Ng_Tinig.My.Resources.Resources.kb_on_screen
        Me.form_resident_button_show_keyboard_on_screen.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.form_resident_button_show_keyboard_on_screen.Cursor = System.Windows.Forms.Cursors.Hand
        Me.form_resident_button_show_keyboard_on_screen.Location = New System.Drawing.Point(900, 187)
        Me.form_resident_button_show_keyboard_on_screen.Name = "form_resident_button_show_keyboard_on_screen"
        Me.form_resident_button_show_keyboard_on_screen.Size = New System.Drawing.Size(30, 31)
        Me.form_resident_button_show_keyboard_on_screen.TabIndex = 12
        Me.form_resident_button_show_keyboard_on_screen.UseVisualStyleBackColor = False
        Me.form_resident_button_show_keyboard_on_screen.Visible = False
        '
        'form_resident_gb_info
        '
        Me.form_resident_gb_info.BorderColor = System.Drawing.Color.Transparent
        Me.form_resident_gb_info.BorderThickness = 5
        Me.form_resident_gb_info.Controls.Add(Me.Label21)
        Me.form_resident_gb_info.Controls.Add(Me.Label12)
        Me.form_resident_gb_info.Controls.Add(Me.Label6)
        Me.form_resident_gb_info.Controls.Add(Me.Label5)
        Me.form_resident_gb_info.Controls.Add(Me.Label20)
        Me.form_resident_gb_info.Controls.Add(Me.Label13)
        Me.form_resident_gb_info.Controls.Add(Me.Label4)
        Me.form_resident_gb_info.Controls.Add(Me.Label3)
        Me.form_resident_gb_info.Controls.Add(Me.Label1)
        Me.form_resident_gb_info.Controls.Add(Me.form_resident_button_PRINT)
        Me.form_resident_gb_info.Controls.Add(Me.form_resident_check_sentiment_status_LABEL_last_updated_DISPLAY)
        Me.form_resident_gb_info.Controls.Add(Me.form_resident_label_subject_limit_onshow)
        Me.form_resident_gb_info.Controls.Add(Me.form_resident_check_sentiment_status_LABEL_current_status_DISPLAY)
        Me.form_resident_gb_info.Controls.Add(Me.form_resident_check_sentiment_status_LABEL_subject_DISPLAY)
        Me.form_resident_gb_info.Controls.Add(Me.form_resident_check_sentiment_status_LABEL_current_status)
        Me.form_resident_gb_info.Controls.Add(Me.form_resident_check_sentiment_status_LABEL_date_submitted_DISPLAY)
        Me.form_resident_gb_info.Controls.Add(Me.form_resident_check_sentiment_status_LABEL_last_updated)
        Me.form_resident_gb_info.Controls.Add(Me.form_resident_check_sentiment_status_LABEL_name_DISPLAY)
        Me.form_resident_gb_info.Controls.Add(Me.form_resident_check_sentiment_status_LABEL_name)
        Me.form_resident_gb_info.Controls.Add(Me.form_resident_check_sentiment_status_LABEL_ref_num_DISPLAY)
        Me.form_resident_gb_info.Controls.Add(Me.form_resident_check_sentiment_status_LABEL_subject)
        Me.form_resident_gb_info.Controls.Add(Me.form_resident_check_sentiment_status_LABEL_ref_num)
        Me.form_resident_gb_info.Controls.Add(Me.form_resident_check_sentiment_status_LABEL_date_submitted)
        Me.form_resident_gb_info.Location = New System.Drawing.Point(16, 24)
        Me.form_resident_gb_info.Name = "form_resident_gb_info"
        Me.form_resident_gb_info.Size = New System.Drawing.Size(864, 482)
        Me.form_resident_gb_info.TabIndex = 13
        Me.form_resident_gb_info.TabStop = False
        '
        'form_resident_button_PRINT
        '
        Me.form_resident_button_PRINT.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.form_resident_button_PRINT.BorderColor = System.Drawing.Color.Transparent
        Me.form_resident_button_PRINT.BorderThickness = 5
        Me.form_resident_button_PRINT.Cursor = System.Windows.Forms.Cursors.Hand
        Me.form_resident_button_PRINT.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold)
        Me.form_resident_button_PRINT.ForeColor = System.Drawing.Color.White
        Me.form_resident_button_PRINT.Location = New System.Drawing.Point(236, 434)
        Me.form_resident_button_PRINT.Name = "form_resident_button_PRINT"
        Me.form_resident_button_PRINT.Size = New System.Drawing.Size(435, 43)
        Me.form_resident_button_PRINT.TabIndex = 28
        Me.form_resident_button_PRINT.Text = "Print"
        Me.form_resident_button_PRINT.UseVisualStyleBackColor = False
        Me.form_resident_button_PRINT.Visible = False
        '
        'form_resident_check_sentiment_status_LABEL_last_updated_DISPLAY
        '
        Me.form_resident_check_sentiment_status_LABEL_last_updated_DISPLAY.AutoSize = True
        Me.form_resident_check_sentiment_status_LABEL_last_updated_DISPLAY.Font = New System.Drawing.Font("Arial Narrow", 14.25!)
        Me.form_resident_check_sentiment_status_LABEL_last_updated_DISPLAY.Location = New System.Drawing.Point(234, 391)
        Me.form_resident_check_sentiment_status_LABEL_last_updated_DISPLAY.Name = "form_resident_check_sentiment_status_LABEL_last_updated_DISPLAY"
        Me.form_resident_check_sentiment_status_LABEL_last_updated_DISPLAY.Size = New System.Drawing.Size(285, 23)
        Me.form_resident_check_sentiment_status_LABEL_last_updated_DISPLAY.TabIndex = 12
        Me.form_resident_check_sentiment_status_LABEL_last_updated_DISPLAY.Text = "12 Days, 24 Hours, and 23 Minutes ago"
        '
        'form_resident_label_subject_limit_onshow
        '
        Me.form_resident_label_subject_limit_onshow.AutoSize = True
        Me.form_resident_label_subject_limit_onshow.BackColor = System.Drawing.Color.Transparent
        Me.form_resident_label_subject_limit_onshow.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_resident_label_subject_limit_onshow.ForeColor = System.Drawing.Color.Silver
        Me.form_resident_label_subject_limit_onshow.Location = New System.Drawing.Point(930, 125)
        Me.form_resident_label_subject_limit_onshow.Name = "form_resident_label_subject_limit_onshow"
        Me.form_resident_label_subject_limit_onshow.Size = New System.Drawing.Size(22, 16)
        Me.form_resident_label_subject_limit_onshow.TabIndex = 19
        Me.form_resident_label_subject_limit_onshow.Text = "10"
        Me.form_resident_label_subject_limit_onshow.Visible = False
        '
        'form_resident_check_sentiment_status_LABEL_current_status_DISPLAY
        '
        Me.form_resident_check_sentiment_status_LABEL_current_status_DISPLAY.AutoSize = True
        Me.form_resident_check_sentiment_status_LABEL_current_status_DISPLAY.Font = New System.Drawing.Font("Arial Narrow", 14.25!)
        Me.form_resident_check_sentiment_status_LABEL_current_status_DISPLAY.Location = New System.Drawing.Point(234, 359)
        Me.form_resident_check_sentiment_status_LABEL_current_status_DISPLAY.Name = "form_resident_check_sentiment_status_LABEL_current_status_DISPLAY"
        Me.form_resident_check_sentiment_status_LABEL_current_status_DISPLAY.Size = New System.Drawing.Size(142, 23)
        Me.form_resident_check_sentiment_status_LABEL_current_status_DISPLAY.TabIndex = 10
        Me.form_resident_check_sentiment_status_LABEL_current_status_DISPLAY.Text = "ACKNOWLEDGED"
        '
        'form_resident_check_sentiment_status_LABEL_subject_DISPLAY
        '
        Me.form_resident_check_sentiment_status_LABEL_subject_DISPLAY.AutoSize = True
        Me.form_resident_check_sentiment_status_LABEL_subject_DISPLAY.Font = New System.Drawing.Font("Arial Narrow", 14.25!)
        Me.form_resident_check_sentiment_status_LABEL_subject_DISPLAY.Location = New System.Drawing.Point(234, 328)
        Me.form_resident_check_sentiment_status_LABEL_subject_DISPLAY.Name = "form_resident_check_sentiment_status_LABEL_subject_DISPLAY"
        Me.form_resident_check_sentiment_status_LABEL_subject_DISPLAY.Size = New System.Drawing.Size(225, 23)
        Me.form_resident_check_sentiment_status_LABEL_subject_DISPLAY.TabIndex = 9
        Me.form_resident_check_sentiment_status_LABEL_subject_DISPLAY.Text = "SUBJECT SUBJECT SUBJECT"
        '
        'form_resident_check_sentiment_status_LABEL_current_status
        '
        Me.form_resident_check_sentiment_status_LABEL_current_status.AutoSize = True
        Me.form_resident_check_sentiment_status_LABEL_current_status.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold)
        Me.form_resident_check_sentiment_status_LABEL_current_status.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.form_resident_check_sentiment_status_LABEL_current_status.Location = New System.Drawing.Point(40, 359)
        Me.form_resident_check_sentiment_status_LABEL_current_status.Name = "form_resident_check_sentiment_status_LABEL_current_status"
        Me.form_resident_check_sentiment_status_LABEL_current_status.Size = New System.Drawing.Size(152, 22)
        Me.form_resident_check_sentiment_status_LABEL_current_status.TabIndex = 0
        Me.form_resident_check_sentiment_status_LABEL_current_status.Text = "Current Status:"
        '
        'form_resident_check_sentiment_status_LABEL_date_submitted_DISPLAY
        '
        Me.form_resident_check_sentiment_status_LABEL_date_submitted_DISPLAY.AutoSize = True
        Me.form_resident_check_sentiment_status_LABEL_date_submitted_DISPLAY.Font = New System.Drawing.Font("Arial Narrow", 14.25!)
        Me.form_resident_check_sentiment_status_LABEL_date_submitted_DISPLAY.Location = New System.Drawing.Point(234, 297)
        Me.form_resident_check_sentiment_status_LABEL_date_submitted_DISPLAY.Name = "form_resident_check_sentiment_status_LABEL_date_submitted_DISPLAY"
        Me.form_resident_check_sentiment_status_LABEL_date_submitted_DISPLAY.Size = New System.Drawing.Size(152, 23)
        Me.form_resident_check_sentiment_status_LABEL_date_submitted_DISPLAY.TabIndex = 8
        Me.form_resident_check_sentiment_status_LABEL_date_submitted_DISPLAY.Text = "September 31, 9999"
        '
        'form_resident_check_sentiment_status_LABEL_last_updated
        '
        Me.form_resident_check_sentiment_status_LABEL_last_updated.AutoSize = True
        Me.form_resident_check_sentiment_status_LABEL_last_updated.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold)
        Me.form_resident_check_sentiment_status_LABEL_last_updated.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.form_resident_check_sentiment_status_LABEL_last_updated.Location = New System.Drawing.Point(40, 391)
        Me.form_resident_check_sentiment_status_LABEL_last_updated.Name = "form_resident_check_sentiment_status_LABEL_last_updated"
        Me.form_resident_check_sentiment_status_LABEL_last_updated.Size = New System.Drawing.Size(139, 22)
        Me.form_resident_check_sentiment_status_LABEL_last_updated.TabIndex = 1
        Me.form_resident_check_sentiment_status_LABEL_last_updated.Text = "Last Updated:"
        '
        'form_resident_check_sentiment_status_LABEL_name_DISPLAY
        '
        Me.form_resident_check_sentiment_status_LABEL_name_DISPLAY.AutoSize = True
        Me.form_resident_check_sentiment_status_LABEL_name_DISPLAY.Font = New System.Drawing.Font("Arial Narrow", 14.25!)
        Me.form_resident_check_sentiment_status_LABEL_name_DISPLAY.Location = New System.Drawing.Point(230, 57)
        Me.form_resident_check_sentiment_status_LABEL_name_DISPLAY.Name = "form_resident_check_sentiment_status_LABEL_name_DISPLAY"
        Me.form_resident_check_sentiment_status_LABEL_name_DISPLAY.Size = New System.Drawing.Size(64, 23)
        Me.form_resident_check_sentiment_status_LABEL_name_DISPLAY.TabIndex = 7
        Me.form_resident_check_sentiment_status_LABEL_name_DISPLAY.Text = "000000"
        '
        'form_resident_check_sentiment_status_LABEL_name
        '
        Me.form_resident_check_sentiment_status_LABEL_name.AutoSize = True
        Me.form_resident_check_sentiment_status_LABEL_name.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold)
        Me.form_resident_check_sentiment_status_LABEL_name.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.form_resident_check_sentiment_status_LABEL_name.Location = New System.Drawing.Point(36, 57)
        Me.form_resident_check_sentiment_status_LABEL_name.Name = "form_resident_check_sentiment_status_LABEL_name"
        Me.form_resident_check_sentiment_status_LABEL_name.Size = New System.Drawing.Size(69, 22)
        Me.form_resident_check_sentiment_status_LABEL_name.TabIndex = 2
        Me.form_resident_check_sentiment_status_LABEL_name.Text = "Name:"
        '
        'form_resident_check_sentiment_status_LABEL_ref_num_DISPLAY
        '
        Me.form_resident_check_sentiment_status_LABEL_ref_num_DISPLAY.AutoSize = True
        Me.form_resident_check_sentiment_status_LABEL_ref_num_DISPLAY.Font = New System.Drawing.Font("Arial Narrow", 14.25!)
        Me.form_resident_check_sentiment_status_LABEL_ref_num_DISPLAY.Location = New System.Drawing.Point(234, 266)
        Me.form_resident_check_sentiment_status_LABEL_ref_num_DISPLAY.Name = "form_resident_check_sentiment_status_LABEL_ref_num_DISPLAY"
        Me.form_resident_check_sentiment_status_LABEL_ref_num_DISPLAY.Size = New System.Drawing.Size(64, 23)
        Me.form_resident_check_sentiment_status_LABEL_ref_num_DISPLAY.TabIndex = 6
        Me.form_resident_check_sentiment_status_LABEL_ref_num_DISPLAY.Text = "000000"
        '
        'form_resident_check_sentiment_status_LABEL_subject
        '
        Me.form_resident_check_sentiment_status_LABEL_subject.AutoSize = True
        Me.form_resident_check_sentiment_status_LABEL_subject.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold)
        Me.form_resident_check_sentiment_status_LABEL_subject.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.form_resident_check_sentiment_status_LABEL_subject.Location = New System.Drawing.Point(40, 329)
        Me.form_resident_check_sentiment_status_LABEL_subject.Name = "form_resident_check_sentiment_status_LABEL_subject"
        Me.form_resident_check_sentiment_status_LABEL_subject.Size = New System.Drawing.Size(92, 22)
        Me.form_resident_check_sentiment_status_LABEL_subject.TabIndex = 3
        Me.form_resident_check_sentiment_status_LABEL_subject.Text = "Subject: "
        '
        'form_resident_check_sentiment_status_LABEL_ref_num
        '
        Me.form_resident_check_sentiment_status_LABEL_ref_num.AutoSize = True
        Me.form_resident_check_sentiment_status_LABEL_ref_num.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold)
        Me.form_resident_check_sentiment_status_LABEL_ref_num.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.form_resident_check_sentiment_status_LABEL_ref_num.Location = New System.Drawing.Point(40, 266)
        Me.form_resident_check_sentiment_status_LABEL_ref_num.Name = "form_resident_check_sentiment_status_LABEL_ref_num"
        Me.form_resident_check_sentiment_status_LABEL_ref_num.Size = New System.Drawing.Size(194, 22)
        Me.form_resident_check_sentiment_status_LABEL_ref_num.TabIndex = 5
        Me.form_resident_check_sentiment_status_LABEL_ref_num.Text = "Reference Number: "
        '
        'form_resident_check_sentiment_status_LABEL_date_submitted
        '
        Me.form_resident_check_sentiment_status_LABEL_date_submitted.AutoSize = True
        Me.form_resident_check_sentiment_status_LABEL_date_submitted.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold)
        Me.form_resident_check_sentiment_status_LABEL_date_submitted.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.form_resident_check_sentiment_status_LABEL_date_submitted.Location = New System.Drawing.Point(40, 298)
        Me.form_resident_check_sentiment_status_LABEL_date_submitted.Name = "form_resident_check_sentiment_status_LABEL_date_submitted"
        Me.form_resident_check_sentiment_status_LABEL_date_submitted.Size = New System.Drawing.Size(158, 22)
        Me.form_resident_check_sentiment_status_LABEL_date_submitted.TabIndex = 4
        Me.form_resident_check_sentiment_status_LABEL_date_submitted.Text = "Date Submitted:"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.BackColor = System.Drawing.Color.Transparent
        Me.Label17.Font = New System.Drawing.Font("Arial", 9.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.ForeColor = System.Drawing.Color.White
        Me.Label17.Location = New System.Drawing.Point(147, 102)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(804, 16)
        Me.Label17.TabIndex = 42
        Me.Label17.Text = "PUBLIC FREEDOM SENTIMENT KIOSK SYSTEM FOR BARANGAY MUZON SOUTH, CITY OF SAN JOSE " & _
            "DEL MONTE, BULACAN" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox1.BackgroundImage = Global.Tambayan_Ng_Tinig.My.Resources.Resources.tntlogo
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Location = New System.Drawing.Point(13, 15)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(120, 120)
        Me.PictureBox1.TabIndex = 41
        Me.PictureBox1.TabStop = False
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.BackColor = System.Drawing.Color.Transparent
        Me.Label15.Font = New System.Drawing.Font("Arial Narrow", 39.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.White
        Me.Label15.Location = New System.Drawing.Point(136, 39)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(868, 63)
        Me.Label15.TabIndex = 40
        Me.Label15.Text = "SALOOBIN MO, PARA SA PAGBABAGO!" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold)
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(36, 97)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(95, 22)
        Me.Label1.TabIndex = 29
        Me.Label1.Text = "Address:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold)
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(422, 56)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(124, 22)
        Me.Label3.TabIndex = 30
        Me.Label3.Text = "Contact No.:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold)
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(14, 211)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(214, 22)
        Me.Label4.TabIndex = 28
        Me.Label4.Text = "Sentiment Information"
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label20.ForeColor = System.Drawing.Color.Black
        Me.Label20.Location = New System.Drawing.Point(15, 30)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(145, 15)
        Me.Label20.TabIndex = 38
        Me.Label20.Text = "(TALAAN NG RESIDENTE)"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Black
        Me.Label5.Location = New System.Drawing.Point(37, 79)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(77, 15)
        Me.Label5.TabIndex = 39
        Me.Label5.Text = "(PANGALAN)"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label6.ForeColor = System.Drawing.Color.Black
        Me.Label6.Location = New System.Drawing.Point(40, 118)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(65, 15)
        Me.Label6.TabIndex = 40
        Me.Label6.Text = "(TIRAHAN)"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label12.ForeColor = System.Drawing.Color.Black
        Me.Label12.Location = New System.Drawing.Point(426, 78)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(77, 15)
        Me.Label12.TabIndex = 41
        Me.Label12.Text = "(TELEPONO)"
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label21.ForeColor = System.Drawing.Color.Black
        Me.Label21.Location = New System.Drawing.Point(16, 233)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(176, 15)
        Me.Label21.TabIndex = 42
        Me.Label21.Text = "(TALAAN PARA SA SALOOBIN)"
        '
        'form_resident_check_sentiment_status
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.Tambayan_Ng_Tinig.My.Resources.Resources.bg0
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1320, 729)
        Me.Controls.Add(Me.Label17)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Label15)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "form_resident_check_sentiment_status"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "form_resident_check_sentiment_status"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.MyGroupBox1.ResumeLayout(False)
        Me.MyGroupBox1.PerformLayout()
        Me.form_resident_gb_info.ResumeLayout(False)
        Me.form_resident_gb_info.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents form_resident_check_sentiment_status_LABEL_current_status As System.Windows.Forms.Label
    Friend WithEvents form_resident_check_sentiment_status_LABEL_last_updated As System.Windows.Forms.Label
    Friend WithEvents form_resident_check_sentiment_status_LABEL_name As System.Windows.Forms.Label
    Friend WithEvents form_resident_check_sentiment_status_LABEL_subject As System.Windows.Forms.Label
    Friend WithEvents form_resident_check_sentiment_status_LABEL_date_submitted As System.Windows.Forms.Label
    Friend WithEvents form_resident_check_sentiment_status_LABEL_ref_num As System.Windows.Forms.Label
    Friend WithEvents form_resident_check_sentiment_status_LABEL_ref_num_DISPLAY As System.Windows.Forms.Label
    Friend WithEvents form_resident_check_sentiment_status_LABEL_name_DISPLAY As System.Windows.Forms.Label
    Friend WithEvents form_resident_check_sentiment_status_LABEL_date_submitted_DISPLAY As System.Windows.Forms.Label
    Friend WithEvents form_resident_check_sentiment_status_LABEL_subject_DISPLAY As System.Windows.Forms.Label
    Friend WithEvents form_resident_check_sentiment_status_LABEL_current_status_DISPLAY As System.Windows.Forms.Label
    Friend WithEvents form_resident_check_sentiment_status_LABEL_last_updated_DISPLAY As System.Windows.Forms.Label
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents form_resident_button_back As Tambayan_Ng_Tinig.CustomOblongButton
    Friend WithEvents MyGroupBox1 As Tambayan_Ng_Tinig.MyGroupBox
    Friend WithEvents form_resident_check_sentiment_status_tb_message As System.Windows.Forms.TextBox
    Friend WithEvents form_resident_button_show_keyboard_on_screen As System.Windows.Forms.Button
    Friend WithEvents form_resident_gb_info As Tambayan_Ng_Tinig.MyGroupBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents form_resident_label_subject_limit_onshow As System.Windows.Forms.Label
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents form_resident_button_PRINT As Tambayan_Ng_Tinig.CustomOblongButton
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label21 As System.Windows.Forms.Label
End Class
