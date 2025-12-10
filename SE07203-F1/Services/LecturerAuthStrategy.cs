using SE07203_F1.Models;

namespace SE07203_F1.Services
{
    // Chiến lược cụ thể cho Lecturer (Role Id = 2)
    public class LecturerAuthStrategy : IAuthStrategy
    {
        public bool IsAuthorized(Account account, int roleId)
        {
            return account.Role.Name == "Lecturer" && roleId == account.RoleId;
        }
    }
}