using Entities.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Repositories;

namespace EcomApp.Infrastructure.Extensions
{
    public static class ServiceExtensions{
        public static void ConfigureDbContext(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<RepositoryContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("ConString"),
                    sqlOptions => sqlOptions.MigrationsAssembly("EcomApp"));

                options.EnableSensitiveDataLogging(true); 
            });
        }
        public static void ConfigureIdentity(this IServiceCollection services)
        {
            services.AddIdentity<User, IdentityRole<int>>(options =>
            {
                options.SignIn.RequireConfirmedAccount = false; // Hesap doğrulama gerekli
                options.User.RequireUniqueEmail = true;        // E-posta benzersiz olmalı
                options.User.AllowedUserNameCharacters =
            "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";

                // �ifre politikalar�n� burada ayarlayabilirsiniz
                options.Password.RequireDigit = true;            // Rakam zorunlu
                options.Password.RequiredLength = 8;             // Minimum uzunluk
                options.Password.RequireUppercase = true;        // B�y�k harf zorunlu
                options.Password.RequireLowercase = true;        // K���k harf zorunlu
                options.Password.RequireNonAlphanumeric = false; // �zel karakter zorunlu de�il
            })
            .AddEntityFrameworkStores<RepositoryContext>()
            .AddDefaultTokenProviders(); // Token i�lemleri i�in gerekli
        }
        public static void ConfigureApplicationCookie(this IServiceCollection services)
            {
                services.ConfigureApplicationCookie(options =>
                    {
                        options.LoginPath = new PathString("/Account/Login"); // Kullanıcı oturum açmamışsa yönlendirilecek giriş yolu
                        options.ReturnUrlParameter=CookieAuthenticationDefaults.ReturnUrlParameter;
                         options.AccessDeniedPath = new PathString("/Account/AccessDenied"); // Erişim yetkisi olmayan durumlarda yönlendirilecek yol
                        options.ExpireTimeSpan = TimeSpan.FromMinutes(60); // Çerezlerin geçerlilik süresi
                        options.SlidingExpiration = true; // Kullanıcının aktif olduğu sürece çerez süresi yenilenir
   
                     });
            }
        public static void ConfigureEmailService(this IServiceCollection services)
        {
            services.AddTransient<IEmailSender, EmailSender>();
        }



    }
}