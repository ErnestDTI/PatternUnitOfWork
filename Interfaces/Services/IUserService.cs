using UnitOfWork.Data.DTO;
using UnitOfWork.Data.models;

namespace UnitOfWork.Interfaces.Services;

public interface IUserService
{
    public Task<IEnumerable<User>> GetUsers();
    public Task<User?> GetUser(int id);
    public Task CreateUser(UserPostDto user);
}