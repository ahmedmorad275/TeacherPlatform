using System.Security.Cryptography;
using TeacherPlatform.Application.Interfaces.Services;

namespace TeacherPlatform.Infrastructure.Identity
{
    public class PinGenerator : IPinGenerator
    {
        public string Generate()
        {
            var number = RandomNumberGenerator.GetInt32(0, 10000);
            return number.ToString("D4");
        }
    }
}
