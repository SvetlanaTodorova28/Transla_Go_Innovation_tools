using System.ComponentModel.DataAnnotations;

namespace TranslaGoApi.Dtos.Users;

public class LoginUserRequestDto{
    [Required]
    [DataType(DataType.EmailAddress)]
    public string Username { get; set; }
    [Required]
    public string Password { get; set; }
}