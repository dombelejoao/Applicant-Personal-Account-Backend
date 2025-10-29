
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Identity.Api.Data;
using Identity.Api.Services;
using Shared.Contracts;

namespace Identity.Api.Controllers;

[ApiController]
[Route("identity")] 
public class AuthController(IdentityDbContext db, JwtTokenService tokens) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] LoginRequest req)
    {
        if (await db.Users.AnyAsync(u => u.Email == req.Email)) return Conflict("Email exists");
        var u = new AppUser { Id = Guid.NewGuid(), Email = req.Email, PasswordHash = PasswordService.Hash(req.Password), FullName = req.Email };
        db.Users.Add(u);
        await db.SaveChangesAsync();
        return Ok();
    }

    [HttpPost("login")]
    public async Task<ActionResult<TokenPair>> Login([FromBody] LoginRequest req)
    {
        var u = await db.Users.FirstOrDefaultAsync(x => x.Email == req.Email);
        if (u is null || !PasswordService.Verify(req.Password, u.PasswordHash)) return Unauthorized();
        var (access, exp) = tokens.CreateAccessToken(u.Id, u.Role, u.Email);
        return new TokenPair(access, "", exp);
    }
}

