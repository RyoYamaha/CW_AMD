using Demo_CW_AMD.Models;
using Microsoft.EntityFrameworkCore;
namespace Demo_CW_AMD.Data;

public class UrlDbContext : DbContext
{
    public DbSet<UrlMapping> UrlMappings { get; set; }

    public UrlDbContext(DbContextOptions<UrlDbContext> options) : base(options)
    {
    }
}
