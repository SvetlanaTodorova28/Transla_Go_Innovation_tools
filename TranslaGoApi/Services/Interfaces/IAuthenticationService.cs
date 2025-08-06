using TranslaGoApi.Models;

namespace TranslaGoApi.Services.Interfaces;

public interface IAuthenticationService{
    public Task<ResultModel<string>> Login(string username, string password);
}