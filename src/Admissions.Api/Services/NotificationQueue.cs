
using Admissions.Api.Data;
using Admissions.Api.Domain;

namespace Admissions.Api.Services;

public class NotificationQueue(AdmissionsDbContext db)
{
    public async Task EnqueueAsync(string email, string subject, string body)
    {
        db.Notifications.Add(new Notification { Id = Guid.NewGuid(), Email = email, Subject = subject, Body = body });
        await db.SaveChangesAsync();
    }
}

