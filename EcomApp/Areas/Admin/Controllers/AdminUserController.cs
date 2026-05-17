using Microsoft.AspNetCore.Mvc;
using Services.Contracts;
using Entities.DTOs;
using Entities.Models;
using Microsoft.AspNetCore.Identity;
using System.Linq;
using Microsoft.AspNetCore.Authorization;

namespace EcomApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AdminUserController : Controller
    {
        private readonly IUserService _userService;
        private readonly RoleManager<IdentityRole<int>> _roleManager;

        public AdminUserController(IUserService userService, RoleManager<IdentityRole<int>> roleManager)
        {
            _userService = userService;
            _roleManager = roleManager;
        }

        // Kullanıcıları listeleme
       public IActionResult Index()
{
    var users = _userService.GetAllUsers(trackChanges: false);

    // Kullanıcıların rollerini al
    var userRoles = new Dictionary<int, IEnumerable<string>>();
    foreach (var user in users)
    {
        userRoles[user.Id] = _userService.GetUserRoles(user);
    }

    ViewBag.UserRoles = userRoles; // Kullanıcı ID ile roller eşleştirilir
    return View(users);
}

        // Kullanıcı detayları
        public IActionResult Details(int id)
{
    var user = _userService.GetUserById(id, trackChanges: false);
    if (user == null)
        return NotFound();

    // Kullanıcının rollerini yükle
    var roles = _userService.GetUserRoles(user);
    ViewBag.UserRoles = roles;

    return View(user);
}


        // Yeni kullanıcı oluşturma sayfası
        public IActionResult Create()
        {
            ViewBag.Roles = _roleManager.Roles.Select(r => r.Name).ToList(); // Rolleri RoleManager üzerinden al ve ViewBag'e ekle
            return View();
        }

        // Yeni kullanıcı oluşturma işlemi
        [HttpPost]
        public IActionResult Create(UserDtoForCreation userDto, string roleName)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Roles = _roleManager.Roles.Select(r => r.Name).ToList(); // Rolleri tekrar gönder
                return View(userDto);
            }

            if (string.IsNullOrWhiteSpace(roleName))
            {
                ModelState.AddModelError(string.Empty, "Role is required.");
                ViewBag.Roles = _roleManager.Roles.Select(r => r.Name).ToList();
                return View(userDto);
            }

            try
            {
                _userService.CreateUser(userDto, roleName); // Seçilen rol atanıyor
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                ViewBag.Roles = _roleManager.Roles.Select(r => r.Name).ToList();
                return View(userDto);
            }
        }
        // Kullanıcı güncelleme formunu yükleme
public IActionResult Update(int id)
{
    var user = _userService.GetUserById(id, trackChanges: false);
    if (user == null)
        return NotFound();

    // Kullanıcının mevcut rollerini yükle
    var roles = _userService.GetUserRoles(user);
    ViewBag.UserRoles = roles;

    // Kullanıcı verisini DTO'ya dönüştür (isteğe bağlı)
    var userDto = new UserDtoForUpdate
    {
        Name = user.Name,
        Address = user.Address,
        LastLogin = user.LastLogin
    };

    return View(userDto);
}
[HttpPost]
public IActionResult Update(int id, UserDtoForUpdate userDto)
{
    if (!ModelState.IsValid)
    {
        // Hata durumunda tekrar veriyi döndür
        return View(userDto);
    }

    var existingUser = _userService.GetUserById(id, trackChanges: true);
    if (existingUser == null)
        return NotFound();

    try
    {
        _userService.UpdateUser(id, userDto); // Güncelleme işlemi
        return RedirectToAction("Index");
    }
    catch (Exception ex)
    {
        ModelState.AddModelError(string.Empty, ex.Message);
        return View(userDto);
    }
}



        // Kullanıcı silme
      public IActionResult Delete(int id)
{
    var user = _userService.GetUserById(id, trackChanges: false);
    if (user == null)
        return NotFound();

    // Kullanıcı rollerini al
    ViewBag.UserRoles = _userService.GetUserRoles(user);
    return View(user);
}

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var user = _userService.GetUserById(id, trackChanges: false);
            if (user == null)
                return NotFound();

            try
            {
                _userService.DeleteUser(user);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(user);
            }
        }
    }
}
