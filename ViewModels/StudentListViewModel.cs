using CampusConnect.Models;

namespace CampusConnect.ViewModels;

public sealed class StudentListViewModel
{
    public IReadOnlyList<Student> Students { get; init; } = [];
    public string? SearchString { get; init; }
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public int TotalPages { get; init; }
    public int FirstRecordNumber => TotalCount == 0 ? 0 : (PageNumber - 1) * PageSize + 1;
    public int LastRecordNumber => Math.Min(PageNumber * PageSize, TotalCount);
}
