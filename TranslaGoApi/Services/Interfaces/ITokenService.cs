using System.IdentityModel.Tokens.Jwt;
using TranslaGoApi.Entities;

namespace TranslaGoApi.Services.Interfaces;

public interface ITokenService{
    Task<JwtSecurityToken> GenerateTokenAsync(User user);

}