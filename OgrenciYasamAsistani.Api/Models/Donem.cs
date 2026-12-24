using System.ComponentModel.DataAnnotations;

namespace OgrenciYasamAsistani.Api.Models;

public class Donem
{
    public int DonemId { get; set; }
    public bool AktifMi { get; set; }

    [MaxLength(60)]
    public required string DonemAdi { get; set; } // Örneğin 2026-2027 Güz
}

public record DonemIstegi([Required, MaxLength(60)] string DonemAdi);
