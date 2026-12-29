using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using AForge.Video;
using AForge.Video.DirectShow;
using BilgislemEnvanter.Data;
using BilgislemEnvanter.Models;

namespace BilgislemEnvanter
{
    public class KameraParcaTanimaForm : Form
    {
        private readonly VeritabaniYardimcisi _db = new VeritabaniYardimcisi();
        private FilterInfoCollection? _kameralar;
        private VideoCaptureDevice? _aktifKamera;
        private readonly object _kareKilidi = new object();
        private Bitmap? _sonKare;

        private ComboBox cmbKameralar = null!;
        private Button btnKameraToggle = null!, btnFotoTani = null!, btnEnvantereKaydet = null!;
        private PictureBox picKamera = null!;
        private Label lblDurum = null!, lblOzellikBaslik = null!;

        // Düzenlenebilir Envanter Alanları
        private TextBox txtSeriNo = null!, txtAd = null!, txtOzellik = null!, txtSonucDetay = null!;
        private ComboBox cmbTur = null!, cmbBirim = null!;
        private DateTimePicker dtpAlisTarihi = null!;
        private NumericUpDown nudAlisBedeli = null!;

        public KameraParcaTanimaForm()
        {
            ArayuzuKur();
            Load += (s, e) =>
            {
                BirimleriYukle();
                KameralariListele();
            };
            FormClosing += (s, e) => KamerayiDurdur();
        }

        private void ArayuzuKur()
        {
            Text = "Kamera ile Akıllı Parça Tanıma (iPhone / Webcam + AI)";
            ClientSize = new Size(1060, 645);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(241, 245, 249);
            Font = new Font("Segoe UI", 9.5f);

            // Üst Başlık
            Panel pnlUst = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = Color.FromArgb(15, 23, 42)
            };

            pnlUst.Controls.Add(new Label
            {
                Text = "KAMERA İLE AI DONANIM && PARÇA TANIMA",
                Location = new Point(18, 10),
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12.5f, FontStyle.Bold)
            });

            lblDurum = new Label
            {
                Text = "Kamerayı başlatıp parçayı gösterin, AI bilgileri doldurduktan sonra eksikleri tamamlayıp doğrudan kaydedin.",
                Location = new Point(18, 36),
                AutoSize = true,
                ForeColor = Color.FromArgb(56, 189, 248),
                Font = new Font("Segoe UI", 8.8f)
            };
            pnlUst.Controls.Add(lblDurum);

            // Sol Kamera Paneli
            Panel pnlSol = new Panel
            {
                Location = new Point(16, 78),
                Size = new Size(580, 550),
                BackColor = Color.White
            };

            pnlSol.Controls.Add(new Label
            {
                Text = "Kamera:",
                Location = new Point(14, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59)
            });

            cmbKameralar = new ComboBox
            {
                Location = new Point(82, 12),
                Width = 240,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            Button btnYenile = new Button
            {
                Text = "Yenile",
                Location = new Point(330, 11),
                Size = new Size(76, 28),
                BackColor = Color.FromArgb(100, 116, 139),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnYenile.FlatAppearance.BorderSize = 0;
            btnYenile.Click += (s, e) => KameralariListele();

            btnKameraToggle = new Button
            {
                Text = "▶ Başlat",
                Location = new Point(414, 11),
                Size = new Size(152, 28),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnKameraToggle.FlatAppearance.BorderSize = 0;
            btnKameraToggle.Click += BtnKameraToggle_Click;

            picKamera = new PictureBox
            {
                Location = new Point(14, 50),
                Size = new Size(552, 424),
                BackColor = Color.FromArgb(15, 23, 42),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle
            };

            btnFotoTani = new Button
            {
                Text = "✨ Görüntüyü Yakala ve AI ile Tanı",
                Location = new Point(14, 488),
                Size = new Size(366, 44),
                BackColor = Color.FromArgb(124, 58, 237),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnFotoTani.FlatAppearance.BorderSize = 0;
            btnFotoTani.Click += async (s, e) => await GoruntuyuTaniAsync();

            Button btnDosyadan = new Button
            {
                Text = "Fotoğraf Yükle",
                Location = new Point(390, 488),
                Size = new Size(176, 44),
                BackColor = Color.FromArgb(51, 65, 85),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnDosyadan.FlatAppearance.BorderSize = 0;
            btnDosyadan.Click += BtnDosyadan_Click;

            pnlSol.Controls.AddRange(new Control[] { cmbKameralar, btnYenile, btnKameraToggle, picKamera, btnFotoTani, btnDosyadan });

            // Sağ Düzenlenebilir Form & AI Sonuç Paneli
            Panel pnlSag = new Panel
            {
                Location = new Point(610, 78),
                Size = new Size(434, 550),
                BackColor = Color.White
            };

            pnlSag.Controls.Add(new Label
            {
                Text = "AI Sonucu && Envanter Bilgileri (Düzenlenebilir)",
                Location = new Point(16, 12),
                AutoSize = true,
                Font = new Font("Segoe UI", 10.8f, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42)
            });

            pnlSag.Controls.Add(new Label { Text = "Seri Numarası:", Location = new Point(16, 44), AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105) });
            txtSeriNo = new TextBox { Location = new Point(16, 64), Width = 192, PlaceholderText = "Örn: SN-AI-001" };

            pnlSag.Controls.Add(new Label { Text = "Cihaz Türü:", Location = new Point(220, 44), AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105) });
            cmbTur = new ComboBox { Location = new Point(220, 64), Width = 198, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTur.Items.AddRange(new object[] { "Bilgisayar", "Yazici", "AgCihazi" });
            cmbTur.SelectedIndex = 0;
            cmbTur.SelectedIndexChanged += (s, e) => OzellikEtiketiniGuncelle();

            pnlSag.Controls.Add(new Label { Text = "Cihaz / Parça Adı:", Location = new Point(16, 98), AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105) });
            txtAd = new TextBox { Location = new Point(16, 118), Width = 402, PlaceholderText = "AI otomatik doldurur, düzenleyebilirsiniz..." };

            lblOzellikBaslik = new Label { Text = "RAM / Disk / Parça Özelliği:", Location = new Point(16, 152), AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105) };
            txtOzellik = new TextBox { Location = new Point(16, 172), Width = 402, PlaceholderText = "Örn: 16 GB RAM / 512 GB SSD" };

            pnlSag.Controls.Add(new Label { Text = "Bulunduğu Birim:", Location = new Point(16, 206), AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105) });
            cmbBirim = new ComboBox { Location = new Point(16, 226), Width = 402, DropDownStyle = ComboBoxStyle.DropDownList };

            pnlSag.Controls.Add(new Label { Text = "Alış Tarihi:", Location = new Point(16, 260), AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105) });
            dtpAlisTarihi = new DateTimePicker { Location = new Point(16, 280), Width = 192, Format = DateTimePickerFormat.Short };

            pnlSag.Controls.Add(new Label { Text = "Alış Bedeli (TL):", Location = new Point(220, 260), AutoSize = true, ForeColor = Color.FromArgb(71, 85, 105) });
            nudAlisBedeli = new NumericUpDown { Location = new Point(220, 280), Width = 198, Maximum = 1000000, DecimalPlaces = 2, Value = 15000, Increment = 500 };

            pnlSag.Controls.Add(new Label
            {
                Text = "YAPAY ZEKA DEĞERLENDİRMESİ:",
                Location = new Point(16, 318),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 116, 139)
            });

            txtSonucDetay = new TextBox
            {
                Location = new Point(16, 338),
                Size = new Size(402, 136),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.FromArgb(248, 250, 252),
                ForeColor = Color.FromArgb(30, 41, 59),
                Text = "Kamerayı başlatıp parçayı gösterin veya bir fotoğraf yükleyin. AI alanları doldurduğunda istediğiniz alanı düzenleyip tek tuşla tabloya kaydedebilirsiniz."
            };

            btnEnvantereKaydet = new Button
            {
                Text = "✔ Envantere Kaydet ve Tabloya Ekle",
                Location = new Point(16, 488),
                Size = new Size(402, 44),
                BackColor = Color.FromArgb(16, 185, 129),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnEnvantereKaydet.FlatAppearance.BorderSize = 0;
            btnEnvantereKaydet.Click += BtnEnvantereKaydet_Click;

            pnlSag.Controls.AddRange(new Control[]
            {
                txtSeriNo, cmbTur, txtAd, lblOzellikBaslik, txtOzellik,
                cmbBirim, dtpAlisTarihi, nudAlisBedeli, txtSonucDetay, btnEnvantereKaydet
            });

            Controls.AddRange(new Control[] { pnlUst, pnlSol, pnlSag });
        }

        private void BirimleriYukle()
        {
            try
            {
                DataTable birimler = _db.BirimleriGetir();
                cmbBirim.DataSource = birimler;
                cmbBirim.DisplayMember = "BirimAdi";
                cmbBirim.ValueMember = "BirimId";
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Birimler yüklenemedi: " + ex.Message;
            }
        }

        private void OzellikEtiketiniGuncelle()
        {
            string tur = cmbTur.SelectedItem?.ToString() ?? "Bilgisayar";
            if (tur == "Yazici")
                lblOzellikBaslik.Text = "Toner Seviyesi (0-100):";
            else if (tur == "AgCihazi")
                lblOzellikBaslik.Text = "Port Sayısı:";
            else
                lblOzellikBaslik.Text = "RAM / Disk / Parça Özelliği:";
        }

        private void KameralariListele()
        {
            KamerayiDurdur();
            cmbKameralar.Items.Clear();

            try
            {
                _kameralar = new FilterInfoCollection(FilterCategory.VideoInputDevice);
                foreach (FilterInfo kamera in _kameralar)
                    cmbKameralar.Items.Add(kamera.Name);

                if (cmbKameralar.Items.Count > 0)
                {
                    int iriunIndex = -1;
                    for (int i = 0; i < cmbKameralar.Items.Count; i++)
                    {
                        if (cmbKameralar.Items[i]?.ToString()?.Contains("Iriun", StringComparison.OrdinalIgnoreCase) == true)
                        {
                            iriunIndex = i;
                            break;
                        }
                    }
                    cmbKameralar.SelectedIndex = iriunIndex >= 0 ? iriunIndex : 0;
                    lblDurum.Text = $"{cmbKameralar.Items.Count} kamera bulundu. Başlatmak için '▶ Başlat' butonuna basın.";
                }
                else
                {
                    lblDurum.Text = "Kamera bulunamadı. Iriun Webcam açıp 'Yenile'ye basabilir veya 'Fotoğraf Yükle' kullanabilirsiniz.";
                }
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Kameralar listelenemedi: " + ex.Message;
            }
        }

        private void BtnKameraToggle_Click(object? sender, EventArgs e)
        {
            if (_aktifKamera != null && _aktifKamera.IsRunning)
            {
                KamerayiDurdur();
                return;
            }

            if (_kameralar == null || _kameralar.Count == 0 || cmbKameralar.SelectedIndex < 0)
            {
                MessageBox.Show("Başlatılacak kamera bulunamadı. Iriun Webcam'i açıp 'Yenile' butonuna basın veya 'Fotoğraf Yükle' kullanın.",
                    "Kamera Yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _aktifKamera = new VideoCaptureDevice(_kameralar[cmbKameralar.SelectedIndex].MonikerString);
                _aktifKamera.NewFrame += AktifKamera_NewFrame;
                _aktifKamera.Start();

                btnKameraToggle.Text = "⏹ Durdur";
                btnKameraToggle.BackColor = Color.FromArgb(220, 38, 38);
                lblDurum.Text = $"Canlı görüntü aktif: {cmbKameralar.SelectedItem}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kamera başlatılamadı:\n" + ex.Message, "Kamera Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AktifKamera_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            try
            {
                Bitmap kopya = (Bitmap)eventArgs.Frame.Clone();
                Bitmap goruntuIcin = (Bitmap)kopya.Clone();

                lock (_kareKilidi)
                {
                    _sonKare?.Dispose();
                    _sonKare = kopya;
                }

                if (!IsDisposed && picKamera.IsHandleCreated)
                {
                    picKamera.BeginInvoke(new Action(() =>
                    {
                        if (IsDisposed) { goruntuIcin.Dispose(); return; }
                        var eski = picKamera.Image;
                        picKamera.Image = goruntuIcin;
                        eski?.Dispose();
                    }));
                }
                else
                {
                    goruntuIcin.Dispose();
                }
            }
            catch { }
        }

        private void KamerayiDurdur()
        {
            if (_aktifKamera != null)
            {
                try
                {
                    _aktifKamera.NewFrame -= AktifKamera_NewFrame;
                    if (_aktifKamera.IsRunning)
                        _aktifKamera.SignalToStop();
                }
                catch { }
                _aktifKamera = null;
            }

            if (btnKameraToggle != null && !IsDisposed)
            {
                btnKameraToggle.Text = "▶ Başlat";
                btnKameraToggle.BackColor = Color.FromArgb(37, 99, 235);
            }
        }

        private void BtnDosyadan_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Parça Fotoğrafı Seç",
                Filter = "Görseller (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (ofd.ShowDialog(this) != DialogResult.OK) return;

            KamerayiDurdur();
            try
            {
                using var fs = new FileStream(ofd.FileName, FileMode.Open, FileAccess.Read);
                using var img = Image.FromStream(fs);
                Bitmap bmp = new Bitmap(img);

                lock (_kareKilidi)
                {
                    _sonKare?.Dispose();
                    _sonKare = (Bitmap)bmp.Clone();
                }

                var eski = picKamera.Image;
                picKamera.Image = bmp;
                eski?.Dispose();
                lblDurum.Text = "Fotoğraf yüklendi. Şimdi 'Görüntüyü Yakala ve AI ile Tanı' butonuna basın.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fotoğraf yüklenemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task GoruntuyuTaniAsync()
        {
            Bitmap? gonderilecek = null;
            lock (_kareKilidi)
            {
                if (_sonKare != null)
                    gonderilecek = (Bitmap)_sonKare.Clone();
            }

            if (gonderilecek == null)
            {
                MessageBox.Show("Önce kamerayı başlatın veya 'Fotoğraf Yükle' ile bir görsel seçin.", "Görüntü Yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnFotoTani.Enabled = false;
            lblDurum.Text = "Görüntü yapay zekaya gönderildi, parça analiz ediliyor...";
            txtSonucDetay.Text = "Gemini AI görüntüyü inceliyor, lütfen bekleyin...";

            try
            {
                var sonuc = await YapayZekaServisi.ParcaTaniAsync(gonderilecek, this);

                if (string.IsNullOrWhiteSpace(txtSeriNo.Text))
                    txtSeriNo.Text = $"SN-AI-{DateTime.Now:ddHHmmss}";

                txtAd.Text = sonuc.ParcaAdi;
                cmbTur.SelectedItem = cmbTur.Items.Contains(sonuc.Kategori) ? sonuc.Kategori : "Bilgisayar";
                txtOzellik.Text = sonuc.Ozellik;
                nudAlisBedeli.Value = Math.Clamp(sonuc.TahminiBedel, nudAlisBedeli.Minimum, nudAlisBedeli.Maximum);
                txtSonucDetay.Text = sonuc.DetayliAciklama;

                lblDurum.Text = "✓ Parça tanındı! Eksikleri kontrol edip 'Envantere Kaydet ve Tabloya Ekle' butonuna basın.";
            }
            catch (OperationCanceledException)
            {
                lblDurum.Text = "İşlem iptal edildi.";
                txtSonucDetay.Text = "API anahtarı girilmediği için parça tanıma iptal edildi.";
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Parça tanıma sırasında hata oluştu.";
                txtSonucDetay.Text = "HATA:\r\n" + ex.Message;
            }
            finally
            {
                gonderilecek.Dispose();
                btnFotoTani.Enabled = true;
            }
        }

        private void BtnEnvantereKaydet_Click(object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtSeriNo.Text))
                    txtSeriNo.Text = $"SN-AI-{DateTime.Now:ddHHmmss}";

                if (string.IsNullOrWhiteSpace(txtAd.Text))
                {
                    MessageBox.Show("Lütfen Cihaz / Parça Adı alanını doldurun veya önce AI ile taratın.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtAd.Focus();
                    return;
                }

                if (cmbBirim.SelectedValue == null)
                {
                    MessageBox.Show("Lütfen Bulunduğu Birim seçin.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int birimId = Convert.ToInt32(cmbBirim.SelectedValue);
                string tur = cmbTur.SelectedItem?.ToString() ?? "Bilgisayar";

                Cihaz yeniCihaz;
                if (tur == "Yazici")
                {
                    string temiz = txtOzellik.Text.Replace("Toner:", "").Replace("%", "").Trim();
                    int toner = int.TryParse(temiz, out int t) ? t : 100;
                    yeniCihaz = new Yazici(txtSeriNo.Text, txtAd.Text, birimId, dtpAlisTarihi.Value, nudAlisBedeli.Value, toner);
                }
                else if (tur == "AgCihazi")
                {
                    string temiz = txtOzellik.Text.Replace("Port", "").Trim();
                    int port = int.TryParse(temiz, out int p) ? p : 24;
                    yeniCihaz = new AgCihazi(txtSeriNo.Text, txtAd.Text, birimId, dtpAlisTarihi.Value, nudAlisBedeli.Value, port);
                }
                else
                {
                    yeniCihaz = new Bilgisayar(txtSeriNo.Text, txtAd.Text, birimId, dtpAlisTarihi.Value, nudAlisBedeli.Value, txtOzellik.Text);
                }

                _db.CihazEkle(yeniCihaz);

                KamerayiDurdur();
                MessageBox.Show($"'{txtAd.Text}' doğrudan veritabanına kaydedildi ve envanter tablosuna eklendi!",
                    "Envantere Eklendi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt sırasında hata oluştu:\n" + ex.Message, "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}