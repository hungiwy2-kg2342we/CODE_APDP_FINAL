using System.ComponentModel.DataAnnotations;

// Namespace nên là SE07203_F1.ViewModels
namespace SE07203_F1.Models
{
    public class ProfileViewModel
    {
        // Thông tin cố định từ Account (chỉ hiển thị)
        public int AccountId { get; set; }
        public string? Username { get; set; } // Nên dùng string?
        public string? FullName { get; set; } // Nên dùng string?

        // Thông tin chỉnh sửa được từ UserProfile

        [Display(Name = "Ngày sinh")]
        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }

        [Display(Name = "Giới tính")]
        [StringLength(1)]
        public string? Gender { get; set; } // Dùng string?

        [Display(Name = "Số điện thoại")]
        [DataType(DataType.PhoneNumber)]
        [StringLength(20)]
        public string? PhoneNumber { get; set; } // Dùng string?

        [Display(Name = "Địa chỉ")]
        [StringLength(255)]
        public string? AddressLine1 { get; set; } // Dùng string?

        [Display(Name = "Thành phố")]
        [StringLength(100)]
        public string? City { get; set; } // Dùng string?

        [Display(Name = "Quốc gia")]
        [StringLength(100)]
        public string? Country { get; set; } // Dùng string?
    }
}