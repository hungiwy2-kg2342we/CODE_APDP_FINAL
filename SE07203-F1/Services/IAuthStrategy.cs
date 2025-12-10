// Trong Services/IAuthStrategy.cs
using SE07203_F1.Models;

namespace SE07203_F1.Services
{
    // 💡 IAuthStrategy: Định nghĩa Hợp đồng
    public interface IAuthStrategy
    {
        // ❗ Mọi Strategy phải triển khai phương thức này
        bool IsAuthorized(Account account, int roleId);
    }
}