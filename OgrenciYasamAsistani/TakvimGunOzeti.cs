namespace OgrenciYasamAsistani
{
    // API'den gelen tek bir günün görev sayılarını tutar.
    internal class TakvimGunOzeti
    {
        public DateOnly Tarih { get; set; }
        public int ToplamGorev { get; set; }
        public int TamamlananGorev { get; set; }
    }
}
