using System;

namespace BilgislemEnvanter.Models
{
    public class Birim
    {
        public int BirimId { get; set; }
        public string BirimAdi { get; set; } = string.Empty;
        public string? KatBilgisi { get; set; }

        public Birim() { }

        public Birim(string birimAdi)
        {
            if (string.IsNullOrWhiteSpace(birimAdi))
                throw new ArgumentException("Birim adı boş bırakılamaz.");
            BirimAdi = birimAdi.Trim();
        }

        public Birim(string birimAdi, string? katBilgisi) : this(birimAdi)
        {
            KatBilgisi = katBilgisi?.Trim();
        }

        public override string ToString() => $"{BirimAdi} ({KatBilgisi})";
    }

    public class Teknisyen
    {
        public int TeknisyenId { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string? Uzmanlik { get; set; }
        public bool AktifMi { get; set; } = true;

        public Teknisyen() { }

        public Teknisyen(string adSoyad)
        {
            if (string.IsNullOrWhiteSpace(adSoyad))
                throw new ArgumentException("Teknisyen adı boş bırakılamaz.");
            AdSoyad = adSoyad.Trim();
        }

        public Teknisyen(string adSoyad, string? uzmanlik) : this(adSoyad)
        {
            Uzmanlik = uzmanlik?.Trim();
        }

        public override string ToString() => $"{AdSoyad} - {Uzmanlik}";
    }

    public class BakimKaydi
    {
        public int BakimId { get; set; }
        public int CihazId { get; set; }
        public int TeknisyenId { get; set; }
        public DateTime BakimTarihi { get; set; } = DateTime.Today;
        public string? Notlar { get; set; }
    }
}