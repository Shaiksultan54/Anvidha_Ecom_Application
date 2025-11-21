using System.Collections.Generic;

namespace Anvidha.Domain.Entities
{
    public class User : BaseEntity
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }

        // Navigation – roles
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

        // Cart
        public Cart? Cart { get; set; }

        // Wishlist
        public Wishlist? Wishlist { get; set; }

        // Token management
        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    }
}
