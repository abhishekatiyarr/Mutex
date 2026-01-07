using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class EmployeeContext:DbContext
    {
        public EmployeeContext(DbContextOptions<EmployeeContext> options):base(options) 
        {
        }

        public DbSet<Employee> Employees { get; set; }

        public DbSet<Admin> Admins { get; set; }    

    }
}
