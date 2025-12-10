using SE07203_F1.Models;

namespace SE07203_F1.Services
{
    // Chiến lược cụ thể cho Student (Role Id = 3)
    public class StudentAuthStrategy : IAuthStrategy
    {
        public bool IsAuthorized(Account account, int roleId)
        {
            return account.Role.Name == "Student" && roleId == account.RoleId;
        }
    }
}