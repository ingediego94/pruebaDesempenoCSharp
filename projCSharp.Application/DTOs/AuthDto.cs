using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices.JavaScript;
using projCSharp.Domain;


namespace projCSharp.Application.DTOs;

// Info requested in Register:
public class RegisterDto
{
    public string Name { get; set; }
    public string LastName { get; set; }
    public string NumDoc { get; set; }
    public DateTime Birthdate { get; set; }
    public string Address { get; set; } 
    public double Salary { get; set; }
    public string Phone { get; set; }
    public DateTime EntryDate { get; set; }
    public string EducationLevel { get; set; }
    public string Department { get; set; }
    public string Status { get; set; }
    public string Job { get; set; }
    public string ProfesionalProfile { get; set; }
    
    
    public string Email { get; set; }
    public string Password { get; set; }

    // public int RoleId { get; set; } = 2;
}


// Response once you has registered:
public class UserRegisterResponseDto
{
    public int Id { get; set; }
    
    public string Name { get; set; }
    public string LastName { get; set; }
    public string NumDoc { get; set; }
    public DateTime Birthdate { get; set; }
    public string Address { get; set; } 
    public double Salary { get; set; }
    public string Phone { get; set; }
    public DateTime EntryDate { get; set; }
    public string EducationLevel { get; set; }
    public string Department { get; set; }
    public string Status { get; set; }
    public string Job { get; set; }
    public string ProfesionalProfile { get; set; }
    
    
    public string Email { get; set; }
    public int RoleId { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}


// Response when you login:
public class UserAuthResponseDto
{
    public int Id { get; set; }
    
    public string Name { get; set; }
    public string LastName { get; set; }
    public string Job { get; set; }
    public string NumDoc { get; set; }
    public string Email { get; set; }

    
    public string Token { get; set; }
    public string RefreshToken { get; set; }
    
    public int RoleId { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}


// Login
public class LoginDto
{
    public string Email { get; set; }
    public string Password { get; set; }
}


// To Refresh
public class RefreshDto
{
    public string Token { get; set; }
    public string RefreshToken { get; set; }
}


// To Revoke
public class RevokeTokenDto
{
    public string Email { get; set; }
}