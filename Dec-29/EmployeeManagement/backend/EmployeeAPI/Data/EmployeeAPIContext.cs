using EmployeeAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeAPI.Data;

public class EmployeeAPIContext : DbContext
{
    public EmployeeAPIContext(DbContextOptions<EmployeeAPIContext> options) : base(options) { }
    public DbSet<Employee> Employee { get; set; } = null!;
}
