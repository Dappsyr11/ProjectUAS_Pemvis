Imports System.Text
Imports Microsoft.Data.SqlClient
Imports System.Security.Cryptography

Public Class RegistForm

    Private Sub RegistForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TxtPassword.PasswordChar = "*"c

        ComboBox1.Items.Clear()
        ComboBox1.Items.Add("Teknik Informatika")
        ComboBox1.Items.Add("Teknik Multimedia Jaringan")
        ComboBox1.Items.Add("Teknik Multimedia Digital")

        RadioButton1.Checked = False
        RadioButton2.Checked = False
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

        If TxtUsername.Text = "" Or TxtPassword.Text = "" Or TxtNim.Text = "" Or ComboBox1.SelectedIndex = -1 Then
            MessageBox.Show("Semua field harus diisi!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not IsNumeric(TxtNim.Text) Then
            MessageBox.Show("NIM hanya boleh berisi angka!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim gender As String = ""
        If RadioButton1.Checked Then
            gender = "Pria"
        ElseIf RadioButton2.Checked Then
            gender = "Wanita"
        Else
            MessageBox.Show("Pilih jenis kelamin!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim encryptedPassword As String = EncryptPassword(TxtPassword.Text)

        Try
            Using conn As SqlConnection = GetConnection()
                conn.Open()

                Dim checkQuery As String = "SELECT COUNT(*) FROM regist WHERE nim=@nim"
                Using checkCmd As New SqlCommand(checkQuery, conn)
                    checkCmd.Parameters.AddWithValue("@nim", TxtNim.Text)

                    Dim count As Integer = CInt(checkCmd.ExecuteScalar())
                    If count > 0 Then
                        MessageBox.Show("NIM sudah terdaftar!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Return
                    End If
                End Using

                Dim checkUsn As String = "SELECT COUNT(*) FROM regist WHERE username=@username"
                Using checkCmd As New SqlCommand(checkUsn, conn)
                    checkCmd.Parameters.AddWithValue("@username", TxtNim.Text)

                    Dim count As Integer = CInt(checkCmd.ExecuteScalar())
                    If count > 0 Then
                        MessageBox.Show("Username sudah terdaftar!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Return
                    End If
                End Using

                Dim insertQuery As String =
                    "INSERT INTO regist (username, password, nim, gender, prodi)
                     VALUES (@u, @p, @n, @g, @pr)"

                Using cmd As New SqlCommand(insertQuery, conn)
                    cmd.Parameters.AddWithValue("@u", TxtUsername.Text)
                    cmd.Parameters.AddWithValue("@p", encryptedPassword)
                    cmd.Parameters.AddWithValue("@n", TxtNim.Text)
                    cmd.Parameters.AddWithValue("@g", gender)
                    cmd.Parameters.AddWithValue("@pr", ComboBox1.SelectedItem.ToString())
                    cmd.ExecuteNonQuery()
                End Using

            End Using

            MessageBox.Show("Registrasi berhasil!", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.Close()

        Catch ex As SqlException
            If ex.Number = 2627 Or ex.Number = 2601 Then
                MessageBox.Show("NIM sudah digunakan!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                MessageBox.Show("Kesalahan database: " & ex.Message)
            End If

        Catch ex As Exception
            MessageBox.Show("Kesalahan: " & ex.Message)
        End Try

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        LoginForm.Show()
        Me.Hide()
    End Sub

End Class
