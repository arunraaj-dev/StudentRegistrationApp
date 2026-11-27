using System.ComponentModel.DataAnnotations;

namespace StudentRegistrationApp.Models;
public class Student
{
    public int StudentId { get; set; }

    [Required]
    [RegularExpression(@"^[A-Za-z0-9 ]+$", ErrorMessage = "Name can contain letters and numbers only.")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "Enter exactly 10 digits.")]
    public string Mobile { get; set; } = string.Empty;

    [Required]
    public string Gender { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    public string? Address { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime? DateOfBirth { get; set; }

    [Required]
    [RegularExpression(@"^[A-Za-z0-9 ]+$", ErrorMessage = "Class can contain letters and numbers only.")]
    public string ClassName { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^[A-Za-z ]+$", ErrorMessage = "Father's name can contain letters only.")]
    public string FatherName { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^[A-Za-z ]+$", ErrorMessage = "Mother's name can contain letters only.")]
    public string MotherName { get; set; } = string.Empty;
}