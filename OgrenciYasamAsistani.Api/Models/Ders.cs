using System.ComponentModel.DataAnnotations;

namespace OgrenciYasamAsistani.Api.Models
{
    public class Ders
    {
        public int DersId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore]
        public int KullaniciId { get; set; } // Dönem seçilmemiş dersin de sahibi vardır.

        [MaxLength(100)]
        public required string DersAdi { get; set; }

        // Daha önce eklenen derslere de sonradan dönem ve limit atanabilir.
        public int? DonemId { get; set; }
        public Donem? Donem { get; set; }
        public int? DevamsizlikLimiti { get; set; }
    }
}
