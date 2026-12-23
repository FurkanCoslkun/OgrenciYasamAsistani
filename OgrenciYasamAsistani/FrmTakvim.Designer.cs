namespace OgrenciYasamAsistani
{
    partial class FrmTakvim
    {
        private DevExpress.XtraEditors.PanelControl pnlGorev;
        private DevExpress.XtraEditors.LabelControl lblGorevBasligi;
        private DevExpress.XtraEditors.TextEdit txtGorevBasligi;
        private DevExpress.XtraEditors.LabelControl lblDers;
        private DevExpress.XtraEditors.LookUpEdit cmbDers;
        private DevExpress.XtraEditors.SimpleButton btnGorevEkle;
        private TableLayoutPanel pnlTakvim;
        private DevExpress.XtraEditors.Controls.CalendarControl takvim;
        private DevExpress.XtraEditors.LabelControl lblRenkler;
        private DevExpress.XtraEditors.LabelControl lblSecilenTarih;
        private DevExpress.XtraEditors.SimpleButton btnYenile;
        private DevExpress.XtraEditors.ListBoxControl lstSecilenGunGorevleri;
        private DevExpress.XtraEditors.LabelControl lblGorevDurumu;
        private FlowLayoutPanel pnlGorevIslemleri;
        private DevExpress.XtraEditors.SimpleButton btnGorevDurumu;
        private DevExpress.XtraEditors.SimpleButton btnDuzenle;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private Label lblSecimBilgisi;

        private void InitializeComponent()
        {
            pnlGorev = new DevExpress.XtraEditors.PanelControl();
            lblGorevBasligi = new DevExpress.XtraEditors.LabelControl();
            txtGorevBasligi = new DevExpress.XtraEditors.TextEdit();
            lblDers = new DevExpress.XtraEditors.LabelControl();
            cmbDers = new DevExpress.XtraEditors.LookUpEdit();
            btnGorevEkle = new DevExpress.XtraEditors.SimpleButton();
            pnlTakvim = new TableLayoutPanel();
            takvim = new DevExpress.XtraEditors.Controls.CalendarControl();
            lblRenkler = new DevExpress.XtraEditors.LabelControl();
            lblSecilenTarih = new DevExpress.XtraEditors.LabelControl();
            btnYenile = new DevExpress.XtraEditors.SimpleButton();
            lstSecilenGunGorevleri = new DevExpress.XtraEditors.ListBoxControl();
            lblGorevDurumu = new DevExpress.XtraEditors.LabelControl();
            pnlGorevIslemleri = new FlowLayoutPanel();
            btnGorevDurumu = new DevExpress.XtraEditors.SimpleButton();
            btnDuzenle = new DevExpress.XtraEditors.SimpleButton();
            btnSil = new DevExpress.XtraEditors.SimpleButton();
            lblSecimBilgisi = new Label();
            pnlGorev.SuspendLayout();
            pnlTakvim.SuspendLayout();
            pnlGorevIslemleri.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)lstSecilenGunGorevleri).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtGorevBasligi.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbDers.Properties).BeginInit();
            SuspendLayout();
            //
            // pnlGorev
            //
            pnlGorev.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlGorev.Dock = DockStyle.Top;
            pnlGorev.Name = "pnlGorev";
            pnlGorev.Size = new Size(796, 70);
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
            txtGorevBasligi.Size = new Size(440, 20);
            txtGorevBasligi.TabIndex = 0;
            //
            // Ders seçimi
            //
            lblDers.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDers.Location = new Point(452, 7);
            lblDers.Name = "lblDers";
            lblDers.Text = "Ders (isteğe bağlı)";
            cmbDers.AccessibleName = "Görevin dersi";
            cmbDers.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbDers.Location = new Point(452, 31);
            cmbDers.Name = "cmbDers";
            cmbDers.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
                new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbDers.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo("DersVeDonem", "Ders"));
            cmbDers.Properties.DisplayMember = "DersVeDonem";
            cmbDers.Properties.ValueMember = "DersId";
            cmbDers.Properties.NullText = "Kişisel";
            cmbDers.Properties.ShowHeader = false;
            cmbDers.Properties.ShowFooter = false;
            cmbDers.Size = new Size(228, 20);
            cmbDers.TabIndex = 1;
            //
            // btnGorevEkle
            //
            btnGorevEkle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnGorevEkle.Location = new Point(688, 28);
            btnGorevEkle.Name = "btnGorevEkle";
            btnGorevEkle.Size = new Size(108, 26);
            btnGorevEkle.TabIndex = 2;
            btnGorevEkle.Text = "Görev Ekle";
            pnlGorev.Controls.Add(lblGorevBasligi);
            pnlGorev.Controls.Add(txtGorevBasligi);
            pnlGorev.Controls.Add(lblDers);
            pnlGorev.Controls.Add(cmbDers);
            pnlGorev.Controls.Add(btnGorevEkle);
            //
            // pnlTakvim
            //
            pnlTakvim.ColumnCount = 3;
            pnlTakvim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 47F));
            pnlTakvim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 53F));
            pnlTakvim.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 84F));
            pnlTakvim.RowCount = 4;
            pnlTakvim.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            pnlTakvim.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlTakvim.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            pnlTakvim.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            pnlTakvim.Dock = DockStyle.Fill;
            pnlTakvim.Name = "pnlTakvim";
            pnlTakvim.TabIndex = 1;
            pnlTakvim.Controls.Add(takvim, 0, 0);
            pnlTakvim.SetRowSpan(takvim, 2);
            pnlTakvim.Controls.Add(lblRenkler, 0, 2);
            pnlTakvim.Controls.Add(lblSecilenTarih, 1, 0);
            pnlTakvim.Controls.Add(btnYenile, 2, 0);
            pnlTakvim.Controls.Add(lstSecilenGunGorevleri, 1, 1);
            pnlTakvim.SetColumnSpan(lstSecilenGunGorevleri, 2);
            pnlTakvim.Controls.Add(lblGorevDurumu, 1, 2);
            pnlTakvim.SetColumnSpan(lblGorevDurumu, 2);
            pnlTakvim.Controls.Add(lblSecimBilgisi, 0, 3);
            pnlTakvim.Controls.Add(pnlGorevIslemleri, 1, 3);
            pnlTakvim.SetColumnSpan(pnlGorevIslemleri, 2);
            //
            // takvim
            //
            takvim.AccessibleName = "Görev tarihleri";
            takvim.AutoSize = false;
            takvim.Dock = DockStyle.Fill;
            takvim.FirstDayOfWeek = DayOfWeek.Monday;
            takvim.Margin = new Padding(0, 0, 12, 0);
            takvim.Name = "takvim";
            takvim.SelectionMode = DevExpress.XtraEditors.Repository.CalendarSelectionMode.Multiple;
            takvim.TabIndex = 0;
            //
            // Takvim renklerinin açıklaması
            //
            lblRenkler.Name = "lblRenkler";
            lblRenkler.AllowHtmlString = true;
            lblRenkler.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblRenkler.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            lblRenkler.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblRenkler.Dock = DockStyle.Fill;
            lblRenkler.Margin = new Padding(0, 0, 12, 0);
            lblRenkler.Text = "Görev renkleri yükleniyor…";
            //
            // Seçilen günün görevleri
            //
            lblSecilenTarih.Appearance.FontStyleDelta = FontStyle.Bold;
            lblSecilenTarih.Appearance.Options.UseFont = true;
            lblSecilenTarih.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblSecilenTarih.Dock = DockStyle.Fill;
            lblSecilenTarih.Name = "lblSecilenTarih";
            lblSecilenTarih.Text = "Günün görevleri";
            btnYenile.Dock = DockStyle.Fill;
            btnYenile.Margin = new Padding(4, 2, 0, 6);
            btnYenile.Name = "btnYenile";
            btnYenile.TabIndex = 1;
            btnYenile.Text = "Yenile";
            lstSecilenGunGorevleri.AccessibleName = "Seçilen günün görevleri";
            lstSecilenGunGorevleri.Dock = DockStyle.Fill;
            lstSecilenGunGorevleri.HorizontalScrollbar = true;
            lstSecilenGunGorevleri.Margin = new Padding(0);
            lstSecilenGunGorevleri.Name = "lstSecilenGunGorevleri";
            lstSecilenGunGorevleri.TabIndex = 2;
            lblGorevDurumu.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblGorevDurumu.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblGorevDurumu.Dock = DockStyle.Fill;
            lblGorevDurumu.Name = "lblGorevDurumu";
            lblGorevDurumu.Text = "Görevler yükleniyor…";
            //
            // Seçili görev için işlemler
            //
            pnlGorevIslemleri.Dock = DockStyle.Fill;
            pnlGorevIslemleri.FlowDirection = FlowDirection.RightToLeft;
            pnlGorevIslemleri.WrapContents = false;
            pnlGorevIslemleri.Margin = new Padding(0);
            pnlGorevIslemleri.Name = "pnlGorevIslemleri";
            pnlGorevIslemleri.TabIndex = 3;
            btnGorevDurumu.Enabled = false;
            btnGorevDurumu.Margin = new Padding(8, 4, 0, 4);
            btnGorevDurumu.Name = "btnGorevDurumu";
            btnGorevDurumu.Size = new Size(96, 28);
            btnGorevDurumu.TabIndex = 0;
            btnGorevDurumu.Text = "Tamamla";
            btnDuzenle.Enabled = false;
            btnDuzenle.Margin = new Padding(8, 4, 0, 4);
            btnDuzenle.Name = "btnDuzenle";
            btnDuzenle.Size = new Size(96, 28);
            btnDuzenle.TabIndex = 1;
            btnDuzenle.Text = "Düzenle";
            btnSil.Appearance.ForeColor = Color.Firebrick;
            btnSil.Appearance.Options.UseForeColor = true;
            btnSil.Enabled = false;
            btnSil.Margin = new Padding(8, 4, 0, 4);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(72, 28);
            btnSil.TabIndex = 2;
            btnSil.Text = "Sil";
            pnlGorevIslemleri.Controls.Add(btnSil);
            pnlGorevIslemleri.Controls.Add(btnDuzenle);
            pnlGorevIslemleri.Controls.Add(btnGorevDurumu);
            //
            // lblSecimBilgisi
            //
            lblSecimBilgisi.Dock = DockStyle.Fill;
            lblSecimBilgisi.Margin = new Padding(0, 0, 12, 0);
            lblSecimBilgisi.Name = "lblSecimBilgisi";
            lblSecimBilgisi.Text = "Ayrı günleri birlikte seçmek için Ctrl tuşuyla tıkla.";
            lblSecimBilgisi.TextAlign = ContentAlignment.MiddleLeft;
            //
            // FrmTakvim
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(820, 500);
            Controls.Add(pnlTakvim);
            Controls.Add(pnlGorev);
            MinimumSize = new Size(680, 400);
            Name = "FrmTakvim";
            Padding = new Padding(12);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Görev Takvimi";
            ((System.ComponentModel.ISupportInitialize)txtGorevBasligi.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbDers.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lstSecilenGunGorevleri).EndInit();
            pnlGorevIslemleri.ResumeLayout(false);
            pnlTakvim.ResumeLayout(false);
            pnlGorev.ResumeLayout(false);
            pnlGorev.PerformLayout();
            ResumeLayout(false);
        }
    }
}
