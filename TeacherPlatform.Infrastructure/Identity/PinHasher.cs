using Microsoft.AspNet.Identity;
using TeacherPlatform.Application.Interfaces.Services;

namespace TeacherPlatform.Infrastructure.Identity
{
    public class PinHasher : IPinHasher
    {
        private readonly PasswordHasher _hasher;

        public PinHasher(PasswordHasher hasher)
        {
            _hasher = hasher;
        }

        public string Hash(string pin)
        {
            return _hasher.HashPassword(pin);
        }

        public bool Verify(string pin, string hash)
        {
            var result = _hasher.VerifyHashedPassword(hash, pin);
            return result == PasswordVerificationResult.Success
                || result == PasswordVerificationResult.SuccessRehashNeeded;

        }
    }
}
