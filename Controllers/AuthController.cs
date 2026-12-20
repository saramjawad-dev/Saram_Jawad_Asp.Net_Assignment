using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using my_web_app.Data;
using my_web_app.Dto;
using my_web_app.Models;

namespace my_web_app.Controllers
{
    public class AuthController(AppDbContext _context) : Controller
    {
        private readonly PasswordHasher<User> _passwordHasher = new();

        public IActionResult Login()
        {
            ViewBag.SuccessMessage = TempData["SuccessMessage"];
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(UserDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Username) || string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Password))
            {
                ViewBag.ErrorMessage = "Kindly Fill All The Details";
                return View("Register");
            }

            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (existingUser == null)
            {
                var user = new User
                {
                    Email = dto.Email,
                    Username = dto.Username
                };
                user.Password = _passwordHasher.HashPassword(user, dto.Password);

                _context.Users.Add(user);
                await _context.SaveChangesAsync();
            }
            else
            {
                ViewBag.ErrorMessage = "User with this email already exist."; //Controller -> view
                return View("Register");

            }
            TempData["SuccessMessage"] = "User created Successfully. Please Login";
            return RedirectToAction("Login");
        }
        public async Task<IActionResult> loginUser(UserDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Password))
            {
                ViewBag.ErrorMessage = "Kindly Fill All The Details";
                return View("Login");
            }

            var isUserExist = await _context.Users.FirstOrDefaultAsync(x => x.Email == dto.Email);
            if (isUserExist == null)
            {
                ViewBag.ErrorMessage = "User with this email does'nt exist";
                return View("login");
            }
            else
            {
                var passwordVerificationResult = _passwordHasher.VerifyHashedPassword(
                    isUserExist,
                    isUserExist.Password,
                    dto.Password);

                if (passwordVerificationResult != PasswordVerificationResult.Failed)
                {
                    TempData["SuccessMessage"] = $"Welcome back, {isUserExist.Username}! Login successful.";
                    return RedirectToAction("Index", "Dashboard");
                }
                else
                {
                    ViewBag.ErrorMessage = "Incorrect Password";
                    return View("login");
                }
            }
           
        }
    }
}


















