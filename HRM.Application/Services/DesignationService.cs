using HRM.Application.DTOs;
using HRM.Application.Interfaces.Repositories;
using HRM.Application.Interfaces.Services;
using HRM.Domain.Entities;

namespace HRM.Application.Services
{
    public class DesignationService : IDesignationService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DesignationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<DesignationDto>> GetAllAsync()
        {
            var data = await _unitOfWork.Designations.GetAllAsync();

            return data.Select(d => new DesignationDto
            {
                DesignationId = d.DesignationId,
                Name = d.Name
            }).ToList();
        }

        public async Task<DesignationDto?> GetByIdAsync(int id)
        {
            var d = await _unitOfWork.Designations.GetByIdAsync(id);

            if (d == null)
                return null;

            return new DesignationDto
            {
                DesignationId = d.DesignationId,
                Name = d.Name
            };
        }

        public async Task<int> CreateAsync(CreateDesignationDto dto)
        {
            var entity = new Designation
            {
                Name = dto.Name,
            };

            await _unitOfWork.Designations.AddAsync(entity);
            await _unitOfWork.SaveAsync();

            return entity.DesignationId;
        }

        public async Task UpdateAsync(UpdateDesignationDto dto)
        {
            var entity = await _unitOfWork.Designations.GetByIdAsync(dto.DesignationId);

            if (entity == null)
                return;

            entity.Name = dto.Name;

            _unitOfWork.Designations.Update(entity);

            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _unitOfWork.Designations.GetByIdAsync(id);

            if (entity == null)
                return;

            _unitOfWork.Designations.Delete(entity);

            await _unitOfWork.SaveAsync();
        }
    }
}
