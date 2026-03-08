using EmployeeManagementSystem.Application.Interfaces;
using EmployeeManagementSystem.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IWebHostEnvironment _environment;

        public EmployeeController(
            IEmployeeRepository employeeRepository,
            IWebHostEnvironment environment)
        {
            _employeeRepository = employeeRepository;
            _environment = environment;
        }

        
        // GET ALL EMPLOYEES
        
        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = await _employeeRepository.GetAllAsync();
            return Ok(employees);
        }

        
        // GET EMPLOYEE BY ID
        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);

            if (employee == null)
                return NotFound("Employee not found");

            return Ok(employee);
        }

        
        // CREATE EMPLOYEE
        
        [HttpPost]
        public async Task<IActionResult> CreateEmployee([FromBody] Employee employee)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _employeeRepository.AddAsync(employee);
            return Ok("Employee Created Successfully");
        }

        
        // UPDATE EMPLOYEE
        
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] Employee employee)
        {
            if (id != employee.Id)
                return BadRequest("Employee ID mismatch");

            var existingEmployee = await _employeeRepository.GetByIdAsync(id);
            if (existingEmployee == null)
                return NotFound("Employee not found");

            existingEmployee.FullName = employee.FullName;
            existingEmployee.Age = employee.Age;
            existingEmployee.DepartmentId = employee.DepartmentId;
            existingEmployee.UserId = employee.UserId;

            await _employeeRepository.UpdateAsync(existingEmployee);
            return Ok("Employee Updated Successfully");
        }

        
        // DELETE EMPLOYEE
        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);
            if (employee == null)
                return NotFound("Employee not found");

            await _employeeRepository.DeleteAsync(id);
            return Ok("Employee Deleted Successfully");
        }

        
        // FILE UPLOAD (EMPLOYEE DOCUMENT)
        
        [HttpPost("upload/{employeeId}")]
        public async Task<IActionResult> UploadEmployeeDocument(
            int employeeId,
            IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File not selected");

            var employee = await _employeeRepository.GetByIdAsync(employeeId);
            if (employee == null)
                return NotFound("Employee not found");

            // Uploads folder path
            var uploadsFolder = Path.Combine(_environment.ContentRootPath, "Uploads");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid() + "_" + file.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return Ok(new
            {
                message = "File Uploaded Successfully",
                fileName = uniqueFileName,
                filePath = filePath
            });
        }
    }
}
