using HRM.Application.DTOs;
using HRM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace HRM.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DesignationController : ControllerBase
    {
        private readonly IDesignationService _DesignationService;

        public DesignationController(IDesignationService DesignationService)
        {
            _DesignationService = DesignationService;
        }

        // GET: api/Designation
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _DesignationService.GetAllAsync();

            return Ok(data);
        }

        // GET: api/Designation/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _DesignationService.GetByIdAsync(id);

            if (data == null)
                return NotFound();

            return Ok(data);
        }

        // POST: api/Designation
        [HttpPost]
        public async Task<IActionResult> Create(CreateDesignationDto dto)
        {
            var id = await _DesignationService.CreateAsync(dto);

            return Ok(new
            {
                Message = "Designation created successfully",
                DesignationId = id
            });
        }

        // PUT: api/Designation
        [HttpPut]
        public async Task<IActionResult> Update(UpdateDesignationDto dto)
        {
            await _DesignationService.UpdateAsync(dto);

            return Ok(new
            {
                Message = "Designation updated successfully"
            });
        }

        // DELETE: api/Designation/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _DesignationService.DeleteAsync(id);

            return Ok(new
            {
                Message = "Designation deleted successfully"
            });
        }
    }
}