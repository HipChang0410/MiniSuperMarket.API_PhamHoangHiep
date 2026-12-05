namespace MiniSupermarket.WinForms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnOpenCategory_Click(object sender, EventArgs e)
        {
            new FormCategoryManagement().ShowDialog();
        }

        private void btnOpenCustomer_Click(object sender, EventArgs e)
        {
            new FormCustomerManagement().ShowDialog();
        }
    }
}
