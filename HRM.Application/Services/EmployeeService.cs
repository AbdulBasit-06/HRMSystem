using HRM.Application.DTOs;
using HRM.Application.Interfaces.Repositories;
using HRM.Application.Interfaces.Services;
using HRM.Domain.Entities;

namespace HRM.Application.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IUnitOfWork _unitOfWork;

        public EmployeeService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<EmployeeDto>> GetAllAsync()
        {
            var data = await _unitOfWork.Employees.GetAllAsync();

            return data.Select(e => new EmployeeDto
            {
                EmpId = e.EmpId,
                EmployeeName = e.FullName,
                DepartmentId = e.DepartmentId,
                DesignationId = e.DesignationId,
                JoinDate = e.JoinDate
            }).ToList();
        }

        public async Task<EmployeeDto?> GetByIdAsync(int id)
        {
            var e = await _unitOfWork.Employees.GetByIdAsync(id);

            if (e == null)
                return null;

            return new EmployeeDto
            {
                EmpId = e.EmpId,
                EmployeeName = e.FullName,
                DepartmentId = e.DepartmentId,
                DesignationId = e.DesignationId,
                JoinDate = e.JoinDate
            };
        }

        public async Task<int> CreateAsync(CreateEmployeeDto dto)
        {
            var entity = new Employee
            {
                FullName = dto.FullName,
                DepartmentId = dto.DepartmentId,
                DesignationId = dto.DesignationId,
                JoinDate = DateTime.Now
            };

            await _unitOfWork.Employees.AddAsync(entity);
            await _unitOfWork.SaveAsync();

            return entity.EmpId;
        }

        public async Task UpdateAsync(UpdateEmployeeDto dto)
        {
            var entity = await _unitOfWork.Employees.GetByIdAsync(dto.EmpId);

            if (entity == null)
                return;

            entity.FullName = dto.FullName;
            entity.DepartmentId = dto.DepartmentId;
            entity.DesignationId = dto.DesignationId;

            _unitOfWork.Employees.Update(entity);

            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _unitOfWork.Employees.GetByIdAsync(id);

            if (entity == null)
                return;

            _unitOfWork.Employees.Delete(entity);

            await _unitOfWork.SaveAsync();
        }
    }
}
