using System;

namespace CoreV3SecureApp.Services.Password
{
    public class SimplePasswordStrategy : IPasswordStrategy
    {
        public string GeneratePassword()
        {
            return "P@ss" + Guid.NewGuid().ToString("N").Substring(0, 8);
        }
    }
}
