Option Strict On

'Imports System.Text

Public Module ShowMessage
    private _dropDownValue As String
    friend Property DropDownValue() As String
        Get
            Return _dropDownValue
        End Get
        Set(ByVal value As String)
            _dropDownValue = value
        End Set
    End Property

#Region " ShowMsg methods - get confirmation "
    ' --------------------------------------------------------------------------------------------------------
    ' Parameters:
    '    Text (String)           : 
    '    Question (String)       : 
    '    Buttons (ShowMsgButtons): 
    '    Title (String)          : 
    '    ShowPrint (Boolean)     : 
    '    ShowNeverAgain (Boolean): 
    '    play_sound (Sound)      : 
    ' --------------------------------------------------------------------------------------------------------
    Public Function ShowMsg(ByVal Text As String,
                        ByVal Question As String,
                        ByVal Buttons As ShowMsgButtons,
                        ByVal Title As String,
                        ByVal Optional ShowPrint As Boolean = False,
                        ByVal Optional ShowNeverAgain As Boolean = False,
                        ByVal Optional play_sound As Sound = Sound.ohne,
                        ByVal Optional Icon As ShowMsgImage = Nothing,
                        ByVal Optional ButtonX1Text As String = "",
                        ByVal Optional ButtonX2Text As String = "",
                        ByVal Optional ButtonX3Text As String = "",
                        ByVal Optional ButtonX4Text As String = ""
                        ) As DialogResult
        Return ShowMsg(Text, Question, Buttons, ShowMsgDefaultButton.Button1, Title, ShowPrint, ShowNeverAgain, play_sound,, Icon, ButtonX1Text, ButtonX2Text, ButtonX3Text, ButtonX4Text)
    End Function
    ' --------------------------------------------------------------------------------------------------------
    ' Parameters:
    '    Text (String)           : 
    '    Question (String)       : 
    '    Buttons (ShowMsgButtons): 
    '    ShowPrint (Boolean)     : 
    '    ShowNeverAgain (Boolean): 
    '    play_sound (Sound)      : 
    ' --------------------------------------------------------------------------------------------------------
    Public Function ShowMsg(ByVal Text As String,
                        ByVal Question As String,
                        ByVal Buttons As ShowMsgButtons,
                        ByVal Optional ShowPrint As Boolean = False,
                        ByVal Optional ShowNeverAgain As Boolean = False,
                        ByVal Optional play_sound As Sound = Sound.ohne,
                        ByVal Optional Icon As ShowMsgImage = Nothing,
                        ByVal Optional Title As String = "",
                        ByVal Optional ButtonX1Text As String = "",
                        ByVal Optional ButtonX2Text As String = "",
                        ByVal Optional ButtonX3Text As String = "",
                        ByVal Optional ButtonX4Text As String = ""
                        ) As DialogResult
        Return ShowMsg(Text, Question, Buttons, ShowMsgDefaultButton.Button1, "", ShowPrint, ShowNeverAgain, play_sound,, Icon, ButtonX1Text, ButtonX2Text, ButtonX3Text)
    End Function
    ' --------------------------------------------------------------------------------------------------------
    ' Parameters:
    '    Text (String)                       : 
    '    Question (String)                   : 
    '    Buttons (ShowMsgButtons)            : 
    '    DefaultButton (ShowMsgDefaultButton): 
    '    ShowPrint (Boolean)                 : 
    '    ShowNeverAgain (Boolean)            : 
    '    play_sound (Sound)                  : 
    ' --------------------------------------------------------------------------------------------------------
    Public Function ShowMsg(ByVal Text As String,
                        ByVal Question As String,
                        ByVal Buttons As ShowMsgButtons,
                        ByVal DefaultButton As ShowMsgDefaultButton,
                        ByVal Optional Title As String = "",
                        ByVal Optional ShowPrint As Boolean = False,
                        ByVal Optional ShowNeverAgain As Boolean = False,
                        ByVal Optional Icon As ShowMsgImage = Nothing,
                        ByVal Optional play_sound As Sound = Sound.ohne,
                        ByVal Optional ButtonX1Text As String = "",
                        ByVal Optional ButtonX2Text As String = "",
                        ByVal Optional ButtonX3Text As String = "",
                        ByVal Optional ButtonX4Text As String = ""
                        ) As DialogResult
        Return ShowMsg(Text, Question, Buttons, DefaultButton, "", ShowPrint, ShowNeverAgain, play_sound,, Icon, ButtonX1Text, ButtonX2Text, ButtonX3Text)
    End Function
    ' --------------------------------------------------------------------------------------------------------
    ' Parameters:
    '    Text (String)           : 
    '    Question (String)       : 
    '    Title (String)          : 
    '    Icon (ShowMsgImage)     : 
    '    DropDown (String())     : 
    '    ShowPrint (Boolean)     : 
    '    ShowNeverAgain (Boolean): 
    '    play_sound (Sound)      : 
    ' --------------------------------------------------------------------------------------------------------
    Public Function ShowMsg(ByVal Text As String,
                        ByVal Question As String,
                        ByVal Title As String,
                        ByVal Icon As ShowMsgImage,
                        ByVal DropDown() As String,
                        ByVal Optional ShowPrint As Boolean = False,
                        ByVal Optional ShowNeverAgain As Boolean = False,
                        ByVal Optional play_sound As Sound = Sound.ohne,
                        ByVal Optional ButtonX1Text As String = "",
                        ByVal Optional ButtonX2Text As String = "",
                        ByVal Optional ButtonX3Text As String = "",
                        ByVal Optional ButtonX4Text As String = ""
                        ) As Object
        Return ShowMsg(Text, Question, Nothing, Nothing, Title, ShowPrint, ShowNeverAgain, play_sound, DropDown, Icon, ButtonX1Text, ButtonX2Text, ButtonX3Text)
    End Function
    ' --------------------------------------------------------------------------------------------------------
    ' Parameters:
    '    Text (String)                       : 
    '    Question (String)                   : 
    '    Title (String)                      : 
    '    Icon (ShowMsgImage)                 : 
    '    Buttons (ShowMsgButtons)            : 
    '    DefaultButton (ShowMsgDefaultButton): 
    '    DropDown (String())                 : 
    '    ShowPrint (Boolean)                 : 
    '    ShowNeverAgain (Boolean)            : 
    '    play_sound (Sound)                  : 
    ' --------------------------------------------------------------------------------------------------------
    '! MessageBox mit Dropdown
    ' --------------------------------------------------------------------------------------------------------
    ' Code element name: ShowMsg
    ' Code element kind: Function
    ' Parameters:
    '    Text (String)                       : Message Text
    '    Question (String)                   : additional Question
    '    Title (String)                      : Message Title
    '    Icon (ShowMsgImage)                 : Message Icon
    '    Buttons (ShowMsgButtons)            : Buttons
    '    DefaultButton (ShowMsgDefaultButton): 
    '    DropDown (String())                 : 
    '    ShowPrint (Boolean)                 : 
    '    ShowNeverAgain (Boolean)            : 
    '    play_sound (Sound)                  : 
    '    ButtonX1Text (String)               : 
    '    ButtonX2Text (String)               : 
    '    ButtonX3Text (String)               : 
    '    ButtonX4Text (String)               : 
    ' Purpose: 
    ' --------------------------------------------------------------------------------------------------------
    Public Function ShowMsg(ByVal Text As String,
                        ByVal Question As String,
                        ByVal Title As String,
                        ByVal Icon As ShowMsgImage,
                        ByVal Buttons As ShowMsgButtons,
                        ByVal DefaultButton As ShowMsgDefaultButton,
                        ByVal DropDown() As String,
                        ByVal Optional ShowPrint As Boolean = False,
                        ByVal Optional ShowNeverAgain As Boolean = False,
                        ByVal Optional play_sound As Sound = Sound.ohne,
                        ByVal Optional ButtonX1Text As String = "",
                        ByVal Optional ButtonX2Text As String = "",
                        ByVal Optional ButtonX3Text As String = "",
                        ByVal Optional ButtonX4Text As String = ""
                        ) As Object
        Return ShowMsg(Text, Question, Buttons, DefaultButton, Title, ShowPrint, ShowNeverAgain, play_sound, DropDown, Icon, ButtonX1Text, ButtonX2Text, ButtonX3Text)
    End Function
    ' --------------------------------------------------------------------------------------------------------
    ' Parameters:
    '    Text (String)                       : 
    '    Question (String)                   : 
    '    Buttons (ShowMsgButtons)            : 
    '    DefaultButton (ShowMsgDefaultButton): 
    '    Title (String)                      : 
    '    ShowPrint (Boolean)                 : 
    '    ShowNeverAgain (Boolean)            : 
    '    play_sound (Sound)                  : 
    '    DropDown (String())                 : 
    '    Icon (ShowMsgImage)                 : 
    ' --------------------------------------------------------------------------------------------------------
    Public Function ShowMsg(ByVal Text As String,
                        ByVal Question As String,
                        ByVal Buttons As ShowMsgButtons,
                        ByVal DefaultButton As ShowMsgDefaultButton,
                        ByVal Title As String,
                        ByVal Optional ShowPrint As Boolean = False,
                        ByVal Optional ShowNeverAgain As Boolean = False,
                        ByVal Optional play_sound As Sound = Sound.ohne,
                        ByVal Optional DropDown() As String = Nothing,
                        ByVal Optional Icon As ShowMsgImage = Nothing,
                        ByVal Optional ButtonX1Text As String = "",
                        ByVal Optional ButtonX2Text As String = "",
                        ByVal Optional ButtonX3Text As String = "",
                        ByVal Optional ButtonX4Text As String = ""
                        ) As DialogResult
        Dim SMF As New frmMessage
        If ShowPrint Then
            SMF.PrintLabel.Visible = True
        Else
            SMF.PrintLabel.Visible = False
        End If
        SMF.MessagePictureBox.Image = My.Resources.confirm.ToBitmap
        SMF.Text = Title
        SMF.SetText = Trim(Text)

        SMF.QuestionText = Question
        If Not IsNothing(DropDown) AndAlso DropDown.Length > 0 Then
            SMF.ShowDropDown = True
            SMF.DropDown = DropDown.ToList
        Else
            SMF.ShowDropDown = False
        End If
        Select Case Icon
            Case ShowMsgImage.Info
                SMF.MessagePictureBox.Image = My.Resources.info.ToBitmap
            Case ShowMsgImage.Alert
                SMF.MessagePictureBox.Image = My.Resources.alert.ToBitmap
            Case ShowMsgImage.Confirm
                SMF.MessagePictureBox.Image = My.Resources.confirm.ToBitmap
            Case ShowMsgImage.Critical
                SMF.MessagePictureBox.Image = My.Resources.critical.ToBitmap
            Case ShowMsgImage.Security
                SMF.MessagePictureBox.Image = My.Resources.security.ToBitmap
            Case ShowMsgImage.UnderConstruction
                SMF.MessagePictureBox.Image = My.Resources.underconstruction.ToBitmap
            Case ShowMsgImage.Login
                SMF.MessagePictureBox.Image = My.Resources.login.ToBitmap
            Case ShowMsgImage.Logout
                SMF.MessagePictureBox.Image = My.Resources.logout.ToBitmap
            Case ShowMsgImage.Check
                SMF.MessagePictureBox.Image = My.Resources.check.ToBitmap
            Case ShowMsgImage.Refresh
                SMF.MessagePictureBox.Image = My.Resources.refresh.ToBitmap
            Case ShowMsgImage.Restricted
                SMF.MessagePictureBox.Image = My.Resources.restricted.ToBitmap
            Case ShowMsgImage._Stop
                SMF.MessagePictureBox.Image = My.Resources._stop.ToBitmap
            Case ShowMsgImage.Delete
                SMF.MessagePictureBox.Image = My.Resources.delete.ToBitmap
            Case Nothing
                SMF.MessagePictureBox.Image = Nothing
            Case Else
                SMF.MessagePictureBox.Image = Nothing

        End Select
        Select Case play_sound
            Case Sound.ohne
                SMF.Sound = Nothing
            Case Sound.security_authorisation_required
                SMF.Sound = My.Resources.authorisation_required
            Case Sound.security_authorisation_accepted
                SMF.Sound = My.Resources.authorisation_accepted
            Case Sound.incorrect
                SMF.Sound = My.Resources.incorrect
            Case Sound.unclear_please_repeat
                SMF.Sound = My.Resources.unclear_please_repeat
            Case Sound.you_are_not_authorised
                SMF.Sound = My.Resources.you_are_not_authorised
            Case Sound.Beep
                SMF.Sound = My.Resources.beep
            Case Sound.checked
                SMF.Sound = My.Resources.checked
            Case Sound.gameadd
                SMF.Sound = My.Resources.gameadd
            Case Sound.ok
                SMF.Sound = My.Resources.ok
            Case Sound.reminder
                SMF.Sound = My.Resources.reminder
            Case Sound.Houston_We_Have_A_Problem
                SMF.Sound = My.Resources.Houston_We_Have_A_Problem
            Case Else
                SMF.Sound = Nothing
        End Select

        Select Case Buttons
            Case ShowMsgButtons.One_Button
                SMF.MsgButton1.Visible = True
                If ButtonX1Text = "" Then
                    SMF.MsgButton1.Text = "OK"
                Else
                    SMF.MsgButton1.Text = ButtonX1Text
                End If
                SMF.MsgButton1.DialogResult = CType(DialogResult.Button1Clicked, System.Windows.Forms.DialogResult)
                SMF.MsgButton2.Visible = False
                SMF.MsgButton3.Visible = False
                SMF.MsgButton4.Visible = False

            Case ShowMsgButtons.Two_Button
                SMF.MsgButton1.Visible = True
                If ButtonX1Text = "" Then
                    SMF.MsgButton1.Text = "Yes"
                Else
                    SMF.MsgButton1.Text = ButtonX1Text
                End If
                SMF.MsgButton1.DialogResult = CType(DialogResult.Button1Clicked, System.Windows.Forms.DialogResult)
                SMF.MsgButton2.Visible = True
                If ButtonX2Text = "" Then
                    SMF.MsgButton2.Text = "No"
                Else
                    SMF.MsgButton2.Text = ButtonX2Text
                End If
                SMF.MsgButton2.DialogResult = CType(DialogResult.Button2Clicked, System.Windows.Forms.DialogResult)
                SMF.MsgButton3.Visible = False
                SMF.MsgButton4.Visible = False

            Case ShowMsgButtons.Three_Button
                SMF.MsgButton1.Visible = True
                If ButtonX1Text = "" Then
                    SMF.MsgButton1.Text = "Yes"
                Else
                    SMF.MsgButton1.Text = ButtonX1Text
                End If
                SMF.MsgButton1.DialogResult = CType(DialogResult.Button1Clicked, System.Windows.Forms.DialogResult)

                SMF.MsgButton2.Visible = True
                If ButtonX2Text = "" Then
                    SMF.MsgButton2.Text = "No"
                Else
                    SMF.MsgButton2.Text = ButtonX2Text
                End If
                SMF.MsgButton2.DialogResult = CType(DialogResult.Button2Clicked, System.Windows.Forms.DialogResult)

                SMF.MsgButton3.Visible = True
                If ButtonX3Text = "" Then
                    SMF.MsgButton3.Text = "Cancel"
                Else
                    SMF.MsgButton3.Text = ButtonX3Text
                End If
                SMF.MsgButton3.DialogResult = CType(DialogResult.Button3Clicked, System.Windows.Forms.DialogResult)
                SMF.MsgButton4.Visible = False
            Case ShowMsgButtons.Four_Button
                SMF.MsgButton1.Visible = True
                If ButtonX1Text = "" Then
                    SMF.MsgButton1.Text = "Yes"
                Else
                    SMF.MsgButton1.Text = ButtonX1Text
                End If
                SMF.MsgButton1.DialogResult = CType(DialogResult.Button1Clicked, System.Windows.Forms.DialogResult)

                SMF.MsgButton2.Visible = True
                If ButtonX2Text = "" Then
                    SMF.MsgButton2.Text = "No"
                Else
                    SMF.MsgButton2.Text = ButtonX2Text
                End If
                SMF.MsgButton2.DialogResult = CType(DialogResult.Button2Clicked, System.Windows.Forms.DialogResult)

                SMF.MsgButton3.Visible = True
                If ButtonX3Text = "" Then
                    SMF.MsgButton3.Text = "Cancel"
                Else
                    SMF.MsgButton3.Text = ButtonX3Text
                End If
                SMF.MsgButton3.DialogResult = CType(DialogResult.Button3Clicked, System.Windows.Forms.DialogResult)

                SMF.MsgButton4.Visible = True
                If ButtonX4Text = "" Then
                    SMF.MsgButton4.Text = "Cancel"
                Else
                    SMF.MsgButton4.Text = ButtonX4Text
                End If
                SMF.MsgButton4.DialogResult = CType(DialogResult.Button4Clicked, System.Windows.Forms.DialogResult)
        End Select

        Select Case DefaultButton
            Case ShowMsgDefaultButton.Button1
                SMF.AcceptButton = SMF.MsgButton1
            Case ShowMsgDefaultButton.Button2
                SMF.AcceptButton = SMF.MsgButton2
            Case ShowMsgDefaultButton.Button3
                SMF.AcceptButton = SMF.MsgButton3
        End Select

        SMF.SizeForm()
        SMF.StartPosition = FormStartPosition.CenterScreen

        Return CType(SMF.ShowDialog(), DialogResult)
    End Function
#End Region

#Region " ShowMsg methods - report exception "
    Public Function ShowMsg(ByVal Except As Exception, Optional ShowPrint As Boolean = False, Optional ShowNeverAgain As Boolean = False, Optional play_sound As Sound = Sound.ohne) As DialogResult
        Return ShowMsg(Except, ShowMsgImage.Alert, "", ShowPrint, ShowNeverAgain, play_sound)
    End Function
    Public Function ShowMsg(ByVal Except As Exception, ByVal Icon As ShowMsgImage, title As String, Optional ShowPrint As Boolean = False, Optional ShowNeverAgain As Boolean = False, Optional play_sound As Sound = Sound.ohne) As DialogResult
        Dim Msg As New System.Text.StringBuilder

        Select Case True
            Case TypeOf Except Is System.Data.DataException
                Dim Err As System.Data.DataException = CType(Except, System.Data.DataException)

                Msg.AppendLine("Database error: " + Err.Message)

                If Except.InnerException IsNot Nothing Then
                    Msg.AppendLine()
                    Msg.AppendLine("Reason: " + Err.InnerException.Message)
                End If

            Case TypeOf Except Is System.Runtime.InteropServices.COMException
                Dim Err As System.Runtime.InteropServices.COMException = CType(Except, System.Runtime.InteropServices.COMException)

                Msg.AppendLine("COM error: " + Err.Message)
                If Except.InnerException IsNot Nothing Then
                    Msg.AppendLine()
                    Msg.AppendLine("Inner exception: " + Err.InnerException.Message)
                End If

            Case Else
                Msg.AppendLine("An exception of type " + Except.GetType.ToString + " was thrown.")
                Msg.AppendLine()
                Msg.AppendLine("Message: " + Except.Message)
        End Select

        If Except.Data IsNot Nothing AndAlso Except.Data.Count > 0 Then
            Msg.AppendLine()
            Msg.Append("Data:")
            For Each de As DictionaryEntry In Except.Data
                Msg.AppendLine()
                Msg.AppendFormat("    {0} : {1}", de.Key.ToString, de.Value.ToString)
            Next
        End If

        Return ShowMsg(Msg.ToString, Icon, title, ShowPrint, ShowNeverAgain, play_sound)
    End Function
#End Region

#Region " ShowMsg methods - standardized messages "
    Public Function ShowAccessDenied() As DialogResult
        Return ShowMsg("Sie haben nicht die erforderliche Berechtigung, diese Funktion zu nutzen.", ShowMsgImage.Security, "Access violation", False, False, Sound.you_are_not_authorised)
    End Function
    Public Function ShowUnderConstruction() As DialogResult
        Return ShowMsg("Diese Funktion ist derzeit nicht verfügbar.", ShowMsgImage.UnderConstruction, False, False, Sound.you_are_not_authorised)
    End Function
    Public Function ShowDeprecated(ByVal Alternative As String) As DialogResult
        Dim SMF As New frmMessage

        SMF.MessagePictureBox.Image = My.Resources.underconstruction.ToBitmap
        SMF.Text = "Funktion nicht verfügbar"
        SMF.SetText = "Die aufgerufene Funktion existiert nicht ."
        SMF.QuestionText = Alternative
        SMF.Sound = My.Resources.incorrect

        SMF.MsgButton1.Visible = True
        SMF.MsgButton1.Text = "OK"
        SMF.MsgButton1.DialogResult = CType(DialogResult.Button1Clicked, System.Windows.Forms.DialogResult)
        SMF.MsgButton2.Visible = False
        SMF.MsgButton3.Visible = False

        'Resize the form
        SMF.SizeForm()

        'Set its starting position
        SMF.StartPosition = FormStartPosition.CenterScreen

        'Display the form modally and return its DialogResult
        Return CType(SMF.ShowDialog, DialogResult)
    End Function
#End Region

End Module

