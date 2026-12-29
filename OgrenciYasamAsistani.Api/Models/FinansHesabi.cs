using System.ComponentModel.DataAnnotations;

namespace OgrenciYasamAsistani.Api.Models;

public class FinansHesabi
{
    public int FinansHesabiId { get; set; }
    public int KullaniciId { get; set; }
    [MaxLength(80)] public required string HesapAdi { get; set; }
    [MaxLength(10)] public required string HesapTuru { get; set; }
    public decimal BaslangicBakiyesi { get; set; } // Güncel bakiye, hareketlerden hesaplanır.
}

public record HesapIstegi(string HesapAdi, string HesapTuru, decimal BaslangicBakiyesi);
