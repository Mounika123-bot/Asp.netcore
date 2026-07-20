using Microsoft.AspNetCore.Mvc;

using System.Collections.Generic;
using System.Linq;
using Asp.netcore.Models;

namespace AspNetCore.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        // In-memory list for demo purposes
        // In-memory list for demo purposes
        // In-memory list for demo purposes

        private static List<Employee> Employees = new List<Employee>
        {
            new Employee { Id = 1, Name = "Ravi", Department = "IT", Salary = 60000 },
            new Employee { Id = 2, Name = "Priya", Department = "HR", Salary = 55000 }
        };

        // GET: api/employee
        [HttpGet]
        public ActionResult<IEnumerable<Employee>> GetAll()
        {
            return Employees;
        }

        // GET: api/employee/1
        [HttpGet("{id}")]
        public ActionResult<Employee> GetById(int id)
        {
            var emp = Employees.FirstOrDefault(e => e.Id == id);
            if (emp == null)
                return NotFound();

            return emp;
        }

        // POST: api/employee
        [HttpPost]
        public ActionResult<Employee> Create([FromBody] Employee emp)
        {
            if (emp == null)
                return BadRequest("Employee data is missing");

            emp.Id = Employees.Count > 0 ? Employees.Max(e => e.Id) + 1 : 1;
            Employees.Add(emp);
            return CreatedAtAction(nameof(GetById), new { id = emp.Id }, emp);
        }

        // PUT: api/employee/2
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Employee emp)
        {
            var existing = Employees.FirstOrDefault(e => e.Id == id);
            if (existing == null)
                return NotFound();

            existing.Name = emp.Name;
            existing.Department = emp.Department;
            existing.Salary = emp.Salary;

            return NoContent();
        }

        // DELETE: api/employee/2
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var emp = Employees.FirstOrDefault(e => e.Id == id);
            if (emp == null)
                return NotFound();

            Employees.Remove(emp);
            return NoContent();
        }
    }
}
