using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternetWinFormsApp.data
{
    public class Orderitem
    {
        public int Id { get; set; }

        public int order_id { get; set; }
        public Order Order { get; set; }
        public int product_id { get; set; }

        public Product Product { get; set; }
        public int quantity { get; set; }

        public double unit_price { get; set; }
    }
}
