using InternetWinFormsApp.data;
using Microsoft.EntityFrameworkCore;
using SkiaSharp;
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
            LoadProduct();


            var employee = _context.employees.ToList();
            employeeBindingSource.DataSource = employee;

        }
        private void LoadCustomer()
        {
            var customers = _context.customers.ToList();
            customerBindingSource1.DataSource = customers;
        }
        private void LoadProduct()
        {
            var products = _context.products.ToList();
            productBindingSource.DataSource = products;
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
            var row = e.RowIndex;
            var column = e.ColumnIndex;

            var columnid = dataGridViewCustomer.Columns["idDataGridViewTextBoxColumn"]?.Index ?? 0;
            var columnDelete = dataGridViewCustomer.Columns["Удалить"]?.Index;
            var columnEdit = dataGridViewCustomer.Columns["Редактировать"]?.Index;
            var Customerid = (int)dataGridViewCustomer.Rows[row].Cells[columnid].Value;
            if (column == columnDelete)
            {


                var customer = _context.customers
                    .Where(x => x.id == Customerid)
                    .ExecuteDelete();
            }
            LoadCustomer();
            if (column == columnEdit)
            {
                var form = new FormCustomerEdit(_context, Customerid);
                form.ShowDialog();

                LoadCustomer();
            }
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
                query = query.Where(x => x.last_name == textBoxLastname.Text);
            }
            if (!string.IsNullOrWhiteSpace(textBoxFirstname.Text))
            {
                query = query.Where(x => x.first_name == textBoxFirstname.Text);
            }
            var customers = query.ToList();
            customerBindingSource1.DataSource = customers;
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            _context.SaveChanges();
        }

        private void графикиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new FormChart();
            form.Show();
        }

        private void отчётПоПокупателямToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridViewCustomer.CurrentRow == null)
            {
                MessageBox.Show("Выберите товар в таблице");
                return;
            }

            var customerId = Convert.ToInt32(
                dataGridViewCustomer.CurrentRow.Cells["idDataGridViewTextBoxColumn"].Value);

            var form = new FormReport();
            form.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            var form = new FormProductadd();
            form.ShowDialog();

            LoadProduct();
        }
    }
}
