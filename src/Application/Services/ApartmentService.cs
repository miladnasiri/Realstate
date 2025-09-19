using Realstate.Application.DTOs;
using Realstate.Domain.Entities;
using Realstate.Domain.Repositories;
using Realstate.Application.Services;

namespace Realstate.Application.Services;

public class ApartmentService : IApartmentService
{
    private readonly IApartmentRepository _repository;

    public ApartmentService(IApartmentRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ApartmentDto>> GetAllApartmentsAsync()
    {
        var apartments = await _repository.GetAllAsync();
        return apartments.Select(a => new ApartmentDto
        {
            Id = a.Id,
            Title = a.Title,
            Description = a.Description,
            Address = a.Address,
            Price = a.Price,
            IsForSale = a.IsForSale,
            IsForRent = a.IsForRent
        });
    }

    public async Task<ApartmentDto?> GetApartmentByIdAsync(Guid id)
    {
        var apartment = await _repository.GetByIdAsync(id);
        if (apartment == null) return null;
        return new ApartmentDto
        {
            Id = apartment.Id,
            Title = apartment.Title,
            Description = apartment.Description,
            Address = apartment.Address,
            Price = apartment.Price,
            IsForSale = apartment.IsForSale,
            IsForRent = apartment.IsForRent
        };
    }

    public async Task CreateApartmentAsync(ApartmentDto apartmentDto)
    {
        var apartment = new Apartment
        {
            Id = Guid.NewGuid(),
            Title = apartmentDto.Title,
            Description = apartmentDto.Description,
            Address = apartmentDto.Address,
            Price = apartmentDto.Price,
            IsForSale = apartmentDto.IsForSale,
            IsForRent = apartmentDto.IsForRent
        };
        await _repository.AddAsync(apartment);
    }

    public async Task UpdateApartmentAsync(Guid id, ApartmentDto apartmentDto)
    {
        var apartment = await _repository.GetByIdAsync(id);
        if (apartment == null) throw new Exception("Apartment not found");
        apartment.Title = apartmentDto.Title;
        apartment.Description = apartmentDto.Description;
        apartment.Address = apartmentDto.Address;
        apartment.Price = apartmentDto.Price;
        apartment.IsForSale = apartmentDto.IsForSale;
        apartment.IsForRent = apartmentDto.IsForRent;
        await _repository.UpdateAsync(apartment);
    }

    public async Task DeleteApartmentAsync(Guid id)
    {
        await _repository.DeleteAsync(id);
    }
}
