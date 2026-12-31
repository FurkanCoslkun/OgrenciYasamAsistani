using System.Net.Http.Json;
using System.Text.Json.Nodes;

internal static class Senaryolar
{
    public static async Task Calistir(Uri adres)
    {
        using var a = new HttpClient { BaseAddress = adres };
        using var b = new HttpClient { BaseAddress = adres };
        await Istek(a, "GET", "donemler", 401);
        await Giris(a, "ogrenci1@example.com");
        await Giris(b, "ogrenci2@example.com");
        int donem = await Ekle(a, "donemler", new { donemAdi = "Güz" }, "donemId");
        int diger = await Ekle(b, "donemler", new { donemAdi = "Güz" }, "donemId");
        await Guncelle(a, $"donemler/{donem}/aktif");
        await Guncelle(b, $"donemler/{diger}/aktif");
        await Guncelle(a, $"donemler/{donem}", new { donemAdi = "Güz 2026" });
        int ders = await Ekle(a, "dersler", new { dersAdi = "Mat", donemId = donem }, "dersId");
        await Guncelle(a, $"dersler/{ders}", new { dersAdi = "Matematik", donemId = donem, devamsizlikLimiti = 5 });
        await Sil(a, $"donemler/{donem}", 409);
        await Istek(b, "POST", "dersler", 400, new { dersAdi = "Mat", donemId = donem });
        await Sil(b, $"dersler/{ders}", 404);
        Kontrol((await Liste(b, "dersler")).Count == 0, "İkinci hesabın dersleri");
        Kontrol((await Liste(b, "donemler")).Single()!["donemAdi"]!.GetValue<string>() == "Güz", "Dönem ayrımı");
        Console.WriteLine("Geçti: kimlik, iki öğrenci ve aynı adlı dönemler.");

        DateOnly gun = DateOnly.FromDateTime(DateTime.Today);
        await Okul(a, b, donem, ders, gun);
        await Takvim(a, b, ders, gun);
        await Calisma(a, b, ders, gun);
        await Finans(a, b, gun);
        await Sil(a, $"dersler/{ders}");
        await Sil(a, $"donemler/{donem}");
        await Sil(b, $"donemler/{diger}");
        Kontrol((await Liste(a, "dersler")).Count == 0 && (await Liste(a, "donemler")).Count == 0, "Temizlik");
        Console.WriteLine("Tüm API senaryoları geçti.");
    }

    static async Task Okul(HttpClient a, HttpClient b, int donem, int ders, DateOnly gun)
    {
        var saat = new { dersId = ders, gun = gun.DayOfWeek, baslangicSaati = "09:00:00", bitisSaati = "10:00:00", derslik = "A" };
        int p = await Ekle(a, "dersprogrami", saat, "dersProgramiId");
        await Istek(a, "POST", "dersprogrami", 409, saat);
        await Guncelle(a, $"dersprogrami/{p}", saat with { derslik = "B" });
        var bugun = await Al(a, $"dersprogrami/gunluk?tarih={gun:yyyy-MM-dd}");
        Kontrol(bugun["dersler"]![0]!["derslik"]!.GetValue<string>() == "B" &&
            (await Liste(a, $"dersprogrami?donemId={donem}")).Count == 1, "Ders programı");
        var kaynak = new { dersId = ders, baslik = "Not", kaynakTuru = "Not", icerik = "Ders notu" };
        int k = await Ekle(a, "derskaynaklari", kaynak, "dersKaynagiId");
        await Guncelle(a, $"derskaynaklari/{k}", kaynak with { kaynakTuru = "Web", icerik = "https://example.org" });
        Kontrol((await Liste(a, $"derskaynaklari?dersId={ders}")).Single()!["kaynakTuru"]!.GetValue<string>() == "Web", "Kaynak");
        var kayit = new { dersId = ders, tarih = gun, dersSaati = 2 };
        int dev = await Ekle(a, "devamsizlik", kayit, "devamsizlikKaydiId");
        await Guncelle(a, $"devamsizlik/{dev}", kayit with { dersSaati = 6 });
        Kontrol((await Liste(a, "devamsizlik/ozet")).Single()!["kalan"]!.GetValue<long>() == -1, "Devamsızlık aşımı");
        await Istek(a, "POST", "devamsizlik", 400, kayit with { tarih = gun.AddDays(1) });
        await Sil(a, $"dersler/{ders}", 409);
        foreach (string yol in new[] { $"dersprogrami/{p}", $"derskaynaklari/{k}", $"devamsizlik/{dev}" })
        {
            await Sil(b, yol, 404);
            await Sil(a, yol);
        }
        Kontrol((await Liste(a, "devamsizlik/ozet")).Single()!["kalan"]!.GetValue<long>() == 5, "Devamsızlık silme");
        Console.WriteLine("Geçti: ders programı, çakışma, kaynaklar ve devamsızlık.");
    }

    static async Task Takvim(HttpClient a, HttpClient b, int ders, DateOnly gun)
    {
        DateOnly pazartesi = gun.AddDays(-((int)gun.DayOfWeek + 6) % 7);
        DateOnly pazar = pazartesi.AddDays(6), sonraki = pazar.AddDays(1);
        string hafta = $"gorevler/haftalik?pazartesi={pazartesi:yyyy-MM-dd}";
        string gunluk = $"gorevler/gunluk?tarih={pazar:yyyy-MM-dd}";
        string ozet = $"gorevler/takvim-ozeti?baslangic={pazar:yyyy-MM-dd}&bitis={sonraki:yyyy-MM-dd}";
        var kayit = new { dersId = ders, baslik = "Ödev", tarihler = new[] { pazar, sonraki, pazar } };
        await Istek(b, "POST", "gorevler", 400, kayit);
        int id = await Ekle(a, "gorevler", kayit, "gorevId");
        var satir = (await Liste(a, gunluk)).Single()!;
        int tarihId = satir["gorevTarihiId"]!.GetValue<int>();
        Kontrol(JsonNode.DeepEquals(satir, (await Liste(a, hafta)).Single()), "Günlük ve haftalık kayıt");
        await Guncelle(a, $"gorevler/{id}/baslik", new { baslik = "Sınav" });
        await Guncelle(a, $"gorevler/tarihler/{tarihId}/durum", new { tamamlandiMi = true });
        var diger = (await Liste(a, $"gorevler/haftalik?pazartesi={sonraki:yyyy-MM-dd}")).Single()!;
        Kontrol(diger["baslik"]!.GetValue<string>() == "Sınav" && !diger["tamamlandiMi"]!.GetValue<bool>(), "Ortak başlık, bağımsız durum");
        var gunler = await Liste(a, ozet);
        Kontrol(gunler.Count == 2 && gunler[0]!["tamamlananGorev"]!.GetValue<int>() == 1, "Takvim özeti");
        foreach (var yol in new[] { gunluk, hafta, ozet }) Kontrol((await Liste(b, yol)).Count == 0, yol);
        await Sil(b, $"gorevler/{id}", 404);
        await Sil(a, $"gorevler/tarihler/{tarihId}");
        await Sil(a, $"gorevler/tarihler/{diger["gorevTarihiId"]}", 409);
        await Sil(a, $"gorevler/{id}");
        Kontrol((await Liste(a, ozet)).Count == 0, "Tüm tarihleri silme");
        int tek = await Ekle(a, "gorevler", new { baslik = "Kişisel", tarihler = new[] { gun } }, "gorevId");
        Kontrol((await Liste(a, "gorevler/liste?filtre=bugun")).Single()!["gorevId"]!.GetValue<int>() == tek, "Bugün filtresi");
        await Sil(a, $"gorevler/{tek}");
        Console.WriteLine("Geçti: takvim, tek ve çoklu görev, haftalar arası geçiş, düzenleme ve silme.");
    }

    static async Task Calisma(HttpClient a, HttpClient b, int ders, DateOnly gun)
    {
        var sure = new { dersId = ders, tarih = gun, sureSaniye = 1 };
        var hedef = new { dersId = ders, tarih = gun, hedefDakika = 30 };
        await Istek(a, "POST", "calismalar", 400, sure with { sureSaniye = 86401 });
        int s = await Ekle(a, "calismalar", sure, "calismaKaydiId");
        int h = await Ekle(a, "calismalar/hedefler", hedef, "calismaHedefiId");
        await Istek(a, "POST", "calismalar/hedefler", 409, hedef);
        await Guncelle(a, $"calismalar/{s}", sure with { sureSaniye = 3600 });
        await Guncelle(a, $"calismalar/hedefler/{h}", hedef with { hedefDakika = 60 });
        string yol = $"calismalar/haftalik?tarih={gun:yyyy-MM-dd}";
        var ozet = (await Liste(a, yol)).Single()!;
        Kontrol(ozet["haftaSaniye"]!.GetValue<long>() == 3600 && ozet["hedefDakika"]!.GetValue<int>() == 60, "Hafta");
        Kontrol((await Liste(b, yol)).Count == 0, "Çalışma ayrımı");
        await Sil(b, $"calismalar/{s}", 404);
        await Sil(a, $"calismalar/{s}");
        await Sil(a, $"calismalar/hedefler/{h}");
        Kontrol((await Liste(a, yol)).Single()!["haftaSaniye"]!.GetValue<long>() == 0, "Süre silme");
        Console.WriteLine("Geçti: çalışma süresi ve hedefler.");
    }

    static async Task Finans(HttpClient a, HttpClient b, DateOnly gun)
    {
        const string hesap = "finans/hesaplar", kategori = "finans/kategoriler", hareket = "finans/islemler",
            transfer = "finans/transferler", butce = "finans/butceler", birikim = "finans/birikimler";
        var banka = new { hesapAdi = "Banka", hesapTuru = "Banka", baslangicBakiyesi = 100 };
        int x = await Ekle(a, hesap, banka);
        int y = await Ekle(a, hesap, new { hesapAdi = "Cüzdan", hesapTuru = "Nakit", baslangicBakiyesi = 0 });
        await Guncelle(a, $"{hesap}/{x}", banka with { hesapAdi = "Kart" });
        var tur = new { kategoriAdi = "Deneme", islemTuru = "Gider" };
        int k = await Ekle(a, kategori, tur);
        await Guncelle(a, $"{kategori}/{k}", tur with { kategoriAdi = "Yemek testi" });
        int gelir = await Ekle(a, kategori, tur with { islemTuru = "Gelir" });
        var islem = new { finansHesabiId = x, gelirGiderKategoriId = k, tarih = gun, tutar = 10m };
        int g = await Ekle(a, hareket, islem with { gelirGiderKategoriId = gelir, tutar = 50m });
        int i = await Ekle(a, hareket, islem);
        await Guncelle(a, $"{hareket}/{i}", islem with { tutar = 15.25m });
        await Istek(a, "POST", hareket, 400, islem with { tutar = 1.001m });
        var aktar = new { kaynakHesapId = x, hedefHesapId = y, tarih = gun, tutar = 20 };
        await Istek(a, "POST", transfer, 400, aktar with { hedefHesapId = x });
        int t = await Ekle(a, transfer, aktar);
        await Guncelle(a, $"{transfer}/{t}", aktar with { tutar = 25 });
        var limit = new { yil = gun.Year, ay = gun.Month, gelirGiderKategoriId = k, limitTutar = 20 };
        int l = await Ekle(a, butce, limit);
        await Guncelle(a, $"{butce}/{l}", limit with { limitTutar = 10 });
        var plan = new { hedefAdi = "Kitap", finansHesabiId = y, hedefTutar = 100 };
        int h = await Ekle(a, birikim, plan);
        await Guncelle(a, $"{birikim}/{h}", plan with { hedefTutar = 50 });
        var ozet = await Al(a, "finans/ozet");
        Kontrol(ozet["toplamBakiye"]!.GetValue<decimal>() == 134.75m &&
            ozet["butceler"]![0]!["kalan"]!.GetValue<decimal>() == -5.25m &&
            ozet["birikimler"]![0]!["yuzde"]!.GetValue<decimal>() == 50, "Finans özeti");
        foreach (var yol in new[] { hesap, hareket, transfer, birikim, $"{butce}?yil={gun.Year}&ay={gun.Month}" })
            Kontrol((await Liste(b, yol)).Count == 0, "Finans ayrımı " + yol);
        await Sil(a, $"{hesap}/{x}", 409);
        await Sil(a, $"{kategori}/{k}", 409);
        foreach (var yol in new[] { $"{transfer}/{t}", $"{hareket}/{i}", $"{hareket}/{g}", $"{butce}/{l}",
            $"{birikim}/{h}", $"{kategori}/{k}", $"{kategori}/{gelir}", $"{hesap}/{x}", $"{hesap}/{y}" })
        {
            await Sil(b, yol, 404);
            await Sil(a, yol);
        }
        Kontrol((await Al(a, "finans/ozet"))["toplamBakiye"]!.GetValue<decimal>() == 0, "Finans temizliği");
        Console.WriteLine("Geçti: hesaplar, kategoriler, gelir, gider, transfer, bütçe ve birikim.");
    }

    static async Task Giris(HttpClient istemci, string email)
    {
        var sifre = "Test!9a" + Guid.NewGuid().ToString("N");
        var bilgi = new { email, sifre, adSoyad = "Test Öğrencisi" };
        await Istek(istemci, "POST", "kullanici/kayit", 201, bilgi);
        await Istek(istemci, "POST", "kullanici/kayit", 409, bilgi);
        var sonuc = await Istek(istemci, "POST", "kullanici/giris", 200, new { email, sifre });
        istemci.DefaultRequestHeaders.Authorization = new("Bearer", sonuc!["accessToken"]!.GetValue<string>());
        Kontrol((await Al(istemci, "kullanici/profil"))["email"]!.GetValue<string>() == email, "Profil");
    }

    static void Kontrol(bool dogru, string ad)
    {
        if (!dogru) throw new Exception($"Beklenmeyen sonuç: {ad}");
    }

    static async Task<JsonNode?> Istek(HttpClient c, string metot, string yol, int beklenen, object? veri = null)
    {
        using var istek = new HttpRequestMessage(new HttpMethod(metot), yol);
        if (veri != null) istek.Content = JsonContent.Create(veri);
        using var yanit = await c.SendAsync(istek);
        if ((int)yanit.StatusCode != beklenen)
            throw new Exception($"{metot} {yol}: beklenen {beklenen}, gelen {(int)yanit.StatusCode}");
        return beklenen is 200 or 201 ? await yanit.Content.ReadFromJsonAsync<JsonNode>() : null;
    }

    static async Task<JsonNode> Al(HttpClient c, string yol) => (await Istek(c, "GET", yol, 200))!;
    static async Task<JsonArray> Liste(HttpClient c, string yol) => (await Al(c, yol)).AsArray();
    static async Task<int> Ekle(HttpClient c, string yol, object veri, string alan = "id") =>
        (await Istek(c, "POST", yol, 201, veri))![alan]!.GetValue<int>();
    static Task Guncelle(HttpClient c, string yol, object? veri = null) => Istek(c, "PUT", yol, 204, veri);
    static Task Sil(HttpClient c, string yol, int kod = 204) => Istek(c, "DELETE", yol, kod);
}
