using Microsoft.EntityFrameworkCore;
using StudentManagementSystem11.Models;

namespace StudentManagementSystem11.Data
{
    public class StudentDbContext : DbContext
    {
        public StudentDbContext(DbContextOptions<StudentDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
    }
}