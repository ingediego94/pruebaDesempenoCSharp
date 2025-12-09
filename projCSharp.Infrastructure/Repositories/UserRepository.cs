using Microsoft.EntityFrameworkCore;
using projCSharp.Domain;
using projCSharp.Domain.Interfaces.Repositories;
using projCSharp.Infrastructure.Data;

namespace projCSharp.Infrastructure.Repositories;

public class UserRepository : IGeneralRepository<User>
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }
    // --------------------------------------------
    
    // GET ALL:
    public async Task<IEnumerable<User>> GetAllAsync()
    {
        return await _context.Users.ToListAsync();
    }

    
    // GET BY ID:
    public async Task<User?> GetByIdAsync(int id)
    {
        return await _context.Users.FindAsync(id);
    }

    
    // CREATE:
    public async Task<User> CreateAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    
    // UPDATE:
    public async Task<User?> UpdateAsync(User user)
    {
        var exists = await _context.Users.FindAsync(user.Id);

        if (exists == null)
            return null;
        
        exists.Name = user.Name;
        exists.LastName = user.LastName;
        exists.NumDoc = user.NumDoc;
        exists.Birthdate = user.Birthdate;
        exists.Address = user.Address;
        exists.Salary = user.Salary;
        exists.Phone = user.Phone;
        exists.EntryDate = user.EntryDate;
        exists.EducationLevel = user.EducationLevel;
        exists.Department = user.Department;
        exists.Status = user.Status;
        exists.Job = user.Job;
        exists.ProfesionalProfile = user.ProfesionalProfile;
        exists.Department = user.Department;
        exists.UpdatedAt = DateTime.UtcNow;
        
        await _context.SaveChangesAsync();
        return user;
    }

    
    // DELETE:
    public async Task<bool> DeleteAsync(int id)
    {
        var toDelete = await _context.Users.FindAsync(id);
        
        if (toDelete == null)
            return false;
        
        _context.Users.Remove(toDelete);
        await _context.SaveChangesAsync();
        return true;
    }
}