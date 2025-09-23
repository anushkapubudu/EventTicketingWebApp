using EventTicketingWebApp.Business.Interfaces;
using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Models;
using EventTicketingWebApp.Repository.Interface;
using System.Security.Cryptography;
using System.Text;

namespace EventTicketingWebApp.Business.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;

        public AuthService(IUserRepository userRepository)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        }

        public async Task<User?> AuthenticateAsync(string email, string password)
        {
            var user = await _userRepository.GetUserByEmailAsync(email);

            if (user == null || !user.IsActive || !VerifyPassword(password, user.PasswordHash))
                return null;

            // Update last login
            user.LastLoginAt = DateTime.UtcNow;
            await _userRepository.UpdateUserAsync(user);

            return user;
        }

        public async Task<User?> RegisterAsync(RegisterViewModel model)
        {
            // Check if user already exists
            if (await _userRepository.UserExistsByEmailAsync(model.Email))
                return null;

            var user = new User
            {
                UserId = Guid.NewGuid(),
                Username = model.Email, // Using email as username
                Email = model.Email,
                PasswordHash = HashPassword(model.Password),
                FirstName = model.FirstName,
                LastName = model.LastName,
                PhoneNumber = model.PhoneNumber,
                Role = model.Role,
                LoyaltyPointsBalance = 0,
                OrganizationName = model.OrganizationName,
                OrganizationTelephone = model.OrganizationTelephone,
                OrganizationAddress = model.OrganizationAddress,
                OrganizationDescription = model.OrganizationDescription,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var success = await _userRepository.AddUserAsync(user);
            return success ? user : null;
        }

        public async Task<User?> GetUserByIdAsync(Guid userId)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);
            return user?.IsActive == true ? user : null;
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            var user = await _userRepository.GetUserByEmailAsync(email);
            return user?.IsActive == true ? user : null;
        }

        public async Task<bool> UpdateLastLoginAsync(Guid userId)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);
            if (user == null) return false;

            user.LastLoginAt = DateTime.UtcNow;
            return await _userRepository.UpdateUserAsync(user);
        }

        public string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password + "EventTicketingSalt"));
            return Convert.ToBase64String(hashedBytes);
        }

        public bool VerifyPassword(string password, string hash)
        {
            var hashedPassword = HashPassword(password);
            return hashedPassword == hash;
        }
    }
}
