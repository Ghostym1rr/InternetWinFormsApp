using InternetWinFormsApp.data;
using LiveChartsCore;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System;
using System.Linq;
using System.Windows.Forms;

namespace InternetWinFormsApp
{
    public partial class FormChart : Form
    {

        private InternetContext _context;

        public FormChart()
        {
            InitializeComponent();
            _context = new InternetContext();
            this.Load += FormChart_Load;

        }
        private void FormChart_Load(object sender, EventArgs e)
        {
            try
            {
                BuildPieChartByCity();
                BuildColumnChartByBirthYear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка построения диаграмм: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void BuildColumnChartByBirthYear()
        {

            var birthYearData = _context.customers
                .Where(c => c.birthdate > DateTime.MinValue)
                .GroupBy(c => c.birthdate.Year)
                .Select(g => new
                {
                    Year = g.Key,
                    Count = g.Count()
                })
                .ToList();

            var years = birthYearData
                .Select(d => d.Year)
                .OrderBy(y => y)
                .ToList();

            var yearNames = years
                .Select(y => y.ToString())
                .ToList();

            var customerCounts = years
                .Select(y => birthYearData
                    .FirstOrDefault(d => d.Year == y)?.Count ?? 0)
                .Select(c => (double)c)
                .ToList();

            ISeries[] customerSeries =
            {
                new ColumnSeries<double>
                {
                    Name = "Количество покупателей",
                    Values = customerCounts,
                    Fill = new SolidColorPaint(SKColors.SteelBlue),
                    DataLabelsPaint = new SolidColorPaint(SKColors.Black),
                    DataLabelsSize = 12,
                    DataLabelsPosition = DataLabelsPosition.Top,
                    DataLabelsFormatter = point => point.Model.ToString()
                }
            };

            Axis[] yearAxis =
            {
                new Axis
                {
                    Labels = yearNames,
                    LabelsRotation = 15,
                    Name = "Год рождения"
                }
            };

            Axis[] countAxis =
            {
                new Axis
                {
                    Name = "Количество покупателей",
                    MinLimit = 0,
                    Labeler = value => value.ToString("0")
                }
            };

            cartesianChart1.Series = customerSeries;
            cartesianChart1.XAxes = yearAxis;
            cartesianChart1.YAxes = countAxis;
            cartesianChart1.LegendPosition = LegendPosition.Top;
        }


        private void BuildPieChartByCity()
        {
            // Загружаем адреса и группируем по городу в памяти
            var addresses = _context.customers
                .Select(c => c.address)
                .ToList();

            var cityStats = addresses
            .Select(a => new
            {
                City = string.IsNullOrWhiteSpace(a)
                ? "Не указан"
                : (a.Split(',').FirstOrDefault()?.Trim() ?? "Не указан")
                .Replace("г.", "").Replace("г ", "").Trim()
            })
                .GroupBy(x => x.City)
                .Select(g => new { City = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ToList();

            var series = cityStats.Select(x => new PieSeries<int>
            {
                Values = new[] { x.Count },
                Name = x.City,
                DataLabelsPaint = new SolidColorPaint(SKColors.Black),
                DataLabelsSize = 13,
                DataLabelsPosition = PolarLabelsPosition.Middle,
                DataLabelsFormatter = point => $"{x.City}: {point.Model}"
            }).ToArray();

            pieChart1.Series = series;
            pieChart1.LegendPosition = LegendPosition.Right;
            pieChart1.LegendTextPaint = new SolidColorPaint(SKColors.Black);
            pieChart1.LegendTextSize = 13;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }

}
