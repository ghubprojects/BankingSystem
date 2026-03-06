namespace API.Models;

public class PagedResult<T>(int pageIndex, int pageSize, long count, IEnumerable<T> items) where T : class
{
    public int PageIndex => pageIndex;
    public int PageSize => pageSize;
    public long TotalCount => count;
    public IEnumerable<T> Items => items;
}