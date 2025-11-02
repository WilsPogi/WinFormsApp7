Imports MySql.Data.MySqlClient
Imports System.Security.Cryptography
Imports System.Text

Public Class Db
    ' Change password/port if needed
    Private Shared ReadOnly ServerConn As String =
    "server=127.0.0.1;user id=root;password=;port=3306;"

    Public Shared ReadOnly AppConn As String =
    "server=127.0.0.1;user id=root;password=;database=appdb;port=3306;"

    Public Shared Sub EnsureDb()
        ' Create DB if missing
        Using c As New MySqlConnection(ServerConn)
            c.Open()
            Using cmd As New MySqlCommand(
                "CREATE DATABASE IF NOT EXISTS appdb CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;", c)
                cmd.ExecuteNonQuery()
            End Using
        End Using

        ' Create tables if missing
        Using c As New MySqlConnection(AppConn)
            c.Open()
            Using cmd As New MySqlCommand(
"CREATE TABLE IF NOT EXISTS users (
  id INT AUTO_INCREMENT PRIMARY KEY,
  username VARCHAR(100) UNIQUE NOT NULL,
  password_hash VARCHAR(64) NOT NULL,
  created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);", c)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Public Shared Function GetConn() As MySqlConnection
        Return New MySqlConnection(AppConn)
    End Function

    Public Shared Function Hash(text As String) As String
        Using sha As SHA256 = SHA256.Create()
            Dim bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(text))
            Return BitConverter.ToString(bytes).Replace("-", "").ToLower()
        End Using
    End Function
End Class
