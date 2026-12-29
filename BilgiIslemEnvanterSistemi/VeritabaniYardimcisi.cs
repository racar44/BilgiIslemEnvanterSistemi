using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using Microsoft.Data.SqlClient;
using BilgislemEnvanter.Models;

namespace BilgislemEnvanter.Data
{
    public class VeritabaniYardimcisi
    {
        private readonly string _baglantiCumlesi =
            @"Server=(localdb)\MSSQLLocalDB;Database=BilgiIslemEnvanterDB;Integrated Security=True;TrustServerCertificate=True;";

        public SqlConnection BaglantiGetir()
        {
            return new SqlConnection(_baglantiCumlesi);
        }

        public DataTable SorguCalistir(string sql, params SqlParameter[] parametreler)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = BaglantiGetir())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parametreler != null)
                    cmd.Parameters.AddRange(parametreler);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        public int KomutCalistir(string sql, params SqlParameter[] parametreler)
        {
            using (SqlConnection conn = BaglantiGetir())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parametreler != null)
                    cmd.Parameters.AddRange(parametreler);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public object? TekDegerGetir(string sql, params SqlParameter[] parametreler)
        {
            using (SqlConnection conn = BaglantiGetir())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parametreler != null)
                    cmd.Parameters.AddRange(parametreler);

                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        // ==================== BİRİM VE TEKNİSYENLER ====================

        public DataTable BirimleriGetir()
        {
            return SorguCalistir("SELECT BirimId, BirimAdi, KatBilgisi FROM Birimler ORDER BY BirimAdi");
        }

        public void BirimEkle(Birim birim)
        {
            KomutCalistir(
                "INSERT INTO Birimler (BirimAdi, KatBilgisi) VALUES (@ad, @kat)",
                new SqlParameter("@ad", birim.BirimAdi),
                new SqlParameter("@kat", (object?)birim.KatBilgisi ?? DBNull.Value));
        }

        public void BirimSil(int birimId)
        {
            KomutCalistir("DELETE FROM Birimler WHERE BirimId = @id",
                new SqlParameter("@id", birimId));
        }

        public DataTable TeknisyenleriGetir()
        {
            return SorguCalistir("SELECT TeknisyenId, AdSoyad, Uzmanlik, AktifMi FROM Teknisyenler WHERE AktifMi = 1 ORDER BY AdSoyad");
        }

        public void TeknisyenEkle(Teknisyen teknisyen)
        {
            KomutCalistir(
                "INSERT INTO Teknisyenler (AdSoyad, Uzmanlik, AktifMi) VALUES (@ad, @uzmanlik, 1)",
                new SqlParameter("@ad", teknisyen.AdSoyad),
                new SqlParameter("@uzmanlik", (object?)teknisyen.Uzmanlik ?? DBNull.Value));
        }

        public void TeknisyenSil(int teknisyenId)
        {
            KomutCalistir("DELETE FROM Teknisyenler WHERE TeknisyenId = @id",
                new SqlParameter("@id", teknisyenId));
        }

        // ==================== CİHAZ İŞLEMLERİ (CRUD + HURDA) ====================

        public bool SeriNoVarMi(string seriNo, int? haricCihazId = null)
        {
            string sql = haricCihazId.HasValue
                ? "SELECT COUNT(*) FROM Cihazlar WHERE SeriNo = @seriNo AND CihazId <> @id"
                : "SELECT COUNT(*) FROM Cihazlar WHERE SeriNo = @seriNo";

            var parametreler = haricCihazId.HasValue
                ? new[] { new SqlParameter("@seriNo", seriNo.Trim().ToUpper()), new SqlParameter("@id", haricCihazId.Value) }
                : new[] { new SqlParameter("@seriNo", seriNo.Trim().ToUpper()) };

            return Convert.ToInt32(TekDegerGetir(sql, parametreler) ?? 0) > 0;
        }

        public DataTable CihazlariGetir(string aramaMetni = "", int birimId = 0, string tur = "Tümü")
        {
            string sql = @"
                SELECT c.CihazId, c.SeriNo, c.Ad, c.Tur, c.OzellikBilgisi, c.AlisTarihi,
                       c.AlisBedeli, c.BakimPeriyoduAy, b.BirimAdi,
                       CASE WHEN c.HurdaMi = 1 THEN 'Hurda' ELSE 'Aktif' END AS Durum,
                       c.BirimId, c.HurdaMi
                FROM Cihazlar c
                INNER JOIN Birimler b ON c.BirimId = b.BirimId
                WHERE (@arama = '' OR c.SeriNo LIKE '%' + @arama + '%' OR c.Ad LIKE '%' + @arama + '%')
                  AND (@birimId = 0 OR c.BirimId = @birimId)
                  AND (@tur = 'Tümü' OR c.Tur = @tur)
                ORDER BY c.HurdaMi ASC, c.CihazId DESC";

            return SorguCalistir(sql,
                new SqlParameter("@arama", aramaMetni.Trim()),
                new SqlParameter("@birimId", birimId),
                new SqlParameter("@tur", tur));
        }

        public DataTable CihazSecimListesiGetir()
        {
            return SorguCalistir(@"
                SELECT CihazId, (SeriNo + ' - ' + Ad) AS CihazEtiket,
                       SeriNo, Ad, Tur, AlisTarihi, AlisBedeli, BakimPeriyoduAy, OzellikBilgisi
                FROM Cihazlar
                WHERE HurdaMi = 0
                ORDER BY Ad");
        }

        public void CihazEkle(Cihaz cihaz)
        {
            if (SeriNoVarMi(cihaz.SeriNo))
                throw new ArgumentException($"'{cihaz.SeriNo}' seri numarası sistemde zaten kayıtlı.");

            string sql = @"
                INSERT INTO Cihazlar (SeriNo, Ad, Tur, AlisTarihi, AlisBedeli, BakimPeriyoduAy, BirimId, OzellikBilgisi, HurdaMi)
                VALUES (@seriNo, @ad, @tur, @alisTarihi, @bedel, @periyot, @birimId, @ozellik, 0)";

            KomutCalistir(sql,
                new SqlParameter("@seriNo", cihaz.SeriNo),
                new SqlParameter("@ad", cihaz.Ad),
                new SqlParameter("@tur", cihaz.Tur),
                new SqlParameter("@alisTarihi", cihaz.AlisTarihi.Date),
                new SqlParameter("@bedel", cihaz.AlisBedeli),
                new SqlParameter("@periyot", cihaz.BakimPeriyodu()),
                new SqlParameter("@birimId", cihaz.BirimId),
                new SqlParameter("@ozellik", (object?)cihaz.OzellikBilgisi ?? DBNull.Value));
        }

        public void CihazGuncelle(Cihaz cihaz)
        {
            if (SeriNoVarMi(cihaz.SeriNo, cihaz.CihazId))
                throw new ArgumentException($"'{cihaz.SeriNo}' seri numarası başka bir cihazda kullanılıyor.");

            string sql = @"
                UPDATE Cihazlar
                SET SeriNo = @seriNo, Ad = @ad, Tur = @tur, AlisTarihi = @alisTarihi,
                    AlisBedeli = @bedel, BakimPeriyoduAy = @periyot, BirimId = @birimId, OzellikBilgisi = @ozellik
                WHERE CihazId = @id";

            KomutCalistir(sql,
                new SqlParameter("@id", cihaz.CihazId),
                new SqlParameter("@seriNo", cihaz.SeriNo),
                new SqlParameter("@ad", cihaz.Ad),
                new SqlParameter("@tur", cihaz.Tur),
                new SqlParameter("@alisTarihi", cihaz.AlisTarihi.Date),
                new SqlParameter("@bedel", cihaz.AlisBedeli),
                new SqlParameter("@periyot", cihaz.BakimPeriyodu()),
                new SqlParameter("@birimId", cihaz.BirimId),
                new SqlParameter("@ozellik", (object?)cihaz.OzellikBilgisi ?? DBNull.Value));
        }

        public void CihazHurdayaAyir(int cihazId)
        {
            KomutCalistir("UPDATE Cihazlar SET HurdaMi = 1 WHERE CihazId = @id",
                new SqlParameter("@id", cihazId));
        }

        public void CihazSil(int cihazId)
        {
            KomutCalistir("DELETE FROM Cihazlar WHERE CihazId = @id",
                new SqlParameter("@id", cihazId));
        }

        // ==================== ARIZA, MALİYET VE TESLİM GEÇMİŞİ ====================

        public DataTable ArizalariGetir(string durumFiltresi = "Aktif")
        {
            string sql = @"
                SELECT a.ArizaId, c.SeriNo, c.Ad AS CihazAdi, a.Aciklama, a.Durum,
                       a.Maliyet, ISNULL(t.AdSoyad, 'Atanmadı') AS Teknisyen,
                       a.BildirimTarihi, ISNULL(a.TeslimAlan, '-') AS TeslimAlan,
                       ISNULL(a.CozumNotu, '-') AS CozumNotu, a.TeslimTarihi,
                       a.CihazId, a.TeknisyenId
                FROM Arizalar a
                INNER JOIN Cihazlar c ON a.CihazId = c.CihazId
                LEFT JOIN Teknisyenler t ON a.TeknisyenId = t.TeknisyenId
                WHERE (@durum = 'Tümü'
                       OR (@durum = 'Aktif' AND a.Durum IN ('Acik', 'Islemde'))
                       OR a.Durum = @durum)
                ORDER BY a.BildirimTarihi DESC";

            return SorguCalistir(sql, new SqlParameter("@durum", durumFiltresi));
        }

        public DataTable TeslimGecmisiniGetir(string aramaMetni = "")
        {
            string sql = @"
                SELECT a.ArizaId AS KayitNo, c.SeriNo, c.Ad AS CihazAdi,
                       a.Aciklama AS Ariza, ISNULL(a.CozumNotu, '-') AS YapilanIslem,
                       ISNULL(a.TeslimAlan, '-') AS TeslimAlan, a.Maliyet AS MaliyetTL,
                       ISNULL(t.AdSoyad, 'Atanmadı') AS Teknisyen,
                       a.BildirimTarihi, a.TeslimTarihi
                FROM Arizalar a
                INNER JOIN Cihazlar c ON a.CihazId = c.CihazId
                LEFT JOIN Teknisyenler t ON a.TeknisyenId = t.TeknisyenId
                WHERE a.Durum IN ('Cozuldu', 'Kapali')
                  AND (@arama = '' OR c.SeriNo LIKE '%' + @arama + '%'
                       OR c.Ad LIKE '%' + @arama + '%'
                       OR ISNULL(a.TeslimAlan, '') LIKE '%' + @arama + '%')
                ORDER BY ISNULL(a.TeslimTarihi, a.BildirimTarihi) DESC";

            return SorguCalistir(sql, new SqlParameter("@arama", aramaMetni.Trim()));
        }

        public List<Maliyet> CihazArizaMaliyetleriniGetir(int cihazId)
        {
            DataTable dt = SorguCalistir(
                "SELECT Maliyet FROM Arizalar WHERE CihazId = @id",
                new SqlParameter("@id", cihazId));

            var liste = new List<Maliyet>();
            foreach (DataRow row in dt.Rows)
            {
                decimal tutar = row["Maliyet"] == DBNull.Value ? 0 : Convert.ToDecimal(row["Maliyet"]);
                liste.Add(new Maliyet(tutar));
            }
            return liste;
        }

        public void ArizaEkle(Ariza ariza)
        {
            string sql = @"
                INSERT INTO Arizalar (CihazId, TeknisyenId, Aciklama, Durum, Maliyet)
                VALUES (@cihazId, @teknisyenId, @aciklama, @durum, @maliyet)";

            KomutCalistir(sql,
                new SqlParameter("@cihazId", ariza.CihazId),
                new SqlParameter("@teknisyenId", (object?)ariza.TeknisyenId ?? DBNull.Value),
                new SqlParameter("@aciklama", ariza.Aciklama),
                new SqlParameter("@durum", ariza.Durum),
                new SqlParameter("@maliyet", ariza.ArizaMaliyeti.Tutar));
        }

        public void ArizaGuncelle(int arizaId, string yeniDurum, int? teknisyenId, decimal maliyet, string? cozumNotu = null, string? teslimAlan = null)
        {
            if (maliyet < 0)
                throw new ArgumentException("Maliyet negatif olamaz.");

            string sql = @"
                UPDATE Arizalar
                SET Durum = @durum,
                    TeknisyenId = @teknisyenId,
                    Maliyet = @maliyet,
                    CozumNotu = CASE WHEN @cozumNotu = '' THEN CozumNotu ELSE @cozumNotu END,
                    TeslimAlan = CASE WHEN @teslimAlan = '' THEN TeslimAlan ELSE @teslimAlan END,
                    TeslimTarihi = CASE WHEN @durum IN ('Cozuldu', 'Kapali') THEN ISNULL(TeslimTarihi, GETDATE()) ELSE TeslimTarihi END
                WHERE ArizaId = @id";

            KomutCalistir(sql,
                new SqlParameter("@id", arizaId),
                new SqlParameter("@durum", yeniDurum),
                new SqlParameter("@teknisyenId", (object?)teknisyenId ?? DBNull.Value),
                new SqlParameter("@maliyet", maliyet),
                new SqlParameter("@cozumNotu", (cozumNotu ?? "").Trim()),
                new SqlParameter("@teslimAlan", (teslimAlan ?? "").Trim()));
        }

        public void ArizaTeslimEt(int arizaId, string cihazEtiket, int? teknisyenId, decimal maliyet, string cozumNotu, string teslimAlan)
        {
            if (maliyet < 0)
                throw new ArgumentException("Maliyet negatif olamaz.");
            if (string.IsNullOrWhiteSpace(teslimAlan))
                throw new ArgumentException("Cihazı kime teslim ettiğinizi (Teslim Alan Kişi) yazmalısınız.");
            if (string.IsNullOrWhiteSpace(cozumNotu))
                throw new ArgumentException("Cihazı teslim etmeden önce yapılan işlemi (Çözüm Notu) yazmalısınız.");

            string sql = @"
                UPDATE Arizalar
                SET Durum = 'Kapali',
                    TeknisyenId = @teknisyenId,
                    Maliyet = @maliyet,
                    CozumNotu = @cozumNotu,
                    TeslimAlan = @teslimAlan,
                    TeslimTarihi = GETDATE()
                WHERE ArizaId = @id";

            KomutCalistir(sql,
                new SqlParameter("@id", arizaId),
                new SqlParameter("@teknisyenId", (object?)teknisyenId ?? DBNull.Value),
                new SqlParameter("@maliyet", maliyet),
                new SqlParameter("@cozumNotu", cozumNotu.Trim()),
                new SqlParameter("@teslimAlan", teslimAlan.Trim()));

            try
            {
                string logYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sistem_log.txt");
                string satir = $"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] TESLİM KAYDI | Arıza#{arizaId} | Cihaz: {cihazEtiket} | Teslim Alan: {teslimAlan.Trim()} | Maliyet: {maliyet:N2} TL | İşlem: {cozumNotu.Trim()}";
                File.AppendAllText(logYolu, satir + Environment.NewLine);
            }
            catch { }
        }

        public void ArizaSil(int arizaId)
        {
            KomutCalistir("DELETE FROM Arizalar WHERE ArizaId = @id",
                new SqlParameter("@id", arizaId));
        }

        // ==================== BAKIM VE GECİKEN CİHAZLAR ====================

        public DataTable BakimKayitlariniGetir()
        {
            string sql = @"
                SELECT bk.BakimId, c.SeriNo, c.Ad AS CihazAdi, t.AdSoyad AS Teknisyen,
                       bk.BakimTarihi, bk.Notlar
                FROM BakimKayitlari bk
                INNER JOIN Cihazlar c ON bk.CihazId = c.CihazId
                INNER JOIN Teknisyenler t ON bk.TeknisyenId = t.TeknisyenId
                ORDER BY bk.BakimTarihi DESC";

            return SorguCalistir(sql);
        }

        public void BakimKaydiEkle(BakimKaydi bakim)
        {
            if (bakim.BakimTarihi.Date > DateTime.Today)
                throw new ArgumentException("Bakım tarihi bugünden ileri olamaz.");

            string sql = @"
                INSERT INTO BakimKayitlari (CihazId, TeknisyenId, BakimTarihi, Notlar)
                VALUES (@cihazId, @teknisyenId, @tarih, @notlar)";

            KomutCalistir(sql,
                new SqlParameter("@cihazId", bakim.CihazId),
                new SqlParameter("@teknisyenId", bakim.TeknisyenId),
                new SqlParameter("@tarih", bakim.BakimTarihi.Date),
                new SqlParameter("@notlar", (object?)bakim.Notlar ?? DBNull.Value));
        }

        public DataTable BakimGecikenCihazlariGetir()
        {
            string sql = @"
                SELECT c.CihazId, c.SeriNo, c.Ad AS CihazAdi, c.Tur, b.BirimAdi,
                       c.BakimPeriyoduAy AS PeriyotAy,
                       ISNULL(MAX(bk.BakimTarihi), c.AlisTarihi) AS SonBakimTarihi,
                       DATEADD(MONTH, c.BakimPeriyoduAy, ISNULL(MAX(bk.BakimTarihi), c.AlisTarihi)) AS PlanlananBakim,
                       DATEDIFF(DAY, GETDATE(), DATEADD(MONTH, c.BakimPeriyoduAy, ISNULL(MAX(bk.BakimTarihi), c.AlisTarihi))) AS KalanGun
                FROM Cihazlar c
                INNER JOIN Birimler b ON c.BirimId = b.BirimId
                LEFT JOIN BakimKayitlari bk ON c.CihazId = bk.CihazId
                WHERE c.HurdaMi = 0
                GROUP BY c.CihazId, c.SeriNo, c.Ad, c.Tur, b.BirimAdi, c.BakimPeriyoduAy, c.AlisTarihi
                ORDER BY KalanGun ASC";

            return SorguCalistir(sql);
        }

        // ==================== RAPORLAR VE ÖZETLER ====================

        public (int toplamCihaz, int hurdaCihaz, int acikAriza, int islemdeAriza, int cozulenAriza, int toplamBakim, decimal toplamMaliyet) GenelOzetGetir()
        {
            int toplamCihaz = Convert.ToInt32(TekDegerGetir("SELECT COUNT(*) FROM Cihazlar") ?? 0);
            int hurdaCihaz = Convert.ToInt32(TekDegerGetir("SELECT COUNT(*) FROM Cihazlar WHERE HurdaMi = 1") ?? 0);
            int acikAriza = Convert.ToInt32(TekDegerGetir("SELECT COUNT(*) FROM Arizalar WHERE Durum = 'Acik'") ?? 0);
            int islemdeAriza = Convert.ToInt32(TekDegerGetir("SELECT COUNT(*) FROM Arizalar WHERE Durum = 'Islemde'") ?? 0);
            int cozulenAriza = Convert.ToInt32(TekDegerGetir("SELECT COUNT(*) FROM Arizalar WHERE Durum IN ('Cozuldu', 'Kapali')") ?? 0);
            int toplamBakim = Convert.ToInt32(TekDegerGetir("SELECT COUNT(*) FROM BakimKayitlari") ?? 0);
            decimal toplamMaliyet = Convert.ToDecimal(TekDegerGetir("SELECT ISNULL(SUM(Maliyet), 0) FROM Arizalar") ?? 0m);

            return (toplamCihaz, hurdaCihaz, acikAriza, islemdeAriza, cozulenAriza, toplamBakim, toplamMaliyet);
        }

        public DataTable BirimBazliDagilimGetir()
        {
            return SorguCalistir(@"
                SELECT b.BirimAdi AS Birim, COUNT(c.CihazId) AS CihazSayisi,
                       ISNULL(SUM(c.AlisBedeli), 0) AS ToplamDegerTL
                FROM Birimler b
                LEFT JOIN Cihazlar c ON b.BirimId = c.BirimId AND c.HurdaMi = 0
                GROUP BY b.BirimAdi
                ORDER BY CihazSayisi DESC");
        }

        public DataTable TurBazliDagilimGetir()
        {
            return SorguCalistir(@"
                SELECT Tur AS CihazTuru, COUNT(*) AS Adet,
                       ISNULL(SUM(AlisBedeli), 0) AS ToplamDegerTL
                FROM Cihazlar
                WHERE HurdaMi = 0
                GROUP BY Tur
                ORDER BY Adet DESC");
        }

        public DataTable EnCokArizaYapanCihazlarGetir()
        {
            return SorguCalistir(@"
                SELECT c.SeriNo, c.Ad AS CihazAdi, c.Tur,
                       COUNT(a.ArizaId) AS ArizaSayisi,
                       ISNULL(SUM(a.Maliyet), 0) AS ToplamMaliyetTL
                FROM Cihazlar c
                INNER JOIN Arizalar a ON c.CihazId = a.CihazId
                GROUP BY c.SeriNo, c.Ad, c.Tur
                ORDER BY ArizaSayisi DESC, ToplamMaliyetTL DESC");
        }
        // ==================== KULLANICI GİRİŞ VE KAYIT ====================

        public static string SifreHashle(string sifre)
        {
            using var sha = System.Security.Cryptography.SHA256.Create();
            byte[] bytes = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(sifre));
            return Convert.ToHexString(bytes);
        }

        public void KullaniciTablosunuHazirla()
        {
            string sql = @"
                IF OBJECT_ID('Kullanicilar', 'U') IS NULL
                BEGIN
                    CREATE TABLE Kullanicilar (
                        KullaniciId INT IDENTITY(1,1) PRIMARY KEY,
                        KullaniciAdi NVARCHAR(50) NOT NULL UNIQUE,
                        SifreHash NVARCHAR(128) NOT NULL,
                        AdSoyad NVARCHAR(100) NOT NULL,
                        Rol NVARCHAR(30) NOT NULL DEFAULT 'Personel',
                        AktifMi BIT NOT NULL DEFAULT 1,
                        OlusturmaTarihi DATETIME NOT NULL DEFAULT GETDATE()
                    );
                END";
            KomutCalistir(sql);

            int sayi = Convert.ToInt32(TekDegerGetir("SELECT COUNT(*) FROM Kullanicilar") ?? 0);
            if (sayi == 0)
            {
                KullaniciEkle("admin", "1234", "Ravza Acar", "Yönetici");
                KullaniciEkle("teknisyen", "1234", "Ahmet Yılmaz", "Teknisyen");
            }
        }

        public void KullaniciEkle(string kullaniciAdi, string sifre, string adSoyad, string rol = "Personel")
        {
            if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre) || string.IsNullOrWhiteSpace(adSoyad))
                throw new ArgumentException("Ad soyad, kullanıcı adı ve şifre boş bırakılamaz.");

            if (sifre.Length < 4)
                throw new ArgumentException("Şifre en az 4 karakter olmalıdır.");

            int varMi = Convert.ToInt32(TekDegerGetir(
                "SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi = @kadi",
                new SqlParameter("@kadi", kullaniciAdi.Trim())) ?? 0);

            if (varMi > 0)
                throw new ArgumentException("Bu kullanıcı adı zaten kayıtlı.");

            KomutCalistir(
                "INSERT INTO Kullanicilar (KullaniciAdi, SifreHash, AdSoyad, Rol, AktifMi) VALUES (@kadi, @hash, @ad, @rol, 1)",
                new SqlParameter("@kadi", kullaniciAdi.Trim()),
                new SqlParameter("@hash", SifreHashle(sifre)),
                new SqlParameter("@ad", adSoyad.Trim()),
                new SqlParameter("@rol", rol));
        }

        public (bool basarili, string adSoyad, string rol) KullaniciDogrula(string kullaniciAdi, string sifre)
        {
            DataTable dt = SorguCalistir(
                "SELECT AdSoyad, Rol FROM Kullanicilar WHERE KullaniciAdi = @kadi AND SifreHash = @hash AND AktifMi = 1",
                new SqlParameter("@kadi", kullaniciAdi.Trim()),
                new SqlParameter("@hash", SifreHashle(sifre)));

            if (dt.Rows.Count > 0)
            {
                return (true, dt.Rows[0]["AdSoyad"].ToString() ?? "", dt.Rows[0]["Rol"].ToString() ?? "Personel");
            }

            return (false, "", "");
        }
    }
}