using System.ComponentModel.DataAnnotations;

namespace OgrenciYasamAsistani.Api.Models;

public class Donem
{
    public int DonemId { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public int KullaniciId { get; set; } // API bu değeri oturumdan alır.
    public bool AktifMi { get; set; }

    [MaxLength(60)]
    public required string DonemAdi { get; set; } // Örneğin 2026-2027 Güz
}

public record DonemIstegi([Required, MaxLength(60)] string DonemAdi);
