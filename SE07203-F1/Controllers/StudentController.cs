// Thay thế toàn bộ nội dung Controllers/StudentController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SE07203_F1.Data; // 💡 CẦN REPOSITORY INTERFACE
using SE07203_F1.Models;
using System.Linq;

namespace SE07203_F1.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IRepository<Student> _studentRepository; // 💡 KHAI BÁO REPOSITORY

        // 💡 CONSTRUCTOR NHẬN CẢ DBCONTEXT VÀ REPOSITORY
        public StudentController(ApplicationDbContext context, IRepository<Student> studentRepository)
        {
            _context = context;
            _studentRepository = studentRepository; // 💡 Nhận Repository qua DI
        }

        // 💡 Index: Dùng Repository để lấy dữ liệu
        public async Task<IActionResult> Index(string searchString)
        {
            var role = HttpContext.Session.GetString("role");
            if (role != "Admin" && role != "Lecturer")
                return Forbid();

            // 💡 LẤY DỮ LIỆU TỪ REPOSITORY (Đã bao gồm Include Account & Department)
            var students = await _studentRepository.GetAllAsync();
            var studentsQuery = students.AsQueryable();

            // --- LOGIC TIM KIEM BỔ SUNG ---
            if (!string.IsNullOrEmpty(searchString))
            {
                searchString = searchString.ToLower();
                studentsQuery = studentsQuery.Where(s => s.Fullname.ToLower().Contains(searchString)
                                                        || s.Account.Username.ToLower().Contains(searchString)
                                                        || s.Department.Name.ToLower().Contains(searchString));
                ViewData["CurrentFilter"] = searchString;
            }

            return View(await studentsQuery.ToListAsync());
        }

        // 💡 Details: Dùng Repository
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var student = await _studentRepository.GetByIdAsync(id.Value); // 💡 DÙNG REPOSITORY GET

            if (student == null) return NotFound();
            return View(student);
        }

        // GET: /Student/Create (Giữ nguyên logic load Dropdown)
        public IActionResult Create()
        {
            var role = HttpContext.Session.GetString("role");
            if (role != "Admin") return Forbid();

            // Vẫn dùng _context để lấy danh sách Account/Department cho Dropdown
            ViewBag.Accounts = new SelectList(_context.Accounts.Where(a => !_context.Students.Any(s => s.AccountId == a.Id)), "Id", "Username");
            ViewBag.Departments = new SelectList(_context.Departments, "Id", "Name");

            return View();
        }

        // 💡 Create (POST): Dùng Repository
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Fullname,AccountId,DepartmentId,DateOfBirth,PhoneNumber,Address,Email")] Student student)
        {
            var role = HttpContext.Session.GetString("role");
            if (role != "Admin") return Forbid();

            // Loại bỏ lỗi Model Validation cho Navigation Properties (FIX LỖI CŨ)
            ModelState.Remove("Account");
            ModelState.Remove("Department");

            if (ModelState.IsValid)
            {
                await _studentRepository.AddAsync(student); // 💡 DÙNG REPOSITORY ADD
                await _studentRepository.SaveAsync();       // 💡 DÙNG REPOSITORY SAVE
                return RedirectToAction(nameof(Index));
            }

            // Load lại dropdown nếu lỗi
            ViewBag.Accounts = new SelectList(_context.Accounts.Where(a => !_context.Students.Any(s => s.AccountId == a.Id)), "Id", "Username", student.AccountId);
            ViewBag.Departments = new SelectList(_context.Departments, "Id", "Name", student.DepartmentId);
            return View(student);
        }

        // 💡 Edit (GET): Dùng Repository
        public async Task<IActionResult> Edit(int id)
        {
            var role = HttpContext.Session.GetString("role");
            if (role != "Admin") return Forbid();

            var student = await _studentRepository.GetByIdAsync(id); // 💡 DÙNG REPOSITORY GET
            if (student == null) return NotFound();

            // Load lại ViewBag cho Dropdown (cần dùng _context)
            ViewBag.Accounts = new SelectList(_context.Accounts
                .Where(a => !_context.Students.Any(s => s.AccountId == a.Id) || a.Id == student.AccountId),
                "Id", "Username", student.AccountId);
            ViewBag.Departments = new SelectList(_context.Departments, "Id", "Name", student.DepartmentId);

            return View(student);
        }

        // 💡 Edit (POST): Dùng Repository
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Fullname,AccountId,DepartmentId,DateOfBirth,PhoneNumber,Address,Email")] Student student)
        {
            if (id != student.Id) return NotFound();

            var role = HttpContext.Session.GetString("role");
            if (role != "Admin") return Forbid();

            if (ModelState.IsValid)
            {
                try
                {
                    _studentRepository.Update(student); // 💡 DÙNG REPOSITORY UPDATE
                    await _studentRepository.SaveAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Students.Any(e => e.Id == student.Id)) return NotFound();
                    else throw;
                }
            }

            // Load lại ViewBag nếu lỗi
            ViewBag.Accounts = new SelectList(_context.Accounts.Where(a => !_context.Students.Any(s => s.AccountId == a.Id) || a.Id == student.AccountId), "Id", "Username", student.AccountId);
            ViewBag.Departments = new SelectList(_context.Departments, "Id", "Name", student.DepartmentId);
            return View(student);
        }

        // 💡 DeleteConfirmed: Dùng Repository
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var role = HttpContext.Session.GetString("role");
            if (role != "Admin") return Forbid();

            var student = await _studentRepository.GetByIdAsync(id); // 💡 DÙNG REPOSITORY GET
            if (student != null)
            {
                _studentRepository.Delete(student); // 💡 DÙNG REPOSITORY DELETE
                await _studentRepository.SaveAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}