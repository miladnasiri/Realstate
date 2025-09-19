using Realstate.Application.DTOs;

namespace Realstate.Application.Services;

public interface IApartmentService
{
    Task<IEnumerable<ApartmentDto>> GetAllApartmentsAsync();
    Task<ApartmentDto?> GetApartmentByIdAsync(Guid id);
    Task CreateApartmentAsync(ApartmentDto apartmentDto);
    Task UpdateApartmentAsync(Guid id, ApartmentDto apartmentDto);
    Task DeleteApartmentAsync(Guid id);
}
