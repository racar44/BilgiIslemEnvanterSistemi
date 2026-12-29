using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BilgislemEnvanter
{
    public class ParcaTanimaSonucu
    {
        public string ParcaAdi { get; set; } = "Bilinmeyen Donanım";
        public string Kategori { get; set; } = "Bilgisayar";
        public string Ozellik { get; set; } = "Standart Donanım";
        public decimal TahminiBedel { get; set; } = 5000m;
        public string DetayliAciklama { get; set; } = "";
    }

    public static class YapayZekaServisi
    {
        private static readonly HttpClient _http = new HttpClient { Timeout = TimeSpan.FromSeconds(45) };
        private static readonly string _anahtarDosyasi = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ai_api_key.txt");

        public static string ApiAnahtariGetir()
        {
            try
            {
                if (File.Exists(_anahtarDosyasi))
                    return File.ReadAllText(_anahtarDosyasi).Trim();
            }
            catch { }
            return "";
        }

        public static void ApiAnahtariKaydet(string anahtar)
        {
            File.WriteAllText(_anahtarDosyasi, (anahtar ?? "").Trim());
        }

        public static bool ApiAnahtariAyarlaDialog(IWin32Window? owner = null)
        {
            using var frm = new Form
            {
                Text = "Yapay Zeka (Gemini) API Anahtarı",
                ClientSize = new Size(490, 210),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9.5f)
            };

            var lblBaslik = new Label
            {
                Text = "Gemini API Anahtarınızı Girin:",
                Location = new Point(20, 18),
                AutoSize = true,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42)
            };

            var lblNot = new Label
            {
                Text = "Anahtar yalnızca bu bilgisayarda yerel olarak saklanır (GitHub'a gitmez).\nGoogle AI Studio üzerinden aldığınız API anahtarını yapıştırabilirsiniz.",
                Location = new Point(20, 44),
                Size = new Size(450, 38),
                ForeColor = Color.FromArgb(100, 116, 139),
                Font = new Font("Segoe UI", 8.5f)
            };

            var txtKey = new TextBox
            {
                Location = new Point(20, 92),
                Width = 450,
                Font = new Font("Segoe UI", 10f),
                Text = ApiAnahtariGetir(),
                PlaceholderText = "API anahtarınızı buraya yapıştırın..."
            };

            var btnKaydet = new Button
            {
                Text = "Kaydet",
                Location = new Point(272, 145),
                Size = new Size(100, 36),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnKaydet.FlatAppearance.BorderSize = 0;

            var btnIptal = new Button
            {
                Text = "İptal",
                Location = new Point(380, 145),
                Size = new Size(90, 36),
                BackColor = Color.FromArgb(100, 116, 139),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.Cancel,
                Cursor = Cursors.Hand
            };
            btnIptal.FlatAppearance.BorderSize = 0;

            btnKaydet.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtKey.Text))
                {
                    MessageBox.Show("Lütfen geçerli bir API anahtarı yapıştırın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                ApiAnahtariKaydet(txtKey.Text);
                frm.DialogResult = DialogResult.OK;
                frm.Close();
            };

            frm.Controls.AddRange(new Control[] { lblBaslik, lblNot, txtKey, btnKaydet, btnIptal });
            frm.AcceptButton = btnKaydet;
            frm.CancelButton = btnIptal;

            return frm.ShowDialog(owner) == DialogResult.OK;
        }

        private static string AnahtariKontrolEt(IWin32Window? owner = null)
        {
            string key = ApiAnahtariGetir();
            if (string.IsNullOrWhiteSpace(key))
            {
                if (!ApiAnahtariAyarlaDialog(owner))
                    throw new OperationCanceledException("API anahtarı girilmedi.");
                key = ApiAnahtariGetir();
            }
            return key;
        }

        private static async Task<string> GeminiIstekGonderAsync(string apiKey, object[] parts)
        {
            string temizKey = Uri.EscapeDataString(apiKey.Trim());

            var payload = new
            {
                contents = new[]
                {
                    new
                    {
                        role = "user",
                        parts = parts
                    }
                }
            };

            string jsonBody = JsonSerializer.Serialize(payload);

            var modelListesi = new List<string>
            {
                "models/gemini-3.8-flash",
                "models/gemini-3.5-flash-lite",
                "models/gemini-3.5-flash",
                "models/gemini-flash-latest"
            };

            var hatalar = new List<string>();

            foreach (string model in modelListesi)
            {
                var (basarili, sonucVeyaHata) = await ModeleIstekAtAsync(model, temizKey, jsonBody);
                if (basarili) return sonucVeyaHata;
                hatalar.Add($"{model} -> {sonucVeyaHata}");
            }

            // Yedek: Güncel aktif flash modelini Google'dan otomatik sorgula
            string? aktifModel = await AktifFlashModeliBulAsync(temizKey);
            if (!string.IsNullOrWhiteSpace(aktifModel) && !modelListesi.Contains(aktifModel))
            {
                var (basarili, sonucVeyaHata) = await ModeleIstekAtAsync(aktifModel, temizKey, jsonBody);
                if (basarili) return sonucVeyaHata;
                hatalar.Add($"{aktifModel} -> {sonucVeyaHata}");
            }

            throw new Exception("Yapay zeka servisinden yanıt alınamadı.\n\nDeneme detayları:\n" + string.Join("\n---\n", hatalar));
        }

        private static async Task<(bool basarili, string icerik)> ModeleIstekAtAsync(string modelAdi, string temizKey, string jsonBody)
        {
            string url = $"https://generativelanguage.googleapis.com/v1beta/{modelAdi}:generateContent?key={temizKey}";
            try
            {
                using var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
                using HttpResponseMessage response = await _http.PostAsync(url, content);
                string yanitMetni = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                    return (true, MetniAyikla(yanitMetni));

                string kisa = yanitMetni.Length > 220 ? yanitMetni.Substring(0, 220) : yanitMetni;
                return (false, $"HTTP {(int)response.StatusCode}: {kisa}");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        private static async Task<string?> AktifFlashModeliBulAsync(string temizKey)
        {
            try
            {
                string url = $"https://generativelanguage.googleapis.com/v1beta/models?key={temizKey}";
                using HttpResponseMessage resp = await _http.GetAsync(url);
                if (!resp.IsSuccessStatusCode) return null;

                string json = await resp.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);
                if (!doc.RootElement.TryGetProperty("models", out var models)) return null;

                string? yedek = null;
                foreach (var m in models.EnumerateArray())
                {
                    string name = m.TryGetProperty("name", out var n) ? (n.GetString() ?? "") : "";
                    if (string.IsNullOrWhiteSpace(name)) continue;

                    bool destekli = false;
                    if (m.TryGetProperty("supportedGenerationMethods", out var methods))
                    {
                        foreach (var method in methods.EnumerateArray())
                        {
                            if (method.GetString() == "generateContent")
                            {
                                destekli = true;
                                break;
                            }
                        }
                    }

                    if (!destekli) continue;
                    if (name.Contains("flash", StringComparison.OrdinalIgnoreCase)) return name;
                    yedek ??= name;
                }
                return yedek;
            }
            catch
            {
                return null;
            }
        }

        private static string MetniAyikla(string json)
        {
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty("candidates", out var candidates) && candidates.GetArrayLength() > 0)
            {
                var first = candidates[0];
                if (first.TryGetProperty("content", out var content) && content.TryGetProperty("parts", out var parts))
                {
                    var sb = new StringBuilder();
                    foreach (var p in parts.EnumerateArray())
                    {
                        if (p.TryGetProperty("text", out var t))
                            sb.Append(t.GetString());
                    }
                    return sb.ToString().Trim();
                }
            }
            return "Yapay zekadan anlamlı bir yanıt alınamadı.";
        }

        public static async Task<string> ArizaAnalizEtAsync(string cihazBilgisi, string arizaAciklamasi, IWin32Window? owner = null)
        {
            string apiKey = AnahtariKontrolEt(owner);

            string prompt =
                "Sen kurumsal bir Bilgi İşlem (IT) destek uzmanısın. Aşağıdaki cihaz arızasını Türkçe, net ve teknisyenin hemen uygulayabileceği şekilde analiz et.\n\n" +
                $"Cihaz Bilgisi: {cihazBilgisi}\n" +
                $"Arıza Bildirimi: {arizaAciklamasi}\n\n" +
                "Lütfen yanıtı şu 4 kısa başlık altında ver (gereksiz uzunluk yapma, markdown yıldız işareti kullanma):\n" +
                "1) OLASI NEDENLER (2-3 madde)\n" +
                "2) ADIM ADIM ÇÖZÜM ÖNERİSİ (3-4 kısa adım)\n" +
                "3) TAHMİNİ RİSK / MALİYET DEĞERLENDİRMESİ (1 cümle)\n" +
                "4) ÖNERİLEN KISA ÇÖZÜM NOTU (Tek cümle, arıza kaydına yazılabilecek özet)";

            return await GeminiIstekGonderAsync(apiKey, new object[] { new { text = prompt } });
        }

        public static async Task<ParcaTanimaSonucu> ParcaTaniAsync(Image gorsel, IWin32Window? owner = null)
        {
            string apiKey = AnahtariKontrolEt(owner);
            string base64 = GorseliKucultVeBase64Yap(gorsel);

            string prompt =
                "Bu fotoğraftaki bilgisayar, donanım parçası, çevre birimi, yazıcı veya ağ cihazını tanı.\n" +
                "SADECE aşağıdaki formatta geçerli bir JSON döndür, başka hiçbir açıklama veya markdown bloğu yazma:\n" +
                "{\n" +
                "  \"parcaAdi\": \"Türkçe kısa cihaz/parça adı (Örn: Dizüstü Bilgisayar, DDR4 RAM, Kablosuz Mouse, Lazer Yazıcı, Ağ Switch)\",\n" +
                "  \"kategori\": \"Sadece şu üç değerden biri: Bilgisayar, Yazici, AgCihazi\",\n" +
                "  \"ozellik\": \"Kısa teknik özellik veya parça detayı (Örn: USB Optik Mouse / Çevre Birimi veya 16 GB RAM / Taşınabilir PC)\",\n" +
                "  \"tahminiBedel\": 15000,\n" +
                "  \"detayliAciklama\": \"Görünen parçanın ne olduğu, BT envanterindeki görevi ve fiziksel durumu hakkında 2-3 cümle Türkçe açıklama.\"\n" +
                "}";

            object[] parts = new object[]
            {
                new { text = prompt },
                new
                {
                    inlineData = new
                    {
                        mimeType = "image/jpeg",
                        data = base64
                    }
                }
            };

            string yanit = await GeminiIstekGonderAsync(apiKey, parts);
            return ParcaJsonCoz(yanit);
        }

        private static string GorseliKucultVeBase64Yap(Image kaynak)
        {
            int maxGenislik = 1024;
            int yeniW = kaynak.Width;
            int yeniH = kaynak.Height;

            if (yeniW > maxGenislik)
            {
                double oran = (double)maxGenislik / yeniW;
                yeniW = maxGenislik;
                yeniH = Math.Max(1, (int)(kaynak.Height * oran));
            }

            using var kucuk = new Bitmap(yeniW, yeniH);
            using (var g = Graphics.FromImage(kucuk))
            {
                g.DrawImage(kaynak, 0, 0, yeniW, yeniH);
            }

            using var ms = new MemoryStream();
            kucuk.Save(ms, ImageFormat.Jpeg);
            return Convert.ToBase64String(ms.ToArray());
        }

        private static ParcaTanimaSonucu ParcaJsonCoz(string hamMetin)
        {
            var sonuc = new ParcaTanimaSonucu { DetayliAciklama = hamMetin };
            try
            {
                int bas = hamMetin.IndexOf('{');
                int bit = hamMetin.LastIndexOf('}');
                if (bas >= 0 && bit > bas)
                {
                    string safJson = hamMetin.Substring(bas, bit - bas + 1);
                    using var doc = JsonDocument.Parse(safJson);
                    var root = doc.RootElement;

                    if (root.TryGetProperty("parcaAdi", out var pAd))
                        sonuc.ParcaAdi = pAd.GetString() ?? sonuc.ParcaAdi;

                    if (root.TryGetProperty("kategori", out var pKat))
                    {
                        string kat = pKat.GetString() ?? "Bilgisayar";
                        sonuc.Kategori = (kat == "Yazici" || kat == "AgCihazi") ? kat : "Bilgisayar";
                    }

                    if (root.TryGetProperty("ozellik", out var pOz))
                        sonuc.Ozellik = pOz.GetString() ?? sonuc.Ozellik;

                    if (root.TryGetProperty("tahminiBedel", out var pBedel))
                    {
                        if (pBedel.ValueKind == JsonValueKind.Number && pBedel.TryGetDecimal(out decimal d))
                            sonuc.TahminiBedel = d;
                        else if (pBedel.ValueKind == JsonValueKind.String && decimal.TryParse(pBedel.GetString(), out decimal d2))
                            sonuc.TahminiBedel = d2;
                    }

                    if (root.TryGetProperty("detayliAciklama", out var pDetay))
                        sonuc.DetayliAciklama = pDetay.GetString() ?? sonuc.DetayliAciklama;
                }
            }
            catch { }

            return sonuc;
        }
    }

    // ==================== AI ARIZA ANALİZ PENCERESİ ====================

    public class AiArizaAnalizForm : Form
    {
        public string SecilenCozumNotu { get; private set; } = "";

        private readonly string _cihazBilgi;
        private readonly string _arizaAciklama;
        private TextBox txtSonuc = null!;
        private Label lblDurum = null!;
        private Button btnNotaAktar = null!, btnYeniden = null!;

        public AiArizaAnalizForm(string cihazBilgi, string arizaAciklama)
        {
            _cihazBilgi = cihazBilgi;
            _arizaAciklama = arizaAciklama;
            ArayuzuKur();
            Shown += async (s, e) => await AnaliziBaslatAsync();
        }

        private void ArayuzuKur()
        {
            Text = "Yapay Zeka (AI) Arıza Analizi";
            ClientSize = new Size(680, 520);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(241, 245, 249);
            Font = new Font("Segoe UI", 9.5f);

            Panel pnlUst = new Panel
            {
                Dock = DockStyle.Top,
                Height = 76,
                BackColor = Color.FromArgb(15, 23, 42),
                Padding = new Padding(16, 12, 16, 10)
            };

            pnlUst.Controls.Add(new Label
            {
                Text = "AI DESTEKLİ ARIZA ANALİZİ VE ÇÖZÜM ASİSTANI",
                Location = new Point(16, 12),
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold)
            });

            lblDurum = new Label
            {
                Text = "Arıza bilgisi yapay zekaya gönderiliyor, lütfen bekleyin...",
                Location = new Point(16, 42),
                Size = new Size(640, 22),
                ForeColor = Color.FromArgb(56, 189, 248),
                Font = new Font("Segoe UI", 9f)
            };
            pnlUst.Controls.Add(lblDurum);

            Label lblOzet = new Label
            {
                Text = $"Cihaz: {_cihazBilgi}\nBildirilen Arıza: {_arizaAciklama}",
                Location = new Point(16, 88),
                Size = new Size(648, 52),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(8, 6, 8, 6),
                ForeColor = Color.FromArgb(30, 41, 59),
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold)
            };

            txtSonuc = new TextBox
            {
                Location = new Point(16, 150),
                Size = new Size(648, 300),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(15, 23, 42),
                Font = new Font("Segoe UI", 10f),
                Text = "Yapay zeka analizi hazırlanıyor..."
            };

            btnNotaAktar = new Button
            {
                Text = "✔ Önerilen Özeti Çözüm Notuna Aktar",
                Location = new Point(16, 464),
                Size = new Size(290, 38),
                BackColor = Color.FromArgb(16, 185, 129),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Enabled = false,
                Cursor = Cursors.Hand
            };
            btnNotaAktar.FlatAppearance.BorderSize = 0;
            btnNotaAktar.Click += (s, e) =>
            {
                SecilenCozumNotu = OzetCozumNotuCikar(txtSonuc.Text);
                DialogResult = DialogResult.OK;
                Close();
            };

            btnYeniden = new Button
            {
                Text = "Yeniden Analiz Et",
                Location = new Point(318, 464),
                Size = new Size(165, 38),
                BackColor = Color.FromArgb(124, 58, 237),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnYeniden.FlatAppearance.BorderSize = 0;
            btnYeniden.Click += async (s, e) => await AnaliziBaslatAsync();

            Button btnKapat = new Button
            {
                Text = "Kapat",
                Location = new Point(554, 464),
                Size = new Size(110, 38),
                BackColor = Color.FromArgb(71, 85, 105),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.Cancel,
                Cursor = Cursors.Hand
            };
            btnKapat.FlatAppearance.BorderSize = 0;

            Controls.AddRange(new Control[] { pnlUst, lblOzet, txtSonuc, btnNotaAktar, btnYeniden, btnKapat });
        }

        private async Task AnaliziBaslatAsync()
        {
            btnNotaAktar.Enabled = false;
            btnYeniden.Enabled = false;
            lblDurum.Text = "Yapay zeka arızayı analiz ediyor...";
            txtSonuc.Text = "Lütfen bekleyin, Gemini AI teknik öneri hazırlıyor...";

            try
            {
                string sonuc = await YapayZekaServisi.ArizaAnalizEtAsync(_cihazBilgi, _arizaAciklama, this);
                txtSonuc.Text = sonuc.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
                lblDurum.Text = "✓ Analiz tamamlandı. İsterseniz özeti doğrudan çözüm notuna aktarabilirsiniz.";
                btnNotaAktar.Enabled = true;
            }
            catch (OperationCanceledException)
            {
                lblDurum.Text = "İşlem iptal edildi.";
                txtSonuc.Text = "API anahtarı girilmediği için analiz yapılamadı.";
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Analiz sırasında hata oluştu.";
                txtSonuc.Text = "HATA:\r\n" + ex.Message;
            }
            finally
            {
                btnYeniden.Enabled = true;
            }
        }

        private static string OzetCozumNotuCikar(string metin)
        {
            string[] satirlar = metin.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < satirlar.Length; i++)
            {
                if (satirlar[i].Contains("4)", StringComparison.OrdinalIgnoreCase) ||
                    satirlar[i].Contains("ÇÖZÜM NOTU", StringComparison.OrdinalIgnoreCase))
                {
                    int ikiNokta = satirlar[i].IndexOf(':');
                    if (ikiNokta >= 0 && ikiNokta + 1 < satirlar[i].Length)
                    {
                        string kalan = satirlar[i].Substring(ikiNokta + 1).Trim();
                        if (kalan.Length > 10) return kalan;
                    }
                    if (i + 1 < satirlar.Length) return satirlar[i + 1].Trim();
                }
            }
            return metin.Length > 240 ? metin.Substring(0, 240) + "..." : metin;
        }
    }
}