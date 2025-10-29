using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Identity.Api.Data;
using Identity.Api.Services;

namespace Identity.Api.Controllers;

[ApiController]
[Route("admin/managers")]
public class AdminController : ControllerBase
{
  private readonly IdentityDbContext _db;

  public AdminController(IdentityDbContext db)
  {
    _db = db;
  }

  [HttpGet]
  public async Task<IActionResult> List()
      => Ok(await _db.Users
          .Where(u => u.Role == "Manager" || u.Role == "HeadManager")
          .ToListAsync());

  [HttpPost]
  public async Task<IActionResult> Create([FromBody] CreateManagerDto dto)
  {
    var user = new AppUser
    {
      Id = Guid.NewGuid(),
      Email = dto.Email,
      FullName = dto.FullName,
      Role = dto.IsHeadManager ? "HeadManager" : "Manager",
      PasswordHash = PasswordService.Hash(dto.TempPassword ?? Guid.NewGuid().ToString("N"))
    };
    _db.Users.Add(user);
    await _db.SaveChangesAsync();
    return Created($"/admin/managers/{user.Id}", user);
  }

  public record CreateManagerDto(string Email, string FullName, bool IsHeadManager, string? TempPassword);
}
