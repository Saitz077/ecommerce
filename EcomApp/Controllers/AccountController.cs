using EcomApp.Models;
using Entities.DTOs;
using Entities.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EcomApp.Controllers
{

    [Route("[controller]/[action]")]
    public class AccountController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IEmailSender _emailSender;

        public AccountController(UserManager<User> userManager, SignInManager<User> signInManager, IEmailSender emailSender)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailSender = emailSender;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login([FromForm] LoginModel loginModel)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            // Kullanıcı adı ile kullanıcıyı bul
            User user = await _userManager.FindByNameAsync(loginModel.Name);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "User not found");
                return View();
            }

            // 📌 Kullanıcı doğrulama yapmamışsa girişe izin verme
            if (!await _userManager.IsEmailConfirmedAsync(user))
            {
                ModelState.AddModelError(string.Empty, "Please confirm your email before logging in.");
                return View();
            }

            // Şifreyi doğrula
            var result = await _signInManager.PasswordSignInAsync(user, loginModel.Password, isPersistent: false, lockoutOnFailure: false);
            if (result.Succeeded)
            {
                // Kullanıcının rollerini al
                var roles = await _userManager.GetRolesAsync(user);

                // Eğer kullanıcı "Admin" rolüne sahipse admin panele yönlendir
                if (roles.Contains("Admin"))
                {
                    return RedirectToAction("Index", "Dashboard"); // Admin paneline yönlendir
                }

                // Normal kullanıcı için yönlendirme
                return Redirect(loginModel?.ReturnUrl ?? "/");
            }

            // Başarısız giriş durumunda hata mesajı
            ModelState.AddModelError(string.Empty, "Invalid login attempt");

            return View();
        }




        public async Task<IActionResult> Logout([FromQuery(Name = "ReturnUrl")] string ReturnUrl = "/")
        {
            await _signInManager.SignOutAsync();
            return Redirect(ReturnUrl);
        }
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register([FromForm] RegisterDTO model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new User()
            {
                UserName = model.Name,
                Name = model.Name,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                Address = model.Address,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                const string defaultRole = "User";
                var roleResult = await _userManager.AddToRoleAsync(user, defaultRole);

                if (!roleResult.Succeeded)
                {
                    await _userManager.DeleteAsync(user); // Rol atanamazsa kullanıcıyı sil
                    foreach (var error in roleResult.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                    return View(model);
                }

                // 📌 **E-Posta Doğrulama Token'ı Üret**
                var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

                // 📌 **Doğrulama Linkini Oluştur**
                var confirmationLink = Url.Action("ConfirmEmail", "Account",
                    new { userId = user.Id, token }, Request.Scheme);

                // 📌 **E-Posta Gönderme Servisi ile Kullanıcıya Doğrulama Maili Gönder**
                await _emailSender.SendEmailAsync(user.Email, "E-posta Doğrulama",
                    $"Lütfen hesabınızı doğrulamak için <a href='{confirmationLink}'>buraya tıklayın</a>.");

                return RedirectToAction("Login", new { ReturnUrl = "/", message = "Lütfen e-postanızı kontrol edin ve doğrulama linkine tıklayın." });
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        public IActionResult AccessDenied([FromQuery(Name = "ReturnUrl")] string returnUrl)
        {
            return View();
        }
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Email address not found.");
                return View(model);
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var resetLink = Url.Action("ResetPassword", "Account", new { token, email = user.Email }, Request.Scheme);

            // E-posta gönderme işlemi
            await _emailSender.SendEmailAsync(user.Email, "Password Reset", $"Click <a href='{resetLink}'>here</a> to reset your password.");

            return RedirectToAction("ForgotPasswordConfirmation");
        }

        public IActionResult ForgotPasswordConfirmation()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            if (userId == null || token == null)
            {
                return BadRequest("Geçersiz doğrulama isteği.");
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound("Kullanıcı bulunamadı.");
            }

            var result = await _userManager.ConfirmEmailAsync(user, token);
            if (result.Succeeded)
            {
                return RedirectToAction("Login", new { message = "E-posta doğrulandı, şimdi giriş yapabilirsiniz." });
            }

            return BadRequest("E-posta doğrulama başarısız.");
        }



    }
}
