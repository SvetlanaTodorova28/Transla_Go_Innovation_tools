using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TranslaGoApi.Entities;

namespace TranslaGoApi.Data.Seeding;

public class Seeder{
    public static void Seed(ModelBuilder modelBuilder){
        var drivers = new List<User>{
            new(){
                Id = "00000000-0000-0000-0000-200000000000",
                UserName = "tom@gmail.com",
                NormalizedUserName = "TOM@GMAIL.COM",
                Email = "tom@gmail.com",
                NormalizedEmail = "TOM@GMAIL.COM",
                EmailConfirmed = true,
                SecurityStamp = "1DIFFERENT1UNIQUE1STRING1",
                ConcurrencyStamp = "1YET1ANOTHER1UNIQUE1STRING1",
                FirstName = "Tom",
                LastName = "Calme",
                LanguagePreference = "English"
            },
            new(){
                Id = "00000000-0000-0000-0000-300000000000",
                UserName = "sarah@gmail.com",
                NormalizedUserName = "SARAH@GMAIL.COM",
                Email = "sarah@gmail.com",
                NormalizedEmail = "SARAH@GMAIL.COM",
                EmailConfirmed = true,
                SecurityStamp = "2DIFFERENT2UNIQUE2STRING2",
                ConcurrencyStamp = "2YET2ANOTHER2UNIQUE2STRING2", 
                FirstName = "Sarah",
                LastName = "Vrout",
                LanguagePreference = "Spanish"
            }
        };
        IPasswordHasher<User> passwordHasher = new PasswordHasher<User>();

        drivers.ForEach(driver => {
            driver.PasswordHash = passwordHasher.HashPassword(driver, "Basic1234");
            modelBuilder.Entity<User>().HasData(driver);
        });
    }
}