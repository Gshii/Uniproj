using System.ComponentModel.DataAnnotations;

namespace DbWebApplication.ViewModels;

public class CreateSubjectViewModel
{
    [Required(ErrorMessage = "Введіть назву")]
    [Display(Name = "Назва")]
    public string SubjectName { get; set; }

    [Required(ErrorMessage = "Введіть години")]
    [Display(Name = "Години")]
    public int Hours { get; set; }

    [Required(ErrorMessage = "Введіть кредити")]
    [Display(Name = "Кредити")]
    public int Credits { get; set; }

    [Display(Name = "Зображення")]
    public IFormFile? ImageFile { get; set; }

    [Display(Name = "Викладач")]
    [Required(ErrorMessage = "Оберіть викладача")]
    public int? TeacherId { get; set; }

    public int SpecialtyId { get; set; }
}