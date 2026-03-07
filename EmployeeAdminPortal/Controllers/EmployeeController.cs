using EmployeeAdminPortal.Data;
using EmployeeAdminPortal.Models;
using EmployeeAdminPortal.Models.Entities;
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
        [Route("{id:guid}")]
        public IActionResult GetEmployeeById(Guid id) 
        {
            var employee = dbContext.Employees.Find(id);
            if (employee is null)
            { 
            return NotFound();
            }
            return Ok(employee);
            {
                
            }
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
            var employeeEntity = new Employee()
            {
                Name = addEmployeeDto.Name,
                Email = addEmployeeDto.Email,
                Phone = addEmployeeDto.Phone,
                Salary = addEmployeeDto.Salary
            };

            dbContext.Employees.Add(employeeEntity);
            dbContext.SaveChanges();

            return Ok(employeeEntity);
        }
        [HttpPut]
        [Route("{id:guide}")]
        public IActionResult UpdateEmployeeById(Guid id, )
        { 
        
        }

    }
}
