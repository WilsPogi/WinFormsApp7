Imports MySql.Data.MySqlClient

Public Class FrmSignUp
    Private Sub btnCreate_Click(sender As Object, e As EventArgs) Handles btnCreate.Click
        If txtUser.Text.Trim = "" OrElse txtPass.Text.Trim = "" Then
            MessageBox.Show("Please complete all fields.") : Exit Sub
        End If

        Try
            Using c = Db.GetConn()
                c.Open()
                Using cmd As New MySqlCommand("INSERT INTO users(username, password_hash) VALUES(@u, @p)", c)
                    cmd.Parameters.AddWithValue("@u", txtUser.Text.Trim)
                    cmd.Parameters.AddWithValue("@p", Db.Hash(txtPass.Text.Trim()))
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Account created! You can login now.")
            Me.Close()
        Catch ex As MySqlException
            If ex.Number = 1062 Then
                MessageBox.Show("Username already exists.")
            Else
                MessageBox.Show("Database error: " & ex.Message)
            End If
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub
End Class
