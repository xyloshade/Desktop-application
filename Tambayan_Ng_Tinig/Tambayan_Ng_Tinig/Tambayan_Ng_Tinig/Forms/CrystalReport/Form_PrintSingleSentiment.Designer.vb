<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form_PrintSingleSentiment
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
        Me.Button1 = New System.Windows.Forms.Button
        Me.CrystalReportViewer_PrintSingleSentiment = New CrystalDecisions.Windows.Forms.CrystalReportViewer
        Me.PrintSingleSentiment1 = New Tambayan_Ng_Tinig.PrintSingleSentiment
        Me.SuspendLayout()
        '
        'Button1
        '
        Me.Button1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button1.AutoSize = True
        Me.Button1.Location = New System.Drawing.Point(1205, 682)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(106, 39)
        Me.Button1.TabIndex = 1
        Me.Button1.Text = "Close"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'CrystalReportViewer_PrintSingleSentiment
        '
        Me.CrystalReportViewer_PrintSingleSentiment.ActiveViewIndex = 0
        Me.CrystalReportViewer_PrintSingleSentiment.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CrystalReportViewer_PrintSingleSentiment.AutoSize = True
        Me.CrystalReportViewer_PrintSingleSentiment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.CrystalReportViewer_PrintSingleSentiment.Location = New System.Drawing.Point(1, 0)
        Me.CrystalReportViewer_PrintSingleSentiment.Name = "CrystalReportViewer_PrintSingleSentiment"
        Me.CrystalReportViewer_PrintSingleSentiment.ReportSource = Me.PrintSingleSentiment1
        Me.CrystalReportViewer_PrintSingleSentiment.Size = New System.Drawing.Size(1319, 676)
        Me.CrystalReportViewer_PrintSingleSentiment.TabIndex = 2
        '
        'PrintSingleSentiment1
        '
        '
        'Form_PrintSingleSentiment
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1320, 729)
        Me.Controls.Add(Me.CrystalReportViewer_PrintSingleSentiment)
        Me.Controls.Add(Me.Button1)
        Me.Name = "Form_PrintSingleSentiment"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Print Current Sentiment"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents CrystalReportViewer_PrintSingleSentiment As CrystalDecisions.Windows.Forms.CrystalReportViewer
    Friend WithEvents PrintSingleSentiment1 As Tambayan_Ng_Tinig.PrintSingleSentiment
End Class
