// Thay thế toàn bộ nội dung Models/Attendance.cs
namespace SE07203_F1.Models
{
    public class Attendance
    {
        public int AttendanceId { get; set; }
        public DateTime AttendDate { get; set; }
        public string Status { get; set; } // Giữ nguyên Status cũ

        public int EnrollmentId { get; set; }
        public Enrollment Enrollment { get; set; }
    }
}