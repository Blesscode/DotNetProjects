using System;
using System.Data.Entity;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Form2.Models
{
    public class ApplicationContext : DbContext
    {
        //conn string per obj
        public ApplicationContext():base("DefaultConnection") { }
        //tables
        public DbSet<User> Users { get; set; }
    }
}