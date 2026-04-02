using Api_Capas.Models.DTOs;
using Api_Capas.Models;
using Api_Capas.Repositories;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Api_Capas.Settings;
namespace Api_Capas.Services
{
   
        public interface IAuthService
        {
            Task<AuthResponse> LoginAsync(LoginRequest request);
            Task<AuthResponse> RefreshAsync(string refreshToken);
            Task RevokeAsync(string refreshToken);
        }

        public class AuthService : IAuthService
        {
            private readonly IUserRepository _users;
            private readonly IRefreshTokenRepository _tokenRepo;
            private readonly TokenService _tokenService;
            private readonly JwtSettings _jwt;

            public AuthService(
                IUserRepository users,
                IRefreshTokenRepository tokenRepo,
                TokenService tokenService,
                IOptions<JwtSettings> jwt)
            {
                _users = users;
                _tokenRepo = tokenRepo;
                _tokenService = tokenService;
                _jwt = jwt.Value;
            }

            public async Task<AuthResponse> LoginAsync(LoginRequest request)
            {
                var user = await _users.GetWithTokensAsync(request.Email)
                    ?? throw new UnauthorizedAccessException("Credenciales inválidas");

                if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                    throw new UnauthorizedAccessException("Credenciales inválidas");

                return await IssueTokensAsync(user);
            }

            public async Task<AuthResponse> RefreshAsync(string refreshToken)
            {
                var stored = await _tokenRepo.GetByTokenAsync(refreshToken)
                    ?? throw new SecurityTokenException("Token inválido");

                if (stored.IsRevoked || stored.Expires < DateTime.UtcNow)
                    throw new SecurityTokenException("Token expirado o revocado");

                stored.IsRevoked = true;
                return await IssueTokensAsync(stored.User);
            }

            public async Task RevokeAsync(string refreshToken)
            {
                var token = await _tokenRepo.GetByTokenAsync(refreshToken)
                    ?? throw new SecurityTokenException("Token no encontrado");

                if (token.IsRevoked)
                    throw new SecurityTokenException("El token ya fue revocado");

                token.IsRevoked = true;
                await _tokenRepo.SaveChangesAsync();
            }

            private async Task<AuthResponse> IssueTokensAsync(User user)
            {
                var accessToken = _tokenService.GenerateAccessToken(user);
                var refreshToken = _tokenService.GenerateRefreshToken();

                user.RefreshTokens.Add(new RefreshToken
                {
                    Token = refreshToken,
                    Expires = DateTime.UtcNow.AddDays(_jwt.RefreshExpiryDays),
                    IsRevoked = false
                });

                await _users.SaveChangesAsync();
                return new AuthResponse(accessToken, refreshToken);
            }
        }
    }

