using Realstate.Domain.Entities;

namespace Realstate.Application.Common.Interfaces
{
    public interface IPropertyRepository
    {
        Task<List<Property>> GetPropertiesAsync();
        Task<Property> GetPropertyByIdAsync(Guid id);
        Task<Property> AddPropertyAsync(Property property);
        Task UpdatePropertyAsync(Property property);
        Task DeletePropertyAsync(Guid id);
    }
}
