namespace MVP
{
    public partial class Form1 : Form, IProductCostView
    {
        private ProductCostPresenter presenter;

        public Form1()
        {
            InitializeComponent();
            presenter = new(this, new ProductCostModel());
        }

        public void SetTotalCost(double totalCost)
        {
            label5.Text = totalCost.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                presenter.LoadProductCost(
                    double.Parse(textBox1.Text),
                    double.Parse(textBox2.Text),
                    double.Parse(textBox3.Text)
                );
            } 
            catch
            {
                MessageBox.Show("Помилка при введені.");
            }

        }
    }
}
