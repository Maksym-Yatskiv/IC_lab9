namespace MVC
{
    public partial class Form1 : Form
    {
        ProductCostModelController controller = new ProductCostModelController();
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                var a = Convert.ToDouble(textBox1.Text);
                var b = Convert.ToDouble(textBox2.Text);
                var c = Convert.ToDouble(textBox3.Text);

                label5.Text = controller.Calculate(a, b, c).ToString();
            }
            catch (FormatException)
            {
                MessageBox.Show("Помилка введення.");
            }
            

        }
    }
}
