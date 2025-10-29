
namespace Shared.Contracts;

public record PagedRequest(int Page = 1, int Size = 20, string? Q = null);
public record PagedResponse<T>(IEnumerable<T> Items, int Page, int Size, int Total);

public record LoginRequest(string Email, string Password);
public record TokenPair(string AccessToken, string RefreshToken, DateTimeOffset ExpiresAt);

