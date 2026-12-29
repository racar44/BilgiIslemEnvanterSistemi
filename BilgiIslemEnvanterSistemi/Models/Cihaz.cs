using System;
using System.IO;

namespace BilgislemEnvanter.Models
{
    public class Cihaz : IDisposable
    {
        private string _seriNo = string.Empty;
        private int _bakimPeriyoduAy = 6;
        private decimal _alisBedeli = 15000;
        private bool _disposed = false;

        public int CihazId { get; set; }

        public string SeriNo
        {
            get => _seriNo;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Seri numarası boş bırakılamaz.");
                _seriNo = value.Trim().ToUpper();
            }
        }

        public string Ad { get; set; } = string.Empty;
        public string Tur { get; set; } = "Bilgisayar";
        public DateTime AlisTarihi { get; set; } = DateTime.Today;

        public decimal AlisBedeli
        {
            get => _alisBedeli;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Alış bedeli negatif olamaz.");
                _alisBedeli = value;
            }
        }

        public int BakimPeriyoduAy
        {
            get => _bakimPeriyoduAy;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Bakım periyodu en az 1 ay olmalıdır.");
                _bakimPeriyoduAy = value;
            }
        }

        public int BirimId { get; set; }
        public string? BirimAdi { get; set; }
        public string? OzellikBilgisi { get; set; }
        public bool HurdaMi { get; set; } = false;

        // Aşırı yüklenmiş (Overload) kurucular
        public Cihaz() { }

        public Cihaz(string seriNo, string ad)
        {
            SeriNo = seriNo;
            if (string.IsNullOrWhiteSpace(ad))
                throw new ArgumentException("Cihaz adı boş bırakılamaz.");
            Ad = ad.Trim();
        }

        public Cihaz(string seriNo, string ad, int birimId, DateTime alisTarihi, decimal alisBedeli)
            : this(seriNo, ad)
        {
            if (birimId <= 0)
                throw new ArgumentException("Geçerli bir birim seçilmelidir.");
            if (alisTarihi.Date > DateTime.Today)
                throw new ArgumentException("Alış tarihi bugünden ileri bir tarih olamaz.");

            BirimId = birimId;
            AlisTarihi = alisTarihi.Date;
            AlisBedeli = alisBedeli;
        }

        // Çok şekillilik (Polymorphism) için virtual metotlar
        public virtual int BakimPeriyodu() => BakimPeriyoduAy;

        public virtual decimal AmortismanHesapla() => Math.Round(AlisBedeli / 5m, 2);

        public virtual DateTime SonrakiBakimTarihiHesapla()
            => AlisTarihi.AddMonths(BakimPeriyodu());

        public virtual string OzetBilgiGetir()
            => $"{Ad} [{SeriNo}] | Periyot: {BakimPeriyodu()} ay | Yıllık Amortisman: {AmortismanHesapla():N2} TL";

        // Hurdaya ayırma ve IDisposable / Yıkıcı ile kaynak temizliği + log yazımı
        public void HurdayaAyir(string sebep = "Kullanım ömrü doldu")
        {
            HurdaMi = true;
            LogYaz($"HURDA KAYDI | SeriNo: {SeriNo} | Ad: {Ad} | Sebep: {sebep}");
        }

        private void LogYaz(string mesaj)
        {
            try
            {
                string logYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sistem_log.txt");
                File.AppendAllText(logYolu, $"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] {mesaj}{Environment.NewLine}");
            }
            catch
            {
                // Log dosyasına yazılamazsa uygulamayı durdurma
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (_disposed) return;

            if (disposing && HurdaMi)
            {
                LogYaz($"KAYNAK KAPATILDI (Dispose) | Cihaz: {Ad} ({SeriNo})");
            }

            _disposed = true;
        }

        ~Cihaz()
        {
            Dispose(false);
        }
    }
}