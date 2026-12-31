using DevExpress.XtraEditors;
using System.Net.Http.Json;

namespace OgrenciYasamAsistani
{
    public partial class FrmAnaPencere : Form
    {
        private readonly Dictionary<string, Form> sayfalar = new();
        private Form? aktifSayfa;
        private readonly Panel sayfaAlani = new() { Dock = DockStyle.Fill, AutoScroll = true, BackColor = AnaTema.Zemin };
        internal bool OturumKapatildi { get; private set; }
        private readonly Label baglanti = new()
        {
            Dock = DockStyle.Right, Width = 190, AutoEllipsis = true,
            TextAlign = ContentAlignment.MiddleCenter, Font = AnaTema.Yazi(9, true)
        };
        private readonly System.Windows.Forms.Timer kontrol = new() { Interval = 200 };
        private long oturumYenilendi;
        private readonly Label profil = new() {
            Dock = DockStyle.Right, Width = 220, AutoEllipsis = true,
            TextAlign = ContentAlignment.MiddleRight, Padding = new Padding(0, 0, 16, 0),
            Text = "Profil", ForeColor = AnaTema.Soluk, Font = AnaTema.Yazi(10)
        };

        public FrmAnaPencere()
        {
            InitializeComponent();
            UstCubuguHazirla();
            pnlIcerik.Controls.Add(sayfaAlani);
            MenuYerlesiminiHazirla();
            kontrol.Tick += (_, _) => BaglantiyiGoster();
            Disposed += (_, _) => kontrol.Dispose();
            Shown += async (_, _) =>
            {
                kontrol.Start();
                await ProfilYukleAsync();
            };
            btnAnaSayfa.Click += (_, _) => SayfaAc("Ana Sayfa", () => new FrmAnaSayfa(), btnAnaSayfa);
            btnDonemler.Click += (_, _) => SayfaAc("Dönemler", () => new FrmDonemler(), btnDonemler);
            btnDevamsizlik.Click += (_, _) => SayfaAc("Devamsızlık", () => new FrmDevamsizlik(), btnDevamsizlik);
            btnDersler.Click += (_, _) => SayfaAc("Dersler", () => new FrmDersler(), btnDersler);
            btnDersProgrami.Click += (_, _) => SayfaAc("Ders Programı", () => new FrmDersProgrami(), btnDersProgrami);
            btnKaynaklar.Click += (_, _) => SayfaAc("Ders Kaynakları", () => new FrmDersKaynaklari(), btnKaynaklar);
            btnTakvim.Click += (_, _) => SayfaAc("Takvim", () => new FrmTakvim(), btnTakvim);
            btnHaftalikPlan.Click += (_, _) => SayfaAc("Haftalık Plan", () => new FrmHaftalikPlan(), btnHaftalikPlan);
            btnGorevlerim.Click += (_, _) => SayfaAc("Görevlerim", () => new FrmGorevlerim(), btnGorevlerim);
            btnCalisma.Click += (_, _) => SayfaAc("Çalışma Takibi", () => new FrmCalismaTakibi(), btnCalisma);
            btnHedef.Click += (_, _) => SayfaAc("Çalışma Hedefleri", () => new FrmCalismaHedefleri(), btnHedef);
            btnHesaplar.Click += (_, _) => SayfaAc("Hesaplarım", () => new FrmFinansHesaplari(), btnHesaplar);
            btnKategoriler.Click += (_, _) => SayfaAc("Kategoriler", () => new FrmKategoriler(), btnKategoriler);
            btnGelirGider.Click += (_, _) => SayfaAc("Gelir ve Gider", () => new FrmGelirGider(), btnGelirGider);
            btnTransfer.Click += (_, _) => SayfaAc("Hesaplar Arası Transfer", () => new FrmHesapTransferleri(), btnTransfer);
            btnButceler.Click += (_, _) => SayfaAc("Bütçeler", () => new FrmButceler(), btnButceler);
            btnBirikim.Click += (_, _) => SayfaAc("Birikim Hedefleri", () => new FrmBirikimHedefleri(), btnBirikim);
            btnRaporlar.Click += (_, _) => SayfaAc("Raporlar", () => new FrmRaporlar(), btnRaporlar);
            FormClosing += (_, e) =>
            {
                if (e.CloseReason == CloseReason.UserClosing &&
                    sayfalar.Values.OfType<FrmCalismaTakibi>().Any(f => f.KaydedilmemisSure))
                    e.Cancel = XtraMessageBox.Show(this, "Kronometrede kaydedilmemiş süre var. Kaydetmeden çıkılsın mı?",
                        "Çalışma Takibi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                        MessageBoxDefaultButton.Button2) != DialogResult.Yes;
                if (e.Cancel) OturumKapatildi = false;
            };
            Shown += (_, _) => SayfaAc("Ana Sayfa", () => new FrmAnaSayfa(), btnAnaSayfa);
        }

        private void MenuYerlesiminiHazirla()
        {
            // Sıralamayı tasarımcıdaki konumlardan al. Kaydırma sonrasında
            // düğmelerin değişen Top değerlerini tekrar kullanma.
            var dugmeler = pnlMenu.Controls.OfType<MenuDugmesi>().OrderBy(d => d.Top).ToArray();
            var basliklar = pnlMenu.Controls.OfType<Label>().ToArray();
            var konumlar = dugmeler.Select(d => d.Bounds).ToArray();
            bool? darMenu = null;
            void Sigdir()
            {
                if (WindowState == FormWindowState.Minimized) return;
                bool dar = ClientSize.Width < LogicalToDeviceUnits(1080);
                if (darMenu == dar) return;
                darMenu = dar;
                pnlMenu.SuspendLayout();
                pnlMenu.AutoScrollPosition = Point.Empty;
                pnlMenu.Width = LogicalToDeviceUnits(dar ? 74 : 234);
                foreach (var baslik in basliklar)
                {
                    baslik.Width = LogicalToDeviceUnits(192);
                    baslik.Visible = !dar;
                }
                int y = 8;
                for (int i = 0; i < dugmeler.Length; i++)
                {
                    var tus = dugmeler[i];
                    if (tus == btnTakvim || tus == btnDonemler || tus == btnHesaplar) y += 8;
                    tus.ToolTip = dar ? tus.Text : "";
                    tus.SadeceSimge = dar;
                    tus.Bounds = dar ? new Rectangle(LogicalToDeviceUnits(13), LogicalToDeviceUnits(y),
                        LogicalToDeviceUnits(48), LogicalToDeviceUnits(28)) : konumlar[i];
                    y += 29;
                }
                pnlMenu.ResumeLayout(true);
            }
            Load += (_, _) => Sigdir();
            ClientSizeChanged += (_, _) => Sigdir();
        }

        private void UstCubuguHazirla()
        {
            var cubuk = new Panel { Dock = DockStyle.Top, Height = 62, BackColor = Color.White, Padding = new Padding(0, 13, 20, 13) };
            var cikis = new SimpleButton { Text = "Çıkış yap", Dock = DockStyle.Right, Width = 96, Cursor = Cursors.Hand };
            SayfaTemasi.Dugme(cikis);
            cikis.Click += (_, _) =>
            {
                if (XtraMessageBox.Show(this, "Oturumu kapatıp giriş ekranına dönmek istiyor musun?",
                    "Çıkış yap", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
                OturumKapatildi = true;
                Close(); // Kaydedilmemiş kronometre süresi için mevcut kontrol de çalışır.
            };
            lblBaslik.Dock = DockStyle.Fill;
            lblBaslik.Appearance.Font = AnaTema.Yazi(15, true);
            lblBaslik.Appearance.ForeColor = AnaTema.Metin;
            cubuk.Controls.Add(lblBaslik);
            cubuk.Controls.Add(baglanti);
            cubuk.Controls.Add(profil);
            cubuk.Controls.Add(cikis);
            Controls.Add(cubuk);
            Controls.SetChildIndex(cubuk, 1);
        }

        private sealed record Profil(string AdSoyad);

        private void BaglantiyiGoster()
        {
            var durum = ApiBaglantisi.Durum;
            if (durum.OturumBitti)
            {
                baglanti.ForeColor = AnaTema.Turuncu;
                baglanti.Text = "Oturum süren doldu";
                // Birden fazla sayfa aynı anda 401 döndürse bile tek pencere açılır.
                if (durum.Bekliyor || ActiveForm != this || ApiBaglantisi.Eposta is not string adres) return;
                kontrol.Stop();
                using var giris = new FrmGiris(adres);
                if (giris.ShowDialog(this) == DialogResult.OK)
                {
                    oturumYenilendi = Environment.TickCount64;
                    _ = ProfilYukleAsync();
                }
                else
                {
                    OturumKapatildi = true;
                    Close(); // Kaydedilmemiş kronometre varsa mevcut uyarı devreye girer.
                }
                if (!IsDisposed && !Disposing) kontrol.Start();
                return;
            }
            baglanti.ForeColor = durum.Erisilemiyor ? AnaTema.Turuncu : AnaTema.Mavi;
            baglanti.Text = durum.Bekliyor ? "İşlem sürüyor…" :
                durum.Erisilemiyor ? "Sunucuya ulaşılamıyor" :
                oturumYenilendi != 0 && Environment.TickCount64 - oturumYenilendi < 8000
                    ? "Giriş yapıldı. Verileri yenile." : "";
        }

        private async Task ProfilYukleAsync()
        {
            try
            {
                var kullanici = await ApiBaglantisi.Istemci.GetFromJsonAsync<Profil>("api/kullanici/profil");
                if (!IsDisposed) profil.Text = kullanici?.AdSoyad ?? "Profil";
            }
            catch (Exception hata) when (hata is System.Net.Http.HttpRequestException or OperationCanceledException or System.Text.Json.JsonException)
            {
                if (!IsDisposed) profil.Text = "Profil alınamadı";
            }
        }

        private void SayfaAc(string baslik, Func<Form> olustur, SimpleButton secilenDugme)
        {
            // Ekranlar arasında geçiş yaparken girilen bilgileri korumak için formu yeniden kullanırız.
            if (!sayfalar.TryGetValue(baslik, out var sayfa))
            {
                sayfa = olustur();
                sayfa.TopLevel = false; // Formu ayrı pencere yerine içerik alanına yerleştirir.
                sayfa.FormBorderStyle = FormBorderStyle.None;
                sayfa.MinimumSize = Size.Empty;
                sayfa.Dock = DockStyle.Fill;
                if (sayfa is not FrmAnaSayfa) SayfaTemasi.Uygula(sayfa);
                sayfaAlani.Controls.Add(sayfa);
                sayfalar.Add(baslik, sayfa);
            }

            if (aktifSayfa != sayfa)
                aktifSayfa?.Hide();
            // Sabit konumlu alanlar küçük pencerelerde üst üste binmesin.
            sayfaAlani.AutoScrollMinSize = sayfa is FrmAnaSayfa ? Size.Empty :
                LogicalToDeviceUnits(new Size(820, 500));
            aktifSayfa = sayfa;
            sayfa.Show();
            sayfa.BringToFront();
            lblBaslik.Text = baslik;

            // Açık olan sayfanın menü düğmesini belirginleştirir.
            foreach (var dugme in pnlMenu.Controls.OfType<SimpleButton>())
                dugme.Enabled = dugme != secilenDugme;
        }
    }
}
