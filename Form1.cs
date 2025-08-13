namespace BelajarCS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double num1 = double.Parse(textBox1.Text);
            double num2 = double.Parse(textBox2.Text);

            double result = num1 + num2;
            MessageBox.Show("hasilnya : " + result.ToString(), "Pertambahan", MessageBoxButtons.OK, MessageBoxIcon.Information);
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double num1 = double.Parse(textBox1.Text);
            double num2 = double.Parse(textBox2.Text);

            double result = num1 - num2;
            MessageBox.Show("hasilnya : " + result.ToString(), "Pengurangan", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            double num1 = double.Parse(textBox1.Text);
            double num2 = double.Parse(textBox2.Text);

            if (num2 == 0)
            {
                MessageBox.Show("Pembagian dengan nol tidak diperbolehkan.", "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                double result = num1 / num2;
                MessageBox.Show("hasilnya : " + result.ToString(), "Pembagian", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            double num1 = double.Parse(textBox1.Text);
            double num2 = double.Parse(textBox2.Text);

            double result = num1 * num2;
            MessageBox.Show("hasilnya : " + result.ToString(), "Perkalian", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
