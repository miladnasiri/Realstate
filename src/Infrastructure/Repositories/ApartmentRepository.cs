using Microsoft.EntityFrameworkCore;
using Realstate.Domain.Entities;
using Realstate.Domain.Repositories;
using Realstate.Infrastructure.Persistence;

namespace Realstate.Infrastructure.Repositories;

public class ApartmentRepository : IApartmentRepository
{
    private readonly AppDbContext _context;

    public ApartmentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Apartment apartment)
    {
        _context.Apartments.Add(apartment);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var apartment = await _context.Apartments.FindAsync(id);
        if (apartment != null)
        {
            _context.Apartments.Remove(apartment);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Apartment>> GetAllAsync()
    {
        return await _context.Apartments.ToListAsync();
    }

    public async Task<Apartment?> GetByIdAsync(Guid id)
    {
        return await _context.Apartments.FindAsync(id);
    }

    public async Task UpdateAsync(Apartment apartment)
    {
        _context.Apartments.Update(apartment);
        await _context.SaveChangesAsync();
    }
}
