using System.ComponentModel.DataAnnotations;

namespace OgrenciYasamAsistani.Api.Models
{
    public class GorevBaslikIstegi
    {
        // Başlık boş olamaz ve 150 karakteri geçemez.
        [Required, MaxLength(150)]
        public required string Baslik { get; set; }
    }
}
