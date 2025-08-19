using RealEstate.Domain.Entities;

namespace RealEstate.Application.Dtos;

public class PropertyUpdateDto
{
    public Property Property { get; set; }
    public PropertyTrace Trace { get; set; }
    public bool IsSold { get; set; }
}