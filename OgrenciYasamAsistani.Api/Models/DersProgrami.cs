using System.ComponentModel.DataAnnotations;

namespace OgrenciYasamAsistani.Api.Models;

public class DersProgrami
{
    public int DersProgramiId { get; set; }
    public int DersId { get; set; }
    public Ders Ders { get; set; } = null!;
    public DayOfWeek Gun { get; set; }
    public TimeOnly BaslangicSaati { get; set; }
    public TimeOnly BitisSaati { get; set; }
    [MaxLength(80)]
    public string? Derslik { get; set; }
}

public record ProgramIstegi(int DersId, DayOfWeek? Gun, TimeOnly? BaslangicSaati,
    TimeOnly? BitisSaati, [MaxLength(80)] string? Derslik);
