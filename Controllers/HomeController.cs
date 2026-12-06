using CampusConnect.Data;
using CampusConnect.Models;
using CampusConnect.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace CampusConnect.Controllers;

public sealed class HomeController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var students = db.Students.AsNoTracking();
        var model = new DashboardViewModel
        {
            TotalStudents = await students.CountAsync(cancellationToken),
            SpecialtyCount = await students.Select(student => student.Specialty).Distinct().CountAsync(cancellationToken),
            StudentsWithPhotos = await students.CountAsync(student => student.ProfileImagePath != null, cancellationToken),
            RecentlyAdded = await students.OrderByDescending(student => student.Id).Take(4).ToListAsync(cancellationToken)
        };

        return View(model);
    }

    public IActionResult About() => View();
    public IActionResult Privacy() => RedirectToAction(nameof(About));

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
