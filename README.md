# Pemrograman Visual

Repositori ini berisi catatan dan project latihan mata kuliah **Pemrograman Visual**.
Setiap pertemuan memiliki folder project sendiri (solution `.slnx` untuk Visual Studio).

**Nama:** Rael Gilbert Manurung
**NIM:** 241712070

## Daftar Pertemuan

| Pertemuan | Topik | Folder |
|-----------|-------|--------|
| 2 | Komponen Visual | [Pertemuan2-Komponen-Visual](./Pertemuan2-Komponen-Visual) |
| 3 | Operator & Struktur Kendali | [Pertemuan3-Operator-Struktur-Kendali](./Pertemuan3-Operator-Struktur-Kendali) |
| 4 | Struktur Perulangan | [Pertemuan4-Struktur-Perulangan](./Pertemuan4-Struktur-Perulangan) |
| 5 | Modul, Fungsi & Array | [Pertemuan5-Modul-Fungsi-Array](./Pertemuan5-Modul-Fungsi-Array) |
| 6 | Database | [Pertemuan6-Database](./Pertemuan6-Database) |
| 7 | Form Pendaftaran | [Pertemuan7-FormPendaftaran](./Pertemuan7-FormPendaftaran) |
| 8 | Data Mahasiswa | [Pertemuan8-DataMahasiswa](./Pertemuan8-DataMahasiswa) |
| 11 | Demo Windows API | [Pertemuan11-DemoWindowsApi](./Pertemuan11-DemoWindowsApi) |
| 12 | Menu | [Pertemuan12-Menu](./Pertemuan12-Menu) |

---

## Pertemuan 2 — Komponen Visual

Pengenalan komponen (control) yang tersedia di Toolbox dan cara mengaturnya.

- Konsep dasar pemrograman visual: **Property**, **Method**, dan **Event**.
- Komponen dasar: `Form`, `Label`, `TextBox`, `Button`, `CheckBox`, `RadioButton`, `ComboBox`, `ListBox`, `GroupBox`, `Panel`.
- Mengatur properti lewat jendela Properties dan lewat kode (misalnya `Name`, `Text`, `Enabled`, `Visible`).
- Event handler dasar, misalnya `Click` pada tombol.

📂 Folder: `Pertemuan2-Komponen-Visual`

---

## Pertemuan 3 — Operator & Struktur Kendali

Dasar logika program: operator dan percabangan.

- Operator aritmatika, perbandingan, dan logika (`AND`, `OR`, `NOT`).
- Struktur percabangan: `if`, `if ... else`, `else if`, dan `switch`/`Select Case`.
- Validasi input sederhana dari `TextBox`.
- Konversi tipe data input (string ke angka).

📂 Folder: `Pertemuan3-Operator-Struktur-Kendali`

---

## Pertemuan 4 — Struktur Perulangan

Mengulang proses dengan kode yang ringkas.

- Perulangan `for`, `while`, dan `do ... while`.
- Perulangan bersarang (nested loop).
- Pengendali alur: `break` dan `continue`.
- Menampilkan hasil perulangan ke komponen seperti `ListBox` atau `TextBox` multiline.

📂 Folder: `Pertemuan4-Struktur-Perulangan`

---

## Pertemuan 5 — Modul, Fungsi & Array

Mengelompokkan kode agar rapi dan bisa dipakai ulang.

- **Prosedur/method** (tanpa nilai kembali) dan **fungsi** (dengan nilai kembali).
- Parameter dan argumen.
- **Array**: deklarasi, pengisian, dan pengaksesan elemen lewat indeks.
- Menggabungkan array dengan perulangan untuk memproses banyak data.

📂 Folder: `Pertemuan5-Modul-Fungsi-Array`

---

## Pertemuan 6 — Database

Menghubungkan aplikasi dengan database.

- Konsep database dan tabel (baris, kolom, primary key).
- Koneksi aplikasi ke database (connection string).
- Operasi dasar **CRUD**: Create, Read, Update, Delete.
- Menampilkan data ke `DataGridView`.

📂 Folder: `Pertemuan6-Database`

---

## Pertemuan 7 — Form Pendaftaran

Latihan membuat form input data yang lengkap.

- Merancang tata letak form dengan berbagai komponen input.
- Validasi data sebelum disimpan (field kosong, format input).
- Menampilkan hasil pendaftaran/konfirmasi.

📂 Folder: `Pertemuan7-FormPendaftaran`

---

## Pertemuan 8 — Data Mahasiswa

Penerapan CRUD pada studi kasus data mahasiswa.

- Form untuk input, ubah, hapus, dan cari data mahasiswa.
- Menampilkan data dalam tabel (`DataGridView`).
- Memilih baris data untuk diedit.

📂 Folder: `Pertemuan8-DataMahasiswa`

---

## Pertemuan 11 — Demo Windows API

Memanfaatkan fungsi bawaan Windows dari aplikasi.

- Konsep **Windows API** (library sistem seperti `user32.dll` dan `kernel32.dll`).
- Memanggil fungsi eksternal dengan `DllImport` (P/Invoke).
- Contoh pemakaian: berinteraksi dengan jendela, pesan, atau fungsi sistem.

📂 Folder: `Pertemuan11-DemoWindowsApi`

---

## Pertemuan 12 — Menu

Membuat navigasi aplikasi.

- `MenuStrip` dan item menu (`ToolStripMenuItem`).
- `ContextMenuStrip` (menu klik kanan).
- `ToolStrip` dan `StatusStrip`.
- Menghubungkan menu ke form lain (membuka form dari menu).

📂 Folder: `Pertemuan12-Menu`

---

## Cara Menjalankan

1. Clone repositori:
   ```bash
   git clone https://github.com/Gilbeck/pemrograman-visual.git
   ```
2. Buka file `.slnx` dari pertemuan yang diinginkan menggunakan **Visual Studio** (versi terbaru yang mendukung format `.slnx`).
3. Tekan **F5** untuk menjalankan project.

> Untuk pertemuan yang memakai database (6, 7, 8), sesuaikan connection string dengan database di komputer Anda.
