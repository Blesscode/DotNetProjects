using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace FormAppCF.Models
{
    public class UserTBTwoContext : DbContext
    {
        public DbSet<UserTBTwo> User { get; set; }
    }
}