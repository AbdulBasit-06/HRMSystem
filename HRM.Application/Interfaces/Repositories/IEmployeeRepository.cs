using HRM.Domain.Entities;

namespace HRM.Application.Interfaces.Repositories
{
    public interface IEmployeeRepository : IGenericRepository<Employee>
    {
        Task<IEnumerable<Employee>> GetAllWithDetailsAsync();
    }
}