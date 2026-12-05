<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmDemoApi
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
        lblJudul = New Label()
        Label2 = New Label()
        nudMenit = New NumericUpDown()
        nudDetik = New NumericUpDown()
        chkTeratas = New CheckBox()
        chkBunyi = New CheckBox()
        lblShortcut = New Label()
        lblStatus = New Label()
        pnlTimer = New Panel()
        lblKeterangan = New Label()
        lblTahap = New Label()
        lblSiap = New Label()
        btnMulai = New Button()
        btnUlangi = New Button()
        btnRingkas = New Button()
        lblMenit = New Label()
        lblDetik = New Label()
        lblDurasi = New Label()
        pnlPengaturan = New Panel()
        CType(nudMenit, ComponentModel.ISupportInitialize).BeginInit()
        CType(nudDetik, ComponentModel.ISupportInitialize).BeginInit()
        pnlTimer.SuspendLayout()
        pnlPengaturan.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblJudul
        ' 
        lblJudul.AutoSize = True
        lblJudul.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudul.Location = New Point(12, 9)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(207, 31)
        lblJudul.TabIndex = 0
        lblJudul.Text = "Asisten Presentasi"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(12, 49)
        Label2.Name = "Label2"
        Label2.Size = New Size(300, 20)
        Label2.TabIndex = 1
        Label2.Text = "Jaga durasi tanpa meninggalkan slide Anda."
        ' 
        ' nudMenit
        ' 
        nudMenit.Location = New Point(213, 45)
        nudMenit.Name = "nudMenit"
        nudMenit.Size = New Size(82, 27)
        nudMenit.TabIndex = 2
        ' 
        ' nudDetik
        ' 
        nudDetik.Location = New Point(62, 45)
        nudDetik.Name = "nudDetik"
        nudDetik.Size = New Size(82, 27)
        nudDetik.TabIndex = 3
        ' 
        ' chkTeratas
        ' 
        chkTeratas.AutoSize = True
        chkTeratas.Location = New Point(21, 393)
        chkTeratas.Name = "chkTeratas"
        chkTeratas.Size = New Size(198, 24)
        chkTeratas.TabIndex = 4
        chkTeratas.Text = "Tetap di atas aplikasi lain"
        chkTeratas.UseVisualStyleBackColor = True
        ' 
        ' chkBunyi
        ' 
        chkBunyi.AutoSize = True
        chkBunyi.Location = New Point(315, 46)
        chkBunyi.Name = "chkBunyi"
        chkBunyi.Size = New Size(146, 24)
        chkBunyi.TabIndex = 5
        chkBunyi.Text = "Bunyi saat selesai"
        chkBunyi.UseVisualStyleBackColor = True
        ' 
        ' lblShortcut
        ' 
        lblShortcut.AutoSize = True
        lblShortcut.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblShortcut.Location = New Point(9, 93)
        lblShortcut.Name = "lblShortcut"
        lblShortcut.Size = New Size(273, 20)
        lblShortcut.TabIndex = 6
        lblShortcut.Text = "Shortcut disiapkan saat aplikasi dimulai."
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Location = New Point(21, 586)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(78, 20)
        lblStatus.TabIndex = 8
        lblStatus.Text = "Timer siap"
        ' 
        ' pnlTimer
        ' 
        pnlTimer.BackColor = SystemColors.ActiveCaptionText
        pnlTimer.Controls.Add(lblKeterangan)
        pnlTimer.Controls.Add(lblTahap)
        pnlTimer.Controls.Add(lblSiap)
        pnlTimer.Location = New Point(12, 87)
        pnlTimer.Name = "pnlTimer"
        pnlTimer.Size = New Size(502, 217)
        pnlTimer.TabIndex = 9
        ' 
        ' lblKeterangan
        ' 
        lblKeterangan.AutoSize = True
        lblKeterangan.ForeColor = SystemColors.ButtonHighlight
        lblKeterangan.Location = New Point(114, 167)
        lblKeterangan.Name = "lblKeterangan"
        lblKeterangan.Size = New Size(269, 20)
        lblKeterangan.TabIndex = 2
        lblKeterangan.Text = "Atur durasi, lalu mulai ketika Anda siap."
        ' 
        ' lblTahap
        ' 
        lblTahap.AutoSize = True
        lblTahap.ForeColor = SystemColors.ButtonHighlight
        lblTahap.Location = New Point(188, 30)
        lblTahap.Name = "lblTahap"
        lblTahap.Size = New Size(109, 20)
        lblTahap.TabIndex = 0
        lblTahap.Text = "Siap presentasi"
        ' 
        ' lblSiap
        ' 
        lblSiap.AutoSize = True
        lblSiap.Font = New Font("Segoe UI", 48.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblSiap.ForeColor = SystemColors.ButtonHighlight
        lblSiap.Location = New Point(128, 50)
        lblSiap.Name = "lblSiap"
        lblSiap.Size = New Size(234, 106)
        lblSiap.TabIndex = 1
        lblSiap.Text = "05:00"
        ' 
        ' btnMulai
        ' 
        btnMulai.BackColor = SystemColors.Highlight
        btnMulai.ForeColor = SystemColors.ButtonHighlight
        btnMulai.Location = New Point(12, 320)
        btnMulai.Name = "btnMulai"
        btnMulai.Size = New Size(318, 57)
        btnMulai.TabIndex = 10
        btnMulai.Text = "Mulai presentasi"
        btnMulai.UseVisualStyleBackColor = False
        ' 
        ' btnUlangi
        ' 
        btnUlangi.Location = New Point(344, 326)
        btnUlangi.Name = "btnUlangi"
        btnUlangi.Size = New Size(170, 44)
        btnUlangi.TabIndex = 11
        btnUlangi.Text = "Ulangi"
        btnUlangi.UseVisualStyleBackColor = True
        ' 
        ' btnRingkas
        ' 
        btnRingkas.Location = New Point(344, 382)
        btnRingkas.Name = "btnRingkas"
        btnRingkas.Size = New Size(170, 44)
        btnRingkas.TabIndex = 12
        btnRingkas.Text = "Mode ringkas"
        btnRingkas.UseVisualStyleBackColor = True
        ' 
        ' lblMenit
        ' 
        lblMenit.AutoSize = True
        lblMenit.Location = New Point(9, 47)
        lblMenit.Name = "lblMenit"
        lblMenit.Size = New Size(47, 20)
        lblMenit.TabIndex = 13
        lblMenit.Text = "Menit"
        ' 
        ' lblDetik
        ' 
        lblDetik.AutoSize = True
        lblDetik.Location = New Point(163, 47)
        lblDetik.Name = "lblDetik"
        lblDetik.Size = New Size(44, 20)
        lblDetik.TabIndex = 14
        lblDetik.Text = "Detik"
        ' 
        ' lblDurasi
        ' 
        lblDurasi.AutoSize = True
        lblDurasi.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblDurasi.Location = New Point(9, 11)
        lblDurasi.Name = "lblDurasi"
        lblDurasi.Size = New Size(147, 23)
        lblDurasi.TabIndex = 15
        lblDurasi.Text = "Durasi presentasi"
        ' 
        ' pnlPengaturan
        ' 
        pnlPengaturan.Controls.Add(nudMenit)
        pnlPengaturan.Controls.Add(lblDetik)
        pnlPengaturan.Controls.Add(lblDurasi)
        pnlPengaturan.Controls.Add(lblMenit)
        pnlPengaturan.Controls.Add(lblShortcut)
        pnlPengaturan.Controls.Add(nudDetik)
        pnlPengaturan.Controls.Add(chkBunyi)
        pnlPengaturan.Location = New Point(12, 432)
        pnlPengaturan.Name = "pnlPengaturan"
        pnlPengaturan.Size = New Size(502, 140)
        pnlPengaturan.TabIndex = 16
        ' 
        ' FrmDemoApi
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(526, 656)
        Controls.Add(pnlPengaturan)
        Controls.Add(btnRingkas)
        Controls.Add(btnUlangi)
        Controls.Add(btnMulai)
        Controls.Add(pnlTimer)
        Controls.Add(lblStatus)
        Controls.Add(chkTeratas)
        Controls.Add(Label2)
        Controls.Add(lblJudul)
        Name = "FrmDemoApi"
        Text = "Asisten Presentasi | Pertemuan 11"
        CType(nudMenit, ComponentModel.ISupportInitialize).EndInit()
        CType(nudDetik, ComponentModel.ISupportInitialize).EndInit()
        pnlTimer.ResumeLayout(False)
        pnlTimer.PerformLayout()
        pnlPengaturan.ResumeLayout(False)
        pnlPengaturan.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents nudMenit As NumericUpDown
    Friend WithEvents nudDetik As NumericUpDown
    Friend WithEvents chkTeratas As CheckBox
    Friend WithEvents chkBunyi As CheckBox
    Friend WithEvents lblShortcut As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents lblStatus As Label
    Friend WithEvents pnlTimer As Panel
    Friend WithEvents btnMulai As Button
    Friend WithEvents btnUlangi As Button
    Friend WithEvents btnRingkas As Button
    Friend WithEvents lblMenit As Label
    Friend WithEvents lblDetik As Label
    Friend WithEvents lblDurasi As Label
    Friend WithEvents lblKeterangan As Label
    Friend WithEvents lblTahap As Label
    Friend WithEvents lblSiap As Label
    Friend WithEvents pnlPengaturan As Panel
    Friend WithEvents tmrHitung As Timer
    Friend WithEvents lblSisa As Label

End Class
