namespace CQRS.Common.Models;

// পেজিনেশন রেজাল্ট জেনেরিক ক্লাস (যেকোনো লিস্টের জন্য প্রযোজ্য)
public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;
    public string? SearchTerm { get; set; }

    public PagedResult() { }

    public PagedResult(List<T> items, int count, int pageNumber, int pageSize, string? searchTerm = null)
    {
        Items = items;
        TotalCount = count;
        PageNumber = pageNumber;
        PageSize = pageSize;
        SearchTerm = searchTerm;
    }
}

