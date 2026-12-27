using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using OgrenciYasamAsistani.Api.Models;

namespace OgrenciYasamAsistani.Api.Controllers;

[ApiController]
[Route("api/kullanici")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class KullaniciController : ControllerBase
{
    private readonly UserManager<Kullanici> _kullanicilar;
    private readonly SignInManager<Kullanici> _oturum;

    public KullaniciController(UserManager<Kullanici> kullanicilar, SignInManager<Kullanici> oturum)
    {
        _kullanicilar = kullanicilar;
        _oturum = oturum;
    }

    [HttpPost("kayit")]
    public async Task<IActionResult> Kayit(KayitIstegi istek)
    {
        const string tekrar = "Bu e-posta adresi zaten kayıtlı.";
        string email = istek.Email.Trim();
        var kullanici = new Kullanici
        {
            AdSoyad = istek.AdSoyad.Trim(),
            Email = email,
            UserName = email // Ayrı bir kullanıcı adı istemiyoruz.
        };

        IdentityResult sonuc;
        try
        {
            // Identity şifrenin özetini oluşturur ve kullanıcıyı kaydeder.
            sonuc = await _kullanicilar.CreateAsync(kullanici, istek.Sifre);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            // Aynı e-postayla iki istek aynı anda gelirse SQL Server ikinci kaydı engeller.
            return Conflict(tekrar);
        }

        if (sonuc.Succeeded)
            return StatusCode(StatusCodes.Status201Created, ProfilBilgisi(kullanici));

        if (sonuc.Errors.Any(h => h.Code is "DuplicateEmail" or "DuplicateUserName"))
            return Conflict(tekrar);

        if (sonuc.Errors.Any(h => h.Code.StartsWith("Password", StringComparison.Ordinal)))
            return BadRequest($"Şifre en az {_kullanicilar.Options.Password.RequiredLength} karakter olmalı ve büyük harf, küçük harf, rakam ve özel karakter içermelidir.");

        return BadRequest("E-posta adresini kontrol edin.");
    }

    [HttpPost("giris")]
    public async Task<IActionResult> Giris(GirisIstegi istek)
    {
        // Başarılı girişte Identity, yanıt gövdesine erişim token'ını yazar.
        _oturum.AuthenticationScheme = IdentityConstants.BearerScheme;
        var sonuc = await _oturum.PasswordSignInAsync(istek.Email.Trim(), istek.Sifre,
            isPersistent: false, lockoutOnFailure: true);

        if (!sonuc.Succeeded)
            return Unauthorized("E-posta veya şifre hatalı ya da hesap geçici olarak kilitli.");

        return new EmptyResult(); // Identity'nin yazdığı yanıtı korur.
    }

    [Authorize] // Geçerli bir oturum olmadan profil okunamaz.
    [HttpGet("profil")]
    public async Task<IActionResult> Profil()
    {
        var kullanici = await _kullanicilar.GetUserAsync(User);
        if (kullanici == null) return Unauthorized();
        return Ok(ProfilBilgisi(kullanici));
    }

    // Şifre özeti ve diğer Identity alanları istemciye gönderilmez.
    private static object ProfilBilgisi(Kullanici kullanici) =>
        new { KullaniciId = kullanici.Id, kullanici.AdSoyad, kullanici.Email };
}
