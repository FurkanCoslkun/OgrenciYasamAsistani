using DevExpress.XtraEditors;

namespace OgrenciYasamAsistani
{
    public partial class FrmAnaPencere : Form
    {
        private readonly Dictionary<string, Form> sayfalar = new();
        private Form? aktifSayfa;

        public FrmAnaPencere()
        {
            InitializeComponent();
            btnAnaSayfa.Click += (_, _) => SayfaAc("Ana Sayfa", () => new FrmAnaSayfa(), btnAnaSayfa);
            btnDonemler.Click += (_, _) => SayfaAc("Dönemler", () => new FrmDonemler(), btnDonemler);
            btnDevamsizlik.Click += (_, _) => SayfaAc("Devamsızlık", () => new FrmDevamsizlik(), btnDevamsizlik);
            btnDersler.Click += (_, _) => SayfaAc("Dersler", () => new Form1(), btnDersler);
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
            };
            Shown += (_, _) => SayfaAc("Ana Sayfa", () => new FrmAnaSayfa(), btnAnaSayfa);
        }

        private void SayfaAc(string baslik, Func<Form> olustur, SimpleButton secilenDugme)
        {
            // Her ekranı bir kez oluştururuz; geçişte yazılan bilgiler kaybolmaz.
            if (!sayfalar.TryGetValue(baslik, out var sayfa))
            {
                sayfa = olustur();
                sayfa.TopLevel = false; // Formu ayrı pencere yerine içerik alanına yerleştirir.
                sayfa.FormBorderStyle = FormBorderStyle.None;
                sayfa.MinimumSize = Size.Empty;
                sayfa.Dock = DockStyle.Fill;
                pnlIcerik.Controls.Add(sayfa);
                sayfalar.Add(baslik, sayfa);
            }

            if (aktifSayfa != sayfa)
                aktifSayfa?.Hide();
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
