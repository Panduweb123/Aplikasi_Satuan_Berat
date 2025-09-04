namespace Ulangan_Harian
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
            lbNilai = new Label();
            lbDari = new Label();
            lbKe = new Label();
            txtNilai = new TextBox();
            cmbDari = new ComboBox();
            cmbKe = new ComboBox();
            btnKonversi = new Button();
            txtHasil = new TextBox();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // lbNilai
            // 
            lbNilai.AutoSize = true;
            lbNilai.Font = new Font("Swis721 BlkCn BT", 9F);
            lbNilai.Location = new Point(40, 142);
            lbNilai.Name = "lbNilai";
            lbNilai.Size = new Size(107, 18);
            lbNilai.TabIndex = 0;
            lbNilai.Text = "Masukan Nilai :";
            // 
            // lbDari
            // 
            lbDari.AutoSize = true;
            lbDari.Font = new Font("Swis721 BlkCn BT", 9F);
            lbDari.Location = new Point(105, 193);
            lbDari.Name = "lbDari";
            lbDari.Size = new Size(42, 18);
            lbDari.TabIndex = 1;
            lbDari.Text = "Dari :";
            // 
            // lbKe
            // 
            lbKe.AutoSize = true;
            lbKe.Font = new Font("Swis721 BlkCn BT", 9F);
            lbKe.Location = new Point(115, 244);
            lbKe.Name = "lbKe";
            lbKe.Size = new Size(31, 18);
            lbKe.TabIndex = 2;
            lbKe.Text = "Ke :";
            // 
            // txtNilai
            // 
            txtNilai.Font = new Font("Swis721 BlkCn BT", 9F);
            txtNilai.Location = new Point(173, 135);
            txtNilai.Multiline = true;
            txtNilai.Name = "txtNilai";
            txtNilai.Size = new Size(281, 34);
            txtNilai.TabIndex = 3;
            // 
            // cmbDari
            // 
            cmbDari.Font = new Font("Swis721 BlkCn BT", 9F);
            cmbDari.FormattingEnabled = true;
            cmbDari.Location = new Point(173, 190);
            cmbDari.Name = "cmbDari";
            cmbDari.Size = new Size(151, 26);
            cmbDari.TabIndex = 4;
            // 
            // cmbKe
            // 
            cmbKe.Font = new Font("Swis721 BlkCn BT", 9F);
            cmbKe.FormattingEnabled = true;
            cmbKe.Location = new Point(173, 240);
            cmbKe.Name = "cmbKe";
            cmbKe.Size = new Size(151, 26);
            cmbKe.TabIndex = 5;
            // 
            // btnKonversi
            // 
            btnKonversi.Font = new Font("Swis721 BlkCn BT", 9F);
            btnKonversi.Location = new Point(360, 372);
            btnKonversi.Name = "btnKonversi";
            btnKonversi.Size = new Size(94, 29);
            btnKonversi.TabIndex = 6;
            btnKonversi.Text = "Konversi";
            btnKonversi.UseVisualStyleBackColor = true;
            btnKonversi.Click += btnKonversi_Click;
            // 
            // txtHasil
            // 
            txtHasil.Font = new Font("Swis721 BlkCn BT", 9F);
            txtHasil.Location = new Point(173, 297);
            txtHasil.Multiline = true;
            txtHasil.Name = "txtHasil";
            txtHasil.ReadOnly = true;
            txtHasil.Size = new Size(269, 34);
            txtHasil.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Swis721 BlkCn BT", 9F);
            label1.Location = new Point(100, 300);
            label1.Name = "label1";
            label1.Size = new Size(48, 18);
            label1.TabIndex = 8;
            label1.Text = "Hasil :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Swis721 Blk BT", 13.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(207, 36);
            label2.Name = "label2";
            label2.Size = new Size(407, 27);
            label2.TabIndex = 9;
            label2.Text = "Aplikasi Konversi Satuan Berat";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtHasil);
            Controls.Add(btnKonversi);
            Controls.Add(cmbKe);
            Controls.Add(cmbDari);
            Controls.Add(txtNilai);
            Controls.Add(lbKe);
            Controls.Add(lbDari);
            Controls.Add(lbNilai);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbNilai;
        private Label lbDari;
        private Label lbKe;
        private TextBox txtNilai;
        private ComboBox cmbDari;
        private ComboBox cmbKe;
        private Button btnKonversi;
        private TextBox txtHasil;
        private Label label1;
        private Label label2;
    }
}
