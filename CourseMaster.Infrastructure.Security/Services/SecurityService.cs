using CourseMaster.Application.Services;
using System.Security.Cryptography;
using System.Text;

namespace CourseMaster.Infrastructure.Security.Services
{
    internal class SecurityService : ISecurityService
    {
        public string HashSha256(string originalString)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(originalString));

            return Convert.ToHexString(bytes);
        }
    }
}
