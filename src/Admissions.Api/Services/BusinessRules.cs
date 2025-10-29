
using Admissions.Api.Data;
using Admissions.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace Admissions.Api.Services;

public class BusinessRules(AdmissionsDbContext db, IConfiguration cfg)
{
    public async Task AddSelectedProgram(Guid admissionId, Guid programId)
    {
        var admission = await db.Admissions.Include(a => a.SelectedPrograms)
                                           .Include(a => a.Applicant).ThenInclude(a => a.Documents)
                                           .FirstAsync(a => a.Id == admissionId);
        if (admission.Status == AdmissionStatus.Closed) throw new InvalidOperationException("Admission closed");
        var max = int.Parse(cfg["Admissions:MaxSelectedPrograms"] ?? "5");
        if (admission.SelectedPrograms.Count >= max) throw new InvalidOperationException($"Max {max} programs reached");
        var nextPriority = (admission.SelectedPrograms.Count == 0 ? 1 : admission.SelectedPrograms.Max(p => p.Priority) + 1);
        admission.SelectedPrograms.Add(new AdmissionProgram { Id = Guid.NewGuid(), ApplicantAdmissionId = admissionId, ProgramId = programId, Priority = nextPriority });
        await db.SaveChangesAsync();
    }
}

