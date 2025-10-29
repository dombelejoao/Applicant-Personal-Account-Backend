
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Catalog.Api.Data;

namespace Catalog.Api.Controllers;

[ApiController]
[Route("catalog/education-levels")]
public class EducationLevelsController(CatalogDbContext db) : ControllerBase
{
    [HttpGet] public async Task<IActionResult> Get() => Ok(await db.EducationLevels.AsNoTracking().ToListAsync());
}

