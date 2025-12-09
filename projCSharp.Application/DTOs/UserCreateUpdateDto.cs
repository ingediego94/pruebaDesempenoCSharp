namespace projCSharp.Application.DTOs;

public class UserCreateUpdateDto
{
    public string NumDoc { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime Birthdate { get; set; }
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Job { get; set; } = string.Empty;
    public double Salary { get; set; }
    public DateTime EntryDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string EducationLevel { get; set; } = string.Empty;
    public string ProfesionalProfile { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
}