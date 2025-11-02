Imports MySql.Data.MySqlClient

Public Class FrmMain

    Private Sub FrmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not Session.IsAuthenticated Then
            MessageBox.Show("Please login first.")
            Me.Close()
            Exit Sub
        End If

        lblSystemTitle.Text = "LOGIN AND LOGOUT MANAGEMENT SYSTEM"
        lblWelcome.Text = $"Welcome, {Session.CurrentUser}!"
        lblInfo.Text = "Prepared by: Wilson T. Bornales Jr."
        lblInfo1.Text = "Jem Albert Padios"
        lblInfo2.Text = "Emay Aguirre"

        ' Titles
        lblTotalUsersTitle.Text = "Total Users:"
        lblLastLoginTitle.Text = "Last Login:"

        LoadDashboard()
    End Sub

    Private Sub LoadDashboard()
        Try
            Using c = Db.GetConn()
                c.Open()

                ' ---- Total users ----
                Using cmd As New MySqlCommand("SELECT COUNT(*) FROM users", c)
                    lblTotalUsers.Text = Convert.ToInt32(cmd.ExecuteScalar()).ToString()
                End Using

                ' ---- Last login of current user ----
                Using cmd As New MySqlCommand("
                    SELECT created_at
                    FROM activity_log
                    WHERE username=@u AND action='login'
                    ORDER BY id DESC
                    LIMIT 1;", c)
                    cmd.Parameters.AddWithValue("@u", Session.CurrentUser)
                    Dim ts = cmd.ExecuteScalar()
                    lblLastLogin.Text = If(ts Is Nothing, "—", Convert.ToDateTime(ts).ToString("yyyy-MM-dd HH:mm"))
                End Using
            End Using
        Catch ex As Exception
            lblTotalUsers.Text = "N/A"
            lblLastLogin.Text = "N/A"
        End Try
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadDashboard()
    End Sub

    ' ✅ Added: Open Profile form and refresh dashboard after closing
    Private Sub btnProfile_Click(sender As Object, e As EventArgs) Handles btnProfile.Click
        Using f As New FrmProfile()
            f.ShowDialog(Me)
        End Using
        LoadDashboard()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        ' log logout (optional)
        Try
            Using c = Db.GetConn()
                c.Open()
                Using cmd As New MySqlCommand("INSERT INTO activity_log(username, action) VALUES(@u,'logout')", c)
                    cmd.Parameters.AddWithValue("@u", Session.CurrentUser)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch
        End Try

        Session.SignOut()
        For Each f As Form In Application.OpenForms
            If TypeOf f Is FrmLogin Then
                CType(f, FrmLogin).Show()
                Exit For
            End If
        Next
        Me.Close()
    End Sub

End Class
