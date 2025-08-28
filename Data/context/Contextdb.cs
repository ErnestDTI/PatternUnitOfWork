using Microsoft.EntityFrameworkCore;
using UnitOfWork.Data.models;

namespace UnitOfWork.Data.context;

public partial class Contextdb: DbContext
{
    public Contextdb(DbContextOptions<Contextdb> options) : base(options)
    {
    }

    public virtual DbSet<User> User { get; set; }
    
}
