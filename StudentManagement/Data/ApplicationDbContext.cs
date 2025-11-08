using Microsoft.EntityFrameworkCore;
using StudentManagement.Models2;

namespace StudentManagement.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<User> Users { get; set; } // ✅ thêm dấu chấm phẩy
    }
}
