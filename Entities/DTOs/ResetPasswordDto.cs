using System.ComponentModel.DataAnnotations;

namespace Entities.DTOs
{
    public record ResetPasswordDto
    {
        /// <summary>
        /// Şifre sıfırlanacak kullanıcının e-postası.
        /// </summary>
        [Required(ErrorMessage = "Email alanı zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz.")]
        public string Email { get; init; }

        /// <summary>
        /// Kullanıcı tarafından belirlenen yeni şifre.
        /// </summary>
        [Required(ErrorMessage = "Yeni şifre alanı zorunludur.")]
        [StringLength(100, ErrorMessage = "Şifre en az {2} ve en fazla {1} karakter uzunluğunda olmalıdır.", MinimumLength = 6)]
        public string NewPassword { get; init; }

        /// <summary>
        /// Yeni şifrenin doğrulanması için tekrar girilmesi.
        /// </summary>
        [Required(ErrorMessage = "Şifre doğrulama alanı zorunludur.")]
        [Compare("NewPassword", ErrorMessage = "Şifreler uyuşmuyor.")]
        public string ConfirmPassword { get; init; }

        /// <summary>
        /// Şifre sıfırlama işlemi için gereken doğrulama tokeni.
        /// </summary>
        [Required(ErrorMessage = "Token alanı zorunludur.")]
        public string Token { get; init; }
    }
}
