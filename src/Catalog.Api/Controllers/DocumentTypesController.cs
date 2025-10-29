
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Catalog.Api.Data;

namespace Catalog.Api.Controllers;

[ApiController]
[Route("catalog/document-types")]
public class DocumentTypesController(CatalogDbContext db) : ControllerBase
{
    [HttpGet] public async Task<IActionResult> Get() => Ok(await db.DocumentTypes.AsNoTracking().ToListAsync());
}

