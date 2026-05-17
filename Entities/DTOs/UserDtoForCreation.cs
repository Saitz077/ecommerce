using System.ComponentModel.DataAnnotations;

namespace Entities.DTOs
{
    public record UserDtoForCreation : UserDTO
    {
        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        public string Password { get; init; } // Şifre
    }
}
