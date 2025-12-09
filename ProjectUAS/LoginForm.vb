Imports System.Text
Imports Microsoft.Data.SqlClient
Imports System.Security.Cryptography

Public Class LoginForm

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TxtPassword.PasswordChar = "*"c
    End Sub

    Private Function EncryptPassword(password As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = Encoding.UTF8.GetBytes(password)
            Dim hash As Byte() = sha256.ComputeHash(bytes)
            Dim sb As New StringBuilder()
            For Each b In hash
                sb.Append(b.ToString("x2"))
            Next
            Return sb.ToString()
        End Using
    End Function

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        If TxtEmail.Text = "" Or TxtPassword.Text = "" Then
            MessageBox.Show("Isi username dan password!", "Peringatan")
            Return
        End If

        Try
            Using conn As SqlConnection = GetConnection()
                conn.Open()

                Dim hashedPass As String = EncryptPassword(TxtPassword.Text)

                Dim query As String =
                    "SELECT * FROM Regist WHERE Username=@u AND Password=@p"

                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@u", TxtEmail.Text)
                    cmd.Parameters.AddWithValue("@p", hashedPass)

                    Using dr As SqlDataReader = cmd.ExecuteReader()
                        If dr.Read() Then

                            Dim uname As String = dr("username").ToString()
                            Dim nim As String = dr("nim").ToString()

                            Dim frm As New Form1()
                            frm.SetProfile(uname, nim)
                            frm.Show()

                            Dim profile As New Profile()
                            profile.SetProfile(uname, nim)

                            Me.Hide()

                        Else
                            MessageBox.Show("Username atau password salah!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        End If
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Kesalahan login: " & ex.Message)
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim regist As New RegistForm
        regist.ShowDialog()
    End Sub
End Class
