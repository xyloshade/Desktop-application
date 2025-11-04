Imports System.Windows.Forms
Imports System.Drawing

Public Class MessageRowControl
    Inherits UserControl

    Private _messageId As Integer
    Private _senderName As String
    Private _subPreview As String
    Private _subDate As Date
    Private _subStatus As String
    Private _subCategory As String
    Private _isOnHold As Boolean

    Private lblName As Label
    Private lblDate As Label
    Private lblMessage As Label
    Private lblStatus As Label
    Private lblCategory As Label

    ' ---------------------------
    ' Scrolling Text Variables
    ' ---------------------------
    Private scrollTimer As New Timer()
    Private scrollPosition As Integer = 0
    Private originalMessageText As String = ""
    Private isMessageHovering As Boolean = False

    ' ---------------------------
    ' Hover Effect (Darken + Hand Cursor)
    ' ---------------------------
    Private originalBackColor As Color = Color.FromArgb(235, 225, 192)
    Private hoverBackColor As Color = Color.FromArgb(220, 210, 170)
    Private isHovered As Boolean = False

    ' ---------------------------
    ' Properties
    ' ---------------------------
    Public Property MessageId() As Integer
        Get
            Return _messageId
        End Get
        Set(ByVal value As Integer)
            _messageId = value
        End Set
    End Property

    Public Property SenderName() As String
        Get
            Return _senderName
        End Get
        Set(ByVal value As String)
            _senderName = value
            Me.lblName.Text = value
            AdjustMessagePosition()
        End Set
    End Property

    Public Property subjectPreview() As String
        Get
            Return _subPreview
        End Get
        Set(ByVal value As String)
            _subPreview = value
            originalMessageText = value
            Me.lblMessage.Text = value
        End Set
    End Property

    Public Property subjectDate() As Date
        Get
            Return _subDate
        End Get
        Set(ByVal value As Date)
            _subDate = value
            Me.lblDate.Text = value.ToString("dd MMM yyyy @ HH:mm")
        End Set
    End Property

    Public Property subjectStatus() As String
        Get
            Return _subStatus
        End Get
        Set(ByVal value As String)
            _subStatus = value
            UpdateStatusLabel()
        End Set
    End Property

    Public Property subjectCategory() As String
        Get
            Return _subCategory
        End Get
        Set(ByVal value As String)
            _subCategory = value
            If Me.lblCategory IsNot Nothing Then
                Me.lblCategory.Text = value
            End If
        End Set
    End Property

    Public Property IsOnHold() As Boolean
        Get
            Return _isOnHold
        End Get
        Set(ByVal value As Boolean)
            _isOnHold = value
            UpdateStatusLabel()
        End Set
    End Property

    ' ---------------------------
    ' Constructor
    ' ---------------------------
    Public Sub New()
        MyBase.New()
        InitializeComponent()

        Me.Height = 75
        Me.BackColor = originalBackColor
        Me.BorderStyle = BorderStyle.FixedSingle
        Me.AutoScroll = False
        Me.Padding = New Padding(0)

        ' --- Sender Name ---
        Me.lblName = New Label()
        Me.lblName.Location = New Point(10, 5)
        Me.lblName.AutoSize = True
        Me.lblName.Font = New Font("Arial", 12, FontStyle.Bold)
        Me.lblName.Anchor = AnchorStyles.Top Or AnchorStyles.Left

        ' --- Date (top-right) ---
        Me.lblDate = New Label()
        Me.lblDate.Location = New Point(305, 5)
        Me.lblDate.AutoSize = True
        Me.lblDate.Font = New Font("Arial", 8)
        Me.lblDate.TextAlign = ContentAlignment.TopRight
        Me.lblDate.Anchor = AnchorStyles.Top Or AnchorStyles.Right

        ' --- Message (subject) ---
        Me.lblMessage = New Label()
        Me.lblMessage.AutoSize = False
        Me.lblMessage.AutoEllipsis = True
        Me.lblMessage.Font = New Font("Arial", 12)
        Me.lblMessage.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Me.lblMessage.Cursor = Cursors.Hand
        Me.lblMessage.Height = 20
        Me.lblMessage.MaximumSize = New Size(0, 20)

        ' --- Category (bottom-right) ---
        Me.lblCategory = New Label()
        Me.lblCategory.AutoSize = True
        Me.lblCategory.Font = New Font("Arial", 9, FontStyle.Bold)
        Me.lblCategory.ForeColor = Color.FromArgb(44, 44, 44)
        Me.lblCategory.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        Me.lblCategory.TextAlign = ContentAlignment.BottomRight

        ' --- Status (bottom-right) ---
        Me.lblStatus = New Label()
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Font = New Font("Arial", 9, FontStyle.Bold)
        Me.lblStatus.ForeColor = Color.Black
        Me.lblStatus.TextAlign = ContentAlignment.TopRight
        Me.lblStatus.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right

        ' --- Timer Setup ---
        scrollTimer.Interval = 100
        AddHandler scrollTimer.Tick, AddressOf ScrollTimer_Tick

        ' --- Add Controls ---
        Me.Controls.Add(Me.lblName)
        Me.Controls.Add(Me.lblDate)
        Me.Controls.Add(Me.lblMessage)
        Me.Controls.Add(Me.lblStatus)
        Me.Controls.Add(Me.lblCategory)

        ' --- Event Handlers ---
        AddHandler lblName.Click, AddressOf Label_Click
        AddHandler lblDate.Click, AddressOf Label_Click
        AddHandler lblMessage.Click, AddressOf Label_Click
        AddHandler lblStatus.Click, AddressOf Label_Click
        AddHandler lblCategory.Click, AddressOf Label_Click

        ' Hover + Scrolling unified handlers
        AddHandler Me.MouseEnter, AddressOf Control_MouseEnter
        AddHandler Me.MouseLeave, AddressOf Control_MouseLeave
        For Each c As Control In Me.Controls
            AddHandler c.MouseEnter, AddressOf Control_MouseEnter
            AddHandler c.MouseLeave, AddressOf Control_MouseLeave
        Next

        AddHandler Me.Resize, AddressOf MessageRowControl_Resize

        AdjustMessagePosition()
        MessageRowControl_Resize(Me, EventArgs.Empty)
    End Sub

    ' ---------------------------
    ' Hover + Scrolling Unified Logic
    ' ---------------------------
    Private Sub Control_MouseEnter(ByVal sender As Object, ByVal e As EventArgs)
        isHovered = True
        Me.Cursor = Cursors.Hand
        Me.BackColor = hoverBackColor

        ' Start scrolling if needed
        If Not String.IsNullOrEmpty(originalMessageText) Then
            Dim textWidth As Integer = TextRenderer.MeasureText(originalMessageText, lblMessage.Font).Width
            If textWidth > lblMessage.Width Then
                isMessageHovering = True
                scrollPosition = 0
                lblMessage.AutoEllipsis = False
                scrollTimer.Start()
            End If
        End If
    End Sub

    Private Sub Control_MouseLeave(ByVal sender As Object, ByVal e As EventArgs)
        Dim pos As Point = Me.PointToClient(Cursor.Position)
        If Me.ClientRectangle.Contains(pos) Then Exit Sub

        isHovered = False
        Me.Cursor = Cursors.Default
        Me.BackColor = originalBackColor

        ' Stop scrolling
        isMessageHovering = False
        scrollTimer.Stop()
        scrollPosition = 0
        lblMessage.Text = originalMessageText
        lblMessage.AutoEllipsis = True
    End Sub

    ' ---------------------------
    ' Scrolling Text Animation
    ' ---------------------------
    Private Sub ScrollTimer_Tick(ByVal sender As Object, ByVal e As EventArgs)
        If isMessageHovering AndAlso Not String.IsNullOrEmpty(originalMessageText) Then
            scrollPosition += 1
            If scrollPosition < originalMessageText.Length Then
                lblMessage.Text = originalMessageText.Substring(scrollPosition) & "  ·  " & originalMessageText.Substring(0, scrollPosition)
            Else
                scrollPosition = 0
            End If
        End If
    End Sub

    ' ---------------------------
    ' Layout & Adjustment
    ' ---------------------------
    Private Sub AdjustMessagePosition()
        If Me.lblName IsNot Nothing AndAlso Me.lblMessage IsNot Nothing Then
            Me.lblMessage.Location = New Point(10, Me.lblName.Top + Me.lblName.Height + 3)
            Me.lblMessage.Width = Me.Width - 40
        End If
    End Sub

    Private Sub MessageRowControl_Resize(ByVal sender As Object, ByVal e As EventArgs)
        Dim rightMargin As Integer = 10
        Dim verticalPadding As Integer = 3

        Me.lblDate.Left = Me.Width - Me.lblDate.Width - rightMargin

        Dim maxMessageWidth As Integer = Me.Width - Me.lblDate.Width - 30
        If maxMessageWidth > 0 Then
            Me.lblMessage.Width = maxMessageWidth
        End If

        Me.lblStatus.Left = Me.Width - Me.lblStatus.Width - rightMargin
        Me.lblStatus.Top = Me.Height - Me.lblStatus.Height - rightMargin

        Me.lblCategory.Left = Me.Width - Me.lblCategory.Width - rightMargin
        Me.lblCategory.Top = Me.lblStatus.Top - Me.lblCategory.Height - verticalPadding - 2
    End Sub

    Private Sub UpdateStatusLabel()
        Me.lblStatus.Text = _subStatus
        MessageRowControl_Resize(Me, EventArgs.Empty)
    End Sub

    Private Sub Label_Click(ByVal sender As Object, ByVal e As EventArgs)
        Me.OnClick(e)
    End Sub

End Class
