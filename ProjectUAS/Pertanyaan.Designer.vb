<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Pertanyaan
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
        components = New ComponentModel.Container()
        RadioButton1 = New RadioButton()
        BtnBack = New Button()
        Button2 = New Button()
        RadioButton2 = New RadioButton()
        Label1 = New Label()
        Label2 = New Label()
        ProgressBar1 = New ProgressBar()
        Panel1 = New Panel()
        Button3 = New Button()
        ErrorProvider1 = New ErrorProvider(components)
        Panel1.SuspendLayout()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' RadioButton1
        ' 
        RadioButton1.AutoSize = True
        RadioButton1.BackColor = Color.White
        RadioButton1.Location = New Point(44, 185)
        RadioButton1.Margin = New Padding(4)
        RadioButton1.Name = "RadioButton1"
        RadioButton1.Size = New Size(54, 29)
        RadioButton1.TabIndex = 0
        RadioButton1.TabStop = True
        RadioButton1.Text = "Ya"
        RadioButton1.UseVisualStyleBackColor = False
        ' 
        ' BtnBack
        ' 
        BtnBack.Location = New Point(20, 319)
        BtnBack.Margin = New Padding(4)
        BtnBack.Name = "BtnBack"
        BtnBack.Size = New Size(318, 52)
        BtnBack.TabIndex = 1
        BtnBack.Text = "Sebelumnya"
        BtnBack.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.BackColor = SystemColors.ActiveCaptionText
        Button2.ForeColor = SystemColors.ButtonHighlight
        Button2.Location = New Point(346, 319)
        Button2.Margin = New Padding(4)
        Button2.Name = "Button2"
        Button2.Size = New Size(326, 52)
        Button2.TabIndex = 2
        Button2.Text = "Berikutnya"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' RadioButton2
        ' 
        RadioButton2.AutoSize = True
        RadioButton2.BackColor = Color.White
        RadioButton2.Location = New Point(44, 222)
        RadioButton2.Margin = New Padding(4)
        RadioButton2.Name = "RadioButton2"
        RadioButton2.Size = New Size(73, 29)
        RadioButton2.TabIndex = 3
        RadioButton2.TabStop = True
        RadioButton2.Text = "Tdak"
        RadioButton2.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.White
        Label1.Font = New Font("Poppins", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(215, 22)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(244, 64)
        Label1.TabIndex = 4
        Label1.Text = "Pertanyaan"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(20, 111)
        Label2.Margin = New Padding(4, 0, 4, 0)
        Label2.MaximumSize = New Size(680, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(616, 50)
        Label2.TabIndex = 5
        Label2.Text = "1. Apakah kamu suka membuat aplikasi atau sistem berbasis web yang bisa langsung digunakan?"
        ' 
        ' ProgressBar1
        ' 
        ProgressBar1.Location = New Point(15, 511)
        ProgressBar1.Margin = New Padding(4)
        ProgressBar1.Name = "ProgressBar1"
        ProgressBar1.Size = New Size(690, 36)
        ProgressBar1.TabIndex = 6
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = SystemColors.ControlLightLight
        Panel1.Controls.Add(BtnBack)
        Panel1.Controls.Add(Label1)
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(RadioButton2)
        Panel1.Controls.Add(Button2)
        Panel1.Controls.Add(RadioButton1)
        Panel1.Location = New Point(15, 40)
        Panel1.Margin = New Padding(4)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(690, 391)
        Panel1.TabIndex = 7
        ' 
        ' Button3
        ' 
        Button3.BackColor = Color.Crimson
        Button3.ForeColor = SystemColors.ButtonHighlight
        Button3.Location = New Point(15, 439)
        Button3.Margin = New Padding(4)
        Button3.Name = "Button3"
        Button3.Size = New Size(690, 64)
        Button3.TabIndex = 8
        Button3.Text = "Keluar"
        Button3.UseVisualStyleBackColor = False
        ' 
        ' ErrorProvider1
        ' 
        ErrorProvider1.ContainerControl = Me
        ' 
        ' Pertanyaan
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.GradientInactiveCaption
        ClientSize = New Size(720, 562)
        Controls.Add(Button3)
        Controls.Add(ProgressBar1)
        Controls.Add(Panel1)
        Margin = New Padding(4)
        Name = "Pertanyaan"
        Text = "Form1"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents RadioButton1 As RadioButton
    Friend WithEvents BtnBack As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents RadioButton2 As RadioButton
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents ProgressBar1 As ProgressBar
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Button3 As Button
    Friend WithEvents ErrorProvider1 As ErrorProvider
End Class
