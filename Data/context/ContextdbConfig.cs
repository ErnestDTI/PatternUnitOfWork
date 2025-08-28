using Microsoft.EntityFrameworkCore;

namespace UnitOfWork.Data.context;

public partial class Contextdb
{
    // La configuración ahora se hace en ServiceCollectionExtensions
    // No necesitamos OnConfiguring cuando usamos inyección de dependencias
}
