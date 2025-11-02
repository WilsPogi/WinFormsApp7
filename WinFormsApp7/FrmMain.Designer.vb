<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmMain
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        lblWelcome = New Label()
        lblInfo = New Label()
        btnLogout = New Button()
        lblInfo1 = New Label()
        lblInfo2 = New Label()
        lblSystemTitle = New Label()
        lblTotalUsersTitle = New Label()
        lblTotalUsers = New Label()
        lblLastLoginTitle = New Label()
        lblLastLogin = New Label()
        btnRefresh = New Button()
        btnProfile = New Button()
        SuspendLayout()
        ' 
        ' lblWelcome
        ' 
        lblWelcome.AutoSize = True
        lblWelcome.Font = New Font("Segoe UI", 12F)
        lblWelcome.Location = New Point(335, 51)
        lblWelcome.Name = "lblWelcome"
        lblWelcome.Size = New Size(69, 28)
        lblWelcome.TabIndex = 0
        lblWelcome.Text = "Label1"
        ' 
        ' lblInfo
        ' 
        lblInfo.AutoSize = True
        lblInfo.Font = New Font("Segoe UI", 10.2F, FontStyle.Italic)
        lblInfo.Location = New Point(134, 94)
        lblInfo.Name = "lblInfo"
        lblInfo.Size = New Size(57, 23)
        lblInfo.TabIndex = 1
        lblInfo.Text = "Label2"
        ' 
        ' btnLogout
        ' 
        btnLogout.Location = New Point(357, 305)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(115, 35)
        btnLogout.TabIndex = 2
        btnLogout.Text = "Log Out"
        btnLogout.UseVisualStyleBackColor = True
        ' 
        ' lblInfo1
        ' 
        lblInfo1.AutoSize = True
        lblInfo1.Font = New Font("Segoe UI", 10.2F, FontStyle.Italic)
        lblInfo1.Location = New Point(264, 138)
        lblInfo1.Name = "lblInfo1"
        lblInfo1.Size = New Size(57, 23)
        lblInfo1.TabIndex = 3
        lblInfo1.Text = "Label1"
        ' 
        ' lblInfo2
        ' 
        lblInfo2.AutoSize = True
        lblInfo2.Font = New Font("Segoe UI", 10.2F, FontStyle.Italic)
        lblInfo2.Location = New Point(264, 179)
        lblInfo2.Name = "lblInfo2"
        lblInfo2.Size = New Size(57, 23)
        lblInfo2.TabIndex = 4
        lblInfo2.Text = "Label2"
        ' 
        ' lblSystemTitle
        ' 
        lblSystemTitle.AutoSize = True
        lblSystemTitle.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblSystemTitle.Location = New Point(116, 13)
        lblSystemTitle.Name = "lblSystemTitle"
        lblSystemTitle.Size = New Size(619, 38)
        lblSystemTitle.TabIndex = 5
        lblSystemTitle.Text = "LOGIN AND LOGOUT MANAGEMENT SYSTEM"
        ' 
        ' lblTotalUsersTitle
        ' 
        lblTotalUsersTitle.AutoSize = True
        lblTotalUsersTitle.Location = New Point(621, 84)
        lblTotalUsersTitle.Name = "lblTotalUsersTitle"
        lblTotalUsersTitle.Size = New Size(53, 20)
        lblTotalUsersTitle.TabIndex = 6
        lblTotalUsersTitle.Text = "Label1"
        ' 
        ' lblTotalUsers
        ' 
        lblTotalUsers.AutoSize = True
        lblTotalUsers.Location = New Point(621, 127)
        lblTotalUsers.Name = "lblTotalUsers"
        lblTotalUsers.Size = New Size(53, 20)
        lblTotalUsers.TabIndex = 7
        lblTotalUsers.Text = "Label1"
        ' 
        ' lblLastLoginTitle
        ' 
        lblLastLoginTitle.AutoSize = True
        lblLastLoginTitle.Location = New Point(621, 179)
        lblLastLoginTitle.Name = "lblLastLoginTitle"
        lblLastLoginTitle.Size = New Size(53, 20)
        lblLastLoginTitle.TabIndex = 8
        lblLastLoginTitle.Text = "Label1"
        ' 
        ' lblLastLogin
        ' 
        lblLastLogin.AutoSize = True
        lblLastLogin.Location = New Point(621, 228)
        lblLastLogin.Name = "lblLastLogin"
        lblLastLogin.Size = New Size(53, 20)
        lblLastLogin.TabIndex = 9
        lblLastLogin.Text = "Label1"
        ' 
        ' btnRefresh
        ' 
        btnRefresh.Location = New Point(612, 308)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(75, 32)
        btnRefresh.TabIndex = 10
        btnRefresh.Text = "Refresh"
        btnRefresh.UseVisualStyleBackColor = True
        ' 
        ' btnProfile
        ' 
        btnProfile.Location = New Point(148, 310)
        btnProfile.Name = "btnProfile"
        btnProfile.Size = New Size(77, 30)
        btnProfile.TabIndex = 11
        btnProfile.Text = "Profile"
        btnProfile.UseVisualStyleBackColor = True
        ' 
        ' FrmMain
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnProfile)
        Controls.Add(btnRefresh)
        Controls.Add(lblLastLogin)
        Controls.Add(lblLastLoginTitle)
        Controls.Add(lblTotalUsers)
        Controls.Add(lblTotalUsersTitle)
        Controls.Add(lblSystemTitle)
        Controls.Add(lblInfo2)
        Controls.Add(lblInfo1)
        Controls.Add(btnLogout)
        Controls.Add(lblInfo)
        Controls.Add(lblWelcome)
        Name = "FrmMain"
        Text = "FrmMain"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblWelcome As Label
    Friend WithEvents lblInfo As Label
    Friend WithEvents btnLogout As Button
    Friend WithEvents lblInfo1 As Label
    Friend WithEvents lblInfo2 As Label
    Friend WithEvents lblSystemTitle As Label
    Friend WithEvents lblTotalUsersTitle As Label
    Friend WithEvents lblTotalUsers As Label
    Friend WithEvents lblLastLoginTitle As Label
    Friend WithEvents lblLastLogin As Label
    Friend WithEvents btnRefresh As Button
    Friend WithEvents btnProfile As Button
End Class
