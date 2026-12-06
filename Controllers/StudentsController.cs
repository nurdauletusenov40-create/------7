using CampusConnect.Data;
using CampusConnect.Models;
using CampusConnect.Services;
using CampusConnect.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusConnect.Controllers;

[Authorize]
public sealed class StudentsController(
    AppDbContext db,
    ProfileImageStorage imageStorage) : Controller
{
    private const int PageSize = 5;

    public async Task<IActionResult> Index(string? searchString, int pageNumber = 1, CancellationToken cancellationToken = default)
    {
        searchString = searchString?.Trim();
        pageNumber = Math.Max(1, pageNumber);

        var query = db.Students.AsNoTracking().AsQueryable();
        if (!string.IsNullOrEmpty(searchString))
        {
            query = query.Where(student =>
                student.FirstName.Contains(searchString) ||
                student.LastName.Contains(searchString) ||
                student.Specialty.Contains(searchString));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling(totalCount / (double)PageSize);
        if (totalPages > 0)
        {
            pageNumber = Math.Min(pageNumber, totalPages);
        }

        var students = await query
            .OrderBy(s => s.Id)
            .Skip((pageNumber - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync(cancellationToken);

        return View(new StudentListViewModel
        {
            Students = students,
            SearchString = searchString,
            PageNumber = pageNumber,
            PageSize = PageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        });
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var student = await db.Students.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        return student is null ? NotFound() : View(student);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Create() => View(new StudentFormViewModel());

    [HttpPost, RequestSizeLimit(3 * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 3 * 1024 * 1024)]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(StudentFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (await EmailExistsAsync(model.Email, null, cancellationToken))
        {
            ModelState.AddModelError(nameof(model.Email), "Бұл электрондық пошта басқа студентке тіркелген.");
            return View(model);
        }

        string? storedImage = null;
        if (model.ProfileImage is not null)
        {
            var result = await imageStorage.SaveAsync(model.ProfileImage, cancellationToken);
            if (!result.Succeeded)
            {
                ModelState.AddModelError(nameof(model.ProfileImage), result.Error!);
                return View(model);
            }

            storedImage = result.RelativePath;
        }

        var student = new Student
        {
            FirstName = model.FirstName.Trim(),
            LastName = model.LastName.Trim(),
            Specialty = model.Specialty.Trim(),
            Email = model.Email.Trim(),
            ProfileImagePath = storedImage
        };
        db.Students.Add(student);
        var saved = false;
        try
        {
            await db.SaveChangesAsync(cancellationToken);
            saved = true;
        }
        finally
        {
            if (!saved)
            {
                imageStorage.TryDelete(storedImage);
            }
        }

        TempData["Success"] = "Студент профилі сәтті қосылды.";
        return RedirectToAction(nameof(Details), new { id = student.Id });
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var student = await db.Students.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (student is null)
        {
            return NotFound();
        }

        return View(ToForm(student));
    }

    [HttpPost, RequestSizeLimit(3 * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 3 * 1024 * 1024)]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, StudentFormViewModel model, CancellationToken cancellationToken)
    {
        var student = await db.Students.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (student is null)
        {
            return NotFound();
        }

        model.CurrentImageUrl = student.ProfileImagePath is null
            ? null
            : Url.Action(nameof(ProfileImage), new { id });
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (await EmailExistsAsync(model.Email, id, cancellationToken))
        {
            ModelState.AddModelError(nameof(model.Email), "Бұл электрондық пошта басқа студентке тіркелген.");
            return View(model);
        }

        var previousImage = student.ProfileImagePath;
        string? replacementImage = null;
        if (model.ProfileImage is not null)
        {
            var result = await imageStorage.SaveAsync(model.ProfileImage, cancellationToken);
            if (!result.Succeeded)
            {
                ModelState.AddModelError(nameof(model.ProfileImage), result.Error!);
                return View(model);
            }

            replacementImage = result.RelativePath;
        }

        student.FirstName = model.FirstName.Trim();
        student.LastName = model.LastName.Trim();
        student.Specialty = model.Specialty.Trim();
        student.Email = model.Email.Trim();
        if (replacementImage is not null)
        {
            student.ProfileImagePath = replacementImage;
        }

        var saved = false;
        try
        {
            await db.SaveChangesAsync(cancellationToken);
            saved = true;
        }
        finally
        {
            if (!saved)
            {
                imageStorage.TryDelete(replacementImage);
            }
        }

        if (replacementImage is not null && !imageStorage.TryDelete(previousImage))
        {
            TempData["Error"] = "Профиль жаңартылды, бірақ ескі фотосуретті тазалау мүмкін болмады.";
        }

        TempData["Success"] ??= "Студент профилі сәтті жаңартылды.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var student = await db.Students.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        return student is null ? NotFound() : View(student);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        var student = await db.Students.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (student is null)
        {
            return NotFound();
        }

        var imagePath = student.ProfileImagePath;
        db.Students.Remove(student);
        await db.SaveChangesAsync(cancellationToken);
        if (!imageStorage.TryDelete(imagePath))
        {
            TempData["Error"] = "Студент жазбасы өшірілді, бірақ сурет файлын тазалау мүмкін болмады.";
        }
        else
        {
            TempData["Success"] = "Студент профилі өшірілді.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> ProfileImage(int id, CancellationToken cancellationToken)
    {
        var relativePath = await db.Students
            .AsNoTracking()
            .Where(student => student.Id == id)
            .Select(student => student.ProfileImagePath)
            .FirstOrDefaultAsync(cancellationToken);
        var absolutePath = imageStorage.ResolveStoredPath(relativePath);
        if (absolutePath is null || !System.IO.File.Exists(absolutePath))
        {
            return NotFound();
        }

        Response.Headers["X-Content-Type-Options"] = "nosniff";
        Response.Headers.CacheControl = "no-store";
        var contentType = Path.GetExtension(absolutePath).ToLowerInvariant() == ".png" ? "image/png" : "image/jpeg";
        return PhysicalFile(absolutePath, contentType);
    }

    private StudentFormViewModel ToForm(Student student) => new()
    {
        FirstName = student.FirstName,
        LastName = student.LastName,
        Specialty = student.Specialty,
        Email = student.Email,
        CurrentImageUrl = student.ProfileImagePath is null
            ? null
            : Url.Action(nameof(ProfileImage), new { id = student.Id })
    };

    private Task<bool> EmailExistsAsync(string email, int? exceptId, CancellationToken cancellationToken)
    {
        var normalizedEmail = email.Trim().ToLower();
        var query = db.Students.Where(student => student.Email.ToLower() == normalizedEmail);
        if (exceptId.HasValue)
        {
            query = query.Where(student => student.Id != exceptId.Value);
        }

        return query.AnyAsync(cancellationToken);
    }
}
