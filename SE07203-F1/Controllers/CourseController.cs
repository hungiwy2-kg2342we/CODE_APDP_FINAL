using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering; // Cần dùng cái này cho Dropdown
using Microsoft.EntityFrameworkCore;      // Cần dùng cái này cho Include
using SE07203_F1.Data;
using SE07203_F1.Models;

namespace SE07203_F1.Controllers
{
    public class CourseController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CourseController(ApplicationDbContext context)
        {
            _context = context;
        }

        // --- 1. Danh sách Môn học ---
        public IActionResult Index()
        {
            var role = HttpContext.Session.GetString("role");
            if (role != "Admin" && role != "Lecturer" && role != "Student")
                return Forbid();

            // Load thêm Department để hiển thị tên ngành
            var courses = _context.Courses.Include(c => c.Department).ToList();
            return View(courses);
        }

        // --- 2. Tạo Môn học Mới (GET) ---
        public IActionResult Create()
        {
            var role = HttpContext.Session.GetString("role");
            if (role != "Admin") return Forbid();

            // Lấy danh sách Ngành đưa vào Dropdown
            ViewData["DepartmentId"] = new SelectList(_context.Departments, "Id", "Name");
            return View();
        }

        // --- 3. Lưu Môn học Mới (POST) ---
        [HttpPost]
        public IActionResult Create(Course course)
        {
            var role = HttpContext.Session.GetString("role");
            if (role != "Admin") return Forbid();

            try
            {
                _context.Courses.Add(course);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                // Nếu lỗi thì load lại Dropdown để không bị trắng trang
                ViewData["DepartmentId"] = new SelectList(_context.Departments, "Id", "Name", course.DepartmentId);
                return View(course);
            }
        }

        // ============================================================
        // PHẦN CODE BỔ SUNG: SỬA (EDIT) VÀ XÓA (DELETE)
        // ============================================================

        // --- 4. Sửa Môn học (GET) ---
        public async Task<IActionResult> Edit(int? id)
        {
            var role = HttpContext.Session.GetString("role");
            if (role != "Admin") return Forbid();

            if (id == null) return NotFound();

            var course = await _context.Courses.FindAsync(id);
            if (course == null) return NotFound();

            // Load danh sách Ngành, chọn sẵn ngành hiện tại
            ViewData["DepartmentId"] = new SelectList(_context.Departments, "Id", "Name", course.DepartmentId);
            return View(course);
        }

        // --- 5. Lưu Sửa đổi (POST) ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Course course)
        {
            var role = HttpContext.Session.GetString("role");
            if (role != "Admin") return Forbid();

            if (id != course.Id) return NotFound();

            try
            {
                _context.Update(course);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Courses.Any(e => e.Id == course.Id)) return NotFound();
                else throw;
            }
            catch
            {
                // Load lại dropdown nếu lỗi
                ViewData["DepartmentId"] = new SelectList(_context.Departments, "Id", "Name", course.DepartmentId);
                return View(course);
            }
        }

        // --- 6. Trang Xác nhận Xóa (GET) ---
        public async Task<IActionResult> Delete(int? id)
        {
            var role = HttpContext.Session.GetString("role");
            if (role != "Admin") return Forbid();

            if (id == null) return NotFound();

            var course = await _context.Courses
                .Include(c => c.Department) // Hiện tên ngành để xác nhận cho chắc
                .FirstOrDefaultAsync(m => m.Id == id);

            if (course == null) return NotFound();

            return View(course);
        }

        // --- 7. Thực hiện Xóa (POST) ---
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var role = HttpContext.Session.GetString("role");
            if (role != "Admin") return Forbid();

            var course = await _context.Courses.FindAsync(id);
            if (course != null)
            {
                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}