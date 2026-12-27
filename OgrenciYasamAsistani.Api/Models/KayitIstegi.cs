using System.ComponentModel.DataAnnotations;

namespace OgrenciYasamAsistani.Api.Models;

public class KayitIstegi
{
    [Required(ErrorMessage = "Ad soyad girin.")]
    [MaxLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olabilir.")]
    public string AdSoyad { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta adresi girin.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
    [MaxLength(256, ErrorMessage = "E-posta adresi en fazla 256 karakter olabilir.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre girin.")]
    [MaxLength(256, ErrorMessage = "Şifre en fazla 256 karakter olabilir.")]
    public string Sifre { get; set; } = string.Empty;
}
