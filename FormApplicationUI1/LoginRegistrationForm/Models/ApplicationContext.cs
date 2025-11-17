using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace LoginRegistrationForm.Models
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext():base("DefaultConnection") { }
        public DbSet<User> _Users { get; set; }
    }
}