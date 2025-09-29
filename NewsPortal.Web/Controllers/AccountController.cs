using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using NewsPortal.Infrastructure.Repositories.UserRepository;
using Microsoft.Extensions.Localization;


namespace NewsPortal.Web.Controllers
{
    public class AccountController(IUserRepository userRepository, IStringLocalizer<SharedResource> stringLocalizer) : Controller
    {
        private readonly IUserRepository _userRepository = userRepository;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer = stringLocalizer;

        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "AdminNews");
            }

            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            var user = await _userRepository.GetByEmailAsync(email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            {
                ModelState.AddModelError(string.Empty, _stringLocalizer["InvalidLogin"]);
                return View();
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, user.Email),
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Role, "Admin")
            };

            var identity = new ClaimsIdentity(claims, "AdminCookie");
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync("AdminCookie", principal);

            return RedirectToAction("Index", "AdminNews");
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("AdminCookie");
            return RedirectToAction("Login");
        }

        public IActionResult AccessDenied() => View();
    }
}
