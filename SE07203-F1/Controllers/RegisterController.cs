using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SE07203_F1.Data;
using SE07203_F1.Models;

namespace SE07203_F1.Controllers
{
    public class RegisterController : Controller
    {
        readonly ApplicationDbContext _context;

        public RegisterController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.IsError = false;
            ViewBag.Roles = _context.Roles.ToList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> RegisterAccount(string Username, string Fullname, string Password, int RoleId)
        {
            ViewBag.Roles = _context.Roles.ToList();
            ViewBag.IsError = false;

            // ❗ Kiểm tra trống dữ liệu
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                ViewBag.IsError = true;
                ViewBag.Error = "Username và Password không được để trống.";
                return View("Index");
            }

            // ❗ Kiểm tra username trùng
            bool usernameExists = await _context.Accounts.AnyAsync(a => a.Username == Username);
            if (usernameExists)
            {
                ViewBag.IsError = true;
                ViewBag.Error = "Username đã tồn tại, vui lòng chọn username khác.";
                return View("Index");
            }

            // ❗ Kiểm tra độ mạnh của mật khẩu
            if (Password.Length < 6)
            {
                ViewBag.IsError = true;
                ViewBag.Error = "Password phải có ít nhất 6 ký tự.";
                return View("Index");
            }


            if (!Password.Any(char.IsDigit) || !Password.Any(char.IsLetter))
            {
                ViewBag.IsError = true;
                ViewBag.Error = "Password phải chứa ít nhất 1 chữ cái và 1 số.";
                return View("Index");
            }

            try
            {
                Account account = new Account
                {
                    Username = Username,
                    Fullname = Fullname,
                    Password = Password,
                    RoleId = RoleId
                };

                _context.Accounts.Add(account);
                await _context.SaveChangesAsync();

                ViewBag.Success = true;
                ViewBag.Error = "";
                return View("Index");
            }
            catch (Exception ex)
            {
                ViewBag.IsError = true;
                ViewBag.Error = ex.InnerException?.Message ?? ex.Message;
                return View("Index");
            }
        }
    }
}
