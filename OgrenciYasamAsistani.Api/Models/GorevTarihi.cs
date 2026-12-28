using Microsoft.EntityFrameworkCore;

namespace OgrenciYasamAsistani.Api.Models
{
    // Aynı görevin aynı gün için ikinci bir tarih kaydı olamaz.
    [Index(nameof(GorevId), nameof(Tarih), IsUnique = true)]
    public class GorevTarihi
    {
        public int GorevTarihiId { get; set; }
        public int GorevId { get; set; } // Tarihin bağlı olduğu görev.
        [System.Text.Json.Serialization.JsonIgnore]
        public Gorev Gorev { get; set; } = null!;
        public DateOnly Tarih { get; set; }
        public bool TamamlandiMi { get; set; } // Sadece bu günün tamamlanma durumu.
    }
}
