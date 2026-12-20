using InternetWinFormsApp.data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InternetWinFormsApp
{
    public partial class FormCustomerEdit : Form
    {
        private InternetContext _context;
        private Customer _customer;
        public FormCustomerEdit(InternetContext context, int customerId)
        {
            InitializeComponent();
            _context = context;

            _customer = _context.customers.FirstOrDefault(x => x.id == customerId);

            if (_customer == null)
            {
                MessageBox.Show("Покупатель не найден");
            }
            textBoxlastname.Text = _customer.last_name;
            textBoxfirstname.Text = _customer.first_name;
            textBoxmiddlename.Text = _customer.middle_name;
            textBoxbirthdate.Text = _customer.birthdate.ToString("yyyy-MM-dd");
            textboxaddress.Text = _customer.address;
            textBoxemail.Text = _customer.email;
            textBoxlogin.Text = _customer.login;
            textBoxpasswordhash.Text = _customer.password_hash;

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void FormCustomerAdd_Load(object sender, EventArgs e)
        {

        }

        private void buttonSave_Click(object sender, EventArgs e)
        {

        }

        ~FormCustomerEdit()
        {
            _context.Dispose();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void textBoxbirthdate_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxpasswordhash_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxlastname_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBoxbirthdate_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void buttonSave_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxlastname.Text))
            {
                MessageBox.Show("Введите фамилию");
                return;
            }
            _customer.last_name = textBoxlastname.Text;
            _customer.first_name = textBoxfirstname.Text;
            _customer.middle_name = textBoxmiddlename.Text;
            _customer.birthdate = DateTime.Parse(textBoxbirthdate.Text);
            _customer.address = textboxaddress.Text;
            _customer.email = textBoxemail.Text;
            _customer.login = textBoxlogin.Text;
            _customer.password_hash = textBoxpasswordhash.Text;

            _context.customers.Update(_customer);
            _context.SaveChanges();

            Close();
        }

        private void textBoxbirthdate_TextChanged_2(object sender, EventArgs e)
        {

        }

        private void FormCustomerEdit_Load(object sender, EventArgs e)
        {

        }
    }
}

