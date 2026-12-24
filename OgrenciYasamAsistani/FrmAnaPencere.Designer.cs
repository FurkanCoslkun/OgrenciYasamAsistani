namespace OgrenciYasamAsistani
{
    partial class FrmAnaPencere
    {
        private DevExpress.XtraEditors.PanelControl pnlMenu;
        private DevExpress.XtraEditors.PanelControl pnlIcerik;
        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.SimpleButton btnAnaSayfa;
        private DevExpress.XtraEditors.SimpleButton btnDonemler;
        private DevExpress.XtraEditors.SimpleButton btnDevamsizlik;
        private DevExpress.XtraEditors.SimpleButton btnDersler;
        private DevExpress.XtraEditors.SimpleButton btnDersProgrami;
        private DevExpress.XtraEditors.SimpleButton btnKaynaklar;
        private DevExpress.XtraEditors.SimpleButton btnTakvim;
        private DevExpress.XtraEditors.SimpleButton btnHaftalikPlan;
        private DevExpress.XtraEditors.SimpleButton btnGorevlerim;

        private void InitializeComponent()
        {
            pnlMenu = new DevExpress.XtraEditors.PanelControl();
            pnlIcerik = new DevExpress.XtraEditors.PanelControl();
            lblBaslik = new DevExpress.XtraEditors.LabelControl();
            btnAnaSayfa = new DevExpress.XtraEditors.SimpleButton();
            btnDonemler = new DevExpress.XtraEditors.SimpleButton();
            btnDevamsizlik = new DevExpress.XtraEditors.SimpleButton();
            btnDersler = new DevExpress.XtraEditors.SimpleButton();
            btnDersProgrami = new DevExpress.XtraEditors.SimpleButton();
            btnKaynaklar = new DevExpress.XtraEditors.SimpleButton();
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
            btnDonemler.Location = new Point(12, 68);
            btnDonemler.Name = "btnDonemler";
            btnDonemler.Size = new Size(156, 38);
            btnDonemler.Text = "Dönemler";
            btnDonemler.TabIndex = 1;
            btnDersler.Location = new Point(12, 116);
            btnDersler.Name = "btnDersler";
            btnDersler.Size = new Size(156, 38);
            btnDersler.Text = "Dersler";
            btnDersler.TabIndex = 2;
            btnDersProgrami.Location = new Point(12, 164);
            btnDersProgrami.Name = "btnDersProgrami";
            btnDersProgrami.Size = new Size(156, 38);
            btnDersProgrami.Text = "Ders Programı";
            btnDersProgrami.TabIndex = 3;
            btnKaynaklar.Location = new Point(12, 212);
            btnKaynaklar.Name = "btnKaynaklar";
            btnKaynaklar.Size = new Size(156, 38);
            btnKaynaklar.Text = "Ders Kaynakları";
            btnKaynaklar.TabIndex = 4;
            btnDevamsizlik.Location = new Point(12, 260);
            btnDevamsizlik.Name = "btnDevamsizlik";
            btnDevamsizlik.Size = new Size(156, 38);
            btnDevamsizlik.Text = "Devamsızlık";
            btnDevamsizlik.TabIndex = 5;
            btnTakvim.Location = new Point(12, 308);
            btnTakvim.Name = "btnTakvim";
            btnTakvim.Size = new Size(156, 38);
            btnTakvim.Text = "Takvim";
            btnTakvim.TabIndex = 6;
            btnHaftalikPlan.Location = new Point(12, 356);
            btnHaftalikPlan.Name = "btnHaftalikPlan";
            btnHaftalikPlan.Size = new Size(156, 38);
            btnHaftalikPlan.Text = "Haftalık Plan";
            btnHaftalikPlan.TabIndex = 7;
            btnGorevlerim.Location = new Point(12, 404);
            btnGorevlerim.Name = "btnGorevlerim";
            btnGorevlerim.Size = new Size(156, 38);
            btnGorevlerim.Text = "Görevlerim";
            btnGorevlerim.TabIndex = 8;
            pnlMenu.AutoScroll = true;
            pnlMenu.Controls.Add(btnDersProgrami);
            pnlMenu.Controls.Add(btnKaynaklar);
            pnlMenu.Controls.Add(btnAnaSayfa);
            pnlMenu.Controls.Add(btnDonemler);
            pnlMenu.Controls.Add(btnDersler);
            pnlMenu.Controls.Add(btnDevamsizlik);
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
