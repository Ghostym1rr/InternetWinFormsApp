using InternetWinFormsApp.data;

namespace InternetWinFormsApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            CustomerCrud();
            EmployeeCrud();
            OrderCrud();
            ProductCrud();
            OrderitemCrud();

            using var context = new InternetContext();
            var customers = context.customers.ToList();
            customerBindingSource1.DataSource = customers;
            using var context1 = new InternetContext();
            var employee = context.employees.ToList();
            employeeBindingSource.DataSource = employee;

        }

        public void CustomerCrud()
        {

        }
        public void EmployeeCrud()
        {

        }
        public void OrderCrud()
        {

        }
        public void ProductCrud()
        {

        }
        public void OrderitemCrud()
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void файлToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void выйтиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new FormAbout();
            form.Show();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void buttonadd_Click(object sender, EventArgs e)
        {
            var form = new FormCustomerAdd();
            form.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void дляАдминистрацииToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
