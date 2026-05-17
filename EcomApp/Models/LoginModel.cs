using System.ComponentModel.DataAnnotations;

namespace EcomApp.Models
{
    public class LoginModel
    {
        private string? _returnUrl;

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(50, ErrorMessage = "Name must be less than 50 characters.")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)] // Şifrelerin gizli tutulması için
        public string? Password { get; set; }

        public string ReturnUrl
        {
            get => _returnUrl ?? "/"; // Default URL
            set => _returnUrl = value;
        }
    }
}
