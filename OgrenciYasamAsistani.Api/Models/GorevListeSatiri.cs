namespace OgrenciYasamAsistani.Api.Models
{
    // Ekranlara dönen bir günlük görev kaydı. Veritabanında yeni bir tablo oluşturmaz.
    public class GorevListeSatiri
    {
        public int GorevTarihiId { get; set; }
        public int GorevId { get; set; }
        public required string Baslik { get; set; }
        public DateOnly Tarih { get; set; }
        public bool TamamlandiMi { get; set; }
        public int? DersId { get; set; }
        public string? DersAdi { get; set; }
    }
}
