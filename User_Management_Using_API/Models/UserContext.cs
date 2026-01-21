using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace User_Management_Using_API.Models
{
    public class UserContext:DbContext
    {
        public DbSet<User> Users { get; set; }

    }
}