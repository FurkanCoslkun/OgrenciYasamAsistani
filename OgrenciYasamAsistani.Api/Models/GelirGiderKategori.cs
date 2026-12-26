using System.ComponentModel.DataAnnotations;

namespace OgrenciYasamAsistani.Api.Models;

public class GelirGiderKategori
{
    public int GelirGiderKategoriId { get; set; }
    [MaxLength(60)] public required string KategoriAdi { get; set; }
    [MaxLength(5)] public required string IslemTuru { get; set; }
}

public record KategoriIstegi(string KategoriAdi, string IslemTuru);
