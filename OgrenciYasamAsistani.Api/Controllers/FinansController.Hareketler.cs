using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciYasamAsistani.Api.Models;

namespace OgrenciYasamAsistani.Api.Controllers;

public partial class FinansController
{
    [HttpGet("islemler")]
    public async Task<IActionResult> Islemler(int? hesapId, int? kategoriId, DateOnly? baslangic, DateOnly? bitis)
    {
        if (baslangic > bitis) return BadRequest("Başlangıç bitişten sonra olamaz.");
        var sorgu = db.GelirGiderIslemleri.AsNoTracking();
        if (hesapId.HasValue) sorgu = sorgu.Where(i => i.FinansHesabiId == hesapId);
        if (kategoriId.HasValue) sorgu = sorgu.Where(i => i.GelirGiderKategoriId == kategoriId);
        if (baslangic.HasValue) sorgu = sorgu.Where(i => i.Tarih >= baslangic);
        if (bitis.HasValue) sorgu = sorgu.Where(i => i.Tarih <= bitis);
        return Ok(await sorgu.OrderByDescending(i => i.Tarih).ThenByDescending(i => i.GelirGiderIslemiId)
            .Select(i => new
            {
                i.GelirGiderIslemiId, i.FinansHesabiId, i.FinansHesabi.HesapAdi, i.GelirGiderKategoriId,
                i.Kategori.KategoriAdi, i.Kategori.IslemTuru, i.Tarih, i.Tutar, i.Aciklama
            }).ToListAsync());
    }

    [HttpPost("islemler")]
    public Task<IActionResult> IslemEkle(IslemIstegi istek) => IslemKaydet(null, istek);

    [HttpPut("islemler/{id:int}")]
    public Task<IActionResult> IslemDuzenle(int id, IslemIstegi istek) => IslemKaydet(id, istek);

    private async Task<IActionResult> IslemKaydet(int? id, IslemIstegi istek)
    {
        if (HareketHatasi(istek.Tutar, istek.Tarih, istek.Aciklama) is string hata) return BadRequest(hata);
        if (!await db.FinansHesaplari.AnyAsync(h => h.FinansHesabiId == istek.FinansHesabiId) ||
            !await db.GelirGiderKategorileri.AnyAsync(k => k.GelirGiderKategoriId == istek.GelirGiderKategoriId))
            return BadRequest("Geçerli bir hesap ve kategori seç.");

        var islem = id.HasValue ? await db.GelirGiderIslemleri.FindAsync(id.Value) : new GelirGiderIslemi();
        if (islem == null) return NotFound();
        islem.FinansHesabiId = istek.FinansHesabiId;
        islem.GelirGiderKategoriId = istek.GelirGiderKategoriId;
        islem.Tutar = istek.Tutar;
        islem.Tarih = istek.Tarih;
        islem.Aciklama = istek.Aciklama?.Trim();
        if (!id.HasValue) db.GelirGiderIslemleri.Add(islem);
        return await DegisiklikleriKaydet(id.HasValue ? null : () => islem.GelirGiderIslemiId);
    }

    [HttpDelete("islemler/{id:int}")]
    public async Task<IActionResult> IslemSil(int id)
    {
        var islem = await db.GelirGiderIslemleri.FindAsync(id);
        if (islem == null) return NotFound();
        db.GelirGiderIslemleri.Remove(islem);
        return await DegisiklikleriKaydet();
    }

    [HttpGet("transferler")]
    public async Task<IActionResult> Transferler(int? hesapId, DateOnly? baslangic, DateOnly? bitis)
    {
        if (baslangic > bitis) return BadRequest("Başlangıç bitişten sonra olamaz.");
        var sorgu = db.HesapTransferleri.AsNoTracking();
        if (hesapId.HasValue) sorgu = sorgu.Where(t => t.KaynakHesapId == hesapId || t.HedefHesapId == hesapId);
        if (baslangic.HasValue) sorgu = sorgu.Where(t => t.Tarih >= baslangic);
        if (bitis.HasValue) sorgu = sorgu.Where(t => t.Tarih <= bitis);
        return Ok(await sorgu.OrderByDescending(t => t.Tarih).ThenByDescending(t => t.HesapTransferiId)
            .Select(t => new
            {
                t.HesapTransferiId, t.KaynakHesapId, Kaynak = t.KaynakHesap.HesapAdi,
                t.HedefHesapId, Hedef = t.HedefHesap.HesapAdi, t.Tarih, t.Tutar, t.Aciklama
            }).ToListAsync());
    }

    [HttpPost("transferler")]
    public Task<IActionResult> TransferEkle(TransferIstegi istek) => TransferKaydet(null, istek);

    [HttpPut("transferler/{id:int}")]
    public Task<IActionResult> TransferDuzenle(int id, TransferIstegi istek) => TransferKaydet(id, istek);

    private async Task<IActionResult> TransferKaydet(int? id, TransferIstegi istek)
    {
        if (HareketHatasi(istek.Tutar, istek.Tarih, istek.Aciklama) is string hata) return BadRequest(hata);
        if (istek.KaynakHesapId == istek.HedefHesapId) return BadRequest("İki farklı hesap seç.");
        if (await db.FinansHesaplari.CountAsync(h => h.FinansHesabiId == istek.KaynakHesapId ||
            h.FinansHesabiId == istek.HedefHesapId) != 2) return BadRequest("Hesap bulunamadı.");

        // İki ayrı işlem yazmak yerine iki hesaba bağlı tek hareket kaydederiz.
        var transfer = id.HasValue ? await db.HesapTransferleri.FindAsync(id.Value) : new HesapTransferi();
        if (transfer == null) return NotFound();
        transfer.KaynakHesapId = istek.KaynakHesapId;
        transfer.HedefHesapId = istek.HedefHesapId;
        transfer.Tutar = istek.Tutar;
        transfer.Tarih = istek.Tarih;
        transfer.Aciklama = istek.Aciklama?.Trim();
        if (!id.HasValue) db.HesapTransferleri.Add(transfer);
        return await DegisiklikleriKaydet(id.HasValue ? null : () => transfer.HesapTransferiId);
    }

    [HttpDelete("transferler/{id:int}")]
    public async Task<IActionResult> TransferSil(int id)
    {
        var transfer = await db.HesapTransferleri.FindAsync(id);
        if (transfer == null) return NotFound();
        db.HesapTransferleri.Remove(transfer);
        return await DegisiklikleriKaydet();
    }

    private static string? HareketHatasi(decimal tutar, DateOnly tarih, string? aciklama)
    {
        if (tutar <= 0 || !ParaGecerli(tutar)) return "Pozitif bir tutar gir. En fazla iki ondalık basamak kullan.";
        if (tarih < new DateOnly(1753, 1, 1) || tarih > DateOnly.FromDateTime(DateTime.Today))
            return "Bugünü veya geçmiş bir tarihi seç.";
        if (aciklama?.Length > 250) return "Açıklama en fazla 250 karakter olabilir.";
        return null;
    }
}
