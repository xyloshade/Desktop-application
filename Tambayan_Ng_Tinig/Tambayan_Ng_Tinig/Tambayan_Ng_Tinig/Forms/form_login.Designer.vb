<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class form_login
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(form_login))
        Me.form_login_forgot_password = New System.Windows.Forms.LinkLabel
        Me.form_login_label_username = New System.Windows.Forms.Label
        Me.form_login_label_password = New System.Windows.Forms.Label
        Me.form_login_tb_username = New System.Windows.Forms.TextBox
        Me.form_login_tb_password = New System.Windows.Forms.TextBox
        Me.form_login_btn_login = New System.Windows.Forms.Button
        Me.form_login_PB_hide_password_icon = New System.Windows.Forms.PictureBox
        Me.form_login_PB_show_password_icon = New System.Windows.Forms.PictureBox
        Me.form_login_btn_gobackto_form_resident = New System.Windows.Forms.Button
        Me.form_login_button_minimize_app = New System.Windows.Forms.Button
        Me.form_login_button_exit_app = New System.Windows.Forms.Button
        Me.PictureBox1 = New System.Windows.Forms.PictureBox
        CType(Me.form_login_PB_hide_password_icon, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.form_login_PB_show_password_icon, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'form_login_forgot_password
        '
        Me.form_login_forgot_password.ActiveLinkColor = System.Drawing.Color.White
        Me.form_login_forgot_password.AutoSize = True
        Me.form_login_forgot_password.BackColor = System.Drawing.Color.Transparent
        Me.form_login_forgot_password.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_login_forgot_password.ForeColor = System.Drawing.Color.Black
        Me.form_login_forgot_password.LinkColor = System.Drawing.Color.White
        Me.form_login_forgot_password.Location = New System.Drawing.Point(90, 409)
        Me.form_login_forgot_password.Name = "form_login_forgot_password"
        Me.form_login_forgot_password.Size = New System.Drawing.Size(117, 20)
        Me.form_login_forgot_password.TabIndex = 18
        Me.form_login_forgot_password.TabStop = True
        Me.form_login_forgot_password.Text = "Forgot password?"
        '
        'form_login_label_username
        '
        Me.form_login_label_username.AutoSize = True
        Me.form_login_label_username.BackColor = System.Drawing.Color.Transparent
        Me.form_login_label_username.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_login_label_username.ForeColor = System.Drawing.Color.White
        Me.form_login_label_username.Location = New System.Drawing.Point(110, 213)
        Me.form_login_label_username.Name = "form_login_label_username"
        Me.form_login_label_username.Size = New System.Drawing.Size(70, 20)
        Me.form_login_label_username.TabIndex = 0
        Me.form_login_label_username.Text = "Username"
        '
        'form_login_label_password
        '
        Me.form_login_label_password.AutoSize = True
        Me.form_login_label_password.BackColor = System.Drawing.Color.Transparent
        Me.form_login_label_password.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_login_label_password.ForeColor = System.Drawing.Color.White
        Me.form_login_label_password.Location = New System.Drawing.Point(114, 281)
        Me.form_login_label_password.Name = "form_login_label_password"
        Me.form_login_label_password.Size = New System.Drawing.Size(68, 20)
        Me.form_login_label_password.TabIndex = 0
        Me.form_login_label_password.Text = "Password"
        '
        'form_login_tb_username
        '
        Me.form_login_tb_username.Location = New System.Drawing.Point(46, 237)
        Me.form_login_tb_username.Name = "form_login_tb_username"
        Me.form_login_tb_username.Size = New System.Drawing.Size(208, 20)
        Me.form_login_tb_username.TabIndex = 1
        '
        'form_login_tb_password
        '
        Me.form_login_tb_password.Location = New System.Drawing.Point(46, 305)
        Me.form_login_tb_password.Name = "form_login_tb_password"
        Me.form_login_tb_password.PasswordChar = Global.Microsoft.VisualBasic.ChrW(9679)
        Me.form_login_tb_password.Size = New System.Drawing.Size(208, 20)
        Me.form_login_tb_password.TabIndex = 2
        '
        'form_login_btn_login
        '
        Me.form_login_btn_login.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.form_login_btn_login.Cursor = System.Windows.Forms.Cursors.Hand
        Me.form_login_btn_login.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.form_login_btn_login.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_login_btn_login.ForeColor = System.Drawing.Color.White
        Me.form_login_btn_login.Location = New System.Drawing.Point(83, 363)
        Me.form_login_btn_login.Name = "form_login_btn_login"
        Me.form_login_btn_login.Size = New System.Drawing.Size(132, 43)
        Me.form_login_btn_login.TabIndex = 3
        Me.form_login_btn_login.Text = "Log in"
        Me.form_login_btn_login.UseVisualStyleBackColor = False
        '
        'form_login_PB_hide_password_icon
        '
        Me.form_login_PB_hide_password_icon.BackColor = System.Drawing.SystemColors.Window
        Me.form_login_PB_hide_password_icon.BackgroundImage = Global.Tambayan_Ng_Tinig.My.Resources.Resources.hide_password
        Me.form_login_PB_hide_password_icon.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.form_login_PB_hide_password_icon.Cursor = System.Windows.Forms.Cursors.Hand
        Me.form_login_PB_hide_password_icon.Location = New System.Drawing.Point(236, 307)
        Me.form_login_PB_hide_password_icon.Name = "form_login_PB_hide_password_icon"
        Me.form_login_PB_hide_password_icon.Size = New System.Drawing.Size(16, 16)
        Me.form_login_PB_hide_password_icon.TabIndex = 20
        Me.form_login_PB_hide_password_icon.TabStop = False
        '
        'form_login_PB_show_password_icon
        '
        Me.form_login_PB_show_password_icon.BackColor = System.Drawing.SystemColors.Window
        Me.form_login_PB_show_password_icon.BackgroundImage = Global.Tambayan_Ng_Tinig.My.Resources.Resources.view_password
        Me.form_login_PB_show_password_icon.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.form_login_PB_show_password_icon.Cursor = System.Windows.Forms.Cursors.Hand
        Me.form_login_PB_show_password_icon.Location = New System.Drawing.Point(236, 307)
        Me.form_login_PB_show_password_icon.Name = "form_login_PB_show_password_icon"
        Me.form_login_PB_show_password_icon.Size = New System.Drawing.Size(16, 16)
        Me.form_login_PB_show_password_icon.TabIndex = 19
        Me.form_login_PB_show_password_icon.TabStop = False
        '
        'form_login_btn_gobackto_form_resident
        '
        Me.form_login_btn_gobackto_form_resident.BackColor = System.Drawing.Color.White
        Me.form_login_btn_gobackto_form_resident.BackgroundImage = Global.Tambayan_Ng_Tinig.My.Resources.Resources.back0_removebg_preview
        Me.form_login_btn_gobackto_form_resident.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.form_login_btn_gobackto_form_resident.Cursor = System.Windows.Forms.Cursors.Hand
        Me.form_login_btn_gobackto_form_resident.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.form_login_btn_gobackto_form_resident.ForeColor = System.Drawing.Color.Transparent
        Me.form_login_btn_gobackto_form_resident.Location = New System.Drawing.Point(277, 476)
        Me.form_login_btn_gobackto_form_resident.Name = "form_login_btn_gobackto_form_resident"
        Me.form_login_btn_gobackto_form_resident.Size = New System.Drawing.Size(20, 20)
        Me.form_login_btn_gobackto_form_resident.TabIndex = 17
        Me.form_login_btn_gobackto_form_resident.UseVisualStyleBackColor = False
        '
        'form_login_button_minimize_app
        '
        Me.form_login_button_minimize_app.BackColor = System.Drawing.SystemColors.Window
        Me.form_login_button_minimize_app.BackgroundImage = Global.Tambayan_Ng_Tinig.My.Resources.Resources.minimize_21
        Me.form_login_button_minimize_app.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.form_login_button_minimize_app.Cursor = System.Windows.Forms.Cursors.Hand
        Me.form_login_button_minimize_app.Location = New System.Drawing.Point(1259, 1)
        Me.form_login_button_minimize_app.Name = "form_login_button_minimize_app"
        Me.form_login_button_minimize_app.Size = New System.Drawing.Size(30, 31)
        Me.form_login_button_minimize_app.TabIndex = 15
        Me.form_login_button_minimize_app.UseVisualStyleBackColor = False
        '
        'form_login_button_exit_app
        '
        Me.form_login_button_exit_app.BackColor = System.Drawing.Color.White
        Me.form_login_button_exit_app.BackgroundImage = Global.Tambayan_Ng_Tinig.My.Resources.Resources.x_removebg_preview
        Me.form_login_button_exit_app.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.form_login_button_exit_app.Cursor = System.Windows.Forms.Cursors.Hand
        Me.form_login_button_exit_app.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.form_login_button_exit_app.ForeColor = System.Drawing.Color.Transparent
        Me.form_login_button_exit_app.Location = New System.Drawing.Point(277, 3)
        Me.form_login_button_exit_app.Name = "form_login_button_exit_app"
        Me.form_login_button_exit_app.Size = New System.Drawing.Size(20, 20)
        Me.form_login_button_exit_app.TabIndex = 14
        Me.form_login_button_exit_app.UseVisualStyleBackColor = False
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox1.BackgroundImage = Global.Tambayan_Ng_Tinig.My.Resources.Resources.tntlogo
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Location = New System.Drawing.Point(68, 25)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(170, 170)
        Me.PictureBox1.TabIndex = 35
        Me.PictureBox1.TabStop = False
        '
        'form_login
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.BlanchedAlmond
        Me.BackgroundImage = Global.Tambayan_Ng_Tinig.My.Resources.Resources.bg0
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(300, 500)
        Me.ControlBox = False
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.form_login_PB_hide_password_icon)
        Me.Controls.Add(Me.form_login_PB_show_password_icon)
        Me.Controls.Add(Me.form_login_btn_gobackto_form_resident)
        Me.Controls.Add(Me.form_login_forgot_password)
        Me.Controls.Add(Me.form_login_button_minimize_app)
        Me.Controls.Add(Me.form_login_label_username)
        Me.Controls.Add(Me.form_login_button_exit_app)
        Me.Controls.Add(Me.form_login_label_password)
        Me.Controls.Add(Me.form_login_btn_login)
        Me.Controls.Add(Me.form_login_tb_username)
        Me.Controls.Add(Me.form_login_tb_password)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "form_login"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "LOGIN"
        CType(Me.form_login_PB_hide_password_icon, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.form_login_PB_show_password_icon, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents form_login_label_username As System.Windows.Forms.Label
    Friend WithEvents form_login_label_password As System.Windows.Forms.Label
    Friend WithEvents form_login_tb_username As System.Windows.Forms.TextBox
    Friend WithEvents form_login_tb_password As System.Windows.Forms.TextBox
    Friend WithEvents form_login_btn_login As System.Windows.Forms.Button
    Friend WithEvents form_login_button_minimize_app As System.Windows.Forms.Button
    Friend WithEvents form_login_button_exit_app As System.Windows.Forms.Button
    Friend WithEvents form_login_btn_gobackto_form_resident As System.Windows.Forms.Button
    Friend WithEvents form_login_forgot_password As System.Windows.Forms.LinkLabel
    Friend WithEvents form_login_PB_show_password_icon As System.Windows.Forms.PictureBox
    Friend WithEvents form_login_PB_hide_password_icon As System.Windows.Forms.PictureBox
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
End Class
