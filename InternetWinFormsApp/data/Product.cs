using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternetWinFormsApp.data
{
    public class Product
    {
        public int id { get; set; }
        public string? name { get; set; }
        public string? category { get; set; }
        public string? manufacturer { get; set; }
        public string? specs { get; set; }
        public decimal price { get; set; }
    }
}
