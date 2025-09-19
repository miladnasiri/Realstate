namespace Realstate.Application.DTOs;

public class ApartmentDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsForSale { get; set; }
    public bool IsForRent { get; set; }
}
