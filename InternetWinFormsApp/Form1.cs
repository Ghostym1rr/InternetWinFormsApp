using InternetWinFormsApp.data;
using Microsoft.EntityFrameworkCore;
using SQLitePCL;

namespace InternetWinFormsApp
{
    public partial class Form1 : Form
    {
        private InternetContext _context;
        
        public Form1()
        {
            InitializeComponent();
            _context = new InternetContext();
            CustomerCrud();
            EmployeeCrud();
            OrderCrud();
            ProductCrud();
            OrderitemCrud();
            LoadCustomer();
            

            var employee = _context.employees.ToList();
            employeeBindingSource.DataSource = employee;

        }
        private void LoadCustomer()
        {
            var customers = _context.customers.ToList();
            customerBindingSource1.DataSource = customers;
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
            form.ShowDialog();

            LoadCustomer();

        }
        ~Form1()
        {
            _context.Dispose();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {

            var query = _context.customers.AsQueryable();
            if (!string.IsNullOrWhiteSpace(textBoxLastname.Text))
            {
                query = query.Where(x => x.last_name ==  textBoxLastname.Text);
            }
            if (!string.IsNullOrWhiteSpace(textBoxFirstname.Text))
            {
                query = query.Where(x => x.first_name == textBoxFirstname.Text);
            }
            var customers = query.ToList();
            customerBindingSource1.DataSource = customers;
        }
    }
}
