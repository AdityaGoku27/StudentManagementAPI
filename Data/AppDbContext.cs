using Microsoft.EntityFrameworkCore;
using StudentManagementAPI1.Models;

namespace StudentManagementAPI1.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<Student> Students { get; set; }
    public DbSet<User> Users { get; set; }
    
}
