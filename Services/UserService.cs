using UnitOfWork.Data.DTO;
using UnitOfWork.Data.models;
using UnitOfWork.Exceptions;
using UnitOfWork.Interfaces.Services;
using UnitOfWork.Interfaces.UnitOfWork;

namespace UnitOfWork.Services;

public class UserService : IUserService
{
    private readonly IUserUnitWork _userUnitWork;

    public UserService(IUserUnitWork userUnitWork)
    {
        _userUnitWork = userUnitWork;
    }

    public Task<IEnumerable<User>> GetUsers()
    {
        return _userUnitWork.UserRepositorie.GetUsers();
    }

    public async Task<User?> GetUser(int id)
    {
        return await _userUnitWork.UserRepositorie.GetUser(id);
    }

    public async Task CreateUser(UserPostDto user)
    {
        if (user.Email != null && await _userUnitWork.UserRepositorie.GetUserByEmail(user.Email) != null)
        {
            throw new BusinessException("Email already exists");
        }

        User newUser = new User()
        {
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Gender = user.Gender
        };
        await _userUnitWork.UserRepositorie.CreateUser(newUser);
        await _userUnitWork.CommitAsync();
    }
}