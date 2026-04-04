using Jilo_Auth.Domain.Model;

namespace Jilo_Auth.Application.Repository;

public interface IUserRepository
{
    Task<User> CreateUser(User user);
    Task<User> LoginUser(string username, string password);
    Task<User?> GetUserByEmailAsync(string email);
    Task<IEnumerable<User>> GetAllUsers();
    Task<User> GetUserById(Guid id);
    Task<User> PlusGreenFlag(Guid id);
    Task<User> PlusRedFlag(Guid id);
    Task Logout(Guid id);
}