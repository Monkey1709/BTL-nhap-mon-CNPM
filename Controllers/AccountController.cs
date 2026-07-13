using Microsoft.AspNetCore.Mvc;
using ChazhiduWMS.Models;

namespace ChazhiduWMS.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // TODO: bạn backend sẽ thay đoạn này bằng logic xác thực thật
            return View(model);
        }

        [HttpPost]
        public IActionResult Logout()
        {
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public IActionResult Profile()
        {
            return View();
        }
    }
}