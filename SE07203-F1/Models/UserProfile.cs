using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SE07203_F1.Models
{
    public class UserProfile
    {
        [Key]
        public int ProfileID { get; set; }
        
        [ForeignKey("Account")]
        public int AccountId { get; set; } 
        
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; } // Nullable
        public string? PhoneNumber { get; set; } // Nullable
        public string? AddressLine1 { get; set; } // Nullable
        public string? City { get; set; } // Nullable
        public string? Country { get; set; } // Nullable

        // Navigation property 1-1
        public Account Account { get; set; } //
    }
}