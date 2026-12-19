namespace InternetWinFormsApp.data
{
    public class Order
    {
        public int Id { get; set; }

        public int customer_id { get; set; }
        public Customer Customer { get; set; }

        public int employee_id { get; set; }
        public Employee Employee { get; set; }

        public string delivery_address { get; set; }

        public string desired_data { get; set; }

        public string status { get; set; }

        public DateTime created_at { get; set; }
    }
}
