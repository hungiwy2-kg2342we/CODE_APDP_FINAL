using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SE07203_F1.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required]
        public string Code { get; set; } // Mã môn học (ví dụ: IT101)

        [Required]
        public string Name { get; set; }

        // --- BỔ SUNG LIÊN KẾT NGÀNH HỌC ---
        [Display(Name = "Ngành Học")]
        public int DepartmentId { get; set; }

        [ForeignKey("DepartmentId")]
        public Department? Department { get; set; }

        // Navigation Property
        public ICollection<ClassSection> ClassSections { get; set; } = new List<ClassSection>();
    }
}