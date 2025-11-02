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
        SuspendLayout()
        ' 
        ' lblWelcome
        ' 
        lblWelcome.AutoSize = True
        lblWelcome.Font = New Font("Segoe UI", 14F)
        lblWelcome.Location = New Point(207, 51)
        lblWelcome.Name = "lblWelcome"
        lblWelcome.Size = New Size(83, 32)
        lblWelcome.TabIndex = 0
        lblWelcome.Text = "Label1"
        ' 
        ' lblInfo
        ' 
        lblInfo.AutoSize = True
        lblInfo.Font = New Font("Segoe UI", 14F)
        lblInfo.Location = New Point(134, 94)
        lblInfo.Name = "lblInfo"
        lblInfo.Size = New Size(83, 32)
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
        lblInfo1.Font = New Font("Segoe UI", 14F)
        lblInfo1.Location = New Point(264, 138)
        lblInfo1.Name = "lblInfo1"
        lblInfo1.Size = New Size(83, 32)
        lblInfo1.TabIndex = 3
        lblInfo1.Text = "Label1"
        ' 
        ' lblInfo2
        ' 
        lblInfo2.AutoSize = True
        lblInfo2.Font = New Font("Segoe UI", 14F)
        lblInfo2.Location = New Point(264, 179)
        lblInfo2.Name = "lblInfo2"
        lblInfo2.Size = New Size(83, 32)
        lblInfo2.TabIndex = 4
        lblInfo2.Text = "Label2"
        ' 
        ' lblSystemTitle
        ' 
        lblSystemTitle.AutoSize = True
        lblSystemTitle.Font = New Font("Segoe UI", 14F)
        lblSystemTitle.Location = New Point(207, 9)
        lblSystemTitle.Name = "lblSystemTitle"
        lblSystemTitle.Size = New Size(83, 32)
        lblSystemTitle.TabIndex = 5
        lblSystemTitle.Text = "Label1"
        ' 
        ' FrmMain
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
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
End Class
