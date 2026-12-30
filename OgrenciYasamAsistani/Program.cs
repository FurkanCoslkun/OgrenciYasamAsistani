namespace OgrenciYasamAsistani
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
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
                ApiBaglantisi.Istemci.DefaultRequestHeaders.Authorization = null;
                if (!pencere.OturumKapatildi) return;
            }
        }
    }
}
