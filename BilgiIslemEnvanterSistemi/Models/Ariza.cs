using System;

namespace BilgislemEnvanter.Models
{
    public class Ariza
    {
        public int ArizaId { get; set; }
        public int CihazId { get; set; }
        public int? TeknisyenId { get; set; }
        public string Aciklama { get; set; } = string.Empty;
        public string Durum { get; set; } = "Acik";
        public Maliyet ArizaMaliyeti { get; set; } = new Maliyet(0);
        public DateTime BildirimTarihi { get; set; } = DateTime.Now;

        public string? CihazAdi { get; set; }
        public string? TeknisyenAdi { get; set; }

        public Ariza() { }

        public Ariza(int cihazId, string aciklama)
        {
            if (cihazId <= 0)
                throw new ArgumentException("Arıza kaydı için geçerli bir cihaz seçilmelidir.");
            if (string.IsNullOrWhiteSpace(aciklama))
                throw new ArgumentException("Arıza açıklaması boş bırakılamaz.");

            CihazId = cihazId;
            Aciklama = aciklama.Trim();
        }

        public Ariza(int cihazId, int? teknisyenId, string aciklama, string durum, Maliyet maliyet)
            : this(cihazId, aciklama)
        {
            TeknisyenId = teknisyenId;
            Durum = string.IsNullOrWhiteSpace(durum) ? "Acik" : durum;
            ArizaMaliyeti = maliyet ?? new Maliyet(0);
        }
    }
}