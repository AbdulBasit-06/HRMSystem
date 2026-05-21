using HRM.Application.DTOs;
using HRM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace HRM.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _DepartmentService;

        public DepartmentController(IDepartmentService DepartmentService)
        {
            _DepartmentService = DepartmentService;
        }

        // GET: api/Department
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _DepartmentService.GetAllAsync();

            return Ok(data);
        }

        // GET: api/Department/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _DepartmentService.GetByIdAsync(id);

            if (data == null)
                return NotFound();

            return Ok(data);
        }

        // POST: api/Department
        [HttpPost]
        public async Task<IActionResult> Create(CreateDepartmentDto dto)
        {
            var id = await _DepartmentService.CreateAsync(dto);

            return Ok(new
            {
                Message = "Department created successfully",
                DepartmentId = id
            });
        }

        // PUT: api/Department
        [HttpPut]
        public async Task<IActionResult> Update(UpdateDepartmentDto dto)
        {
            await _DepartmentService.UpdateAsync(dto);

            return Ok(new
            {
                Message = "Department updated successfully"
            });
        }

        // DELETE: api/Department/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _DepartmentService.DeleteAsync(id);

            return Ok(new
            {
                Message = "Department deleted successfully"
            });
        }
    }
}