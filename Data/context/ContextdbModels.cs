using Microsoft.EntityFrameworkCore;
using UnitOfWork.Data.models;

namespace UnitOfWork.Data.context;

public partial class Contextdb
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().ToTable("Users", "TutorialAppSchema").HasKey(u => u.UserId);
    }
}