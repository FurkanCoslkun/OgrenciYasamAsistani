namespace OgrenciYasamAsistani
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblDersAdi = new DevExpress.XtraEditors.LabelControl();
            txtDersAdi = new DevExpress.XtraEditors.TextEdit();
            btnDersEkle = new DevExpress.XtraEditors.SimpleButton();
            btnTakvim = new DevExpress.XtraEditors.SimpleButton();
            lstDersler = new DevExpress.XtraEditors.ListBoxControl();
            ((System.ComponentModel.ISupportInitialize)txtDersAdi.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lstDersler).BeginInit();
            SuspendLayout();
            //
            // lblDersAdi
            //
            lblDersAdi.Location = new Point(12, 12);
            lblDersAdi.Name = "lblDersAdi";
            lblDersAdi.Text = "Ders adı";
            //
            // txtDersAdi
            //
            txtDersAdi.AccessibleName = "Ders adı";
            txtDersAdi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDersAdi.Location = new Point(12, 34);
            txtDersAdi.Name = "txtDersAdi";
            txtDersAdi.Size = new Size(689, 20);
            txtDersAdi.TabIndex = 0;
            //
            // btnDersEkle
            //
            btnDersEkle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDersEkle.Location = new Point(709, 32);
            btnDersEkle.Name = "btnDersEkle";
            btnDersEkle.Size = new Size(108, 25);
            btnDersEkle.TabIndex = 1;
            btnDersEkle.Text = "Ders Ekle";
            //
            // btnTakvim
            //
            btnTakvim.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTakvim.Location = new Point(709, 4);
            btnTakvim.Name = "btnTakvim";
            btnTakvim.Size = new Size(108, 24);
            btnTakvim.TabIndex = 3;
            btnTakvim.Text = "Takvim";
            // 
            // lstDersler
            // 
            lstDersler.AccessibleName = "Ders listesi";
            lstDersler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstDersler.Location = new Point(12, 70);
            lstDersler.Name = "lstDersler";
            lstDersler.Size = new Size(805, 368);
            lstDersler.TabIndex = 2;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(829, 450);
            Controls.Add(lblDersAdi);
            Controls.Add(txtDersAdi);
            Controls.Add(btnDersEkle);
            Controls.Add(btnTakvim);
            Controls.Add(lstDersler);
            MinimumSize = new Size(340, 220);
            Name = "Form1";
            Text = "Öğrenci Yaşam Asistanı";
            ((System.ComponentModel.ISupportInitialize)txtDersAdi.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lstDersler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblDersAdi;
        private DevExpress.XtraEditors.TextEdit txtDersAdi;
        private DevExpress.XtraEditors.SimpleButton btnDersEkle;
        private DevExpress.XtraEditors.SimpleButton btnTakvim;
        private DevExpress.XtraEditors.ListBoxControl lstDersler;
    }
}
