
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Admissions.Api.Data;

namespace Admissions.Api.Controllers;

[ApiController]
[Route("staff/admissions")] 
public class StaffAdmissionsController(AdmissionsDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? q)
    {
        var query = db.Admissions.Include(a=>a.SelectedPrograms).Include(a=>a.Applicant).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(a => a.Applicant.FullName.ToLower().Contains(q.ToLower()));
        var list = await query.AsNoTracking().ToListAsync();
        return Ok(list);
    }
}
