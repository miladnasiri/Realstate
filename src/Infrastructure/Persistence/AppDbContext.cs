using Microsoft.EntityFrameworkCore;
using Realstate.Domain.Entities;

namespace Realstate.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public DbSet<Apartment> Apartments { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
}
