using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using ClosedXML.Excel;

namespace BilgislemEnvanter
{
    public static class RaporDisaAktarici
    {
        public static void ExcelOlarakKaydet(
            string dosyaYolu,
            (int toplamCihaz, int hurdaCihaz, int acikAriza, int islemdeAriza, int cozulenAriza, int toplamBakim, decimal toplamMaliyet) ozet,
            DataTable birimTablo,
            DataTable turTablo,
            DataTable arizaTablo)
        {
            using var wb = new XLWorkbook();

            // 1. Sayfa: Genel Özet
            var wsOzet = wb.Worksheets.Add("Genel Özet");
            wsOzet.Cell(1, 1).Value = "BİLGİ İŞLEM ENVANTER SİSTEMİ - ÖZET RAPOR";
            wsOzet.Range(1, 1, 1, 2).Merge();
            wsOzet.Cell(1, 1).Style.Font.Bold = true;
            wsOzet.Cell(1, 1).Style.Font.FontSize = 14;
            wsOzet.Cell(1, 1).Style.Font.FontColor = XLColor.White;
            wsOzet.Range(1, 1, 1, 2).Style.Fill.BackgroundColor = XLColor.FromArgb(15, 23, 42);
            wsOzet.Row(1).Height = 28;
            wsOzet.Cell(1, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

            wsOzet.Cell(2, 1).Value = "Rapor Tarihi:";
            wsOzet.Cell(2, 2).Value = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            wsOzet.Cell(3, 1).Value = "Hazırlayan Kullanıcı:";
            wsOzet.Cell(3, 2).Value = $"{LoginForm.AktifKullaniciAd} (@{LoginForm.AktifKullaniciAdi}) - {LoginForm.AktifKullaniciRol}";
            wsOzet.Range(2, 1, 3, 1).Style.Font.Bold = true;

            wsOzet.Cell(5, 1).Value = "Gösterge";
            wsOzet.Cell(5, 2).Value = "Değer";
            wsOzet.Range(5, 1, 5, 2).Style.Font.Bold = true;
            wsOzet.Range(5, 1, 5, 2).Style.Font.FontColor = XLColor.White;
            wsOzet.Range(5, 1, 5, 2).Style.Fill.BackgroundColor = XLColor.FromArgb(37, 99, 235);

            var satirlar = new (string etiket, object deger)[]
            {
                ("Toplam Cihaz Sayısı", ozet.toplamCihaz),
                ("Aktif Cihaz Sayısı", ozet.toplamCihaz - ozet.hurdaCihaz),
                ("Hurda Cihaz Sayısı", ozet.hurdaCihaz),
                ("Açık Arıza Sayısı", ozet.acikAriza),
                ("İşlemdeki Arıza Sayısı", ozet.islemdeAriza),
                ("Çözülen / Teslim Edilen Arıza", ozet.cozulenAriza),
                ("Toplam Bakım Kaydı", ozet.toplamBakim),
                ("Toplam Arıza Maliyeti (TL)", ozet.toplamMaliyet)
            };

            int r = 6;
            foreach (var (etiket, deger) in satirlar)
            {
                wsOzet.Cell(r, 1).Value = etiket;
                HucreDegeriYaz(wsOzet.Cell(r, 2), deger);
                if (deger is decimal)
                    wsOzet.Cell(r, 2).Style.NumberFormat.Format = "#,##0.00 \"TL\"";

                if (r % 2 == 1)
                    wsOzet.Range(r, 1, r, 2).Style.Fill.BackgroundColor = XLColor.FromArgb(241, 245, 249);
                r++;
            }

            wsOzet.Range(5, 1, r - 1, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            wsOzet.Range(5, 1, r - 1, 2).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            wsOzet.Column(1).Width = 34;
            wsOzet.Column(2).Width = 32;

            // 2, 3 ve 4. Sayfalar: Detay Tabloları
            TabloyuSayfayaYaz(wb, "Birim Dağılımı", "Birim Bazlı Envanter Dağılımı", birimTablo);
            TabloyuSayfayaYaz(wb, "Tür Dağılımı", "Tür Bazlı Envanter Dağılımı", turTablo);
            TabloyuSayfayaYaz(wb, "En Çok Arıza", "En Çok Arıza Yapan Cihazlar ve Maliyetleri", arizaTablo);

            wb.SaveAs(dosyaYolu);
        }

        private static void TabloyuSayfayaYaz(XLWorkbook wb, string sayfaAdi, string baslik, DataTable dt)
        {
            var ws = wb.Worksheets.Add(sayfaAdi);
            int kolonSayisi = Math.Max(1, dt.Columns.Count);

            ws.Cell(1, 1).Value = baslik;
            ws.Range(1, 1, 1, kolonSayisi).Merge();
            ws.Cell(1, 1).Style.Font.Bold = true;
            ws.Cell(1, 1).Style.Font.FontSize = 13;
            ws.Cell(1, 1).Style.Font.FontColor = XLColor.White;
            ws.Range(1, 1, 1, kolonSayisi).Style.Fill.BackgroundColor = XLColor.FromArgb(15, 23, 42);
            ws.Row(1).Height = 26;
            ws.Cell(1, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

            for (int c = 0; c < dt.Columns.Count; c++)
            {
                var cell = ws.Cell(3, c + 1);
                cell.Value = dt.Columns[c].ColumnName;
                cell.Style.Font.Bold = true;
                cell.Style.Font.FontColor = XLColor.White;
                cell.Style.Fill.BackgroundColor = XLColor.FromArgb(37, 99, 235);
            }

            int satirNo = 4;
            foreach (DataRow row in dt.Rows)
            {
                for (int c = 0; c < dt.Columns.Count; c++)
                {
                    var cell = ws.Cell(satirNo, c + 1);
                    HucreDegeriYaz(cell, row[c]);
                    if (dt.Columns[c].ColumnName.Contains("TL", StringComparison.OrdinalIgnoreCase) && row[c] is decimal)
                        cell.Style.NumberFormat.Format = "#,##0.00";
                }

                if (satirNo % 2 == 1)
                    ws.Range(satirNo, 1, satirNo, kolonSayisi).Style.Fill.BackgroundColor = XLColor.FromArgb(241, 245, 249);
                satirNo++;
            }

            if (dt.Columns.Count > 0)
            {
                int sonSatir = Math.Max(3, satirNo - 1);
                ws.Range(3, 1, sonSatir, kolonSayisi).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Range(3, 1, sonSatir, kolonSayisi).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            }

            try
            {
                ws.Columns().AdjustToContents();
            }
            catch
            {
                for (int c = 1; c <= kolonSayisi; c++) ws.Column(c).Width = 20;
            }
        }

        private static void HucreDegeriYaz(IXLCell hucre, object? deger)
        {
            if (deger == null || deger == DBNull.Value)
                hucre.Value = "-";
            else if (deger is int i)
                hucre.Value = i;
            else if (deger is long l)
                hucre.Value = l;
            else if (deger is decimal dec)
                hucre.Value = dec;
            else if (deger is double dbl)
                hucre.Value = dbl;
            else if (deger is DateTime dt)
                hucre.Value = dt;
            else if (deger is bool b)
                hucre.Value = b ? "Evet" : "Hayır";
            else
                hucre.Value = deger.ToString() ?? "";
        }

        public static void PdfOlarakKaydet(
            string dosyaYolu,
            (int toplamCihaz, int hurdaCihaz, int acikAriza, int islemdeAriza, int cozulenAriza, int toplamBakim, decimal toplamMaliyet) ozet,
            DataTable birimTablo,
            DataTable turTablo,
            DataTable arizaTablo)
        {
            var bolumler = new List<(string Baslik, DataTable Tablo)>
            {
                ("1. Birim Bazlı Envanter Dağılımı", birimTablo),
                ("2. Tür Bazlı Envanter Dağılımı", turTablo),
                ("3. En Çok Arıza Yapan Cihazlar ve Toplam Maliyetleri", arizaTablo)
            };

            int aktifBolum = 0;
            int aktifSatir = 0;
            bool ilkSayfa = true;
            int sayfaNo = 1;

            using var pd = new PrintDocument();
            pd.DocumentName = "Bilgi Islem Envanter Ozet Raporu";
            pd.DefaultPageSettings.Margins = new Margins(45, 45, 45, 45);
            pd.PrintController = new StandardPrintController();

            pd.PrintPage += (s, e) =>
            {
                if (e.Graphics == null) return;
                Graphics g = e.Graphics;
                Rectangle alan = e.MarginBounds;
                float y = alan.Top;

                using var fBaslik = new Font("Segoe UI", 15f, FontStyle.Bold);
                using var fAlt = new Font("Segoe UI", 8.5f);
                using var fBolum = new Font("Segoe UI", 11f, FontStyle.Bold);
                using var fKpiEtiket = new Font("Segoe UI", 8f, FontStyle.Bold);
                using var fKpiDeger = new Font("Segoe UI", 13f, FontStyle.Bold);
                using var fTabloBaslik = new Font("Segoe UI", 8.5f, FontStyle.Bold);
                using var fHucre = new Font("Segoe UI", 8.5f);

                using var brLacivert = new SolidBrush(Color.FromArgb(15, 23, 42));
                using var brMavi = new SolidBrush(Color.FromArgb(37, 99, 235));
                using var brAcikGri = new SolidBrush(Color.FromArgb(241, 245, 249));
                using var brKoyuMetin = new SolidBrush(Color.FromArgb(30, 41, 59));
                using var brSolukMetin = new SolidBrush(Color.FromArgb(100, 116, 139));
                using var penCizgi = new Pen(Color.FromArgb(203, 213, 225), 1f);

                if (ilkSayfa)
                {
                    // Üst Kapak Şeridi
                    g.FillRectangle(brLacivert, alan.Left, y, alan.Width, 68);
                    g.DrawString("BİLGİ İŞLEM ENVANTER SİSTEMİ", fBaslik, Brushes.White, alan.Left + 16, y + 12);
                    g.DrawString("Özet Envanter, Arıza ve Maliyet Raporu", fAlt, Brushes.LightSteelBlue, alan.Left + 18, y + 42);

                    string sagBilgi = $"Tarih: {DateTime.Now:dd.MM.yyyy HH:mm}\nHazırlayan: {LoginForm.AktifKullaniciAd} (@{LoginForm.AktifKullaniciAdi})\nRol: {LoginForm.AktifKullaniciRol}";
                    var sagFormat = new StringFormat { Alignment = StringAlignment.Far };
                    g.DrawString(sagBilgi, fAlt, Brushes.White, new RectangleF(alan.Left, y + 12, alan.Width - 16, 52), sagFormat);
                    y += 84;

                    // KPI Özet Kartları (2 satır x 3 sütun)
                    var kartlar = new (string Etiket, string Deger, Color Renk)[]
                    {
                        ("TOPLAM CİHAZ (HURDA)", $"{ozet.toplamCihaz} ({ozet.hurdaCihaz})", Color.FromArgb(37, 99, 235)),
                        ("AÇIK ARIZA", ozet.acikAriza.ToString(), Color.FromArgb(220, 38, 38)),
                        ("İŞLEMDEKİ ARIZA", ozet.islemdeAriza.ToString(), Color.FromArgb(217, 119, 6)),
                        ("ÇÖZÜLEN / TESLİM", ozet.cozulenAriza.ToString(), Color.FromArgb(16, 185, 129)),
                        ("TOPLAM BAKIM", ozet.toplamBakim.ToString(), Color.FromArgb(124, 58, 237)),
                        ("TOPLAM ARIZA MALİYETİ", $"{ozet.toplamMaliyet:N2} TL", Color.FromArgb(15, 23, 42))
                    };

                    float kartBosluk = 10f;
                    float kartGenislik = (alan.Width - kartBosluk * 2) / 3f;
                    float kartYukseklik = 50f;

                    for (int i = 0; i < kartlar.Length; i++)
                    {
                        int satir = i / 3;
                        int sutun = i % 3;
                        float kx = alan.Left + sutun * (kartGenislik + kartBosluk);
                        float ky = y + satir * (kartYukseklik + 8f);

                        g.FillRectangle(brAcikGri, kx, ky, kartGenislik, kartYukseklik);
                        g.DrawRectangle(penCizgi, kx, ky, kartGenislik, kartYukseklik);
                        using var brSerit = new SolidBrush(kartlar[i].Renk);
                        g.FillRectangle(brSerit, kx, ky, 5, kartYukseklik);

                        g.DrawString(kartlar[i].Etiket, fKpiEtiket, brSolukMetin, kx + 12, ky + 6);
                        g.DrawString(kartlar[i].Deger, fKpiDeger, brKoyuMetin, kx + 12, ky + 22);
                    }

                    y += kartYukseklik * 2 + 26;
                    ilkSayfa = false;
                }

                // Tabloları Sırayla Çiz
                while (aktifBolum < bolumler.Count)
                {
                    var (baslik, dt) = bolumler[aktifBolum];

                    if (y + 62 > alan.Bottom - 25)
                    {
                        e.HasMorePages = true;
                        break;
                    }

                    if (aktifSatir == 0)
                    {
                        g.DrawString(baslik, fBolum, brLacivert, alan.Left, y);
                        y += 24;
                    }

                    int kolonSayisi = Math.Max(1, dt.Columns.Count);
                    float kolonGenislik = (float)alan.Width / kolonSayisi;

                    // Tablo Başlık Satırı
                    g.FillRectangle(brMavi, alan.Left, y, alan.Width, 24);
                    for (int c = 0; c < dt.Columns.Count; c++)
                    {
                        var rect = new RectangleF(alan.Left + c * kolonGenislik + 5, y + 4, kolonGenislik - 8, 18);
                        g.DrawString(dt.Columns[c].ColumnName, fTabloBaslik, Brushes.White, rect);
                    }
                    y += 24;

                    if (dt.Rows.Count == 0)
                    {
                        g.DrawString("Kayıt bulunmamaktadır.", fHucre, brSolukMetin, alan.Left + 6, y + 4);
                        y += 28;
                        aktifBolum++;
                        aktifSatir = 0;
                        continue;
                    }

                    bool sayfaDoldu = false;
                    while (aktifSatir < dt.Rows.Count)
                    {
                        if (y + 22 > alan.Bottom - 25)
                        {
                            e.HasMorePages = true;
                            sayfaDoldu = true;
                            break;
                        }

                        if (aktifSatir % 2 == 1)
                            g.FillRectangle(brAcikGri, alan.Left, y, alan.Width, 21);

                        for (int c = 0; c < dt.Columns.Count; c++)
                        {
                            object val = dt.Rows[aktifSatir][c];
                            string metin = val == DBNull.Value
                                ? "-"
                                : (val is decimal dec ? dec.ToString("N2") : val.ToString() ?? "-");

                            var rect = new RectangleF(alan.Left + c * kolonGenislik + 5, y + 3, kolonGenislik - 8, 16);
                            g.DrawString(metin, fHucre, brKoyuMetin, rect);
                        }

                        g.DrawLine(penCizgi, alan.Left, y + 21, alan.Right, y + 21);
                        y += 21;
                        aktifSatir++;
                    }

                    if (sayfaDoldu) break;

                    y += 18;
                    aktifBolum++;
                    aktifSatir = 0;
                }

                // Alt Bilgi
                g.DrawLine(penCizgi, alan.Left, alan.Bottom - 16, alan.Right, alan.Bottom - 16);
                g.DrawString($"Bilgi İşlem Envanter Sistemi  •  Sayfa {sayfaNo}", fAlt, brSolukMetin, alan.Left, alan.Bottom - 12);
                sayfaNo++;
            };

            bool pdfYaziciVar = false;
            foreach (string yazici in PrinterSettings.InstalledPrinters)
            {
                if (yazici.Equals("Microsoft Print to PDF", StringComparison.OrdinalIgnoreCase))
                {
                    pdfYaziciVar = true;
                    break;
                }
            }

            if (pdfYaziciVar)
            {
                pd.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                pd.PrinterSettings.PrintToFile = true;
                pd.PrinterSettings.PrintFileName = dosyaYolu;
                pd.Print();
            }
            else
            {
                using var dlg = new System.Windows.Forms.PrintDialog { Document = pd };
                if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    pd.Print();
            }
        }
    }
}