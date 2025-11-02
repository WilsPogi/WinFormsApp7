Imports MySql.Data.MySqlClient

Public Class FrmLogin
    Private Sub FrmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Db.EnsureDb()              ' <-- creates DB & tables on first run
        txtUser.Focus()
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If txtUser.Text.Trim = "" OrElse txtPass.Text = "" Then
            MessageBox.Show("Enter username and password.")
            Exit Sub
        End If

        Try
            Using c = Db.GetConn()
                c.Open()

                ' ---- (A) Log attempt ----
                Using logTry As New MySqlCommand(
                    "INSERT INTO activity_log(username, action) VALUES(@u,'login_attempt')", c)
                    logTry.Parameters.AddWithValue("@u", txtUser.Text.Trim)
                    logTry.ExecuteNonQuery()
                End Using

                ' ---- (B) Check credentials ----
                Using cmd As New MySqlCommand(
                    "SELECT id FROM users WHERE username=@u AND password_hash=@p", c)
                    cmd.Parameters.AddWithValue("@u", txtUser.Text.Trim)
                    cmd.Parameters.AddWithValue("@p", Db.Hash(txtPass.Text.Trim()))
                    Dim obj = cmd.ExecuteScalar()

                    If obj IsNot Nothing Then
                        ' ---- (C) Log success ----
                        Using logOk As New MySqlCommand(
                            "INSERT INTO activity_log(username, action) VALUES(@u,'login')", c)
                            logOk.Parameters.AddWithValue("@u", txtUser.Text.Trim)
                            logOk.ExecuteNonQuery()
                        End Using

                        Session.SignIn(txtUser.Text.Trim)
                        Dim main As New FrmMain()
                        main.Show()
                        Me.Hide()
                    Else
                        ' ---- (D) Log failure ----
                        Using logFail As New MySqlCommand(
                            "INSERT INTO activity_log(username, action) VALUES(@u,'login_failed')", c)
                            logFail.Parameters.AddWithValue("@u", txtUser.Text.Trim)
                            logFail.ExecuteNonQuery()
                        End Using

                        MessageBox.Show("Invalid credentials.")
                        txtPass.Clear()
                        txtPass.Focus()
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Database error: " & ex.Message)
        End Try
    End Sub

    Private Sub lnkSignUp_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkSignUp.LinkClicked
        Using f As New FrmSignUp()
            f.ShowDialog(Me)
        End Using
    End Sub

    Private Sub chkShow_CheckedChanged(sender As Object, e As EventArgs) Handles chkShow.CheckedChanged
        txtPass.UseSystemPasswordChar = Not chkShow.Checked
    End Sub
End Class
