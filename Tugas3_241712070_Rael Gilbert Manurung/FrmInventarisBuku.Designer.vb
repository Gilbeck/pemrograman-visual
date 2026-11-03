<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmInventarisBuku
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        lblJudulForm = New Label()
        lblKodeBuku = New Label()
        lblJudul = New Label()
        lblPenulis = New Label()
        lblKategori = New Label()
        lblTahun = New Label()
        lblStok = New Label()
        btnTambah = New Button()
        btnBersihkan = New Button()
        dgvBuku = New DataGridView()
        lblCari = New Label()
        lblFilterKategori = New Label()
        lblUrut = New Label()
        txtKodeBuku = New TextBox()
        txtJudul = New TextBox()
        txtPenulis = New TextBox()
        txtTahun = New TextBox()
        txtStok = New TextBox()
        txtCari = New TextBox()
        cboKategori = New ComboBox()
        cboFilterKategori = New ComboBox()
        cboUrut = New ComboBox()
        chkStokHabis = New CheckBox()
        lblJumlah = New Label()
        lblTotalStok = New Label()
        errBuku = New ErrorProvider(components)
        bsBuku = New BindingSource(components)
        CType(dgvBuku, ComponentModel.ISupportInitialize).BeginInit()
        CType(errBuku, ComponentModel.ISupportInitialize).BeginInit()
        CType(bsBuku, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblJudulForm
        ' 
        lblJudulForm.AutoSize = True
        lblJudulForm.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudulForm.Location = New Point(12, 9)
        lblJudulForm.Name = "lblJudulForm"
        lblJudulForm.Size = New Size(332, 31)
        lblJudulForm.TabIndex = 0
        lblJudulForm.Text = "Inventaris Buku Perpustakaan"
        ' 
        ' lblKodeBuku
        ' 
        lblKodeBuku.AutoSize = True
        lblKodeBuku.Location = New Point(13, 61)
        lblKodeBuku.Name = "lblKodeBuku"
        lblKodeBuku.Size = New Size(80, 20)
        lblKodeBuku.TabIndex = 1
        lblKodeBuku.Text = "Kode Buku"
        ' 
        ' lblJudul
        ' 
        lblJudul.AutoSize = True
        lblJudul.Location = New Point(14, 124)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(79, 20)
        lblJudul.TabIndex = 2
        lblJudul.Text = "Judul Buku"
        ' 
        ' lblPenulis
        ' 
        lblPenulis.AutoSize = True
        lblPenulis.Location = New Point(12, 185)
        lblPenulis.Name = "lblPenulis"
        lblPenulis.Size = New Size(54, 20)
        lblPenulis.TabIndex = 3
        lblPenulis.Text = "Penulis"
        ' 
        ' lblKategori
        ' 
        lblKategori.AutoSize = True
        lblKategori.Location = New Point(13, 248)
        lblKategori.Name = "lblKategori"
        lblKategori.Size = New Size(66, 20)
        lblKategori.TabIndex = 4
        lblKategori.Text = "Kategori"
        ' 
        ' lblTahun
        ' 
        lblTahun.AutoSize = True
        lblTahun.Location = New Point(12, 312)
        lblTahun.Name = "lblTahun"
        lblTahun.Size = New Size(89, 20)
        lblTahun.TabIndex = 5
        lblTahun.Text = "Tahun Terbit"
        ' 
        ' lblStok
        ' 
        lblStok.AutoSize = True
        lblStok.Location = New Point(14, 377)
        lblStok.Name = "lblStok"
        lblStok.Size = New Size(38, 20)
        lblStok.TabIndex = 6
        lblStok.Text = "Stok"
        ' 
        ' btnTambah
        ' 
        btnTambah.Location = New Point(14, 445)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(151, 43)
        btnTambah.TabIndex = 7
        btnTambah.Text = "Tambah Buku"
        btnTambah.UseVisualStyleBackColor = True
        ' 
        ' btnBersihkan
        ' 
        btnBersihkan.Location = New Point(171, 445)
        btnBersihkan.Name = "btnBersihkan"
        btnBersihkan.Size = New Size(151, 43)
        btnBersihkan.TabIndex = 8
        btnBersihkan.Text = "Bersihkan"
        btnBersihkan.UseVisualStyleBackColor = True
        ' 
        ' dgvBuku
        ' 
        dgvBuku.AllowUserToAddRows = False
        dgvBuku.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvBuku.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvBuku.Location = New Point(354, 197)
        dgvBuku.MultiSelect = False
        dgvBuku.Name = "dgvBuku"
        dgvBuku.ReadOnly = True
        dgvBuku.RowHeadersWidth = 51
        dgvBuku.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvBuku.Size = New Size(641, 320)
        dgvBuku.TabIndex = 9
        ' 
        ' lblCari
        ' 
        lblCari.AutoSize = True
        lblCari.Location = New Point(354, 61)
        lblCari.Name = "lblCari"
        lblCari.Size = New Size(125, 20)
        lblCari.TabIndex = 10
        lblCari.Text = "Cari judul/penulis"
        ' 
        ' lblFilterKategori
        ' 
        lblFilterKategori.AutoSize = True
        lblFilterKategori.Location = New Point(354, 124)
        lblFilterKategori.Name = "lblFilterKategori"
        lblFilterKategori.Size = New Size(101, 20)
        lblFilterKategori.TabIndex = 11
        lblFilterKategori.Text = "Filter kategori"
        ' 
        ' lblUrut
        ' 
        lblUrut.AutoSize = True
        lblUrut.Location = New Point(763, 124)
        lblUrut.Name = "lblUrut"
        lblUrut.Size = New Size(96, 20)
        lblUrut.TabIndex = 13
        lblUrut.Text = "Urutkan buku"
        ' 
        ' txtKodeBuku
        ' 
        txtKodeBuku.Location = New Point(13, 84)
        txtKodeBuku.Name = "txtKodeBuku"
        txtKodeBuku.Size = New Size(309, 27)
        txtKodeBuku.TabIndex = 14
        ' 
        ' txtJudul
        ' 
        txtJudul.Location = New Point(14, 147)
        txtJudul.Name = "txtJudul"
        txtJudul.Size = New Size(308, 27)
        txtJudul.TabIndex = 15
        ' 
        ' txtPenulis
        ' 
        txtPenulis.Location = New Point(14, 208)
        txtPenulis.Name = "txtPenulis"
        txtPenulis.Size = New Size(308, 27)
        txtPenulis.TabIndex = 16
        ' 
        ' txtTahun
        ' 
        txtTahun.Location = New Point(14, 335)
        txtTahun.Name = "txtTahun"
        txtTahun.Size = New Size(308, 27)
        txtTahun.TabIndex = 17
        ' 
        ' txtStok
        ' 
        txtStok.Location = New Point(14, 400)
        txtStok.Name = "txtStok"
        txtStok.Size = New Size(308, 27)
        txtStok.TabIndex = 18
        ' 
        ' txtCari
        ' 
        txtCari.Location = New Point(354, 84)
        txtCari.Name = "txtCari"
        txtCari.Size = New Size(641, 27)
        txtCari.TabIndex = 19
        ' 
        ' cboKategori
        ' 
        cboKategori.DropDownStyle = ComboBoxStyle.DropDownList
        cboKategori.FormattingEnabled = True
        cboKategori.Items.AddRange(New Object() {"Fiksi", "Nonfiksi", "Referensi", "Majalah"})
        cboKategori.Location = New Point(14, 271)
        cboKategori.Name = "cboKategori"
        cboKategori.Size = New Size(308, 28)
        cboKategori.TabIndex = 20
        ' 
        ' cboFilterKategori
        ' 
        cboFilterKategori.DropDownStyle = ComboBoxStyle.DropDownList
        cboFilterKategori.FormattingEnabled = True
        cboFilterKategori.Items.AddRange(New Object() {"Semua", "Fiksi", "Nonfiksi", "Referensi", "Majalah"})
        cboFilterKategori.Location = New Point(354, 147)
        cboFilterKategori.Name = "cboFilterKategori"
        cboFilterKategori.Size = New Size(203, 28)
        cboFilterKategori.TabIndex = 21
        ' 
        ' cboUrut
        ' 
        cboUrut.DropDownStyle = ComboBoxStyle.DropDownList
        cboUrut.FormattingEnabled = True
        cboUrut.Items.AddRange(New Object() {"Urutan awal", "Judul A-Z", "Tahun Terbaru", "Stok Terbanyak"})
        cboUrut.Location = New Point(763, 147)
        cboUrut.Name = "cboUrut"
        cboUrut.Size = New Size(232, 28)
        cboUrut.TabIndex = 22
        ' 
        ' chkStokHabis
        ' 
        chkStokHabis.AutoSize = True
        chkStokHabis.Location = New Point(575, 149)
        chkStokHabis.Name = "chkStokHabis"
        chkStokHabis.Size = New Size(148, 24)
        chkStokHabis.TabIndex = 23
        chkStokHabis.Text = "Hanya Stok Habis"
        chkStokHabis.UseVisualStyleBackColor = True
        ' 
        ' lblJumlah
        ' 
        lblJumlah.AutoSize = True
        lblJumlah.Location = New Point(354, 532)
        lblJumlah.Name = "lblJumlah"
        lblJumlah.Size = New Size(189, 20)
        lblJumlah.TabIndex = 24
        lblJumlah.Text = "Menampilkan 0 dari 0 buku"
        ' 
        ' lblTotalStok
        ' 
        lblTotalStok.AutoSize = True
        lblTotalStok.Location = New Point(354, 562)
        lblTotalStok.Name = "lblTotalStok"
        lblTotalStok.Size = New Size(274, 20)
        lblTotalStok.TabIndex = 25
        lblTotalStok.Text = "Total stok dari buku yang sedang tampil"
        ' 
        ' errBuku
        ' 
        errBuku.ContainerControl = Me
        ' 
        ' FrmInventarisBuku
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1007, 603)
        Controls.Add(lblTotalStok)
        Controls.Add(lblJumlah)
        Controls.Add(chkStokHabis)
        Controls.Add(cboUrut)
        Controls.Add(cboFilterKategori)
        Controls.Add(cboKategori)
        Controls.Add(txtCari)
        Controls.Add(txtStok)
        Controls.Add(txtTahun)
        Controls.Add(txtPenulis)
        Controls.Add(txtJudul)
        Controls.Add(txtKodeBuku)
        Controls.Add(lblUrut)
        Controls.Add(lblFilterKategori)
        Controls.Add(lblCari)
        Controls.Add(dgvBuku)
        Controls.Add(btnBersihkan)
        Controls.Add(btnTambah)
        Controls.Add(lblStok)
        Controls.Add(lblTahun)
        Controls.Add(lblKategori)
        Controls.Add(lblPenulis)
        Controls.Add(lblJudul)
        Controls.Add(lblKodeBuku)
        Controls.Add(lblJudulForm)
        Name = "FrmInventarisBuku"
        Text = "Inventaris Buku Perpustakaan"
        CType(dgvBuku, ComponentModel.ISupportInitialize).EndInit()
        CType(errBuku, ComponentModel.ISupportInitialize).EndInit()
        CType(bsBuku, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblJudulForm As Label
    Friend WithEvents lblKodeBuku As Label
    Friend WithEvents lblJudul As Label
    Friend WithEvents lblPenulis As Label
    Friend WithEvents lblKategori As Label
    Friend WithEvents lblTahun As Label
    Friend WithEvents lblStok As Label
    Friend WithEvents btnTambah As Button
    Friend WithEvents btnBersihkan As Button
    Friend WithEvents dgvBuku As DataGridView
    Friend WithEvents lblCari As Label
    Friend WithEvents lblFilterKategori As Label
    Friend WithEvents lblUrut As Label
    Friend WithEvents txtKodeBuku As TextBox
    Friend WithEvents txtJudul As TextBox
    Friend WithEvents txtPenulis As TextBox
    Friend WithEvents txtTahun As TextBox
    Friend WithEvents txtStok As TextBox
    Friend WithEvents txtCari As TextBox
    Friend WithEvents cboKategori As ComboBox
    Friend WithEvents cboFilterKategori As ComboBox
    Friend WithEvents cboUrut As ComboBox
    Friend WithEvents chkStokHabis As CheckBox
    Friend WithEvents lblJumlah As Label
    Friend WithEvents lblTotalStok As Label
    Friend WithEvents errBuku As ErrorProvider
    Friend WithEvents bsBuku As BindingSource

End Class
