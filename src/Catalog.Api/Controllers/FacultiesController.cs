
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Catalog.Api.Data;

namespace Catalog.Api.Controllers;

[ApiController]
[Route("catalog/faculties")]
public class FacultiesController(CatalogDbContext db) : ControllerBase
{
    [HttpGet] public async Task<IActionResult> Get() => Ok(await db.Faculties.AsNoTracking().ToListAsync());
}

