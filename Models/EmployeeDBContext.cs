using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace DemoTasks.Models
{
    public class EmployeeDBContext : DbContext
    {
        public EmployeeDBContext() : base("EmployeeDBContext") { }

        public DbSet<EmpRegistration> Employees { get; set; }

        public DbSet<Createpassword> CreatePassword { get; set; }

      
    }
}