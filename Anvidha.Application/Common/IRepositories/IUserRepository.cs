using Anvidha.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Anvidha.Application.Common.IRepositories
{

    public interface IUserRepository : IRepository<User>
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByEmailWithRolesAsync(string email);
        Task<bool> EmailExistsAsync(string email);
        Task<User?> GetWithCartAsync(int userId);
        Task<User?> GetWithWishlistAsync(int userId);
    }
}
