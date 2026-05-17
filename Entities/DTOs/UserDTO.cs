using System.ComponentModel.DataAnnotations;

namespace Entities.DTOs
{
    public record UserDTO
    {
        [Required(ErrorMessage = "User ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "User ID must be a positive number.")]
        public int Id { get; init; } // Kullanıcıyı tanımlamak için gerekli

        [Required(ErrorMessage = "User name is required.")]
        [StringLength(50, ErrorMessage = "User name must be less than 50 characters.")]
        [DataType(DataType.Text)]
        public string UserName { get; init; } // Kullanıcı adı

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; init; } // E-posta adresi

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(100, ErrorMessage = "Name must be less than 100 characters.")]
        [DataType(DataType.Text)]
        public string Name { get; init; } // Adı

        [StringLength(255, ErrorMessage = "Address must be less than 255 characters.")]
        [DataType(DataType.MultilineText)]
        public string? Address { get; init; } // Adres (opsiyonel)

        [Phone(ErrorMessage = "Invalid phone number format.")]
        [StringLength(15, ErrorMessage = "Phone number must be less than 15 characters.")]
        [DataType(DataType.PhoneNumber)]
        public string? PhoneNumber { get; init; } // Telefon numarası (opsiyonel)

        [DataType(DataType.DateTime)]
        public DateTime? LastLogin { get; init; } // Son giriş tarihi (opsiyonel)
    }
}
