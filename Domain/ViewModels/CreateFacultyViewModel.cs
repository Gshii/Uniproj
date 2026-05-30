using System.ComponentModel.DataAnnotations;

namespace DbWebApplication.ViewModels;

public class CreateFacultyViewModel
{
    [Required(ErrorMessage = "Введіть назву факультету")]
    public string Name { get; set; }
}