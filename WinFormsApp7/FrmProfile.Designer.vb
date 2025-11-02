<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmProfile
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
        lblTitle = New Label()
        lblFullName = New Label()
        txtFullName = New TextBox()
        pic = New PictureBox()
        btnBrowse = New Button()
        btnSave = New Button()
        btnClose = New Button()
        CType(pic, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 14F)
        lblTitle.Location = New Point(356, 9)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(123, 32)
        lblTitle.TabIndex = 0
        lblTitle.Text = "My Profile"
        ' 
        ' lblFullName
        ' 
        lblFullName.AutoSize = True
        lblFullName.Location = New Point(97, 98)
        lblFullName.Name = "lblFullName"
        lblFullName.Size = New Size(79, 20)
        lblFullName.TabIndex = 1
        lblFullName.Text = "Full Name:"
        ' 
        ' txtFullName
        ' 
        txtFullName.Location = New Point(97, 121)
        txtFullName.Name = "txtFullName"
        txtFullName.Size = New Size(154, 27)
        txtFullName.TabIndex = 2
        ' 
        ' pic
        ' 
        pic.Location = New Point(356, 61)
        pic.Name = "pic"
        pic.Size = New Size(376, 239)
        pic.SizeMode = PictureBoxSizeMode.StretchImage
        pic.TabIndex = 3
        pic.TabStop = False
        ' 
        ' btnBrowse
        ' 
        btnBrowse.Location = New Point(356, 328)
        btnBrowse.Name = "btnBrowse"
        btnBrowse.Size = New Size(127, 29)
        btnBrowse.TabIndex = 4
        btnBrowse.Text = "Choose Photo"
        btnBrowse.UseVisualStyleBackColor = True
        ' 
        ' btnSave
        ' 
        btnSave.Location = New Point(514, 328)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(94, 29)
        btnSave.TabIndex = 5
        btnSave.Text = "Save"
        btnSave.UseVisualStyleBackColor = True
        ' 
        ' btnClose
        ' 
        btnClose.Location = New Point(638, 328)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(94, 29)
        btnClose.TabIndex = 6
        btnClose.Text = "Close"
        btnClose.UseVisualStyleBackColor = True
        ' 
        ' FrmProfile
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnClose)
        Controls.Add(btnSave)
        Controls.Add(btnBrowse)
        Controls.Add(pic)
        Controls.Add(txtFullName)
        Controls.Add(lblFullName)
        Controls.Add(lblTitle)
        Name = "FrmProfile"
        Text = "FrmProfile"
        CType(pic, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblFullName As Label
    Friend WithEvents txtFullName As TextBox
    Friend WithEvents pic As PictureBox
    Friend WithEvents btnBrowse As Button
    Friend WithEvents btnSave As Button
    Friend WithEvents btnClose As Button
End Class
