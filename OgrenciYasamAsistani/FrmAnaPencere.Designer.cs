namespace OgrenciYasamAsistani
{
    partial class FrmAnaPencere
    {
        private DevExpress.XtraEditors.PanelControl pnlMenu;
        private DevExpress.XtraEditors.PanelControl pnlIcerik;
        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.SimpleButton btnAnaSayfa;
        private DevExpress.XtraEditors.SimpleButton btnDersler;
        private DevExpress.XtraEditors.SimpleButton btnTakvim;
        private DevExpress.XtraEditors.SimpleButton btnHaftalikPlan;
        private DevExpress.XtraEditors.SimpleButton btnGorevlerim;

        private void InitializeComponent()
        {
            pnlMenu = new DevExpress.XtraEditors.PanelControl();
            pnlIcerik = new DevExpress.XtraEditors.PanelControl();
            lblBaslik = new DevExpress.XtraEditors.LabelControl();
            btnAnaSayfa = new DevExpress.XtraEditors.SimpleButton();
            btnDersler = new DevExpress.XtraEditors.SimpleButton();
            btnTakvim = new DevExpress.XtraEditors.SimpleButton();
            btnHaftalikPlan = new DevExpress.XtraEditors.SimpleButton();
            btnGorevlerim = new DevExpress.XtraEditors.SimpleButton();
            pnlMenu.SuspendLayout();
            SuspendLayout();
            // Sol menü her sayfada görünür kalır.
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(180, 640);
            pnlMenu.TabIndex = 0;
            btnAnaSayfa.Location = new Point(12, 20);
            btnAnaSayfa.Name = "btnAnaSayfa";
            btnAnaSayfa.Size = new Size(156, 38);
            btnAnaSayfa.Text = "Ana Sayfa";
            btnAnaSayfa.TabIndex = 0;
            btnDersler.Location = new Point(12, 68);
            btnDersler.Name = "btnDersler";
            btnDersler.Size = new Size(156, 38);
            btnDersler.Text = "Dersler";
            btnDersler.TabIndex = 1;
            btnTakvim.Location = new Point(12, 116);
            btnTakvim.Name = "btnTakvim";
            btnTakvim.Size = new Size(156, 38);
            btnTakvim.Text = "Takvim";
            btnTakvim.TabIndex = 2;
            btnHaftalikPlan.Location = new Point(12, 164);
            btnHaftalikPlan.Name = "btnHaftalikPlan";
            btnHaftalikPlan.Size = new Size(156, 38);
            btnHaftalikPlan.Text = "Haftalık Plan";
            btnHaftalikPlan.TabIndex = 3;
            btnGorevlerim.Location = new Point(12, 212);
            btnGorevlerim.Name = "btnGorevlerim";
            btnGorevlerim.Size = new Size(156, 38);
            btnGorevlerim.Text = "Görevlerim";
            btnGorevlerim.TabIndex = 4;
            pnlMenu.Controls.Add(btnAnaSayfa);
            pnlMenu.Controls.Add(btnDersler);
            pnlMenu.Controls.Add(btnTakvim);
            pnlMenu.Controls.Add(btnHaftalikPlan);
            pnlMenu.Controls.Add(btnGorevlerim);
            // Başlık ve içerik, menünün sağında kalan alanı kullanır.
            lblBaslik.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblBaslik.Dock = DockStyle.Top;
            lblBaslik.Padding = new Padding(16, 0, 0, 0);
            lblBaslik.Size = new Size(920, 52);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Text = "Ana Sayfa";
            pnlIcerik.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlIcerik.Dock = DockStyle.Fill;
            pnlIcerik.Name = "pnlIcerik";
            pnlIcerik.TabIndex = 1;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 640);
            Controls.Add(pnlIcerik);
            Controls.Add(lblBaslik);
            Controls.Add(pnlMenu);
            MinimumSize = new Size(900, 550);
            Name = "FrmAnaPencere";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Öğrenci Yaşam Asistanı";
            pnlMenu.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
