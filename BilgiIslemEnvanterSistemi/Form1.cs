using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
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

        // Modern Renk Paleti
        private static readonly Color RenkKoyuLacivert = Color.FromArgb(15, 23, 42);
        private static readonly Color RenkMenuArka = Color.FromArgb(30, 41, 59);
        private static readonly Color RenkMavi = Color.FromArgb(37, 99, 235);
        private static readonly Color RenkVurgu = Color.FromArgb(56, 189, 248);
        private static readonly Color RenkMor = Color.FromArgb(124, 58, 237);
        private static readonly Color RenkYesil = Color.FromArgb(16, 185, 129);
        private static readonly Color RenkExcel = Color.FromArgb(21, 128, 61);
        private static readonly Color RenkPdf = Color.FromArgb(185, 28, 28);
        private static readonly Color RenkTuruncu = Color.FromArgb(217, 119, 6);
        private static readonly Color RenkKirmizi = Color.FromArgb(220, 38, 38);
        private static readonly Color RenkZemin = Color.FromArgb(241, 245, 249);

        // Üst Menü ve Sayfa Panelleri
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
        private Label lblKpiCihaz = null!, lblKpiAktifAriza = null!, lblKpiCozulen = null!, lblKpiBakim = null!, lblKpiMaliyet = null!;
        private DataGridView dgvRaporBirim = null!, dgvRaporTur = null!, dgvRaporEnCokAriza = null!;

        public Form1()
        {
            InitializeComponent();
            ArayuzuOlustur();
            Load += Form1_Load;
        }

        private void ArayuzuOlustur()
        {
            Text = $"Bilgi İşlem Envanter Sistemi  —  {LoginForm.AktifKullaniciAd} ({LoginForm.AktifKullaniciRol})";
            Size = new Size(1320, 800);
            MinimumSize = new Size(1120, 680);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5f);
            BackColor = RenkZemin;

            // 1) En Üst Kurumsal Başlık & Aktif Kullanıcı Barı
            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = RenkKoyuLacivert,
                Padding = new Padding(14, 0, 14, 0)
            };

            Panel pnlSolMarka = new Panel
            {
                Dock = DockStyle.Left,
                Width = 430,
                BackColor = Color.Transparent
            };

            Label lblLogo = new Label
            {
                Text = "BT",
                Location = new Point(2, 11),
                Size = new Size(38, 38),
                BackColor = RenkMavi,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblAppBaslik = new Label
            {
                Text = "BİLGİ İŞLEM ENVANTER SİSTEMİ",
                Location = new Point(50, 10),
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11.5f, FontStyle.Bold)
            };

            Label lblAppAlt = new Label
            {
                Text = "Kurumsal Cihaz, Arıza, Bakım, Raporlama ve AI Analiz Platformu",
                Location = new Point(51, 32),
                AutoSize = true,
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Segoe UI", 8.2f)
            };

            pnlSolMarka.Controls.AddRange(new Control[] { lblLogo, lblAppBaslik, lblAppAlt });

            // Sağ Üst Aktif Kullanıcı Kartı + AI Key + Çıkış
            Panel pnlKullanici = new Panel
            {
                Dock = DockStyle.Right,
                Width = 465,
                BackColor = Color.Transparent
            };

            Label lblAvatar = new Label
            {
                Text = BasHarfleriGetir(LoginForm.AktifKullaniciAd),
                Location = new Point(8, 12),
                Size = new Size(36, 36),
                BackColor = Color.FromArgb(30, 64, 175),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblAktifKullanici = new Label
            {
                Text = $"{LoginForm.AktifKullaniciAd}  (@{LoginForm.AktifKullaniciAdi})",
                Location = new Point(52, 10),
                Size = new Size(218, 20),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                AutoEllipsis = true
            };

            Label lblAktifRol = new Label
            {
                Text = $"●  {LoginForm.AktifKullaniciRol}  •  Aktif Oturum",
                Location = new Point(52, 31),
                Size = new Size(218, 18),
                ForeColor = RenkVurgu,
                Font = new Font("Segoe UI", 8.2f, FontStyle.Bold)
            };

            Button btnAiKey = new Button
            {
                Text = "AI Key",
                Location = new Point(276, 14),
                Size = new Size(82, 32),
                BackColor = RenkMor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                TabStop = false
            };
            btnAiKey.FlatAppearance.BorderSize = 0;
            btnAiKey.Click += (s, e) => YapayZekaServisi.ApiAnahtariAyarlaDialog(this);

            Button btnCikis = new Button
            {
                Text = "Çıkış Yap",
                Location = new Point(366, 14),
                Size = new Size(88, 32),
                BackColor = Color.FromArgb(51, 65, 85),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                TabStop = false
            };
            btnCikis.FlatAppearance.BorderSize = 0;
            btnCikis.FlatAppearance.MouseOverBackColor = RenkKirmizi;
            btnCikis.Click += (s, e) =>
            {
                if (MessageBox.Show("Oturumu kapatıp giriş ekranına dönmek istiyor musunuz?",
                    "Oturumu Kapat", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Application.Restart();
                }
            };

            pnlKullanici.Controls.AddRange(new Control[] { lblAvatar, lblAktifKullanici, lblAktifRol, btnAiKey, btnCikis });

            pnlHeader.Controls.Add(pnlKullanici);
            pnlHeader.Controls.Add(pnlSolMarka);

            // 2) Üst Navigasyon Çubuğu (5 Sekme)
            TableLayoutPanel pnlUstMenu = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 46,
                ColumnCount = 5,
                RowCount = 1,
                BackColor = RenkMenuArka,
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
                    BackColor = RenkMenuArka
                };

                Panel pnlCizgi = new Panel
                {
                    Dock = DockStyle.Bottom,
                    Height = 3,
                    BackColor = Color.Transparent
                };

                Button btn = new Button
                {
                    Text = menuBasliklari[i],
                    Dock = DockStyle.Fill,
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = Color.FromArgb(203, 213, 225),
                    BackColor = RenkMenuArka,
                    Cursor = Cursors.Hand,
                    Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                    TabStop = false
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
                btn.Click += (s, e) => SekmeGec(secimIndex);

                pnlKutu.Controls.Add(btn);
                pnlKutu.Controls.Add(pnlCizgi);

                _menuButonlari[i] = btn;
                _altCizgiler[i] = pnlCizgi;

                pnlUstMenu.Controls.Add(pnlKutu, i, 0);
            }

            // 3) İçerik Alanı (5 Sayfa Paneli)
            Panel pnlIcerik = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = RenkZemin
            };

            for (int i = 0; i < 5; i++)
            {
                _sayfalar[i] = new Panel
                {
                    Dock = DockStyle.Fill,
                    Visible = (i == 0),
                    BackColor = RenkZemin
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
            Controls.Add(pnlHeader);

            SekmeGec(0);
        }

        private static string BasHarfleriGetir(string adSoyad)
        {
            if (string.IsNullOrWhiteSpace(adSoyad)) return "BT";
            string[] parcalar = adSoyad.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parcalar.Length == 1)
                return parcalar[0].Substring(0, Math.Min(2, parcalar[0].Length)).ToUpper();
            return (parcalar[0][0].ToString() + parcalar[^1][0].ToString()).ToUpper();
        }

        private static Button ModernButon(string metin, Point konum, Size boyut, Color arkaRenk, bool kalin = false)
        {
            var btn = new Button
            {
                Text = metin,
                Location = konum,
                Size = boyut,
                BackColor = arkaRenk,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9f, kalin ? FontStyle.Bold : FontStyle.Regular)
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void SekmeGec(int index)
        {
            for (int i = 0; i < 5; i++)
            {
                bool aktif = (i == index);
                _sayfalar[i].Visible = aktif;

                if (aktif)
                {
                    _menuButonlari[i].BackColor = RenkMavi;
                    _menuButonlari[i].ForeColor = Color.White;
                    _menuButonlari[i].Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                    _altCizgiler[i].BackColor = RenkVurgu;
                }
                else
                {
                    _menuButonlari[i].BackColor = RenkMenuArka;
                    _menuButonlari[i].ForeColor = Color.FromArgb(203, 213, 225);
                    _menuButonlari[i].Font = new Font("Segoe UI", 9.2f, FontStyle.Regular);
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

        // ==================== SEKME 1: CİHAZ YÖNETİMİ + KAMERA AI ====================

        private void CihazSekmesiniKur(Panel page)
        {
            TableLayoutPanel tlpDis = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(14),
                ColumnCount = 1,
                RowCount = 2
            };
            tlpDis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tlpDis.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            tlpDis.RowStyles.Add(new RowStyle(SizeType.Absolute, 70f));

            TableLayoutPanel tlpUst = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0)
            };
            tlpUst.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 356f));
            tlpUst.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tlpUst.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            GroupBox grp = new GroupBox
            {
                Text = "Cihaz Kayıt / Güncelleme",
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 12, 8),
                BackColor = Color.White,
                ForeColor = RenkKoyuLacivert,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };
            Panel pnlIc = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Font = new Font("Segoe UI", 9.2f, FontStyle.Regular) };

            Button btnKameraTani = ModernButon("📷 Kamera ile Parça Tanı (AI)", new Point(14, 8), new Size(304, 38), RenkMor, true);
            btnKameraTani.Click += BtnKameraParcaTani_Click;

            pnlIc.Controls.Add(new Label { Text = "Seri Numarası:", Location = new Point(14, 54), AutoSize = true });
            txtSeriNo = new TextBox { Location = new Point(14, 74), Width = 304, PlaceholderText = "Örn: SN-PC-010" };

            pnlIc.Controls.Add(new Label { Text = "Cihaz Adı:", Location = new Point(14, 106), AutoSize = true });
            txtAd = new TextBox { Location = new Point(14, 126), Width = 304, PlaceholderText = "Örn: Muhasebe Laptop" };

            pnlIc.Controls.Add(new Label { Text = "Cihaz Türü:", Location = new Point(14, 158), AutoSize = true });
            cmbTur = new ComboBox { Location = new Point(14, 178), Width = 304, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTur.Items.AddRange(new object[] { "Bilgisayar", "Yazici", "AgCihazi", "CevreBirimi" });
            cmbTur.SelectedIndex = 0;
            cmbTur.SelectedIndexChanged += (s, e) => OzellikEtiketiniGuncelle();

            lblOzellikBaslik = new Label { Text = "RAM / Disk Bilgisi:", Location = new Point(14, 210), AutoSize = true };
            txtOzellik = new TextBox { Location = new Point(14, 230), Width = 304, Text = "16 GB RAM / 512 GB SSD" };

            pnlIc.Controls.Add(new Label { Text = "Bulunduğu Birim:", Location = new Point(14, 262), AutoSize = true });
            cmbBirim = new ComboBox { Location = new Point(14, 282), Width = 304, DropDownStyle = ComboBoxStyle.DropDownList };

            pnlIc.Controls.Add(new Label { Text = "Alış Tarihi:", Location = new Point(14, 314), AutoSize = true });
            dtpAlisTarihi = new DateTimePicker { Location = new Point(14, 334), Width = 304, Format = DateTimePickerFormat.Short };

            pnlIc.Controls.Add(new Label { Text = "Alış Bedeli (TL):", Location = new Point(14, 366), AutoSize = true });
            nudAlisBedeli = new NumericUpDown { Location = new Point(14, 386), Width = 304, Maximum = 1000000, DecimalPlaces = 2, Value = 25000, Increment = 500 };

            Button btnEkle = ModernButon("Yeni Cihaz Ekle", new Point(14, 426), new Size(148, 35), RenkMavi, true);
            btnEkle.Click += BtnCihazEkle_Click;

            Button btnGuncelle = ModernButon("Seçiliyi Güncelle", new Point(170, 426), new Size(148, 35), RenkYesil, true);
            btnGuncelle.Click += BtnCihazGuncelle_Click;

            Button btnTemizle = ModernButon("Formu Temizle", new Point(14, 469), new Size(148, 33), Color.FromArgb(100, 116, 139));
            btnTemizle.Click += (s, e) => CihazFormunuTemizle();

            Button btnHurda = ModernButon("Hurdaya Ayır", new Point(170, 469), new Size(148, 33), RenkTuruncu);
            btnHurda.Click += BtnHurda_Click;

            Button btnSil = ModernButon("Seçili Cihazı Kalıcı Sil", new Point(14, 510), new Size(304, 33), RenkKirmizi, true);
            btnSil.Click += BtnCihazSil_Click;

            pnlIc.Controls.AddRange(new Control[]
            {
                btnKameraTani, txtSeriNo, txtAd, cmbTur, lblOzellikBaslik, txtOzellik, cmbBirim,
                dtpAlisTarihi, nudAlisBedeli, btnEkle, btnGuncelle, btnTemizle, btnHurda, btnSil
            });
            grp.Controls.Add(pnlIc);

            TableLayoutPanel tlpSag = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0, 0, 0, 8)
            };
            tlpSag.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tlpSag.RowStyles.Add(new RowStyle(SizeType.Absolute, 64f));
            tlpSag.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            Panel pnlFiltre = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(10, 4, 10, 4), Margin = new Padding(0, 0, 0, 8) };
            pnlFiltre.Controls.Add(new Label { Text = "Ara (Seri / Ad):", Location = new Point(10, 6), AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105) });
            txtArama = new TextBox { Location = new Point(10, 26), Width = 220, PlaceholderText = "Seri no veya cihaz adı..." };
            txtArama.TextChanged += (s, e) => CihazListesiniYenile();

            pnlFiltre.Controls.Add(new Label { Text = "Birim Filtresi:", Location = new Point(244, 6), AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105) });
            cmbFiltreBirim = new ComboBox { Location = new Point(244, 26), Width = 175, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbFiltreBirim.SelectedIndexChanged += (s, e) => CihazListesiniYenile();

            pnlFiltre.Controls.Add(new Label { Text = "Tür Filtresi:", Location = new Point(432, 6), AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105) });
            cmbFiltreTur = new ComboBox { Location = new Point(432, 26), Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbFiltreTur.Items.AddRange(new object[] { "Tümü", "Bilgisayar", "Yazici", "AgCihazi", "CevreBirimi" });
            cmbFiltreTur.SelectedIndex = 0;
            cmbFiltreTur.SelectedIndexChanged += (s, e) => CihazListesiniYenile();

            Button btnYenile = ModernButon("Filtreyi Sıfırla", new Point(586, 24), new Size(125, 29), Color.FromArgb(71, 85, 105));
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

            Panel pnlAltBilgi = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(0) };
            Panel pnlAltSerit = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = RenkMavi };
            lblOzetBilgi = new Label
            {
                Text = "Detayları, amortismanı ve toplam arıza maliyetini görmek için listeden bir cihaz seçin.",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(14, 0, 14, 0),
                BackColor = Color.White,
                ForeColor = RenkKoyuLacivert,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };
            pnlAltBilgi.Controls.Add(lblOzetBilgi);
            pnlAltBilgi.Controls.Add(pnlAltSerit);

            tlpDis.Controls.Add(tlpUst, 0, 0);
            tlpDis.Controls.Add(pnlAltBilgi, 0, 1);
            page.Controls.Add(tlpDis);
        }

        // ==================== SEKME 2: ARIZA TAKİP + AI ANALİZ ====================

        private void ArizaSekmesiniKur(Panel page)
        {
            TableLayoutPanel tlp = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(14),
                ColumnCount = 2,
                RowCount = 1
            };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 382f));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            GroupBox grp = new GroupBox
            {
                Text = "Arıza Kaydı / Müdahale / Teslim",
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 12, 0),
                BackColor = Color.White,
                ForeColor = RenkKoyuLacivert,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };
            Panel pnlIc = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Font = new Font("Segoe UI", 9.2f, FontStyle.Regular) };

            pnlIc.Controls.Add(new Label { Text = "Arızalı Cihaz:", Location = new Point(14, 8), AutoSize = true });
            cmbArizaCihaz = new ComboBox { Location = new Point(14, 28), Width = 324, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbArizaCihaz.SelectedIndexChanged += (s, e) => ArizaCihazOzetiniGoster();

            lblArizaCihazBilgi = new Label
            {
                Location = new Point(14, 58),
                Size = new Size(324, 72),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(241, 245, 249),
                Padding = new Padding(6),
                Font = new Font("Segoe UI", 8.5f)
            };

            pnlIc.Controls.Add(new Label { Text = "Atanan Teknisyen:", Location = new Point(14, 136), AutoSize = true });
            cmbArizaTeknisyen = new ComboBox { Location = new Point(14, 156), Width = 324, DropDownStyle = ComboBoxStyle.DropDownList };

            pnlIc.Controls.Add(new Label { Text = "Arıza Açıklaması (Kullanıcı Bildirimi):", Location = new Point(14, 188), AutoSize = true });
            txtArizaAciklama = new TextBox { Location = new Point(14, 208), Size = new Size(324, 52), Multiline = true, PlaceholderText = "Örn: Muhasebe uygulaması açılmıyor..." };

            pnlIc.Controls.Add(new Label { Text = "Arıza Durumu:", Location = new Point(14, 268), AutoSize = true });
            cmbArizaDurum = new ComboBox { Location = new Point(14, 288), Width = 156, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbArizaDurum.Items.AddRange(new object[] { "Acik", "Islemde", "Cozuldu", "Kapali" });
            cmbArizaDurum.SelectedIndex = 0;

            pnlIc.Controls.Add(new Label { Text = "Maliyet (TL):", Location = new Point(182, 268), AutoSize = true });
            nudArizaMaliyet = new NumericUpDown { Location = new Point(182, 288), Width = 156, Maximum = 500000, DecimalPlaces = 2, Increment = 100 };

            pnlIc.Controls.Add(new Label { Text = "Teslim Alan Kişi (Geri Teslim İçin):", Location = new Point(14, 322), AutoSize = true });
            txtTeslimAlan = new TextBox { Location = new Point(14, 342), Width = 324, PlaceholderText = "Örn: Mehmet Yılmaz (Muhasebe)" };

            pnlIc.Controls.Add(new Label { Text = "Çözüm / Yapılan İşlem Notu:", Location = new Point(14, 374), AutoSize = true });
            txtCozumNotu = new TextBox { Location = new Point(14, 394), Size = new Size(324, 50), Multiline = true, PlaceholderText = "Örn: Uygulama yeniden kuruldu, test edilip teslim edildi." };

            Button btnArizaEkle = ModernButon("Yeni Arıza Aç", new Point(14, 454), new Size(158, 35), RenkMavi, true);
            btnArizaEkle.Click += BtnArizaEkle_Click;

            Button btnArizaGuncelle = ModernButon("Durumu Güncelle", new Point(180, 454), new Size(158, 35), RenkTuruncu, true);
            btnArizaGuncelle.Click += BtnArizaGuncelle_Click;

            Button btnTeslimEt = ModernButon("✔ Çözüldü && Cihazı Teslim Et", new Point(14, 497), new Size(324, 38), RenkYesil, true);
            btnTeslimEt.Click += BtnArizaTeslimEt_Click;

            Button btnArizaSil = ModernButon("Seçili Arızayı Sil", new Point(14, 543), new Size(324, 30), RenkKirmizi);
            btnArizaSil.Click += BtnArizaSil_Click;

            lblArizaMaliyetOzet = new Label
            {
                Location = new Point(14, 581),
                Size = new Size(324, 60),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(255, 251, 235),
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
            tlpSag.RowStyles.Add(new RowStyle(SizeType.Absolute, 44f));
            tlpSag.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            tlpSag.RowStyles.Add(new RowStyle(SizeType.Absolute, 44f));
            tlpSag.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

            Panel pnlFiltre = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(0, 0, 0, 6), Padding = new Padding(8, 4, 8, 4) };
            pnlFiltre.Controls.Add(new Label { Text = "Arıza Listesi:", Location = new Point(10, 10), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = RenkKoyuLacivert });
            cmbArizaFiltre = new ComboBox { Location = new Point(112, 7), Width = 185, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbArizaFiltre.Items.AddRange(new object[] { "Aktif (Açık / İşlemde)", "Tümü", "Acik", "Islemde", "Cozuldu", "Kapali" });
            cmbArizaFiltre.SelectedIndex = 0;
            cmbArizaFiltre.SelectedIndexChanged += (s, e) => ArizaListesiniYenile();

            Label lblRenk = new Label
            {
                Text = "● Açık   ● İşlemde   ● Teslim",
                Location = new Point(308, 10),
                AutoSize = true,
                ForeColor = Color.FromArgb(100, 116, 139)
            };

            Button btnAiAnaliz = ModernButon("✨ AI ile Arıza Analizi", Point.Empty, new Size(195, 30), RenkMor, true);
            btnAiAnaliz.Dock = DockStyle.Right;
            btnAiAnaliz.Click += BtnAiArizaAnaliz_Click;

            pnlFiltre.Controls.AddRange(new Control[] { cmbArizaFiltre, lblRenk, btnAiAnaliz });

            dgvArizalar = StandartTabloOlustur();
            dgvArizalar.SelectionChanged += DgvArizalar_SelectionChanged;
            dgvArizalar.DataBindingComplete += DgvArizalar_DataBindingComplete;

            Panel pnlGecmisBaslik = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(0, 10, 0, 6) };
            pnlGecmisBaslik.Controls.Add(new Label
            {
                Text = "Teslim Geçmişi (Geri Verilen Cihazlar Arşivi):",
                Location = new Point(10, 9),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = RenkExcel
            });
            txtTeslimArama = new TextBox
            {
                Location = new Point(345, 6),
                Width = 260,
                PlaceholderText = "Seri No, cihaz veya teslim alan ara..."
            };
            txtTeslimArama.TextChanged += (s, e) => TeslimGecmisiniYenile();
            pnlGecmisBaslik.Controls.Add(txtTeslimArama);

            dgvTeslimGecmisi = StandartTabloOlustur();
            dgvTeslimGecmisi.DataBindingComplete += (s, e) =>
            {
                foreach (DataGridViewRow row in dgvTeslimGecmisi.Rows)
                    row.DefaultCellStyle.BackColor = Color.FromArgb(240, 253, 244);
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
                Padding = new Padding(14),
                ColumnCount = 2,
                RowCount = 1
            };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 354f));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            Panel pnlSol = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Margin = new Padding(0, 0, 12, 0) };

            GroupBox grp = new GroupBox
            {
                Text = "Yeni Bakım Kaydı Ekle",
                Location = new Point(0, 0),
                Size = new Size(336, 330),
                BackColor = Color.White,
                ForeColor = RenkKoyuLacivert,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };
            Panel pnlForm = new Panel { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.2f, FontStyle.Regular) };

            pnlForm.Controls.Add(new Label { Text = "Cihaz:", Location = new Point(14, 10), AutoSize = true });
            cmbBakimCihaz = new ComboBox { Location = new Point(14, 30), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };

            pnlForm.Controls.Add(new Label { Text = "Bakımı Yapan Teknisyen:", Location = new Point(14, 66), AutoSize = true });
            cmbBakimTeknisyen = new ComboBox { Location = new Point(14, 86), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };

            pnlForm.Controls.Add(new Label { Text = "Bakım Tarihi:", Location = new Point(14, 122), AutoSize = true });
            dtpBakimTarihi = new DateTimePicker { Location = new Point(14, 142), Width = 300, Format = DateTimePickerFormat.Short };

            pnlForm.Controls.Add(new Label { Text = "Yapılan İşlem / Notlar:", Location = new Point(14, 178), AutoSize = true });
            txtBakimNot = new TextBox { Location = new Point(14, 198), Size = new Size(300, 52), Multiline = true, PlaceholderText = "Örn: Fan temizlendi, termal macun yenilendi." };

            Button btnBakimEkle = ModernButon("Bakım Kaydını Kaydet", new Point(14, 260), new Size(300, 36), RenkMavi, true);
            btnBakimEkle.Click += BtnBakimEkle_Click;

            pnlForm.Controls.AddRange(new Control[] { cmbBakimCihaz, cmbBakimTeknisyen, dtpBakimTarihi, txtBakimNot, btnBakimEkle });
            grp.Controls.Add(pnlForm);

            Label lblBilgiRenk = new Label
            {
                Text = "Renk Göstergesi:\n• Kırmızı satır: Bakım tarihi geçmiş (GECİKMİŞ)\n• Sarı satır: 30 gün içinde bakımı yaklaşıyor\n• Beyaz satır: Bakım takvimi güncel",
                Location = new Point(0, 344),
                Size = new Size(336, 102),
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(10),
                BackColor = Color.White,
                ForeColor = RenkKoyuLacivert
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

            Label lblGecikenBaslik = new Label { Text = "Bakım Zamanı Gelen ve Geciken Cihazlar:", AutoSize = true, Font = new Font("Segoe UI", 9.8f, FontStyle.Bold), ForeColor = RenkKoyuLacivert, Margin = new Padding(0, 0, 0, 6) };
            dgvGecikenBakimlar = StandartTabloOlustur();
            dgvGecikenBakimlar.DataBindingComplete += DgvGecikenBakimlar_DataBindingComplete;

            Label lblGecmisBaslik = new Label { Text = "Tamamlanan Bakım Geçmişi:", AutoSize = true, Font = new Font("Segoe UI", 9.8f, FontStyle.Bold), ForeColor = RenkKoyuLacivert, Margin = new Padding(0, 12, 0, 6) };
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
                Padding = new Padding(14),
                ColumnCount = 2,
                RowCount = 1
            };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            GroupBox grpBirim = new GroupBox
            {
                Text = "Birim Yönetimi",
                Dock = DockStyle.Fill,
                Padding = new Padding(10),
                Margin = new Padding(0, 0, 8, 0),
                BackColor = Color.White,
                ForeColor = RenkKoyuLacivert,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };
            TableLayoutPanel tlpBirim = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Font = new Font("Segoe UI", 9.2f, FontStyle.Regular) };
            tlpBirim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tlpBirim.RowStyles.Add(new RowStyle(SizeType.Absolute, 104f));
            tlpBirim.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            Panel pnlBirimUst = new Panel { Dock = DockStyle.Fill };
            pnlBirimUst.Controls.Add(new Label { Text = "Birim Adı:", Location = new Point(4, 6), AutoSize = true });
            txtBirimAdi = new TextBox { Location = new Point(4, 26), Width = 220 };
            pnlBirimUst.Controls.Add(new Label { Text = "Kat Bilgisi:", Location = new Point(236, 6), AutoSize = true });
            txtKatBilgisi = new TextBox { Location = new Point(236, 26), Width = 140, PlaceholderText = "Örn: 3. Kat" };
            Button btnBirimEkle = ModernButon("Ekle", new Point(388, 24), new Size(105, 29), RenkMavi, true);
            btnBirimEkle.Click += BtnBirimEkle_Click;
            Button btnBirimSil = ModernButon("Seçili Birimi Sil", new Point(4, 64), new Size(150, 30), RenkKirmizi);
            btnBirimSil.Click += BtnBirimSil_Click;
            pnlBirimUst.Controls.AddRange(new Control[] { txtBirimAdi, txtKatBilgisi, btnBirimEkle, btnBirimSil });

            dgvBirimler = StandartTabloOlustur();
            tlpBirim.Controls.Add(pnlBirimUst, 0, 0);
            tlpBirim.Controls.Add(dgvBirimler, 0, 1);
            grpBirim.Controls.Add(tlpBirim);

            GroupBox grpTek = new GroupBox
            {
                Text = "Teknisyen Yönetimi",
                Dock = DockStyle.Fill,
                Padding = new Padding(10),
                Margin = new Padding(8, 0, 0, 0),
                BackColor = Color.White,
                ForeColor = RenkKoyuLacivert,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };
            TableLayoutPanel tlpTek = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Font = new Font("Segoe UI", 9.2f, FontStyle.Regular) };
            tlpTek.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tlpTek.RowStyles.Add(new RowStyle(SizeType.Absolute, 104f));
            tlpTek.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            Panel pnlTekUst = new Panel { Dock = DockStyle.Fill };
            pnlTekUst.Controls.Add(new Label { Text = "Ad Soyad:", Location = new Point(4, 6), AutoSize = true });
            txtTeknisyenAd = new TextBox { Location = new Point(4, 26), Width = 200 };
            pnlTekUst.Controls.Add(new Label { Text = "Uzmanlık:", Location = new Point(216, 6), AutoSize = true });
            txtTeknisyenUzmanlik = new TextBox { Location = new Point(216, 26), Width = 175, PlaceholderText = "Örn: Sistem / Ağ" };
            Button btnTekEkle = ModernButon("Ekle", new Point(402, 24), new Size(105, 29), RenkMavi, true);
            btnTekEkle.Click += BtnTeknisyenEkle_Click;
            Button btnTekSil = ModernButon("Seçili Teknisyeni Sil", new Point(4, 64), new Size(165, 30), RenkKirmizi);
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

        // ==================== SEKME 5: ÖZET & RAPORLAR (PDF & EXCEL) ====================

        private void RaporSekmesiniKur(Panel page)
        {
            TableLayoutPanel tlpAna = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(14),
                ColumnCount = 1,
                RowCount = 4
            };
            tlpAna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tlpAna.RowStyles.Add(new RowStyle(SizeType.Absolute, 52f));
            tlpAna.RowStyles.Add(new RowStyle(SizeType.Absolute, 88f));
            tlpAna.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            tlpAna.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

            Panel pnlAksiyon = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 0, 10),
                Padding = new Padding(12, 6, 12, 6)
            };

            Label lblRaporBaslik = new Label
            {
                Text = "Özet Raporlar ve Dışa Aktarım",
                Dock = DockStyle.Left,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 11.5f, FontStyle.Bold),
                ForeColor = RenkKoyuLacivert
            };

            FlowLayoutPanel flpButonlar = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Padding = new Padding(0, 1, 0, 0)
            };

            Button btnPdfIndir = ModernButon("PDF Olarak İndir", Point.Empty, new Size(155, 34), RenkPdf, true);
            btnPdfIndir.Margin = new Padding(8, 0, 0, 0);
            btnPdfIndir.Click += BtnPdfIndir_Click;

            Button btnExcelIndir = ModernButon("Excel Olarak İndir", Point.Empty, new Size(160, 34), RenkExcel, true);
            btnExcelIndir.Margin = new Padding(8, 0, 0, 0);
            btnExcelIndir.Click += BtnExcelIndir_Click;

            Button btnRaporYenile = ModernButon("Raporları Yenile", Point.Empty, new Size(135, 34), RenkMavi, true);
            btnRaporYenile.Margin = new Padding(0);
            btnRaporYenile.Click += (s, e) => RaporlariYenile();

            flpButonlar.Controls.Add(btnPdfIndir);
            flpButonlar.Controls.Add(btnExcelIndir);
            flpButonlar.Controls.Add(btnRaporYenile);

            pnlAksiyon.Controls.Add(lblRaporBaslik);
            pnlAksiyon.Controls.Add(flpButonlar);

            TableLayoutPanel tlpKpi = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 5,
                RowCount = 1,
                Margin = new Padding(0, 0, 0, 10)
            };
            tlpKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            for (int i = 0; i < 5; i++)
                tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20f));

            tlpKpi.Controls.Add(KpiKartiOlustur("TOPLAM CİHAZ (HURDA)", RenkMavi, out lblKpiCihaz, new Padding(0, 0, 8, 0)), 0, 0);
            tlpKpi.Controls.Add(KpiKartiOlustur("AKTİF ARIZA (AÇIK / İŞLEMDE)", RenkKirmizi, out lblKpiAktifAriza, new Padding(4, 0, 4, 0)), 1, 0);
            tlpKpi.Controls.Add(KpiKartiOlustur("ÇÖZÜLEN / TESLİM EDİLEN", RenkYesil, out lblKpiCozulen, new Padding(4, 0, 4, 0)), 2, 0);
            tlpKpi.Controls.Add(KpiKartiOlustur("TOPLAM BAKIM KAYDI", RenkMor, out lblKpiBakim, new Padding(4, 0, 4, 0)), 3, 0);
            tlpKpi.Controls.Add(KpiKartiOlustur("TOPLAM ARIZA MALİYETİ", RenkKoyuLacivert, out lblKpiMaliyet, new Padding(8, 0, 0, 0)), 4, 0);

            TableLayoutPanel tlpOrta = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0, 0, 0, 10) };
            tlpOrta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tlpOrta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tlpOrta.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            dgvRaporBirim = StandartTabloOlustur();
            dgvRaporTur = StandartTabloOlustur();
            dgvRaporEnCokAriza = StandartTabloOlustur();

            tlpOrta.Controls.Add(BaslikliTabloOlustur("Birim Bazlı Envanter Dağılımı:", dgvRaporBirim, new Padding(0, 0, 8, 0)), 0, 0);
            tlpOrta.Controls.Add(BaslikliTabloOlustur("Tür Bazlı Envanter Dağılımı:", dgvRaporTur, new Padding(8, 0, 0, 0)), 1, 0);

            tlpAna.Controls.Add(pnlAksiyon, 0, 0);
            tlpAna.Controls.Add(tlpKpi, 0, 1);
            tlpAna.Controls.Add(tlpOrta, 0, 2);
            tlpAna.Controls.Add(BaslikliTabloOlustur("En Çok Arıza Yapan Cihazlar ve Toplam Maliyetleri:", dgvRaporEnCokAriza, new Padding(0)), 0, 3);

            page.Controls.Add(tlpAna);
        }

        private Panel KpiKartiOlustur(string baslik, Color vurguRengi, out Label lblDeger, Padding margin)
        {
            Panel kart = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = margin };
            Panel serit = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = vurguRengi };

            Label lblBaslik = new Label
            {
                Text = baslik,
                Location = new Point(14, 12),
                AutoSize = true,
                ForeColor = Color.FromArgb(100, 116, 139),
                Font = new Font("Segoe UI", 8f, FontStyle.Bold)
            };

            lblDeger = new Label
            {
                Text = "0",
                Location = new Point(14, 34),
                AutoSize = true,
                ForeColor = RenkKoyuLacivert,
                Font = new Font("Segoe UI", 15f, FontStyle.Bold)
            };

            kart.Controls.Add(lblDeger);
            kart.Controls.Add(lblBaslik);
            kart.Controls.Add(serit);
            return kart;
        }

        private TableLayoutPanel BaslikliTabloOlustur(string baslik, DataGridView dgv, Padding margin)
        {
            TableLayoutPanel tlp = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Margin = margin };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tlp.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            Label lbl = new Label { Text = baslik, AutoSize = true, Font = new Font("Segoe UI", 9.8f, FontStyle.Bold), ForeColor = RenkKoyuLacivert, Margin = new Padding(0, 0, 0, 5) };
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
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Color.FromArgb(226, 232, 240),
                EnableHeadersVisualStyles = false,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                ColumnHeadersHeight = 36,
                Margin = new Padding(0)
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(226, 232, 240);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = RenkKoyuLacivert;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.2f, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(226, 232, 240);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgv.DefaultCellStyle.SelectionForeColor = RenkKoyuLacivert;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgv.RowTemplate.Height = 30;
            return dgv;
        }

        // ==================== YAPAY ZEKA OLAYLARI ====================

        private void BtnKameraParcaTani_Click(object? sender, EventArgs e)
        {
            using var frm = new KameraParcaTanimaForm();
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                TumListeleriYenile();
                CihazListesiniYenile();
                SekmeGec(0);
            }
        }

        private void BtnAiArizaAnaliz_Click(object? sender, EventArgs e)
        {
            string aciklama = txtArizaAciklama.Text.Trim();
            if (string.IsNullOrWhiteSpace(aciklama))
            {
                MessageBox.Show("Analiz yapmak için tablodan bir arıza seçin veya sol tarafa arıza açıklaması yazın.",
                    "Arıza Bilgisi Eksik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string cihazBilgi = cmbArizaCihaz.Text;
            if (!string.IsNullOrWhiteSpace(lblArizaCihazBilgi.Text))
                cihazBilgi += "  (" + lblArizaCihazBilgi.Text.Replace("\n", " | ") + ")";

            using var frm = new AiArizaAnalizForm(cihazBilgi, aciklama);
            if (frm.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(frm.SecilenCozumNotu))
            {
                txtCozumNotu.Text = frm.SecilenCozumNotu;
                MessageBox.Show("Yapay zeka çözüm özeti 'Çözüm Notu' alanına aktarıldı.", "Aktarıldı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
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
            else if (tur == "CevreBirimi")
            {
                lblOzellikBaslik.Text = "Bağlantı / Özellik Bilgisi:";
                if (!_seciliCihazId.HasValue) txtOzellik.Text = "USB / Kablosuz";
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
            if (tur == "CevreBirimi")
            {
                return new CevreBirimi
                {
                    SeriNo = txtSeriNo.Text,
                    Ad = txtAd.Text,
                    BirimId = birimId,
                    AlisTarihi = dtpAlisTarihi.Value,
                    AlisBedeli = nudAlisBedeli.Value,
                    OzellikBilgisi = txtOzellik.Text,
                    BaglantiTipi = string.IsNullOrWhiteSpace(txtOzellik.Text) ? "USB / Kablosuz" : txtOzellik.Text
                };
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
                hurdaCihaz.HurdayaAyir($"Hurdaya ayıran: {LoginForm.AktifKullaniciAd}");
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
                "CevreBirimi" => new CevreBirimi(),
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
                    row.DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226);
                else if (durum == "Islemde")
                    row.DefaultCellStyle.BackColor = Color.FromArgb(254, 249, 195);
                else if (durum == "Cozuldu" || durum == "Kapali")
                    row.DefaultCellStyle.BackColor = Color.FromArgb(220, 252, 231);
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
                    row.DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226);
                else if (kalanGun <= 30)
                    row.DefaultCellStyle.BackColor = Color.FromArgb(254, 249, 195);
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

        // ==================== RAPORLAR & PDF / EXCEL ÇIKTI ====================

        private void RaporlariYenile()
        {
            var ozet = _db.GenelOzetGetir();
            lblKpiCihaz.Text = $"{ozet.toplamCihaz} ({ozet.hurdaCihaz})";
            lblKpiAktifAriza.Text = $"{ozet.acikAriza} / {ozet.islemdeAriza}";
            lblKpiCozulen.Text = ozet.cozulenAriza.ToString();
            lblKpiBakim.Text = ozet.toplamBakim.ToString();
            lblKpiMaliyet.Text = $"{ozet.toplamMaliyet:N2} TL";

            dgvRaporBirim.DataSource = _db.BirimBazliDagilimGetir();
            dgvRaporTur.DataSource = _db.TurBazliDagilimGetir();
            dgvRaporEnCokAriza.DataSource = _db.EnCokArizaYapanCihazlarGetir();
        }

        private void BtnExcelIndir_Click(object? sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                Title = "Özet Raporu Excel Olarak Kaydet",
                Filter = "Excel Dosyası (*.xlsx)|*.xlsx",
                FileName = $"Envanter_Ozet_Raporu_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                var ozet = _db.GenelOzetGetir();
                DataTable birim = _db.BirimBazliDagilimGetir();
                DataTable tur = _db.TurBazliDagilimGetir();
                DataTable ariza = _db.EnCokArizaYapanCihazlarGetir();

                RaporDisaAktarici.ExcelOlarakKaydet(sfd.FileName, ozet, birim, tur, ariza);

                if (MessageBox.Show("Excel raporu başarıyla oluşturuldu!\nDosyayı şimdi açmak ister misiniz?",
                    "Excel Hazır", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    Process.Start(new ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Excel oluşturulurken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnPdfIndir_Click(object? sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                Title = "Özet Raporu PDF Olarak Kaydet",
                Filter = "PDF Dosyası (*.pdf)|*.pdf",
                FileName = $"Envanter_Ozet_Raporu_{DateTime.Now:yyyyMMdd_HHmm}.pdf"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                var ozet = _db.GenelOzetGetir();
                DataTable birim = _db.BirimBazliDagilimGetir();
                DataTable tur = _db.TurBazliDagilimGetir();
                DataTable ariza = _db.EnCokArizaYapanCihazlarGetir();

                RaporDisaAktarici.PdfOlarakKaydet(sfd.FileName, ozet, birim, tur, ariza);

                if (MessageBox.Show("PDF raporu başarıyla oluşturuldu!\nDosyayı şimdi açmak ister misiniz?",
                    "PDF Hazır", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    Process.Start(new ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("PDF oluşturulurken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}