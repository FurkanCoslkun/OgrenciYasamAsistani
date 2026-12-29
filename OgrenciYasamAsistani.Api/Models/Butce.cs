namespace OgrenciYasamAsistani.Api.Models;

public class Butce
{
    public int ButceId { get; set; }
    public int KullaniciId { get; set; }
    // Kategori boşsa limit o ayın bütün giderleri için geçerlidir.
    public int? GelirGiderKategoriId { get; set; }
    public GelirGiderKategori? Kategori { get; set; }
    public int Yil { get; set; }
    public int Ay { get; set; }
    public decimal LimitTutar { get; set; }
}

public record ButceIstegi(int? GelirGiderKategoriId, int Yil, int Ay, decimal LimitTutar);
