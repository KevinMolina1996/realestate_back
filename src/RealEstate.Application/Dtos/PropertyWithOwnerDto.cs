using RealEstate.Domain.Entities;

namespace RealEstate.Application.Dtos;

public class PropertyWithOwnerDto
{
    public Property? Property { get; set; }
    public Owner? Owner { get; set; }
}

