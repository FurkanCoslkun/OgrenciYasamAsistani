using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;

namespace OgrenciYasamAsistani;

// Yönlendirmeler veri kaynağına eklenmez ve kayıt gibi seçilemez.
internal static class BosAlan
{
    public static void Liste(ListBoxControl liste)
    {
        liste.CustomDrawEmptyForeground += (_, e) =>
        {
            if (liste.DataSource == null)
            {
                if (liste.Name is "lstKaynaklar" or "lstKayitlar" or "lstGecmis")
                    Ciz(e.Cache.Graphics, e.Bounds, "\uE82D", "Önce bir ders seç", "Derslerini Dersler ekranından ekleyebilirsin.");
                return;
            }
            var (simge, baslik, ipucu) = liste.Name switch
            {
                "lstDonemler" => ("\uE8B7", "Henüz dönem yok", "Dönem adını yazıp Dönem Ekle’ye bas."),
                "lstDersler" => ("\uE82D", "Listede ders yok", "Yukarıdan ders ekleyebilir veya dönem filtresini değiştirebilirsin."),
                "lstKaynaklar" => ("\uE8F4", "Kaynak yok", "Not, bağlantı veya PDF ekleyebilirsin."),
                "lstKayitlar" => ("\uE916", "Çalışma kaydı yok", "Kronometreyi başlat veya çalıştığın süreyi elle gir."),
                "lstGecmis" => ("\uE7BA", "Bu ders için devamsızlık kaydı yok", ""),
                "lstBugunkuGorevler" => ("\uE787", "Takvimden bugüne görev ekleyebilirsin.", ""),
                "lstHaftalikGorevler" => ("\uE8F1", "Haftan boş", "Takvimde bir veya birkaç gün seçerek görev ekleyebilirsin."),
                "lstSecilenGunGorevleri" => ("\uE787", "Seçili gün için görev yok", "Başlık girip Görev Ekle’ye bas."),
                _ => ("\uE9D5", "Bu filtrede görev yok", "Diğer filtrelere bakabilir veya takvimden görev ekleyebilirsin.")
            };
            Ciz(e.Cache.Graphics, e.Bounds, simge, baslik, ipucu);
        };
    }

    public static void Tablo(GridView tablo)
    {
        tablo.CustomDrawEmptyForeground += (_, e) =>
        {
            if (tablo.GridControl.DataSource == null) return;
            var (simge, baslik, ipucu) = tablo.GridControl.FindForm() switch
            {
                FrmAnaSayfa => ("\uE8FD", "Bugün için planlanmış ders yok", ""),
                FrmCalismaHedefleri => ("\uE7C1", "Hedef belirleyecek ders yok", "Önce Dersler ekranından bir ders ekle."),
                FrmDevamsizlik => ("\uE7BA", "Takip edilecek ders yok", "Ders eklerken devamsızlık limitini saat olarak belirleyebilirsin."),
                FrmFinansHesaplari => ("\uE8C7", "İlk hesabını ekle", "Hesabına bir ad ver, türünü seç ve başlangıç bakiyeni gir."),
                FrmGelirGider => ("\uE8CB", "Listede işlem yok", "Yeni bir gelir veya gider ekleyebilir ya da filtreleri temizleyebilirsin."),
                FrmHesapTransferleri => ("\uE8AB", "Listede transfer yok", "Transfer için iki ayrı hesap seç veya filtreleri temizle."),
                FrmButceler => ("\uE8EC", "Bu ay için bütçe yok", "Genel bütçeni veya kategoriye özel harcama limitini belirle."),
                FrmBirikimHedefleri => ("\uE734", "İlk birikim hedefini belirle", "Bir hesap seç ve ulaşmak istediğin tutarı yaz."),
                _ => ("\uE8EC", "Listede kayıt yok", "")
            };
            Ciz(e.Cache.Graphics, e.Bounds, simge, baslik, ipucu);
        };
    }

    public static Panel PanelOlustur(string simge, string baslik, string ipucu)
    {
        var panel = new Panel {
            BackColor = Color.White, Dock = DockStyle.Fill,
            AccessibleName = baslik, AccessibleDescription = ipucu
        };
        panel.Paint += (_, e) => Ciz(e.Graphics, panel.ClientRectangle, simge, baslik, ipucu);
        panel.Resize += (_, _) => panel.Invalidate();
        return panel;
    }

    private static void Ciz(Graphics g, Rectangle alan, string simge, string baslik, string ipucu)
    {
        int Birim(int deger) => (int)Math.Round(deger * g.DpiY / 96);
        if (alan.Width < Birim(70) || alan.Height < Birim(18)) return;
        alan.Inflate(-Birim(10), 0);
        const TextFormatFlags ortala = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
            TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis;
        bool buyuk = alan.Height >= Birim(140);
        bool detay = ipucu.Length > 0 && alan.Height >= Birim(84);
        int y = alan.Top + (alan.Height - Birim((buyuk ? 58 : 0) + 24 + (detay ? 42 : 0))) / 2;
        if (buyuk)
        {
            var daire = new Rectangle(alan.Left + (alan.Width - Birim(46)) / 2, y, Birim(46), Birim(46));
            using var fon = new SolidBrush(Color.FromArgb(233, 240, 255));
            using var ikon = new Font("Segoe MDL2 Assets", 16);
            var durum = g.Save();
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.FillEllipse(fon, daire);
            g.Restore(durum);
            TextRenderer.DrawText(g, simge, ikon, daire, AnaTema.Mavi, ortala | TextFormatFlags.SingleLine);
            y += Birim(58);
        }
        using var yazi = AnaTema.Yazi(buyuk ? 11 : 9, buyuk);
        TextRenderer.DrawText(g, baslik, yazi, new Rectangle(alan.X, y, alan.Width, Birim(24)),
            AnaTema.Metin, ortala | TextFormatFlags.SingleLine);
        if (!detay) return;
        using var bilgi = AnaTema.Yazi(9);
        TextRenderer.DrawText(g, ipucu, bilgi, new Rectangle(alan.X, y + Birim(25), alan.Width, Birim(40)),
            AnaTema.Soluk, TextFormatFlags.HorizontalCenter | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);
    }
}
