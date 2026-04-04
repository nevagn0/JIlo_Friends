using System.Security.Authentication;
using Jilo_Auth.Domain.Model;
using Jilo_Auth.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Jilo_Auth.Infrastructure.Repository;

using Jilo_Auth.Application.Repository;

public class UserRepository : IUserRepository
{
    private readonly Jilo_AuthDB _context;
    
    public UserRepository(Jilo_AuthDB context)
    {
        _context = context;
    }

    public async Task<User> CreateUser(User user)
    {
        await _context.AddAsync(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<User?> GetUserByEmailAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return null;
        
        return await _context.User
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<User> LoginUser(string username, string password)
    {
        var user = await _context.User
            .FirstOrDefaultAsync(u => u.Name == username || u.Email == username);
        
        if (!VerifyPassword(password, user.HashedPassword))
        {
            throw new AuthenticationException("Invalid username/email or password");
        }
        await _context.SaveChangesAsync();

        return user;
    }

    private bool VerifyPassword(string password, string hashedpassword)
    {
        return BCrypt.Net.BCrypt.Verify(password, hashedpassword);
    }
    
    public async Task<IEnumerable<User>> GetAllUsers()
    {
        return await _context.User.ToListAsync();
    }

    public async Task<User> GetUserById(Guid id)
    {
        return await _context.User.FirstOrDefaultAsync(u => u.Id == id) 
               ?? throw new KeyNotFoundException($"User with id {id} not found");
    }

    public async Task Logout(Guid id)
    {
        var user = await _context.User.FindAsync(id);
        if (user != null)
        {
            user.Online = "Офлайн";
            await _context.SaveChangesAsync();
        }
    }

    public async Task<User> PlusGreenFlag(Guid id)
    {
        var user = await _context.User.FindAsync(id);
        if (user == null)
            throw new ArgumentException($"User with ID {id} not found");
        
        user.GreenFlag++;
        
        await _context.SaveChangesAsync();
        return user;
    }
    
    public async Task<User> PlusRedFlag(Guid id)
    {
        var user = await _context.User.FindAsync(id);
        if (user == null)
        {
            throw new ArgumentException($"User with ID {id} not found");
        }

        user.RedFlag++;
        await _context.SaveChangesAsync();
        return user;
    }
}