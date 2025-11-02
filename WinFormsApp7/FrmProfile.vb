Imports MySql.Data.MySqlClient

Public Class FrmProfile
    Private Sub FrmProfile_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "My Profile"
        LoadProfile()
    End Sub

    Private Sub LoadProfile()
        Try
            Using c = Db.GetConn()
                c.Open()
                Using cmd As New MySqlCommand("
                    SELECT full_name, photo_path
                    FROM users
                    WHERE username=@u;", c)
                    cmd.Parameters.AddWithValue("@u", Session.CurrentUser)
                    Using r = cmd.ExecuteReader()
                        If r.Read() Then
                            txtFullName.Text = If(IsDBNull(r("full_name")), "", r("full_name").ToString())
                            Dim p As String = If(IsDBNull(r("photo_path")), "", r("photo_path").ToString())
                            If Not String.IsNullOrWhiteSpace(p) AndAlso IO.File.Exists(p) Then
                                pic.Image = Image.FromFile(p)
                            Else
                                pic.Image = Nothing
                            End If
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Load error: " & ex.Message)
        End Try
    End Sub

    Private Function SavePhotoToLocal() As String
        If pic.Image Is Nothing Then Return Nothing
        Dim dir = IO.Path.Combine(Application.StartupPath, "photos")
        If Not IO.Directory.Exists(dir) Then IO.Directory.CreateDirectory(dir)
        Dim path = IO.Path.Combine(dir, $"profile_{Session.CurrentUser}_{DateTime.Now.Ticks}.jpg")
        pic.Image.Save(path, System.Drawing.Imaging.ImageFormat.Jpeg)
        Return path
    End Function

    Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
        Using ofd As New OpenFileDialog()
            ofd.Filter = "Images|*.jpg;*.jpeg;*.png"
            If ofd.ShowDialog() = DialogResult.OK Then
                Try
                    pic.Image = Image.FromFile(ofd.FileName)
                Catch
                    MessageBox.Show("Invalid image file.")
                End Try
            End If
        End Using
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            Using c = Db.GetConn()
                c.Open()

                Dim newPath As Object = DBNull.Value
                If pic.Image IsNot Nothing Then
                    Dim p = SavePhotoToLocal()
                    If Not String.IsNullOrWhiteSpace(p) Then newPath = p
                End If

                Using cmd As New MySqlCommand("
                    UPDATE users
                    SET full_name=@n, photo_path = COALESCE(@p, photo_path)
                    WHERE username=@u;", c)
                    cmd.Parameters.AddWithValue("@n", txtFullName.Text.Trim())
                    cmd.Parameters.AddWithValue("@p", newPath)
                    cmd.Parameters.AddWithValue("@u", Session.CurrentUser)
                    cmd.ExecuteNonQuery()
                End Using

                ' log activity (optional)
                Using logCmd As New MySqlCommand("
                    INSERT INTO activity_log(username, action)
                    VALUES(@u,'update_profile');", c)
                    logCmd.Parameters.AddWithValue("@u", Session.CurrentUser)
                    logCmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Profile saved.")
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As Exception
            MessageBox.Show("Save error: " & ex.Message)
        End Try
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub
End Class
