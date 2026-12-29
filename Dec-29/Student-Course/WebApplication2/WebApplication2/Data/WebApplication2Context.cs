using Microsoft.EntityFrameworkCore;

public class WebApplication2Context(DbContextOptions<WebApplication2Context> options) : DbContext(options)
{
    public DbSet<WebApplication2.Models.Student> Student { get; set; } = default!;
    public DbSet<WebApplication2.Models.Course> Course { get; set; } 
}
