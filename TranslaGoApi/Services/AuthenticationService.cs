using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Identity;
using TranslaGoApi.Data;
using TranslaGoApi.Entities;
using TranslaGoApi.Models;
using TranslaGoApi.Services.Interfaces;

namespace TranslaGoApi.Services;

public class AuthenticationService:IAuthenticationService{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly ITokenService _tokenService;
    private readonly ApplicationDbContext _applicationDbContext;
    
    public AuthenticationService(UserManager<User> userManager, SignInManager<User> signInManager, ITokenService tokenService,
        ApplicationDbContext applicationDbContext){
        _userManager = userManager;
        _signInManager = signInManager;
        _tokenService = tokenService;
        _applicationDbContext = applicationDbContext;
    }
    public async Task<ResultModel<string>> Login(string username, string password){
        var user = await _userManager.FindByNameAsync(username);
        if (user == null){
            return new ResultModel<string>{
                Errors = new List<string>{"Invalid username or password"}
            };
        }
            
        var result = await _signInManager.PasswordSignInAsync(user.UserName, password, false, false);
        if (!result.Succeeded){
            return new ResultModel<string>{
                Errors = new List<string>{"Invalid login attempt."}
            };
        }
           
        JwtSecurityToken token = await _tokenService.GenerateTokenAsync(user);
        string serializedToken = new JwtSecurityTokenHandler().WriteToken(token);

        return new ResultModel<string>{
            Data = serializedToken
        };
    }
}