using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using ChazhiduWMS.Data;
using ChazhiduWMS.Models;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace ChazhiduWMS.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _db;

        public AccountController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            return View(new LoginViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Hash mật khẩu bằng SHA2_256 giống SQL: HASHBYTES('SHA2_256', N'...')
            var passwordHash = HashPasswordSha256(model.Password);

            var user = await _db.NguoiDungs.FirstOrDefaultAsync(u =>
                u.TenDangNhap == model.Username &&
                u.MatKhauMaHoa == passwordHash &&
                u.DangHoatDong);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Tên đăng nhập hoặc mật khẩu không đúng");
                return View(model);
            }

            // Tạo claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.NguoiDungID.ToString()),
                new Claim(ClaimTypes.Name, user.TenDangNhap),
                new Claim("FullName", user.HoTen),
                new Claim(ClaimTypes.Role, user.VaiTro)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = model.RememberMe,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
                });

            // Lưu session
            HttpContext.Session.SetInt32("NguoiDungID", user.NguoiDungID);
            HttpContext.Session.SetString("HoTen", user.HoTen);
            HttpContext.Session.SetString("VaiTro", user.VaiTro);

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdStr)) return RedirectToAction(nameof(Login));

            var userId = int.Parse(userIdStr);
            var user = await _db.NguoiDungs.FindAsync(userId);
            if (user == null) return RedirectToAction(nameof(Login));

            ViewBag.User = user;
            return View();
        }

        /// <summary>
        /// Hash password bằng SHA2_256 tương thích HASHBYTES('SHA2_256', N'...') của SQL Server.
        /// SQL Server dùng encoding Unicode (UTF-16 LE) cho NVARCHAR.
        /// </summary>
        private static byte[] HashPasswordSha256(string password)
        {
            // SQL Server HASHBYTES('SHA2_256', N'...') dùng UTF-16 LE encoding
            byte[] passwordBytes = Encoding.Unicode.GetBytes(password);
            return SHA256.HashData(passwordBytes);
        }
    }
}