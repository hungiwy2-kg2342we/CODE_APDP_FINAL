// Khôi phục Models/Enrollment.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace SE07203_F1.Models
{
    public class Enrollment
    {
        public int Id { get; set; }

        public int StudentId { get; set; }
        public int ClassSectionId { get; set; }

        public Student Student { get; set; }
        public ClassSection ClassSection { get; set; }

        // Giữ lại Attendances cho tính năng xem lịch học
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    }
}