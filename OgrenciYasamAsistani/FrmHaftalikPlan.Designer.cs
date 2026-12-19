namespace OgrenciYasamAsistani
{
    partial class FrmHaftalikPlan
    {
        private DevExpress.XtraEditors.SimpleButton btnOncekiHafta;
        private DevExpress.XtraEditors.LabelControl lblHafta;
        private DevExpress.XtraEditors.SimpleButton btnSonrakiHafta;
        private DevExpress.XtraEditors.ListBoxControl lstHaftalikGorevler;
        private Label lblDurum;
        private DevExpress.XtraEditors.SimpleButton btnYenile;
        private DevExpress.XtraEditors.SimpleButton btnGorevDurumu;
        private DevExpress.XtraEditors.SimpleButton btnDuzenle;
        private DevExpress.XtraEditors.SimpleButton btnSil;

        private void InitializeComponent()
        {
            btnOncekiHafta = new DevExpress.XtraEditors.SimpleButton();
            lblHafta = new DevExpress.XtraEditors.LabelControl();
            btnSonrakiHafta = new DevExpress.XtraEditors.SimpleButton();
            lstHaftalikGorevler = new DevExpress.XtraEditors.ListBoxControl();
            lblDurum = new Label();
            btnYenile = new DevExpress.XtraEditors.SimpleButton();
            btnGorevDurumu = new DevExpress.XtraEditors.SimpleButton();
            btnDuzenle = new DevExpress.XtraEditors.SimpleButton();
            btnSil = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)lstHaftalikGorevler).BeginInit();
            SuspendLayout();
            //
            // btnOncekiHafta
            //
            btnOncekiHafta.Location = new Point(12, 12);
            btnOncekiHafta.Name = "btnOncekiHafta";
            btnOncekiHafta.Size = new Size(112, 28);
            btnOncekiHafta.TabIndex = 0;
            btnOncekiHafta.Text = "Önceki hafta";
            btnOncekiHafta.Enabled = false;
            //
            // lblHafta
            //
            lblHafta.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblHafta.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblHafta.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            lblHafta.Location = new Point(132, 12);
            lblHafta.Name = "lblHafta";
            lblHafta.Size = new Size(536, 28);
            lblHafta.Text = "Haftalık plan";
            //
            // btnSonrakiHafta
            //
            btnSonrakiHafta.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSonrakiHafta.Location = new Point(676, 12);
            btnSonrakiHafta.Name = "btnSonrakiHafta";
            btnSonrakiHafta.Size = new Size(112, 28);
            btnSonrakiHafta.TabIndex = 1;
            btnSonrakiHafta.Text = "Sonraki hafta";
            btnSonrakiHafta.Enabled = false;
            //
            // lstHaftalikGorevler
            //
            lstHaftalikGorevler.AccessibleName = "Haftalık görevler";
            lstHaftalikGorevler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstHaftalikGorevler.Location = new Point(12, 52);
            lstHaftalikGorevler.Name = "lstHaftalikGorevler";
            lstHaftalikGorevler.Size = new Size(776, 394);
            lstHaftalikGorevler.TabIndex = 2;
            lstHaftalikGorevler.HorizontalScrollbar = true;
            lblDurum.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblDurum.Location = new Point(12, 454);
            lblDurum.Size = new Size(382, 36);
            lblDurum.Name = "lblDurum";
            lblDurum.TextAlign = ContentAlignment.MiddleLeft;
            btnYenile.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnYenile.Location = new Point(692, 458);
            btnYenile.Size = new Size(96, 28);
            btnYenile.Name = "btnYenile";
            btnYenile.Text = "Yenile";
            btnYenile.TabIndex = 6;
            btnGorevDurumu.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnGorevDurumu.Enabled = false;
            btnGorevDurumu.Location = new Point(404, 458);
            btnGorevDurumu.Name = "btnGorevDurumu";
            btnGorevDurumu.Size = new Size(96, 28);
            btnGorevDurumu.TabIndex = 3;
            btnGorevDurumu.Text = "Tamamla";
            btnDuzenle.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDuzenle.Enabled = false;
            btnDuzenle.Location = new Point(508, 458);
            btnDuzenle.Name = "btnDuzenle";
            btnDuzenle.Size = new Size(96, 28);
            btnDuzenle.TabIndex = 4;
            btnDuzenle.Text = "Düzenle";
            btnSil.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSil.Appearance.ForeColor = Color.Firebrick;
            btnSil.Appearance.Options.UseForeColor = true;
            btnSil.Enabled = false;
            btnSil.Location = new Point(612, 458);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(72, 28);
            btnSil.TabIndex = 5;
            btnSil.Text = "Sil";
            //
            // FrmHaftalikPlan
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 500);
            Controls.Add(btnOncekiHafta);
            Controls.Add(lblHafta);
            Controls.Add(btnSonrakiHafta);
            Controls.Add(lstHaftalikGorevler);
            Controls.Add(lblDurum);
            Controls.Add(btnYenile);
            Controls.Add(btnGorevDurumu);
            Controls.Add(btnDuzenle);
            Controls.Add(btnSil);
            MinimumSize = new Size(520, 320);
            Name = "FrmHaftalikPlan";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Haftalık Plan";
            ((System.ComponentModel.ISupportInitialize)lstHaftalikGorevler).EndInit();
            ResumeLayout(false);
        }
    }
}
