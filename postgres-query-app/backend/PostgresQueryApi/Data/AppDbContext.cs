using Microsoft.EntityFrameworkCore;
using PostgresQueryApi.Models;

namespace PostgresQueryApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<ConnectionProfile> ConnectionProfiles => Set<ConnectionProfile>();
    public DbSet<SavedQuery> SavedQueries => Set<SavedQuery>();
}
