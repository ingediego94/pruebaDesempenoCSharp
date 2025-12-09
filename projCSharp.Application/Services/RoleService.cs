using projCSharp.Application.Interfaces;
using projCSharp.Domain;
using projCSharp.Domain.Entities;
using projCSharp.Domain.Interfaces.Repositories;

namespace projCSharp.Application.Services;

public class RoleService : IRoleService
{
    private readonly IGeneralRepository<Role> _roleRepository;

    public RoleService(IGeneralRepository<Role> roleRepository)
    {
        _roleRepository = roleRepository; 
    }
    
    // ---------------------------------------------------
    
    // GET ALL:
    public async Task<IEnumerable<Role>> GetAllAsync()
    {
        return await _roleRepository.GetAllAsync();
    }

    
    // GET BI ID:
    public async Task<Role> GetByIdAsync(int id)
    {
        return await _roleRepository.GetByIdAsync(id);
    }

    
    // CREATE:
    public async Task<Role> CreateAsync(Role role)
    {
        return await _roleRepository.CreateAsync(role);
    }

    
    // UPDATE:
    public async Task<bool> UpdateAsync(Role role)
    {
        var exists = await _roleRepository.GetByIdAsync(role.Id);

        if (exists == null)
            return false;

        await _roleRepository.UpdateAsync(role);
        return true;
    }

    
    // DELETE:
    public async Task<bool> DeleteAsync(int id)
    {
        var toDelete = await _roleRepository.GetByIdAsync(id);

        if (toDelete == null)
            return false;

        await _roleRepository.DeleteAsync(id);
        return true;
    }
}