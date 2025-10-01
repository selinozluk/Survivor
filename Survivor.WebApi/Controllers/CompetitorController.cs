using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Survivor.Data;
using Survivor.Data.Models;

namespace Survivor.WebApi.Controllers;

[ApiController]
[Route("api/[controller]s")] // api/competitors
public class CompetitorController : ControllerBase
{
    private readonly AppDbContext _db;
    public CompetitorController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _db.Competitors.AsNoTracking()
            .Select(x => new { x.Id, x.FirstName, x.LastName, x.CategoryId })
            .ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
        => (await _db.Competitors.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id)) is { } e ? Ok(e) : NotFound();

    [HttpGet("categories/{categoryId:int}")]
    public async Task<IActionResult> GetByCategory(int categoryId)
        => Ok(await _db.Competitors.AsNoTracking()
            .Where(x => x.CategoryId == categoryId)
            .Select(x => new { x.Id, x.FirstName, x.LastName, x.CategoryId })
            .ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Competitor input)
    {
        if (!await _db.Categories.AnyAsync(c => c.Id == input.CategoryId))
            return BadRequest($"Category {input.CategoryId} not found.");

        var e = new Competitor { FirstName = input.FirstName, LastName = input.LastName, CategoryId = input.CategoryId };
        _db.Competitors.Add(e);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = e.Id }, new { e.Id, e.FirstName, e.LastName, e.CategoryId });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Competitor input)
    {
        var e = await _db.Competitors.FindAsync(id);
        if (e is null) return NotFound();
        if (!await _db.Categories.AnyAsync(c => c.Id == input.CategoryId))
            return BadRequest($"Category {input.CategoryId} not found.");

        e.FirstName = input.FirstName;
        e.LastName = input.LastName;
        e.CategoryId = input.CategoryId;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> SoftDelete(int id)
    {
        var e = await _db.Competitors.FindAsync(id);
        if (e is null) return NotFound();
        e.IsDeleted = true;
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
