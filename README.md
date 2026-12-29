# Bilgi İşlem Envanter ve Arıza Takip Sistemi

C# (.NET 10 Windows Forms), Microsoft SQL Server ve Gemini AI entegrasyonu ile geliştirilmiş, Nesne Yönelimli Programlama (OOP) prensiplerine dayalı kurumsal Bilgi İşlem (BT) Envanter, Arıza, Bakım ve Raporlama otomasyonu.

## Öne Çıkan Özellikler

- **Güvenli Giriş ve Kayıt Sistemi (`LoginForm`):** SHA-256 şifreleme ile SQL Server tabanlı kullanıcı doğrulama, rol bilgisi ve yeni kullanıcı kayıt ekranı. *(Varsayılan giriş: `admin` / `1234`)*
- **Cihaz ve Envanter Yönetimi:** Bilgisayar, Yazıcı ve Ağ Cihazı türlerine göre özelleştirilmiş kayıt, güncelleme, arama, birim/tür filtreleme, amortisman hesabı ve log kaydı tutarak hurdaya ayırma.
- **Kamera ile AI Parça Tanıma (`KameraParcaTanimaForm`):** `AForge.Video.DirectShow` ve Iriun Webcam (iPhone/Webcam) desteğiyle canlı görüntüden veya fotoğraftan Gemini AI kullanarak donanımı otomatik tanıma, alanları düzenleme ve doğrudan envantere kaydetme.
- **Arıza Takip, Teslim Geçmişi ve AI Arıza Analizi (`YapayZekaServisi`):** Arıza açma, teknisyen atama, maliyet takibi, renkli durum gösterimi, kullanıcıya geri teslim arşivi ve Gemini AI ile 4 aşamalı teknik arıza analizi (tek tıkla çözüm notuna aktarma).
- **Periyodik Bakım ve Gecikenler Takibi:** Cihaz türüne göre otomatik bakım periyodu hesaplama ve geciken/yaklaşan bakımları kırmızı-sarı renk kodlarıyla vurgulama.
- **Özet Raporlar ve Dışa Aktarım (`RaporDisaAktarici`):** Canlı KPI kartları, birim/tür/en çok arıza yapan cihaz tabloları, tek tıkla **Excel (`.xlsx` — ClosedXML)** ve **PDF (`PrintDocument`)** rapor oluşturma.
- **Güvenli API Anahtarı Yönetimi:** Gemini API anahtarı kaynak koduna gömülmez; uygulama içindeki **AI Key** penceresinden yalnızca yerel makinedeki `ai_api_key.txt` dosyasına kaydedilir.

## Kullanılan Teknolojiler ve Mimari

- **Dil & Framework:** C#, .NET 10, Windows Forms
- **Veritabanı:** Microsoft SQL Server (`Microsoft.Data.SqlClient`)
- **Kütüphaneler:** `ClosedXML` (Excel), `AForge.Video` & `AForge.Video.DirectShow` (Kamera), `System.Net.Http` & `System.Text.Json` (Gemini REST API)
- **OOP Yapısı:** Kalıtım (`Cihaz` -> `Bilgisayar`, `Yazici`, `AgCihazi`), Çok Biçimlilik (`OzetBilgiGetir`, `SonrakiBakimTarihiHesapla`), Kapsülleme, Operatör Aşırı Yükleme (`Maliyet` sınıfında `+` ve `>`), `IDisposable` ve dosya loglama (`sistem_log.txt`).

## Kurulum ve Çalıştırma

1. SQL Server üzerinde `database_setup.sql.txt` betiğini çalıştırarak `BilgiIslemEnvanterDB` veritabanını oluşturun.
2. `VeritabaniYardimcisi.cs` içindeki bağlantı dizesini kendi SQL Server örneğinize göre kontrol edin.
3. Projeyi Visual Studio ile açıp çalıştırın ve `admin` / `1234` bilgileriyle giriş yapın.
4. AI özelliklerini kullanmak için sağ üstteki **AI Key** butonundan Gemini API anahtarınızı kaydedin.
