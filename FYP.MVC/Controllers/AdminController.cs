using FYP.API.Models.DTO;
using FYP.API.Models.Entities;
using FYP.MVC.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;

namespace FYP.MVC.Controllers
{
    public class AdminController : Controller
    {
        public void AdminAuthenticator()
        {
            var token = HttpContext.Session.GetString("JWToken");
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        HttpClient http = new();
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var username = GetUsernameFromJwt(HttpContext);
            ViewBag.UserName = username;
            base.OnActionExecuting(context);
        }
        public IActionResult Dashboard()
        {
            AdminAuthenticator();
            return View();
        }

        private string GetUsernameFromJwt(HttpContext httpContext)
        {
            var token = httpContext.Session.GetString("JWToken");
            if (string.IsNullOrEmpty(token)) return null;

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);
            var usernameClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name);
            return usernameClaim?.Value;
        }
        [HttpGet]
        public async Task<IActionResult> ViewDeparments()
        {
            AdminAuthenticator();
            try
            {

                var response = await http.GetFromJsonAsync<List<Department>>("https://localhost:7145/Admin/ViewDepartments");

                var department = response ?? new List<Department>();

                return View(department);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Unauthorized access! Please login again." + ex.Message;
                return RedirectToAction("Login", "User");
            }



        }

        public IActionResult AddDepartments()
        {
            return View();
        }
        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> AddDepartments(DepartmentDto departmentDto)
        {
            try
            {
                var token = HttpContext.Session.GetString("JWToken");
                http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var response = await http.PostAsJsonAsync("https://localhost:7145/Admin/CreateDepartment", departmentDto);
                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Department Created Successfully";
                    return RedirectToAction("AddDepartments", "Admin");
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    TempData["Error"] = error;
                    return RedirectToAction("AddDepartments", "Admin");
                }
            }
            catch (Exception ex)
            {
                TempData["Exception"] = "An error Occured" + ex.Message;
                return RedirectToAction("AddDepartments", "Admin");
            }

        }

        public IActionResult RegisterCoordinator()
        {
            return View();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> RegisterCoordinator(UserDto userDto)
        {
            var token = HttpContext.Session.GetString("JWToken");
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            try
            {
                var response = await http.PostAsJsonAsync("https://localhost:7145/Auth/RegisterCoordinator", userDto);
                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Coordinator Registered Successfully.";
                    return RedirectToAction("RegisterCoordinator", "Admin");
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    TempData["Error"] = error;
                    return RedirectToAction("RegisterCoordinator", "Admin");
                }
            }
            catch (Exception ex)
            {
                TempData["Exception"] = "An error Occured : " + ex.Message;
                return RedirectToAction("RegisterCoordinator", "Admin");
            }
        }

        [HttpGet]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> ViewUsers()
        {
            var token = HttpContext.Session.GetString("JWToken");
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            try
            {
                var response = await http.GetFromJsonAsync<List<User>>("https://localhost:7145/Auth/ViewUsers");
                var users = response ?? new List<User>();
                return View(users);
            }
            catch (Exception ex)
            {
                TempData["Exception"] = "Error is : " + ex.Message;
                return RedirectToAction("Dashboard", "Admin");
            }
        }
        [HttpGet]
        public async Task<IActionResult> AddCoordinators()
        {
            AdminAuthenticator();
            var response = await http.GetFromJsonAsync<CoordinatorDropDownDto>("https://localhost:7145/Admin/GetCoordinatorDropdowns");
            if (response is not null)
            {

                ViewBag.department = new SelectList(response.departments, "DepartmentId", "DepartmentName");
                ViewBag.Qualification = new SelectList(response.qualification);
                ViewBag.Province = new SelectList(response.province);
                ViewBag.User = new SelectList(response.CoordinatorUserDTOs ?? new List<CoordinatorUserDTO>(), "userId", "userName");
            }
            else
            {
                ViewBag.department = new SelectList(new List<SelectListItem>());
            }

            return View();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> AddCoordinators(CoordinatorDto dto)
        {
            AdminAuthenticator();
            if (!ModelState.IsValid)
            {


                return View(dto);
            }
            try
            {
                var response = await http.PostAsJsonAsync("https://localhost:7145/Admin/AddCoordinator", dto);
                if (response.IsSuccessStatusCode)
                {
                    var successMessage = await response.Content.ReadAsStringAsync();
                    TempData["Success"] = successMessage;
                    return RedirectToAction("AddCoordinator", "Admin");
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    TempData["Error"] = error;
                    return RedirectToAction("AddCoordinator", "Admin");
                }
            }
            catch (Exception ex)
            {
                TempData["Exception"] = "Error : " + ex.Message;
                return RedirectToAction("AddCoordinator", "Admin");
            }
        }

    }
}
