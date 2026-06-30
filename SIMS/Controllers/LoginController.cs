using Microsoft.AspNetCore.Mvc;
using SIMS.Models;

namespace SIMS.Controllers
{
    public class LoginController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View(); // tra ve 1 giao dien
        }
        [HttpPost]
        public IActionResult Index(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                // khong co loi gi
                string username = model.Username.ToString().Trim();
                string password = model.Password.ToString().Trim();
                if (username.Equals("test") && password.Equals("12345"))
                {
                    // chuyen vao DashboardController
                    return RedirectToAction("Index", "Dashboard");
                }
                ViewData["InvalidAccount"] = "Username or Password invalid";
            }

            return View(model);
        }

    }
}
