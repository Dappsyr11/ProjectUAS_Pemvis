Imports Microsoft.Data.SqlClient

Public Class Pertanyaan

    Private connStr As String =
        "Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\USERS\DAFFA SYARIF\SOURCE\REPOS\PROJECTUAS\PROJECTUAS\DATABASE1.MDF"

    Dim dtPertanyaan As New DataTable()
    Dim jawabUser As New Dictionary(Of String, Boolean)
    Dim index As Integer = 0

    Private Function GetConnection() As SqlConnection
        Return New SqlConnection(connStr)
    End Function

    Private Sub FormPertanyaan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using conn As SqlConnection = GetConnection()
            conn.Open()
            Dim da As New SqlDataAdapter("SELECT * FROM pertanyaan ORDER BY id_pertanyaan", conn)
            da.Fill(dtPertanyaan)
        End Using

        ProgressBar1.Minimum = 0
        ProgressBar1.Maximum = dtPertanyaan.Rows.Count
        ProgressBar1.Value = 0

        index = 0
        TampilkanPertanyaan()
    End Sub

    Sub TampilkanPertanyaan()
        If index < dtPertanyaan.Rows.Count Then
            Label2.Text = $"{index + 1}. {dtPertanyaan.Rows(index)("teks_pertanyaan")}"

            If index = dtPertanyaan.Rows.Count - 1 Then
                Button2.Text = "Selesai"
            Else
                Button2.Text = "Selanjutnya"
            End If

            If jawabUser.ContainsKey(dtPertanyaan.Rows(index)("kode").ToString()) Then
                RadioButton1.Checked = jawabUser(dtPertanyaan.Rows(index)("kode").ToString())
                RadioButton2.Checked = Not RadioButton1.Checked
            Else
                RadioButton1.Checked = False
                RadioButton2.Checked = False
            End If
        End If
    End Sub

    Private Sub BtnNext_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If Not RadioButton1.Checked AndAlso Not RadioButton2.Checked Then
            MessageBox.Show("Silakan pilih jawaban terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim kode As String = dtPertanyaan.Rows(index)("kode").ToString()
        jawabUser(kode) = RadioButton1.Checked

        ProgressBar1.Value = index + 1
        index += 1

        If index >= dtPertanyaan.Rows.Count Then
            Dim hasilAkhir As String = ProsesForwardChaining()
            Dim frmHasil As New Hasil
            frmHasil.LabelHasil.Text = hasilAkhir
            frmHasil.Show()
            Me.Close()
            Exit Sub
        End If

        TampilkanPertanyaan()
    End Sub

    Function ProsesForwardChaining() As String
        Dim hasil As String = "Topik Tidak Terdeteksi"

        Using conn As SqlConnection = GetConnection()
            conn.Open()

            Dim cmd As New SqlCommand("SELECT syarat, rekomendasi_topik FROM tbl_rule", conn)
            Dim rd As SqlDataReader = cmd.ExecuteReader()

            While rd.Read()
                Dim syarat() As String = rd("syarat").ToString().Split(","c).
                                         Select(Function(x) x.Trim()).ToArray()

                Dim cocok As Boolean = True

                For Each kode In syarat
                    If Not jawabUser.ContainsKey(kode) OrElse jawabUser(kode) = False Then
                        cocok = False
                        Exit For
                    End If
                Next

                If cocok Then
                    hasil = rd("rekomendasi_topik").ToString()
                    Exit While
                End If
            End While

            rd.Close()
        End Using

        Return hasil
    End Function

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim Dashboard As New Form1()
        Dashboard.Show()
        Me.Close()
    End Sub

    Private Sub BtnBack_Click(sender As Object, e As EventArgs) Handles BtnBack.Click
        If index = 0 Then
            Exit Sub
        End If

        index -= 1
        ProgressBar1.Value = index
        TampilkanPertanyaan()
    End Sub
End Class
