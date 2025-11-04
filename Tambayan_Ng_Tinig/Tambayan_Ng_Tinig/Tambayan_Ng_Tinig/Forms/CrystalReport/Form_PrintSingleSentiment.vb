Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Data
Imports System.Windows.Forms

Public Class Form_PrintSingleSentiment

    ' Add UserID property (so we know who's printing)
    Private _userID As Integer
    Public Property UserID() As Integer
        Get
            Return _userID
        End Get
        Set(ByVal value As Integer)
            _userID = value
        End Set
    End Property

    Public SentimentData As DataSet  ' You will pass this dataset from the other form

    Private Sub Form_PrintSingleSentiment_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            ' Make sure dataset has data
            If SentimentData Is Nothing OrElse SentimentData.Tables.Count = 0 Then
                MessageBox.Show("No data available to load report.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            ' Load your Crystal Report file
            Dim rpt As New PrintSingleSentiment()  ' <-- this should be your .rpt class

            ' Bind the dataset that already contains sentiment_tbl + accounts_tbl + FullName
            rpt.SetDataSource(SentimentData)

            ' Show the report in the viewer
            CrystalReportViewer_PrintSingleSentiment.ReportSource = rpt
            CrystalReportViewer_PrintSingleSentiment.Refresh()

        Catch ex As Exception
            MessageBox.Show("Error loading report: " & ex.Message, "Report Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Me.Close()
    End Sub

    Private Sub PrintSingleSentiment1_InitReport(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PrintSingleSentiment1.InitReport

    End Sub
End Class