using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ChazhiduWMS.Data;
using ChazhiduWMS.Models;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace ChazhiduWMS.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly AppDbContext _db;

        public AccountController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            return View(new LoginViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var passwordHash = HashPasswordSha256(model.Password);
            var username = model.Username.Trim();

            var user = await _db.NguoiDungs.AsNoTracking().SingleOrDefaultAsync(u =>
                u.TenDangNhap == username &&
                u.MatKhauMaHoa == passwordHash &&
                u.DangHoatDong);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Tên đăng nhập hoặc mật khẩu không đúng");
                return View(model);
            }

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
            if (!int.TryParse(userIdStr, out var userId))
            {
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                return RedirectToAction(nameof(Login));
            }

            var user = await _db.NguoiDungs.AsNoTracking()
                .SingleOrDefaultAsync(x => x.NguoiDungID == userId && x.DangHoatDong);
            if (user == null) return RedirectToAction(nameof(Login));

            ViewBag.User = user;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Profile(string? matKhauCu, string? matKhauMoi, string? xacNhanMatKhau)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            {
                return Challenge();
            }

            if (string.IsNullOrWhiteSpace(matKhauCu) || string.IsNullOrWhiteSpace(matKhauMoi))
            {
                TempData["Error"] = "Vui lòng nhập đầy đủ mật khẩu hiện tại và mật khẩu mới";
                return RedirectToAction(nameof(Profile));
            }

            if (matKhauMoi.Length < 8)
            {
                TempData["Error"] = "Mật khẩu mới phải có ít nhất 8 ký tự";
                return RedirectToAction(nameof(Profile));
            }

            if (!string.Equals(matKhauMoi, xacNhanMatKhau, StringComparison.Ordinal))
            {
                TempData["Error"] = "Xác nhận mật khẩu mới không khớp";
                return RedirectToAction(nameof(Profile));
            }

            var user = await _db.NguoiDungs.SingleOrDefaultAsync(x =>
                x.NguoiDungID == userId && x.DangHoatDong);

            if (user == null || !CryptographicOperations.FixedTimeEquals(
                    user.MatKhauMaHoa, HashPasswordSha256(matKhauCu)))
            {
                TempData["Error"] = "Mật khẩu hiện tại không đúng";
                return RedirectToAction(nameof(Profile));
            }

            user.MatKhauMaHoa = HashPasswordSha256(matKhauMoi);
            user.NgayCapNhat = DateTime.Now;
            await _db.SaveChangesAsync();

            TempData["Success"] = "Đổi mật khẩu thành công";
            return RedirectToAction(nameof(Profile));
        }

        private static byte[] HashPasswordSha256(string password)
        {
            var passwordBytes = Encoding.Unicode.GetBytes(password);
            return SHA256.HashData(passwordBytes);
        }
    }
}
