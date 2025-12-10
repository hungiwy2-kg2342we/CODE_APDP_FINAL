// Thay thế toàn bộ nội dung Models/AttendanceViewModel.cs
namespace SE07203_F1.Models
{
    public class AttendanceViewModel
    {
        public int SessionId { get; set; }
        public DateTime Date { get; set; }
        public int Slot { get; set; }
        public List<AttendanceItem> Items { get; set; } = new List<AttendanceItem>();
    }

    public class AttendanceItem
    {
        public int EnrollmentId { get; set; }
        public string? StudentName { get; set; } // FIX: Thêm ?
        public string? StudentCode { get; set; } // FIX: Thêm ?
        public string Status { get; set; } // Khôi phục lại trạng thái cũ: Present, Absent, Late
        // ĐÃ XÓA: public string? Note { get; set; } 
    }
}