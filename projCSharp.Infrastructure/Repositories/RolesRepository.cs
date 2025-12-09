using Microsoft.EntityFrameworkCore;
using projCSharp.Domain;
using projCSharp.Domain.Entities;
using projCSharp.Domain.Interfaces.Repositories;
using projCSharp.Infrastructure.Data;

namespace projCSharp.Infrastructure.Repositories;

public class RolesRepository : IGeneralRepository<Role>
{
    private readonly AppDbContext _context;

    public RolesRepository(AppDbContext context)
    {
        _context = context;
    }
    
    // --------------------------------------------------
    
    // GET ALL:
    public async Task<IEnumerable<Role>> GetAllAsync()
    {
        return await _context.Roles.ToListAsync();
    }

    
    // GET BY ID:
    public async Task<Role> GetByIdAsync(int id)
    {
        return await _context.Roles.FindAsync(id);
    }

    
    // CREATE:
    public async Task<Role> CreateAsync(Role role)
    {
        _context.Roles.Add(role);
        await _context.SaveChangesAsync();
        return role;
    }

    
    // UPDATE:
    public async Task<Role> UpdateAsync(Role role)
    {
        var exists = await _context.Roles.FindAsync(role.Id);

        if (exists == null)
            return null;

        exists.RoleName = role.RoleName;
        exists.Active = role.Active;

        await _context.SaveChangesAsync();
        return role;
    }

    
    // DELETE:
    public async Task<bool> DeleteAsync(int id)
    {
        var toDelete = await _context.Roles.FindAsync(id);

        if (toDelete == null)
            return false;

        _context.Roles.Remove(toDelete);
        await _context.SaveChangesAsync();
        
        return true;
    }
}