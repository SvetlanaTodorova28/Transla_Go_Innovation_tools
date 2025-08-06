using TranslaGoApi.Entities;
using TranslaGoApi.Models;

namespace TranslaGoApi.Services.Interfaces;

public interface IUserService{
    Task<ResultModel<User>> GetUserByEmailAsync(string email);
    Task<ResultModel<User>> GetUserByIdAsync(string userId);
}