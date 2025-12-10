using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SE07203_F1.Data;
using SE07203_F1.Models;
using System.Globalization;

namespace SE07203_F1.Controllers
{
    public class TimetableController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TimetableController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? year, int? week)
        {
            var role = HttpContext.Session.GetString("role");
            var userId = HttpContext.Session.GetInt32("id");

            // Kiểm tra đăng nhập
            if (userId == null) return RedirectToAction("Index", "Login");

            // 1. Xử lý Thời gian & Tuần
            DateTime now = DateTime.Now;
            int currentYear = year ?? now.Year;
            int currentWeek = week ?? GetIso8601WeekOfYear(now);

            DateTime startOfWeek = FirstDateOfWeekISO8601(currentYear, currentWeek);
            DateTime endOfWeek = startOfWeek.AddDays(7);

            ViewBag.Year = currentYear;
            ViewBag.Week = currentWeek;
            ViewBag.StartOfWeek = startOfWeek;
            ViewBag.EndOfWeek = endOfWeek;

            // 2. Lấy dữ liệu DB (Base Query)
            var sessionsQuery = _context.ClassSessions
                .Include(s => s.ClassSection)
                .ThenInclude(cs => cs.Course)
                .Include(s => s.ClassSection)
                .ThenInclude(cs => cs.Lecturer)
                .Where(s => s.Date >= startOfWeek && s.Date < endOfWeek);

            List<ClassSession> sessions = new List<ClassSession>();

            // 3. Phân quyền và Lọc dữ liệu
            if (role == "Student")
            {
                var student = await _context.Students.FirstOrDefaultAsync(s => s.AccountId == userId);
                if (student != null)
                {
                    var enrolledClassIds = await _context.Enrollments
                        .Where(e => e.StudentId == student.Id)
                        .Select(e => e.ClassSectionId)
                        .ToListAsync();

                    sessions = await sessionsQuery
                        .Where(s => enrolledClassIds.Contains(s.ClassSectionId))
                        .ToListAsync();

                    // LẤY LỊCH SỬ ĐIỂM DANH
                    var studentEnrollments = await _context.Enrollments
                        .Include(e => e.Attendances)
                        .Where(e => enrolledClassIds.Contains(e.ClassSectionId) && e.StudentId == student.Id)
                        .ToDictionaryAsync(e => e.ClassSectionId, e => e);

                    ViewBag.StudentEnrollments = studentEnrollments;

                    // TRẢ VỀ VIEW RIÊNG CHO SINH VIÊN
                    return View("StudentTimetable", sessions);
                }
                else
                {
                    // Xử lý lỗi thiếu hồ sơ SV
                    TempData["ErrorMessage"] = "Lỗi: Không tìm thấy hồ sơ sinh viên liên kết với tài khoản này. Vui lòng kiểm tra mục Quản lý Sinh viên.";
                    return RedirectToAction("Index", "Home");
                }
            }
            else if (role == "Lecturer")
            {
                var lecturer = await _context.Lecturers.FirstOrDefaultAsync(l => l.AccountId == userId);
                if (lecturer != null)
                {
                    // LỌC: Chỉ lấy lịch dạy của Giảng viên
                    sessions = await sessionsQuery
                        .Where(s => s.ClassSection.LecturerId == lecturer.Id)
                        .ToListAsync();

                    // TRẢ VỀ VIEW RIÊNG CHO GIẢNG VIÊN
                    return View("LecturerTimetable", sessions);
                }
                else
                {
                    // Xử lý lỗi thiếu hồ sơ GV
                    TempData["ErrorMessage"] = "Lỗi: Không tìm thấy hồ sơ giảng viên liên kết với tài khoản này. Vui lòng kiểm tra mục Quản lý Giảng viên.";
                    return RedirectToAction("Index", "Home");
                }
            }

            // Fallback (cho Admin)
            return View(sessions);
        }

        // --- HÀM HỖ TRỢ TÍNH NGÀY THÁNG ---
        private static int GetIso8601WeekOfYear(DateTime time)
        {
            DayOfWeek day = CultureInfo.InvariantCulture.Calendar.GetDayOfWeek(time);
            if (day >= DayOfWeek.Monday && day <= DayOfWeek.Wednesday)
            {
                time = time.AddDays(3);
            }
            return CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(time, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
        }

        private static DateTime FirstDateOfWeekISO8601(int year, int weekOfYear)
        {
            DateTime jan1 = new DateTime(year, 1, 1);
            int daysOffset = DayOfWeek.Thursday - jan1.DayOfWeek;
            DateTime firstThursday = jan1.AddDays(daysOffset);
            var cal = CultureInfo.CurrentCulture.Calendar;
            int firstWeek = cal.GetWeekOfYear(firstThursday, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
            var weekNum = weekOfYear;
            if (firstWeek <= 1)
            {
                weekNum -= 1;
            }
            var result = firstThursday.AddDays(weekNum * 7);
            return result.AddDays(-3);
        }
    }
}