using System.ComponentModel.DataAnnotations;

namespace OgrenciYasamAsistani.Api.Models;

public class DersKaynagi
{
    public int DersKaynagiId { get; set; }
    public int DersId { get; set; }
    public Ders Ders { get; set; } = null!;
    [MaxLength(150)]
    public required string Baslik { get; set; }
    [MaxLength(20)]
    public required string KaynakTuru { get; set; }
    [MaxLength(4000)]
    public required string Icerik { get; set; }
}

public record KaynakIstegi(int DersId, [Required, MaxLength(150)] string Baslik,
    [Required, MaxLength(20)] string KaynakTuru, [Required, MaxLength(4000)] string Icerik);
