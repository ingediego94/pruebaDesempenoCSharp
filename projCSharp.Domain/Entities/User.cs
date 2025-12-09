using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using projCSharp.Domain.Entities;


namespace projCSharp.Domain;

public class User
{
    public int Id { get; set; }

    [Column("Nombre")]
    public string Name { get; set; } = string.Empty;
    
    [Column("Apellido")]
    public string LastName { get; set; } = string.Empty;
    
    [Column("Documento")]
    public string NumDoc { get; set; } = string.Empty;
    
    [Column("FechaNacimiento")]
    public DateTime Birthdate { get; set; }
    
    [Column("Direccion")]
    public string Address { get; set; } = string.Empty;
    
    [Column("Salario")]
    public double Salary { get; set; }
    
    [Column("Telefono")]
    public string Phone { get; set; } = string.Empty;
    
    [Column("FechaIngreso")]
    public DateTime EntryDate { get; set; }
    
    [Column("NivelEducativo")]
    public string EducationLevel { get; set; } = string.Empty;
    
    [Column("Departamento")]
    public string Department { get; set; } = string.Empty;
    
    [Column("Estado")]
    public string Status { get; set; } = string.Empty;
    
    [Column("Cargo")]
    public string Job { get; set; } = string.Empty;
    
    [Column("PerfilProfesional")]
    public string ProfesionalProfile { get; set; } = string.Empty;
    
    
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public int RoleId { get; set; } = 2;
    
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpire { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Relation:
    public Role Role { get; set; }
    
}