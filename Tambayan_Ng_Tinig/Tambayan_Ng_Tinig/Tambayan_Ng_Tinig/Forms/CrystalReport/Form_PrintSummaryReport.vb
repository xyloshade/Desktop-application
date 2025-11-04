Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Windows.Forms

Public Class Form_PrintSummaryReport

    ' Private field to hold the report document passed to the constructor
    Private _reportToDisplay As ReportDocument

    ' NEW: Private field to hold the UserID that is passed from the calling form
    Private _userID As Integer

    ' NEW: Public ReadOnly property to expose the UserID
    Public ReadOnly Property UserID() As Integer
        Get
            Return _userID
        End Get
    End Property

    ' ** 1. REQUIRED: The new constructor that ACCEPTS the prepared report object **
    ' MODIFIED: Now accepts the UserID as a parameter.
    Public Sub New(ByVal reportToDisplay As ReportDocument, ByVal userID As Integer)
        InitializeComponent()
        ' Store the report passed from the calling form
        Me._reportToDisplay = reportToDisplay
        ' NEW: Store the UserID
        Me._userID = userID
    End Sub

    ' The parameterless constructor is kept to ensure the Visual Studio designer works correctly.
    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub Form_PrintSummaryReport_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        Try
            If Me._reportToDisplay IsNot Nothing Then

                ' ** 2. REQUIRED: Set the ReportSource to the pre-bound document **
                CrystalReportViewer_PrintSummarySentiment.ReportSource = Me._reportToDisplay

                ' === You can now access Me.UserID here if needed for logging/auditing ===
                ' Console.WriteLine("Summary Report loaded by UserID: " & Me.UserID)

                ' Refreshing the viewer forces it to re-render the content and toolbar
                CrystalReportViewer_PrintSummarySentiment.Refresh()

                ' Optional: If the printer is still hidden, check the viewer's properties:
                ' CrystalReportViewer_PrintSummarySentiment.ShowPrintButton = True 

            Else
                MessageBox.Show("Report object was not passed correctly. Cannot load report.", "Report Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.Close()
            End If

        Catch ex As Exception
            MessageBox.Show("Error loading summary report: " & ex.Message, "Report Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Me.Close()
    End Sub

End Class