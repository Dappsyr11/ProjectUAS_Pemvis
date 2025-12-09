Imports System.Drawing.Printing
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports Microsoft.Data.SqlClient

Public Class Hasil
    Private Sub Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ComboBox1.Items.Clear()
        ComboBox1.Items.Add("Ya")
        ComboBox1.Items.Add("Tidak")
    End Sub


    Private connStr As String =
        "Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\USERS\DAFFA SYARIF\SOURCE\REPOS\PROJECTUAS\PROJECTUAS\DATABASE1.MDF"

    Public Property DtHasil As DataTable

    Private rowsPrinted As Integer = 0

    Private Sub Hasil_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            If DtHasil IsNot Nothing Then
                DataGridView1.DataSource = DtHasil
            End If

            DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            DataGridView1.RowHeadersVisible = False

        Catch ex As Exception
            MessageBox.Show("Gagal memuat data ke tabel: " & ex.Message)
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            PrintPreviewDialog1.Document = PrintDocument1
            PrintPreviewDialog1.ShowDialog()
        Catch ex As Exception
            MessageBox.Show("Gagal membuka preview cetak: " & ex.Message)
        End Try
    End Sub

    Private Sub PrintDocument1_PrintPage(sender As Object, e As PrintPageEventArgs) Handles PrintDocument1.PrintPage
        Dim fontHeader As New Font("Arial", 14, FontStyle.Bold)
        Dim fontBody As New Font("Arial", 10)

        Dim left As Integer = e.MarginBounds.Left
        Dim y As Integer = e.MarginBounds.Top
        Dim rowHeight As Integer = 20

        e.Graphics.DrawString("Laporan Hasil Rekomendasi Topik Skripsi",
                              fontHeader, Brushes.Black, left, y)
        y += 40

        If DataGridView1.Rows.Count = 0 Then
            e.Graphics.DrawString("Tidak ada data untuk dicetak.", fontBody, Brushes.Black, left, y)
            e.HasMorePages = False
            Exit Sub
        End If

        Dim x As Integer = left
        For Each col As DataGridViewColumn In DataGridView1.Columns
            e.Graphics.DrawString(col.HeaderText, fontBody, Brushes.Black, x, y)
            x += 200
        Next

        y += rowHeight

        For i As Integer = rowsPrinted To DataGridView1.Rows.Count - 1

            x = left

            If y + rowHeight > e.MarginBounds.Bottom Then
                e.HasMorePages = True
                rowsPrinted = i
                Return
            End If

            For Each col As DataGridViewColumn In DataGridView1.Columns
                Dim value = DataGridView1.Rows(i).Cells(col.Index).Value?.ToString()
                e.Graphics.DrawString(value, fontBody, Brushes.Black, x, y)
                x += 200
            Next

            y += rowHeight
        Next

        rowsPrinted = 0
        e.HasMorePages = False
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            Using conn As New SqlConnection(connStr)
                conn.Open()

                Dim query As String = "SELECT TOP 1 username, nim FROM regist ORDER BY id DESC"

                Using cmd As New SqlCommand(query, conn)
                    Using dr As SqlDataReader = cmd.ExecuteReader()
                        If dr.Read() Then
                            Dim uname As String = dr("username").ToString()
                            Dim nim As String = dr("nim").ToString()

                            Dim frm As New Form1()
                            frm.SetProfile(uname, nim)
                            frm.Show()

                            Me.Close()
                        Else
                            MessageBox.Show("Data user tidak ditemukan!", "Peringatan",
                                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        End If
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan: " & ex.Message)
        End Try
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        If e.RowIndex >= 0 Then

            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)

            Dim id As Integer = Convert.ToInt32(row.Cells("id").Value)
            Dim idPertanyaan As Integer = Convert.ToInt32(row.Cells("id_pertanyaan").Value)
            Dim jawabanBit As Boolean = Convert.ToBoolean(row.Cells("jawaban").Value)

            TextBox1.Text = idPertanyaan.ToString()

            TextBox2.Text = id.ToString()

            If jawabanBit = True Then
                ComboBox1.SelectedItem = "Ya"
            Else
                ComboBox1.SelectedItem = "Tidak"
            End If

        End If
    End Sub
End Class
