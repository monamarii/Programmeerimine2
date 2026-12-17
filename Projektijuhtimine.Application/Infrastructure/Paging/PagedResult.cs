namespace Projektijuhtimine.Application.Infrastructure.Paging;

public class PagedResult<T> : PagedResultBase
{
    public IList<T> Results { get; set; } = new List<T>();
    public static PagedResult<T> Empty(int page = 1, int pageSize = 10) => new() { CurrentPage = Math.Max(1, page), PageSize = Math.Max(1, pageSize), PageCount = 0, RowCount = 0, Results = new List<T>() };
}
