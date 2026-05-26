using Microsoft.EntityFrameworkCore;
using asp_net_db_integration.Models;

namespace asp_net_db_integration.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
}