namespace OgrenciYasamAsistani
{
    partial class FrmGorevlerim
    {
        private DevExpress.XtraEditors.CheckButton btnGecikenler;
        private DevExpress.XtraEditors.CheckButton btnBugun;
        private DevExpress.XtraEditors.CheckButton btnYaklasanlar;
        private DevExpress.XtraEditors.SimpleButton btnYenile;
        private DevExpress.XtraEditors.LabelControl lblAciklama;
        private DevExpress.XtraEditors.ListBoxControl lstGorevler;
        private Label lblDurum;
        private DevExpress.XtraEditors.SimpleButton btnGorevDurumu;
        private DevExpress.XtraEditors.SimpleButton btnDuzenle;
        private DevExpress.XtraEditors.SimpleButton btnSil;

        private void InitializeComponent()
        {
            btnGecikenler = new DevExpress.XtraEditors.CheckButton();
            btnBugun = new DevExpress.XtraEditors.CheckButton();
            btnYaklasanlar = new DevExpress.XtraEditors.CheckButton();
            btnYenile = new DevExpress.XtraEditors.SimpleButton();
            lblAciklama = new DevExpress.XtraEditors.LabelControl();
            lstGorevler = new DevExpress.XtraEditors.ListBoxControl();
            lblDurum = new Label();
            btnGorevDurumu = new DevExpress.XtraEditors.SimpleButton();
            btnDuzenle = new DevExpress.XtraEditors.SimpleButton();
            btnSil = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)lstGorevler).BeginInit();
            SuspendLayout();
            //
            // Aynı GroupIndex değeri bir seferde yalnızca bir filtrenin seçilmesini sağlar.
            //
            btnGecikenler.GroupIndex = 1;
            btnGecikenler.Location = new Point(16, 16);
            btnGecikenler.Name = "btnGecikenler";
            btnGecikenler.Size = new Size(124, 32);
            btnGecikenler.TabIndex = 0;
            btnGecikenler.Text = "Gecikenler";
            btnBugun.GroupIndex = 1;
            btnBugun.Checked = true;
            btnBugun.Location = new Point(148, 16);
            btnBugun.Name = "btnBugun";
            btnBugun.Size = new Size(112, 32);
            btnBugun.TabIndex = 1;
            btnBugun.Text = "Bugün";
            btnYaklasanlar.GroupIndex = 1;
            btnYaklasanlar.Location = new Point(268, 16);
            btnYaklasanlar.Name = "btnYaklasanlar";
            btnYaklasanlar.Size = new Size(132, 32);
            btnYaklasanlar.TabIndex = 2;
            btnYaklasanlar.Text = "Yaklaşanlar";
            btnYenile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnYenile.Location = new Point(688, 16);
            btnYenile.Name = "btnYenile";
            btnYenile.Size = new Size(96, 32);
            btnYenile.TabIndex = 3;
            btnYenile.Text = "Yenile";
            //
            // Görev listesi
            //
            lblAciklama.Appearance.FontStyleDelta = FontStyle.Bold;
            lblAciklama.Appearance.Options.UseFont = true;
            lblAciklama.Location = new Point(16, 68);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.Text = "Bugünün görevleri";
            lstGorevler.AccessibleName = "Filtrelenmiş görevler";
            lstGorevler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstGorevler.HorizontalScrollbar = true;
            lstGorevler.ItemHeight = 30;
            lstGorevler.Location = new Point(16, 94);
            lstGorevler.Name = "lstGorevler";
            lstGorevler.Size = new Size(768, 348);
            lstGorevler.TabIndex = 4;
            lblDurum.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblDurum.Location = new Point(16, 452);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(472, 36);
            lblDurum.TextAlign = ContentAlignment.MiddleLeft;
            //
            // Seçilen satıra ait işlemler
            //
            btnGorevDurumu.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnGorevDurumu.Enabled = false;
            btnGorevDurumu.Location = new Point(504, 456);
            btnGorevDurumu.Name = "btnGorevDurumu";
            btnGorevDurumu.Size = new Size(96, 28);
            btnGorevDurumu.TabIndex = 5;
            btnGorevDurumu.Text = "Tamamla";
            btnDuzenle.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDuzenle.Enabled = false;
            btnDuzenle.Location = new Point(608, 456);
            btnDuzenle.Name = "btnDuzenle";
            btnDuzenle.Size = new Size(96, 28);
            btnDuzenle.TabIndex = 6;
            btnDuzenle.Text = "Düzenle";
            btnSil.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSil.Appearance.ForeColor = Color.Firebrick;
            btnSil.Appearance.Options.UseForeColor = true;
            btnSil.Enabled = false;
            btnSil.Location = new Point(712, 456);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(72, 28);
            btnSil.TabIndex = 7;
            btnSil.Text = "Sil";
            //
            // FrmGorevlerim
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 500);
            Controls.Add(btnGecikenler);
            Controls.Add(btnBugun);
            Controls.Add(btnYaklasanlar);
            Controls.Add(btnYenile);
            Controls.Add(lblAciklama);
            Controls.Add(lstGorevler);
            Controls.Add(lblDurum);
            Controls.Add(btnGorevDurumu);
            Controls.Add(btnDuzenle);
            Controls.Add(btnSil);
            MinimumSize = new Size(580, 330);
            Name = "FrmGorevlerim";
            Text = "Görevlerim";
            ((System.ComponentModel.ISupportInitialize)lstGorevler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
