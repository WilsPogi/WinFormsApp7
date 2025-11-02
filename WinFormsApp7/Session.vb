Public Module Session
    Public IsAuthenticated As Boolean = False
    Public CurrentUser As String = Nothing

    Public Sub SignIn(u As String)
        IsAuthenticated = True
        CurrentUser = u
    End Sub

    Public Sub SignOut()
        IsAuthenticated = False
        CurrentUser = Nothing
    End Sub
End Module
