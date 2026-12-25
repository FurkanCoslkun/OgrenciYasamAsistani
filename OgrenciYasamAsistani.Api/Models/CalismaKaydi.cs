namespace OgrenciYasamAsistani.Api.Models;

public class CalismaKaydi
{
    public int CalismaKaydiId { get; set; }
    public int DersId { get; set; }
    public Ders Ders { get; set; } = null!;
    public DateOnly Tarih { get; set; }
    public int SureSaniye { get; set; } // Elle girilen ve ölçülen süreler aynı birimde tutulur.
}

public record CalismaIstegi(int DersId, DateOnly Tarih, int SureSaniye);
