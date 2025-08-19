using Microsoft.AspNetCore.Mvc;
using RealEstate.Application.Dtos;
using RealEstate.Application.Interfaces;

namespace RealEstate.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PropertiesController : ControllerBase
{
    private readonly IPropertyService _service;

    public PropertiesController(IPropertyService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string? name, [FromQuery] string? address,
                                         [FromQuery] decimal? minPrice, [FromQuery] decimal? maxPrice)
    {
        var result = await _service.GetAsync(name, address, minPrice, maxPrice);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var result = await _service.GetByIdAsync(id);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] PropertyDto dto)
    {
        var hostBase = $"{Request.Scheme}://{Request.Host}";
        var id = await _service.AddAsync(dto, hostBase);
        return CreatedAtAction(nameof(GetById), new { id }, dto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] PropertyUpdateDto dto)
    {
        await _service.UpdateAsync(id, dto);
        return NoContent();
    }
}