using Microsoft.EntityFrameworkCore;
using Realstate.Domain.Entities;

namespace Realstate.Application.Common.Interfaces
{
    public interface IApplicationDbContext
    {
        DbSet<Property> Properties { get; set; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
