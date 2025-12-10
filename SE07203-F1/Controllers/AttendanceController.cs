// Thay thế toàn bộ nội dung Controllers/AttendanceController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SE07203_F1.Data;
using SE07203_F1.Models;

namespace SE07203_F1.Controllers
{
    public class AttendanceController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AttendanceController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Bước 1: Danh sách lớp của Giảng viên
        public IActionResult Index()
        {
            var role = HttpContext.Session.GetString("role");
            if (role != "Lecturer" && role != "Admin") return RedirectToAction("Index", "Home");

            var accountId = HttpContext.Session.GetInt32("id");

            var query = _context.ClassSections
                .Include(c => c.Course)
                .Include(c => c.Lecturer)
                .AsQueryable();

            if (role == "Lecturer")
            {
                var lecturer = _context.Lecturers.FirstOrDefault(l => l.AccountId == accountId);
                if (lecturer != null)
                {
                    query = query.Where(c => c.LecturerId == lecturer.Id);
                }
            }

            return View(query.ToList());
        }

        // Bước 2: Danh sách các buổi học (Sessions) của lớp đó
        public IActionResult ListSessions(int classId)
        {
            try
            {
                var sessions = _context.ClassSessions
                    .Where(s => s.ClassSectionId == classId)
                    .OrderBy(s => s.Date)
                    .ToList();

                ViewBag.ClassId = classId;
                return View(sessions);
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                ViewBag.Error = "Lỗi Database: " + ex.Message;
                return View(new List<ClassSession>());
            }
        }

        // Sinh viên xem lịch sử điểm danh của mình trong 1 lớp (Giữ nguyên)
        public async Task<IActionResult> StudentHistory(int classId)
        {
            var role = HttpContext.Session.GetString("role");
            var userId = HttpContext.Session.GetInt32("id");

            if (role != "Student" || userId == null) return RedirectToAction("Index", "Login");

            var student = await _context.Students.FirstOrDefaultAsync(s => s.AccountId == userId);
            if (student == null) return NotFound();

            var enrollment = await _context.Enrollments
                .FirstOrDefaultAsync(e => e.StudentId == student.Id && e.ClassSectionId == classId);

            if (enrollment == null) return Content("Bạn không có trong lớp học này.");

            var attendances = await _context.Attendances
                .Include(a => a.Enrollment)
                .Where(a => a.EnrollmentId == enrollment.Id)
                .OrderByDescending(a => a.AttendDate)
                .ToListAsync();

            var classSection = await _context.ClassSections.Include(c => c.Course).FirstOrDefaultAsync(c => c.Id == classId);
            ViewBag.ClassName = classSection?.Code + " - " + classSection?.Course?.Name;

            return View(attendances);
        }

        // Bước 3: Giao diện Điểm danh (GET)
        public async Task<IActionResult> TakeAttendance(int sessionId)
        {
            var session = await _context.ClassSessions.FindAsync(sessionId);
            if (session == null) return NotFound();

            var enrollments = await _context.Enrollments
                .Include(e => e.Student)
                .ThenInclude(s => s.Account)
                .Where(e => e.ClassSectionId == session.ClassSectionId)
                .ToListAsync();

            var oldData = await _context.Attendances
                .Where(a => a.AttendDate == session.Date && enrollments.Select(e => e.Id).Contains(a.EnrollmentId))
                .ToListAsync();

            var model = new AttendanceViewModel
            {
                SessionId = sessionId,
                Date = session.Date,
                Slot = session.Slot,
                Items = enrollments.Select(e => new AttendanceItem
                {
                    EnrollmentId = e.Id,
                    StudentName = e.Student.Fullname,
                    StudentCode = e.Student.Account != null ? e.Student.Account.Username : "No Code",
                    Status = oldData.FirstOrDefault(a => a.EnrollmentId == e.Id)?.Status ?? "Present"
                }).ToList()
            };

            return View(model);
        }

        // Bước 4: Lưu dữ liệu (POST)
        [HttpPost]
        public async Task<IActionResult> TakeAttendance(AttendanceViewModel model)
        {
            foreach (var item in model.Items)
            {
                var att = await _context.Attendances
                    .FirstOrDefaultAsync(a => a.EnrollmentId == item.EnrollmentId && a.AttendDate == model.Date);

                if (att != null)
                {
                    att.Status = item.Status;
                    // XÓA THAM CHIẾU ĐẾN NOTE
                    _context.Update(att);
                }
                else
                {
                    _context.Attendances.Add(new Attendance
                    {
                        EnrollmentId = item.EnrollmentId,
                        AttendDate = model.Date,
                        Status = item.Status
                        // XÓA THAM CHIẾU ĐẾN NOTE
                    });
                }
            }
            await _context.SaveChangesAsync();

            var session = await _context.ClassSessions.FindAsync(model.SessionId);
            return RedirectToAction("ListSessions", new { classId = session.ClassSectionId });
        }
    }
}