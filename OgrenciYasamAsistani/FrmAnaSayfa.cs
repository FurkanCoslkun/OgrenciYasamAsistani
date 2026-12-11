using System.Globalization;

namespace OgrenciYasamAsistani
{
    public partial class FrmAnaSayfa : Form
    {
        public FrmAnaSayfa()
        {
            InitializeComponent();
            // Ana sayfaya dönüldüğünde tarihi de yeniler.
            VisibleChanged += (_, _) => lblTarih.Text = DateTime.Today.ToString("d MMMM yyyy dddd", CultureInfo.GetCultureInfo("tr-TR"));
        }
    }
}
