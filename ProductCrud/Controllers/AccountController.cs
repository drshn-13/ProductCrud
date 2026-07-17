using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductCrud.Models;
using System.Security.Claims;

namespace ProductCrud.Controllers
{
    [AllowAnonymous]
    public class AccountController : Controller
    {
        private readonly Data.ApplicationDbContext _context;

        public AccountController(Data.ApplicationDbContext context)
        {
            _context = context;
        }
        public ActionResult Registration()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Registration(UserRoleDTO model)
        {
            Users user = new Users
            {
                UserName = model.UserName,
                UserEmail = model.UserEmail,
                Passwords = model.Passwords
            };
            _context.users.Add(user);
            _context.SaveChanges();
            Roles role = new Roles
            {
                UserID = user.UserID,
                RolesOFUser = model.RolesOFUser
            };
            _context.Role.Add(role);
            _context.SaveChanges();

            return Json(new
            {
                success = true,
                message = "succesfully reg"
            });
        }
        public IActionResult login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> login(UserRoleDTO model)
        {
            var data = await (from Users in _context.users
                              join Roles in _context.Role
                              on Users.UserID equals Roles.UserID
                              where (Users.UserEmail == model.UserEmail && Users.Passwords == model.Passwords)
                              select new UserRoleDTO
                              {
                                  UserID = Users.UserID,
                                  UserEmail = Users.UserEmail,
                                  Passwords = Users.Passwords,
                                  UserName = Users.UserName,
                                  RolesOFUser = Roles.RolesOFUser
                              }).FirstOrDefaultAsync();

            if (data != null)
            {
                var claims = new List<Claim>
                {     new Claim(ClaimTypes.Name, data.UserName),
                      //new Claim(ClaimTypes.Email, data2.UserEmail),
                      new Claim(ClaimTypes.Role, data.RolesOFUser),
                };
                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                return RedirectToAction("list", "Product");
            }

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            try
            {
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                return RedirectToAction("Login", "Account");
            }
            catch (Exception ex)
            {

                throw;
            }
            
        }
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
//changes we can make static dropdown to make dynamic cuz how mnay role u should add ?
//change table tf is common sense that role table has id in user table so most of the 