Option Strict On

Imports System.Drawing.Printing
Imports System.IO

Public Class frmMessage
    Private MessageText As String = ""
    Private WithEvents PD As Printing.PrintDocument = Nothing
    Private FormImage As Bitmap = Nothing
    Private ReadOnly DefaultTitle As String = "ShowMsg"

#Region "Properties"
    Private _msgButton1_DialogResult As New clsEnumerations.DefDialogResult
    Friend Property MsgButton1_DialogResult() As clsEnumerations.DefDialogResult
        Get
            Return _msgButton1_DialogResult
        End Get
        Set(ByVal value As clsEnumerations.DefDialogResult)
            _msgButton1_DialogResult = value
            MsgButton1.defDialogResult = CType(value, clsEnumerations.DefDialogResult)
        End Set
    End Property
    Private _msgButton2_DialogResult As New clsEnumerations.DefDialogResult
    Friend Property MsgButton2_DialogResult() As clsEnumerations.DefDialogResult
        Get
            Return _msgButton2_DialogResult
        End Get
        Set(ByVal value As clsEnumerations.DefDialogResult)
            _msgButton2_DialogResult = value
            MsgButton2.DialogResult = CType(value, clsEnumerations.DefDialogResult)
        End Set
    End Property
    Private _msgButton3_DialogResult As New clsEnumerations.DefDialogResult
    Friend Property MsgButton3_DialogResult() As clsEnumerations.DefDialogResult
        Get
            Return _msgButton3_DialogResult
        End Get
        Set(ByVal value As clsEnumerations.DefDialogResult)
            _msgButton3_DialogResult = value
            MsgButton3.DialogResult = CType(value, clsEnumerations.DefDialogResult)
        End Set
    End Property
    Private _msgButton4_DialogResult As New clsEnumerations.DefDialogResult
    Friend Property MsgButton4_DialogResult() As clsEnumerations.DefDialogResult
        Get
            Return _msgButton4_DialogResult
        End Get
        Set(ByVal value As clsEnumerations.DefDialogResult)
            _msgButton4_DialogResult = value
            MsgButton4.DialogResult = CType(value, clsEnumerations.DefDialogResult)
        End Set
    End Property
    Private _questionText As String = ""
    Friend Property QuestionText() As String
        Get
            Return _questionText
        End Get
        Set(ByVal value As String)
            _questionText = value
            MessageText = _settext
            If _questionText.Trim <> "" Then
                MessageText = MessageText & vbLf & vbLf & _questionText
            End If
            TextLabel1.Text = MessageText
        End Set
    End Property
    Private _settext As String = ""
    Friend Property SetText() As String
        Get
            Return _settext
        End Get
        Set(ByVal value As String)
            _settext = value
            MessageText = _settext
            If _questionText.Trim <> "" Then
                MessageText = MessageText & vbLf & vbLf & _questionText
            End If
            TextLabel1.Text = MessageText
        End Set
    End Property
    Private _msgButton1_visible As Boolean = False
    Friend Property MsgButton1_visible() As Boolean
        Get
            Return _msgButton1_visible
        End Get
        Set(ByVal value As Boolean)
            _msgButton1_visible = value
            MsgButton1.Visible = value
        End Set
    End Property
    Private _msgButton2_visible As Boolean = False
    Friend Property MsgButton2_visible() As Boolean
        Get
            Return _msgButton2_visible
        End Get
        Set(ByVal value As Boolean)
            _msgButton2_visible = value
            MsgButton2.Visible = value
        End Set
    End Property
    Private _msgButton3_visible As Boolean = False
    Friend Property MsgButton3_visible() As Boolean
        Get
            Return _msgButton3_visible
        End Get
        Set(ByVal value As Boolean)
            _msgButton3_visible = value
            MsgButton3.Visible = value
        End Set
    End Property
    Private _msgButton4_visible As Boolean = False
    Friend Property MsgButton4_visible() As Boolean
        Get
            Return _msgButton4_visible
        End Get
        Set(ByVal value As Boolean)
            _msgButton4_visible = value
            MsgButton4.Visible = value
        End Set
    End Property
    Private _msgButton1_text As String = ""
    Friend Property MsgButton1_text() As String
        Get
            Return _msgButton1_text
        End Get
        Set(ByVal value As String)
            _msgButton1_text = value
            MsgButton1.Text = value
        End Set
    End Property
    Private _msgButton2_text As String = ""
    Friend Property MsgButton2_text() As String
        Get
            Return _msgButton2_text
        End Get
        Set(ByVal value As String)
            _msgButton2_text = value
            MsgButton2.Text = value
        End Set
    End Property
    Private _msgButton3_text As String = ""
    Friend Property MsgButton3_text() As String
        Get
            Return _msgButton3_text
        End Get
        Set(ByVal value As String)
            _msgButton3_text = value
            MsgButton3.Text = value
        End Set
    End Property
    Private _msgButton4_text As String = ""
    Friend Property MsgButton4_text() As String
        Get
            Return _msgButton4_text
        End Get
        Set(ByVal value As String)
            _msgButton4_text = value
            MsgButton4.Text = value
        End Set
    End Property
    Private _Sound As UnmanagedMemoryStream
    Friend Property Sound() As UnmanagedMemoryStream
        Get
            Return _Sound
        End Get
        Set(ByVal value As UnmanagedMemoryStream)
            _Sound = value
        End Set
    End Property
    Private _ShowDropDown As Boolean
    Friend Property ShowDropDown() As Boolean
        Get
            Return _ShowDropDown
        End Get
        Set(ByVal value As Boolean)
            _ShowDropDown = value
            If _ShowDropDown Then
                ComboBox1.Visible = True
            Else
                ComboBox1.Visible = False
            End If
        End Set
    End Property
    Private _DropDown As New List(Of String)
    Friend Property DropDown As List(Of String)
        Get
            Return _DropDown
        End Get
        Set(ByVal value As List(Of String))
            _DropDown = value
            ComboBox1.Items.Clear()
            For Each ddi As String In _DropDown
                ComboBox1.Items.Add(ddi)
            Next
            ComboBox1.Visible = True
        End Set
    End Property

#End Region


    Private Sub ShowMsgForm_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim Btn As Button = TryCast(Me.AcceptButton, Button)

        If Btn IsNot Nothing AndAlso Btn.Visible Then
            Btn.Select()
        Else
            Me.MsgButton1.Select()
        End If
        'Call SizeForm()
        Me.StartPosition = FormStartPosition.CenterScreen

        ' ---------- Hintergund aller Labels setzen --------------------------------------------------
        Call SetCtrlBackground(Me, GetType(Label))

        Me.TopMost = True
    End Sub
    Private Sub ShowMsgForm_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        If e.CloseReason = CloseReason.UserClosing AndAlso Me.AcceptButton IsNot Nothing Then
            Me.DialogResult = CType(Me.AcceptButton, Button).DialogResult
        End If
        'If ComboBox1.Visible Then
        '    ShowMessage.DropDownValue = ComboBox1.Text
        'End If
        'Me.close
    End Sub
    friend Sub SizeForm()
        ' Exit Sub
        PrintLabel.Visible = False
        Dim NewHeight As Integer = 0
        Dim NewWidth As Integer = 0
        Dim PrintLabelHeight As Integer = 15
        Dim ComboBoxHeight As Integer = 21
        Dim tw As Integer = TextLabel1.Size.Width
        Dim th As Integer = TextLabel1.Height
        Dim d As Integer = TextLabel1.Height

        If ComboBox1.Items.Count > 0 Then
            ComboBoxHeight = ComboBox1.Height
            ComboBox1.Visible = True
        Else
            ComboBoxHeight = 0
            ComboBox1.Visible = False
        End If
        If PrintLabel.Visible Then
            PrintLabelHeight = PrintLabel.Height
        Else
            PrintLabelHeight = 0
        End If
        Dim top1 As Integer = TextLabel1.Top + TextLabel1.Height + 6
        Dim top2 As Integer = ComboBox1.Top + ComboBoxHeight + 6
        Dim top3 As Integer = PrintLabel.Top + PrintLabelHeight + 6
        Dim top4 As Integer = MsgButton1.Top
        Dim top5 As Integer = MsgButton1.Top

        NewHeight = top1
        If ComboBox1.Visible OrElse ComboBoxHeight > 0 Then
            NewHeight = NewHeight + ComboBoxHeight + 6 + 20
        End If
        If PrintLabel.Visible Then
            NewHeight = NewHeight + PrintLabelHeight + 6
        End If
        NewHeight = NewHeight + MsgButton1.Height + 50
        NewWidth = TextLabel1.Location.X + TextLabel1.Size.Width + 25

        Me.Size = New Size(NewWidth, NewHeight)
        PrintLabel.Anchor = AnchorStyles.Right Or AnchorStyles.Bottom
        ComboBox1.Anchor = AnchorStyles.Right Or AnchorStyles.Bottom
        MsgButton1.Anchor = AnchorStyles.Right Or AnchorStyles.Bottom
        MsgButton2.Anchor = AnchorStyles.Right Or AnchorStyles.Bottom
        MsgButton3.Anchor = AnchorStyles.Right Or AnchorStyles.Bottom

    End Sub
    Private Sub ShowMsgForm_Resize(sender As Object, e As EventArgs) Handles Me.Resize
        TextLabel1.Height = 2000
        Dim msize As New Size(TextLabel1.Width, 2000)
        Dim g As Graphics = TextLabel1.CreateGraphics()
        g.PageUnit = GraphicsUnit.Point
        Dim Size As SizeF = g.MeasureString(TextLabel1.Text, TextLabel1.Font)
        TextLabel1.Height = CInt(Size.Height)
    End Sub
    Private Sub SetCtrlBackground(ByVal Frm As Form, CtrlType As Type)
        Dim allctl As New List(Of Control)
        For Each ctl As Control In FindControlRecursive(allctl, Frm, CtrlType)
            Application.DoEvents()
            If ctl.BackColor = Color.Gainsboro Then
                ctl.BackColor = Color.Transparent
            End If
        Next
    End Sub
    Private Sub SetCtrlBackground(ByVal Frm As UserControl, CtrlType As Type)
        Dim allctl As New List(Of Control)
        For Each ctl As Control In FindControlRecursive(allctl, Frm, CtrlType)
            Application.DoEvents()
            If ctl.BackColor = Color.Gainsboro Then
                ctl.BackColor = Color.Transparent
            End If
        Next
    End Sub

#Region "MessageButtons"
    Private Sub MsgButton1_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub
    Private Sub MsgButton3_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub
    Private Sub MsgButton2_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub
    Private Sub MsgButton4_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub

#End Region

    Public Sub New()
        InitializeComponent()
        Me.Text = ""
        Me.Icon = Nothing
    End Sub
    Private Sub PD_PrintPage(ByVal sender As Object, ByVal e As PrintPageEventArgs) Handles PD.PrintPage
        e.Graphics.DrawImage(FormImage, 100, 100)
    End Sub
    Private Sub PrintLabel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If PD IsNot Nothing Then Exit Sub 'A print is already in progress

        'Get an image of the form
        Dim G As Graphics = Me.CreateGraphics()
        FormImage = New Bitmap(Me.Width, Me.Height, G)
        Dim FG As Graphics = Graphics.FromImage(FormImage)
        Dim dc1 As IntPtr = G.GetHdc
        Dim dc2 As IntPtr = FG.GetHdc

        Dim WidthDiff As Integer = (Me.Width - Me.ClientRectangle.Width)
        Dim HeightDiff As Integer = (Me.Height - Me.ClientRectangle.Height)
        Dim BorderSize As Integer = WidthDiff \ 2
        Dim HeightTitleBar As Integer = HeightDiff - BorderSize

        'Win32.BitBlt(dc2, 0, 0, Me.ClientRectangle.Width + WidthDiff, Me.ClientRectangle.Height + HeightDiff, dc1, 0 - BorderSize, 0 - HeightTitleBar, Win32.SRCCOPY)

        G.ReleaseHdc(dc1)
        FG.ReleaseHdc(dc2)
        FG = Nothing
        G = Nothing

        'And print it
        PD = New Printing.PrintDocument
        PD.Print()

        'Then clean up
        PD.Dispose()
        FormImage = Nothing
    End Sub

    Private Function FindControlRecursive(ByVal list As List(Of Control), ByVal parent As Control, ByVal ctrlType As System.Type) As List(Of Control)
        If parent Is Nothing Then Return list
        If parent.GetType Is ctrlType Then
            list.Add(parent)
        End If
        For Each child As Control In parent.Controls
            FindControlRecursive(list, child, ctrlType)
        Next
        Return list
    End Function

#Region " ShowMsg methods - message only "
    Friend Function ShowMsg(ByVal MsgText As String, Optional ShowPrint As Boolean = False, Optional ShowNeverAgain As Boolean = False, Optional play_sound As clsEnumerations.SoundVal = clsEnumerations.SoundVal.ohne) As DialogResult
        Return ShowMsg(MsgText, clsEnumerations.ShowMsgImage.Alert, DefaultTitle, ShowPrint, ShowNeverAgain, play_sound)
    End Function
    Friend Function ShowMsg(ByVal MsgText As String, ByVal Icon As clsEnumerations.ShowMsgImage, Optional ShowPrint As Boolean = False, Optional ShowNeverAgain As Boolean = False, Optional play_sound As clsEnumerations.SoundVal = clsEnumerations.SoundVal.ohne) As DialogResult
        Return ShowMsg(MsgText, Icon, DefaultTitle, ShowPrint, ShowNeverAgain, play_sound)
    End Function
    Friend Function ShowMsg(ByVal MsgText As String, ByVal Icon As clsEnumerations.ShowMsgImage, ByVal Title As String, Optional ShowPrint As Boolean = False, Optional ShowNeverAgain As Boolean = False, Optional play_sound As clsEnumerations.SoundVal = clsEnumerations.SoundVal.ohne, ByVal Optional DropDown() As String = Nothing) As DialogResult
        Dim SMF As New frmMessage
        If ShowPrint Then
            SMF.PrintLabel.Visible = True
        Else
            SMF.PrintLabel.Visible = False
        End If
        SMF.Text = Title
        If Not IsNothing(DropDown) AndAlso DropDown.Count > 0 Then
            SMF.ShowDropDown = True
            SMF.DropDown = DropDown.ToList
        Else
            SMF.ShowDropDown = False
        End If
        Select Case Icon
            Case Nothing
                SMF.MessagePictureBox.Image = Nothing
            Case clsEnumerations.ShowMsgImage.Info
                SMF.MessagePictureBox.Image = My.Resources.info.ToBitmap
            Case clsEnumerations.ShowMsgImage.Alert
                SMF.MessagePictureBox.Image = My.Resources.alert.ToBitmap
            Case clsEnumerations.ShowMsgImage.Confirm
                SMF.MessagePictureBox.Image = My.Resources.confirm.ToBitmap
            Case clsEnumerations.ShowMsgImage.Critical
                SMF.MessagePictureBox.Image = My.Resources.critical.ToBitmap
            Case clsEnumerations.ShowMsgImage.Security
                SMF.MessagePictureBox.Image = My.Resources.security.ToBitmap
            Case clsEnumerations.ShowMsgImage.UnderConstruction
                SMF.MessagePictureBox.Image = My.Resources.underconstruction.ToBitmap
            Case clsEnumerations.ShowMsgImage.Login
                SMF.MessagePictureBox.Image = My.Resources.login.ToBitmap
            Case clsEnumerations.ShowMsgImage.Logout
                SMF.MessagePictureBox.Image = My.Resources.logout.ToBitmap
            Case clsEnumerations.ShowMsgImage.Check
                SMF.MessagePictureBox.Image = My.Resources.check.ToBitmap
            Case clsEnumerations.ShowMsgImage.Refresh
                SMF.MessagePictureBox.Image = My.Resources.refresh.ToBitmap
            Case clsEnumerations.ShowMsgImage.Restricted
                SMF.MessagePictureBox.Image = My.Resources.restricted.ToBitmap
            Case clsEnumerations.ShowMsgImage._Stop
                SMF.MessagePictureBox.Image = My.Resources._stop.ToBitmap
            Case clsEnumerations.ShowMsgImage.Delete
                SMF.MessagePictureBox.Image = My.Resources.delete.ToBitmap
            Case Else
                SMF.MessagePictureBox.Image = Nothing

        End Select
        Select Case play_sound
            Case clsEnumerations.SoundVal.ohne
                SMF.Sound = Nothing
            Case clsEnumerations.SoundVal.security_authorisation_required
                SMF.Sound = My.Resources.authorisation_required
            Case clsEnumerations.SoundVal.security_authorisation_accepted
                SMF.Sound = My.Resources.authorisation_accepted
            Case clsEnumerations.SoundVal.incorrect
                SMF.Sound = My.Resources.incorrect
            Case clsEnumerations.SoundVal.unclear_please_repeat
                SMF.Sound = My.Resources.unclear_please_repeat
            Case clsEnumerations.SoundVal.you_are_not_authorised
                SMF.Sound = My.Resources.you_are_not_authorised
            Case clsEnumerations.SoundVal.Beep
                SMF.Sound = My.Resources.beep
            Case clsEnumerations.SoundVal.checked
                SMF.Sound = My.Resources.checked
            Case clsEnumerations.SoundVal.gameadd
                SMF.Sound = My.Resources.gameadd
            Case clsEnumerations.SoundVal.ok
                SMF.Sound = My.Resources.ok
            Case clsEnumerations.SoundVal.reminder
                SMF.Sound = My.Resources.reminder
            Case clsEnumerations.SoundVal.Houston_We_Have_A_Problem
                SMF.Sound = My.Resources.Houston_We_Have_A_Problem
            Case Else
                SMF.Sound = Nothing
        End Select
        SMF.SetText = MsgText
        SMF.MsgButton1_visible = True
        SMF.MsgButton1_text = "OK"
        SMF.MsgButton2_visible = False
        SMF.MsgButton3_visible = False
        SMF.MsgButton1_DialogResult = clsEnumerations.DefDialogResult.Button1Clicked
        SMF.SizeForm()
        SMF.StartPosition = FormStartPosition.CenterScreen
        Return CType(SMF.ShowDialog, clsEnumerations.DefDialogResult)
    End Function

#End Region
End Class
