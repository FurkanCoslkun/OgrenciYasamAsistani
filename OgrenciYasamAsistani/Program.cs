namespace OgrenciYasamAsistani
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            while (true)
            {
                using (var giris = new FrmGiris())
                {
                    if (giris.ShowDialog() != DialogResult.OK) return;
                }
                // Hesap değişince eski sayfaları ve yetkilendirme bilgisini taşımayız.
                using var pencere = new FrmAnaPencere();
                Application.Run(pencere);
                ApiBaglantisi.OturumuKapat();
                if (!pencere.OturumKapatildi) return;
            }
        }
    }
}
