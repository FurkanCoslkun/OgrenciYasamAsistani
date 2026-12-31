namespace OgrenciYasamAsistani;

// Geçen süreyi sistem saatindeki değişimlerden bağımsız ölçer.
// Gece yarısını geçen ölçüm, ilk başlatıldığı güne kaydedilir.
internal sealed class CalismaKronometresi(TimeProvider saat)
{
    private long? baslangic;
    private TimeSpan biriken;
    public DateOnly? KayitGunu { get; private set; }
    public bool Calisiyor => baslangic.HasValue;
    private TimeSpan Sure => baslangic is long an ? biriken + saat.GetElapsedTime(an) : biriken;
    public int Saniye => (int)Math.Min(86400, Sure.TotalSeconds);
    public bool LimitDoldu => Saniye == 86400;
    public bool Kaydedilebilir => !Calisiyor && Saniye > 0;

    public void Baslat()
    {
        if (Calisiyor || LimitDoldu) return;
        KayitGunu ??= DateOnly.FromDateTime(saat.GetLocalNow().Date);
        baslangic = saat.GetTimestamp();
    }

    public void Durdur()
    {
        biriken = Sure;
        baslangic = null;
    }

    public void Sifirla()
    {
        baslangic = null;
        biriken = TimeSpan.Zero;
        KayitGunu = null;
    }
}
