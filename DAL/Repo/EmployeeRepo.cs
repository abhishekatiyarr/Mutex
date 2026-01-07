using DAL.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repo
{
    public class EmployeeRepo :IRepository
    {

        private readonly EmployeeContext _context;

        public EmployeeRepo(EmployeeContext context)
        {
            _context = context;
        }



        public async Task<bool> AddEmployee(Employee newEmployee)
        {
            await _context.Employees.AddAsync(newEmployee);
            var added = await _context.SaveChangesAsync();
            return added > 0;
        }

        public async Task<IList<Employee>> GetEmployees()
        {
            return await _context.Employees.ToArrayAsync();
        }

        public async Task<Employee> GetDetails(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            return employee;
        }   

        public async Task<bool> Authenticate(Admin admin)
        {
            if (admin == null)
            {
                return false;

            }
            var user = await _context.Admins.FirstOrDefaultAsync(a => a.UserEmail == admin.UserEmail && a.Password == admin.Password);
            if (user != null)
            {
                return true;
            }
            return false;
          
        }


        public async Task<bool> Register(Admin admin)
        {
            await _context.Admins.AddAsync(admin);
            var registered = await _context.SaveChangesAsync();
            return registered > 0;
        }
    }
}
