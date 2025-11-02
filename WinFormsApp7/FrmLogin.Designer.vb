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
        lblTitle.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.Location = New Point(435, 35)
        lblTitle.Margin = New Padding(4, 0, 4, 0)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(99, 38)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Log In"
        ' 
        ' txtUser
        ' 
        txtUser.Location = New Point(419, 165)
        txtUser.Margin = New Padding(4, 4, 4, 4)
        txtUser.Name = "txtUser"
        txtUser.Size = New Size(164, 32)
        txtUser.TabIndex = 1
        ' 
        ' txtPass
        ' 
        txtPass.Location = New Point(419, 240)
        txtPass.Margin = New Padding(4, 4, 4, 4)
        txtPass.Name = "txtPass"
        txtPass.Size = New Size(164, 32)
        txtPass.TabIndex = 2
        ' 
        ' chkShow
        ' 
        chkShow.AutoSize = True
        chkShow.Location = New Point(419, 281)
        chkShow.Margin = New Padding(4, 4, 4, 4)
        chkShow.Name = "chkShow"
        chkShow.Size = New Size(164, 29)
        chkShow.TabIndex = 3
        chkShow.Text = "Show Password"
        chkShow.UseVisualStyleBackColor = True
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.WhiteSmoke
        btnLogin.Font = New Font("Segoe UI", 12F)
        btnLogin.Location = New Point(419, 319)
        btnLogin.Margin = New Padding(4, 4, 4, 4)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(156, 55)
        btnLogin.TabIndex = 4
        btnLogin.Text = "Login"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' lnkSignUp
        ' 
        lnkSignUp.AutoSize = True
        lnkSignUp.Location = New Point(419, 392)
        lnkSignUp.Margin = New Padding(4, 0, 4, 0)
        lnkSignUp.Name = "lnkSignUp"
        lnkSignUp.Size = New Size(141, 25)
        lnkSignUp.TabIndex = 5
        lnkSignUp.TabStop = True
        lnkSignUp.Text = "Create Account"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(319, 174)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(101, 25)
        Label1.TabIndex = 6
        Label1.Text = "Username:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(325, 249)
        Label2.Margin = New Padding(4, 0, 4, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(95, 25)
        Label2.TabIndex = 7
        Label2.Text = "Password:"
        ' 
        ' FrmLogin
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        AutoSize = True
        ClientSize = New Size(1000, 562)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(lnkSignUp)
        Controls.Add(btnLogin)
        Controls.Add(chkShow)
        Controls.Add(txtPass)
        Controls.Add(txtUser)
        Controls.Add(lblTitle)
        Font = New Font("Segoe UI", 11F)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Margin = New Padding(4, 4, 4, 4)
        MaximizeBox = False
        Name = "FrmLogin"
        StartPosition = FormStartPosition.CenterScreen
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
