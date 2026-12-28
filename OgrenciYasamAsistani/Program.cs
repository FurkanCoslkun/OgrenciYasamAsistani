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
            // Giriş penceresi kapatılırsa ana sayfa açılmadan uygulama sonlanır.
            using (var giris = new FrmGiris())
            {
                if (giris.ShowDialog() != DialogResult.OK) return;
            }
            Application.Run(new FrmAnaPencere());
        }
    }
}
