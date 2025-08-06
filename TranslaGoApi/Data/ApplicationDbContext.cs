using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TranslaGoApi.Data.Seeding;
using TranslaGoApi.Entities;

namespace TranslaGoApi.Data;

public class ApplicationDbContext : IdentityDbContext<User>{

    public ApplicationDbContext (){}
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options){
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder){
        Seeder.Seed(modelBuilder);
        base.OnModelCreating(modelBuilder);
    }

}
