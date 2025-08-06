using System.Security.Claims;
using TranslaGoApi.Entities;

namespace TranslaGoApi.Services.Interfaces;

public interface IClaimsService{
    Task<IEnumerable<Claim>> GenerateClaimsForUser(User user);
}