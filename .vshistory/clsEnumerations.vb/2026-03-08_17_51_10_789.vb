Public Class clsEnumerations
    Public Shared Enum ShowMsgImage
        Info
        Alert
        Confirm
        Critical
        Security
        UnderConstruction
        Login
        Logout
        Check
        Refresh
        Restricted
        _Stop
        Delete

    End Enum
    Public Shared Enum ShowMsgButtons
        One_Button
        Two_Button
        Three_Button
        Four_Button
    End Enum
    Public Shared Enum DefDialogResult
        Button1Clicked
        Button2Clicked
        Button3Clicked
        Button4Clicked
    End Enum

    Public Shared Enum ShowMsgDefaultButton
        Button1
        Button2
        Button3
        Button4
    End Enum
    Public Shared Enum SoundVal
        ohne = 0
        security_authorisation_required = 1
        security_authorisation_accepted = 2
        incorrect = 3
        unclear_please_repeat = 4
        you_are_not_authorised = 5
        Beep = 6
        checked = 7
        gameadd = 8
        ok = 9
        reminder = 10
        Houston_We_Have_A_Problem = 11

    End Enum
End Class
