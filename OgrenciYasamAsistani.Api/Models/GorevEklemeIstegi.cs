using System.ComponentModel.DataAnnotations;

namespace OgrenciYasamAsistani.Api.Models
{
    public class GorevEklemeIstegi
    {
        [Required, MaxLength(150)]
        public required string Baslik { get; set; }

        public int? DersId { get; set; } // Kişisel görevlerde boş kalabilir.

        [Required, MinLength(1)]
        public required DateOnly[] Tarihler { get; set; } // Takvimde seçilen günler.
    }
}
