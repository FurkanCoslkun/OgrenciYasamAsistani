using System.ComponentModel.DataAnnotations;

namespace OgrenciYasamAsistani.Api.Models
{
    public class Ders
    {
        public int DersId { get; set; }

        [MaxLength(100)]
        public required string DersAdi { get; set; } //required ile null olmasını engelledik. adını vermek gerekiyor.
    }
}
