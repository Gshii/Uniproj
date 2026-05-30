using System.ComponentModel.DataAnnotations;
using DbWebApplication.Enum;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DbWebApplication.ViewModels;

public class RegisterUserViewModel
{
    [Required(ErrorMessage = "Введіть ім'я")]
    public string FirstName { get; set; }
    [Required(ErrorMessage = "Введіть прізвище")]
    public string LastName { get; set; }
    [Required(ErrorMessage = "Введіть по-батькові")]
    public string FatherName { get; set; }
    [Required(ErrorMessage = "Введіть пошту")]
    [EmailAddress]
    public string Email { get; set; }
    [Required(ErrorMessage = "Введіть пароль")]
    [MinLength(8)]
    [DataType(DataType.Password)]
    public string Password { get; set; }
    [Required(ErrorMessage = "Введіть номер телефону")]
    [Phone]
    public string PhoneNumber { get; set; }
    [Required(ErrorMessage = "Введіть роль")]
    public Role Role { get; set; }
    
    public int? SpecialtyId { get; set; }
    public IFormFile? ImageFile { get; set; }
    public IEnumerable<SelectListItem>? Specialties { get; set; }
}