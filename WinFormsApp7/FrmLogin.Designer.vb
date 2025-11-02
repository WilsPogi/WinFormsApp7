<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmLogin
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lblTitle = New Label()
        txtUser = New TextBox()
        txtPass = New TextBox()
        chkShow = New CheckBox()
        btnLogin = New Button()
        lnkSignUp = New LinkLabel()
        Label1 = New Label()
        Label2 = New Label()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 14F)
        lblTitle.Location = New Point(348, 9)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(80, 32)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Log In"
        ' 
        ' txtUser
        ' 
        txtUser.Location = New Point(335, 132)
        txtUser.Name = "txtUser"
        txtUser.Size = New Size(125, 27)
        txtUser.TabIndex = 1
        ' 
        ' txtPass
        ' 
        txtPass.Location = New Point(335, 192)
        txtPass.Name = "txtPass"
        txtPass.Size = New Size(132, 27)
        txtPass.TabIndex = 2
        ' 
        ' chkShow
        ' 
        chkShow.AutoSize = True
        chkShow.Location = New Point(335, 225)
        chkShow.Name = "chkShow"
        chkShow.Size = New Size(132, 24)
        chkShow.TabIndex = 3
        chkShow.Text = "Show Password"
        chkShow.UseVisualStyleBackColor = True
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.LightGray
        btnLogin.Font = New Font("Segoe UI", 12F)
        btnLogin.Location = New Point(335, 255)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(125, 44)
        btnLogin.TabIndex = 4
        btnLogin.Text = "Login"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' lnkSignUp
        ' 
        lnkSignUp.AutoSize = True
        lnkSignUp.Location = New Point(348, 302)
        lnkSignUp.Name = "lnkSignUp"
        lnkSignUp.Size = New Size(110, 20)
        lnkSignUp.TabIndex = 5
        lnkSignUp.TabStop = True
        lnkSignUp.Text = "Create Account"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(255, 139)
        Label1.Name = "Label1"
        Label1.Size = New Size(78, 20)
        Label1.TabIndex = 6
        Label1.Text = "Username:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(260, 199)
        Label2.Name = "Label2"
        Label2.Size = New Size(73, 20)
        Label2.TabIndex = 7
        Label2.Text = "Password:"
        ' 
        ' FrmLogin
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(lnkSignUp)
        Controls.Add(btnLogin)
        Controls.Add(chkShow)
        Controls.Add(txtPass)
        Controls.Add(txtUser)
        Controls.Add(lblTitle)
        Name = "FrmLogin"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents txtUser As TextBox
    Friend WithEvents txtPass As TextBox
    Friend WithEvents chkShow As CheckBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents lnkSignUp As LinkLabel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label

End Class
