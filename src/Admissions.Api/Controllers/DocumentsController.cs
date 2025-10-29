
using Microsoft.AspNetCore.Mvc;
using Admissions.Api.Data;
using Admissions.Api.Domain;

namespace Admissions.Api.Controllers;

[ApiController]
[Route("documents")] 
public class DocumentsController(AdmissionsDbContext db) : ControllerBase
{
    [HttpPut("passport/{applicantId}")]
    public async Task<IActionResult> UpsertPassport(Guid applicantId, [FromBody] Passport p)
    {
        p.ApplicantId = applicantId;
        var existing = db.Passports.FirstOrDefault(x => x.ApplicantId == applicantId);
        if (existing is null) db.Passports.Add(p); else db.Entry(existing).CurrentValues.SetValues(p);
        await db.SaveChangesAsync();
        return Ok(p);
    }
}

