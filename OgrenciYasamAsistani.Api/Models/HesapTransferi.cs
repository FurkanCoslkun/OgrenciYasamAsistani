using System.ComponentModel.DataAnnotations;

namespace OgrenciYasamAsistani.Api.Models;

public class HesapTransferi
{
    public int HesapTransferiId { get; set; }
    public int KaynakHesapId { get; set; }
    public FinansHesabi KaynakHesap { get; set; } = null!;
    public int HedefHesapId { get; set; }
    public FinansHesabi HedefHesap { get; set; } = null!;
    public decimal Tutar { get; set; }
    public DateOnly Tarih { get; set; }
    [MaxLength(250)] public string? Aciklama { get; set; }
}

public record TransferIstegi(int KaynakHesapId, int HedefHesapId, decimal Tutar,
    DateOnly Tarih, string? Aciklama);
