using System;

namespace BilgislemEnvanter.Models
{
    public class Bilgisayar : Cihaz
    {
        public string RamDiskBilgisi { get; set; } = "16 GB RAM / 512 GB SSD";

        public Bilgisayar()
        {
            Tur = "Bilgisayar";
            BakimPeriyoduAy = 6;
        }

        public Bilgisayar(string seriNo, string ad, int birimId, DateTime alisTarihi, decimal alisBedeli, string ramDisk)
            : base(seriNo, ad, birimId, alisTarihi, alisBedeli)
        {
            Tur = "Bilgisayar";
            BakimPeriyoduAy = 6;
            RamDiskBilgisi = string.IsNullOrWhiteSpace(ramDisk) ? "Belirtilmedi" : ramDisk.Trim();
            OzellikBilgisi = RamDiskBilgisi;
        }

        public override int BakimPeriyodu() => 6;

        // Bilgisayar amortisman ömrü: 5 yıl
        public override decimal AmortismanHesapla() => Math.Round(AlisBedeli / 5m, 2);

        public override string OzetBilgiGetir()
            => $"[Bilgisayar] {Ad} ({SeriNo}) | Donanım: {OzellikBilgisi ?? RamDiskBilgisi} | Bakım: 6 ay | Yıllık Amortisman: {AmortismanHesapla():N2} TL";
    }

    public class Yazici : Cihaz
    {
        public int TonerSeviyesi { get; set; } = 100;

        public Yazici()
        {
            Tur = "Yazici";
            BakimPeriyoduAy = 3;
        }

        public Yazici(string seriNo, string ad, int birimId, DateTime alisTarihi, decimal alisBedeli, int tonerSeviyesi)
            : base(seriNo, ad, birimId, alisTarihi, alisBedeli)
        {
            if (tonerSeviyesi < 0 || tonerSeviyesi > 100)
                throw new ArgumentException("Toner seviyesi 0 ile 100 arasında olmalıdır.");

            Tur = "Yazici";
            BakimPeriyoduAy = 3;
            TonerSeviyesi = tonerSeviyesi;
            OzellikBilgisi = $"Toner: %{tonerSeviyesi}";
        }

        public override int BakimPeriyodu() => 3;

        // Yazıcı amortisman ömrü: 4 yıl
        public override decimal AmortismanHesapla() => Math.Round(AlisBedeli / 4m, 2);

        public override string OzetBilgiGetir()
            => $"[Yazıcı] {Ad} ({SeriNo}) | {OzellikBilgisi ?? $"Toner: %{TonerSeviyesi}"} | Bakım: 3 ay | Yıllık Amortisman: {AmortismanHesapla():N2} TL";
    }

    public class AgCihazi : Cihaz
    {
        public int PortSayisi { get; set; } = 24;

        public AgCihazi()
        {
            Tur = "AgCihazi";
            BakimPeriyoduAy = 12;
        }

        public AgCihazi(string seriNo, string ad, int birimId, DateTime alisTarihi, decimal alisBedeli, int portSayisi)
            : base(seriNo, ad, birimId, alisTarihi, alisBedeli)
        {
            if (portSayisi <= 0)
                throw new ArgumentException("Port sayısı 0'dan büyük olmalıdır.");

            Tur = "AgCihazi";
            BakimPeriyoduAy = 12;
            PortSayisi = portSayisi;
            OzellikBilgisi = $"{portSayisi} Port";
        }

        public override int BakimPeriyodu() => 12;

        // Ağ cihazı amortisman ömrü: 8 yıl
        public override decimal AmortismanHesapla() => Math.Round(AlisBedeli / 8m, 2);

        public override string OzetBilgiGetir()
            => $"[Ağ Cihazı] {Ad} ({SeriNo}) | {OzellikBilgisi ?? $"{PortSayisi} Port"} | Bakım: 12 ay | Yıllık Amortisman: {AmortismanHesapla():N2} TL";
    }
    public class CevreBirimi : Cihaz
    {
        public string BaglantiTipi { get; set; } = "USB / Kablosuz";

        public CevreBirimi()
        {
            Tur = "CevreBirimi";
            BakimPeriyoduAy = 12;
        }

        public override string OzetBilgiGetir()
            => $"[Çevre Birimi] {Ad} ({SeriNo}) | {OzellikBilgisi ?? BaglantiTipi} | Bakım: {BakimPeriyoduAy} ay";
    }
}