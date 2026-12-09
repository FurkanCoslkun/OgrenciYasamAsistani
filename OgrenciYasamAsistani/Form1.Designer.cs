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
            lstDersler = new DevExpress.XtraEditors.ListBoxControl();
            ((System.ComponentModel.ISupportInitialize)lstDersler).BeginInit();
            SuspendLayout();
            // 
            // lstDersler
            // 
            lstDersler.Location = new Point(12, 12);
            lstDersler.Name = "lstDersler";
            lstDersler.Size = new Size(120, 95);
            lstDersler.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(829, 450);
            Controls.Add(lstDersler);
            Name = "Form1";
            Text = "Öğrenci Yaşam Asistanı";
            ((System.ComponentModel.ISupportInitialize)lstDersler).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.ListBoxControl lstDersler;
    }
}
