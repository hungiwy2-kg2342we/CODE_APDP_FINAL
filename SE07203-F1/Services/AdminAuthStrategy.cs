using SE07203_F1.Models;

namespace SE07203_F1.Services
{
    // Chiến lược cụ thể cho Admin (Role Id = 1)
    public class AdminAuthStrategy : IAuthStrategy
    {
        public bool IsAuthorized(Account account, int roleId)
        {
            return account.Role.Name == "Admin" && roleId == account.RoleId;
        }
    }
}