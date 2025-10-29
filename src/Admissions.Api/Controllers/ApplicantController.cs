
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Admissions.Api.Data;

namespace Admissions.Api.Controllers;

[ApiController]
[Route("applicant")] 
public class ApplicantController(AdmissionsDbContext db) : ControllerBase
{
    [HttpGet("profile/{id}")]
    public async Task<IActionResult> GetProfile(Guid id)
    {
        var a = await db.Applicants.Include(x=>x.Admission).FirstOrDefaultAsync(x=>x.Id==id);
        return a is null ? NotFound() : Ok(a);
    }
}

