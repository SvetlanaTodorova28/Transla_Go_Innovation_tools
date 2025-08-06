using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using TranslaGoApi.Data;
using TranslaGoApi.Entities;
using TranslaGoApi.Services.Interfaces;

namespace TranslaGoApi.Services;

public class ClaimsService : IClaimsService{
    private readonly UserManager<User> _userManager;

    private readonly ApplicationDbContext _applicationDbContext;

    public ClaimsService(UserManager<User> userManager, ApplicationDbContext applicationDbContext){
        _userManager = userManager;
        _applicationDbContext = applicationDbContext;
    }

    public async Task<IEnumerable<Claim>> GenerateClaimsForUser(User user){
        var claims = new List<Claim>{
            new(ClaimTypes.Name, user.UserName),
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Email, user.Email),
        };
        //get the claims from the user table (if any)
        var userClaims = await _userManager.GetClaimsAsync(user);
        claims.AddRange(userClaims);
        claims.Add(new Claim("FirstName", user.FirstName ?? ""));
        claims.Add(new Claim("LastName", user.LastName ?? ""));


        var userRoles = await _userManager.GetRolesAsync(user);

        foreach (var userRole in userRoles){
            claims.Add(new Claim(ClaimTypes.Role, userRole));
        }


        return claims;
    }
}