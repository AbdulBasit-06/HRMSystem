using HRM.Domain.Entities;

namespace HRM.Application.Interfaces.Repositories
{
    public interface IEmployeeRepository
    {
        Task<List<Employee>> GetAllWithDetailsAsync();
    }
}