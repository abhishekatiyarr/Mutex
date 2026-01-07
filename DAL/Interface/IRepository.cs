using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interface
{
    public interface IRepository
    {

        public Task<bool> Register(Admin admin);
        public Task<bool> Authenticate(Admin admin);
        public Task<bool> AddEmployee(Employee newEmployee);
        public Task<Employee> GetDetails(int id);
        public Task<IList<Employee>> GetEmployees();
    }
}
