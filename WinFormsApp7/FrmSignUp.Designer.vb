<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSignUp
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
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        txtUser = New TextBox()
        txtPass = New TextBox()
        txtPass2 = New TextBox()
        chkShow = New CheckBox()
        btnCreate = New Button()
        btnCancel = New Button()
        Label4 = New Label()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 14F)
        Label1.Location = New Point(268, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(177, 32)
        Label1.TabIndex = 0
        Label1.Text = "Create Account"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(217, 87)
        Label2.Name = "Label2"
        Label2.Size = New Size(78, 20)
        Label2.TabIndex = 1
        Label2.Text = "Username:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(222, 139)
        Label3.Name = "Label3"
        Label3.Size = New Size(73, 20)
        Label3.TabIndex = 2
        Label3.Text = "Password:"
        ' 
        ' txtUser
        ' 
        txtUser.Location = New Point(292, 80)
        txtUser.Name = "txtUser"
        txtUser.Size = New Size(129, 27)
        txtUser.TabIndex = 3
        ' 
        ' txtPass
        ' 
        txtPass.Location = New Point(292, 132)
        txtPass.Name = "txtPass"
        txtPass.Size = New Size(129, 27)
        txtPass.TabIndex = 4
        ' 
        ' txtPass2
        ' 
        txtPass2.Location = New Point(292, 185)
        txtPass2.Name = "txtPass2"
        txtPass2.Size = New Size(129, 27)
        txtPass2.TabIndex = 5
        ' 
        ' chkShow
        ' 
        chkShow.AutoSize = True
        chkShow.Location = New Point(292, 218)
        chkShow.Name = "chkShow"
        chkShow.Size = New Size(132, 24)
        chkShow.TabIndex = 6
        chkShow.Text = "Show Password"
        chkShow.UseVisualStyleBackColor = True
        ' 
        ' btnCreate
        ' 
        btnCreate.Location = New Point(287, 253)
        btnCreate.Name = "btnCreate"
        btnCreate.Size = New Size(134, 35)
        btnCreate.TabIndex = 7
        btnCreate.Text = "Create Account"
        btnCreate.UseVisualStyleBackColor = True
        ' 
        ' btnCancel
        ' 
        btnCancel.Location = New Point(301, 294)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(96, 35)
        btnCancel.TabIndex = 8
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = True
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(165, 192)
        Label4.Name = "Label4"
        Label4.Size = New Size(130, 20)
        Label4.TabIndex = 9
        Label4.Text = "Confirm Password:"
        ' 
        ' FrmSignUp
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Label4)
        Controls.Add(btnCancel)
        Controls.Add(btnCreate)
        Controls.Add(chkShow)
        Controls.Add(txtPass2)
        Controls.Add(txtPass)
        Controls.Add(txtUser)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "FrmSignUp"
        Text = "FrmSignUp"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtUser As TextBox
    Friend WithEvents txtPass As TextBox
    Friend WithEvents txtPass2 As TextBox
    Friend WithEvents chkShow As CheckBox
    Friend WithEvents btnCreate As Button
    Friend WithEvents btnCancel As Button
    Friend WithEvents Label4 As Label
End Class
