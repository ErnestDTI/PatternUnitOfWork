using Microsoft.EntityFrameworkCore;
using UnitOfWork.Data.context;
using UnitOfWork.Data.repositories;
using UnitOfWork.Data.UnitOfWork;
using UnitOfWork.Interfaces.Repositories;
using UnitOfWork.Interfaces.Services;
using UnitOfWork.Interfaces.UnitOfWork;
using UnitOfWork.Services;

namespace UnitOfWork.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAplicationService(this IServiceCollection service)
    {
        // Configurar Entity Framework
        service.AddDbContext<Contextdb>((serviceProvider, options) =>
        {
            var configuration = serviceProvider.GetRequiredService<IConfiguration>();
            options.UseSqlServer(configuration.GetConnectionString("LocalConnection"),
                optn => optn.EnableRetryOnFailure());
        });
        
        //Interfaces and Repositories
        service.AddScoped<IUserRepositorie, UserRepositorie>();
        service.AddScoped<IUserUnitWork, UserUnitWork>();
        service.AddScoped<IUserService, UserService>();
        return service;
    }
}
