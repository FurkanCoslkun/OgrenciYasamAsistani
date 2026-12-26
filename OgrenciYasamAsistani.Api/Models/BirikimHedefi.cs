using System.ComponentModel.DataAnnotations;

namespace OgrenciYasamAsistani.Api.Models;

public class BirikimHedefi
{
    public int BirikimHedefiId { get; set; }
    [MaxLength(100)] public required string HedefAdi { get; set; }
    public decimal HedefTutar { get; set; }
    public int FinansHesabiId { get; set; }
    public FinansHesabi FinansHesabi { get; set; } = null!;
    public DateOnly? HedefTarihi { get; set; }
}

public record BirikimIstegi(string HedefAdi, decimal HedefTutar, int FinansHesabiId, DateOnly? HedefTarihi);
