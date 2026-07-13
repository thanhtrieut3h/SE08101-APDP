using Microsoft.AspNetCore.Mvc;
using SIMS.Interfaces;
using SIMS.Models;

namespace SIMS.Controllers
{
    public class LoginController : Controller
    {
        private readonly IUserService userService;
        public LoginController(IUserService service)
        {
            userService = service;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(); // tra ve 1 giao dien
        }
        [HttpPost]
        public async Task<IActionResult> Index(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                // khong co loi gi
                string username = model.Username.ToString().Trim();
                string password = model.Password.ToString().Trim();
                var user = await userService.LoginUserAsync(username, password);
                if (user != null)
                {
                    // chuyen vao DashboardController
                    return RedirectToAction("Index", "Dashboard");
                }
                ViewData["InvalidAccount"] = "Username or Password invalid";
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            return RedirectToAction("Index", "Login");
        }
    }
}
