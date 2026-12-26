using System.ComponentModel.DataAnnotations;

namespace OgrenciYasamAsistani.Api.Models;

public class GelirGiderIslemi
{
    public int GelirGiderIslemiId { get; set; }
    public int FinansHesabiId { get; set; }
    public FinansHesabi FinansHesabi { get; set; } = null!;
    public int GelirGiderKategoriId { get; set; }
    // İşlemin gelir mi gider mi olduğu kategoriden okunur.
    public GelirGiderKategori Kategori { get; set; } = null!;
    public decimal Tutar { get; set; }
    public DateOnly Tarih { get; set; }
    [MaxLength(250)] public string? Aciklama { get; set; }
}

public record IslemIstegi(int FinansHesabiId, int GelirGiderKategoriId, decimal Tutar,
    DateOnly Tarih, string? Aciklama);
