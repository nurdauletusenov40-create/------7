using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace CampusConnect.ViewModels;

public sealed class StudentFormViewModel
{
    [Required(ErrorMessage = "Аты-жөнін енгізіңіз.")]
    [StringLength(60, ErrorMessage = "Аты 60 таңбадан аспауы керек.")]
    [Display(Name = "Аты")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Тегін енгізіңіз.")]
    [StringLength(60, ErrorMessage = "Тегі 60 таңбадан аспауы керек.")]
    [Display(Name = "Тегі")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Мамандықты енгізіңіз.")]
    [StringLength(100, ErrorMessage = "Мамандық 100 таңбадан аспауы керек.")]
    [Display(Name = "Мамандығы")]
    public string Specialty { get; set; } = string.Empty;

    [Required(ErrorMessage = "Электрондық поштаны енгізіңіз.")]
    [EmailAddress(ErrorMessage = "Электрондық пошта пішімін тексеріңіз.")]
    [StringLength(254, ErrorMessage = "Электрондық пошта 254 таңбадан аспауы керек.")]
    [Display(Name = "Электрондық пошта")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Профиль фотосы")]
    public IFormFile? ProfileImage { get; set; }

    [BindNever]
    public string? CurrentImageUrl { get; set; }
}
