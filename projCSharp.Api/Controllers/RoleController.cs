using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using projCSharp.Application.DTOs;
using projCSharp.Application.Interfaces;
using projCSharp.Domain;
using projCSharp.Domain.Entities;

namespace projCSharp.Api.Controllers;

// [Authorize]
[ApiController]
[Route("api/[controller]")]
public class RoleController : ControllerBase
{
    private readonly IRoleService _roleService;

    public RoleController(IRoleService roleService)
    {
        _roleService = roleService;
    }
    
    // ------------------------------------------------------
    
    
    // GET BY ID:
    [HttpGet("getById/{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var program = await _roleService.GetByIdAsync(id);

        if (program == null)
            return NotFound(new { message = $"Role con ID {id} no encontrado." });

        return Ok(program);
    }
    
    
    // GET ALL:     
    [HttpGet("getAll")]
    public async Task<IActionResult> GetAll()
    {
        var programs = await _roleService.GetAllAsync();

        if (!programs.Any())
            return NotFound(new { message = $"Aún no hay roles registrados." });
        
        return Ok(programs);
    }
    
    
    // CREATE:       (restricted)
    [Authorize(Roles = "Admin")]
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] RoleCreateUpdateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var acProgram = new Role
        {
            RoleName = dto.RoleName,
            Active = dto.Active
        };
        
        var created = await _roleService.CreateAsync(acProgram);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);

    }
    
    
    // UPDATE:      (restricted)
    [Authorize(Roles = "Admin")]
    [HttpPut("update/{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] RoleCreateUpdateDto acProgramDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        
        var existing = await _roleService.GetByIdAsync(id);

        if (existing == null)
            return NotFound(new { message = $"Registro con ID {id} no encontrado." });

        existing.RoleName = acProgramDto.RoleName;
        existing.Active = acProgramDto.Active;
        
        var updated = await _roleService.UpdateAsync(existing);
        
        if (!updated)
            return StatusCode(500, new { message = "Error al actualizar." });
        
        return Ok(new { message = $"Registro actualizado con éxito." });
    }


    // DELETE:      (restricted)
    [Authorize(Roles = "Admin")]
    [HttpDelete("delete/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var toDelete = await _roleService.DeleteAsync(id);

        if (!toDelete)
            return NotFound(new { message = $"Registro con ID {id} no encontrado." });
        
        return Ok(new { message = $"Registro con ID {id} eliminado con éxito." });
    }
}