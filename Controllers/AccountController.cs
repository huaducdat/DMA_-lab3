using JwtMvcDemo.Services;
using JwtMvcDemo.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtMvcDemo.Controllers;

public class AccountController : Controller
{
    private readonly IAuthService _authService;
    private readonly IConfiguration _configuration;

    public AccountController(
        IAuthService authService,
        IConfiguration configuration)
    {
        _authService = authService;
        _configuration = configuration;
    }

    // GET: Account/Register
    [HttpGet]
    [AllowAnonymous]
    public IActionResult Register()
    {
        return View();
    }

    // POST: Account/Register
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(
        RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        bool success = await _authService.RegisterAsync(
            model.FullName,
            model.Email,
            model.Password
        );

        if (!success)
        {
            ModelState.AddModelError(
                string.Empty,
                "Email đã được sử dụng");

            return View(model);
        }

        TempData["Success"] = "Đăng ký thành công!";

        return RedirectToAction("Login");
    }

    // GET: Account/Login
    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        return View();
    }

    // POST: Account/Login
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(
        LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var token = await _authService.LoginAsync(
            model.Email,
            model.Password
        );

        if (token == null)
        {
            ModelState.AddModelError(
                string.Empty,
                "Email hoặc mật khẩu không chính xác");

            return View(model);
        }

        var expiryMinutes = _configuration
            .GetValue<int>("Jwt:ExpiryMinutes");

        Response.Cookies.Append(
            "jwt_token",
            token,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Path = "/",
                Expires = DateTimeOffset.UtcNow
                    .AddMinutes(expiryMinutes)
            });

        return RedirectToAction("Index", "Home");
    }

    // POST: Account/Logout
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        Response.Cookies.Delete(
            "jwt_token",
            new CookieOptions
            {
                Path = "/",
                Secure = true,
                HttpOnly = true,
                SameSite = SameSiteMode.Strict
            });

        return RedirectToAction("Login");
    }
}