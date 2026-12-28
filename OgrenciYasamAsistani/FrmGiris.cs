using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using DevExpress.XtraEditors;

namespace OgrenciYasamAsistani;

public sealed class FrmGiris : XtraForm
{
    private readonly LabelControl baslik = new();
    private readonly TextEdit ad = new();
    private readonly TextEdit email = new();
    private readonly TextEdit sifre = new();
    private readonly TextEdit tekrar = new();
    private readonly LabelControl adEtiketi = new() { Text = "Ad soyad" };
    private readonly LabelControl tekrarEtiketi = new() { Text = "Şifreyi tekrar gir" };
    private readonly SimpleButton gonder = new();
    private readonly SimpleButton degistir = new();
    private readonly Label mesaj = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
    private readonly TableLayoutPanel alanlar = new()
    {
        Dock = DockStyle.Fill, ColumnCount = 1, Padding = new Padding(30, 22, 30, 22)
    };
    private bool kayitModu;
    private bool bekliyor;

    public FrmGiris()
    {
        Text = "Öğrenci Yaşam Asistanı";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScaleDimensions = new SizeF(96, 96);
        baslik.Appearance.Font = new Font("Segoe UI", 18, FontStyle.Bold);
        Satir(baslik, 48);
        Alan(adEtiketi, ad, 100);
        Alan(new LabelControl { Text = "E-posta" }, email, 256);
        Alan(new LabelControl { Text = "Şifre" }, sifre, 256);
        Alan(tekrarEtiketi, tekrar, 256);
        sifre.Properties.UseSystemPasswordChar = tekrar.Properties.UseSystemPasswordChar = true;
        Satir(mesaj, 58);
        gonder.Appearance.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        Satir(gonder, 46);
        Satir(degistir, 40);
        Controls.Add(alanlar);
        AcceptButton = gonder;
        degistir.Click += (_, _) => ModDegistir(!kayitModu);
        gonder.Click += async (_, _) => await Gonder();
        ModDegistir(false);
    }

    private void Satir(Control kontrol, int yukseklik)
    {
        int satir = alanlar.RowCount++;
        alanlar.RowStyles.Add(new RowStyle(SizeType.Absolute, yukseklik));
        kontrol.Dock = DockStyle.Fill;
        kontrol.TabIndex = satir;
        alanlar.Controls.Add(kontrol, 0, satir);
    }

    private void Alan(LabelControl etiket, TextEdit kutu, int uzunluk)
    {
        kutu.AccessibleName = etiket.Text;
        kutu.Properties.MaxLength = uzunluk;
        kutu.Properties.AutoHeight = false;
        Satir(etiket, 24);
        Satir(kutu, 40);
    }

    private void ModDegistir(bool kayit)
    {
        kayitModu = kayit;
        alanlar.SuspendLayout();
        // İki ekranda da aynı e-posta kutusunu kullanarak adresi koruyoruz.
        foreach (var (etiket, kutu) in new[] { (adEtiketi, ad), (tekrarEtiketi, tekrar) })
        {
            int satir = alanlar.GetRow(kutu);
            etiket.Visible = kutu.Visible = kayit;
            alanlar.RowStyles[satir - 1].Height = kayit ? LogicalToDeviceUnits(24) : 0;
            alanlar.RowStyles[satir].Height = kayit ? LogicalToDeviceUnits(40) : 0;
        }
        ClientSize = LogicalToDeviceUnits(new Size(424, kayit ? 504 : 376));
        baslik.Text = kayit ? "Hesap oluştur" : "Giriş yap";
        gonder.Text = kayit ? "Kayıt ol" : "Giriş yap";
        degistir.Text = kayit ? "Girişe dön" : "Hesabın yok mu? Kayıt ol";
        sifre.Text = tekrar.Text = "";
        mesaj.ForeColor = ForeColor;
        mesaj.Text = kayit
            ? "En az 10 karakter, büyük ve küçük harf, rakam ve özel karakter kullan."
            : "Şimdilik yalnızca örnek veriler kullan. Kişisel görevler ve finans kayıtları henüz ortak.";
        alanlar.ResumeLayout();
        ActiveControl = kayit ? ad : email;
        if (Visible) CenterToScreen();
    }

    private async Task Gonder()
    {
        if (bekliyor) return;
        mesaj.ForeColor = Color.Firebrick;
        string adres = email.Text.Trim();
        if (adres.Length == 0 || string.IsNullOrWhiteSpace(sifre.Text) ||
            (kayitModu && string.IsNullOrWhiteSpace(ad.Text)))
        {
            mesaj.Text = "Lütfen tüm alanları doldur.";
            return;
        }
        if (kayitModu && sifre.Text != tekrar.Text)
        {
            mesaj.Text = "Şifreler eşleşmiyor.";
            return;
        }

        bekliyor = true;
        alanlar.Enabled = false;
        mesaj.Text = "İşlem sürüyor…";
        try
        {
            var istemci = ApiBaglantisi.Istemci;
            using var yanit = kayitModu
                ? await istemci.PostAsJsonAsync("api/kullanici/kayit",
                    new { adSoyad = ad.Text.Trim(), email = adres, sifre = sifre.Text })
                : await istemci.PostAsJsonAsync("api/kullanici/giris", new { email = adres, sifre = sifre.Text });
            if (IsDisposed || !Visible) return;
            if (!yanit.IsSuccessStatusCode)
            {
                mesaj.Text = yanit.StatusCode switch
                {
                    HttpStatusCode.Unauthorized => "E-posta veya şifre hatalı ya da hesap geçici olarak kilitli.",
                    HttpStatusCode.Conflict => "Bu e-posta zaten kayıtlı. Giriş yapabilirsin.",
                    HttpStatusCode.BadRequest when yanit.Content.Headers.ContentType?.MediaType == "text/plain"
                        => await yanit.Content.ReadAsStringAsync(),
                    HttpStatusCode.BadRequest => "E-posta adresini ve girdiğin bilgileri kontrol et.",
                    _ => "İşlem başarısız. API ve veritabanı bağlantısını kontrol et."
                };
                return;
            }
            if (kayitModu)
            {
                ModDegistir(false);
                mesaj.ForeColor = Color.SeaGreen;
                mesaj.Text = "Hesap oluşturuldu. Şifrenle giriş yapabilirsin.";
                return;
            }

            var oturum = await yanit.Content.ReadFromJsonAsync<Oturum>();
            if (IsDisposed || !Visible) return;
            if (string.IsNullOrWhiteSpace(oturum?.AccessToken)) throw new JsonException();
            // Ortak istemci bundan sonraki API isteklerine token'ı ekler. Diske yazılmaz.
            istemci.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", oturum.AccessToken);
            DialogResult = DialogResult.OK;
        }
        catch (Exception hata) when (hata is HttpRequestException or OperationCanceledException or JsonException)
        {
            if (!IsDisposed) mesaj.Text = "API yanıtı alınamadı. API'nin çalıştığını kontrol et.";
        }
        finally
        {
            bekliyor = false;
            if (!IsDisposed) alanlar.Enabled = true;
        }
    }

    private sealed record Oturum(string AccessToken);
}
