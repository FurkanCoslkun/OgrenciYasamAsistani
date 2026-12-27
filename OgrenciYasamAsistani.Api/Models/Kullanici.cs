using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace OgrenciYasamAsistani.Api.Models;

// Id, Email ve PasswordHash alanlarını Identity sağlar.
public class Kullanici : IdentityUser<int>
{
    [Required, MaxLength(100)]
    public string AdSoyad { get; set; } = string.Empty;
}
