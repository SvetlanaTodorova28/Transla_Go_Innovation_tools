using Microsoft.AspNetCore.Identity;

namespace TranslaGoApi.Entities;

public class User : IdentityUser{
    public string FirstName{ get; set; }
    public string LastName{ get; set; }
    public string LanguagePreference{ get; set; }

    public string? KeyId_OCR{ get; set; }
    public string? KeyId_Speech{ get; set; }
    public string? KeyId_Translation{ get; set; }
}