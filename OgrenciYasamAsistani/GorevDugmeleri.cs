using DevExpress.XtraEditors;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;

namespace OgrenciYasamAsistani
{
    // Ana Sayfa, Haftalık Plan ve Takvim aynı görev işlemlerini kullanır.
    internal static class GorevDugmeleri
    {
        private static event Func<int, Task>? GorevDegisti;

        public static void Bagla(ListBoxControl liste, SimpleButton durum, SimpleButton duzenle,
            SimpleButton sil, Control bilgi, Func<Task> yenile)
        {
            bool kaydediliyor = false;
            liste.ValueMember = nameof(HaftalikGorevSatiri.GorevTarihiId);
            liste.SelectedIndexChanged += (_, _) => DugmeleriGuncelle();
            liste.DataSourceChanged += (_, _) => DugmeleriGuncelle();
            durum.Click += DurumuDegistir;
            duzenle.Click += BasligiDuzenle;
            sil.Click += GoreviSil;
            GorevDegisti += ListeyiYenile;
            liste.Disposed += (_, _) => GorevDegisti -= ListeyiYenile;
            DugmeleriGuncelle();

            void DugmeleriGuncelle()
            {
                var secili = liste.DataSource == null ? null : liste.SelectedItem as HaftalikGorevSatiri;
                durum.Enabled = duzenle.Enabled = sil.Enabled = !kaydediliyor && secili != null;
                durum.Text = secili?.TamamlandiMi == true ? "Geri Al" : "Tamamla";
            }

            async void DurumuDegistir(object? sender, EventArgs e)
            {
                if (kaydediliyor || liste.SelectedItem is not HaftalikGorevSatiri gorev) return;

                // Yalnızca seçilen günün durumunu değiştirir.
                await KaydetAsync(gorev, () => ApiBaglantisi.Istemci.PutAsJsonAsync(
                    $"api/gorevler/tarihler/{gorev.GorevTarihiId}/durum",
                    new { tamamlandiMi = !gorev.TamamlandiMi }));
            }

            async void BasligiDuzenle(object? sender, EventArgs e)
            {
                if (kaydediliyor || liste.SelectedItem is not HaftalikGorevSatiri gorev) return;

                var pencere = new XtraInputBoxArgs
                {
                    Caption = "Görevi Düzenle",
                    Prompt = "Yeni başlık bu görevin tüm tarihlerinde değişecek.",
                    DefaultResponse = gorev.Baslik
                };

                // İptal edildiğinde pencere null döndürür ve istek gönderilmez.
                while (XtraInputBox.Show(pencere) is string giris)
                {
                    string baslik = giris.Trim();
                    if (baslik == gorev.Baslik) return;
                    if (baslik.Length is 0 or > 150)
                    {
                        pencere.Prompt = "Başlık 1–150 karakter olmalı. Tüm tarihler için geçerli olacak.";
                        pencere.DefaultResponse = giris;
                        continue;
                    }

                    // Başlık tüm günlerde ortak olduğu için görevin kimliğini göndeririz.
                    await KaydetAsync(gorev, () => ApiBaglantisi.Istemci.PutAsJsonAsync(
                        $"api/gorevler/{gorev.GorevId}/baslik", new { baslik }));
                    return;
                }
            }

            async void GoreviSil(object? sender, EventArgs e)
            {
                if (kaydediliyor || liste.SelectedItem is not HaftalikGorevSatiri gorev) return;

                using var pencere = new FrmGorevSil(gorev);
                if (pencere.ShowDialog(liste.TopLevelControl) != DialogResult.OK) return;

                // Tüm günler için ana görevin, tek gün için tarih kaydının kimliğini kullanırız.
                string adres = pencere.TumGunler
                    ? $"api/gorevler/{gorev.GorevId}"
                    : $"api/gorevler/tarihler/{gorev.GorevTarihiId}";
                await KaydetAsync(gorev, () => ApiBaglantisi.Istemci.DeleteAsync(adres), silme: true);
            }

            async Task KaydetAsync(HaftalikGorevSatiri gorev, Func<Task<HttpResponseMessage>> istekGonder,
                bool silme = false)
            {
                // Yanıt gelene kadar ikinci bir tıklamayı engeller.
                kaydediliyor = true;
                DugmeleriGuncelle();
                liste.Enabled = false;
                string oncekiBilgi = bilgi.Text;
                bilgi.Text = silme ? "Görev siliniyor…" : "Görev güncelleniyor…";
                try
                {
                    using var yanit = await istekGonder();
                    if (silme && yanit.StatusCode == HttpStatusCode.Conflict)
                    {
                        // Son günü silme isteğini kendiliğinden tüm görevi silmeye çevirmeyiz.
                        if (!liste.IsDisposed && liste.Visible)
                        {
                            bilgi.Text = oncekiBilgi;
                            XtraMessageBox.Show(liste.TopLevelControl,
                                "Bu görevin tek tarihi kaldı. Görevi silmek için “Tüm günlerden sil” seçeneğini kullan.",
                                "Son tarih silinemedi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        return;
                    }

                    // Kayıt daha önce silinmişse eski satırı listeden kaldırmak için yine yenileriz.
                    if (!silme || yanit.StatusCode != HttpStatusCode.NotFound)
                        yanit.EnsureSuccessStatusCode();

                    if (GorevDegisti != null)
                    {
                        foreach (Func<int, Task> listeYenile in GorevDegisti.GetInvocationList())
                            await listeYenile(gorev.GorevTarihiId);
                    }
                }
                catch (Exception hata) when (hata is HttpRequestException or OperationCanceledException)
                {
                    if (!bilgi.IsDisposed)
                        bilgi.Text = silme ? "Görev silinemedi. Listeyi yeniden yükle."
                            : "Görev güncellenemedi. Listeyi yeniden yükle.";
                }
                finally
                {
                    kaydediliyor = false;
                    if (!liste.IsDisposed)
                    {
                        liste.Enabled = true;
                        DugmeleriGuncelle();
                    }
                }
            }

            async Task ListeyiYenile(int tarihId)
            {
                // İstek sürerken sayfa değişmişse o anda açık olan listeyi yeniler.
                if (!liste.Visible) return;
                await yenile();

                // Sıralama değişse bile aynı günün kaydı seçili kalsın.
                if (!liste.IsDisposed && liste.DataSource is List<HaftalikGorevSatiri> satirlar
                    && satirlar.Any(g => g.GorevTarihiId == tarihId))
                    liste.SelectedValue = tarihId;
            }
        }
    }
}
