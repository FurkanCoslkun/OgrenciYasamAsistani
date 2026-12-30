using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Net.Http.Json;
using System.Text.Json;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace OgrenciYasamAsistani;

public sealed class FrmGiris : XtraForm
{
    private readonly LabelControl baslik = new();
    private readonly LabelControl aciklama = new();
    private readonly TableLayoutPanel govde = new() { ColumnCount = 2, RowCount = 1 };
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
        Dock = DockStyle.Fill, ColumnCount = 1, Padding = new Padding(64, 0, 64, 0)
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
        SuspendLayout();
        ClientSize = new Size(920, 600);
        BackColor = Color.White;
        AutoScroll = true;
        govde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43.5f));
        govde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56.5f));
        govde.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        govde.Dock = DockStyle.Fill;
        govde.Margin = alanlar.Margin = Padding.Empty;
        govde.BackColor = alanlar.BackColor = Color.White;
        govde.Controls.Add(new GirisPaneli { Dock = DockStyle.Fill, Margin = Padding.Empty }, 0, 0);
        govde.Controls.Add(alanlar, 1, 0);
        Controls.Add(govde);

        // Üst ve alt boşluklar kalan yüksekliği paylaşır. Panelin boyutu değişmez.
        Bosluk();
        baslik.Appearance.Font = AnaTema.Yazi(22, true);
        baslik.Appearance.ForeColor = AnaTema.Metin;
        Satir(baslik, 51);
        aciklama.Appearance.Font = AnaTema.Yazi(10);
        aciklama.Appearance.ForeColor = AnaTema.Soluk;
        aciklama.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        Satir(aciklama, 44);
        Alan(adEtiketi, ad, 100, "\uE77B", "Adın ve soyadın");
        Alan(new LabelControl { Text = "E-posta" }, email, 256, "\uE715", "ornek@eposta.com");
        Alan(new LabelControl { Text = "Şifre" }, sifre, 256, "\uE72E", "Şifreni gir");
        Alan(tekrarEtiketi, tekrar, 256, "\uE72E", "Şifreni yeniden gir");
        mesaj.Font = AnaTema.Yazi(9);
        mesaj.AutoEllipsis = true;
        Satir(mesaj, 53);
        AnaTema.Dugme(gonder, AnaTema.Mavi);
        gonder.Appearance.Font = AnaTema.Yazi(11, true);
        Satir(gonder, 52);
        degistir.ButtonStyle = BorderStyles.NoBorder;
        degistir.Appearance.Font = AnaTema.Yazi(10, true);
        degistir.Appearance.ForeColor = AnaTema.Mavi;
        degistir.Cursor = Cursors.Hand;
        Satir(degistir, 46);
        Bosluk();
        AcceptButton = gonder;
        degistir.Click += (_, _) => ModDegistir(!kayitModu);
        gonder.Click += async (_, _) => await Gonder();
        ModDegistir(false);
        ResumeLayout(true);
    }

    internal FrmGiris(string mevcutEposta) : this()
    {
        baslik.Text = "Yeniden giriş yap";
        aciklama.Text = "Oturum süren doldu. Şifreni girince açık sayfaların korunur. Son işlemin tekrarlanmaz.";
        email.Text = mevcutEposta;
        email.Properties.ReadOnly = true;
        degistir.Visible = false;
        ActiveControl = sifre;
        mesaj.Text = "Pencereyi kapatırsan oturumdan çıkılır.";
    }

    private void Bosluk()
    {
        alanlar.RowCount++;
        alanlar.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
    }

    private void Satir(Control kontrol, int yukseklik)
    {
        int satir = alanlar.RowCount++;
        alanlar.RowStyles.Add(new RowStyle(SizeType.Absolute, yukseklik));
        kontrol.Dock = DockStyle.Fill;
        kontrol.TabIndex = satir;
        alanlar.Controls.Add(kontrol, 0, satir);
    }

    private void Alan(LabelControl etiket, TextEdit kutu, int uzunluk, string simge, string ipucu)
    {
        etiket.Appearance.Font = AnaTema.Yazi(9.5f, true);
        etiket.Appearance.ForeColor = AnaTema.Metin;
        Satir(etiket, 29);
        var cerceve = new Panel { BackColor = Color.FromArgb(207, 218, 232), Padding = new Padding(1) };
        var ic = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(247, 249, 253) };
        cerceve.Controls.Add(ic);
        var ikon = new Label {
            Dock = DockStyle.Left, Width = 42, Text = simge, Font = new Font("Segoe MDL2 Assets", 12),
            TextAlign = ContentAlignment.MiddleCenter, ForeColor = AnaTema.Soluk
        };
        ikon.Click += (_, _) => kutu.Focus();
        kutu.AccessibleName = etiket.Text;
        kutu.Properties.MaxLength = uzunluk;
        kutu.Properties.AutoHeight = false;
        kutu.Properties.BorderStyle = BorderStyles.NoBorder;
        kutu.Properties.NullValuePrompt = ipucu;
        kutu.Properties.Appearance.Font = AnaTema.Yazi(10.5f);
        kutu.Properties.Appearance.BackColor = ic.BackColor;
        kutu.Properties.Appearance.ForeColor = AnaTema.Metin;
        kutu.Dock = DockStyle.Fill;
        kutu.Enter += (_, _) => cerceve.BackColor = AnaTema.Mavi;
        kutu.Leave += (_, _) => cerceve.BackColor = Color.FromArgb(207, 218, 232);
        ic.Controls.Add(kutu);
        ic.Controls.Add(ikon);
        if (kutu == sifre || kutu == tekrar)
        {
            kutu.Properties.UseSystemPasswordChar = true;
            var goz = new SimpleButton {
                Dock = DockStyle.Right, Width = 44, Cursor = Cursors.Hand,
                ButtonStyle = BorderStyles.NoBorder, Text = "\uE890",
                AccessibleName = "Şifreyi göster", ToolTip = "Şifreyi göster", TabIndex = 1
            };
            goz.Appearance.Font = new Font("Segoe MDL2 Assets", 12);
            goz.Appearance.ForeColor = AnaTema.Soluk;
            goz.Click += (_, _) =>
            {
                kutu.Properties.UseSystemPasswordChar = !kutu.Properties.UseSystemPasswordChar;
                bool gizli = kutu.Properties.UseSystemPasswordChar;
                goz.Text = gizli ? "\uE890" : "\uED1A";
                goz.AccessibleName = goz.ToolTip = gizli ? "Şifreyi göster" : "Şifreyi gizle";
                kutu.Focus();
                kutu.SelectionStart = kutu.Text.Length;
            };
            ic.Controls.Add(goz);
        }
        Satir(cerceve, 49);
    }

    private void ModDegistir(bool kayit)
    {
        kayitModu = kayit;
        alanlar.SuspendLayout();
        // E-posta korunur, yalnızca kayıt için gereken iki satır grubu açılır.
        foreach (var etiket in new[] { adEtiketi, tekrarEtiketi })
        {
            int satir = alanlar.GetRow(etiket);
            var cerceve = alanlar.GetControlFromPosition(0, satir + 1)!;
            etiket.Visible = cerceve.Visible = kayit;
            alanlar.RowStyles[satir].Height = kayit ? LogicalToDeviceUnits(29) : 0;
            alanlar.RowStyles[satir + 1].Height = kayit ? LogicalToDeviceUnits(49) : 0;
        }
        baslik.Text = kayit ? "Hesap oluştur" : "Tekrar hoş geldin!";
        aciklama.Text = kayit ? "Başlamak için bilgilerini gir." : "Hesabına giriş yaparak devam et.";
        gonder.Text = kayit ? "Hesap oluştur" : "Giriş yap";
        degistir.Text = kayit ? "Zaten hesabın var mı?  Giriş yap" : "Hesabın yok mu?  Kayıt ol";
        foreach (var kutu in new[] { sifre, tekrar })
        {
            kutu.Text = "";
            kutu.Properties.UseSystemPasswordChar = true;
            var goz = kutu.Parent!.Controls.OfType<SimpleButton>().Single();
            goz.Text = "\uE890";
            goz.AccessibleName = goz.ToolTip = "Şifreyi göster";
        }
        mesaj.ForeColor = AnaTema.Soluk;
        mesaj.Text = kayit ? "En az 10 karakter, büyük ve küçük harf, rakam ve özel karakter kullan." : "";
        alanlar.ResumeLayout(true);
        ActiveControl = kayit ? ad : email;
    }

    private async Task Gonder()
    {
        if (bekliyor) return;
        mesaj.ForeColor = Color.Firebrick;
        string adres = email.Text.Trim();
        void Uyar(TextEdit kutu, string metin)
        {
            mesaj.Text = metin;
            kutu.Focus();
        }
        if (kayitModu && string.IsNullOrWhiteSpace(ad.Text)) { Uyar(ad, "Adını ve soyadını gir."); return; }
        if (!MailAddress.TryCreate(adres, out var posta) || posta.Address != adres)
        {
            Uyar(email, "Geçerli bir e-posta adresi gir. Örnek: ad@okul.edu.tr");
            return;
        }
        if (string.IsNullOrWhiteSpace(sifre.Text)) { Uyar(sifre, "Şifreni gir."); return; }
        if (kayitModu && (sifre.Text.Length < 10 || !sifre.Text.Any(char.IsAsciiLetterUpper) ||
            !sifre.Text.Any(char.IsAsciiLetterLower) || !sifre.Text.Any(char.IsAsciiDigit) ||
            !sifre.Text.Any(c => !char.IsAsciiLetterOrDigit(c))))
        {
            Uyar(sifre, "En az 10 karakter, büyük ve küçük harf, rakam ve özel karakter kullan.");
            return;
        }
        if (kayitModu && sifre.Text != tekrar.Text) { Uyar(tekrar, "Şifreler eşleşmiyor. Tekrar kontrol et."); return; }

        bekliyor = true;
        alanlar.Enabled = false;
        mesaj.ForeColor = AnaTema.Soluk;
        mesaj.Text = kayitModu ? "Hesap oluşturuluyor…" : "Giriş yapılıyor…";
        try
        {
            var istemci = ApiBaglantisi.Giris;
            using var yanit = kayitModu
                ? await istemci.PostAsJsonAsync("api/kullanici/kayit",
                    new { adSoyad = ad.Text.Trim(), email = adres, sifre = sifre.Text })
                : await istemci.PostAsJsonAsync("api/kullanici/giris", new { email = adres, sifre = sifre.Text });
            if (IsDisposed || !Visible) return;
            if (!yanit.IsSuccessStatusCode)
            {
                mesaj.ForeColor = Color.Firebrick;
                mesaj.Text = yanit.StatusCode switch
                {
                    HttpStatusCode.Unauthorized => "E-posta veya şifre hatalı ya da hesap geçici olarak kilitli.",
                    HttpStatusCode.Conflict => "Bu e-posta zaten kayıtlı. Giriş yapabilirsin.",
                    HttpStatusCode.BadRequest when yanit.Content.Headers.ContentType?.MediaType == "text/plain"
                        => await yanit.Content.ReadAsStringAsync(),
                    HttpStatusCode.BadRequest => "E-posta adresini ve girdiğin bilgileri kontrol et.",
                    _ => "Sunucu işlemi tamamlayamadı. Biraz sonra tekrar dene."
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
            ApiBaglantisi.OturumAc(adres, oturum.AccessToken);
            DialogResult = DialogResult.OK;
        }
        catch (Exception hata) when (hata is HttpRequestException or OperationCanceledException or JsonException)
        {
            if (IsDisposed) return;
            mesaj.ForeColor = Color.Firebrick;
            mesaj.Text = OkulApi.HataMesaji(hata);
        }
        finally
        {
            bekliyor = false;
            if (!IsDisposed) alanlar.Enabled = true;
        }
    }

    private sealed record Oturum(string AccessToken);
}
