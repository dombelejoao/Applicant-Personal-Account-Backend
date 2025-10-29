
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Catalog.Api.Data;

namespace Catalog.Api.Controllers;

[ApiController]
[Route("catalog/programs")]
public class ProgramsController(CatalogDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] Guid? facultyId, [FromQuery] Guid? levelId, [FromQuery] string? q)
    {
        var query = db.Programs.AsQueryable();
        if (facultyId.HasValue) query = query.Where(p => p.FacultyId == facultyId);
        if (levelId.HasValue) query = query.Where(p => p.EducationLevelId == levelId);
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(p => p.Name.ToLower().Contains(q.ToLower()) || p.Code.ToLower().Contains(q.ToLower()));
        return Ok(await query.AsNoTracking().ToListAsync());
    }
}

