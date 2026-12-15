using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BilgislemEnvanter.Data;
using BilgislemEnvanter.Models;

namespace BilgislemEnvanter
{
    public partial class Form1 : Form
    {
        private readonly VeritabaniYardimcisi _db = new VeritabaniYardimcisi();
        private bool _yukleniyor = true;
        private int? _seciliCihazId = null;
        private int? _seciliArizaId = null;

        // Modern Üst Menü ve Sayfa Panelleri
        private readonly Panel[] _sayfalar = new Panel[5];
        private readonly Button[] _menuButonlari = new Button[5];
        private readonly Panel[] _altCizgiler = new Panel[5];

        // Sekme 1: Cihaz Yönetimi
        private DataGridView dgvCihazlar = null!;
        private TextBox txtSeriNo = null!, txtAd = null!, txtOzellik = null!, txtArama = null!;
        private ComboBox cmbTur = null!, cmbBirim = null!, cmbFiltreBirim = null!, cmbFiltreTur = null!;
        private DateTimePicker dtpAlisTarihi = null!;
        private NumericUpDown nudAlisBedeli = null!;
        private Label lblOzellikBaslik = null!, lblOzetBilgi = null!;

        // Sekme 2: Arıza Takip, Maliyet & Teslim Geçmişi
        private DataGridView dgvArizalar = null!, dgvTeslimGecmisi = null!;
        private ComboBox cmbArizaCihaz = null!, cmbArizaTeknisyen = null!, cmbArizaDurum = null!, cmbArizaFiltre = null!;
        private TextBox txtArizaAciklama = null!, txtTeslimAlan = null!, txtCozumNotu = null!, txtTeslimArama = null!;
        private NumericUpDown nudArizaMaliyet = null!;
        private Label lblArizaCihazBilgi = null!, lblArizaMaliyetOzet = null!;

        // Sekme 3: Bakım Kayıtları & Gecikenler
        private DataGridView dgvBakimlar = null!, dgvGecikenBakimlar = null!;
        private ComboBox cmbBakimCihaz = null!, cmbBakimTeknisyen = null!;
        private DateTimePicker dtpBakimTarihi = null!;
        private TextBox txtBakimNot = null!;

        // Sekme 4: Birim & Teknisyen
        private DataGridView dgvBirimler = null!, dgvTeknisyenler = null!;
        private TextBox txtBirimAdi = null!, txtKatBilgisi = null!, txtTeknisyenAd = null!, txtTeknisyenUzmanlik = null!;

        // Sekme 5: Özet & Raporlar
        private Label lblRaporOzet = null!;
        private DataGridView dgvRaporBirim = null!, dgvRaporTur = null!, dgvRaporEnCokAriza = null!;

        public Form1()
        {
            InitializeComponent();
            ArayuzuOlustur();
            Load += Form1_Load;
        }

        private void ArayuzuOlustur()
        {
            Text = "Bilgi İşlem Envanter ve Arıza Takip Sistemi";
            Size = new Size(1280, 780);
            MinimumSize = new Size(1120, 680);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5f);
            BackColor = Color.FromArgb(244, 246, 250);

            // Üst Navigasyon Çubuğu (5 eşit, büyük ve belirgin buton)
            TableLayoutPanel pnlUstMenu = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 56,
                ColumnCount = 5,
                RowCount = 1,
                BackColor = Color.FromArgb(24, 38, 58),
                Padding = new Padding(0),
                Margin = new Padding(0)
            };
            pnlUstMenu.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            string[] menuBasliklari =
            {
                "1. ENVANTER (CİHAZLAR)",
                "2. ARIZA && TESLİM GEÇMİŞİ",
                "3. BAKIM && GECİKENLER",
                "4. BİRİM && TEKNİSYEN",
                "5. ÖZET && RAPORLAR"
            };

            for (int i = 0; i < 5; i++)
            {
                int secimIndex = i;
                pnlUstMenu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20f));

                Panel pnlKutu = new Panel
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(0, 0, 1, 0),
                    BackColor = Color.FromArgb(24, 38, 58)
                };

                Panel pnlCizgi = new Panel
                {
                    Dock = DockStyle.Bottom,
                    Height = 4,
                    BackColor = Color.Transparent
                };

                Button btn = new Button
                {
                    Text = menuBasliklari[i],
                    Dock = DockStyle.Fill,
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = Color.FromArgb(215, 224, 236),
                    BackColor = Color.FromArgb(28, 44, 68),
                    Cursor = Cursors.Hand,
                    Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                    TabStop = false
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 74, 118);
                btn.Click += (s, e) => SekmeGec(secimIndex);

                pnlKutu.Controls.Add(btn);
                pnlKutu.Controls.Add(pnlCizgi);

                _menuButonlari[i] = btn;
                _altCizgiler[i] = pnlCizgi;

                pnlUstMenu.Controls.Add(pnlKutu, i, 0);
            }

            // İçerik Alanı (5 Sayfa Paneli)
            Panel pnlIcerik = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(244, 246, 250)
            };

            for (int i = 0; i < 5; i++)
            {
                _sayfalar[i] = new Panel
                {
                    Dock = DockStyle.Fill,
                    Visible = (i == 0),
                    BackColor = Color.FromArgb(244, 246, 250)
                };
                pnlIcerik.Controls.Add(_sayfalar[i]);
            }

            CihazSekmesiniKur(_sayfalar[0]);
            ArizaSekmesiniKur(_sayfalar[1]);
            BakimSekmesiniKur(_sayfalar[2]);
            TanimSekmesiniKur(_sayfalar[3]);
            RaporSekmesiniKur(_sayfalar[4]);

            Controls.Add(pnlIcerik);
            Controls.Add(pnlUstMenu);

            SekmeGec(0);
        }

        private void SekmeGec(int index)
        {
            for (int i = 0; i < 5; i++)
            {
                bool aktif = (i == index);
                _sayfalar[i].Visible = aktif;

                if (aktif)
                {
                    _menuButonlari[i].BackColor = Color.FromArgb(30, 115, 200);
                    _menuButonlari[i].ForeColor = Color.White;
                    _menuButonlari[i].Font = new Font("Segoe UI", 10f, FontStyle.Bold);
                    _altCizgiler[i].BackColor = Color.FromArgb(255, 198, 45);
                }
                else
                {
                    _menuButonlari[i].BackColor = Color.FromArgb(28, 44, 68);
                    _menuButonlari[i].ForeColor = Color.FromArgb(205, 216, 232);
                    _menuButonlari[i].Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
                    _altCizgiler[i].BackColor = Color.Transparent;
                }
            }

            if (_yukleniyor) return;

            if (index == 1)
            {
                ArizaListesiniYenile();
                TeslimGecmisiniYenile();
            }
            else if (index == 2)
            {
                BakimVerileriniYenile();
            }
            else if (index == 4)
            {
                RaporlariYenile();
            }
        }

        // ==================== SEKME 1: CİHAZ YÖNETİMİ ====================

        private void CihazSekmesiniKur(Panel page)
        {
            TableLayoutPanel tlpDis = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12),
                ColumnCount = 1,
                RowCount = 2
            };
            tlpDis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tlpDis.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            tlpDis.RowStyles.Add(new RowStyle(SizeType.Absolute, 76f));

            TableLayoutPanel tlpUst = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0)
            };
            tlpUst.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 344f));
            tlpUst.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tlpUst.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            GroupBox grp = new GroupBox
            {
                Text = "Cihaz Kayıt / Güncelleme",
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 10, 6),
                BackColor = Color.White
            };
            Panel pnlIc = new Panel { Dock = DockStyle.Fill, AutoScroll = true };

            pnlIc.Controls.Add(new Label { Text = "Seri Numarası:", Location = new Point(12, 10), AutoSize = true });
            txtSeriNo = new TextBox { Location = new Point(12, 30), Width = 290, PlaceholderText = "Örn: SN-PC-010" };

            pnlIc.Controls.Add(new Label { Text = "Cihaz Adı:", Location = new Point(12, 62), AutoSize = true });
            txtAd = new TextBox { Location = new Point(12, 82), Width = 290, PlaceholderText = "Örn: Muhasebe Laptop" };

            pnlIc.Controls.Add(new Label { Text = "Cihaz Türü:", Location = new Point(12, 114), AutoSize = true });
            cmbTur = new ComboBox { Location = new Point(12, 134), Width = 290, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTur.Items.AddRange(new object[] { "Bilgisayar", "Yazici", "AgCihazi" });
            cmbTur.SelectedIndex = 0;
            cmbTur.SelectedIndexChanged += (s, e) => OzellikEtiketiniGuncelle();

            lblOzellikBaslik = new Label { Text = "RAM / Disk Bilgisi:", Location = new Point(12, 166), AutoSize = true };
            txtOzellik = new TextBox { Location = new Point(12, 186), Width = 290, Text = "16 GB RAM / 512 GB SSD" };

            pnlIc.Controls.Add(new Label { Text = "Bulunduğu Birim:", Location = new Point(12, 218), AutoSize = true });
            cmbBirim = new ComboBox { Location = new Point(12, 238), Width = 290, DropDownStyle = ComboBoxStyle.DropDownList };

            pnlIc.Controls.Add(new Label { Text = "Alış Tarihi:", Location = new Point(12, 270), AutoSize = true });
            dtpAlisTarihi = new DateTimePicker { Location = new Point(12, 290), Width = 290, Format = DateTimePickerFormat.Short };

            pnlIc.Controls.Add(new Label { Text = "Alış Bedeli (TL):", Location = new Point(12, 322), AutoSize = true });
            nudAlisBedeli = new NumericUpDown { Location = new Point(12, 342), Width = 290, Maximum = 1000000, DecimalPlaces = 2, Value = 25000, Increment = 500 };

            Button btnEkle = new Button { Text = "Yeni Cihaz Ekle", Location = new Point(12, 382), Size = new Size(141, 34), BackColor = Color.FromArgb(30, 115, 190), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnEkle.Click += BtnCihazEkle_Click;

            Button btnGuncelle = new Button { Text = "Seçiliyi Güncelle", Location = new Point(161, 382), Size = new Size(141, 34), BackColor = Color.FromArgb(40, 145, 90), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnGuncelle.Click += BtnCihazGuncelle_Click;

            Button btnTemizle = new Button { Text = "Formu Temizle", Location = new Point(12, 426), Size = new Size(141, 32) };
            btnTemizle.Click += (s, e) => CihazFormunuTemizle();

            Button btnHurda = new Button { Text = "Hurdaya Ayır (Log)", Location = new Point(161, 426), Size = new Size(141, 32), BackColor = Color.FromArgb(190, 120, 20), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnHurda.Click += BtnHurda_Click;

            Button btnSil = new Button { Text = "Seçili Cihazı Kalıcı Sil", Location = new Point(12, 466), Size = new Size(290, 32), BackColor = Color.FromArgb(195, 55, 55), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSil.Click += BtnCihazSil_Click;

            pnlIc.Controls.AddRange(new Control[]
            {
                txtSeriNo, txtAd, cmbTur, lblOzellikBaslik, txtOzellik, cmbBirim,
                dtpAlisTarihi, nudAlisBedeli, btnEkle, btnGuncelle, btnTemizle, btnHurda, btnSil
            });
            grp.Controls.Add(pnlIc);

            TableLayoutPanel tlpSag = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0, 0, 0, 6)
            };
            tlpSag.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tlpSag.RowStyles.Add(new RowStyle(SizeType.Absolute, 62f));
            tlpSag.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            Panel pnlFiltre = new Panel { Dock = DockStyle.Fill };
            pnlFiltre.Controls.Add(new Label { Text = "Ara (Seri / Ad):", Location = new Point(2, 4), AutoSize = true });
            txtArama = new TextBox { Location = new Point(2, 24), Width = 220 };
            txtArama.TextChanged += (s, e) => CihazListesiniYenile();

            pnlFiltre.Controls.Add(new Label { Text = "Birim Filtresi:", Location = new Point(236, 4), AutoSize = true });
            cmbFiltreBirim = new ComboBox { Location = new Point(236, 24), Width = 175, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbFiltreBirim.SelectedIndexChanged += (s, e) => CihazListesiniYenile();

            pnlFiltre.Controls.Add(new Label { Text = "Tür Filtresi:", Location = new Point(425, 4), AutoSize = true });
            cmbFiltreTur = new ComboBox { Location = new Point(425, 24), Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbFiltreTur.Items.AddRange(new object[] { "Tümü", "Bilgisayar", "Yazici", "AgCihazi" });
            cmbFiltreTur.SelectedIndex = 0;
            cmbFiltreTur.SelectedIndexChanged += (s, e) => CihazListesiniYenile();

            Button btnYenile = new Button { Text = "Filtreyi Sıfırla", Location = new Point(578, 22), Size = new Size(135, 28) };
            btnYenile.Click += (s, e) =>
            {
                txtArama.Clear();
                if (cmbFiltreBirim.Items.Count > 0) cmbFiltreBirim.SelectedIndex = 0;
                cmbFiltreTur.SelectedIndex = 0;
                CihazListesiniYenile();
            };

            pnlFiltre.Controls.AddRange(new Control[] { txtArama, cmbFiltreBirim, cmbFiltreTur, btnYenile });

            dgvCihazlar = StandartTabloOlustur();
            dgvCihazlar.SelectionChanged += DgvCihazlar_SelectionChanged;

            tlpSag.Controls.Add(pnlFiltre, 0, 0);
            tlpSag.Controls.Add(dgvCihazlar, 0, 1);

            tlpUst.Controls.Add(grp, 0, 0);
            tlpUst.Controls.Add(tlpSag, 1, 0);

            lblOzetBilgi = new Label
            {
                Text = "Detayları, amortismanı ve toplam arıza maliyetini görmek için listeden bir cihaz seçin.",
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 12, 0),
                BackColor = Color.FromArgb(236, 243, 252),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            tlpDis.Controls.Add(tlpUst, 0, 0);
            tlpDis.Controls.Add(lblOzetBilgi, 0, 1);
            page.Controls.Add(tlpDis);
        }

        // ==================== SEKME 2: ARIZA TAKİP & TESLİM GEÇMİŞİ ====================

        private void ArizaSekmesiniKur(Panel page)
        {
            TableLayoutPanel tlp = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12),
                ColumnCount = 2,
                RowCount = 1
            };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 376f));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            GroupBox grp = new GroupBox
            {
                Text = "Arıza Kaydı / Müdahale / Teslim",
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 10, 0),
                BackColor = Color.White
            };
            Panel pnlIc = new Panel { Dock = DockStyle.Fill, AutoScroll = true };

            pnlIc.Controls.Add(new Label { Text = "Arızalı Cihaz:", Location = new Point(12, 8), AutoSize = true });
            cmbArizaCihaz = new ComboBox { Location = new Point(12, 28), Width = 320, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbArizaCihaz.SelectedIndexChanged += (s, e) => ArizaCihazOzetiniGoster();

            lblArizaCihazBilgi = new Label
            {
                Location = new Point(12, 58),
                Size = new Size(320, 74),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(240, 246, 255),
                Padding = new Padding(6),
                Font = new Font("Segoe UI", 8.5f)
            };

            pnlIc.Controls.Add(new Label { Text = "Atanan Teknisyen:", Location = new Point(12, 138), AutoSize = true });
            cmbArizaTeknisyen = new ComboBox { Location = new Point(12, 158), Width = 320, DropDownStyle = ComboBoxStyle.DropDownList };

            pnlIc.Controls.Add(new Label { Text = "Arıza Açıklaması (Kullanıcı Bildirimi):", Location = new Point(12, 190), AutoSize = true });
            txtArizaAciklama = new TextBox { Location = new Point(12, 210), Size = new Size(320, 52), Multiline = true, PlaceholderText = "Örn: Muhasebe uygulaması açılmıyor..." };

            pnlIc.Controls.Add(new Label { Text = "Arıza Durumu:", Location = new Point(12, 270), AutoSize = true });
            cmbArizaDurum = new ComboBox { Location = new Point(12, 290), Width = 154, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbArizaDurum.Items.AddRange(new object[] { "Acik", "Islemde", "Cozuldu", "Kapali" });
            cmbArizaDurum.SelectedIndex = 0;

            pnlIc.Controls.Add(new Label { Text = "Maliyet (TL):", Location = new Point(178, 270), AutoSize = true });
            nudArizaMaliyet = new NumericUpDown { Location = new Point(178, 290), Width = 154, Maximum = 500000, DecimalPlaces = 2, Increment = 100 };

            pnlIc.Controls.Add(new Label { Text = "Teslim Alan Kişi (Geri Teslim İçin):", Location = new Point(12, 324), AutoSize = true });
            txtTeslimAlan = new TextBox { Location = new Point(12, 344), Width = 320, PlaceholderText = "Örn: Mehmet Yılmaz (Muhasebe)" };

            pnlIc.Controls.Add(new Label { Text = "Çözüm / Yapılan İşlem Notu:", Location = new Point(12, 376), AutoSize = true });
            txtCozumNotu = new TextBox { Location = new Point(12, 396), Size = new Size(320, 50), Multiline = true, PlaceholderText = "Örn: Uygulama yeniden kuruldu, test edilip teslim edildi." };

            Button btnArizaEkle = new Button { Text = "Yeni Arıza Aç", Location = new Point(12, 456), Size = new Size(156, 34), BackColor = Color.FromArgb(30, 115, 190), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnArizaEkle.Click += BtnArizaEkle_Click;

            Button btnArizaGuncelle = new Button { Text = "Durumu Güncelle", Location = new Point(176, 456), Size = new Size(156, 34), BackColor = Color.FromArgb(200, 130, 20), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnArizaGuncelle.Click += BtnArizaGuncelle_Click;

            Button btnTeslimEt = new Button { Text = "✔ Çözüldü && Cihazı Teslim Et", Location = new Point(12, 498), Size = new Size(320, 38), BackColor = Color.FromArgb(30, 145, 80), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            btnTeslimEt.Click += BtnArizaTeslimEt_Click;

            Button btnArizaSil = new Button { Text = "Seçili Arızayı Sil", Location = new Point(12, 544), Size = new Size(320, 28), BackColor = Color.FromArgb(195, 55, 55), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnArizaSil.Click += BtnArizaSil_Click;

            lblArizaMaliyetOzet = new Label
            {
                Location = new Point(12, 580),
                Size = new Size(320, 62),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(255, 250, 232),
                Padding = new Padding(6),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold)
            };

            pnlIc.Controls.AddRange(new Control[]
            {
                cmbArizaCihaz, lblArizaCihazBilgi, cmbArizaTeknisyen, txtArizaAciklama,
                cmbArizaDurum, nudArizaMaliyet, txtTeslimAlan, txtCozumNotu,
                btnArizaEkle, btnArizaGuncelle, btnTeslimEt, btnArizaSil, lblArizaMaliyetOzet
            });
            grp.Controls.Add(pnlIc);

            TableLayoutPanel tlpSag = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Margin = new Padding(0)
            };
            tlpSag.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tlpSag.RowStyles.Add(new RowStyle(SizeType.Absolute, 38f));
            tlpSag.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            tlpSag.RowStyles.Add(new RowStyle(SizeType.Absolute, 42f));
            tlpSag.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

            Panel pnlFiltre = new Panel { Dock = DockStyle.Fill };
            pnlFiltre.Controls.Add(new Label { Text = "Arıza Listesi:", Location = new Point(2, 9), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) });
            cmbArizaFiltre = new ComboBox { Location = new Point(108, 6), Width = 190, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbArizaFiltre.Items.AddRange(new object[] { "Aktif (Açık / İşlemde)", "Tümü", "Acik", "Islemde", "Cozuldu", "Kapali" });
            cmbArizaFiltre.SelectedIndex = 0;
            cmbArizaFiltre.SelectedIndexChanged += (s, e) => ArizaListesiniYenile();

            Label lblRenk = new Label
            {
                Text = "Kırmızı: Açık  |  Sarı: İşlemde  |  Yeşil: Teslim Edildi",
                Location = new Point(312, 9),
                AutoSize = true,
                ForeColor = Color.DimGray
            };
            pnlFiltre.Controls.AddRange(new Control[] { cmbArizaFiltre, lblRenk });

            dgvArizalar = StandartTabloOlustur();
            dgvArizalar.SelectionChanged += DgvArizalar_SelectionChanged;
            dgvArizalar.DataBindingComplete += DgvArizalar_DataBindingComplete;

            Panel pnlGecmisBaslik = new Panel { Dock = DockStyle.Fill };
            pnlGecmisBaslik.Controls.Add(new Label
            {
                Text = "Teslim Geçmişi (Geri Verilen Cihazlar Arşivi):",
                Location = new Point(2, 13),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.DarkGreen
            });
            txtTeslimArama = new TextBox
            {
                Location = new Point(345, 9),
                Width = 260,
                PlaceholderText = "Seri No, cihaz veya teslim alan ara..."
            };
            txtTeslimArama.TextChanged += (s, e) => TeslimGecmisiniYenile();
            pnlGecmisBaslik.Controls.Add(txtTeslimArama);

            dgvTeslimGecmisi = StandartTabloOlustur();
            dgvTeslimGecmisi.DataBindingComplete += (s, e) =>
            {
                foreach (DataGridViewRow row in dgvTeslimGecmisi.Rows)
                    row.DefaultCellStyle.BackColor = Color.Honeydew;
            };

            tlpSag.Controls.Add(pnlFiltre, 0, 0);
            tlpSag.Controls.Add(dgvArizalar, 0, 1);
            tlpSag.Controls.Add(pnlGecmisBaslik, 0, 2);
            tlpSag.Controls.Add(dgvTeslimGecmisi, 0, 3);

            tlp.Controls.Add(grp, 0, 0);
            tlp.Controls.Add(tlpSag, 1, 0);
            page.Controls.Add(tlp);
        }

        // ==================== SEKME 3: BAKIM & GECİKENLER ====================

        private void BakimSekmesiniKur(Panel page)
        {
            TableLayoutPanel tlp = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12),
                ColumnCount = 2,
                RowCount = 1
            };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 344f));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            Panel pnlSol = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Margin = new Padding(0, 0, 10, 0) };

            GroupBox grp = new GroupBox { Text = "Yeni Bakım Kaydı Ekle", Location = new Point(0, 0), Size = new Size(326, 325), BackColor = Color.White };

            grp.Controls.Add(new Label { Text = "Cihaz:", Location = new Point(14, 28), AutoSize = true });
            cmbBakimCihaz = new ComboBox { Location = new Point(14, 48), Width = 294, DropDownStyle = ComboBoxStyle.DropDownList };

            grp.Controls.Add(new Label { Text = "Bakımı Yapan Teknisyen:", Location = new Point(14, 84), AutoSize = true });
            cmbBakimTeknisyen = new ComboBox { Location = new Point(14, 104), Width = 294, DropDownStyle = ComboBoxStyle.DropDownList };

            grp.Controls.Add(new Label { Text = "Bakım Tarihi:", Location = new Point(14, 140), AutoSize = true });
            dtpBakimTarihi = new DateTimePicker { Location = new Point(14, 160), Width = 294, Format = DateTimePickerFormat.Short };

            grp.Controls.Add(new Label { Text = "Yapılan İşlem / Notlar:", Location = new Point(14, 196), AutoSize = true });
            txtBakimNot = new TextBox { Location = new Point(14, 216), Size = new Size(294, 52), Multiline = true, PlaceholderText = "Örn: Fan temizlendi, termal macun yenilendi." };

            Button btnBakimEkle = new Button { Text = "Bakım Kaydını Kaydet", Location = new Point(14, 276), Size = new Size(294, 34), BackColor = Color.FromArgb(30, 115, 190), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnBakimEkle.Click += BtnBakimEkle_Click;

            grp.Controls.AddRange(new Control[] { cmbBakimCihaz, cmbBakimTeknisyen, dtpBakimTarihi, txtBakimNot, btnBakimEkle });

            Label lblBilgiRenk = new Label
            {
                Text = "Renk Göstergesi:\n• Kırmızı satır: Bakım tarihi geçmiş (GECİKMİŞ)\n• Sarı satır: 30 gün içinde bakımı yaklaşıyor\n• Beyaz satır: Bakım takvimi güncel",
                Location = new Point(0, 338),
                Size = new Size(326, 100),
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(8),
                BackColor = Color.White
            };

            pnlSol.Controls.AddRange(new Control[] { grp, lblBilgiRenk });

            TableLayoutPanel tlpSag = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Margin = new Padding(0)
            };
            tlpSag.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tlpSag.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpSag.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            tlpSag.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpSag.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

            Label lblGecikenBaslik = new Label { Text = "Bakım Zamanı Gelen ve Geciken Cihazlar:", AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), Margin = new Padding(0, 0, 0, 4) };
            dgvGecikenBakimlar = StandartTabloOlustur();
            dgvGecikenBakimlar.DataBindingComplete += DgvGecikenBakimlar_DataBindingComplete;

            Label lblGecmisBaslik = new Label { Text = "Tamamlanan Bakım Geçmişi:", AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), Margin = new Padding(0, 10, 0, 4) };
            dgvBakimlar = StandartTabloOlustur();

            tlpSag.Controls.Add(lblGecikenBaslik, 0, 0);
            tlpSag.Controls.Add(dgvGecikenBakimlar, 0, 1);
            tlpSag.Controls.Add(lblGecmisBaslik, 0, 2);
            tlpSag.Controls.Add(dgvBakimlar, 0, 3);

            tlp.Controls.Add(pnlSol, 0, 0);
            tlp.Controls.Add(tlpSag, 1, 0);
            page.Controls.Add(tlp);
        }

        // ==================== SEKME 4: BİRİM & TEKNİSYEN ====================

        private void TanimSekmesiniKur(Panel page)
        {
            TableLayoutPanel tlp = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12),
                ColumnCount = 2,
                RowCount = 1
            };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            GroupBox grpBirim = new GroupBox { Text = "Birim Yönetimi", Dock = DockStyle.Fill, Padding = new Padding(8), Margin = new Padding(0, 0, 8, 0), BackColor = Color.White };
            TableLayoutPanel tlpBirim = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            tlpBirim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tlpBirim.RowStyles.Add(new RowStyle(SizeType.Absolute, 104f));
            tlpBirim.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            Panel pnlBirimUst = new Panel { Dock = DockStyle.Fill };
            pnlBirimUst.Controls.Add(new Label { Text = "Birim Adı:", Location = new Point(4, 6), AutoSize = true });
            txtBirimAdi = new TextBox { Location = new Point(4, 26), Width = 220 };
            pnlBirimUst.Controls.Add(new Label { Text = "Kat Bilgisi:", Location = new Point(236, 6), AutoSize = true });
            txtKatBilgisi = new TextBox { Location = new Point(236, 26), Width = 140, PlaceholderText = "Örn: 3. Kat" };
            Button btnBirimEkle = new Button { Text = "Ekle", Location = new Point(388, 24), Size = new Size(105, 28), BackColor = Color.FromArgb(30, 115, 190), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnBirimEkle.Click += BtnBirimEkle_Click;
            Button btnBirimSil = new Button { Text = "Seçili Birimi Sil", Location = new Point(4, 64), Size = new Size(150, 28), BackColor = Color.FromArgb(195, 55, 55), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnBirimSil.Click += BtnBirimSil_Click;
            pnlBirimUst.Controls.AddRange(new Control[] { txtBirimAdi, txtKatBilgisi, btnBirimEkle, btnBirimSil });

            dgvBirimler = StandartTabloOlustur();
            tlpBirim.Controls.Add(pnlBirimUst, 0, 0);
            tlpBirim.Controls.Add(dgvBirimler, 0, 1);
            grpBirim.Controls.Add(tlpBirim);

            GroupBox grpTek = new GroupBox { Text = "Teknisyen Yönetimi", Dock = DockStyle.Fill, Padding = new Padding(8), Margin = new Padding(8, 0, 0, 0), BackColor = Color.White };
            TableLayoutPanel tlpTek = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            tlpTek.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tlpTek.RowStyles.Add(new RowStyle(SizeType.Absolute, 104f));
            tlpTek.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            Panel pnlTekUst = new Panel { Dock = DockStyle.Fill };
            pnlTekUst.Controls.Add(new Label { Text = "Ad Soyad:", Location = new Point(4, 6), AutoSize = true });
            txtTeknisyenAd = new TextBox { Location = new Point(4, 26), Width = 200 };
            pnlTekUst.Controls.Add(new Label { Text = "Uzmanlık:", Location = new Point(216, 6), AutoSize = true });
            txtTeknisyenUzmanlik = new TextBox { Location = new Point(216, 26), Width = 175, PlaceholderText = "Örn: Sistem / Ağ" };
            Button btnTekEkle = new Button { Text = "Ekle", Location = new Point(402, 24), Size = new Size(105, 28), BackColor = Color.FromArgb(30, 115, 190), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnTekEkle.Click += BtnTeknisyenEkle_Click;
            Button btnTekSil = new Button { Text = "Seçili Teknisyeni Sil", Location = new Point(4, 64), Size = new Size(165, 28), BackColor = Color.FromArgb(195, 55, 55), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnTekSil.Click += BtnTeknisyenSil_Click;
            pnlTekUst.Controls.AddRange(new Control[] { txtTeknisyenAd, txtTeknisyenUzmanlik, btnTekEkle, btnTekSil });

            dgvTeknisyenler = StandartTabloOlustur();
            tlpTek.Controls.Add(pnlTekUst, 0, 0);
            tlpTek.Controls.Add(dgvTeknisyenler, 0, 1);
            grpTek.Controls.Add(tlpTek);

            tlp.Controls.Add(grpBirim, 0, 0);
            tlp.Controls.Add(grpTek, 1, 0);
            page.Controls.Add(tlp);
        }

        // ==================== SEKME 5: ÖZET & RAPORLAR ====================

        private void RaporSekmesiniKur(Panel page)
        {
            TableLayoutPanel tlpAna = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12),
                ColumnCount = 1,
                RowCount = 3
            };
            tlpAna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tlpAna.RowStyles.Add(new RowStyle(SizeType.Absolute, 68f));
            tlpAna.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            tlpAna.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

            TableLayoutPanel tlpUst = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0, 0, 0, 8) };
            tlpUst.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tlpUst.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145f));
            tlpUst.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            lblRaporOzet = new Label
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 12, 0),
                BackColor = Color.FromArgb(236, 243, 252),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Margin = new Padding(0, 0, 10, 0)
            };

            Button btnRaporYenile = new Button { Text = "Raporları Yenile", Dock = DockStyle.Fill, Margin = new Padding(0), BackColor = Color.FromArgb(30, 115, 190), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnRaporYenile.Click += (s, e) => RaporlariYenile();

            tlpUst.Controls.Add(lblRaporOzet, 0, 0);
            tlpUst.Controls.Add(btnRaporYenile, 1, 0);

            TableLayoutPanel tlpOrta = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0, 0, 0, 8) };
            tlpOrta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tlpOrta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tlpOrta.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            dgvRaporBirim = StandartTabloOlustur();
            dgvRaporTur = StandartTabloOlustur();
            dgvRaporEnCokAriza = StandartTabloOlustur();

            tlpOrta.Controls.Add(BaslikliTabloOlustur("Birim Bazlı Envanter Dağılımı:", dgvRaporBirim, new Padding(0, 0, 8, 0)), 0, 0);
            tlpOrta.Controls.Add(BaslikliTabloOlustur("Tür Bazlı Envanter Dağılımı:", dgvRaporTur, new Padding(8, 0, 0, 0)), 1, 0);

            tlpAna.Controls.Add(tlpUst, 0, 0);
            tlpAna.Controls.Add(tlpOrta, 0, 1);
            tlpAna.Controls.Add(BaslikliTabloOlustur("En Çok Arıza Yapan Cihazlar ve Toplam Maliyetleri:", dgvRaporEnCokAriza, new Padding(0)), 0, 2);

            page.Controls.Add(tlpAna);
        }

        private TableLayoutPanel BaslikliTabloOlustur(string baslik, DataGridView dgv, Padding margin)
        {
            TableLayoutPanel tlp = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Margin = margin };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tlp.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            Label lbl = new Label { Text = baslik, AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), Margin = new Padding(0, 0, 0, 4) };
            tlp.Controls.Add(lbl, 0, 0);
            tlp.Controls.Add(dgv, 0, 1);
            return tlp;
        }

        private DataGridView StandartTabloOlustur()
        {
            var dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                GridColor = Color.FromArgb(220, 226, 234),
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 32,
                Margin = new Padding(0)
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(232, 239, 248);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(24, 40, 64);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgv.RowTemplate.Height = 27;
            return dgv;
        }

        // ==================== VERİ YÜKLEME ====================

        private void Form1_Load(object? sender, EventArgs e)
        {
            try
            {
                _yukleniyor = true;
                TumListeleriYenile();
                _yukleniyor = false;
                CihazListesiniYenile();
                ArizaListesiniYenile();
                TeslimGecmisiniYenile();
                BakimVerileriniYenile();
                RaporlariYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanına bağlanılamadı:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TumListeleriYenile()
        {
            DataTable birimler = _db.BirimleriGetir();
            cmbBirim.DataSource = birimler.Copy();
            cmbBirim.DisplayMember = "BirimAdi";
            cmbBirim.ValueMember = "BirimId";

            DataTable filtreBirim = birimler.Copy();
            DataRow tumuSatir = filtreBirim.NewRow();
            tumuSatir["BirimId"] = 0;
            tumuSatir["BirimAdi"] = "Tüm Birimler";
            filtreBirim.Rows.InsertAt(tumuSatir, 0);
            cmbFiltreBirim.DataSource = filtreBirim;
            cmbFiltreBirim.DisplayMember = "BirimAdi";
            cmbFiltreBirim.ValueMember = "BirimId";

            dgvBirimler.DataSource = birimler;

            DataTable teknisyenler = _db.TeknisyenleriGetir();
            dgvTeknisyenler.DataSource = teknisyenler;

            cmbArizaTeknisyen.DataSource = teknisyenler.Copy();
            cmbArizaTeknisyen.DisplayMember = "AdSoyad";
            cmbArizaTeknisyen.ValueMember = "TeknisyenId";

            cmbBakimTeknisyen.DataSource = teknisyenler.Copy();
            cmbBakimTeknisyen.DisplayMember = "AdSoyad";
            cmbBakimTeknisyen.ValueMember = "TeknisyenId";

            DataTable aktifCihazlar = _db.CihazSecimListesiGetir();
            cmbArizaCihaz.DataSource = aktifCihazlar.Copy();
            cmbArizaCihaz.DisplayMember = "CihazEtiket";
            cmbArizaCihaz.ValueMember = "CihazId";

            cmbBakimCihaz.DataSource = aktifCihazlar.Copy();
            cmbBakimCihaz.DisplayMember = "CihazEtiket";
            cmbBakimCihaz.ValueMember = "CihazId";

            ArizaCihazOzetiniGoster();
        }

        // ==================== CİHAZ OLAYLARI ====================

        private void OzellikEtiketiniGuncelle()
        {
            string tur = cmbTur.SelectedItem?.ToString() ?? "Bilgisayar";
            if (tur == "Yazici")
            {
                lblOzellikBaslik.Text = "Toner Seviyesi (0-100):";
                if (!_seciliCihazId.HasValue) txtOzellik.Text = "85";
            }
            else if (tur == "AgCihazi")
            {
                lblOzellikBaslik.Text = "Port Sayısı:";
                if (!_seciliCihazId.HasValue) txtOzellik.Text = "24";
            }
            else
            {
                lblOzellikBaslik.Text = "RAM / Disk Bilgisi:";
                if (!_seciliCihazId.HasValue) txtOzellik.Text = "16 GB RAM / 512 GB SSD";
            }
        }

        private Cihaz FormdanCihazOlustur()
        {
            int birimId = Convert.ToInt32(cmbBirim.SelectedValue);
            string tur = cmbTur.SelectedItem?.ToString() ?? "Bilgisayar";

            if (tur == "Yazici")
            {
                string temiz = txtOzellik.Text.Replace("Toner:", "").Replace("%", "").Trim();
                int toner = int.TryParse(temiz, out int t) ? t : 100;
                return new Yazici(txtSeriNo.Text, txtAd.Text, birimId, dtpAlisTarihi.Value, nudAlisBedeli.Value, toner);
            }
            if (tur == "AgCihazi")
            {
                string temiz = txtOzellik.Text.Replace("Port", "").Trim();
                int port = int.TryParse(temiz, out int p) ? p : 24;
                return new AgCihazi(txtSeriNo.Text, txtAd.Text, birimId, dtpAlisTarihi.Value, nudAlisBedeli.Value, port);
            }

            return new Bilgisayar(txtSeriNo.Text, txtAd.Text, birimId, dtpAlisTarihi.Value, nudAlisBedeli.Value, txtOzellik.Text);
        }

        private void CihazListesiniYenile()
        {
            if (_yukleniyor) return;

            int birimId = int.TryParse(cmbFiltreBirim.SelectedValue?.ToString(), out int bId) ? bId : 0;
            string tur = cmbFiltreTur.SelectedItem?.ToString() ?? "Tümü";

            dgvCihazlar.DataSource = _db.CihazlariGetir(txtArama.Text, birimId, tur);
            if (dgvCihazlar.Columns["BirimId"] != null) dgvCihazlar.Columns["BirimId"]!.Visible = false;
            if (dgvCihazlar.Columns["HurdaMi"] != null) dgvCihazlar.Columns["HurdaMi"]!.Visible = false;
        }

        private void CihazFormunuTemizle()
        {
            _seciliCihazId = null;
            txtSeriNo.Clear();
            txtAd.Clear();
            nudAlisBedeli.Value = 25000;
            dtpAlisTarihi.Value = DateTime.Today;
            OzellikEtiketiniGuncelle();
        }

        private void BtnCihazEkle_Click(object? sender, EventArgs e)
        {
            try
            {
                Cihaz yeni = FormdanCihazOlustur();
                _db.CihazEkle(yeni);
                CihazFormunuTemizle();
                TumListeleriYenile();
                CihazListesiniYenile();
                MessageBox.Show("Cihaz başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata:\n" + ex.Message, "Doğrulama / Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnCihazGuncelle_Click(object? sender, EventArgs e)
        {
            if (!_seciliCihazId.HasValue)
            {
                MessageBox.Show("Güncellemek için tablodan bir cihaz seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Cihaz guncel = FormdanCihazOlustur();
                guncel.CihazId = _seciliCihazId.Value;
                _db.CihazGuncelle(guncel);
                TumListeleriYenile();
                CihazListesiniYenile();
                MessageBox.Show("Cihaz bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnHurda_Click(object? sender, EventArgs e)
        {
            if (dgvCihazlar.CurrentRow == null) return;

            int cihazId = Convert.ToInt32(dgvCihazlar.CurrentRow.Cells["CihazId"].Value);
            string seriNo = dgvCihazlar.CurrentRow.Cells["SeriNo"].Value?.ToString() ?? "";
            string ad = dgvCihazlar.CurrentRow.Cells["Ad"].Value?.ToString() ?? "";

            if (MessageBox.Show($"'{ad}' cihazını hurdaya ayırıp log kaydı oluşturmak istiyor musunuz?",
                "Hurdaya Ayırma", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            using (Cihaz hurdaCihaz = new Cihaz(seriNo, ad))
            {
                hurdaCihaz.HurdayaAyir("Kullanıcı tarafından hurdaya ayrıldı");
                _db.CihazHurdayaAyir(cihazId);
            }

            TumListeleriYenile();
            CihazListesiniYenile();
            MessageBox.Show("Cihaz hurdaya ayrıldı ve 'sistem_log.txt' dosyasına log yazıldı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnCihazSil_Click(object? sender, EventArgs e)
        {
            if (dgvCihazlar.CurrentRow == null) return;

            int cihazId = Convert.ToInt32(dgvCihazlar.CurrentRow.Cells["CihazId"].Value);
            string ad = dgvCihazlar.CurrentRow.Cells["Ad"].Value?.ToString() ?? "";

            if (MessageBox.Show($"'{ad}' cihazını kalıcı olarak silmek istediğinize emin misiniz?",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                _db.CihazSil(cihazId);
                CihazFormunuTemizle();
                TumListeleriYenile();
                CihazListesiniYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bu cihaza bağlı arıza/bakım kaydı olduğu için silinemedi. Bunun yerine 'Hurdaya Ayır' kullanabilirsiniz.\n\n" + ex.Message,
                    "Silinemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DgvCihazlar_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvCihazlar.CurrentRow == null) return;

            var row = dgvCihazlar.CurrentRow;
            _seciliCihazId = Convert.ToInt32(row.Cells["CihazId"].Value);
            string tur = row.Cells["Tur"].Value?.ToString() ?? "Bilgisayar";

            txtSeriNo.Text = row.Cells["SeriNo"].Value?.ToString() ?? "";
            txtAd.Text = row.Cells["Ad"].Value?.ToString() ?? "";
            cmbTur.SelectedItem = tur;
            txtOzellik.Text = row.Cells["OzellikBilgisi"].Value?.ToString() ?? "";
            cmbBirim.SelectedValue = Convert.ToInt32(row.Cells["BirimId"].Value);
            dtpAlisTarihi.Value = Convert.ToDateTime(row.Cells["AlisTarihi"].Value);
            nudAlisBedeli.Value = Convert.ToDecimal(row.Cells["AlisBedeli"].Value);

            Cihaz secili = CihazNesnesiUret(tur, txtSeriNo.Text, txtAd.Text, dtpAlisTarihi.Value, nudAlisBedeli.Value, txtOzellik.Text);
            Maliyet toplamAriza = CihazToplamMaliyetHesapla(_seciliCihazId.Value);

            lblOzetBilgi.Text =
                $"{secili.OzetBilgiGetir()}\n" +
                $"Sonraki Planlanan Bakım: {secili.SonrakiBakimTarihiHesapla():dd.MM.yyyy}   |   " +
                $"Toplam Arıza Maliyeti (Operatör +): {toplamAriza}";
        }

        private Cihaz CihazNesnesiUret(string tur, string seriNo, string ad, DateTime alisTarihi, decimal bedel, string? ozellik)
        {
            Cihaz cihaz = tur switch
            {
                "Yazici" => new Yazici(),
                "AgCihazi" => new AgCihazi(),
                _ => new Bilgisayar()
            };
            cihaz.SeriNo = string.IsNullOrWhiteSpace(seriNo) ? "YOK" : seriNo;
            cihaz.Ad = ad;
            cihaz.AlisTarihi = alisTarihi;
            cihaz.AlisBedeli = bedel;
            cihaz.OzellikBilgisi = ozellik;
            return cihaz;
        }

        private Maliyet CihazToplamMaliyetHesapla(int cihazId)
        {
            List<Maliyet> maliyetler = _db.CihazArizaMaliyetleriniGetir(cihazId);
            Maliyet toplam = new Maliyet(0);
            foreach (var m in maliyetler)
                toplam = toplam + m;
            return toplam;
        }

        // ==================== ARIZA & TESLİM GEÇMİŞİ OLAYLARI ====================

        private void ArizaListesiniYenile()
        {
            if (_yukleniyor) return;
            string secim = cmbArizaFiltre.SelectedItem?.ToString() ?? "Aktif (Açık / İşlemde)";
            string filtre = secim.StartsWith("Aktif") ? "Aktif" : secim;

            _seciliArizaId = null;
            dgvArizalar.DataSource = _db.ArizalariGetir(filtre);
            if (dgvArizalar.Columns["CihazId"] != null) dgvArizalar.Columns["CihazId"]!.Visible = false;
            if (dgvArizalar.Columns["TeknisyenId"] != null) dgvArizalar.Columns["TeknisyenId"]!.Visible = false;
        }

        private void TeslimGecmisiniYenile()
        {
            if (_yukleniyor) return;
            dgvTeslimGecmisi.DataSource = _db.TeslimGecmisiniGetir(txtTeslimArama.Text);
        }

        private void DgvArizalar_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dgvArizalar.Rows)
            {
                string durum = row.Cells["Durum"].Value?.ToString() ?? "";
                if (durum == "Acik")
                    row.DefaultCellStyle.BackColor = Color.MistyRose;
                else if (durum == "Islemde")
                    row.DefaultCellStyle.BackColor = Color.LemonChiffon;
                else if (durum == "Cozuldu" || durum == "Kapali")
                    row.DefaultCellStyle.BackColor = Color.Honeydew;
            }
        }

        private void ArizaCihazOzetiniGoster()
        {
            if (cmbArizaCihaz.SelectedItem is not DataRowView drv) return;

            int cihazId = Convert.ToInt32(drv["CihazId"]);
            Cihaz c = CihazNesnesiUret(
                drv["Tur"].ToString() ?? "Bilgisayar",
                drv["SeriNo"].ToString() ?? "YOK",
                drv["Ad"].ToString() ?? "",
                Convert.ToDateTime(drv["AlisTarihi"]),
                Convert.ToDecimal(drv["AlisBedeli"]),
                drv["OzellikBilgisi"]?.ToString());

            lblArizaCihazBilgi.Text = $"{c.OzetBilgiGetir()}\nSonraki Bakım: {c.SonrakiBakimTarihiHesapla():dd.MM.yyyy}";

            Maliyet toplam = CihazToplamMaliyetHesapla(cihazId);
            Maliyet uyariEsigi = new Maliyet(2000);
            string durumNotu = toplam > uyariEsigi ? "⚠ Yüksek Bakım/Arıza Maliyeti!" : "Normal maliyet seviyesinde";
            lblArizaMaliyetOzet.Text = $"Cihazın Toplam Arıza Maliyeti: {toplam}\nDurum (> operatörü): {durumNotu}";
        }

        private void BtnArizaEkle_Click(object? sender, EventArgs e)
        {
            try
            {
                int cihazId = Convert.ToInt32(cmbArizaCihaz.SelectedValue);
                int? tekId = cmbArizaTeknisyen.SelectedValue != null ? Convert.ToInt32(cmbArizaTeknisyen.SelectedValue) : null;
                string durum = cmbArizaDurum.SelectedItem?.ToString() ?? "Acik";
                Maliyet maliyet = new Maliyet(nudArizaMaliyet.Value);

                Ariza yeniAriza = new Ariza(cihazId, tekId, txtArizaAciklama.Text, durum, maliyet);
                _db.ArizaEkle(yeniAriza);

                txtArizaAciklama.Clear();
                txtTeslimAlan.Clear();
                txtCozumNotu.Clear();
                nudArizaMaliyet.Value = 0;

                ArizaListesiniYenile();
                TeslimGecmisiniYenile();
                ArizaCihazOzetiniGoster();
                MessageBox.Show("Arıza kaydı oluşturuldu.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata:\n" + ex.Message, "Arıza Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnArizaGuncelle_Click(object? sender, EventArgs e)
        {
            if (!_seciliArizaId.HasValue)
            {
                MessageBox.Show("Güncellemek için üstteki tablodan bir arıza seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int? tekId = cmbArizaTeknisyen.SelectedValue != null ? Convert.ToInt32(cmbArizaTeknisyen.SelectedValue) : null;
                string durum = cmbArizaDurum.SelectedItem?.ToString() ?? "Acik";
                _db.ArizaGuncelle(_seciliArizaId.Value, durum, tekId, nudArizaMaliyet.Value, txtCozumNotu.Text, txtTeslimAlan.Text);

                ArizaListesiniYenile();
                TeslimGecmisiniYenile();
                ArizaCihazOzetiniGoster();
                MessageBox.Show("Arıza durumu güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata:\n" + ex.Message, "Güncelleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnArizaTeslimEt_Click(object? sender, EventArgs e)
        {
            if (!_seciliArizaId.HasValue)
            {
                MessageBox.Show("Teslim edilecek arıza kaydını üstteki listeden seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int? tekId = cmbArizaTeknisyen.SelectedValue != null ? Convert.ToInt32(cmbArizaTeknisyen.SelectedValue) : null;
                string cihazEtiket = cmbArizaCihaz.Text;

                _db.ArizaTeslimEt(_seciliArizaId.Value, cihazEtiket, tekId, nudArizaMaliyet.Value, txtCozumNotu.Text, txtTeslimAlan.Text);

                txtTeslimAlan.Clear();
                txtCozumNotu.Clear();
                txtArizaAciklama.Clear();
                nudArizaMaliyet.Value = 0;

                ArizaListesiniYenile();
                TeslimGecmisiniYenile();
                ArizaCihazOzetiniGoster();

                MessageBox.Show("Cihaz kullanıcıya geri teslim edildi!\nKayıt alttaki 'Teslim Geçmişi' arşivine ve 'sistem_log.txt' dosyasına işlendi.",
                    "Teslim Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Teslim İşlemi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnArizaSil_Click(object? sender, EventArgs e)
        {
            if (!_seciliArizaId.HasValue) return;
            if (MessageBox.Show("Seçili arıza kaydını silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            _db.ArizaSil(_seciliArizaId.Value);
            ArizaListesiniYenile();
            TeslimGecmisiniYenile();
            ArizaCihazOzetiniGoster();
        }

        private void DgvArizalar_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvArizalar.CurrentRow == null) return;
            var row = dgvArizalar.CurrentRow;

            _seciliArizaId = Convert.ToInt32(row.Cells["ArizaId"].Value);
            cmbArizaCihaz.SelectedValue = Convert.ToInt32(row.Cells["CihazId"].Value);
            if (row.Cells["TeknisyenId"].Value != DBNull.Value)
                cmbArizaTeknisyen.SelectedValue = Convert.ToInt32(row.Cells["TeknisyenId"].Value);
            txtArizaAciklama.Text = row.Cells["Aciklama"].Value?.ToString() ?? "";
            cmbArizaDurum.SelectedItem = row.Cells["Durum"].Value?.ToString() ?? "Acik";
            nudArizaMaliyet.Value = row.Cells["Maliyet"].Value == DBNull.Value ? 0 : Convert.ToDecimal(row.Cells["Maliyet"].Value);

            string alan = row.Cells["TeslimAlan"].Value?.ToString() ?? "";
            txtTeslimAlan.Text = alan == "-" ? "" : alan;

            string not = row.Cells["CozumNotu"].Value?.ToString() ?? "";
            txtCozumNotu.Text = not == "-" ? "" : not;
        }

        // ==================== BAKIM VE RENKLENDİRME ====================

        private void BakimVerileriniYenile()
        {
            dgvGecikenBakimlar.DataSource = _db.BakimGecikenCihazlariGetir();
            dgvBakimlar.DataSource = _db.BakimKayitlariniGetir();
        }

        private void DgvGecikenBakimlar_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dgvGecikenBakimlar.Rows)
            {
                if (row.Cells["KalanGun"].Value == null || row.Cells["KalanGun"].Value == DBNull.Value) continue;
                int kalanGun = Convert.ToInt32(row.Cells["KalanGun"].Value);

                if (kalanGun < 0)
                    row.DefaultCellStyle.BackColor = Color.MistyRose;
                else if (kalanGun <= 30)
                    row.DefaultCellStyle.BackColor = Color.LemonChiffon;
            }
        }

        private void BtnBakimEkle_Click(object? sender, EventArgs e)
        {
            try
            {
                var bakim = new BakimKaydi
                {
                    CihazId = Convert.ToInt32(cmbBakimCihaz.SelectedValue),
                    TeknisyenId = Convert.ToInt32(cmbBakimTeknisyen.SelectedValue),
                    BakimTarihi = dtpBakimTarihi.Value,
                    Notlar = txtBakimNot.Text.Trim()
                };

                _db.BakimKaydiEkle(bakim);
                txtBakimNot.Clear();
                BakimVerileriniYenile();
                MessageBox.Show("Bakım kaydı eklendi ve gecikenler listesi güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata:\n" + ex.Message, "Bakım Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ==================== BİRİM & TEKNİSYEN OLAYLARI ====================

        private void BtnBirimEkle_Click(object? sender, EventArgs e)
        {
            try
            {
                Birim yeni = new Birim(txtBirimAdi.Text, txtKatBilgisi.Text);
                _db.BirimEkle(yeni);
                txtBirimAdi.Clear();
                txtKatBilgisi.Clear();
                TumListeleriYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnBirimSil_Click(object? sender, EventArgs e)
        {
            if (dgvBirimler.CurrentRow == null) return;
            try
            {
                int id = Convert.ToInt32(dgvBirimler.CurrentRow.Cells["BirimId"].Value);
                _db.BirimSil(id);
                TumListeleriYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bu birime kayıtlı cihaz bulunduğu için silinemedi.\n\n" + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnTeknisyenEkle_Click(object? sender, EventArgs e)
        {
            try
            {
                Teknisyen yeni = new Teknisyen(txtTeknisyenAd.Text, txtTeknisyenUzmanlik.Text);
                _db.TeknisyenEkle(yeni);
                txtTeknisyenAd.Clear();
                txtTeknisyenUzmanlik.Clear();
                TumListeleriYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnTeknisyenSil_Click(object? sender, EventArgs e)
        {
            if (dgvTeknisyenler.CurrentRow == null) return;
            try
            {
                int id = Convert.ToInt32(dgvTeknisyenler.CurrentRow.Cells["TeknisyenId"].Value);
                _db.TeknisyenSil(id);
                TumListeleriYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bu teknisyene bağlı arıza/bakım kaydı olduğu için silinemedi.\n\n" + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ==================== RAPORLAR ====================

        private void RaporlariYenile()
        {
            var ozet = _db.GenelOzetGetir();
            lblRaporOzet.Text =
                $"Toplam Cihaz: {ozet.toplamCihaz} (Hurda: {ozet.hurdaCihaz})   |   " +
                $"Açık Arıza: {ozet.acikAriza}   |   İşlemde: {ozet.islemdeAriza}   |   " +
                $"Çözülen/Teslim: {ozet.cozulenAriza}   |   Bakım: {ozet.toplamBakim}   |   " +
                $"Toplam Arıza Maliyeti: {ozet.toplamMaliyet:N2} TL";

            dgvRaporBirim.DataSource = _db.BirimBazliDagilimGetir();
            dgvRaporTur.DataSource = _db.TurBazliDagilimGetir();
            dgvRaporEnCokAriza.DataSource = _db.EnCokArizaYapanCihazlarGetir();
        }
    }
}