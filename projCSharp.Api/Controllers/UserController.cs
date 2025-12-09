using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using projCSharp.Application.DTOs;
using projCSharp.Application.Interfaces;
using projCSharp.Domain;
using projCSharp.Domain.Entities;

namespace projCSharp.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }
    
    // ------------------------------------------------------
    
    
    // GET BY ID:
    [Authorize(Roles = "Admin")]
    [HttpGet("getById/{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await _userService.GetByIdAsync(id);

        if (user == null)
            return NotFound(new { message = $"Usuario con ID {id} no encontrado." });

        return Ok(user);
    }
    
    
    // GET ALL:
    [HttpGet("getAll")]
    public async Task<IActionResult> GetAll()
    {
        var users = await _userService.GetAllAsync();

        if (!users.Any())
            return NotFound(new { message = $"Aún no hay usuarios registrados." });
        
        return Ok(users);
    }
    
    
    // CREATE:
    [Authorize(Roles = "Admin")]
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] UserCreateUpdateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
    
        var user = new User
        {
            NumDoc = dto.NumDoc,
            Name = dto.Name,
            LastName = dto.LastName,
            Birthdate = dto.Birthdate,
            Address = dto.Address,
            Phone = dto.Phone,
            Email = dto.Email,
            Job = dto.Job,
            Salary = dto.Salary,
            EntryDate = dto.EntryDate,
            Status = dto.Status,
            EducationLevel = dto.EducationLevel,
            ProfesionalProfile = dto.ProfesionalProfile,
            Department = dto.Department,
        };
        
        var created = await _userService.CreateAsync(user);
    
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    
    }
    
    
    // UPDATE:
    [Authorize(Roles = "Admin")]
    [HttpPut("update/{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UserCreateUpdateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        
        var existing = await _userService.GetByIdAsync(id);
    
        if (existing == null)
            return NotFound(new { message = $"Registro con ID {id} no encontrado." });

        existing.NumDoc = dto.NumDoc;
        existing.Name = dto.Name;
        existing.LastName = dto.LastName;
        existing.Birthdate = dto.Birthdate;
        existing.Address = dto.Address;
        existing.Phone = dto.Phone;
        existing.Email = dto.Email;
        existing.Job = dto.Job;
        existing.Salary = dto.Salary;
        existing.EntryDate = dto.EntryDate;
        existing.Status = dto.Status;
        existing.EducationLevel = dto.EducationLevel;
        existing.ProfesionalProfile = dto.ProfesionalProfile;
        existing.Department = dto.Department;
        
        var updated = await _userService.UpdateAsync(existing);
        
        if (!updated)
            return StatusCode(500, new { message = "Error al actualizar." });
        
        return Ok(new { message = $"Registro actualizado con éxito." });
    }


    // DELETE:
    [Authorize(Roles = "Admin")]
    [HttpDelete("delete/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var toDelete = await _userService.DeleteAsync(id);

        if (!toDelete)
            return NotFound(new { message = $"Registro con ID {id} no encontrado." });
        
        return Ok(new { message = $"Registro con ID {id} eliminado con éxito." });
    }
}