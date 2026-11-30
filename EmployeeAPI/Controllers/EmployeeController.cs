using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private static readonly List<Employee> employees=new List<Employee>()
        {
            new Employee
            {
                Id =1,
                Name ="Shruti",
                Department="AIML",
                Designation="Student",
                Salary=1000000000
            },
            new Employee
            {
                Id =2,
                Name ="Param",
                Department="AIML",
                Designation="Student",
                Salary=1000000000
            }
        };
        [HttpGet]
        public ActionResult<List<Employee>> GetEmployees()
        {
            return Ok(employees);
        }
        [HttpGet("{id:int}")]
        public ActionResult<Employee> GetEmployeeById(int id)
        {
            var employee=employees.FirstOrDefault(t=>t.Id == id);
            if (employee == null)
            {
                return NotFound("Employees Not Found");
            }
            return Ok(employee);
        }
    }
}