Option Strict On

'Imports System.Text

Public Class clsShowMessage
    Private _dropDownValue As String
    Friend Property DropDownValue() As String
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
                        ByVal Buttons As clsEnumerations.ShowMsgButtons,
                        ByVal Title As String,
                        ByVal Optional ShowPrint As Boolean = False,
                        ByVal Optional ShowNeverAgain As Boolean = False,
                        ByVal Optional play_sound As Sound = Sound.ohne,
                        ByVal Optional Icon As clsEnumerations.ShowMsgImage = Nothing,
                        ByVal Optional ButtonX1Text As String = "",
                        ByVal Optional ButtonX2Text As String = "",
                        ByVal Optional ButtonX3Text As String = "",
                        ByVal Optional ButtonX4Text As String = ""
                        ) As DialogResult
        Return ShowMsg(Text, Question, Buttons, clsEnumerations.ShowMsgDefaultButton.Button1, Title, ShowPrint, ShowNeverAgain, play_sound,, Icon, ButtonX1Text, ButtonX2Text, ButtonX3Text, ButtonX4Text)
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
                        ByVal Buttons As clsEnumerations.ShowMsgButtons,
                        ByVal Optional ShowPrint As Boolean = False,
                        ByVal Optional ShowNeverAgain As Boolean = False,
                        ByVal Optional play_sound As Sound = Sound.ohne,
                        ByVal Optional Icon As clsEnumerations.ShowMsgImage = Nothing,
                        ByVal Optional Title As String = "",
                        ByVal Optional ButtonX1Text As String = "",
                        ByVal Optional ButtonX2Text As String = "",
                        ByVal Optional ButtonX3Text As String = "",
                        ByVal Optional ButtonX4Text As String = ""
                        ) As DialogResult
        Return ShowMsg(Text, Question, Buttons, clsEnumerations.ShowMsgDefaultButton.Button1, "", ShowPrint, ShowNeverAgain, play_sound,, Icon, ButtonX1Text, ButtonX2Text, ButtonX3Text)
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
                        ByVal Buttons As clsEnumerations.ShowMsgButtons,
                        ByVal DefaultButton As clsEnumerations.ShowMsgDefaultButton,
                        ByVal Optional Title As String = "",
                        ByVal Optional ShowPrint As Boolean = False,
                        ByVal Optional ShowNeverAgain As Boolean = False,
                        ByVal Optional Icon As clsEnumerations.ShowMsgImage = Nothing,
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
                        ByVal Icon As clsEnumerations.ShowMsgImage,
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
                        ByVal Icon As clsEnumerations.ShowMsgImage,
                        ByVal Buttons As clsEnumerations.ShowMsgButtons,
                        ByVal DefaultButton As clsEnumerations.ShowMsgDefaultButton,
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
                        ByVal Buttons As clsEnumerations.ShowMsgButtons,
                        ByVal DefaultButton As clsEnumerations.ShowMsgDefaultButton,
                        ByVal Title As String,
                        ByVal Optional ShowPrint As Boolean = False,
                        ByVal Optional ShowNeverAgain As Boolean = False,
                        ByVal Optional play_sound As Sound = Sound.ohne,
                        ByVal Optional DropDown() As String = Nothing,
                        ByVal Optional Icon As clsEnumerations.ShowMsgImage = Nothing,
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
            Case clsEnumerations.ShowMsgButtons.One_Button
                SMF.msgButton1.Visible = True
                If ButtonX1Text = "" Then
                    SMF.msgButton1.Text = "OK"
                Else
                    SMF.msgButton1.Text = ButtonX1Text
                End If
                SMF.msgButton1.DialogResult = CType(DialogResult.Button1Clicked, System.Windows.Forms.DialogResult)
                SMF.msgButton2.Visible = False
                SMF.msgButton3.Visible = False
                SMF.msgButton4.Visible = False

            Case clsEnumerations.ShowMsgButtons.Two_Button
                SMF.msgButton1.Visible = True
                If ButtonX1Text = "" Then
                    SMF.msgButton1.Text = "Yes"
                Else
                    SMF.msgButton1.Text = ButtonX1Text
                End If
                SMF.msgButton1.DialogResult = CType(DialogResult.Button1Clicked, System.Windows.Forms.DialogResult)
                SMF.msgButton2.Visible = True
                If ButtonX2Text = "" Then
                    SMF.msgButton2.Text = "No"
                Else
                    SMF.msgButton2.Text = ButtonX2Text
                End If
                SMF.msgButton2.DialogResult = CType(DialogResult.Button2Clicked, System.Windows.Forms.DialogResult)
                SMF.msgButton3.Visible = False
                SMF.msgButton4.Visible = False

            Case clsEnumerations.ShowMsgButtons.Three_Button
                SMF.msgButton1.Visible = True
                If ButtonX1Text = "" Then
                    SMF.msgButton1.Text = "Yes"
                Else
                    SMF.msgButton1.Text = ButtonX1Text
                End If
                SMF.msgButton1.DialogResult = CType(DialogResult.Button1Clicked, System.Windows.Forms.DialogResult)

                SMF.msgButton2.Visible = True
                If ButtonX2Text = "" Then
                    SMF.msgButton2.Text = "No"
                Else
                    SMF.msgButton2.Text = ButtonX2Text
                End If
                SMF.msgButton2.DialogResult = CType(DialogResult.Button2Clicked, System.Windows.Forms.DialogResult)

                SMF.msgButton3.Visible = True
                If ButtonX3Text = "" Then
                    SMF.msgButton3.Text = "Cancel"
                Else
                    SMF.msgButton3.Text = ButtonX3Text
                End If
                SMF.msgButton3.DialogResult = CType(DialogResult.Button3Clicked, System.Windows.Forms.DialogResult)
                SMF.msgButton4.Visible = False
            Case clsEnumerations.ShowMsgButtons.Four_Button
                SMF.msgButton1.Visible = True
                If ButtonX1Text = "" Then
                    SMF.msgButton1.Text = "Yes"
                Else
                    SMF.msgButton1.Text = ButtonX1Text
                End If
                SMF.msgButton1.DialogResult = CType(DialogResult.Button1Clicked, System.Windows.Forms.DialogResult)

                SMF.msgButton2.Visible = True
                If ButtonX2Text = "" Then
                    SMF.msgButton2.Text = "No"
                Else
                    SMF.msgButton2.Text = ButtonX2Text
                End If
                SMF.msgButton2.DialogResult = CType(DialogResult.Button2Clicked, System.Windows.Forms.DialogResult)

                SMF.msgButton3.Visible = True
                If ButtonX3Text = "" Then
                    SMF.msgButton3.Text = "Cancel"
                Else
                    SMF.msgButton3.Text = ButtonX3Text
                End If
                SMF.msgButton3.DialogResult = CType(DialogResult.Button3Clicked, System.Windows.Forms.DialogResult)

                SMF.msgButton4.Visible = True
                If ButtonX4Text = "" Then
                    SMF.msgButton4.Text = "Cancel"
                Else
                    SMF.msgButton4.Text = ButtonX4Text
                End If
                SMF.msgButton4.DialogResult = CType(DialogResult.Button4Clicked, System.Windows.Forms.DialogResult)
        End Select

        Select Case DefaultButton
            Case clsEnumerations.ShowMsgDefaultButton.Button1
                SMF.AcceptButton = SMF.msgButton1
            Case clsEnumerations.ShowMsgDefaultButton.Button2
                SMF.AcceptButton = SMF.msgButton2
            Case clsEnumerations.ShowMsgDefaultButton.Button3
                SMF.AcceptButton = SMF.msgButton3
        End Select

        SMF.SizeForm()
        SMF.StartPosition = FormStartPosition.CenterScreen

        Return CType(SMF.ShowDialog(), DialogResult)
    End Function
#End Region

#Region " ShowMsg methods - report exception "
    Public Function ShowMsg(ByVal Except As Exception, Optional ShowPrint As Boolean = False, Optional ShowNeverAgain As Boolean = False, Optional play_sound As Sound = Sound.ohne) As DialogResult
        Return ShowMsg(Except, clsEnumerations.ShowMsgImage.Alert, "", ShowPrint, ShowNeverAgain, play_sound)
    End Function
    Public Function ShowMsg(ByVal Except As Exception, ByVal Icon As clsEnumerations.ShowMsgImage, title As String, Optional ShowPrint As Boolean = False, Optional ShowNeverAgain As Boolean = False, Optional play_sound As Sound = Sound.ohne) As DialogResult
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
        Return ShowMsg("Sie haben nicht die erforderliche Berechtigung, diese Funktion zu nutzen.", clsEnumerations.ShowMsgImage.Security, "Access violation", False, False, Sound.you_are_not_authorised)
    End Function
    Public Function ShowUnderConstruction() As DialogResult
        Return ShowMsg("Diese Funktion ist derzeit nicht verfügbar.", clsEnumerations.ShowMsgImage.UnderConstruction, False, False, Sound.you_are_not_authorised)
    End Function
    Public Function ShowDeprecated(ByVal Alternative As String) As DialogResult
        Dim SMF As New frmMessage

        SMF.MessagePictureBox.Image = My.Resources.underconstruction.ToBitmap
        SMF.Text = "Funktion nicht verfügbar"
        SMF.SetText = "Die aufgerufene Funktion existiert nicht ."
        SMF.QuestionText = Alternative
        SMF.Sound = My.Resources.incorrect

        SMF.msgButton1.Visible = True
        SMF.msgButton1.Text = "OK"
        SMF.msgButton1.DialogResult = CType(DialogResult.Button1Clicked, System.Windows.Forms.DialogResult)
        SMF.msgButton2.Visible = False
        SMF.msgButton3.Visible = False

        'Resize the form
        SMF.SizeForm()

        'Set its starting position
        SMF.StartPosition = FormStartPosition.CenterScreen

        'Display the form modally and return its DialogResult
        Return CType(SMF.ShowDialog, DialogResult)
    End Function
#End Region

End Class

