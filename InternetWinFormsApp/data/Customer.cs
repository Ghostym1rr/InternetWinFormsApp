using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternetWinFormsApp.data
{
    public class Customer
    {
        public int id {  get; set; }

        public string last_name { get; set; }

        public string first_name { get; set; }

        public string middle_name { get; set; }

        public DateTime birthdate { get; set; }

        public string address { get; set; }

        public string email { get; set; }

        public string login {  get; set; }
        public string password_hash { get; set; }


    }
}
