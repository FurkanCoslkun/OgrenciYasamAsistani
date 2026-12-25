namespace OgrenciYasamAsistani.Api.Models;

public class CalismaHedefi
{
    public int CalismaHedefiId { get; set; }
    public int DersId { get; set; }
    public Ders Ders { get; set; } = null!;
    public DateOnly HaftaBaslangici { get; set; } // Haftanın pazartesi günü
    public int HedefDakika { get; set; }
}

public record HedefIstegi(int DersId, DateOnly Tarih, int HedefDakika);
