using DAL.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Mutex.Controllers
{
    public class ActionController : Controller
    {

        private readonly IRepository _repo;

        public ActionController(IRepository repo)
        {
            _repo = repo;
        }


        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(Mutex.Models.admin admin)
        {
            if (ModelState.IsValid)
            {
                DAL.Models.Admin adminModel = new DAL.Models.Admin
                {
                    UserEmail = admin.UserEmail,
                    Password = admin.Password
                };
                var isRegistered = await _repo.Register(adminModel);
                if (isRegistered)
                {
                    return RedirectToAction("Login");
                }
                return View();
            }
            return View();
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Login(Mutex.Models.admin admin)
        {
            if (ModelState.IsValid)
            {
                DAL.Models.Admin adminModel = new DAL.Models.Admin
                {
                    UserEmail = admin.UserEmail,
                    Password = admin.Password
                };

                var isAuthenticated = await _repo.Authenticate(adminModel);
                if (isAuthenticated)
                {
                    HttpContext.Session.SetString("AdminEmail", admin.UserEmail);

                    return RedirectToAction("ViewAllEmployee");
                }
                return View();
            }
            return View();
        }


        [HttpGet]
        [setSession]
        public async Task<IActionResult> ViewAllEmployee()
        {
            var employees = await _repo.GetEmployees();
            return View(employees);
        }


        [HttpGet]
        [setSession]
        public IActionResult AddEmployee()
        {
            return View();
        }
        [HttpPost]
        [setSession]

        public async Task<IActionResult> AddEmployee(Mutex.Models.Employee newEmployee)
        {
            if (ModelState.IsValid)
            {
                DAL.Models.Employee employeeModel = new DAL.Models.Employee
                {
                    EmpName = newEmployee.EmpName,
                    EmpDept = newEmployee.EmpDept,
                    worklocation = newEmployee.worklocation,
                    Address = newEmployee.Address,
                    Project = newEmployee.Project

                };
                var isAdded = await _repo.AddEmployee(employeeModel);
                if (isAdded)
                {
                    return RedirectToAction("ViewAllEmployee");
                }
                return View();
            }
            return View();

        }



        [HttpGet]
        [setSession]
        public async Task<IActionResult> ViewEmployeeDetails(int id)
        {
            var employee = await _repo.GetDetails(id);
            return View(employee);
        }

        [HttpGet]
        [setSession]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");

        }

    }

}
