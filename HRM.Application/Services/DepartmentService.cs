using HRM.Application.DTOs;
using HRM.Application.Interfaces.Repositories;
using HRM.Application.Interfaces.Services;
using HRM.Domain.Entities;

namespace HRM.Application.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DepartmentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<DepartmentDto>> GetAllAsync()
        {
            var data = await _unitOfWork.Departments.GetAllAsync();

            return data.Select(d => new DepartmentDto
            {
                DepartmentId = d.DepartmentId,
                Name = d.Name               
            }).ToList();
        }

        public async Task<DepartmentDto?> GetByIdAsync(int id)
        {
            var d = await _unitOfWork.Departments.GetByIdAsync(id);

            if (d == null)
                return null;

            return new DepartmentDto
            {
                DepartmentId = d.DepartmentId,
                Name = d.Name       
            };
        }

        public async Task<int> CreateAsync(CreateDepartmentDto dto)
        {
            var entity = new Department
            {
                Name = dto.Name,          
            };

            await _unitOfWork.Departments.AddAsync(entity);
            await _unitOfWork.SaveAsync();

            return entity.DepartmentId;
        }

        public async Task UpdateAsync(UpdateDepartmentDto dto)
        {
            var entity = await _unitOfWork.Departments.GetByIdAsync(dto.DepartmentId);

            if (entity == null)
                return;

            entity.Name = dto.Name;      

            _unitOfWork.Departments.Update(entity);

            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _unitOfWork.Departments.GetByIdAsync(id);

            if (entity == null)
                return;

            _unitOfWork.Departments.Delete(entity);

            await _unitOfWork.SaveAsync();
        }
    }
}
