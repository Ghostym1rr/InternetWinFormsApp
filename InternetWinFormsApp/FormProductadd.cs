using InternetWinFormsApp.data;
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
    public partial class FormProductadd : Form
    {
        private InternetContext _context;

        public FormProductadd()
        {
            InitializeComponent();
            _context = new InternetContext();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            // Проверка обязательного поля — название
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("Введите название товара");
                return;
            }

            // Проверка цены: пустое поле или нечисловое значение
            if (!decimal.TryParse(textBoxprice.Text.Replace(',', '.'),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out decimal price))
            {
                MessageBox.Show("Введите корректную цену (например, 79990.00)");
                return;
            }

            var product = new Product
            {
                name = textBoxName.Text,
                category = textBoxcategory.Text,
                manufacturer = textBoxmanufacturer.Text,
                specs = textBoxspecs.Text,
                price = price
            };

            _context.products.Add(product);
            _context.SaveChanges();

            Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        ~FormProductadd()
        {
            _context.Dispose();
        }
    }
}
