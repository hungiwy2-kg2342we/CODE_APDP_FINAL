// Thay thế toàn bộ nội dung Controllers/LoginController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SE07203_F1.Data;
using SE07203_F1.Models; // Cần thiết cho Account
using SE07203_F1.Services; // 💡 THÊM NAMESPACE CỦA STRATEGY & SINGLETON

namespace SE07203_F1.Controllers
{
    public class LoginController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LoginController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.Roles = _context.Roles.ToList(); // load roles cho dropdown
            ViewBag.ErrorMessage = string.Empty;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password, int roleId)
        {
            ViewBag.Roles = _context.Roles.ToList();

            var account = await _context.Accounts
                .Include(a => a.Role)
                .FirstOrDefaultAsync(a => a.Username == username && a.Password == password); // ⚠️ Cần BĂM MẬT KHẨU

            if (account == null)
            {
                // 💡 Ghi nhật ký lỗi (Dùng Singleton)
                SystemLogger.Instance.Log($"Login Failed: Username '{username}' not found or wrong password.", "ERROR");

                ViewBag.ErrorMessage = "Username or password is incorrect!";
                return View("Index");
            }

            // 💡 ÁP DỤNG STRATEGY PATTERN (Chọn chiến lược dựa trên RoleId)
            IAuthStrategy strategy;

            switch (roleId)
            {
                case 1: strategy = new AdminAuthStrategy(); break; // Chiến lược Admin
                case 2: strategy = new LecturerAuthStrategy(); break; // Chiến lược Giảng viên
                case 3: strategy = new StudentAuthStrategy(); break; // Chiến lược Sinh viên
                default:
                    ViewBag.ErrorMessage = "Invalid role selected.";
                    return View("Index");
            }

            var authContext = new AuthContext(strategy);

            if (!authContext.ExecuteAuthorization(account, roleId)) // ❗ THỰC THI KIỂM TRA
            {
                // 💡 Ghi nhật ký cảnh báo (Dùng Singleton)
                SystemLogger.Instance.Log($"Login Warning: Account '{username}' tried to login with incorrect RoleId {roleId}.", "WARNING");

                ViewBag.ErrorMessage = "Selected role does not match your account role!";
                return View("Index");
            }
            // ----------------------------------------

            // 💡 Ghi nhật ký thành công (Dùng Singleton)
            SystemLogger.Instance.Log($"Login Success: User '{username}' logged in as {account.Role?.Name}.", "SUCCESS");

            // Đăng nhập thành công và lưu Session (Giữ nguyên logic cũ, đã FIX lỗi)
            HttpContext.Session.SetString("username", account.Username);
            HttpContext.Session.SetString("fullname", account.Fullname);
            HttpContext.Session.SetInt32("id", account.Id);
            HttpContext.Session.SetString("AccountId", account.Id.ToString());
            HttpContext.Session.SetString("role", account.Role?.Name ?? "Student");

            return RedirectToAction("Index", "Home");
        }
    }
}