using FYP.API.Models.DTO;
using Microsoft.AspNetCore.Mvc;

namespace FYP.MVC.Controllers
{
    public class UserController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public UserController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginUserDto userDto)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.PostAsJsonAsync("https://localhost:7145/Auth/Login", userDto);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Invalid credentials";
                return View("Login");
            }

            var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();

            // Store token in session or cookie
            HttpContext.Session.SetString("JWToken", result.Token);
            HttpContext.Session.SetString("UserRole", result.Role);

            // Redirect based on role
            switch (result.Role)
            {
                case "Admin":
                    return RedirectToAction("Dashboard", "Admin");
                case "Coordinator":
                    return RedirectToAction("Dashboard", "Coordinator");
                case "Teacher":
                    return RedirectToAction("Dashboard", "Teacher");
                case "Student":
                    return RedirectToAction("Dashboard", "Student");
                default:
                    return RedirectToAction("Login", "User");
            }
        }

        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "User");
        }
    }
}
