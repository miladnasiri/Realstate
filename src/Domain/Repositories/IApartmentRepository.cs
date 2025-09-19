using Realstate.Domain.Entities;

namespace Realstate.Domain.Repositories;

public interface IApartmentRepository
{
    Task<IEnumerable<Apartment>> GetAllAsync();
    Task<Apartment?> GetByIdAsync(Guid id);
    Task AddAsync(Apartment apartment);
    Task UpdateAsync(Apartment apartment);
    Task DeleteAsync(Guid id);
}
