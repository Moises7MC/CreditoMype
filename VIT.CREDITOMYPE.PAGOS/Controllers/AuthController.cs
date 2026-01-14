using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VIT.CREDITOMYPE.PAGOS.WEB.Models;
using VIT.CREDITOMYPE.PAGOS.WEB.Services;

namespace VIT.CREDITOMYPE.PAGOS.WEB.Controllers
{
    [AllowAnonymous]
    public class AuthController : Controller
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();

        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var token = await _authService.LoginAsync(model);

            if (string.IsNullOrEmpty(token))
            {
                ModelState.AddModelError("", "Credenciales incorrectas");
                return View(model);
            }

            Response.Cookies.Append("jwt", token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict
            });

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            Response.Cookies.Delete("jwt");
            return RedirectToAction("Login");
        }
    }
}