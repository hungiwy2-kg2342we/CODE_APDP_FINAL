using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SE07203_F1.Data;
using SE07203_F1.Models;

namespace SE07203_F1.Controllers
{
    public class EnrollmentController : Controller
    {
        private readonly ApplicationDbContext _context;
        public EnrollmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // --- 1. Danh sách Đăng ký Học (Khôi phục logic cũ, không lọc Status) ---
        public async Task<IActionResult> Index()
        {
            var role = HttpContext.Session.GetString("role");
            if (role != "Admin" && role != "Lecturer" && role != "Student")
                return Forbid();

            // Truy vấn và load dữ liệu đầy đủ
            var enrollments = await _context.Enrollments
                                .Include(e => e.Student)
                                .Include(e => e.ClassSection)
                                .ThenInclude(cs => cs.Course)
                                .ToListAsync();
            return View(enrollments);
        }

        // --- 2. Tạo Đăng ký Học (GET) ---
        public IActionResult Create()
        {
            var role = HttpContext.Session.GetString("role");
            if (role != "Admin" && role != "Student")
                return Forbid();

            ViewBag.Students = _context.Students.ToList();
            ViewBag.ClassSections = _context.ClassSections
                                    .Include(cs => cs.Course)
                                    .Include(cs => cs.Lecturer)
                                    .ToList();
            return View();
        }

        // --- 3. Tạo Đăng ký Học (POST) ---
        [HttpPost]
        public IActionResult Create(Enrollment enrollment)
        {
            var role = HttpContext.Session.GetString("role");
            if (role != "Admin" && role != "Student")
                return Forbid();

            _context.Enrollments.Add(enrollment);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // --- 4. Khôi phục các Actions khác (Ví dụ: Delete) ---
        // Nếu bạn có các Action Delete/Details/Edit trong phiên bản cũ, bạn có thể thêm lại chúng ở đây.
    }
}