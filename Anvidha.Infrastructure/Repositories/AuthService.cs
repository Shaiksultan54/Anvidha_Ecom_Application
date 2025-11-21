using Anvidha.Application.Common.IRepositories;
using Anvidha.Application.DTOs.Auth;
using Anvidha.Application.DTOs.Users;
using Anvidha.Domain.Entities;
using Anvidha.Infrastructure.Security;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Anvidha.Application.Common.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITokenService _tokenService;

        public AuthService(IUnitOfWork unitOfWork, ITokenService tokenService)
        {
            _unitOfWork = unitOfWork;
            _tokenService = tokenService;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
        {
            if (await _unitOfWork.Users.EmailExistsAsync(dto.Email))
                throw new Exception("Email already exists");

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                PasswordHash = PasswordHasher.HashPassword(dto.Password)
            };

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();

            // Assign Customer role
            var customerRole = await _unitOfWork.Roles.GetByNameAsync("Customer");
            if (customerRole != null)
            {
                var userRole = new UserRole { UserId = user.Id, RoleId = customerRole.Id };
                await _unitOfWork.Users.AddAsync(user);
            }

            // Create cart and wishlist
            var cart = new Cart { UserId = user.Id };
            var wishlist = new Wishlist { UserId = user.Id };
            await _unitOfWork.Carts.AddAsync(cart);
            await _unitOfWork.Wishlists.AddAsync(wishlist);
            await _unitOfWork.SaveChangesAsync();

            return await GenerateAuthResponse(user);
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await _unitOfWork.Users.GetByEmailWithRolesAsync(dto.Email);
            if (user == null || !PasswordHasher.VerifyPassword(dto.Password, user.PasswordHash))
                throw new Exception("Invalid credentials");

            return await GenerateAuthResponse(user);
        }

        public async Task<AuthResponseDto> RefreshTokenAsync(string refreshToken)
        {
            // Implement refresh token logic
            throw new NotImplementedException();
        }

        public async Task<bool> RevokeTokenAsync(string refreshToken)
        {
            // Implement token revocation
            throw new NotImplementedException();
        }

        private async Task<AuthResponseDto> GenerateAuthResponse(User user)
        {
            var userWithRoles = await _unitOfWork.Users.GetByEmailWithRolesAsync(user.Email);
            var roles = userWithRoles?.UserRoles.Select(ur => ur.Role.Name).ToList() ?? new();

            var accessToken = _tokenService.GenerateAccessToken(user, roles);
            var refreshToken = _tokenService.GenerateRefreshToken();

            var refreshTokenEntity = new RefreshToken
            {
                Token = refreshToken,
                UserId = user.Id,
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            };

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();

            return new AuthResponseDto
            {
                Token = accessToken,
                RefreshToken = refreshToken,
                User = new UserDto
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    Roles = roles
                }
            };
        }
    }
}