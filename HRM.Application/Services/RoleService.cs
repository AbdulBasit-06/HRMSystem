using HRM.Application.DTOs;
using HRM.Application.Interfaces.Repositories;
using HRM.Application.Interfaces.Services;
using HRM.Domain.Entities;

namespace HRM.Application.Services
{
    public class RoleService : IRoleService
    {
        private readonly IUnitOfWork _unitOfWork;

        public RoleService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<RoleDto>> GetAllAsync()
        {
            var data = await _unitOfWork.Roles.GetAllAsync();

            return data.Select(r => new RoleDto
            {
                RoleId = r.RoleId,
                Name = r.Name
            }).ToList();
        }

        public async Task<RoleDto?> GetByIdAsync(int id)
        {
            var role = await _unitOfWork.Roles.GetByIdAsync(id);

            if (role == null)
                return null;

            return new RoleDto
            {
                RoleId = role.RoleId,
                Name = role.Name
            };
        }

        public async Task<int> CreateAsync(CreateRoleDto dto)
        {
            var entity = new Role
            {
                Name = dto.Name
            };

            await _unitOfWork.Roles.AddAsync(entity);

            await _unitOfWork.SaveAsync();

            return entity.RoleId;
        }

        public async Task UpdateAsync(UpdateRoleDto dto)
        {
            var entity = await _unitOfWork.Roles.GetByIdAsync(dto.RoleId);

            if (entity == null)
                return;

            entity.Name = dto.Name;

            _unitOfWork.Roles.Update(entity);

            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _unitOfWork.Roles.GetByIdAsync(id);

            if (entity == null)
                return;

            _unitOfWork.Roles.Delete(entity);

            await _unitOfWork.SaveAsync();
        }
    }
}