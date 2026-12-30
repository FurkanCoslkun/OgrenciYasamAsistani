using DevExpress.XtraEditors;
using System.Net.Mail;

namespace OgrenciYasamAsistani;

internal sealed class FrmRaporPaylas : XtraForm
{
    private readonly TextEdit gonderen = new();
    private readonly TextEdit sifre = new();
    private readonly TextEdit alici = new();
    private readonly TextEdit konu = new();
    private readonly MemoEdit mesaj = new();
    private readonly SimpleButton gonder = new() { Text = "Gönder", Width = 105, Height = 31 };
    private readonly SimpleButton vazgec = new() { Text = "Vazgeç", Width = 90, Height = 31, DialogResult = DialogResult.Cancel };
    private readonly Label durum = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
    private readonly string dosyaAdi;
    private readonly byte[] pdf;
    private bool bekliyor;

    public FrmRaporPaylas(string baslik, string dosyaAdi, byte[] pdf)
    {
        this.dosyaAdi = dosyaAdi;
        this.pdf = pdf;
        Text = "Raporu Gmail ile paylaş";
        ClientSize = new Size(570, 510);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MinimizeBox = MaximizeBox = false;
        CancelButton = vazgec;
        sifre.Properties.UseSystemPasswordChar = true;
        sifre.Properties.NullValuePrompt = "Google uygulama şifresi (16 karakter)";
        gonderen.Properties.NullValuePrompt = "Gmail adresin";
        alici.Properties.NullValuePrompt = "Alıcının e-posta adresi";
        konu.Text = baslik;
        konu.Properties.MaxLength = 150;
        mesaj.Text = $"Merhaba,\r\n\r\n{baslik} raporunu ekte paylaşıyorum.\r\n\r\nİyi günler.";
        mesaj.Properties.MaxLength = 3000;

        var alanlar = new TableLayoutPanel {
            Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 9, Padding = new Padding(18)
        };
        alanlar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 135));
        alanlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        foreach (int boy in new[] { 38, 38, 48, 38, 38, 106, 44, 64, 50 })
            alanlar.RowStyles.Add(new RowStyle(SizeType.Absolute, boy));

        void Alan(int sira, string etiket, Control girdi)
        {
            alanlar.Controls.Add(new Label {
                Text = etiket, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft
            }, 0, sira);
            girdi.AccessibleName = etiket;
            girdi.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            alanlar.Controls.Add(girdi, 1, sira);
        }

        Alan(0, "Gönderen", gonderen);
        Alan(1, "Uygulama şifresi", sifre);
        var yardim = new LinkLabel {
            Text = "Google uygulama şifresi oluştur\r\nNormal hesap şifreni girme. Şifre kaydedilmez.",
            Dock = DockStyle.Fill, LinkArea = new LinkArea(0, "Google uygulama şifresi oluştur".Length)
        };
        yardim.LinkClicked += (_, _) =>
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(
                    "https://myaccount.google.com/apppasswords") { UseShellExecute = true });
            }
            catch (System.ComponentModel.Win32Exception)
            {
                durum.Text = "Tarayıcıdan myaccount.google.com/apppasswords adresini aç.";
            }
        };
        alanlar.Controls.Add(yardim, 1, 2);
        Alan(3, "Alıcı", alici);
        Alan(4, "Konu", konu);
        Alan(5, "Mesaj", mesaj);
        mesaj.Dock = DockStyle.Fill;
        Alan(6, "PDF eki", new Label { Text = dosyaAdi, AutoEllipsis = true });
        alanlar.Controls.Add(durum, 0, 7);
        alanlar.SetColumnSpan(durum, 2);
        var tuslar = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
        tuslar.Controls.AddRange(new Control[] { gonder, vazgec });
        alanlar.Controls.Add(tuslar, 1, 8);
        Controls.Add(alanlar);
        gonder.Name = "btnGonder";
        SayfaTemasi.Uygula(this);
        gonder.Click += async (_, _) => await GonderAsync();
        FormClosing += (_, e) =>
        {
            if (bekliyor && e.CloseReason == CloseReason.UserClosing) e.Cancel = true;
            else sifre.Text = "";
        };
    }

    private async Task GonderAsync()
    {
        if (bekliyor) return;
        try
        {
            var kimden = RaporEpostasi.Adres(gonderen.Text);
            var kime = RaporEpostasi.Adres(alici.Text);
            string parola = sifre.Text.Replace(" ", "");
            if (parola.Length != 16)
            {
                durum.Text = "Google hesabından oluşturduğun 16 karakterli uygulama şifresini gir.";
                return;
            }
            if (string.IsNullOrWhiteSpace(konu.Text) || konu.Text.Contains('\n') || konu.Text.Contains('\r'))
            {
                durum.Text = "Tek satırlık bir konu gir.";
                return;
            }
            if (XtraMessageBox.Show(this, $"{dosyaAdi} dosyası {kime.Address} adresine gönderilsin mi?",
                "Gönderimi onayla", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

            bekliyor = true;
            foreach (var alan in new BaseEdit[] { gonderen, sifre, alici, konu, mesaj }) alan.Enabled = false;
            gonder.Enabled = vazgec.Enabled = false;
            durum.Text = "Rapor gönderiliyor…";
            using var posta = RaporEpostasi.Hazirla(kimden, kime, konu.Text.Trim(), mesaj.Text, dosyaAdi, pdf);
            await RaporEpostasi.GonderAsync(posta, parola);
            bekliyor = false;
            DialogResult = DialogResult.OK;
        }
        catch (FormatException)
        {
            durum.Text = "Gönderen ve alıcı alanlarına birer geçerli e-posta adresi gir.";
        }
        catch (SmtpFailedRecipientException)
        {
            durum.Text = "Sunucu alıcı adresini kabul etmedi. Adresi kontrol et.";
        }
        catch (SmtpException)
        {
            durum.Text = "Gmail gönderimi doğrulanamadı. İnternet bağlantını, Gmail adresini ve uygulama şifreni kontrol et.";
        }
        catch (OperationCanceledException)
        {
            durum.Text = "Zaman aşımı oldu. Yeniden denemeden önce Gönderilmiş klasörünü kontrol et.";
        }
        catch (Exception)
        {
            durum.Text = "Gönderim doğrulanamadı. Tekrar denemeden önce Gönderilmiş klasörünü kontrol et.";
        }
        finally
        {
            bekliyor = false;
            if (!IsDisposed)
            {
                foreach (var alan in new BaseEdit[] { gonderen, sifre, alici, konu, mesaj }) alan.Enabled = true;
                gonder.Enabled = vazgec.Enabled = true;
            }
        }
    }
}
