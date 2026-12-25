namespace OgrenciYasamAsistani;

internal record CalismaSatiri(int CalismaKaydiId, DateOnly Tarih, int SureSaniye)
{
    public string Ozet => $"{Tarih:dd.MM.yyyy}     ·     {CalismaOzeti.Sure(SureSaniye)}";
}

internal record HaftalikCalisma(int DersId, string DersAdi, string? DonemAdi, int? HedefId,
    int HedefDakika, long GunSaniye, long HaftaSaniye)
{
    public string Ders => DonemAdi == null ? DersAdi : $"{DersAdi} · {DonemAdi}";
    public string Hedef => HedefId == null ? "Belirlenmedi" : CalismaOzeti.Sure(HedefDakika * 60);
    public string Calisilan => CalismaOzeti.Sure(HaftaSaniye);
    public string Kalan => HedefId == null ? "—" : HaftaSaniye >= HedefDakika * 60
        ? "Tamamlandı" : CalismaOzeti.Sure(HedefDakika * 60 - HaftaSaniye);
    public int Yuzde => CalismaOzeti.Yuzde(HaftaSaniye, HedefDakika * 60);
}

internal static class CalismaOzeti
{
    public static string Adres(DateTime tarih) => $"api/calismalar/haftalik?tarih={tarih:yyyy-MM-dd}";

    // Süre 24 saati aşabildiği için haftalık toplamda saatleri sıfırlamayız.
    public static string Sure(long saniye)
    {
        var parcalar = new List<string>();
        if (saniye >= 3600) parcalar.Add($"{saniye / 3600} sa");
        if (saniye / 60 % 60 > 0) parcalar.Add($"{saniye / 60 % 60} dk");
        if (saniye % 60 > 0) parcalar.Add($"{saniye % 60} sn");
        return parcalar.Count == 0 ? "0 dk" : string.Join(" ", parcalar);
    }

    public static int Yuzde(long sure, long hedef) =>
        hedef == 0 ? 0 : (int)(Math.Min(sure, hedef) * 100 / hedef);

    public static string Hafta(List<HaftalikCalisma> dersler)
    {
        long toplam = dersler.Sum(d => d.HaftaSaniye);
        long hedef = dersler.Sum(d => d.HedefDakika * 60L);
        if (hedef == 0) return $"Haftalık çalışma   {Sure(toplam)}   ·   Hedef belirlenmedi";

        // Bir dersteki fazladan çalışma başka bir dersin hedefini tamamlamaz.
        long ilerleme = dersler.Sum(d => Math.Min(d.HaftaSaniye, d.HedefDakika * 60L));
        return $"Haftalık çalışma   {Sure(toplam)}   ·   Hedef   {Sure(hedef)}   ·   İlerleme   %{Yuzde(ilerleme, hedef)}";
    }
}
