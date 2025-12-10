using System;
using System.IO;

namespace SE07203_F1.Services
{
    // 💡 Lớp SystemLogger áp dụng Singleton Pattern
    public sealed class SystemLogger
    {
        private static SystemLogger _instance;
        private static readonly object _lock = new object();

        // 💡 Constructor private
        private SystemLogger()
        {
            Console.WriteLine("SystemLogger: Instance created.");
        }

        // 💡 Điểm truy cập toàn cục
        public static SystemLogger Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new SystemLogger();
                        }
                    }
                }
                return _instance;
            }
        }

        public void Log(string message, string level = "INFO")
        {
            string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}";
            // Ghi vào Console
            Console.WriteLine(logEntry);
        }
    }
}