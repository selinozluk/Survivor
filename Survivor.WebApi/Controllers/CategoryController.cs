using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Survivor.Data;
using Survivor.Data.Models;

namespace Survivor.WebApi.Controllers;

[ApiController]
[Route("api/[controller]s")] // api/categories
public class CategoryController : ControllerBase
{
    private readonly AppDbContext _db;
    public CategoryController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _db.Categories.AsNoTracking()
            .Select(c => new { c.Id, c.Name }).ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
        => (await _db.Categories.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id)) is { } c ? Ok(c) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Category input)
    {
        var entity = new Category { Name = input.Name };
        _db.Categories.Add(entity);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, new { entity.Id, entity.Name });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Category input)
    {
        var entity = await _db.Categories.FindAsync(id);
        if (entity is null) return NotFound();
        entity.Name = input.Name;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> SoftDelete(int id)
    {
        var entity = await _db.Categories.FindAsync(id);
        if (entity is null) return NotFound();
        entity.IsDeleted = true;
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
