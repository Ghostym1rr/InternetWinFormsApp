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

            var customers = new List<Customer>()
            {
                new Customer
                {
                    id = 1,
                    last_name = "Иванов",
                    first_name = "Иван",
                    middle_name = "Иванович",
                    birthdate = new DateTime(1990,5,12),
                    address = "г. Москва, ул. Ленина, 1",
                    email = "ivanov@mail.ru",
                    login = "ivanov",
                    password_hash = "hash1"
                },
                new Customer
                {
                    id = 2,
                    last_name = "Петрова",
                    first_name = "Анна",
                    middle_name = "Сергеевна",
                    birthdate = new DateTime(1995,11,3),
                    address = "г. СПб, Невский пр., 10",
                    email = "petrova@mail.ru",
                    login = "petrova",
                    password_hash = "hash2"
                }
            };
            dataGridViewCustomer.DataSource = customers;

        }

        public void CustomerCrud()
        {
            using (var context = new InternetContext())
            {
                var customer = new Customer
                {
                    last_name = "Петров",
                    first_name = "Андрей",
                    middle_name = "Владимирович",
                    birthdate = new DateTime(1992, 8, 15),
                    address = "г. Москва, ул. Пушкина, д. 15",
                    email = "petrov@mail.ru",
                    login = "petrov_a",
                    password_hash = "hash123"

                };
                context.customers.Add(customer);
                context.SaveChanges();
            }
            using (var context = new InternetContext())
            {
                var customer = context.customers.FirstOrDefault();
                if (customer != null)
                {
                    customer.login = "petrov_aga";
                    context.SaveChanges();
                }
            }
            using (var context = new InternetContext())
            {
                var customer = context.customers.FirstOrDefault();
                if (customer != null)
                {
                    context.customers.Remove(customer);
                    context.SaveChanges();
                }
            }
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
