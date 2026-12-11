namespace OgrenciYasamAsistani
{
    partial class FrmAnaSayfa
    {
        private DevExpress.XtraEditors.LabelControl lblTarih;
        private DevExpress.XtraEditors.LabelControl lblHosGeldin;
        private Label lblOzet;

        private void InitializeComponent()
        {
            lblTarih = new DevExpress.XtraEditors.LabelControl();
            lblHosGeldin = new DevExpress.XtraEditors.LabelControl();
            lblOzet = new Label();
            SuspendLayout();
            lblHosGeldin.Location = new Point(20, 20);
            lblHosGeldin.Name = "lblHosGeldin";
            lblHosGeldin.Text = "Hoş geldin! Gününe buradan göz atabilirsin.";
            lblTarih.Location = new Point(20, 52);
            lblTarih.Name = "lblTarih";
            lblTarih.Text = "Bugün";
            lblOzet.Location = new Point(20, 96);
            lblOzet.Size = new Size(720, 240);
            lblOzet.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblOzet.Name = "lblOzet";
            lblOzet.Text = "Bugünkü görevler\nGörev özeti bir sonraki adımda burada gösterilecek.\n\nDers programı, çalışma süresi ve bütçe özetleri\nBu özellikleri geliştirdikçe günlük özetlerini buraya ekleyeceğiz.\n\nSoldaki menüden Dersler, Takvim ve Haftalık Plan ekranlarına geçebilirsin.";
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 500);
            Controls.Add(lblHosGeldin);
            Controls.Add(lblTarih);
            Controls.Add(lblOzet);
            Name = "FrmAnaSayfa";
            Text = "Ana Sayfa";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
