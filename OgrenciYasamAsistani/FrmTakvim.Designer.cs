namespace OgrenciYasamAsistani
{
    partial class FrmTakvim
    {
        private DevExpress.XtraEditors.PanelControl pnlGorev;
        private DevExpress.XtraEditors.LabelControl lblGorevBasligi;
        private DevExpress.XtraEditors.TextEdit txtGorevBasligi;
        private DevExpress.XtraEditors.SimpleButton btnGorevEkle;
        private DevExpress.XtraEditors.Controls.CalendarControl takvim;
        private Label lblSecimBilgisi;

        private void InitializeComponent()
        {
            pnlGorev = new DevExpress.XtraEditors.PanelControl();
            lblGorevBasligi = new DevExpress.XtraEditors.LabelControl();
            txtGorevBasligi = new DevExpress.XtraEditors.TextEdit();
            btnGorevEkle = new DevExpress.XtraEditors.SimpleButton();
            takvim = new DevExpress.XtraEditors.Controls.CalendarControl();
            lblSecimBilgisi = new Label();
            pnlGorev.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtGorevBasligi.Properties).BeginInit();
            SuspendLayout();
            //
            // pnlGorev
            //
            pnlGorev.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlGorev.Dock = DockStyle.Top;
            pnlGorev.Name = "pnlGorev";
            pnlGorev.Size = new Size(412, 70);
            pnlGorev.TabIndex = 0;
            //
            // lblGorevBasligi
            //
            lblGorevBasligi.Location = new Point(0, 7);
            lblGorevBasligi.Name = "lblGorevBasligi";
            lblGorevBasligi.Text = "Görev başlığı";
            //
            // txtGorevBasligi
            //
            txtGorevBasligi.AccessibleName = "Görev başlığı";
            txtGorevBasligi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtGorevBasligi.Location = new Point(0, 31);
            txtGorevBasligi.Name = "txtGorevBasligi";
            txtGorevBasligi.Properties.MaxLength = 150;
            txtGorevBasligi.Size = new Size(296, 20);
            txtGorevBasligi.TabIndex = 0;
            //
            // btnGorevEkle
            //
            btnGorevEkle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnGorevEkle.Location = new Point(304, 28);
            btnGorevEkle.Name = "btnGorevEkle";
            btnGorevEkle.Size = new Size(108, 26);
            btnGorevEkle.TabIndex = 1;
            btnGorevEkle.Text = "Görev Ekle";
            pnlGorev.Controls.Add(lblGorevBasligi);
            pnlGorev.Controls.Add(txtGorevBasligi);
            pnlGorev.Controls.Add(btnGorevEkle);
            //
            // takvim
            //
            takvim.AccessibleName = "Görev tarihleri";
            takvim.AutoSize = false;
            takvim.Dock = DockStyle.Fill;
            takvim.FirstDayOfWeek = DayOfWeek.Monday;
            takvim.Name = "takvim";
            takvim.SelectionMode = DevExpress.XtraEditors.Repository.CalendarSelectionMode.Multiple;
            takvim.TabIndex = 1;
            //
            // lblSecimBilgisi
            //
            lblSecimBilgisi.Dock = DockStyle.Bottom;
            lblSecimBilgisi.Height = 36;
            lblSecimBilgisi.Name = "lblSecimBilgisi";
            lblSecimBilgisi.Text = "Ayrı günleri birlikte seçmek için Ctrl tuşuyla tıkla.";
            lblSecimBilgisi.TextAlign = ContentAlignment.MiddleLeft;
            //
            // FrmTakvim
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(436, 412);
            Controls.Add(takvim);
            Controls.Add(pnlGorev);
            Controls.Add(lblSecimBilgisi);
            MinimumSize = new Size(370, 400);
            Name = "FrmTakvim";
            Padding = new Padding(12);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Görev Takvimi";
            ((System.ComponentModel.ISupportInitialize)txtGorevBasligi.Properties).EndInit();
            pnlGorev.ResumeLayout(false);
            pnlGorev.PerformLayout();
            ResumeLayout(false);
        }
    }
}
