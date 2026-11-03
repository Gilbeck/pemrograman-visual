Imports System.IO
Imports System.Text
Imports System.ComponentModel

Public Class FrmPeminjamanBuku
    Private daftarKodeBuku As New List(Of String)

    Private Function ValidasiInput() As Boolean

        Dim hasil As Boolean = True
        errPinjam.Clear()

        Dim kode As String = txtKodeBuku.Text.Trim()

        If Not KodeBukuValid(kode) Then
            errPinjam.SetError(txtKodeBuku,
                "Kode buku harus BK diikuti 4 digit, contoh BK0012.")
            hasil = False
        Else
            txtKodeBuku.Text = kode.ToUpperInvariant()
        End If

        If String.IsNullOrWhiteSpace(txtJudul.Text) Then
            errPinjam.SetError(txtJudul,
                "Judul buku wajib diisi.")
            hasil = False
        End If

        If cboKategori.SelectedIndex = -1 Then
            errPinjam.SetError(cboKategori,
                "Silakan pilih kategori buku.")
            hasil = False
        End If

        Dim nama As String = txtNamaPeminjam.Text.Trim()

        If nama.Length < 3 Then
            errPinjam.SetError(txtNamaPeminjam,
                "Nama peminjam minimal 3 karakter.")
            hasil = False
        End If

        Dim lamaPinjam As Integer

        If Not Integer.TryParse(
            txtLamaPinjam.Text.Trim(), lamaPinjam) Then

            errPinjam.SetError(txtLamaPinjam,
                "Lama pinjam harus berupa bilangan bulat.")

            hasil = False

        ElseIf lamaPinjam < 1 OrElse lamaPinjam > 14 Then

            errPinjam.SetError(txtLamaPinjam,
                "Lama pinjam harus 1 sampai 14 hari.")

            hasil = False

        End If

        Return hasil

    End Function


    Private Sub txtKodeBuku_Validating(
        sender As Object,
        e As CancelEventArgs
    ) Handles txtKodeBuku.Validating

        Dim kode As String = txtKodeBuku.Text.Trim()

        If kode <> "" AndAlso Not KodeBukuValid(kode) Then

            errPinjam.SetError(txtKodeBuku,
                "Format harus BK diikuti 4 digit.")

        Else

            errPinjam.SetError(txtKodeBuku, "")

            If kode <> "" Then
                txtKodeBuku.Text = kode.ToUpperInvariant()
            End If

        End If

    End Sub


    Private Sub btnPinjam_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnPinjam.Click

        If Not ValidasiInput() Then

            lblStatus.Text =
                "Periksa isian yang bertanda merah."

            Return

        End If

        Dim kode As String = txtKodeBuku.Text.Trim().ToUpperInvariant()

        If daftarKodeBuku.Contains(kode) Then

            errPinjam.SetError(txtKodeBuku,
                "Buku ini sedang dipinjam.")

            MessageBox.Show(
                "Buku ini sedang dipinjam.",
                "Peringatan",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning)

            Return

        End If

        Dim judul As String = txtJudul.Text.Trim()
        Dim kategori As String = cboKategori.Text
        Dim nama As String = txtNamaPeminjam.Text.Trim()

        Dim lamaPinjam As Integer
        Integer.TryParse(txtLamaPinjam.Text.Trim(), lamaPinjam)

        Dim tanggalKembali As String =
            Date.Today.AddDays(lamaPinjam).ToString("dd/MM/yyyy")

        Dim dataPeminjaman As String =
            kode & " | " &
            judul & " | " &
            kategori & " | " &
            nama & " | " &
            lamaPinjam.ToString() & " hari | kembali " &
            tanggalKembali


        daftarKodeBuku.Add(kode)
        lstPeminjaman.Items.Add(dataPeminjaman)


        lblStatus.Text =
            "Jumlah peminjaman: " & daftarKodeBuku.Count.ToString()

        MessageBox.Show(
            "Data peminjaman berhasil disimpan.",
            "Berhasil",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information)

        BersihkanForm()

    End Sub


    Private Sub BersihkanForm()

        txtKodeBuku.Clear()
        txtJudul.Clear()
        cboKategori.SelectedIndex = -1
        txtNamaPeminjam.Clear()
        txtLamaPinjam.Clear()

        errPinjam.Clear()

        txtKodeBuku.Focus()

    End Sub


    Private Sub btnBersihkan_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnBersihkan.Click

        BersihkanForm()

        lblStatus.Text =
            "Jumlah peminjaman: " & daftarKodeBuku.Count.ToString()

    End Sub


    Private Function FormatCSV(nilai As String) As String

        Dim hasil As String = nilai.Replace("""", """""")

        If hasil.Contains(";") OrElse
            hasil.Contains("""") OrElse
            hasil.Contains(vbCr) OrElse
            hasil.Contains(vbLf) Then

            Return """" & hasil & """"

        End If

        Return hasil

    End Function


    Private Sub btnEkspor_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnEkspor.Click

        If lstPeminjaman.Items.Count = 0 Then

            MessageBox.Show(
                "Belum ada data peminjaman untuk diekspor.",
                "Informasi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

            Return

        End If

        Dim lokasiDokumen As String =
            Environment.GetFolderPath(
                Environment.SpecialFolder.MyDocuments)

        Dim lokasiFile As String =
            Path.Combine(lokasiDokumen, "peminjaman.csv")

        Dim writer As StreamWriter = Nothing

        Try

            writer = New StreamWriter(
                lokasiFile, False, Encoding.UTF8)

            writer.WriteLine(
                "Kode Buku;Judul Buku;Kategori;Nama Peminjam;Lama Pinjam (hari);Tanggal Kembali")

            For Each item As String In lstPeminjaman.Items

                Dim bagian() As String =
                    item.Split("|"c)

                If bagian.Length = 6 Then

                    Dim kolom(5) As String

                    For i As Integer = 0 To 5
                        kolom(i) = FormatCSV(bagian(i).Trim())
                    Next

                    writer.WriteLine(
                        String.Join(";", kolom))

                End If

            Next

            MessageBox.Show(
                "Data berhasil diekspor ke:" &
                Environment.NewLine & lokasiFile,
                "Ekspor Berhasil",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

        Catch ex As UnauthorizedAccessException

            MessageBox.Show(
                "Akses ditolak. Periksa izin folder Documents." &
                Environment.NewLine & ex.Message,
                "Akses Ditolak",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        Catch ex As IOException

            MessageBox.Show(
                "File tidak dapat ditulis. Jika file sedang dibuka di Excel, tutup atau ekspor lagi." &
                Environment.NewLine & ex.Message,
                "Kesalahan File",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        Finally

            If writer IsNot Nothing Then
                writer.Dispose()
            End If

        End Try

    End Sub
End Class
