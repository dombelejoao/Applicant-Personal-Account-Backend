
namespace Shared.Infrastructure.Ef;

public static class Paging
{
    public static async Task<(IReadOnlyList<T> Items,int Total)> ToPageAsync<T>(this IQueryable<T> q, int page, int size, CancellationToken ct = default)
    {
        var total = await Task.FromResult(q.Count());
        var items = q.Skip((page-1)*size).Take(size).ToList();
        return (items, total);
    }
}

