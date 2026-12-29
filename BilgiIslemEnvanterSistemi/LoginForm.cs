using System;
using System.Drawing;
using System.Windows.Forms;
using BilgislemEnvanter.Data;

namespace BilgislemEnvanter
{
    public class LoginForm : Form
    {
        public static string AktifKullaniciAdi { get; private set; } = "admin";
        public static string AktifKullaniciAd { get; private set; } = "Ravza Acar";
        public static string AktifKullaniciRol { get; private set; } = "Yönetici";

        private readonly VeritabaniYardimcisi _db = new VeritabaniYardimcisi();

        private Panel pnlGiris = null!, pnlKayit = null!;
        private TextBox txtKullaniciAdi = null!, txtSifre = null!;
        private CheckBox chkSifreGoster = null!;
        private Label lblHata = null!;
        private Button btnGiris = null!;

        private TextBox txtKayitAdSoyad = null!, txtKayitKadi = null!, txtKayitSifre = null!;
        private ComboBox cmbKayitRol = null!;
        private Label lblKayitHata = null!;
        private Button btnKayitTamamla = null!;

        public LoginForm()
        {
            ArayuzuKur();
            Load += LoginForm_Load;
        }

        private void ArayuzuKur()
        {
            Text = "Giriş Yap - Bilgi İşlem Envanter Sistemi";
            ClientSize = new Size(780, 470);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5f);
            BackColor = Color.White;

            // Sol Marka Paneli
            Panel pnlSol = new Panel
            {
                Dock = DockStyle.Left,
                Width = 310,
                BackColor = Color.FromArgb(15, 23, 42)
            };

            Panel pnlVurgu = new Panel
            {
                Dock = DockStyle.Top,
                Height = 5,
                BackColor = Color.FromArgb(56, 189, 248)
            };

            Label lblLogo = new Label
            {
                Text = "BT",
                Location = new Point(32, 38),
                Size = new Size(58, 58),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblProjeBaslik = new Label
            {
                Text = "BİLGİ İŞLEM\nENVANTER SİSTEMİ",
                Location = new Point(32, 114),
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14.5f, FontStyle.Bold)
            };

            Label lblProjeAlt = new Label
            {
                Text = "Cihaz envanteri, arıza takibi,\nraporlama ve yapay zeka destekli\nakıllı donanım analiz platformu.",
                Location = new Point(32, 184),
                Size = new Size(250, 72),
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Segoe UI", 9.5f)
            };

            Panel pnlAyirici = new Panel
            {
                Location = new Point(32, 274),
                Size = new Size(48, 3),
                BackColor = Color.FromArgb(56, 189, 248)
            };

            Label lblSlogan = new Label
            {
                Text = "“Tüm donanım envanteriniz,\ntek merkezde ve kontrol altında.”",
                Location = new Point(32, 292),
                Size = new Size(252, 62),
                ForeColor = Color.FromArgb(226, 232, 240),
                Font = new Font("Segoe UI", 10f, FontStyle.Italic)
            };

            Label lblAltBilgi = new Label
            {
                Text = "Kurumsal BT Yönetim Platformu  •  v2.0",
                Location = new Point(32, 424),
                AutoSize = true,
                ForeColor = Color.FromArgb(100, 116, 139),
                Font = new Font("Segoe UI", 8.3f)
            };

            pnlSol.Controls.AddRange(new Control[]
            {
                pnlVurgu, lblLogo, lblProjeBaslik, lblProjeAlt, pnlAyirici, lblSlogan, lblAltBilgi
            });

            // Sağ Panel (Giriş + Kayıt)
            Panel pnlSag = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            GirisPaneliniKur();
            KayitPaneliniKur();

            pnlSag.Controls.Add(pnlGiris);
            pnlSag.Controls.Add(pnlKayit);

            Controls.Add(pnlSag);
            Controls.Add(pnlSol);

            AcceptButton = btnGiris;
        }

        private void GirisPaneliniKur()
        {
            pnlGiris = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };

            Label lblBaslik = new Label
            {
                Text = "Hoş Geldiniz",
                Location = new Point(48, 42),
                AutoSize = true,
                Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42)
            };

            Label lblAlt = new Label
            {
                Text = "Devam etmek için kullanıcı bilgilerinizle giriş yapın.",
                Location = new Point(50, 84),
                AutoSize = true,
                ForeColor = Color.FromArgb(100, 116, 139)
            };

            Label lblKadi = new Label
            {
                Text = "Kullanıcı Adı",
                Location = new Point(50, 130),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85)
            };

            txtKullaniciAdi = new TextBox
            {
                Location = new Point(50, 154),
                Width = 365,
                Font = new Font("Segoe UI", 11f),
                PlaceholderText = "Örn: admin"
            };

            Label lblSifre = new Label
            {
                Text = "Şifre",
                Location = new Point(50, 200),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85)
            };

            txtSifre = new TextBox
            {
                Location = new Point(50, 224),
                Width = 365,
                Font = new Font("Segoe UI", 11f),
                UseSystemPasswordChar = true,
                PlaceholderText = "Şifrenizi girin"
            };

            chkSifreGoster = new CheckBox
            {
                Text = "Şifreyi göster",
                Location = new Point(50, 260),
                AutoSize = true,
                ForeColor = Color.FromArgb(71, 85, 105)
            };
            chkSifreGoster.CheckedChanged += (s, e) => txtSifre.UseSystemPasswordChar = !chkSifreGoster.Checked;

            lblHata = new Label
            {
                Location = new Point(50, 290),
                Size = new Size(365, 22),
                ForeColor = Color.FromArgb(220, 38, 38),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };

            btnGiris = new Button
            {
                Text = "GİRİŞ YAP",
                Location = new Point(50, 318),
                Size = new Size(365, 42),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnGiris.FlatAppearance.BorderSize = 0;
            btnGiris.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnGiris.Click += BtnGiris_Click;

            LinkLabel lnkKayit = new LinkLabel
            {
                Text = "Hesabınız yok mu? Yeni Kullanıcı Oluştur",
                Location = new Point(50, 376),
                AutoSize = true,
                LinkColor = Color.FromArgb(37, 99, 235),
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold)
            };
            lnkKayit.Click += (s, e) =>
            {
                pnlGiris.Visible = false;
                pnlKayit.Visible = true;
                AcceptButton = btnKayitTamamla;
            };

            Label lblIpucu = new Label
            {
                Text = "Varsayılan Yönetici: admin  |  Şifre: 1234",
                Location = new Point(50, 422),
                AutoSize = true,
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Segoe UI", 8.5f)
            };

            pnlGiris.Controls.AddRange(new Control[]
            {
                lblBaslik, lblAlt, lblKadi, txtKullaniciAdi, lblSifre, txtSifre,
                chkSifreGoster, lblHata, btnGiris, lnkKayit, lblIpucu
            });
        }

        private void KayitPaneliniKur()
        {
            pnlKayit = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Visible = false };

            Label lblBaslik = new Label
            {
                Text = "Yeni Kullanıcı Oluştur",
                Location = new Point(48, 28),
                AutoSize = true,
                Font = new Font("Segoe UI", 17f, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42)
            };

            pnlKayit.Controls.Add(new Label { Text = "Ad Soyad", Location = new Point(50, 76), AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = Color.FromArgb(51, 65, 85) });
            txtKayitAdSoyad = new TextBox { Location = new Point(50, 98), Width = 365, Font = new Font("Segoe UI", 10.5f), PlaceholderText = "Örn: Elif Kaya" };

            pnlKayit.Controls.Add(new Label { Text = "Kullanıcı Adı", Location = new Point(50, 136), AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = Color.FromArgb(51, 65, 85) });
            txtKayitKadi = new TextBox { Location = new Point(50, 158), Width = 365, Font = new Font("Segoe UI", 10.5f), PlaceholderText = "Örn: elif.kaya" };

            pnlKayit.Controls.Add(new Label { Text = "Şifre (En az 4 karakter)", Location = new Point(50, 196), AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = Color.FromArgb(51, 65, 85) });
            txtKayitSifre = new TextBox { Location = new Point(50, 218), Width = 365, Font = new Font("Segoe UI", 10.5f), UseSystemPasswordChar = true };

            pnlKayit.Controls.Add(new Label { Text = "Rol / Yetki", Location = new Point(50, 256), AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = Color.FromArgb(51, 65, 85) });
            cmbKayitRol = new ComboBox { Location = new Point(50, 278), Width = 365, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10f) };
            cmbKayitRol.Items.AddRange(new object[] { "Yönetici", "Teknisyen", "Personel" });
            cmbKayitRol.SelectedIndex = 1;

            lblKayitHata = new Label
            {
                Location = new Point(50, 314),
                Size = new Size(365, 22),
                ForeColor = Color.FromArgb(220, 38, 38),
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold)
            };

            btnKayitTamamla = new Button
            {
                Text = "KAYDI TAMAMLA",
                Location = new Point(50, 342),
                Size = new Size(365, 40),
                BackColor = Color.FromArgb(16, 185, 129),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnKayitTamamla.FlatAppearance.BorderSize = 0;
            btnKayitTamamla.Click += BtnKayitTamamla_Click;

            LinkLabel lnkGeri = new LinkLabel
            {
                Text = "← Giriş ekranına dön",
                Location = new Point(50, 398),
                AutoSize = true,
                LinkColor = Color.FromArgb(37, 99, 235),
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold)
            };
            lnkGeri.Click += (s, e) =>
            {
                pnlKayit.Visible = false;
                pnlGiris.Visible = true;
                AcceptButton = btnGiris;
            };

            pnlKayit.Controls.AddRange(new Control[]
            {
                lblBaslik, txtKayitAdSoyad, txtKayitKadi, txtKayitSifre, cmbKayitRol,
                lblKayitHata, btnKayitTamamla, lnkGeri
            });
        }

        private void LoginForm_Load(object? sender, EventArgs e)
        {
            try
            {
                _db.KullaniciTablosunuHazirla();
            }
            catch (Exception ex)
            {
                lblHata.Text = "Veritabanı bağlantısı kurulamadı.";
                MessageBox.Show("Veritabanına bağlanılamadı:\n" + ex.Message, "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGiris_Click(object? sender, EventArgs e)
        {
            lblHata.Text = "";
            if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) || string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                lblHata.Text = "Lütfen kullanıcı adı ve şifrenizi girin.";
                return;
            }

            try
            {
                var sonuc = _db.KullaniciDogrula(txtKullaniciAdi.Text, txtSifre.Text);
                if (sonuc.basarili)
                {
                    AktifKullaniciAdi = txtKullaniciAdi.Text.Trim();
                    AktifKullaniciAd = sonuc.adSoyad;
                    AktifKullaniciRol = sonuc.rol;
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    lblHata.Text = "Kullanıcı adı veya şifre hatalı!";
                    txtSifre.Clear();
                    txtSifre.Focus();
                }
            }
            catch (Exception ex)
            {
                lblHata.Text = "Giriş sırasında hata oluştu.";
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnKayitTamamla_Click(object? sender, EventArgs e)
        {
            lblKayitHata.Text = "";
            try
            {
                string rol = cmbKayitRol.SelectedItem?.ToString() ?? "Personel";
                _db.KullaniciEkle(txtKayitKadi.Text, txtKayitSifre.Text, txtKayitAdSoyad.Text, rol);
                MessageBox.Show("Kullanıcı başarıyla oluşturuldu! Şimdi giriş yapabilirsiniz.", "Kayıt Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtKullaniciAdi.Text = txtKayitKadi.Text.Trim();
                txtSifre.Clear();
                txtKayitAdSoyad.Clear();
                txtKayitKadi.Clear();
                txtKayitSifre.Clear();

                pnlKayit.Visible = false;
                pnlGiris.Visible = true;
                AcceptButton = btnGiris;
                txtSifre.Focus();
            }
            catch (Exception ex)
            {
                lblKayitHata.Text = ex.Message;
            }
        }
    }
}