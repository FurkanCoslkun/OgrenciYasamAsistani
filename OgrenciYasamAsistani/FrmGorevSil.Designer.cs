namespace OgrenciYasamAsistani
{
    partial class FrmGorevSil
    {
        private Label lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblTarih;
        private DevExpress.XtraEditors.LabelControl lblSoru;
        private DevExpress.XtraEditors.SimpleButton btnTekGun;
        private DevExpress.XtraEditors.SimpleButton btnTumGunler;
        private DevExpress.XtraEditors.SimpleButton btnIptal;

        private void InitializeComponent()
        {
            lblBaslik = new Label();
            lblTarih = new DevExpress.XtraEditors.LabelControl();
            lblSoru = new DevExpress.XtraEditors.LabelControl();
            btnTekGun = new DevExpress.XtraEditors.SimpleButton();
            btnTumGunler = new DevExpress.XtraEditors.SimpleButton();
            btnIptal = new DevExpress.XtraEditors.SimpleButton();
            SuspendLayout();
            lblSoru.Appearance.FontStyleDelta = FontStyle.Bold;
            lblSoru.Appearance.Options.UseFont = true;
            lblSoru.Location = new Point(20, 18);
            lblSoru.Name = "lblSoru";
            lblSoru.Text = "Bu görevi hangi günlerden silmek istiyorsun?";
            lblBaslik.Location = new Point(17, 50);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(454, 66);
            lblBaslik.UseMnemonic = false;
            lblBaslik.AutoEllipsis = true;
            lblTarih.Location = new Point(20, 119);
            lblTarih.Name = "lblTarih";
            lblTarih.Text = "Seçilen tarih";
            btnTekGun.DialogResult = DialogResult.OK;
            btnTekGun.Location = new Point(20, 162);
            btnTekGun.Name = "btnTekGun";
            btnTekGun.Size = new Size(160, 34);
            btnTekGun.TabIndex = 1;
            btnTekGun.Text = "Sadece bu günü sil";
            btnTumGunler.Appearance.ForeColor = Color.Firebrick;
            btnTumGunler.Appearance.Options.UseForeColor = true;
            btnTumGunler.Location = new Point(190, 162);
            btnTumGunler.Name = "btnTumGunler";
            btnTumGunler.Size = new Size(170, 34);
            btnTumGunler.TabIndex = 2;
            btnTumGunler.Text = "Tüm günlerden sil";
            btnIptal.DialogResult = DialogResult.Cancel;
            btnIptal.Location = new Point(370, 162);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(98, 34);
            btnIptal.TabIndex = 0;
            btnIptal.Text = "İptal";
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnIptal;
            ClientSize = new Size(488, 216);
            Controls.Add(lblSoru);
            Controls.Add(lblBaslik);
            Controls.Add(lblTarih);
            Controls.Add(btnTekGun);
            Controls.Add(btnTumGunler);
            Controls.Add(btnIptal);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmGorevSil";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Görevi Sil";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
