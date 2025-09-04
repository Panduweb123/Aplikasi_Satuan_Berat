namespace Ulangan_Harian
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            cmbDari.Items.AddRange(new string[] { "mg", "g", "kg", "ton", "ons", "kwintal" });
            cmbKe.Items.AddRange(new string[] { "mg", "g", "kg", "ton", "ons", "kwintal" });

            
            cmbDari.SelectedIndex = 1; 
            cmbKe.SelectedIndex = 2;   
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnKonversi_Click(object sender, EventArgs e)
        {
            try
            {
                // Validasi input
                if (string.IsNullOrWhiteSpace(txtNilai.Text))
                {
                    MessageBox.Show("Masukkan angka terlebih dahulu!");
                    return;
                }

                double nilai = double.Parse(txtNilai.Text);
                string dari = cmbDari.SelectedItem.ToString();
                string ke = cmbKe.SelectedItem.ToString();

                
                double nilaiGram = ToGram(nilai, dari);
                double hasil = FromGram(nilaiGram, ke);
                txtHasil.Text = $"{hasil} {ke}";
            }
            catch {
                MessageBox.Show("Input tidak valid!", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private double ToGram(double nilai, string satuan)
        {
            switch (satuan)
            {
                case "mg": return nilai / 1000;
                case "g": return nilai;
                case "kg": return nilai * 1000;
                case "ton": return nilai * 1000000;
                case "ons": return nilai * 100;
                case "kwintal": return nilai * 100000;
                default: return nilai;
            }
        }

        private double FromGram(double nilai, string satuan)
        {
            switch (satuan)
            {
                case "mg": return nilai / 1000;
                case "g": return nilai;
                case "kg": return nilai / 1000;
                case "ton": return nilai / 1000000;
                case "ons": return nilai / 100;
                case "kwintal": return nilai / 100000;
                default: return nilai;
            }
        }
    }
}
