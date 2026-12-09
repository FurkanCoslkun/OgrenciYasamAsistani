namespace OgrenciYasamAsistani
{
    partial class FrmTakvim
    {
        private DevExpress.XtraEditors.Controls.CalendarControl takvim;
        private Label lblSecimBilgisi;

        private void InitializeComponent()
        {
            takvim = new DevExpress.XtraEditors.Controls.CalendarControl();
            lblSecimBilgisi = new Label();
            SuspendLayout();
            //
            // takvim
            //
            takvim.AccessibleName = "Görev tarihleri";
            takvim.AutoSize = false;
            takvim.Dock = DockStyle.Fill;
            takvim.FirstDayOfWeek = DayOfWeek.Monday;
            takvim.Name = "takvim";
            takvim.SelectionMode = DevExpress.XtraEditors.Repository.CalendarSelectionMode.Multiple;
            takvim.TabIndex = 0;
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
            ClientSize = new Size(436, 342);
            Controls.Add(takvim);
            Controls.Add(lblSecimBilgisi);
            MinimumSize = new Size(370, 330);
            Name = "FrmTakvim";
            Padding = new Padding(12);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Görev Takvimi";
            ResumeLayout(false);
        }
    }
}
