using System.Net.Mail;
using System.Text;
using DevExpress.XtraReports.UI;
using OgrenciYasamAsistani;

internal static class MasaustuTestleri
{
    [STAThread]
    static int Main()
    {
        try
        {
            Console.OutputEncoding = Encoding.UTF8;
            ApplicationConfiguration.Initialize();
            var pazartesi = new DateOnly(2026, 12, 28);
            Kontrol(Enumerable.Range(0, 7).All(gun => Hafta.Pazartesi(pazartesi.AddDays(gun)) == pazartesi)
                && Hafta.Pazartesi(pazartesi.AddDays(7)) == new DateOnly(2027, 1, 4), "Yıl değişiminde hafta sınırı");
            var dersler = new List<HaftalikCalisma> {
                new(1, "Matematik", "Güz", 1, 60, 7200, 7200),
                new(2, "Fizik", "Güz", 2, 60, 0, 0)
            };
            Kontrol(CalismaOzeti.Hafta(dersler).Contains("%50"), "Hedefler arası süre taşınmıyor");
            Kontrol(CalismaOzeti.Toplamlar(dersler) == (7200, 7200, 3600)
                && CalismaOzeti.Hafta(dersler, kalanGoster: true).EndsWith("1 sa"), "Ana sayfa ve raporun hedef hesabı");
            Kontrol(CalismaOzeti.Toplamlar([]) == (0, 0, 0), "Boş haftanın toplamları");
            Kontrol(dersler[0].Kalan == "Tamamlandı" && dersler[1].Kalan == "1 sa", "Hedefe kalan süre");
            Kontrol(CalismaOzeti.Sure(90061) == "25 sa 1 dk 1 sn", "24 saati aşan haftalık toplam");
            var dev = new DevamsizlikOzeti { DersAdi = "Matematik" };
            Kontrol(dev.Durum == "Limit yok", "Limitsiz ders");
            dev.DevamsizlikLimiti = 10;
            foreach (var (saat, durum) in new[] { (7, "Normal"), (8, "Kritik"), (10, "Limit doldu"), (11, "1 saat aşıldı") })
            {
                dev.Kullanilan = saat;
                dev.Kalan = 10 - saat;
                Kontrol(dev.Durum == durum && dev.KalanHak == Math.Max(0, 10 - saat), durum);
            }
            Kronometre();
            Raporlar(dersler, dev);
            return 0;
        }
        catch (Exception hata)
        {
            Console.Error.WriteLine(hata);
            return 1;
        }
    }

    static void Kontrol(bool sonuc, string ad)
    {
        if (!sonuc) throw new Exception("Başarısız: " + ad);
        Console.WriteLine("Geçti: " + ad);
    }

    sealed class TestSaati : TimeProvider
    {
        public override long TimestampFrequency => TimeSpan.TicksPerSecond;
        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
        public TimeSpan Gecen { get; set; }
        public override long GetTimestamp() => Gecen.Ticks;
        public override DateTimeOffset GetUtcNow() =>
            new DateTimeOffset(2026, 12, 31, 23, 59, 55, TimeSpan.Zero) + Gecen;
    }

    static void Kronometre()
    {
        var saat = new TestSaati();
        var sayac = new CalismaKronometresi(saat);
        sayac.Baslat();
        saat.Gecen += TimeSpan.FromMilliseconds(500);
        sayac.Durdur();
        Kontrol(!sayac.Kaydedilebilir, "Bir saniyeden kısa ölçüm");
        saat.Gecen += TimeSpan.FromMinutes(5);
        sayac.Baslat();
        saat.Gecen += TimeSpan.FromMilliseconds(1500);
        Kontrol(sayac.Calisiyor && !sayac.Kaydedilebilir, "Çalışırken kaydetme engeli");
        sayac.Durdur();
        Kontrol(sayac.Kaydedilebilir && sayac.Saniye == 2, "Duraklama ve devam etme");
        Kontrol(sayac.KayitGunu == new DateOnly(2026, 12, 31), "Gece yarısında ilk gün korunuyor");
        sayac.Baslat();
        saat.Gecen += TimeSpan.FromHours(25);
        sayac.Durdur();
        sayac.Baslat();
        Kontrol(sayac.Saniye == 86400 && !sayac.Calisiyor, "24 saat sınırı");
        sayac.Sifirla();
        Kontrol(sayac.KayitGunu == null && sayac.Saniye == 0 && !sayac.Kaydedilebilir, "Sıfırlama");
    }

    static void Raporlar(List<HaftalikCalisma> dersler, DevamsizlikOzeti dev)
    {
        var tarih = new DateOnly(2026, 12, 28);
        var gorev = new HaftalikGorevSatiri { GorevId = 1, Tarih = tarih, Baslik = "Ödev", TamamlandiMi = true };
        var pdf = Pdf(new HaftalikPlanRaporu(tarih, [gorev]), "Haftalık plan");
        Pdf(new HaftalikPlanRaporu(tarih, []), "Boş haftalık plan");
        Pdf(RaporIcerikleri.Calisma(dersler, "28 Aralık – 3 Ocak"), "Çalışma ve grafik");
        Pdf(RaporIcerikleri.Devamsizlik([dev], "Güz"), "Devamsızlık");
        Pdf(RaporIcerikleri.Butce([new(1, null, "Genel", 2026, 12, 100, 25, 75, 25)],
            [new(1, 1, "Nakit", 2, "Yol", "Gider", 25, tarih, null)], "Aralık"), "Bütçe");
        Pdf(RaporIcerikleri.Birikim([new(1, "Kitap", 100, 1, "Nakit", 25, null, 75, 25)], "Aralık"), "Birikim");
        Posta(pdf);
    }

    static byte[] Pdf(XtraReport rapor, string ad)
    {
        using (rapor)
        using (var akim = new MemoryStream())
        {
            rapor.CreateDocument();
            rapor.ExportToPdf(akim);
            var veri = akim.ToArray();
            Kontrol(rapor.Pages.Count > 0 && veri.AsSpan().StartsWith("%PDF-"u8) &&
                veri.AsSpan().IndexOf("%%EOF"u8) >= 0, ad + " PDF");
            return veri;
        }
    }

    static void Posta(byte[] pdf)
    {
        foreach (string gecersiz in new[] { "abc", "a@example.org,b@example.org", "a@example.org\r\nBcc:b@example.org" })
        {
            try { RaporEpostasi.Adres(gecersiz); }
            catch (FormatException) { continue; }
            throw new Exception("Geçersiz adres kabul edildi.");
        }
        using var posta = RaporEpostasi.Hazirla(RaporEpostasi.Adres("test@example.org"),
            RaporEpostasi.Adres("ogrenci@example.org"), "Haftalık plan", "Öğrenci", "plan.pdf", pdf);
        var klasor = Directory.CreateTempSubdirectory("oya-posta-");
        try
        {
            // Yalnızca yerel .eml üretir. SMTP bağlantısı veya parola kullanılmaz.
            using var istemci = new SmtpClient
            {
                DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory, PickupDirectoryLocation = klasor.FullName
            };
            istemci.Send(posta);
            string icerik = File.ReadAllText(klasor.GetFiles("*.eml").Single().FullName, Encoding.UTF8);
            Kontrol(icerik.Contains("application/pdf") && icerik.Contains("plan.pdf") &&
                icerik.Replace("\r", "").Replace("\n", "").Contains(Convert.ToBase64String(pdf)), "E-postadaki PDF birebir aynı");
        }
        finally { klasor.Delete(true); }
    }
}
