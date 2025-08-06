using TranslaGoApi.Entities;
using TranslaGoApi.Models;

namespace TranslaGoApi.Services.Interfaces;

public interface IAzureKeyService{
    
    Task<ResultModel<string>> GetKeyAsync(string keyId);
    Task<ResultModel<string>> GetUserKeyAsync(User user, string keyType);
    Task<ResultModel<bool>> SetSecretAsync(string keyName, string value);
}