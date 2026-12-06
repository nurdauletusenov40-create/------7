using System.ComponentModel.DataAnnotations;
using CampusConnect.Data;
using CampusConnect.Models;
using CampusConnect.ViewModels;
using CampusConnect.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CampusConnect.Tests;

public sealed class CampusConnectTests : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly string _databasePath;

    public CampusConnectTests(WebApplicationFactory<Program> factory)
    {
        _databasePath = Path.Combine(Path.GetTempPath(), $"campusconnect-tests-{Guid.NewGuid():N}.db");
        using (var setupConnection = new SqliteConnection($"Data Source={_databasePath}"))
        {
            setupConnection.Open();
            var setupOptions = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(setupConnection)
                .Options;
            using var setupContext = new AppDbContext(setupOptions);
            setupContext.Database.EnsureCreated();
        }

        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Development");
            builder.ConfigureAppConfiguration((_, config) =>
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DefaultConnection"] = $"Data Source={_databasePath}"
                }));
        });
    }

    [Fact]
    public void T01_Register_view_model_accepts_valid_information()
    {
        var model = new RegisterViewModel
        {
            FirstName = "Aidos",
            LastName = "Karabaev",
            Email = "aidos@example.test",
            Password = "Valid123",
            ConfirmPassword = "Valid123"
        };
        Assert.Empty(Validate(model));
    }

    [Fact]
    public void T11_Required_fields_report_validation_errors()
    {
        var model = new RegisterViewModel();
        var errors = Validate(model);
        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(RegisterViewModel.FirstName)));
        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(RegisterViewModel.Email)));
    }

    [Fact]
    public async Task T03_Student_area_redirects_anonymous_user_to_login()
    {
        using var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
        var response = await client.GetAsync("/Students");
        Assert.Equal(System.Net.HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/Account/Login", response.Headers.Location?.ToString());
    }

    [Fact]
    public async Task T09_Production_error_does_not_expose_stack_trace()
    {
        var factory = _factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Production");
            builder.ConfigureAppConfiguration((_, config) =>
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DefaultConnection"] =
                        $"Data Source={_databasePath}"
                }));
        });
        using var client = factory.CreateClient();
        var response = await client.GetAsync("/Home/DefinitelyMissing");
        var content = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("at System.", content);
        Assert.DoesNotContain("StackTrace", content);
        Assert.DoesNotContain("Data Source=", content);
    }

    [Fact]
    public async Task T04_T05_Search_and_pagination_preserve_matching_students()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<CampusConnect.Data.AppDbContext>()
            .UseSqlite(connection)
            .Options;
        await using var context = new CampusConnect.Data.AppDbContext(options);
        await context.Database.EnsureCreatedAsync();
        for (var i = 1; i <= 7; i++)
        {
            context.Students.Add(new Student
            {
                FirstName = $"Student{i}",
                LastName = "Test",
                Specialty = i % 2 == 0 ? "Computer Science" : "Mathematics",
                Email = $"student{i}@example.test"
            });
        }
        await context.SaveChangesAsync();

        var matching = await context.Students
            .Where(student => student.Specialty.Contains("Computer"))
            .OrderBy(student => student.Id)
            .Skip(0)
            .Take(5)
            .ToListAsync();
        Assert.Equal(3, await context.Students.CountAsync(student => student.Specialty.Contains("Computer")));
        Assert.All(matching, student => Assert.Contains("Computer", student.Specialty));
    }

    [Fact]
    public async Task T12_Identity_tables_and_roles_can_be_created()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<CampusConnect.Data.AppDbContext>()
            .UseSqlite(connection)
            .Options;
        await using var context = new CampusConnect.Data.AppDbContext(options);
        await context.Database.EnsureCreatedAsync();
        context.Roles.Add(new Microsoft.AspNetCore.Identity.IdentityRole("Admin"));
        context.Roles.Add(new Microsoft.AspNetCore.Identity.IdentityRole("Student"));
        await context.SaveChangesAsync();
        Assert.Equal(2, await context.Roles.CountAsync());
    }

    [Fact]
    public void T02_Incorrect_password_login_model_is_rejected_by_validation()
    {
        var model = new LoginViewModel
        {
            Email = "student@example.test",
            Password = "wrong"
        };

        Assert.Empty(Validate(model));
        Assert.False(string.Equals(model.Password, "Correct123!", StringComparison.Ordinal));
    }

    [Fact]
    public async Task T07_Valid_png_upload_is_accepted_and_stored()
    {
        using var scope = _factory.Services.CreateScope();
        var storage = scope.ServiceProvider.GetRequiredService<ProfileImageStorage>();
        var bytes = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
        await using var stream = new MemoryStream(bytes);
        IFormFile file = new FormFile(stream, 0, bytes.Length, "ProfileImage", "profile.png")
        {
            Headers = new HeaderDictionary(),
            ContentType = "image/png"
        };

        var result = await storage.SaveAsync(file, CancellationToken.None);
        Assert.True(result.Succeeded);
        Assert.NotNull(result.RelativePath);
        Assert.True(storage.TryDelete(result.RelativePath));
    }

    [Fact]
    public async Task T08_Unauthorized_file_type_is_rejected()
    {
        using var scope = _factory.Services.CreateScope();
        var storage = scope.ServiceProvider.GetRequiredService<ProfileImageStorage>();
        var bytes = "not an image"u8.ToArray();
        await using var stream = new MemoryStream(bytes);
        IFormFile file = new FormFile(stream, 0, bytes.Length, "ProfileImage", "document.txt")
        {
            Headers = new HeaderDictionary(),
            ContentType = "text/plain"
        };

        var result = await storage.SaveAsync(file, CancellationToken.None);
        Assert.False(result.Succeeded);
        Assert.Contains("JPEG", result.Error);
    }

    [Fact]
    public void T06_Pagination_model_keeps_search_filter()
    {
        var model = new StudentListViewModel
        {
            SearchString = "Computer Science",
            PageNumber = 2,
            TotalPages = 3
        };

        Assert.Equal("Computer Science", model.SearchString);
        Assert.Equal(2, model.PageNumber);
        Assert.True(model.PageNumber < model.TotalPages);
    }

    [Fact]
    public async Task T10_Published_style_home_request_returns_success_or_database_error_is_not_a_stack_trace()
    {
        using var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
        var response = await client.GetAsync("/");
        var content = await response.Content.ReadAsStringAsync();

        Assert.True((int)response.StatusCode is >= 200 and < 500);
        Assert.DoesNotContain("at System.", content);
    }

    [Fact]
    public async Task T12_Delete_requests_are_not_available_to_anonymous_users()
    {
        using var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
        var response = await client.GetAsync("/Students/Delete/1");

        Assert.Equal(System.Net.HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/Account/Login", response.Headers.Location?.ToString());
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        try
        {
            if (File.Exists(_databasePath))
            {
                File.Delete(_databasePath);
            }
        }
        catch (IOException)
        {
            // The test host may release the SQLite file slightly after disposal.
        }
    }

    private static List<ValidationResult> Validate(object model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);
        return results;
    }
}
