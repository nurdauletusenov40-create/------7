using System.ComponentModel.DataAnnotations;

namespace CampusConnect.Models;

public sealed class Student
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(60)]
    public string LastName { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Specialty { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(254)]
    public string Email { get; set; } = string.Empty;

    [StringLength(200)]
    public string? ProfileImagePath { get; set; }
}
