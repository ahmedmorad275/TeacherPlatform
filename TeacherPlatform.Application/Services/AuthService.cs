using TeacherPlatform.Application.DTOs.Auth;
using TeacherPlatform.Application.Interfaces.Persistence;
using TeacherPlatform.Application.Interfaces.Services;
using TeacherPlatform.Domain.Entities.Identity;
using TeacherPlatform.Domain.Exceptions;

namespace TeacherPlatform.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _uow;
        private readonly IPinHasher _hasher;
        private readonly IJwtTokenGenerator _jwt;

        public AuthService(
            IUnitOfWork uow,
            IPinHasher hasher,
            IJwtTokenGenerator jwt)
        {
            _uow = uow;
            _hasher = hasher;
            _jwt = jwt;
        }

        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
        {
            var user = await _uow.Users.FirstOrDefaultAsync(u => u.PhoneNumber == request.PhoneNumber);
            if (user == null || _hasher.Verify(request.Pin, user.PinHash))
                throw new UnauthorizedAppException("Invalid Phone number or PIN.");

            if (!user.IsActive)
                throw new UnauthorizedAppException("Account is suspended.");

            var accessToken = _jwt.GenerateAccessToken(user);
            var refreshTokenValue = _jwt.GenerateRefreshToken();

            var refreshToken = new RefreshToken()
            {
                UserId = user.Id,
                Token = refreshTokenValue,
                IsRevoked = false,
                ExpiresAt = DateTime.UtcNow.AddDays(30)
            };

            await _uow.RefreshTokens.AddAsync(refreshToken);
            await _uow.SaveChangesAsync();

            return new AuthResponseDto()
            {
                AccessToken = accessToken,
                RefreshToken = refreshTokenValue,
                Role = user.Role.ToString(),
                UserId = user.Id,
                AccessTokenExpiresAt = DateTime.UtcNow.AddMinutes(30)

            };
        }

        public async Task<AuthResponseDto> RefreshTokenAsync(string refreshToken)
        {
            var storedToken = await _uow.RefreshTokens.FirstOrDefaultAsync(rt => rt.Token == refreshToken);

            if (storedToken is null || !storedToken.IsActive)
                throw new UnauthorizedAppException("Invalid refresh token.");

            var user = await _uow.Users.GetByIdAsync(storedToken.UserId);

            if (user == null)
                throw new UnauthorizedAppException("User not found.");

            storedToken.IsRevoked = true;

            var newAccessToken = _jwt.GenerateAccessToken(user);
            var newRefreshTokenValue = _jwt.GenerateRefreshToken();

            var newRefreshToken = new RefreshToken
            {
                UserId = user.Id,
                Token = newRefreshTokenValue,
                ExpiresAt = DateTime.UtcNow.AddDays(30),
                IsRevoked = false
            };

            await _uow.RefreshTokens.AddAsync(newRefreshToken);
            await _uow.SaveChangesAsync();

            return new AuthResponseDto
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshTokenValue,
                AccessTokenExpiresAt = DateTime.UtcNow.AddMinutes(30),
                Role = user.Role.ToString(),
                UserId = user.Id
            };
        }

        public async Task RevokeRefreshTokenAsync(string refreshToken)
        {
            var storedToken = await _uow.RefreshTokens.FirstOrDefaultAsync(rt => rt.Token == refreshToken);

            if (storedToken is not null)
            {
                storedToken.IsRevoked = true;
                await _uow.SaveChangesAsync();
            }
        }
    }
}
