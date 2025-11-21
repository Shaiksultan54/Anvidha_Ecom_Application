namespace Anvidha.Domain.Entities
{
    public class Role : BaseEntity
    {
        public string Name { get; set; } = string.Empty;  // Admin, Customer

        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }
}
