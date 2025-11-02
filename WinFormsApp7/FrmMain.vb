Public Class FrmMain
    Private Sub FrmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not Session.IsAuthenticated Then
            MessageBox.Show("Please login first.")
            Me.Close() : Exit Sub
        End If
        lblSystemTitle.Text = "LOGIN AND LOGOUT MANAGEMENT SYSTEM"
        lblWelcome.Text = $"Welcome, {Session.CurrentUser}!"
        lblInfo.Text = "Prepared by: Wilson T. Bornales Jr."
        lblInfo1.Text = "Jem Albert padios"
        lblInfo2.Text = "Emay Aguirre"
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Session.SignOut()
        For Each f In Application.OpenForms
            If TypeOf f Is FrmLogin Then
                CType(f, FrmLogin).Show()
                Exit For
            End If
        Next
        Me.Close()
    End Sub

    Private Sub lblInfo1_Click(sender As Object, e As EventArgs) Handles lblInfo1.Click

    End Sub
End Class
