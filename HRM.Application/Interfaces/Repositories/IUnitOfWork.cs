using HRM.Domain.Entities;

namespace HRM.Application.Interfaces.Repositories
{
    public interface IUnitOfWork
    {
        IGenericRepository<Employee> Employees { get; }
        IGenericRepository<Department> Departments { get; }
        IGenericRepository<Designation> Designations { get; }
        IGenericRepository<Attendance> Attendances { get; }

        Task SaveAsync();
    }
}