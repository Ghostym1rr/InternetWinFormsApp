using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternetWinFormsApp.data
{
    public class InternetContext : DbContext

{
        public DbSet<Product> products { get; set; }
        public DbSet<Orderitem> orderitems { get; set; }
        public DbSet<Order> orders { get; set; }
        public DbSet<Employee> employees { get; set; }

        public DbSet <Customer> customers { get; set; }
        protected override void
       OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data Source=Internet.db");
    }
}
