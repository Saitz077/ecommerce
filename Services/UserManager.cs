using AutoMapper;
using Entities.DTOs;
using Entities.Models;
using Microsoft.AspNetCore.Identity;
using Repositories.Contracts;
using Services.Contracts;
using System;
using System.Collections.Generic;

namespace Services
{
    public class UserManager : IUserService
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
          private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole<int>> _roleManager;

        public UserManager(IRepositoryManager repository,
            IMapper mapper,
            UserManager<User> userManager,
            RoleManager<IdentityRole<int>> roleManager)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository), "Repository null olamaz.");
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper), "Mapper null olamaz.");
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager), "UserManager null olamaz.");
            _roleManager = roleManager ?? throw new ArgumentNullException(nameof(roleManager), "RoleManager null olamaz.");
       
        }

        public IEnumerable<User> GetAllUsers(bool trackChanges)
        {
            return _repository.UserRepository.GetAll(trackChanges);
        }

        public User? GetUserById(int userId, bool trackChanges)
        {
            if (userId <= 0)
                throw new ArgumentException("ID sıfırdan büyük olmalıdır.", nameof(userId));

            return _repository.UserRepository.GetUserById(userId, trackChanges);
        }
        public void ResetPassword(ResetPasswordDto resetPasswordDto)
{
    if (resetPasswordDto == null)
        throw new ArgumentNullException(nameof(resetPasswordDto), "ResetPasswordDto null olamaz.");

    if (string.IsNullOrWhiteSpace(resetPasswordDto.Email))
        throw new ArgumentException("Email alanı boş olamaz.", nameof(resetPasswordDto.Email));

    if (string.IsNullOrWhiteSpace(resetPasswordDto.Token))
        throw new ArgumentException("Token alanı boş olamaz.", nameof(resetPasswordDto.Token));

    if (resetPasswordDto.NewPassword != resetPasswordDto.ConfirmPassword)
        throw new ArgumentException("Şifreler uyuşmuyor.");

    // Kullanıcıyı email ile bul
    var user = _userManager.FindByEmailAsync(resetPasswordDto.Email).Result;
    if (user == null)
        throw new Exception($"Email adresi '{resetPasswordDto.Email}' ile eşleşen bir kullanıcı bulunamadı.");

    // Şifre sıfırlama işlemi
    var resetResult = _userManager.ResetPasswordAsync(user, resetPasswordDto.Token, resetPasswordDto.NewPassword).Result;
    if (!resetResult.Succeeded)
    {
        throw new Exception($"Şifre sıfırlama işlemi başarısız oldu: {string.Join(", ", resetResult.Errors.Select(e => e.Description))}");
    }
}

        public IEnumerable<string> GetUserRoles(User user)
{
    if (user == null)
        throw new ArgumentNullException(nameof(user), "User cannot be null.");

    return _userManager.GetRolesAsync(user).Result;
}


    public void CreateUser(UserDtoForCreation userDto, string roleName)
{
    if (userDto == null)
        throw new ArgumentNullException(nameof(userDto), "User DTO cannot be null.");

    if (string.IsNullOrWhiteSpace(roleName))
        throw new ArgumentException("Role name cannot be null or empty.", nameof(roleName));

    // DTO'yu User modeline dönüştür
    var user = _mapper.Map<User>(userDto);

    // Kullanıcı oluştur
    var createResult = _userManager.CreateAsync(user, userDto.Password).Result;
    if (!createResult.Succeeded)
    {
        throw new Exception($"User creation failed: {string.Join(", ", createResult.Errors.Select(e => e.Description))}");
    }

    // Rol kontrolü
    var roleExists = _roleManager.RoleExistsAsync(roleName).Result;
    if (!roleExists)
    {
        throw new Exception($"Role '{roleName}' does not exist.");
    }

    // Kullanıcıya rol atama
    var roleAssignResult = _userManager.AddToRoleAsync(user, roleName).Result;
    if (!roleAssignResult.Succeeded)
    {
        throw new Exception($"Role assignment failed: {string.Join(", ", roleAssignResult.Errors.Select(e => e.Description))}");
    }
}

public void UpdateUser(int userId, UserDtoForUpdate userDto)
{
    if (userDto == null)
        throw new ArgumentNullException(nameof(userDto), "Kullanıcı DTO'su null olamaz.");

    var existingUser = _repository.UserRepository.GetUserById(userId, trackChanges: true);
    if (existingUser == null)
        throw new Exception($"ID'si {userId} olan kullanıcı bulunamadı.");

    // DTO'dan mevcut kullanıcıya veri aktarımı
    _mapper.Map(userDto, existingUser);

    _repository.UserRepository.Update(existingUser);
    _repository.Save();
}



        public void DeleteUser(User user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user), "Kullanıcı null olamaz.");

            _repository.UserRepository.Delete(user);
            _repository.Save();
        }

      
    }
}
