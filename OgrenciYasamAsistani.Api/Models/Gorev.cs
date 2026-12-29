using System.ComponentModel.DataAnnotations;

namespace OgrenciYasamAsistani.Api.Models
{
    public class Gorev
    {
        public int GorevId { get; set; }
        public int KullaniciId { get; set; } // Ders seçilmese de görev bir kullanıcıya aittir.

        [MaxLength(150)]
        public required string Baslik { get; set; }

        public int? DersId { get; set; } // Kişisel görevlerde ders seçimi isteğe bağlıdır.
        public Ders? Ders { get; set; }

        // Takvimde seçilen her gün için bu göreve bağlı bir kayıt tutulur.
        public List<GorevTarihi> Tarihler { get; set; } = new();
    }
}
