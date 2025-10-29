
using Microsoft.EntityFrameworkCore;
using Admissions.Api.Domain;

namespace Admissions.Api.Data;

public class AdmissionsDbContext(DbContextOptions<AdmissionsDbContext> options) : DbContext(options)
{
    public DbSet<Applicant> Applicants => Set<Applicant>();
    public DbSet<ApplicantAdmission> Admissions => Set<ApplicantAdmission>();
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<Passport> Passports => Set<Passport>();
    public DbSet<EducationDocument> EducationDocuments => Set<EducationDocument>();
    public DbSet<FileScan> FileScans => Set<FileScan>();
    public DbSet<AdmissionProgram> AdmissionPrograms => Set<AdmissionProgram>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Document>().HasDiscriminator<string>("DocType")
            .HasValue<Passport>("Passport")
            .HasValue<EducationDocument>("Education");

        b.Entity<Applicant>()
            .HasOne(a => a.Admission)
            .WithOne()
            .HasForeignKey<ApplicantAdmission>(x => x.ApplicantId);

        b.Entity<AdmissionProgram>()
            .HasIndex(x => new { x.ApplicantAdmissionId, x.Priority }).IsUnique();
    }
}

