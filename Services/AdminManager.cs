using Microsoft.AspNetCore.Identity;
using PIS.Models;
using PIS.Repositories.Contracts;
using PIS.Services.Contracts;

namespace PIS.Services
{
    public class AdminManager : IAdminService
    {
        private readonly IAdminRepository _adminRepository;
        private readonly PasswordHasher<AdminUser> _passwordHasher;

        public AdminManager(IAdminRepository adminRepository)
        {
            _adminRepository = adminRepository;
            _passwordHasher = new PasswordHasher<AdminUser>();
        }

        public async Task<AdminUser> CreateAdminAsync(string username, string password)
        {
            var exists = await _adminRepository.GetByUsernameAsync(username);
            if (exists != null) return exists;

            var user = new AdminUser { Username = username };
            user.PasswordHash = _passwordHasher.HashPassword(user, password);
            return await _adminRepository.CreateAsync(user);
        }

        public async Task<IEnumerable<AdminUser>> GetAllAsync()
        {
            return await _adminRepository.GetAllAsync();
        }

        public async Task<AdminUser?> GetByUsernameAsync(string username)
        {
            return await _adminRepository.GetByUsernameAsync(username);
        }

        public async Task<bool> ValidateCredentialsAsync(string username, string password)
        {
            var user = await _adminRepository.GetByUsernameAsync(username);
            if (user == null) return false;

            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
            return result == PasswordVerificationResult.Success;
        }
    }
}
