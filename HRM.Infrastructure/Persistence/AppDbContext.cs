using HRM.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HRM.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        #region AUTH

        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<UserRole> UserRoles => Set<UserRole>();

        #endregion

        #region ORGANIZATION

        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<Department> Departments => Set<Department>();
        public DbSet<Designation> Designations => Set<Designation>();

        #endregion

        #region STATUS

        public DbSet<EmployeeStatus> EmployeeStatuses => Set<EmployeeStatus>();
        public DbSet<AttendanceStatus> AttendanceStatuses => Set<AttendanceStatus>();

        #endregion

        #region ATTENDANCE

        public DbSet<Attendance> Attendances => Set<Attendance>();
        public DbSet<AttendanceCorrectionRequest> AttendanceCorrectionRequests => Set<AttendanceCorrectionRequest>();

        #endregion

        #region LEAVE SYSTEM

        public DbSet<LeaveType> LeaveTypes => Set<LeaveType>();
        public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();
        public DbSet<EmployeeLeaveBalance> EmployeeLeaveBalances => Set<EmployeeLeaveBalance>();

        #endregion

        #region SALARY

        public DbSet<Salary> Salaries => Set<Salary>();

        #endregion

        #region HOLIDAYS

        public DbSet<Holiday> Holidays => Set<Holiday>();

        #endregion

        #region AUDIT LOGS

        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            #region COMPOSITE KEYS

            modelBuilder.Entity<UserRole>()
                .HasKey(x => new { x.UserId, x.RoleId });

            #endregion
        }
    }
}