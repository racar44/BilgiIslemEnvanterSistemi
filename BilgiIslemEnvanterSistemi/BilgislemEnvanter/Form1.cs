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

        private TabControl tabAna = null!;

        // Sekme 1: Cihaz Yönetimi
        private DataGridView dgvCihazlar = null!;
        private TextBox txtSeriNo = null!, txtAd = null!, txtOzellik = null!, txtArama = null!;
        private ComboBox cmbTur = null!, cmbBirim = null!, cmbFiltreBirim = null!, cmbFiltreTur = null!;
        private DateTimePicker dtpAlisTarihi = null!;
        private NumericUpDown nudAlisBedeli = null!;
        private Label lblOzellikBaslik = null!, lblOzetBilgi = null!;

        // Sekme 2: Arıza Takip & Maliyet
        private DataGridView dgvArizalar = null!;
        private ComboBox cmbArizaCihaz = null!, cmbArizaTeknisyen = null!, cmbArizaDurum = null!, cmbArizaFiltre = null!;
        private TextBox txtArizaAciklama = null!;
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
            Size = new Size(1180, 700);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5f);

            tabAna = new TabControl { Dock = DockStyle.Fill };

            TabPage tpCihaz = new TabPage("1. Envanter (Cihazlar)");
            TabPage tpAriza = new TabPage("2. Arıza Takip & Maliyet");
            TabPage tpBakim = new TabPage("3. Bakım & Gecikenler");
            TabPage tpTanim = new TabPage("4. Birim & Teknisyen");
            TabPage tpRapor = new TabPage("5. Özet & Raporlar");

            CihazSekmesiniKur(tpCihaz);
            ArizaSekmesiniKur(tpAriza);
            BakimSekmesiniKur(tpBakim);
            TanimSekmesiniKur(tpTanim);
            RaporSekmesiniKur(tpRapor);

            tabAna.TabPages.AddRange(new[] { tpCihaz, tpAriza, tpBakim, tpTanim, tpRapor });
            tabAna.SelectedIndexChanged += (s, e) =>
            {
                if (tabAna.SelectedIndex == 2) BakimVerileriniYenile();
                else if (tabAna.SelectedIndex == 4) RaporlariYenile();
            };

            Controls.Add(tabAna);
        }

        // ==================== SEKME 1: CİHAZ YÖNETİMİ ====================

        private void CihazSekmesiniKur(TabPage page)
        {
            GroupBox grp = new GroupBox { Text = "Cihaz Kayıt / Güncelleme", Location = new Point(12, 12), Size = new Size(320, 520) };

            grp.Controls.Add(new Label { Text = "Seri Numarası:", Location = new Point(15, 28), AutoSize = true });
            txtSeriNo = new TextBox { Location = new Point(15, 48), Width = 285, PlaceholderText = "Örn: SN-PC-010" };

            grp.Controls.Add(new Label { Text = "Cihaz Adı:", Location = new Point(15, 80), AutoSize = true });
            txtAd = new TextBox { Location = new Point(15, 100), Width = 285, PlaceholderText = "Örn: Muhasebe Laptop" };

            grp.Controls.Add(new Label { Text = "Cihaz Türü:", Location = new Point(15, 132), AutoSize = true });
            cmbTur = new ComboBox { Location = new Point(15, 152), Width = 285, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTur.Items.AddRange(new object[] { "Bilgisayar", "Yazici", "AgCihazi" });
            cmbTur.SelectedIndex = 0;
            cmbTur.SelectedIndexChanged += (s, e) => OzellikEtiketiniGuncelle();

            lblOzellikBaslik = new Label { Text = "RAM / Disk Bilgisi:", Location = new Point(15, 184), AutoSize = true };
            txtOzellik = new TextBox { Location = new Point(15, 204), Width = 285, Text = "16 GB RAM / 512 GB SSD" };

            grp.Controls.Add(new Label { Text = "Bulunduğu Birim:", Location = new Point(15, 236), AutoSize = true });
            cmbBirim = new ComboBox { Location = new Point(15, 256), Width = 285, DropDownStyle = ComboBoxStyle.DropDownList };

            grp.Controls.Add(new Label { Text = "Alış Tarihi:", Location = new Point(15, 288), AutoSize = true });
            dtpAlisTarihi = new DateTimePicker { Location = new Point(15, 308), Width = 285, Format = DateTimePickerFormat.Short };

            grp.Controls.Add(new Label { Text = "Alış Bedeli (TL):", Location = new Point(15, 340), AutoSize = true });
            nudAlisBedeli = new NumericUpDown { Location = new Point(15, 360), Width = 285, Maximum = 1000000, DecimalPlaces = 2, Value = 25000, Increment = 500 };

            Button btnEkle = new Button { Text = "Yeni Cihaz Ekle", Location = new Point(15, 400), Size = new Size(138, 34), BackColor = Color.FromArgb(30, 115, 190), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnEkle.Click += BtnCihazEkle_Click;

            Button btnGuncelle = new Button { Text = "Seçiliyi Güncelle", Location = new Point(162, 400), Size = new Size(138, 34), BackColor = Color.FromArgb(40, 145, 90), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnGuncelle.Click += BtnCihazGuncelle_Click;

            Button btnTemizle = new Button { Text = "Formu Temizle", Location = new Point(15, 444), Size = new Size(138, 32) };
            btnTemizle.Click += (s, e) => CihazFormunuTemizle();

            Button btnHurda = new Button { Text = "Hurdaya Ayır (Log)", Location = new Point(162, 444), Size = new Size(138, 32), BackColor = Color.FromArgb(190, 120, 20), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnHurda.Click += BtnHurda_Click;

            Button btnSil = new Button { Text = "Seçili Cihazı Kalıcı Sil", Location = new Point(15, 482), Size = new Size(285, 28), BackColor = Color.FromArgb(195, 55, 55), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSil.Click += BtnCihazSil_Click;

            grp.Controls.AddRange(new Control[]
            {
                txtSeriNo, txtAd, cmbTur, lblOzellikBaslik, txtOzellik, cmbBirim,
                dtpAlisTarihi, nudAlisBedeli, btnEkle, btnGuncelle, btnTemizle, btnHurda, btnSil
            });

            // Filtre satırı
            page.Controls.Add(new Label { Text = "Ara (Seri / Ad):", Location = new Point(348, 16), AutoSize = true });
            txtArama = new TextBox { Location = new Point(348, 36), Width = 230 };
            txtArama.TextChanged += (s, e) => CihazListesiniYenile();

            page.Controls.Add(new Label { Text = "Birim Filtresi:", Location = new Point(590, 16), AutoSize = true });
            cmbFiltreBirim = new ComboBox { Location = new Point(590, 36), Width = 175, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbFiltreBirim.SelectedIndexChanged += (s, e) => CihazListesiniYenile();

            page.Controls.Add(new Label { Text = "Tür Filtresi:", Location = new Point(777, 16), AutoSize = true });
            cmbFiltreTur = new ComboBox { Location = new Point(777, 36), Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbFiltreTur.Items.AddRange(new object[] { "Tümü", "Bilgisayar", "Yazici", "AgCihazi" });
            cmbFiltreTur.SelectedIndex = 0;
            cmbFiltreTur.SelectedIndexChanged += (s, e) => CihazListesiniYenile();

            Button btnYenile = new Button { Text = "Filtreyi Sıfırla", Location = new Point(930, 34), Size = new Size(205, 28) };
            btnYenile.Click += (s, e) =>
            {
                txtArama.Clear();
                if (cmbFiltreBirim.Items.Count > 0) cmbFiltreBirim.SelectedIndex = 0;
                cmbFiltreTur.SelectedIndex = 0;
                CihazListesiniYenile();
            };

            dgvCihazlar = StandartTabloOlustur(new Point(348, 74), new Size(787, 458));
            dgvCihazlar.SelectionChanged += DgvCihazlar_SelectionChanged;

            lblOzetBilgi = new Label
            {
                Text = "Detayları, amortismanı ve toplam arıza maliyetini görmek için listeden bir cihaz seçin.",
                Location = new Point(12, 542),
                Size = new Size(1123, 70),
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 10, 0),
                BackColor = Color.FromArgb(245, 247, 250)
            };

            page.Controls.AddRange(new Control[] { grp, txtArama, cmbFiltreBirim, cmbFiltreTur, btnYenile, dgvCihazlar, lblOzetBilgi });
        }

        // ==================== SEKME 2: ARIZA TAKİP & MALİYET ====================

        private void ArizaSekmesiniKur(TabPage page)
        {
            GroupBox grp = new GroupBox { Text = "Arıza Kaydı / Durum Güncelleme", Location = new Point(12, 12), Size = new Size(340, 520) };

            grp.Controls.Add(new Label { Text = "Arızalı Cihaz:", Location = new Point(15, 28), AutoSize = true });
            cmbArizaCihaz = new ComboBox { Location = new Point(15, 48), Width = 305, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbArizaCihaz.SelectedIndexChanged += (s, e) => ArizaCihazOzetiniGoster();

            lblArizaCihazBilgi = new Label
            {
                Location = new Point(15, 80),
                Size = new Size(305, 58),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(245, 248, 252),
                Padding = new Padding(6),
                Font = new Font("Segoe UI", 8.5f)
            };

            grp.Controls.Add(new Label { Text = "Atanan Teknisyen:", Location = new Point(15, 148), AutoSize = true });
            cmbArizaTeknisyen = new ComboBox { Location = new Point(15, 168), Width = 305, DropDownStyle = ComboBoxStyle.DropDownList };

            grp.Controls.Add(new Label { Text = "Arıza Açıklaması:", Location = new Point(15, 202), AutoSize = true });
            txtArizaAciklama = new TextBox { Location = new Point(15, 222), Size = new Size(305, 72), Multiline = true, PlaceholderText = "Arıza detayını yazın..." };

            grp.Controls.Add(new Label { Text = "Arıza Durumu:", Location = new Point(15, 304), AutoSize = true });
            cmbArizaDurum = new ComboBox { Location = new Point(15, 324), Width = 145, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbArizaDurum.Items.AddRange(new object[] { "Acik", "Islemde", "Cozuldu", "Kapali" });
            cmbArizaDurum.SelectedIndex = 0;

            grp.Controls.Add(new Label { Text = "Maliyet (TL):", Location = new Point(175, 304), AutoSize = true });
            nudArizaMaliyet = new NumericUpDown { Location = new Point(175, 324), Width = 145, Maximum = 500000, DecimalPlaces = 2, Increment = 100 };

            Button btnArizaEkle = new Button { Text = "Yeni Arıza Aç", Location = new Point(15, 370), Size = new Size(148, 36), BackColor = Color.FromArgb(30, 115, 190), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnArizaEkle.Click += BtnArizaEkle_Click;

            Button btnArizaGuncelle = new Button { Text = "Durum/Maliyet Güncelle", Location = new Point(172, 370), Size = new Size(148, 36), BackColor = Color.FromArgb(40, 145, 90), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnArizaGuncelle.Click += BtnArizaGuncelle_Click;

            Button btnArizaSil = new Button { Text = "Seçili Arızayı Sil", Location = new Point(15, 416), Size = new Size(305, 32), BackColor = Color.FromArgb(195, 55, 55), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnArizaSil.Click += BtnArizaSil_Click;

            lblArizaMaliyetOzet = new Label
            {
                Location = new Point(15, 458),
                Size = new Size(305, 50),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(255, 250, 235),
                Padding = new Padding(6),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold)
            };

            grp.Controls.AddRange(new Control[]
            {
                cmbArizaCihaz, lblArizaCihazBilgi, cmbArizaTeknisyen, txtArizaAciklama,
                cmbArizaDurum, nudArizaMaliyet, btnArizaEkle, btnArizaGuncelle, btnArizaSil, lblArizaMaliyetOzet
            });

            page.Controls.Add(new Label { Text = "Durum Filtresi:", Location = new Point(368, 22), AutoSize = true });
            cmbArizaFiltre = new ComboBox { Location = new Point(468, 18), Width = 170, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbArizaFiltre.Items.AddRange(new object[] { "Tümü", "Acik", "Islemde", "Cozuldu", "Kapali" });
            cmbArizaFiltre.SelectedIndex = 0;
            cmbArizaFiltre.SelectedIndexChanged += (s, e) => ArizaListesiniYenile();

            dgvArizalar = StandartTabloOlustur(new Point(368, 55), new Size(767, 555));
            dgvArizalar.SelectionChanged += DgvArizalar_SelectionChanged;

            page.Controls.AddRange(new Control[] { grp, cmbArizaFiltre, dgvArizalar });
        }

        // ==================== SEKME 3: BAKIM & GECİKENLER ====================

        private void BakimSekmesiniKur(TabPage page)
        {
            GroupBox grp = new GroupBox { Text = "Yeni Bakım Kaydı Ekle", Location = new Point(12, 12), Size = new Size(320, 320) };

            grp.Controls.Add(new Label { Text = "Cihaz:", Location = new Point(15, 28), AutoSize = true });
            cmbBakimCihaz = new ComboBox { Location = new Point(15, 48), Width = 285, DropDownStyle = ComboBoxStyle.DropDownList };

            grp.Controls.Add(new Label { Text = "Bakımı Yapan Teknisyen:", Location = new Point(15, 84), AutoSize = true });
            cmbBakimTeknisyen = new ComboBox { Location = new Point(15, 104), Width = 285, DropDownStyle = ComboBoxStyle.DropDownList };

            grp.Controls.Add(new Label { Text = "Bakım Tarihi:", Location = new Point(15, 140), AutoSize = true });
            dtpBakimTarihi = new DateTimePicker { Location = new Point(15, 160), Width = 285, Format = DateTimePickerFormat.Short };

            grp.Controls.Add(new Label { Text = "Yapılan İşlem / Notlar:", Location = new Point(15, 196), AutoSize = true });
            txtBakimNot = new TextBox { Location = new Point(15, 216), Size = new Size(285, 50), Multiline = true, PlaceholderText = "Örn: Fan temizlendi, termal macun yenilendi." };

            Button btnBakimEkle = new Button { Text = "Bakım Kaydını Kaydet", Location = new Point(15, 274), Size = new Size(285, 34), BackColor = Color.FromArgb(30, 115, 190), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnBakimEkle.Click += BtnBakimEkle_Click;

            grp.Controls.AddRange(new Control[] { cmbBakimCihaz, cmbBakimTeknisyen, dtpBakimTarihi, txtBakimNot, btnBakimEkle });

            Label lblBilgiRenk = new Label
            {
                Text = "Renk Göstergesi:\n• Kırmızı satır: Bakım tarihi geçmiş (GECİKMİŞ)\n• Sarı satır: 30 gün içinde bakımı yaklaşıyor\n• Beyaz satır: Bakım takvimi güncel",
                Location = new Point(12, 345),
                Size = new Size(320, 95),
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(8),
                BackColor = Color.FromArgb(248, 249, 250)
            };

            page.Controls.Add(new Label { Text = "Bakım Zamanı Gelen ve Geciken Cihazlar:", Location = new Point(348, 12), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) });
            dgvGecikenBakimlar = StandartTabloOlustur(new Point(348, 36), new Size(787, 275));
            dgvGecikenBakimlar.DataBindingComplete += DgvGecikenBakimlar_DataBindingComplete;

            page.Controls.Add(new Label { Text = "Tamamlanan Bakım Geçmişi:", Location = new Point(348, 322), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) });
            dgvBakimlar = StandartTabloOlustur(new Point(348, 346), new Size(787, 265));

            page.Controls.AddRange(new Control[] { grp, lblBilgiRenk, dgvGecikenBakimlar, dgvBakimlar });
        }

        // ==================== SEKME 4: BİRİM & TEKNİSYEN ====================

        private void TanimSekmesiniKur(TabPage page)
        {
            // Sol: Birimler
            GroupBox grpBirim = new GroupBox { Text = "Birim Yönetimi", Location = new Point(12, 12), Size = new Size(550, 600) };
            grpBirim.Controls.Add(new Label { Text = "Birim Adı:", Location = new Point(15, 30), AutoSize = true });
            txtBirimAdi = new TextBox { Location = new Point(15, 50), Width = 240 };

            grpBirim.Controls.Add(new Label { Text = "Kat Bilgisi:", Location = new Point(270, 30), AutoSize = true });
            txtKatBilgisi = new TextBox { Location = new Point(270, 50), Width = 140, PlaceholderText = "Örn: 3. Kat" };

            Button btnBirimEkle = new Button { Text = "Ekle", Location = new Point(425, 48), Size = new Size(105, 28), BackColor = Color.FromArgb(30, 115, 190), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnBirimEkle.Click += BtnBirimEkle_Click;

            Button btnBirimSil = new Button { Text = "Seçili Birimi Sil", Location = new Point(15, 88), Size = new Size(150, 28), BackColor = Color.FromArgb(195, 55, 55), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnBirimSil.Click += BtnBirimSil_Click;

            dgvBirimler = StandartTabloOlustur(new Point(15, 126), new Size(518, 458));
            grpBirim.Controls.AddRange(new Control[] { txtBirimAdi, txtKatBilgisi, btnBirimEkle, btnBirimSil, dgvBirimler });

            // Sağ: Teknisyenler
            GroupBox grpTek = new GroupBox { Text = "Teknisyen Yönetimi", Location = new Point(580, 12), Size = new Size(555, 600) };
            grpTek.Controls.Add(new Label { Text = "Ad Soyad:", Location = new Point(15, 30), AutoSize = true });
            txtTeknisyenAd = new TextBox { Location = new Point(15, 50), Width = 210 };

            grpTek.Controls.Add(new Label { Text = "Uzmanlık:", Location = new Point(240, 30), AutoSize = true });
            txtTeknisyenUzmanlik = new TextBox { Location = new Point(240, 50), Width = 180, PlaceholderText = "Örn: Sistem / Ağ" };

            Button btnTekEkle = new Button { Text = "Ekle", Location = new Point(432, 48), Size = new Size(105, 28), BackColor = Color.FromArgb(30, 115, 190), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnTekEkle.Click += BtnTeknisyenEkle_Click;

            Button btnTekSil = new Button { Text = "Seçili Teknisyeni Sil", Location = new Point(15, 88), Size = new Size(160, 28), BackColor = Color.FromArgb(195, 55, 55), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnTekSil.Click += BtnTeknisyenSil_Click;

            dgvTeknisyenler = StandartTabloOlustur(new Point(15, 126), new Size(523, 458));
            grpTek.Controls.AddRange(new Control[] { txtTeknisyenAd, txtTeknisyenUzmanlik, btnTekEkle, btnTekSil, dgvTeknisyenler });

            page.Controls.AddRange(new Control[] { grpBirim, grpTek });
        }

        // ==================== SEKME 5: ÖZET & RAPORLAR ====================

        private void RaporSekmesiniKur(TabPage page)
        {
            lblRaporOzet = new Label
            {
                Location = new Point(12, 12),
                Size = new Size(990, 58),
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 12, 0),
                BackColor = Color.FromArgb(238, 245, 255),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold)
            };

            Button btnRaporYenile = new Button { Text = "Raporları Yenile", Location = new Point(1015, 18), Size = new Size(120, 46) };
            btnRaporYenile.Click += (s, e) => RaporlariYenile();

            page.Controls.Add(new Label { Text = "Birim Bazlı Envanter Dağılımı:", Location = new Point(12, 82), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) });
            dgvRaporBirim = StandartTabloOlustur(new Point(12, 106), new Size(550, 230));

            page.Controls.Add(new Label { Text = "Tür Bazlı Envanter Dağılımı:", Location = new Point(580, 82), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) });
            dgvRaporTur = StandartTabloOlustur(new Point(580, 106), new Size(555, 230));

            page.Controls.Add(new Label { Text = "En Çok Arıza Yapan Cihazlar ve Toplam Maliyetleri:", Location = new Point(12, 348), AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) });
            dgvRaporEnCokAriza = StandartTabloOlustur(new Point(12, 372), new Size(1123, 240));

            page.Controls.AddRange(new Control[] { lblRaporOzet, btnRaporYenile, dgvRaporBirim, dgvRaporTur, dgvRaporEnCokAriza });
        }

        private DataGridView StandartTabloOlustur(Point konum, Size boyut)
        {
            return new DataGridView
            {
                Location = konum,
                Size = boyut,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };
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

            // IDisposable + Dispose ile kaynak kapatma ve sistem_log.txt kaydı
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

        // Maliyet sınıfındaki + ve > operatörlerini kullanarak hesaplama
        private Maliyet CihazToplamMaliyetHesapla(int cihazId)
        {
            List<Maliyet> maliyetler = _db.CihazArizaMaliyetleriniGetir(cihazId);
            Maliyet toplam = new Maliyet(0);
            foreach (var m in maliyetler)
                toplam = toplam + m;
            return toplam;
        }

        // ==================== ARIZA OLAYLARI ====================

        private void ArizaListesiniYenile()
        {
            if (_yukleniyor) return;
            string filtre = cmbArizaFiltre.SelectedItem?.ToString() ?? "Tümü";
            dgvArizalar.DataSource = _db.ArizalariGetir(filtre);
            if (dgvArizalar.Columns["CihazId"] != null) dgvArizalar.Columns["CihazId"]!.Visible = false;
            if (dgvArizalar.Columns["TeknisyenId"] != null) dgvArizalar.Columns["TeknisyenId"]!.Visible = false;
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

            lblArizaCihazBilgi.Text = $"Çok Şekilli Bilgi:\n{c.OzetBilgiGetir()}";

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
                nudArizaMaliyet.Value = 0;
                ArizaListesiniYenile();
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
                MessageBox.Show("Güncellemek için listeden bir arıza seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int? tekId = cmbArizaTeknisyen.SelectedValue != null ? Convert.ToInt32(cmbArizaTeknisyen.SelectedValue) : null;
                string durum = cmbArizaDurum.SelectedItem?.ToString() ?? "Acik";
                _db.ArizaGuncelle(_seciliArizaId.Value, durum, tekId, nudArizaMaliyet.Value);

                ArizaListesiniYenile();
                ArizaCihazOzetiniGoster();
                MessageBox.Show("Arıza durumu ve maliyeti güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata:\n" + ex.Message, "Güncelleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnArizaSil_Click(object? sender, EventArgs e)
        {
            if (!_seciliArizaId.HasValue) return;
            if (MessageBox.Show("Seçili arıza kaydını silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            _db.ArizaSil(_seciliArizaId.Value);
            _seciliArizaId = null;
            ArizaListesiniYenile();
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
                    row.DefaultCellStyle.BackColor = Color.MistyRose;      // Gecikmiş (Kırmızı)
                else if (kalanGun <= 30)
                    row.DefaultCellStyle.BackColor = Color.LemonChiffon;   // Yaklaşan (Sarı)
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
                $"Çözülen: {ozet.cozulenAriza}   |   Bakım: {ozet.toplamBakim}   |   " +
                $"Toplam Arıza Maliyeti: {ozet.toplamMaliyet:N2} TL";

            dgvRaporBirim.DataSource = _db.BirimBazliDagilimGetir();
            dgvRaporTur.DataSource = _db.TurBazliDagilimGetir();
            dgvRaporEnCokAriza.DataSource = _db.EnCokArizaYapanCihazlarGetir();
        }
    }
}