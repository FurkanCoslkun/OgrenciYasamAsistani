namespace OgrenciYasamAsistani
{
    partial class FrmAnaSayfa
    {
        private DevExpress.XtraEditors.LabelControl lblTarih;
        private Label lblDersOzeti;
        private Label lblSiradaki;
        private Label lblCalisma;
        private Label lblFinans;
        private DevExpress.XtraEditors.ListBoxControl lstPlanlar;
        private DevExpress.XtraGrid.GridControl grdBugun;
        private DevExpress.XtraEditors.SimpleButton btnYenile;
        private DevExpress.XtraEditors.LabelControl lblHosGeldin;
        private DevExpress.XtraEditors.LabelControl lblGorevBaslik;
        private DevExpress.XtraEditors.ListBoxControl lstBugunkuGorevler;
        private DevExpress.XtraEditors.LabelControl lblGorevOzeti;
        private DevExpress.XtraEditors.SimpleButton btnGorevDurumu;
        private DevExpress.XtraEditors.SimpleButton btnDuzenle;
        private DevExpress.XtraEditors.SimpleButton btnSil;

        private void InitializeComponent()
        {
            lblTarih = new DevExpress.XtraEditors.LabelControl();
            lblDersOzeti = new Label();
            lblSiradaki = new Label();
            lblCalisma = new Label();
            lblFinans = new Label();
            lstPlanlar = new DevExpress.XtraEditors.ListBoxControl();
            grdBugun = new DevExpress.XtraGrid.GridControl();
            btnYenile = new DevExpress.XtraEditors.SimpleButton();
            lblHosGeldin = new DevExpress.XtraEditors.LabelControl();
            lblGorevBaslik = new DevExpress.XtraEditors.LabelControl();
            lstBugunkuGorevler = new DevExpress.XtraEditors.ListBoxControl();
            lblGorevOzeti = new DevExpress.XtraEditors.LabelControl();
            btnGorevDurumu = new DevExpress.XtraEditors.SimpleButton();
            btnDuzenle = new DevExpress.XtraEditors.SimpleButton();
            btnSil = new DevExpress.XtraEditors.SimpleButton();
            SuspendLayout();
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 742);
            Name = "FrmAnaSayfa";
            Text = "Ana Sayfa";
            BackColor = AnaTema.Zemin;
            AutoScroll = true;
            lblHosGeldin.Text = "Günün özeti";
            lblHosGeldin.Appearance.Font = AnaTema.Yazi(14, true);
            lblHosGeldin.Appearance.ForeColor = AnaTema.Metin;
            lblTarih.Appearance.Font = AnaTema.Yazi(10);
            lblTarih.Appearance.ForeColor = AnaTema.Soluk;
            lblGorevBaslik.Text = "Bugünkü görevler";
            lblGorevBaslik.Appearance.Font = AnaTema.Yazi(11, true);
            lblGorevBaslik.Appearance.ForeColor = AnaTema.Metin;
            lblGorevOzeti.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblGorevOzeti.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblGorevOzeti.Appearance.ForeColor = AnaTema.Soluk;
            grdBugun.AccessibleName = "Bugünün dersleri";
            lstBugunkuGorevler.AccessibleName = "Bugünkü görevler";
            lstPlanlar.AccessibleName = "Aylık bütçe, uyarılar ve birikim hedefleri";
            btnYenile.Text = "Yenile";
            btnGorevDurumu.Text = "Tamamla";
            btnDuzenle.Text = "Düzenle";
            btnSil.Text = "Sil";
            btnGorevDurumu.Enabled = btnDuzenle.Enabled = btnSil.Enabled = false;
            btnSil.Appearance.ForeColor = Color.Firebrick;
            lblTarih.Name = "lblTarih";
            lblDersOzeti.Name = "lblDersOzeti";
            lblSiradaki.Name = "lblSiradaki";
            lblCalisma.Name = "lblCalisma";
            lblFinans.Name = "lblFinans";
            lstPlanlar.Name = "lstPlanlar";
            grdBugun.Name = "grdBugun";
            btnYenile.Name = "btnYenile";
            lblHosGeldin.Name = "lblHosGeldin";
            lblGorevBaslik.Name = "lblGorevBaslik";
            lstBugunkuGorevler.Name = "lstBugunkuGorevler";
            lblGorevOzeti.Name = "lblGorevOzeti";
            btnGorevDurumu.Name = "btnGorevDurumu";
            btnDuzenle.Name = "btnDuzenle";
            btnSil.Name = "btnSil";
            ResumeLayout(false);
        }
    }
}
