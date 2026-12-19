using InternetWinFormsApp.data;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using SQLitePCL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InternetWinFormsApp
{
    public partial class FormCustomerAdd : Form
    {
        private InternetContext _context;
        
        public FormCustomerAdd()
        {
            InitializeComponent();
            _context = new InternetContext();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void FormCustomerAdd_Load(object sender, EventArgs e)
        {

        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxlastname.Text))
            {
                MessageBox.Show("Введите фамилию");
                return;
            }
            var customers = new Customer
            {
                last_name = textBoxlastname.Text,
                first_name = textBoxfirstname.Text,
                middle_name = textBoxmiddlename.Text,
                birthdate = string.IsNullOrWhiteSpace(textBoxbirthdate.Text)
    ? DateTime.MinValue
    : DateTime.Parse(textBoxbirthdate.Text),
                address = textboxaddress.Text,
                email = textBoxemail.Text,
                login = textBoxlogin.Text,
                password_hash = textBoxpasswordhash.Text
            };
            _context.customers.Add(customers);
            _context.SaveChanges();

            Close();
        }

        ~FormCustomerAdd()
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
    }
}
