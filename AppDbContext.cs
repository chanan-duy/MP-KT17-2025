using Microsoft.EntityFrameworkCore;

namespace MP_KT17_2025;

public class AppDbContext : DbContext
{
    private string ConnectionString { get; }

    public DbSet<User> Users { get; set; }

    public AppDbContext(string connectionString)
    {
        ConnectionString = connectionString;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite(ConnectionString);
    }
}
