using DevExpress.XtraEditors;
using System.Net.Http;
using System.Net.Http.Json;

namespace OgrenciYasamAsistani
{
    // Ana Sayfa ve Haftalık Plan aynı görev işlemlerini kullanır.
    internal static class GorevDugmeleri
    {
        private static event Func<int, Task>? GorevDegisti;

        public static void Bagla(ListBoxControl liste, SimpleButton durum, SimpleButton duzenle,
            Control bilgi, Func<Task> yenile)
        {
            bool kaydediliyor = false;
            liste.ValueMember = nameof(HaftalikGorevSatiri.GorevTarihiId);
            liste.SelectedIndexChanged += (_, _) => DugmeleriGuncelle();
            liste.DataSourceChanged += (_, _) => DugmeleriGuncelle();
            durum.Click += DurumuDegistir;
            duzenle.Click += BasligiDuzenle;
            GorevDegisti += ListeyiYenile;
            liste.Disposed += (_, _) => GorevDegisti -= ListeyiYenile;
            DugmeleriGuncelle();

            void DugmeleriGuncelle()
            {
                var secili = liste.DataSource == null ? null : liste.SelectedItem as HaftalikGorevSatiri;
                durum.Enabled = duzenle.Enabled = !kaydediliyor && secili != null;
                durum.Text = secili?.TamamlandiMi == true ? "Geri Al" : "Tamamla";
            }

            async void DurumuDegistir(object? sender, EventArgs e)
            {
                if (kaydediliyor || liste.SelectedItem is not HaftalikGorevSatiri gorev) return;

                // Yalnızca seçilen günün durumunu değiştirir.
                await KaydetAsync(gorev, $"api/gorevler/tarihler/{gorev.GorevTarihiId}/durum",
                    new { tamamlandiMi = !gorev.TamamlandiMi });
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
                    await KaydetAsync(gorev, $"api/gorevler/{gorev.GorevId}/baslik", new { baslik });
                    return;
                }
            }

            async Task KaydetAsync(HaftalikGorevSatiri gorev, string adres, object veri)
            {
                // Yanıt gelene kadar ikinci bir tıklamayı engeller.
                kaydediliyor = true;
                DugmeleriGuncelle();
                liste.Enabled = false;
                bilgi.Text = "Görev güncelleniyor…";
                try
                {
                    using var yanit = await ApiBaglantisi.Istemci.PutAsJsonAsync(adres, veri);
                    yanit.EnsureSuccessStatusCode();
                    // Liste yenilenip aynı gün seçilene kadar düğmeleri kapalı tutar.
                    if (GorevDegisti != null)
                    {
                        foreach (Func<int, Task> listeYenile in GorevDegisti.GetInvocationList())
                            await listeYenile(gorev.GorevTarihiId);
                    }
                }
                catch (Exception hata) when (hata is HttpRequestException or OperationCanceledException)
                {
                    if (!bilgi.IsDisposed)
                        bilgi.Text = "Görev güncellenemedi. Listeyi yeniden yükle.";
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
