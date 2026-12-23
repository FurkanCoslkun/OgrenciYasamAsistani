using System.ComponentModel.DataAnnotations;

namespace OgrenciYasamAsistani.Api.Models;

public class DevamsizlikKaydi
{
    public int DevamsizlikKaydiId { get; set; }
    public int DersId { get; set; }
    public Ders Ders { get; set; } = null!;
    public DateOnly Tarih { get; set; }
    public int DersSaati { get; set; }
}

public record DevamsizlikIstegi(
    [Range(1, int.MaxValue)] int DersId,
    DateOnly Tarih,
    [Range(1, int.MaxValue)] int DersSaati);
