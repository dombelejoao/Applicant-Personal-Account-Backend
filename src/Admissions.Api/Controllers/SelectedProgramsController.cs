
using Microsoft.AspNetCore.Mvc;
using Admissions.Api.Services;

namespace Admissions.Api.Controllers;

[ApiController]
[Route("admissions/selected-programs")]
public class SelectedProgramsController(BusinessRules rules) : ControllerBase
{
    [HttpPost("{admissionId}")]
    public async Task<IActionResult> Add(Guid admissionId, [FromBody] AddDto dto)
    { await rules.AddSelectedProgram(admissionId, dto.ProgramId); return NoContent(); }

    public record AddDto(Guid ProgramId);
}

