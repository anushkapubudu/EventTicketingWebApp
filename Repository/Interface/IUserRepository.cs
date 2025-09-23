using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Helpers;

namespace EventTicketingWebApp.Repository.Interface
{
    public interface IUserRepository
    {
        Task<User?> GetUserByIdAsync(Guid userId);
        Task<User?> GetUserByEmailAsync(string email);
        Task<List<User>> GetAllUsersAsync();
        Task<List<User>> GetUsersByRoleAsync(UserRole role);
        Task<bool> AddUserAsync(User user);
        Task<bool> UpdateUserAsync(User user);
        Task<bool> DeleteUserAsync(Guid userId);
        Task<bool> UserExistsAsync(Guid userId);
        Task<bool> UserExistsByEmailAsync(string email);
        Task<int> SaveChangesAsync();
    }
}
