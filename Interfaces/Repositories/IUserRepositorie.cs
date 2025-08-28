using UnitOfWork.Data.models;

namespace UnitOfWork.Interfaces.Repositories;

public interface IUserRepositorie
{
    public Task<IEnumerable<User>> GetUsers();
    public Task<User?> GetUser(int id);
    public Task<User?> GetUserByEmail(string email);
    
    public Task CreateUser<T>(T user);
    public Task UpdateUser<T>(User user,int id);
}