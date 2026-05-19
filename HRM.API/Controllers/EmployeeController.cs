using HRM.Application.DTOs;
using HRM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace HRM.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        // GET: api/employee
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _employeeService.GetAllAsync();

            return Ok(data);
        }

        // GET: api/employee/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _employeeService.GetByIdAsync(id);

            if (data == null)
                return NotFound();

            return Ok(data);
        }

        // POST: api/employee
        [HttpPost]
        public async Task<IActionResult> Create(CreateEmployeeDto dto)
        {
            var id = await _employeeService.CreateAsync(dto);

            return Ok(new
            {
                Message = "Employee created successfully",
                EmployeeId = id
            });
        }

        // PUT: api/employee
        [HttpPut]
        public async Task<IActionResult> Update(UpdateEmployeeDto dto)
        {
            await _employeeService.UpdateAsync(dto);

            return Ok(new
            {
                Message = "Employee updated successfully"
            });
        }

        // DELETE: api/employee/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _employeeService.DeleteAsync(id);

            return Ok(new
            {
                Message = "Employee deleted successfully"
            });
        }
    }
}