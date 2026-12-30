using DevExpress.XtraEditors;
using System.Globalization;

namespace OgrenciYasamAsistani
{
    public partial class FrmGorevSil : XtraForm
    {
        public bool TumGunler { get; private set; }

        public FrmGorevSil(HaftalikGorevSatiri gorev)
        {
            InitializeComponent();
            SayfaTemasi.Uygula(this);
            lblBaslik.Text = gorev.Baslik;
            lblTarih.Text = gorev.Tarih.ToString("d MMMM yyyy dddd", CultureInfo.GetCultureInfo("tr-TR"));
            ActiveControl = btnIptal;
            btnTekGun.Click += (_, _) =>
            {
                if (OkulApi.Onayla(this, $"{gorev.Baslik} • {lblTarih.Text}"))
                    DialogResult = DialogResult.OK;
            };
            btnTumGunler.Click += TumGunleriOnayla;
        }

        private void TumGunleriOnayla(object? sender, EventArgs e)
        {
            // Diğer haftalardaki ve tamamlanan günlerdeki kayıtlar da silineceği için tekrar sorarız.
            var yanit = XtraMessageBox.Show(this,
                $"“{lblBaslik.Text}” görevi tamamlanan günler dahil tüm tarihlerden kalıcı olarak silinecek.\n\nDevam etmek istiyor musun?",
                "Tüm günlerden sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (yanit != DialogResult.Yes) return;

            TumGunler = true;
            DialogResult = DialogResult.OK;
        }
    }
}
