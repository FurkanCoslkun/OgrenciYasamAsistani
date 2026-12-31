namespace OgrenciYasamAsistani;

internal static class Hafta
{
    // DayOfWeek pazar için 0 döndürür. Pazartesiden itibaren geçen günleri çıkarırız.
    public static DateOnly Pazartesi(DateOnly tarih) =>
        tarih.AddDays(-(((int)tarih.DayOfWeek + 6) % 7));
}
