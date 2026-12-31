namespace OgrenciYasamAsistani;

internal record CalismaSatiri(int CalismaKaydiId, DateOnly Tarih, int SureSaniye)
{
    public string Ozet => $"{Tarih:dd.MM.yyyy}     ·     {CalismaOzeti.Sure(SureSaniye)}";
}

internal record HaftalikCalisma(int DersId, string DersAdi, string? DonemAdi, int? HedefId,
    int HedefDakika, long GunSaniye, long HaftaSaniye)
{
    public string Ders => DonemAdi == null ? DersAdi : $"{DersAdi} · {DonemAdi}";
    internal long HedefSaniye => HedefDakika * 60L;
    public string Hedef => HedefId == null ? "Belirlenmedi" : CalismaOzeti.Sure(HedefSaniye);
    public string Calisilan => CalismaOzeti.Sure(HaftaSaniye);
    public string Kalan => HedefId == null ? "—" : HaftaSaniye >= HedefSaniye
        ? "Tamamlandı" : CalismaOzeti.Sure(HedefSaniye - HaftaSaniye);
    public int Yuzde => CalismaOzeti.Yuzde(HaftaSaniye, HedefSaniye);
}

internal static class CalismaOzeti
{
    public static string Adres(DateTime tarih) =>
        FormattableString.Invariant($"api/calismalar/haftalik?tarih={tarih:yyyy-MM-dd}");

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

    public static (long Toplam, long Hedef, long Ilerleme) Toplamlar(List<HaftalikCalisma> dersler)
    {
        // Bir dersteki fazla çalışma diğer dersin eksiğini kapatmaz.
        return (dersler.Sum(d => d.HaftaSaniye), dersler.Sum(d => d.HedefSaniye),
            dersler.Sum(d => Math.Min(d.HaftaSaniye, d.HedefSaniye)));
    }

    public static string Hafta(List<HaftalikCalisma> dersler, bool kalanGoster = false)
    {
        var (toplam, hedef, ilerleme) = Toplamlar(dersler);
        if (hedef == 0) return $"Haftalık çalışma   {Sure(toplam)}   ·   Hedef belirlenmedi";

        var ozet = $"Haftalık çalışma   {Sure(toplam)}   ·   Hedef   {Sure(hedef)}   ·   İlerleme   %{Yuzde(ilerleme, hedef)}";
        if (kalanGoster)
            ozet += Environment.NewLine + "Hedefler için kalan süre   " + Sure(hedef - ilerleme);
        return ozet;
    }
}
