using DevExpress.XtraEditors;

namespace OgrenciYasamAsistani;

partial class FrmDersler
{
    private LabelControl lblDersAdi;
    private TextEdit txtDersAdi;
    private LabelControl lblDonem;
    private LookUpEdit cmbDonem;
    private LabelControl lblLimit;
    private TextEdit txtLimit;
    private SimpleButton btnDersEkle;
    private SimpleButton btnVazgec;
    private LabelControl lblFiltre;
    private LookUpEdit cmbFiltre;
    private SimpleButton btnYenile;
    private ListBoxControl lstDersler;
    private Label lblDurum;
    private SimpleButton btnDuzenle;
    private SimpleButton btnSil;

    private void InitializeComponent()
    {
        lblDersAdi = new LabelControl();
        txtDersAdi = new TextEdit();
        lblDonem = new LabelControl();
        cmbDonem = new LookUpEdit();
        lblLimit = new LabelControl();
        txtLimit = new TextEdit();
        btnDersEkle = new SimpleButton();
        btnVazgec = new SimpleButton();
        lblFiltre = new LabelControl();
        cmbFiltre = new LookUpEdit();
        btnYenile = new SimpleButton();
        lstDersler = new ListBoxControl();
        lblDurum = new Label();
        btnDuzenle = new SimpleButton();
        btnSil = new SimpleButton();
        ((System.ComponentModel.ISupportInitialize)txtDersAdi.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)cmbDonem.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtLimit.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)cmbFiltre.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lstDersler).BeginInit();
        SuspendLayout();
        // 
        // lblDersAdi
        // 
        lblDersAdi.Location = new Point(16, 12);
        lblDersAdi.Name = "lblDersAdi";
        lblDersAdi.Size = new Size(39, 13);
        lblDersAdi.TabIndex = 0;
        lblDersAdi.Text = "Ders adı";
        // 
        // txtDersAdi
        // 
        txtDersAdi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtDersAdi.Location = new Point(16, 34);
        txtDersAdi.Name = "txtDersAdi";
        txtDersAdi.Properties.AccessibleName = "Ders adı";
        txtDersAdi.Properties.MaxLength = 100;
        txtDersAdi.Size = new Size(266, 20);
        txtDersAdi.TabIndex = 1;
        // 
        // lblDonem
        // 
        lblDonem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblDonem.Location = new Point(298, 12);
        lblDonem.Name = "lblDonem";
        lblDonem.Size = new Size(33, 13);
        lblDonem.TabIndex = 2;
        lblDonem.Text = "Dönem";
        // 
        // cmbDonem
        // 
        cmbDonem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        cmbDonem.Location = new Point(298, 34);
        cmbDonem.Name = "cmbDonem";
        cmbDonem.Properties.AccessibleName = "Dersin dönemi";
        cmbDonem.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("DonemAdi", "Dönem") });
        cmbDonem.Properties.DisplayMember = "DonemAdi";
        cmbDonem.Properties.NullText = "";
        cmbDonem.Properties.ShowFooter = false;
        cmbDonem.Properties.ShowHeader = false;
        cmbDonem.Properties.ValueMember = "DonemId";
        cmbDonem.Size = new Size(158, 20);
        cmbDonem.TabIndex = 3;
        // 
        // lblLimit
        // 
        lblLimit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblLimit.Location = new Point(472, 12);
        lblLimit.Name = "lblLimit";
        lblLimit.Size = new Size(112, 13);
        lblLimit.TabIndex = 4;
        lblLimit.Text = "Devamsızlık Limiti (saat)";
        // 
        // txtLimit
        // 
        txtLimit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        txtLimit.Location = new Point(472, 34);
        txtLimit.Name = "txtLimit";
        txtLimit.Properties.AccessibleName = "Devamsızlık Limiti (saat)";
        txtLimit.Properties.MaxLength = 10;
        txtLimit.Size = new Size(160, 20);
        txtLimit.TabIndex = 5;
        // 
        // btnDersEkle
        // 
        btnDersEkle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnDersEkle.Location = new Point(648, 28);
        btnDersEkle.Name = "btnDersEkle";
        btnDersEkle.Size = new Size(136, 30);
        btnDersEkle.TabIndex = 6;
        btnDersEkle.Text = "Ders Ekle";
        // 
        // btnVazgec
        // 
        btnVazgec.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnVazgec.Location = new Point(648, 66);
        btnVazgec.Name = "btnVazgec";
        btnVazgec.Size = new Size(136, 28);
        btnVazgec.TabIndex = 7;
        btnVazgec.Text = "Vazgeç";
        btnVazgec.Visible = false;
        // 
        // lblFiltre
        // 
        lblFiltre.Location = new Point(16, 80);
        lblFiltre.Name = "lblFiltre";
        lblFiltre.Size = new Size(94, 13);
        lblFiltre.TabIndex = 8;
        lblFiltre.Text = "Döneme göre listele";
        // 
        // cmbFiltre
        // 
        cmbFiltre.Location = new Point(16, 102);
        cmbFiltre.Name = "cmbFiltre";
        cmbFiltre.Properties.AccessibleName = "Dönem filtresi";
        cmbFiltre.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("DonemAdi", "Dönem") });
        cmbFiltre.Properties.DisplayMember = "DonemAdi";
        cmbFiltre.Properties.NullText = "";
        cmbFiltre.Properties.ShowFooter = false;
        cmbFiltre.Properties.ShowHeader = false;
        cmbFiltre.Properties.ValueMember = "DonemId";
        cmbFiltre.Size = new Size(210, 20);
        cmbFiltre.TabIndex = 9;
        // 
        // btnYenile
        // 
        btnYenile.Location = new Point(240, 98);
        btnYenile.Name = "btnYenile";
        btnYenile.Size = new Size(92, 28);
        btnYenile.TabIndex = 10;
        btnYenile.Text = "Yenile";
        // 
        // lstDersler
        // 
        lstDersler.AccessibleName = "Ders listesi";
        lstDersler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lstDersler.HorizontalScrollbar = true;
        lstDersler.ItemHeight = 30;
        lstDersler.Location = new Point(16, 140);
        lstDersler.Name = "lstDersler";
        lstDersler.Size = new Size(768, 302);
        lstDersler.TabIndex = 11;
        // 
        // lblDurum
        // 
        lblDurum.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblDurum.Location = new Point(16, 448);
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(548, 44);
        lblDurum.TabIndex = 12;
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // btnDuzenle
        // 
        btnDuzenle.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnDuzenle.Enabled = false;
        btnDuzenle.Location = new Point(576, 454);
        btnDuzenle.Name = "btnDuzenle";
        btnDuzenle.Size = new Size(112, 30);
        btnDuzenle.TabIndex = 13;
        btnDuzenle.Text = "Düzenle";
        // 
        // btnSil
        // 
        btnSil.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnSil.Appearance.ForeColor = Color.Firebrick;
        btnSil.Appearance.Options.UseForeColor = true;
        btnSil.Enabled = false;
        btnSil.Location = new Point(696, 454);
        btnSil.Name = "btnSil";
        btnSil.Size = new Size(88, 30);
        btnSil.TabIndex = 14;
        btnSil.Text = "Sil";
        // 
        // FrmDersler
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 500);
        Controls.Add(lblDersAdi);
        Controls.Add(txtDersAdi);
        Controls.Add(lblDonem);
        Controls.Add(cmbDonem);
        Controls.Add(lblLimit);
        Controls.Add(txtLimit);
        Controls.Add(btnDersEkle);
        Controls.Add(btnVazgec);
        Controls.Add(lblFiltre);
        Controls.Add(cmbFiltre);
        Controls.Add(btnYenile);
        Controls.Add(lstDersler);
        Controls.Add(lblDurum);
        Controls.Add(btnDuzenle);
        Controls.Add(btnSil);
        Name = "FrmDersler";
        Text = "Dersler";
        ((System.ComponentModel.ISupportInitialize)txtDersAdi.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)cmbDonem.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtLimit.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)cmbFiltre.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)lstDersler).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
