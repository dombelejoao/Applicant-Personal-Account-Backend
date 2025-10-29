
namespace Admissions.Api.Domain;

public class Applicant { public Guid Id { get; set; } public string FullName { get; set; } = string.Empty; public string Email { get; set; } = string.Empty; public ICollection<Document> Documents { get; set; } = new List<Document>(); public ApplicantAdmission? Admission { get; set; } }

public class ApplicantAdmission
{
  public Guid Id { get; set; }
  public Guid ApplicantId { get; set; }
  public AdmissionStatus Status { get; set; } = AdmissionStatus.Created;
  public Guid? AssignedManagerId { get; set; }
  public ICollection<AdmissionProgram> SelectedPrograms { get; set; } = new List<AdmissionProgram>();

  // ✅ Add this line
  public Applicant Applicant { get; set; } = null!;
}

public abstract class Document { public Guid Id { get; set; } public Guid ApplicantId { get; set; } public ICollection<FileScan> Scans { get; set; } = new List<FileScan>(); }
public class Passport : Document { public string Number { get; set; } = string.Empty; }
public class EducationDocument : Document { public Guid EducationLevelId { get; set; } public Guid EducationDocumentTypeId { get; set; } public string Institution { get; set; } = string.Empty; }
public class FileScan { public Guid Id { get; set; } public Guid DocumentId { get; set; } public string FileName { get; set; } = string.Empty; public string ContentType { get; set; } = string.Empty; public string StoragePath { get; set; } = string.Empty; public long Length { get; set; } public DateTimeOffset UploadedAt { get; set; } = DateTimeOffset.UtcNow; }
public class AdmissionProgram { public Guid Id { get; set; } public Guid ApplicantAdmissionId { get; set; } public Guid ProgramId { get; set; } public int Priority { get; set; } }
public class Notification { public Guid Id { get; set; } public string Email { get; set; } = string.Empty; public string Subject { get; set; } = string.Empty; public string Body { get; set; } = string.Empty; public NotificationStatus Status { get; set; } = NotificationStatus.Queued; public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow; public DateTimeOffset? SentAt { get; set; } }

