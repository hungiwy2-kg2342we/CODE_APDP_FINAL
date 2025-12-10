using Microsoft.AspNetCore.Http; // Bổ sung để dùng HttpContext.Session.GetString
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SE07203_F1.Data;
using SE07203_F1.Models; // Namespace này hiện chứa cả Account và ProfileViewModel

public class ProfileController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProfileController(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Lấy ID người dùng hiện tại từ Session. Trả về 0 nếu không tìm thấy.
    /// </summary>
    private int GetCurrentAccountId()
    {
        // Phải đảm bảo key "AccountId" khớp với key được lưu trong LoginController
        var accountIdString = HttpContext.Session.GetString("AccountId");
        if (int.TryParse(accountIdString, out int accountId))
        {
            return accountId;
        }
        return 0; // Trả về 0 (không hợp lệ) nếu Session không tồn tại hoặc không phải số nguyên.
    }

    // GET: /Profile/Index (Hiển thị chi tiết Profile)
    public async Task<IActionResult> Index()
    {
        var accountId = GetCurrentAccountId();

        // ⭐ BẢO MẬT: Chuyển hướng về trang đăng nhập nếu Session không hợp lệ
        if (accountId == 0)
        {
            return RedirectToAction("Index", "Login");
        }

        // 1. Lấy Account và Profile từ DB
        var account = await _context.Accounts
                                    .Include(a => a.UserProfile) // Load thông tin Profile (nhờ Navigation Property)
                                    .FirstOrDefaultAsync(a => a.Id == accountId);

        if (account == null)
        {
            return NotFound("Không tìm thấy tài khoản trong hệ thống.");
        }

        // 2. Tạo ViewModel để truyền ra View
        // Sử dụng ProfileViewModel từ namespace SE07203_F1.Models
        var model = new ProfileViewModel
        {
            AccountId = account.Id,
            Username = account.Username,
            FullName = account.Fullname,

            // Lấy dữ liệu từ UserProfile, nếu UserProfile là null thì dùng null
            DateOfBirth = account.UserProfile?.DateOfBirth,
            Gender = account.UserProfile?.Gender,
            PhoneNumber = account.UserProfile?.PhoneNumber,
            AddressLine1 = account.UserProfile?.AddressLine1,
            City = account.UserProfile?.City,
            Country = account.UserProfile?.Country
        };

        return View(model);
    }

    // GET: /Profile/Edit (Hiển thị form chỉnh sửa Profile)
    public async Task<IActionResult> Edit()
    {
        var accountId = GetCurrentAccountId();

        // ⭐ BẢO MẬT: Chuyển hướng về trang đăng nhập nếu Session không hợp lệ
        if (accountId == 0)
        {
            return RedirectToAction("Index", "Login");
        }

        var account = await _context.Accounts
                                    .Include(a => a.UserProfile)
                                    .FirstOrDefaultAsync(a => a.Id == accountId);

        if (account == null) return NotFound();

        var model = new ProfileViewModel
        {
            AccountId = account.Id,
            Username = account.Username,
            FullName = account.Fullname,
            DateOfBirth = account.UserProfile?.DateOfBirth,
            Gender = account.UserProfile?.Gender,
            PhoneNumber = account.UserProfile?.PhoneNumber,
            AddressLine1 = account.UserProfile?.AddressLine1,
            City = account.UserProfile?.City,
            Country = account.UserProfile?.Country
        };

        return View(model);
    }

    // POST: /Profile/Edit (Xử lý lưu dữ liệu Profile)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProfileViewModel model)
    {
        if (GetCurrentAccountId() == 0)
        {
            return RedirectToAction("Index", "Login");
        }

        // Lấy lại Account từ DB để đảm bảo tính toàn vẹn và lấy lại các trường chỉ đọc
        var account = await _context.Accounts.FirstOrDefaultAsync(a => a.Id == model.AccountId);
        if (account == null)
        {
            return NotFound("Tài khoản không tồn tại.");
        }

        // Gán lại FullName và Username để tránh mất dữ liệu trên View nếu ModelState.IsValid là false
        model.FullName = account.Fullname;
        model.Username = account.Username;

        if (ModelState.IsValid)
        {
            // Tìm profile hiện tại
            var userProfile = await _context.UserProfiles
                                            .FirstOrDefaultAsync(p => p.AccountId == model.AccountId);

            if (userProfile == null)
            {
                // Nếu chưa có profile, tạo mới
                userProfile = new UserProfile
                {
                    AccountId = model.AccountId
                };
                _context.UserProfiles.Add(userProfile);
            }

            // Cập nhật thông tin profile
            userProfile.DateOfBirth = model.DateOfBirth;
            userProfile.Gender = model.Gender;
            userProfile.PhoneNumber = model.PhoneNumber;
            userProfile.AddressLine1 = model.AddressLine1;
            userProfile.City = model.City;
            userProfile.Country = model.Country;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Profile đã được cập nhật thành công.";
            return RedirectToAction(nameof(Index));
        }

        // Nếu model không hợp lệ, trả lại form với dữ liệu đã nhập
        return View(model);
    }
}