using SE07203_F1.Models;

namespace SE07203_F1.Services
{
    // Context: Lớp sử dụng Strategy
    public class AuthContext
    {
        private readonly IAuthStrategy _strategy;

        public AuthContext(IAuthStrategy strategy)
        {
            _strategy = strategy;
        }

        public bool ExecuteAuthorization(Account account, int roleId)
        {
            return _strategy.IsAuthorized(account, roleId);
        }
    }
}