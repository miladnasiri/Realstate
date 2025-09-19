using Realstate.Domain.Enums;

namespace Realstate.Domain.Entities
{
    public class Property
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public PropertyType Type { get; set; }
        public PropertyStatus Status { get; set; }
        public int Rooms { get; set; }
        public decimal Size { get; set; }
        public string Location { get; set; } = string.Empty;
        public DateTime Created { get; set; }
    }
}
