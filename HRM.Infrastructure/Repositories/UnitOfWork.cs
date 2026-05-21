using HRM.Application.Interfaces.Repositories;
using HRM.Domain.Entities;
using HRM.Infrastructure.Persistence;

namespace HRM.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IGenericRepository<Employee> Employees { get; }
        public IGenericRepository<Department> Departments { get; }
        public IGenericRepository<Designation> Designations { get; }
        public IGenericRepository<Attendance> Attendances { get; }
        public IGenericRepository<Role> Roles { get; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;

            Employees = new GenericRepository<Employee>(_context);
            Departments = new GenericRepository<Department>(_context);
            Designations = new GenericRepository<Designation>(_context);
            Attendances = new GenericRepository<Attendance>(_context);
            Roles = new GenericRepository<Role>(_context);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}