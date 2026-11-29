using System.ComponentModel.DataAnnotations;

namespace OgrenciYasamAsistani.Api.Models
{
    public class DersEklemeIstegi
    {
        [Required]       // Ders adı girilmesi zorunlu.
        [MaxLength(100)] // En fazla 100 karakter kabul edilir.
        public required string DersAdi { get; set; }
    }
}