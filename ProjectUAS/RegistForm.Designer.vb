<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class RegistForm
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
        TxtUsername = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        TxtPassword = New TextBox()
        Label4 = New Label()
        TxtNim = New TextBox()
        Label5 = New Label()
        Button1 = New Button()
        Label6 = New Label()
        Label7 = New Label()
        ComboBox1 = New ComboBox()
        Label8 = New Label()
        Button2 = New Button()
        RadioButton1 = New RadioButton()
        RadioButton2 = New RadioButton()
        Button3 = New Button()
        Label9 = New Label()
        SuspendLayout()
        ' 
        ' TxtUsername
        ' 
        TxtUsername.Location = New Point(12, 101)
        TxtUsername.Margin = New Padding(4)
        TxtUsername.Name = "TxtUsername"
        TxtUsername.Size = New Size(689, 31)
        TxtUsername.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Poppins", 16F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(262, 9)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(190, 56)
        Label1.TabIndex = 1
        Label1.Text = "Registrasi"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(12, 73)
        Label2.Margin = New Padding(4, 0, 4, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(131, 25)
        Label2.TabIndex = 2
        Label2.Text = "Nama Lengkap"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(12, 150)
        Label3.Margin = New Padding(4, 0, 4, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(87, 25)
        Label3.TabIndex = 3
        Label3.Text = "Password"
        ' 
        ' TxtPassword
        ' 
        TxtPassword.Location = New Point(12, 179)
        TxtPassword.Margin = New Padding(4)
        TxtPassword.Name = "TxtPassword"
        TxtPassword.Size = New Size(689, 31)
        TxtPassword.TabIndex = 4
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(12, 231)
        Label4.Margin = New Padding(4, 0, 4, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(46, 25)
        Label4.TabIndex = 5
        Label4.Text = "NIM"
        ' 
        ' TxtNim
        ' 
        TxtNim.Location = New Point(12, 260)
        TxtNim.Margin = New Padding(4)
        TxtNim.Name = "TxtNim"
        TxtNim.Size = New Size(689, 31)
        TxtNim.TabIndex = 6
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(12, 314)
        Label5.Margin = New Padding(4, 0, 4, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(0, 25)
        Label5.TabIndex = 7
        ' 
        ' Button1
        ' 
        Button1.BackColor = SystemColors.ActiveCaptionText
        Button1.Cursor = Cursors.Hand
        Button1.ForeColor = SystemColors.ButtonHighlight
        Button1.Location = New Point(11, 395)
        Button1.Margin = New Padding(4)
        Button1.Name = "Button1"
        Button1.Size = New Size(690, 64)
        Button1.TabIndex = 8
        Button1.Text = "Daftar"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(12, 314)
        Label6.Margin = New Padding(4, 0, 4, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(116, 25)
        Label6.TabIndex = 10
        Label6.Text = "Jenis Kelamin"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(371, 314)
        Label7.Margin = New Padding(4, 0, 4, 0)
        Label7.Name = "Label7"
        Label7.Size = New Size(54, 25)
        Label7.TabIndex = 13
        Label7.Text = "Prodi"
        ' 
        ' ComboBox1
        ' 
        ComboBox1.FormattingEnabled = True
        ComboBox1.Location = New Point(371, 343)
        ComboBox1.Margin = New Padding(4)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(330, 33)
        ComboBox1.TabIndex = 12
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(371, 314)
        Label8.Margin = New Padding(4, 0, 4, 0)
        Label8.Name = "Label8"
        Label8.Size = New Size(0, 25)
        Label8.TabIndex = 11
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(436, 614)
        Button2.Margin = New Padding(4)
        Button2.Name = "Button2"
        Button2.Size = New Size(118, 36)
        Button2.TabIndex = 14
        Button2.Text = "kembali"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' RadioButton1
        ' 
        RadioButton1.AutoSize = True
        RadioButton1.Location = New Point(12, 347)
        RadioButton1.Name = "RadioButton1"
        RadioButton1.Size = New Size(66, 29)
        RadioButton1.TabIndex = 15
        RadioButton1.TabStop = True
        RadioButton1.Text = "Pria"
        RadioButton1.UseVisualStyleBackColor = True
        ' 
        ' RadioButton2
        ' 
        RadioButton2.AutoSize = True
        RadioButton2.Location = New Point(164, 347)
        RadioButton2.Name = "RadioButton2"
        RadioButton2.Size = New Size(91, 29)
        RadioButton2.TabIndex = 16
        RadioButton2.TabStop = True
        RadioButton2.Text = "Wanita"
        RadioButton2.UseVisualStyleBackColor = True
        ' 
        ' Button3
        ' 
        Button3.Location = New Point(11, 486)
        Button3.Name = "Button3"
        Button3.Size = New Size(689, 64)
        Button3.TabIndex = 17
        Button3.Text = "Masuk"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(339, 458)
        Label9.Name = "Label9"
        Label9.Size = New Size(29, 25)
        Label9.TabIndex = 18
        Label9.Text = "or"
        ' 
        ' RegistForm
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(720, 562)
        Controls.Add(Label9)
        Controls.Add(Button3)
        Controls.Add(RadioButton2)
        Controls.Add(RadioButton1)
        Controls.Add(Button2)
        Controls.Add(Label7)
        Controls.Add(ComboBox1)
        Controls.Add(Label8)
        Controls.Add(Label6)
        Controls.Add(Button1)
        Controls.Add(Label5)
        Controls.Add(TxtNim)
        Controls.Add(Label4)
        Controls.Add(TxtPassword)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(TxtUsername)
        Margin = New Padding(4)
        Name = "RegistForm"
        Text = "RegistForm"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents TxtUsername As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents TxtPassword As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents TxtNim As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Button2 As Button
    Friend WithEvents RadioButton1 As RadioButton
    Friend WithEvents RadioButton2 As RadioButton
    Friend WithEvents Button3 As Button
    Friend WithEvents Label9 As Label
End Class
