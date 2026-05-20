using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Toko_Arrosda_Sipil
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double pembelian, diskon = 0, total;
            pembelian = Convert.ToDouble(TextBoxx.Text);
            if (pembelian >= 100000 && pembelian <= 250000)
            {
                diskon = (pembelian - 100000) * 15 / 100;
            }
            else if (pembelian >= 250000 && pembelian <= 500000)
            {
                diskon = (pembelian - 100000) * 12 / 100;
            }
            else if (pembelian > 500000)
            {
                diskon = (pembelian - 500000) * 10 / 100;
            }
            else
            {
                diskon = 0;
            }
            total = pembelian - diskon;

            TextBox.Text = "Rp" + diskon.ToString();
            TextBoxx.Text = "Rp" + total.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}