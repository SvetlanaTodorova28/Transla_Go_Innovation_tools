using Microsoft.AspNetCore.Identity;
using TranslaGoApi.Data;
using TranslaGoApi.Entities;
using TranslaGoApi.Models;
using TranslaGoApi.Services.Interfaces;

namespace TranslaGoApi.Services;

public class UserService:IUserService{
    private readonly UserManager<User> _userManager;
    private readonly ApplicationDbContext _applicationDbContext;
    public UserService(UserManager<User> userManager, ApplicationDbContext applicationDbContext){
        _userManager = userManager;
        _applicationDbContext = applicationDbContext;
    }
    public async Task<ResultModel<User>> GetUserByEmailAsync(string email){
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null){
            return new ResultModel<User>
            {
                Errors = new List<string> { "User not found." }
            };
        }
        return new ResultModel<User>{Data = user};
    }
    public async Task<ResultModel<User>> GetUserByIdAsync(string id){
        var user = await _userManager.FindByIdAsync(id);
        if (user == null){
            return new ResultModel<User>
            {
                Errors = new List<string> { "User not found." }
            };
        }
        return new ResultModel<User>{Data = user};
    }
}