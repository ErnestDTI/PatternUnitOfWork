using Microsoft.EntityFrameworkCore;
using UnitOfWork.Data.context;
using UnitOfWork.Data.models;
using UnitOfWork.Interfaces.Repositories;

namespace UnitOfWork.Data.repositories;

public class UserRepositorie : IUserRepositorie
{
    private readonly Contextdb _context;

    public UserRepositorie(Contextdb context)
    {
        _context = context;
    }

    public async Task<IEnumerable<User>> GetUsers()
    {
        try
        {
            return await _context.User.ToListAsync();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<User?> GetUser(int id)
    {
        try
        {
            User? user = await _context.User.FirstOrDefaultAsync(u => u.UserId == id);
            return user;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<User?> GetUserByEmail(string email)
    {
        try
        {
            User? user = await _context.User.FirstOrDefaultAsync(u => u.Email == email);
            return user;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task CreateUser<T>(T user)
    {
        User? newUser = user as User;
        try
        {
            if (newUser != null) await _context.User.AddAsync(newUser);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task UpdateUser<T>(User user, int id)
    {
        try
        {
            User? userToUpdate = await _context.User.FirstOrDefaultAsync(x => x.UserId == id);
            if (userToUpdate != null)
            {
                userToUpdate.FirstName = user.FirstName;
                userToUpdate.LastName = user.LastName;
                userToUpdate.Email = user.Email;
                userToUpdate.Gender = user.Gender;
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}