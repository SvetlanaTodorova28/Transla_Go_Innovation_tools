using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using TranslaGoApi.Entities;
using TranslaGoApi.Models;
using TranslaGoApi.Services.Interfaces;

namespace TranslaGoApi.Services;

public class AzureKeyService : IAzureKeyService
{
    private readonly SecretClient _secretClient;

    public AzureKeyService(IConfiguration configuration){
        var keyVaultUrl = Environment.GetEnvironmentVariable("KEY_VAULT");
        _secretClient = new SecretClient(new Uri(keyVaultUrl), new DefaultAzureCredential());
    }

    public async Task<ResultModel<string>> GetKeyAsync(string keyId)
    {
        var result = new ResultModel<string>();

        try
        {
            var secret = await _secretClient.GetSecretAsync(keyId);
            result.Data = secret.Value.Value;
        }
        catch (Exception ex)
        {
            result.Errors.Add($"Failed to retrieve secret '{keyId}': {ex.Message}");
        }

        return result;
    }

    public async Task<ResultModel<string>> GetUserKeyAsync(User user, string keyType)
    {
        string keyId = keyType switch
        {
           
            GlobalConstants.Translation => user.KeyId_Translation,
            _ => null
        };

        var result = new ResultModel<string>();

        if (string.IsNullOrWhiteSpace(keyId))
        {
            result.Errors.Add($"No key ID configured for key type '{keyType}' on this user.");
            return result;
        }

        return await GetKeyAsync(keyId);
    }
    public async Task<ResultModel<bool>> SetSecretAsync(string keyName, string value)
    {
        var result = new ResultModel<bool>();

        try
        {
            await _secretClient.SetSecretAsync(keyName, value);
            result.Data = true;
        }
        catch (Exception ex)
        {
            result.Errors.Add($"Failed to set secret '{keyName}': {ex.Message}");
        }

        return result;
    }
}

