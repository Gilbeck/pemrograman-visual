Imports System.Data
Imports System.Globalization

Public Class FrmInventarisBuku
    Private bukuTable As New DataTable()

    Private Sub BuatStrukturData()

        bukuTable.Columns.Add("KodeBuku", GetType(String))
        bukuTable.Columns.Add("Judul", GetType(String))
        bukuTable.Columns.Add("Penulis", GetType(String))
        bukuTable.Columns.Add("Kategori", GetType(String))
        bukuTable.Columns.Add("Tahun", GetType(Integer))
        bukuTable.Columns.Add("Stok", GetType(Integer))

    End Sub

    Private Sub IsiDataAwal()

        bukuTable.Rows.Add("BK0001", "Laskar Pelangi",
                           "Andrea Hirata", "Fiksi", 2005, 10)

        bukuTable.Rows.Add("BK0002", "Bumi Manusia",
                           "Pramoedya Ananta Toer", "Fiksi", 1980, 5)

        bukuTable.Rows.Add("BK0003", "Negeri 5 Menara",
                           "Ahmad Fuadi", "Fiksi", 2009, 8)

        bukuTable.Rows.Add("BK0004", "Kamus Bahasa Indonesia",
                           "Tim Bahasa", "Referensi", 2020, 3)

        bukuTable.Rows.Add("BK0005", "Manajemen Sistem Informasi",
                           "Tata Sutabri", "Nonfiksi", 2018, 4)

        bukuTable.Rows.Add("BK0006", "Matematika Dasar",
                           "Andi Prasetyo", "Referensi", 2021, 6)

        bukuTable.Rows.Add("BK0007", "Majalah Sains",
                           "Tim Redaksi", "Majalah", 2023, 8)

        bukuTable.Rows.Add("BK0008", "Algoritma dan Pemrograman",
                           "Rosa dan Shalahuddin", "Nonfiksi", 2022, 2)

        bukuTable.Rows.Add("BK0009", "Atlas Indonesia",
                           "Tim Kartografi", "Referensi", 2021, 7)

        bukuTable.Rows.Add("BK0010", "Sejarah Nusantara",
                           "Dudung Abdurahman", "Nonfiksi", 2020, 5)

    End Sub

    Private Sub HubungkanData()

        bsBuku.DataSource = bukuTable
        dgvBuku.DataSource = bsBuku

        With dgvBuku

            .AutoGenerateColumns = True
            .ReadOnly = True
            .AllowUserToAddRows = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .MultiSelect = False
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            .RowHeadersVisible = False

        End With

        dgvBuku.Columns("KodeBuku").HeaderText = "Kode Buku"
        dgvBuku.Columns("Judul").HeaderText = "Judul"
        dgvBuku.Columns("Penulis").HeaderText = "Penulis"
        dgvBuku.Columns("Kategori").HeaderText = "Kategori"
        dgvBuku.Columns("Tahun").HeaderText = "Tahun"
        dgvBuku.Columns("Stok").HeaderText = "Stok"

        With dgvBuku

            .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

            .Columns("Tahun").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

            .Columns("Stok").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

            .Columns("KodeBuku").FillWeight = 85
            .Columns("Judul").FillWeight = 140
            .Columns("Penulis").FillWeight = 125
            .Columns("Kategori").FillWeight = 90
            .Columns("Tahun").FillWeight = 65
            .Columns("Stok").FillWeight = 55

        End With

    End Sub

    Private Sub AturKategori()

        cboKategori.Items.Clear()

        cboKategori.Items.Add("Fiksi")
        cboKategori.Items.Add("Nonfiksi")
        cboKategori.Items.Add("Referensi")
        cboKategori.Items.Add("Majalah")

        cboKategori.DropDownStyle = ComboBoxStyle.DropDownList
        cboKategori.SelectedIndex = -1

        cboFilterKategori.Items.Clear()

        cboFilterKategori.Items.Add("Semua")
        cboFilterKategori.Items.Add("Fiksi")
        cboFilterKategori.Items.Add("Nonfiksi")
        cboFilterKategori.Items.Add("Referensi")
        cboFilterKategori.Items.Add("Majalah")

        cboFilterKategori.DropDownStyle = ComboBoxStyle.DropDownList
        cboFilterKategori.SelectedIndex = 0

    End Sub

    Private Sub FrmInventarisBuku_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        BuatStrukturData()
        IsiDataAwal()
        HubungkanData()
        AturKategori()
        TerapkanFilter()

    End Sub

    Private Function ValidasiInput(ByRef tahun As Integer,
                               ByRef stok As Integer) As Boolean

        Dim valid As Boolean = True


        errBuku.Clear()

        Dim kode As String = txtKodeBuku.Text.Trim()
        Dim judul As String = txtJudul.Text.Trim()
        Dim penulis As String = txtPenulis.Text.Trim()


        If String.IsNullOrWhiteSpace(kode) Then

            errBuku.SetError(txtKodeBuku, "Kode buku wajib diisi.")
            valid = False

        ElseIf kode.Length <> 6 OrElse
               Not kode.StartsWith("BK", StringComparison.OrdinalIgnoreCase) Then

            errBuku.SetError(txtKodeBuku, "Format kode harus BK diikuti 4 angka.")
            valid = False

        Else

            For i As Integer = 2 To 5

                If Not Char.IsDigit(kode(i)) Then

                    errBuku.SetError(txtKodeBuku, "Empat karakter terakhir harus angka.")
                    valid = False
                    Exit For

                End If

            Next

        End If


        If valid OrElse kode.Length = 6 Then

            Dim kodeAda As Boolean =
                bukuTable.AsEnumerable().Any(
                    Function(baris)
                        Return String.Equals(
                            baris.Field(Of String)("KodeBuku"),
                            kode,
                            StringComparison.OrdinalIgnoreCase)
                    End Function)

            If kodeAda Then

                errBuku.SetError(txtKodeBuku, "Kode buku sudah digunakan.")
                valid = False

            End If

        End If


        If String.IsNullOrWhiteSpace(judul) Then

            errBuku.SetError(txtJudul, "Judul buku wajib diisi.")
            valid = False

        End If


        If String.IsNullOrWhiteSpace(penulis) Then

            errBuku.SetError(txtPenulis, "Penulis wajib diisi.")
            valid = False

        End If


        If cboKategori.SelectedIndex = -1 Then

            errBuku.SetError(cboKategori, "Silakan pilih kategori.")
            valid = False

        End If


        If Not Integer.TryParse(txtTahun.Text.Trim(), tahun) Then

            errBuku.SetError(txtTahun, "Tahun harus berupa angka.")
            valid = False

        ElseIf tahun < 1900 OrElse tahun > DateTime.Now.Year Then

            errBuku.SetError(txtTahun, "Tahun harus antara 1900 dan tahun sekarang.")
            valid = False

        End If


        If Not Integer.TryParse(txtStok.Text.Trim(), stok) Then

            errBuku.SetError(txtStok, "Stok harus berupa angka.")
            valid = False

        ElseIf stok < 0 Then

            errBuku.SetError(txtStok, "Stok tidak boleh kurang dari 0.")
            valid = False

        End If

        Return valid

    End Function

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click

        Dim tahun As Integer = 0
        Dim stok As Integer = 0


        If Not ValidasiInput(tahun, stok) Then

            MessageBox.Show(
                "Periksa kembali data buku yang dimasukkan.",
                "Validasi Data",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning)

            Return

        End If

        Dim kode As String = txtKodeBuku.Text.Trim().ToUpperInvariant()
        Dim judul As String = txtJudul.Text.Trim()
        Dim penulis As String = txtPenulis.Text.Trim()
        Dim kategori As String = cboKategori.SelectedItem.ToString()

        bukuTable.Rows.Add(
            kode,
            judul,
            penulis,
            kategori,
            tahun,
            stok)

        TerapkanFilter()

        MessageBox.Show(
            "Buku berhasil ditambahkan.",
            "Berhasil",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information)

        BersihkanInput()

    End Sub

    Private Sub BersihkanInput()

        txtKodeBuku.Clear()
        txtJudul.Clear()
        txtPenulis.Clear()
        txtTahun.Clear()
        txtStok.Clear()

        cboKategori.SelectedIndex = -1

        errBuku.Clear()

        txtKodeBuku.Focus()

    End Sub

    Private Sub btnBersihkan_Click(sender As Object, e As EventArgs) Handles btnBersihkan.Click

        BersihkanInput()

    End Sub

    Private Function EscapeLikeValue(nilai As String) As String

        Dim hasil As String = nilai

        hasil = hasil.Replace("[", "[[]")
        hasil = hasil.Replace("%", "[%]")
        hasil = hasil.Replace("*", "[*]")
        hasil = hasil.Replace("'", "''")

        Return hasil

    End Function

    Private Sub TerapkanFilter()
        If bukuTable.Columns.Count = 0 Then Return

        Dim kondisi As New List(Of String)

        Dim kataKunci As String = txtCari.Text.Trim()

        If Not String.IsNullOrWhiteSpace(kataKunci) Then

            Dim kataAman As String = EscapeLikeValue(kataKunci)

            Dim pencarian As String = "(Judul LIKE '%" & kataAman & "%' OR " & "Penulis LIKE '%" & kataAman & "%')"

            kondisi.Add(pencarian)

        End If

        If cboFilterKategori.SelectedIndex > 0 Then

            Dim kategori As String = cboFilterKategori.SelectedItem.ToString().Replace("'", "''")

            kondisi.Add("Kategori = '" & kategori & "'")

        End If

        Dim filterGabungan As String = String.Join(" AND ", kondisi)

        bsBuku.Filter = filterGabungan
        PerbaruiRingkasan()

    End Sub

    Private Sub PerbaruiRingkasan()

        Dim jumlah As Integer = bsBuku.Count
        Dim totalStok As Integer = 0

        For Each item As Object In bsBuku

            Dim baris As DataRowView = DirectCast(item, DataRowView)

            totalStok += CInt(baris("Stok"))

        Next

        lblJumlah.Text = "Menampilkan " & jumlah.ToString() & " dari " & bukuTable.Rows.Count.ToString() & " buku"

        lblTotalStok.Text = "Total stok yang tampil: " & totalStok.ToString()

    End Sub

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged

        TerapkanFilter()

    End Sub

    Private Sub cboFilterKategori_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFilterKategori.SelectedIndexChanged

        TerapkanFilter()

    End Sub
End Class
