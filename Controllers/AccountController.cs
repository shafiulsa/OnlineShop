using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Security.Claims;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

using MailKit.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MimeKit;
using OnlineShop.Models.Db;
using OnlineShop.Models.ViewModel;

namespace OnlineShop.Controllers
{
    [Route("[controller]")]
    public class AccountController : Controller
    {
        private readonly ILogger<AccountController> _logger;
        private readonly OnlineShopContext _context;

        public AccountController(ILogger<AccountController> logger, OnlineShopContext context)
        {
            _logger = logger;
            _context = context;
        }

        // [HttpPost("Register")]
        [HttpGet("Register")]

        public IActionResult Register()
        {
            return View();
        }
        [HttpPost("Register")]
        public IActionResult Register(User user)
        {

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid registration data.");
                return View();
            }
            user.RegisterDate = DateTime.Now;
            user.IsAdmin = false;
            user.Email = user.Email?.Trim();
            user.Password = user.Password?.Trim();
            user.FullName = user.FullName?.Trim();
            user.RecoveryCode = 0;
            if (!ModelState.IsValid)
            {
                return View(user);
            }
            // Valid email check
            Regex regex = new Regex(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$");
            if (!regex.IsMatch(user.Email))
            {
                ModelState.AddModelError("Email", "Invalid email format.");
                return View(user);
            }
            // duplicate email check
            if (_context.Users.Any(u => u.Email == user.Email))
            {
                ModelState.AddModelError("Email", "Email is already in use.");
                return View(user);
            }
            // Validate Password
            if (string.IsNullOrWhiteSpace(user.Password))
            {
                ModelState.AddModelError("Password", "Password is required.");
                return View(user);
            }

            // Optional: Enforce password strength
            // Example: minimum 6 characters, at least one number and one letter
            Regex passwordRegex = new Regex(@"^(?=.*[A-Za-z])(?=.*\d).{6,}$");
            if (!passwordRegex.IsMatch(user.Password))
            {
                ModelState.AddModelError("Password", "Password must be at least 6 characters long and contain at least one letter and one number.");
                return View(user);
            }
            //------------
            _context.Users.Add(user);
            _context.SaveChanges();
            return RedirectToAction("Login");
        }



        [HttpGet("Login")]
        public IActionResult Login()
        {
            return View();
        }
        [HttpGet("RecoveryPassword")]
        public IActionResult RecoveryPassword()
        {
            return View();
        }

        [HttpPost("RecoveryPassword")]
        public IActionResult RecoveryPassword(RecoveryPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // ✅ Validate email format
            Regex regex = new Regex(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,})+)$");
            if (!regex.IsMatch(model.Email ?? ""))
            {
                ModelState.AddModelError("Email", "Invalid email format.");
                return View(model);
            }

            // ✅ Check if email exists
            var foundUser = _context.Users.FirstOrDefault(u => u.Email == model.Email.Trim());
            if (foundUser == null)
            {
                ModelState.AddModelError("Email", "Email does not exist.");
                return View(model);
            }

            // ✅ Generate 6-digit recovery code
            foundUser.RecoveryCode = new Random().Next(100000, 999999);
            _context.Users.Update(foundUser);
            _context.SaveChanges();

            try
            {
                // ✅ Prepare email
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("shafiulislam.sa@gmail.com", "OnlineShop");
                mail.To.Add(foundUser.Email);
                mail.Subject = "Password Recovery";
                mail.Body = $"Hello {foundUser.FullName},\n\nYour password recovery code is: {foundUser.RecoveryCode}\n\nRegards,\nOnlineShop Team";

                // ✅ Send email via Gmail SMTP
                using (var smtpClient = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtpClient.Credentials = new NetworkCredential("shafiulislam.sa@gmail.com", "your-app-password-here"); // Use App Password
                    smtpClient.EnableSsl = true;
                    smtpClient.Send(mail);
                }
            }
            catch (Exception ex)
            {
                // Show error if email sending fails
                ModelState.AddModelError("", $"Email sending failed: {ex.Message}");
                return View(model);
            }

            // ✅ Redirect to Reset Password page
            return Redirect("/Account/ResetPassword?email=" + foundUser.Email);
        }



        [HttpPost("Login")]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Check user credentials (this is just a placeholder, implement your own logic)
            var user = _context.Users.FirstOrDefault(u => u.Email == model.Email && u.Password == model.Password);
            if (user == null)
            {
                ModelState.AddModelError("", "Invalid email or password.");
                return View(model);
            }
            //Create Claim for Authorization
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Role, user.IsAdmin ? "Admin" : "User")
            };
            if (user.IsAdmin)
            {
                claims.Add(new Claim(ClaimTypes.Role, "Admin"));
            }
            else
            {
                claims.Add(new Claim(ClaimTypes.Role, "User"));
            }
            //create an identity base on the claim
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            //create a principle base on the identity
            var principal = new ClaimsPrincipal(identity);
            //sign in the user with the crated principle
            HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);


            // If login is successful, redirect to the home page or dashboard

            return Redirect("/");
        }

        [Authorize]
        [HttpGet("Logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}