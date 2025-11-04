<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form_PrintSummaryReport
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
        Me.CrystalReportViewer_PrintSummarySentiment = New CrystalDecisions.Windows.Forms.CrystalReportViewer
        Me.PrintSummaryReport1 = New Tambayan_Ng_Tinig.PrintSummaryReport
        Me.Button1 = New System.Windows.Forms.Button
        Me.SuspendLayout()
        '
        'CrystalReportViewer_PrintSummarySentiment
        '
        Me.CrystalReportViewer_PrintSummarySentiment.ActiveViewIndex = 0
        Me.CrystalReportViewer_PrintSummarySentiment.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CrystalReportViewer_PrintSummarySentiment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.CrystalReportViewer_PrintSummarySentiment.Location = New System.Drawing.Point(0, 0)
        Me.CrystalReportViewer_PrintSummarySentiment.Name = "CrystalReportViewer_PrintSummarySentiment"
        Me.CrystalReportViewer_PrintSummarySentiment.ReportSource = Me.PrintSummaryReport1
        Me.CrystalReportViewer_PrintSummarySentiment.Size = New System.Drawing.Size(1320, 672)
        Me.CrystalReportViewer_PrintSummarySentiment.TabIndex = 1
        '
        'PrintSummaryReport1
        '
        '
        'Button1
        '
        Me.Button1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button1.AutoSize = True
        Me.Button1.Location = New System.Drawing.Point(1205, 682)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(106, 39)
        Me.Button1.TabIndex = 2
        Me.Button1.Text = "Close"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Form_PrintSummaryReport
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1320, 729)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.CrystalReportViewer_PrintSummarySentiment)
        Me.Name = "Form_PrintSummaryReport"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Print Summary Report"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents CrystalReportViewer_PrintSummarySentiment As CrystalDecisions.Windows.Forms.CrystalReportViewer
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents PrintSummaryReport1 As Tambayan_Ng_Tinig.PrintSummaryReport
End Class
