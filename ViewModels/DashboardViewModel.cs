using CampusConnect.Models;

namespace CampusConnect.ViewModels;

public sealed class DashboardViewModel
{
    public int TotalStudents { get; init; }
    public int SpecialtyCount { get; init; }
    public int StudentsWithPhotos { get; init; }
    public IReadOnlyList<Student> RecentlyAdded { get; init; } = [];
}
