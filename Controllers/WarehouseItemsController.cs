using AbcWmsApi.DTOs;
using AbcWmsApi.EF;
using AbcWmsApi.Guard;
using AbcWmsApi.Model;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AbcWmsApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WarehouseItemsController : ControllerBase
{
    private readonly AbcDbContext _db;
    private readonly IMapper _mapper;

    public WarehouseItemsController(AbcDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<WarehouseItemDto>>> GetAll()
    {
        if (!SessionAuthorizer.IsAuthenticated(HttpContext))
            return Unauthorized(new { message = "Session required." });

        var items = await _db.WarehouseItems.AsNoTracking().ToListAsync();
        return Ok(_mapper.Map<List<WarehouseItemDto>>(items));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<WarehouseItemDto>> GetById(int id)
    {
        if (!SessionAuthorizer.IsAuthenticated(HttpContext))
            return Unauthorized(new { message = "Session required." });

        var item = await _db.WarehouseItems.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item is null)
            return NotFound();

        return Ok(_mapper.Map<WarehouseItemDto>(item));
    }

    [HttpPost]
    public async Task<ActionResult<WarehouseItemDto>> Create(WarehouseItemDto dto)
    {
        if (!SessionAuthorizer.IsAuthenticated(HttpContext))
            return Unauthorized(new { message = "Session required." });

        var entity = _mapper.Map<WarehouseItem>(dto);
        _db.WarehouseItems.Add(entity);
        await _db.SaveChangesAsync();

        var result = _mapper.Map<WarehouseItemDto>(entity);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, WarehouseItemDto dto)
    {
        if (!SessionAuthorizer.IsAuthenticated(HttpContext))
            return Unauthorized(new { message = "Session required." });

        var entity = await _db.WarehouseItems.FindAsync(id);
        if (entity is null)
            return NotFound();

        _mapper.Map(dto, entity);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!SessionAuthorizer.IsAuthenticated(HttpContext))
            return Unauthorized(new { message = "Session required." });

        var entity = await _db.WarehouseItems.FindAsync(id);
        if (entity is null)
            return NotFound();

        _db.WarehouseItems.Remove(entity);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}