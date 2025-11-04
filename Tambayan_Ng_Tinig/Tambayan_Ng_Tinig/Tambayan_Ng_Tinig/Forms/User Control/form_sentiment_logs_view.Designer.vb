<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class form_sentiment_logs_view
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
        Me.Label1 = New System.Windows.Forms.Label
        Me.form_secretary_sentiment_logs_view_button_close = New System.Windows.Forms.Button
        Me.MyGroupBox2 = New Tambayan_Ng_Tinig.MyGroupBox
        Me.form_sentiment_logs_view_PANEL_logsdisplay = New System.Windows.Forms.Panel
        Me.MyGroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Arial Black", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(441, 13)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(218, 27)
        Me.Label1.TabIndex = 28
        Me.Label1.Text = "MY ACTIVITY LOGS"
        '
        'form_secretary_sentiment_logs_view_button_close
        '
        Me.form_secretary_sentiment_logs_view_button_close.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.form_secretary_sentiment_logs_view_button_close.Cursor = System.Windows.Forms.Cursors.Hand
        Me.form_secretary_sentiment_logs_view_button_close.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.form_secretary_sentiment_logs_view_button_close.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.form_secretary_sentiment_logs_view_button_close.ForeColor = System.Drawing.Color.White
        Me.form_secretary_sentiment_logs_view_button_close.Location = New System.Drawing.Point(498, 588)
        Me.form_secretary_sentiment_logs_view_button_close.Name = "form_secretary_sentiment_logs_view_button_close"
        Me.form_secretary_sentiment_logs_view_button_close.Size = New System.Drawing.Size(125, 37)
        Me.form_secretary_sentiment_logs_view_button_close.TabIndex = 30
        Me.form_secretary_sentiment_logs_view_button_close.Text = "Back"
        Me.form_secretary_sentiment_logs_view_button_close.UseVisualStyleBackColor = False
        '
        'MyGroupBox2
        '
        Me.MyGroupBox2.BackColor = System.Drawing.Color.NavajoWhite
        Me.MyGroupBox2.BorderColor = System.Drawing.Color.Transparent
        Me.MyGroupBox2.BorderThickness = 3
        Me.MyGroupBox2.Controls.Add(Me.form_sentiment_logs_view_PANEL_logsdisplay)
        Me.MyGroupBox2.Location = New System.Drawing.Point(28, 48)
        Me.MyGroupBox2.Name = "MyGroupBox2"
        Me.MyGroupBox2.Size = New System.Drawing.Size(996, 527)
        Me.MyGroupBox2.TabIndex = 29
        Me.MyGroupBox2.TabStop = False
        '
        'form_sentiment_logs_view_PANEL_logsdisplay
        '
        Me.form_sentiment_logs_view_PANEL_logsdisplay.AutoScroll = True
        Me.form_sentiment_logs_view_PANEL_logsdisplay.Location = New System.Drawing.Point(6, 6)
        Me.form_sentiment_logs_view_PANEL_logsdisplay.Name = "form_sentiment_logs_view_PANEL_logsdisplay"
        Me.form_sentiment_logs_view_PANEL_logsdisplay.Size = New System.Drawing.Size(984, 515)
        Me.form_sentiment_logs_view_PANEL_logsdisplay.TabIndex = 0
        '
        'form_sentiment_logs_view
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.Tambayan_Ng_Tinig.My.Resources.Resources.bg0
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1050, 640)
        Me.Controls.Add(Me.form_secretary_sentiment_logs_view_button_close)
        Me.Controls.Add(Me.MyGroupBox2)
        Me.Controls.Add(Me.Label1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "form_sentiment_logs_view"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "form_sentiment_logs_view"
        Me.MyGroupBox2.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents MyGroupBox2 As Tambayan_Ng_Tinig.MyGroupBox
    Friend WithEvents form_sentiment_logs_view_PANEL_logsdisplay As System.Windows.Forms.Panel
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents form_secretary_sentiment_logs_view_button_close As System.Windows.Forms.Button
End Class
