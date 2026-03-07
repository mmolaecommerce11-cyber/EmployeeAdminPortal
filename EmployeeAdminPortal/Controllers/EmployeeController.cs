using EmployeeAdminPortal.Data;
using EmployeeAdminPortal.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAdminPortal.Controllers
{     //localhost:xxxx/api/employee
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        public EmployeeController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetAllEmployees() 
        {
            var allEmployees = dbContext.Employees.ToList();
            return Ok(allEmployees);

        }
        [HttpPost]

        public IActionResult CreateNewEmployee(AddEmployeeDto addEmployeeDto)
        { 
        
        }
    }
}
