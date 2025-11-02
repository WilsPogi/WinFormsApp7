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
        Label1.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(335, 11)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(217, 38)
        Label1.TabIndex = 0
        Label1.Text = "Create Account"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(271, 109)
        Label2.Margin = New Padding(4, 0, 4, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(101, 25)
        Label2.TabIndex = 1
        Label2.Text = "Username:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(278, 174)
        Label3.Margin = New Padding(4, 0, 4, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(95, 25)
        Label3.TabIndex = 2
        Label3.Text = "Password:"
        ' 
        ' txtUser
        ' 
        txtUser.Location = New Point(365, 100)
        txtUser.Margin = New Padding(4, 4, 4, 4)
        txtUser.Name = "txtUser"
        txtUser.Size = New Size(160, 32)
        txtUser.TabIndex = 3
        ' 
        ' txtPass
        ' 
        txtPass.Location = New Point(365, 165)
        txtPass.Margin = New Padding(4, 4, 4, 4)
        txtPass.Name = "txtPass"
        txtPass.Size = New Size(160, 32)
        txtPass.TabIndex = 4
        ' 
        ' txtPass2
        ' 
        txtPass2.Location = New Point(365, 231)
        txtPass2.Margin = New Padding(4, 4, 4, 4)
        txtPass2.Name = "txtPass2"
        txtPass2.Size = New Size(160, 32)
        txtPass2.TabIndex = 5
        ' 
        ' chkShow
        ' 
        chkShow.AutoSize = True
        chkShow.Location = New Point(365, 272)
        chkShow.Margin = New Padding(4, 4, 4, 4)
        chkShow.Name = "chkShow"
        chkShow.Size = New Size(164, 29)
        chkShow.TabIndex = 6
        chkShow.Text = "Show Password"
        chkShow.UseVisualStyleBackColor = True
        ' 
        ' btnCreate
        ' 
        btnCreate.BackColor = Color.WhiteSmoke
        btnCreate.Location = New Point(359, 316)
        btnCreate.Margin = New Padding(4, 4, 4, 4)
        btnCreate.Name = "btnCreate"
        btnCreate.Size = New Size(168, 44)
        btnCreate.TabIndex = 7
        btnCreate.Text = "Create Account"
        btnCreate.UseVisualStyleBackColor = False
        ' 
        ' btnCancel
        ' 
        btnCancel.Location = New Point(376, 368)
        btnCancel.Margin = New Padding(4, 4, 4, 4)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(120, 44)
        btnCancel.TabIndex = 8
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = True
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(189, 238)
        Label4.Margin = New Padding(4, 0, 4, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(168, 25)
        Label4.TabIndex = 9
        Label4.Text = "Confirm Password:"
        ' 
        ' FrmSignUp
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1000, 562)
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
        Font = New Font("Segoe UI", 11F)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Margin = New Padding(4, 4, 4, 4)
        MinimizeBox = False
        Name = "FrmSignUp"
        StartPosition = FormStartPosition.CenterScreen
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
