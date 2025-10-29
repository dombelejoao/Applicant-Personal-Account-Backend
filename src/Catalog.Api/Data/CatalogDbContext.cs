
using Microsoft.EntityFrameworkCore;

namespace Catalog.Api.Data;

public class CatalogDbContext(DbContextOptions<CatalogDbContext> options) : DbContext(options)
{
    public DbSet<Faculty> Faculties => Set<Faculty>();
    public DbSet<EducationLevel> EducationLevels => Set<EducationLevel>();
    public DbSet<DocumentType> DocumentTypes => Set<DocumentType>();
    public DbSet<ProgramEntity> Programs => Set<ProgramEntity>();
}

public class Faculty { public Guid Id { get; set; } public string Name { get; set; } = string.Empty; }
public class EducationLevel { public Guid Id { get; set; } public string Name { get; set; } = string.Empty; }
public class DocumentType { public Guid Id { get; set; } public string Name { get; set; } = string.Empty; public Guid BelongsToLevelId { get; set; } }
public class ProgramEntity { public Guid Id { get; set; } public string Name { get; set; } = string.Empty; public string Code { get; set; } = string.Empty; public Guid FacultyId { get; set; } public Guid EducationLevelId { get; set; } public string StudyForm { get; set; } = "Full-time"; public string Language { get; set; } = "English"; }

