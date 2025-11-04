<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class form_resident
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(form_resident))
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Label16 = New System.Windows.Forms.Label
        Me.Label19 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.form_resident_button_submit = New Tambayan_Ng_Tinig.CustomOblongButton
        Me.MyGroupBox1 = New Tambayan_Ng_Tinig.MyGroupBox
        Me.form_resident_tb_message = New System.Windows.Forms.TextBox
        Me.form_resident_button_show_keyboard_on_screen = New System.Windows.Forms.Button
        Me.form_resident_gb_info = New Tambayan_Ng_Tinig.MyGroupBox
        Me.lblGuide = New System.Windows.Forms.Label
        Me.cmbSubdivision = New System.Windows.Forms.ComboBox
        Me.Label21 = New System.Windows.Forms.Label
        Me.Label20 = New System.Windows.Forms.Label
        Me.form_resident_maskedtb_contact_no = New System.Windows.Forms.MaskedTextBox
        Me.Label18 = New System.Windows.Forms.Label
        Me.Label14 = New System.Windows.Forms.Label
        Me.Label13 = New System.Windows.Forms.Label
        Me.Label12 = New System.Windows.Forms.Label
        Me.Label11 = New System.Windows.Forms.Label
        Me.Label10 = New System.Windows.Forms.Label
        Me.Label9 = New System.Windows.Forms.Label
        Me.Label8 = New System.Windows.Forms.Label
        Me.Label7 = New System.Windows.Forms.Label
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.txt_address01 = New System.Windows.Forms.TextBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.resident_form_rb_others = New Tambayan_Ng_Tinig.CustomRadioButton
        Me.resident_form_rb_feedback = New Tambayan_Ng_Tinig.CustomRadioButton
        Me.resident_form_rb_complaint = New Tambayan_Ng_Tinig.CustomRadioButton
        Me.resident_form_rb_suggestion = New Tambayan_Ng_Tinig.CustomRadioButton
        Me.form_resident_label_subject = New System.Windows.Forms.Label
        Me.form_resident_tb_name = New System.Windows.Forms.TextBox
        Me.form_resident_label_date = New System.Windows.Forms.Label
        Me.form_resident_tb_subject = New System.Windows.Forms.TextBox
        Me.form_resident_label_con_no = New System.Windows.Forms.Label
        Me.form_resident_tb_date = New System.Windows.Forms.TextBox
        Me.form_resident_label_address = New System.Windows.Forms.Label
        Me.form_resident_label_name = New System.Windows.Forms.Label
        Me.form_resident_label_subject_limit_onshow = New System.Windows.Forms.Label
        Me.form_resident_btn_login = New System.Windows.Forms.Button
        Me.Label15 = New System.Windows.Forms.Label
        Me.PictureBox1 = New System.Windows.Forms.PictureBox
        Me.Label17 = New System.Windows.Forms.Label
        Me.Panel1.SuspendLayout()
        Me.MyGroupBox1.SuspendLayout()
        Me.form_resident_gb_info.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.NavajoWhite
        Me.Panel1.Controls.Add(Me.Label16)
        Me.Panel1.Controls.Add(Me.Label19)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.form_resident_button_submit)
        Me.Panel1.Controls.Add(Me.MyGroupBox1)
        Me.Panel1.Controls.Add(Me.form_resident_gb_info)
        Me.Panel1.Location = New System.Drawing.Point(12, 145)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1296, 572)
        Me.Panel1.TabIndex = 0
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Label16.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.Label16.Location = New System.Drawing.Point(288, 536)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(340, 17)
        Me.Label16.TabIndex = 13
        Me.Label16.Text = "Do you want to check the status of your sentiment?"
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label19.ForeColor = System.Drawing.Color.Black
        Me.Label19.Location = New System.Drawing.Point(983, 45)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(153, 15)
        Me.Label19.TabIndex = 24
        Me.Label19.Text = "(MENSAHE NG SALOOBIN)"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold)
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(960, 23)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(192, 22)
        Me.Label2.TabIndex = 13
        Me.Label2.Text = "Sentiment Message"
        '
        'form_resident_button_submit
        '
        Me.form_resident_button_submit.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.form_resident_button_submit.BorderColor = System.Drawing.Color.Transparent
        Me.form_resident_button_submit.BorderThickness = 5
        Me.form_resident_button_submit.Cursor = System.Windows.Forms.Cursors.Hand
        Me.form_resident_button_submit.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold)
        Me.form_resident_button_submit.ForeColor = System.Drawing.Color.White
        Me.form_resident_button_submit.Location = New System.Drawing.Point(231, 484)
        Me.form_resident_button_submit.Name = "form_resident_button_submit"
        Me.form_resident_button_submit.Size = New System.Drawing.Size(435, 43)
        Me.form_resident_button_submit.TabIndex = 12
        Me.form_resident_button_submit.Text = "Submit"
        Me.form_resident_button_submit.UseVisualStyleBackColor = False
        '
        'MyGroupBox1
        '
        Me.MyGroupBox1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.MyGroupBox1.BorderThickness = 1
        Me.MyGroupBox1.Controls.Add(Me.form_resident_tb_message)
        Me.MyGroupBox1.Controls.Add(Me.form_resident_button_show_keyboard_on_screen)
        Me.MyGroupBox1.Location = New System.Drawing.Point(800, 80)
        Me.MyGroupBox1.Name = "MyGroupBox1"
        Me.MyGroupBox1.Size = New System.Drawing.Size(479, 468)
        Me.MyGroupBox1.TabIndex = 14
        Me.MyGroupBox1.TabStop = False
        '
        'form_resident_tb_message
        '
        Me.form_resident_tb_message.BackColor = System.Drawing.Color.White
        Me.form_resident_tb_message.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.form_resident_tb_message.Font = New System.Drawing.Font("Arial Narrow", 15.75!)
        Me.form_resident_tb_message.Location = New System.Drawing.Point(7, 7)
        Me.form_resident_tb_message.Multiline = True
        Me.form_resident_tb_message.Name = "form_resident_tb_message"
        Me.form_resident_tb_message.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.form_resident_tb_message.Size = New System.Drawing.Size(466, 453)
        Me.form_resident_tb_message.TabIndex = 11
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
        Me.form_resident_gb_info.BorderThickness = 0
        Me.form_resident_gb_info.Controls.Add(Me.lblGuide)
        Me.form_resident_gb_info.Controls.Add(Me.cmbSubdivision)
        Me.form_resident_gb_info.Controls.Add(Me.Label21)
        Me.form_resident_gb_info.Controls.Add(Me.Label20)
        Me.form_resident_gb_info.Controls.Add(Me.form_resident_maskedtb_contact_no)
        Me.form_resident_gb_info.Controls.Add(Me.Label18)
        Me.form_resident_gb_info.Controls.Add(Me.Label14)
        Me.form_resident_gb_info.Controls.Add(Me.Label13)
        Me.form_resident_gb_info.Controls.Add(Me.Label12)
        Me.form_resident_gb_info.Controls.Add(Me.Label11)
        Me.form_resident_gb_info.Controls.Add(Me.Label10)
        Me.form_resident_gb_info.Controls.Add(Me.Label9)
        Me.form_resident_gb_info.Controls.Add(Me.Label8)
        Me.form_resident_gb_info.Controls.Add(Me.Label7)
        Me.form_resident_gb_info.Controls.Add(Me.Label6)
        Me.form_resident_gb_info.Controls.Add(Me.Label5)
        Me.form_resident_gb_info.Controls.Add(Me.txt_address01)
        Me.form_resident_gb_info.Controls.Add(Me.Label4)
        Me.form_resident_gb_info.Controls.Add(Me.Label3)
        Me.form_resident_gb_info.Controls.Add(Me.Label1)
        Me.form_resident_gb_info.Controls.Add(Me.resident_form_rb_others)
        Me.form_resident_gb_info.Controls.Add(Me.resident_form_rb_feedback)
        Me.form_resident_gb_info.Controls.Add(Me.resident_form_rb_complaint)
        Me.form_resident_gb_info.Controls.Add(Me.resident_form_rb_suggestion)
        Me.form_resident_gb_info.Controls.Add(Me.form_resident_label_subject)
        Me.form_resident_gb_info.Controls.Add(Me.form_resident_tb_name)
        Me.form_resident_gb_info.Controls.Add(Me.form_resident_label_date)
        Me.form_resident_gb_info.Controls.Add(Me.form_resident_tb_subject)
        Me.form_resident_gb_info.Controls.Add(Me.form_resident_label_con_no)
        Me.form_resident_gb_info.Controls.Add(Me.form_resident_tb_date)
        Me.form_resident_gb_info.Controls.Add(Me.form_resident_label_address)
        Me.form_resident_gb_info.Controls.Add(Me.form_resident_label_name)
        Me.form_resident_gb_info.Controls.Add(Me.form_resident_label_subject_limit_onshow)
        Me.form_resident_gb_info.Location = New System.Drawing.Point(15, 11)
        Me.form_resident_gb_info.Name = "form_resident_gb_info"
        Me.form_resident_gb_info.Size = New System.Drawing.Size(913, 460)
        Me.form_resident_gb_info.TabIndex = 13
        Me.form_resident_gb_info.TabStop = False
        Me.form_resident_gb_info.Text = """Select Subdivision"""
        '
        'lblGuide
        '
        Me.lblGuide.AutoSize = True
        Me.lblGuide.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblGuide.ForeColor = System.Drawing.Color.Black
        Me.lblGuide.Location = New System.Drawing.Point(140, 185)
        Me.lblGuide.Name = "lblGuide"
        Me.lblGuide.Size = New System.Drawing.Size(65, 15)
        Me.lblGuide.TabIndex = 25
        Me.lblGuide.Text = "(TIRAHAN)"
        '
        'cmbSubdivision
        '
        Me.cmbSubdivision.BackColor = System.Drawing.SystemColors.Control
        Me.cmbSubdivision.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSubdivision.DropDownWidth = 250
        Me.cmbSubdivision.Font = New System.Drawing.Font("Arial Narrow", 14.25!)
        Me.cmbSubdivision.FormattingEnabled = True
        Me.cmbSubdivision.Location = New System.Drawing.Point(139, 119)
        Me.cmbSubdivision.Name = "cmbSubdivision"
        Me.cmbSubdivision.Size = New System.Drawing.Size(309, 31)
        Me.cmbSubdivision.TabIndex = 3
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label21.ForeColor = System.Drawing.Color.Black
        Me.Label21.Location = New System.Drawing.Point(19, 252)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(176, 15)
        Me.Label21.TabIndex = 38
        Me.Label21.Text = "(TALAAN PARA SA SALOOBIN)"
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label20.ForeColor = System.Drawing.Color.Black
        Me.Label20.Location = New System.Drawing.Point(11, 31)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(145, 15)
        Me.Label20.TabIndex = 37
        Me.Label20.Text = "(TALAAN NG RESIDENTE)"
        '
        'form_resident_maskedtb_contact_no
        '
        Me.form_resident_maskedtb_contact_no.BackColor = System.Drawing.Color.White
        Me.form_resident_maskedtb_contact_no.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.form_resident_maskedtb_contact_no.Font = New System.Drawing.Font("Arial Narrow", 14.25!)
        Me.form_resident_maskedtb_contact_no.Location = New System.Drawing.Point(632, 69)
        Me.form_resident_maskedtb_contact_no.Mask = "(999) 000-0000"
        Me.form_resident_maskedtb_contact_no.Name = "form_resident_maskedtb_contact_no"
        Me.form_resident_maskedtb_contact_no.Size = New System.Drawing.Size(110, 22)
        Me.form_resident_maskedtb_contact_no.TabIndex = 2
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Arial Narrow", 14.25!)
        Me.Label18.ForeColor = System.Drawing.Color.Black
        Me.Label18.Location = New System.Drawing.Point(598, 69)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(37, 23)
        Me.Label18.TabIndex = 36
        Me.Label18.Text = "+63"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.BackColor = System.Drawing.Color.Transparent
        Me.Label14.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold)
        Me.Label14.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.Label14.Location = New System.Drawing.Point(12, 230)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(214, 22)
        Me.Label14.TabIndex = 35
        Me.Label14.Text = "Sentiment Information"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.BackColor = System.Drawing.Color.Transparent
        Me.Label13.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.Label13.Location = New System.Drawing.Point(9, 10)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(202, 22)
        Me.Label13.TabIndex = 16
        Me.Label13.Text = "Resident Information"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label12.ForeColor = System.Drawing.Color.Black
        Me.Label12.Location = New System.Drawing.Point(476, 89)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(77, 15)
        Me.Label12.TabIndex = 34
        Me.Label12.Text = "(TELEPONO)"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label11.ForeColor = System.Drawing.Color.Black
        Me.Label11.Location = New System.Drawing.Point(685, 428)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(52, 15)
        Me.Label11.TabIndex = 33
        Me.Label11.Text = "(IBA PA)"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label10.ForeColor = System.Drawing.Color.Black
        Me.Label10.Location = New System.Drawing.Point(530, 428)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(95, 15)
        Me.Label10.TabIndex = 32
        Me.Label10.Text = "(KOMENTARYO)"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label9.ForeColor = System.Drawing.Color.Black
        Me.Label9.Location = New System.Drawing.Point(376, 428)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(72, 15)
        Me.Label9.TabIndex = 31
        Me.Label9.Text = "(REKLAMO)"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label8.ForeColor = System.Drawing.Color.Black
        Me.Label8.Location = New System.Drawing.Point(206, 429)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(76, 15)
        Me.Label8.TabIndex = 30
        Me.Label8.Text = "(MUNGKAHI)"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label7.ForeColor = System.Drawing.Color.Black
        Me.Label7.Location = New System.Drawing.Point(47, 317)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(53, 15)
        Me.Label7.TabIndex = 29
        Me.Label7.Text = "(PETSA)"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label6.ForeColor = System.Drawing.Color.Black
        Me.Label6.Location = New System.Drawing.Point(47, 428)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(83, 15)
        Me.Label6.TabIndex = 28
        Me.Label6.Text = "(KATEGORYA)"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label5.ForeColor = System.Drawing.Color.Black
        Me.Label5.Location = New System.Drawing.Point(47, 373)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(54, 15)
        Me.Label5.TabIndex = 27
        Me.Label5.Text = "(PAKSA)"
        '
        'txt_address01
        '
        Me.txt_address01.BackColor = System.Drawing.Color.White
        Me.txt_address01.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txt_address01.Font = New System.Drawing.Font("Arial Narrow", 15.75!)
        Me.txt_address01.Location = New System.Drawing.Point(139, 156)
        Me.txt_address01.Name = "txt_address01"
        Me.txt_address01.Size = New System.Drawing.Size(603, 25)
        Me.txt_address01.TabIndex = 4
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(39, 143)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(65, 15)
        Me.Label4.TabIndex = 24
        Me.Label4.Text = "(TIRAHAN)"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(39, 91)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(77, 15)
        Me.Label3.TabIndex = 23
        Me.Label3.Text = "(PANGALAN)"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold)
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(47, 405)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(102, 22)
        Me.Label1.TabIndex = 20
        Me.Label1.Text = "Category:"
        '
        'resident_form_rb_others
        '
        Me.resident_form_rb_others.AutoSize = True
        Me.resident_form_rb_others.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.resident_form_rb_others.CircleSize = 20
        Me.resident_form_rb_others.Cursor = System.Windows.Forms.Cursors.Hand
        Me.resident_form_rb_others.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.resident_form_rb_others.ForeColor = System.Drawing.Color.Black
        Me.resident_form_rb_others.Location = New System.Drawing.Point(649, 405)
        Me.resident_form_rb_others.Name = "resident_form_rb_others"
        Me.resident_form_rb_others.Size = New System.Drawing.Size(93, 26)
        Me.resident_form_rb_others.TabIndex = 10
        Me.resident_form_rb_others.TabStop = True
        Me.resident_form_rb_others.Text = "Others"
        Me.resident_form_rb_others.UseVisualStyleBackColor = True
        '
        'resident_form_rb_feedback
        '
        Me.resident_form_rb_feedback.AutoSize = True
        Me.resident_form_rb_feedback.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.resident_form_rb_feedback.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.resident_form_rb_feedback.CircleSize = 20
        Me.resident_form_rb_feedback.Cursor = System.Windows.Forms.Cursors.Hand
        Me.resident_form_rb_feedback.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.resident_form_rb_feedback.ForeColor = System.Drawing.Color.Black
        Me.resident_form_rb_feedback.Location = New System.Drawing.Point(502, 405)
        Me.resident_form_rb_feedback.Name = "resident_form_rb_feedback"
        Me.resident_form_rb_feedback.Size = New System.Drawing.Size(121, 26)
        Me.resident_form_rb_feedback.TabIndex = 9
        Me.resident_form_rb_feedback.TabStop = True
        Me.resident_form_rb_feedback.Text = "Feedback"
        Me.resident_form_rb_feedback.UseVisualStyleBackColor = True
        '
        'resident_form_rb_complaint
        '
        Me.resident_form_rb_complaint.AutoSize = True
        Me.resident_form_rb_complaint.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.resident_form_rb_complaint.CircleSize = 20
        Me.resident_form_rb_complaint.Cursor = System.Windows.Forms.Cursors.Hand
        Me.resident_form_rb_complaint.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.resident_form_rb_complaint.ForeColor = System.Drawing.Color.Black
        Me.resident_form_rb_complaint.Location = New System.Drawing.Point(337, 405)
        Me.resident_form_rb_complaint.Name = "resident_form_rb_complaint"
        Me.resident_form_rb_complaint.Size = New System.Drawing.Size(121, 26)
        Me.resident_form_rb_complaint.TabIndex = 8
        Me.resident_form_rb_complaint.TabStop = True
        Me.resident_form_rb_complaint.Text = "Complaint"
        Me.resident_form_rb_complaint.UseVisualStyleBackColor = True
        '
        'resident_form_rb_suggestion
        '
        Me.resident_form_rb_suggestion.AutoSize = True
        Me.resident_form_rb_suggestion.CheckedColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.resident_form_rb_suggestion.CircleSize = 20
        Me.resident_form_rb_suggestion.Cursor = System.Windows.Forms.Cursors.Hand
        Me.resident_form_rb_suggestion.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.resident_form_rb_suggestion.ForeColor = System.Drawing.Color.Black
        Me.resident_form_rb_suggestion.Location = New System.Drawing.Point(161, 405)
        Me.resident_form_rb_suggestion.Name = "resident_form_rb_suggestion"
        Me.resident_form_rb_suggestion.Size = New System.Drawing.Size(132, 26)
        Me.resident_form_rb_suggestion.TabIndex = 7
        Me.resident_form_rb_suggestion.TabStop = True
        Me.resident_form_rb_suggestion.Text = "Suggestion"
        Me.resident_form_rb_suggestion.UseVisualStyleBackColor = True
        '
        'form_resident_label_subject
        '
        Me.form_resident_label_subject.AutoSize = True
        Me.form_resident_label_subject.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold)
        Me.form_resident_label_subject.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.form_resident_label_subject.Location = New System.Drawing.Point(47, 350)
        Me.form_resident_label_subject.Name = "form_resident_label_subject"
        Me.form_resident_label_subject.Size = New System.Drawing.Size(87, 22)
        Me.form_resident_label_subject.TabIndex = 0
        Me.form_resident_label_subject.Text = "Subject:"
        '
        'form_resident_tb_name
        '
        Me.form_resident_tb_name.BackColor = System.Drawing.Color.White
        Me.form_resident_tb_name.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.form_resident_tb_name.Font = New System.Drawing.Font("Arial Narrow", 15.75!)
        Me.form_resident_tb_name.Location = New System.Drawing.Point(139, 70)
        Me.form_resident_tb_name.Name = "form_resident_tb_name"
        Me.form_resident_tb_name.Size = New System.Drawing.Size(309, 25)
        Me.form_resident_tb_name.TabIndex = 1
        '
        'form_resident_label_date
        '
        Me.form_resident_label_date.AutoSize = True
        Me.form_resident_label_date.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold)
        Me.form_resident_label_date.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.form_resident_label_date.Location = New System.Drawing.Point(47, 296)
        Me.form_resident_label_date.Name = "form_resident_label_date"
        Me.form_resident_label_date.Size = New System.Drawing.Size(59, 22)
        Me.form_resident_label_date.TabIndex = 0
        Me.form_resident_label_date.Text = "Date:"
        '
        'form_resident_tb_subject
        '
        Me.form_resident_tb_subject.BackColor = System.Drawing.Color.White
        Me.form_resident_tb_subject.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.form_resident_tb_subject.Font = New System.Drawing.Font("Arial Narrow", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_resident_tb_subject.Location = New System.Drawing.Point(139, 347)
        Me.form_resident_tb_subject.MaxLength = 80
        Me.form_resident_tb_subject.Name = "form_resident_tb_subject"
        Me.form_resident_tb_subject.Size = New System.Drawing.Size(603, 25)
        Me.form_resident_tb_subject.TabIndex = 6
        '
        'form_resident_label_con_no
        '
        Me.form_resident_label_con_no.AutoSize = True
        Me.form_resident_label_con_no.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_resident_label_con_no.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.form_resident_label_con_no.Location = New System.Drawing.Point(476, 69)
        Me.form_resident_label_con_no.Name = "form_resident_label_con_no"
        Me.form_resident_label_con_no.Size = New System.Drawing.Size(124, 22)
        Me.form_resident_label_con_no.TabIndex = 0
        Me.form_resident_label_con_no.Text = "Contact No.:"
        '
        'form_resident_tb_date
        '
        Me.form_resident_tb_date.BackColor = System.Drawing.Color.White
        Me.form_resident_tb_date.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.form_resident_tb_date.Enabled = False
        Me.form_resident_tb_date.Font = New System.Drawing.Font("Arial Narrow", 15.75!)
        Me.form_resident_tb_date.Location = New System.Drawing.Point(139, 294)
        Me.form_resident_tb_date.Name = "form_resident_tb_date"
        Me.form_resident_tb_date.Size = New System.Drawing.Size(309, 25)
        Me.form_resident_tb_date.TabIndex = 5
        '
        'form_resident_label_address
        '
        Me.form_resident_label_address.AutoSize = True
        Me.form_resident_label_address.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold)
        Me.form_resident_label_address.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.form_resident_label_address.Location = New System.Drawing.Point(39, 123)
        Me.form_resident_label_address.Name = "form_resident_label_address"
        Me.form_resident_label_address.Size = New System.Drawing.Size(95, 22)
        Me.form_resident_label_address.TabIndex = 0
        Me.form_resident_label_address.Text = "Address:"
        '
        'form_resident_label_name
        '
        Me.form_resident_label_name.AutoSize = True
        Me.form_resident_label_name.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold)
        Me.form_resident_label_name.ForeColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.form_resident_label_name.Location = New System.Drawing.Point(39, 70)
        Me.form_resident_label_name.Name = "form_resident_label_name"
        Me.form_resident_label_name.Size = New System.Drawing.Size(69, 22)
        Me.form_resident_label_name.TabIndex = 0
        Me.form_resident_label_name.Text = "Name:"
        '
        'form_resident_label_subject_limit_onshow
        '
        Me.form_resident_label_subject_limit_onshow.AutoSize = True
        Me.form_resident_label_subject_limit_onshow.BackColor = System.Drawing.Color.Transparent
        Me.form_resident_label_subject_limit_onshow.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_resident_label_subject_limit_onshow.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.form_resident_label_subject_limit_onshow.Location = New System.Drawing.Point(741, 353)
        Me.form_resident_label_subject_limit_onshow.Name = "form_resident_label_subject_limit_onshow"
        Me.form_resident_label_subject_limit_onshow.Size = New System.Drawing.Size(22, 16)
        Me.form_resident_label_subject_limit_onshow.TabIndex = 19
        Me.form_resident_label_subject_limit_onshow.Text = "10"
        Me.form_resident_label_subject_limit_onshow.Visible = False
        '
        'form_resident_btn_login
        '
        Me.form_resident_btn_login.BackColor = System.Drawing.Color.BlanchedAlmond
        Me.form_resident_btn_login.BackgroundImage = Global.Tambayan_Ng_Tinig.My.Resources.Resources.user_o
        Me.form_resident_btn_login.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.form_resident_btn_login.Cursor = System.Windows.Forms.Cursors.Hand
        Me.form_resident_btn_login.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.form_resident_btn_login.Location = New System.Drawing.Point(1283, 12)
        Me.form_resident_btn_login.Name = "form_resident_btn_login"
        Me.form_resident_btn_login.Size = New System.Drawing.Size(25, 25)
        Me.form_resident_btn_login.TabIndex = 0
        Me.form_resident_btn_login.UseVisualStyleBackColor = False
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.BackColor = System.Drawing.Color.Transparent
        Me.Label15.Font = New System.Drawing.Font("Arial Narrow", 39.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.White
        Me.Label15.Location = New System.Drawing.Point(136, 42)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(868, 63)
        Me.Label15.TabIndex = 14
        Me.Label15.Text = "SALOOBIN MO, PARA SA PAGBABAGO!" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox1.BackgroundImage = Global.Tambayan_Ng_Tinig.My.Resources.Resources.tntlogo
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Location = New System.Drawing.Point(13, 18)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(120, 120)
        Me.PictureBox1.TabIndex = 34
        Me.PictureBox1.TabStop = False
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.BackColor = System.Drawing.Color.Transparent
        Me.Label17.Font = New System.Drawing.Font("Arial", 9.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.ForeColor = System.Drawing.Color.White
        Me.Label17.Location = New System.Drawing.Point(147, 105)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(804, 16)
        Me.Label17.TabIndex = 39
        Me.Label17.Text = "PUBLIC FREEDOM SENTIMENT KIOSK SYSTEM FOR BARANGAY MUZON SOUTH, CITY OF SAN JOSE " & _
            "DEL MONTE, BULACAN" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'form_resident
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.BackgroundImage = Global.Tambayan_Ng_Tinig.My.Resources.Resources.bg0
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1320, 729)
        Me.ControlBox = False
        Me.Controls.Add(Me.Label17)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.form_resident_btn_login)
        Me.Controls.Add(Me.Panel1)
        Me.ForeColor = System.Drawing.Color.Transparent
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "form_resident"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Tambayan Ng Tinig"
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
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents form_resident_tb_message As System.Windows.Forms.TextBox
    Friend WithEvents form_resident_btn_login As System.Windows.Forms.Button
    'Friend WithEvents form_resident_button_show_keyboard_on_screen As System.Windows.Forms.Button
    'Changed it to
    Friend WithEvents form_resident_button_show_keyboard_on_screen As System.Windows.Forms.Button
    Friend WithEvents form_resident_gb_info As Tambayan_Ng_Tinig.MyGroupBox
    Friend WithEvents form_resident_label_name As System.Windows.Forms.Label
    Friend WithEvents form_resident_label_address As System.Windows.Forms.Label
    Friend WithEvents form_resident_label_con_no As System.Windows.Forms.Label
    Friend WithEvents form_resident_label_date As System.Windows.Forms.Label
    Friend WithEvents form_resident_label_subject As System.Windows.Forms.Label
    Friend WithEvents form_resident_tb_name As System.Windows.Forms.TextBox
    Friend WithEvents form_resident_tb_date As System.Windows.Forms.TextBox
    Friend WithEvents form_resident_tb_subject As System.Windows.Forms.TextBox
    Friend WithEvents MyGroupBox1 As Tambayan_Ng_Tinig.MyGroupBox
    Friend WithEvents form_resident_button_submit As Tambayan_Ng_Tinig.CustomOblongButton
    Friend WithEvents resident_form_rb_suggestion As Tambayan_Ng_Tinig.CustomRadioButton
    Friend WithEvents resident_form_rb_complaint As Tambayan_Ng_Tinig.CustomRadioButton
    Friend WithEvents resident_form_rb_others As Tambayan_Ng_Tinig.CustomRadioButton
    Friend WithEvents resident_form_rb_feedback As Tambayan_Ng_Tinig.CustomRadioButton
    Friend WithEvents form_resident_label_subject_limit_onshow As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents form_resident_maskedtb_contact_no As System.Windows.Forms.MaskedTextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txt_address01 As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents cmbSubdivision As System.Windows.Forms.ComboBox
    Friend WithEvents lblGuide As System.Windows.Forms.Label
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents Label17 As System.Windows.Forms.Label
End Class
