using FastReport;
using FastReport.Export.PdfSimple;
using InternetWinFormsApp.data;
using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace InternetWinFormsApp
{
    public partial class FormReport : Form
    {
        private InternetContext _context;

        public FormReport()
        {
            InitializeComponent();
            _context = new InternetContext();
        }

        private void FormReport_Load(object sender, EventArgs e)
        {
            // Загружаем список категорий товаров в ComboBox
            comboBoxCategory.DataSource = _context.products
                .Select(p => p.category)
                .Distinct()
                .ToList();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBoxCategory.SelectedItem == null)
            {
                MessageBox.Show("Вы не выбрали категорию");
                return;
            }

            var categoryName = comboBoxCategory.SelectedItem.ToString();

            // Получаем товары выбранной категории и подготавливаем данные для отчёта
            var product = _context.products
                .Where(x => x.category == categoryName)
                .Select(x => new
                {
                    x.id,
                    x.name,
                    x.manufacturer,
                    price = x.price.ToString("N2")
                })
                .ToList();

            // Формируем отчёт
            using Report report = new();
            report.Load("product.frx");
            report.RegisterData(product, "product");
            report.SetParameterValue("CategoryName", categoryName);

            report.Prepare();
            report.SavePrepared("prepared_product.fpx");

            // Экспорт в PDF
            PDFSimpleExport pdfExport = new();
            var pdfDirectory = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "pdf");
            Directory.CreateDirectory(pdfDirectory);
            var pdfPath = Path.Combine(pdfDirectory,
                $"{DateTime.Now:yyyy-MM-dd_HH_mm_ss_fff}_report.pdf");
            pdfExport.Export(report, pdfPath);

            // Открываем папку с PDF (опционально)
            System.Diagnostics.ProcessStartInfo startInfo = new();
            startInfo.FileName = "explorer.exe";
            startInfo.ArgumentList.Add(pdfDirectory);
            System.Diagnostics.Process.Start(startInfo);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}