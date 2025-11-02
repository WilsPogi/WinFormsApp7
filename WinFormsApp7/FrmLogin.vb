Imports MySql.Data.MySqlClient

Public Class FrmLogin
    Private Sub FrmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Db.EnsureDb()              ' <-- creates DB & tables on first run
        txtUser.Focus()
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If txtUser.Text.Trim = "" OrElse txtPass.Text = "" Then
            MessageBox.Show("Enter username and password.") : Exit Sub
        End If

        Using c = Db.GetConn()
            c.Open()
            Using cmd As New MySqlCommand("SELECT id FROM users WHERE username=@u AND password_hash=@p", c)
                cmd.Parameters.AddWithValue("@u", txtUser.Text.Trim)
                cmd.Parameters.AddWithValue("@p", Db.Hash(txtPass.Text.Trim()))
                Dim obj = cmd.ExecuteScalar()
                If obj IsNot Nothing Then
                    Session.SignIn(txtUser.Text.Trim)
                    Dim main As New FrmMain()
                    main.Show()
                    Me.Hide()
                Else
                    MessageBox.Show("Invalid credentials.")
                End If
            End Using
        End Using
    End Sub

    Private Sub lnkSignUp_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkSignUp.LinkClicked
        Dim f As New FrmSignUp()
        f.ShowDialog()
    End Sub

    Private Sub chkShow_CheckedChanged(sender As Object, e As EventArgs) Handles chkShow.CheckedChanged
        txtPass.UseSystemPasswordChar = Not chkShow.Checked
    End Sub
End Class
