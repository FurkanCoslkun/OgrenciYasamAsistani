namespace OgrenciYasamAsistani
{
    partial class FrmAnaSayfa
    {
        private DevExpress.XtraEditors.LabelControl lblTarih;
        private DevExpress.XtraEditors.LabelControl lblHosGeldin;
        private DevExpress.XtraEditors.LabelControl lblGorevBaslik;
        private DevExpress.XtraEditors.ListBoxControl lstBugunkuGorevler;
        private DevExpress.XtraEditors.LabelControl lblGorevOzeti;
        private DevExpress.XtraEditors.SimpleButton btnGorevDurumu;
        private DevExpress.XtraEditors.SimpleButton btnDuzenle;

        private void InitializeComponent()
        {
            lblTarih = new DevExpress.XtraEditors.LabelControl();
            lblHosGeldin = new DevExpress.XtraEditors.LabelControl();
            lblGorevBaslik = new DevExpress.XtraEditors.LabelControl();
            lstBugunkuGorevler = new DevExpress.XtraEditors.ListBoxControl();
            lblGorevOzeti = new DevExpress.XtraEditors.LabelControl();
            btnGorevDurumu = new DevExpress.XtraEditors.SimpleButton();
            btnDuzenle = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)lstBugunkuGorevler).BeginInit();
            SuspendLayout();
            lblHosGeldin.Location = new Point(20, 20);
            lblHosGeldin.Name = "lblHosGeldin";
            lblHosGeldin.Text = "Hoş geldin! Gününe buradan göz atabilirsin.";
            lblTarih.Location = new Point(20, 52);
            lblTarih.Name = "lblTarih";
            lblTarih.Text = "Bugün";
            lblGorevBaslik.Location = new Point(20, 96);
            lblGorevBaslik.Name = "lblGorevBaslik";
            lblGorevBaslik.Text = "Bugünkü Görevler";
            lstBugunkuGorevler.AccessibleName = "Bugünkü görevler";
            lstBugunkuGorevler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstBugunkuGorevler.HorizontalScrollbar = true;
            lstBugunkuGorevler.Location = new Point(20, 120);
            lstBugunkuGorevler.Name = "lstBugunkuGorevler";
            lstBugunkuGorevler.Size = new Size(760, 332);
            lstBugunkuGorevler.TabIndex = 0;
            lblGorevOzeti.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblGorevOzeti.Location = new Point(20, 466);
            lblGorevOzeti.Name = "lblGorevOzeti";
            lblGorevOzeti.Text = "Görevler yükleniyor…";
            btnGorevDurumu.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnGorevDurumu.Enabled = false;
            btnGorevDurumu.Location = new Point(548, 458);
            btnGorevDurumu.Name = "btnGorevDurumu";
            btnGorevDurumu.Size = new Size(112, 28);
            btnGorevDurumu.TabIndex = 1;
            btnGorevDurumu.Text = "Tamamla";
            btnDuzenle.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDuzenle.Enabled = false;
            btnDuzenle.Location = new Point(668, 458);
            btnDuzenle.Name = "btnDuzenle";
            btnDuzenle.Size = new Size(112, 28);
            btnDuzenle.TabIndex = 2;
            btnDuzenle.Text = "Düzenle";
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 500);
            Controls.Add(lblHosGeldin);
            Controls.Add(lblTarih);
            Controls.Add(lblGorevBaslik);
            Controls.Add(lstBugunkuGorevler);
            Controls.Add(lblGorevOzeti);
            Controls.Add(btnGorevDurumu);
            Controls.Add(btnDuzenle);
            Name = "FrmAnaSayfa";
            Text = "Ana Sayfa";
            ((System.ComponentModel.ISupportInitialize)lstBugunkuGorevler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
