using PIS.Models;

namespace PIS.Services.Contracts
{
    public interface IAdminService
    {
        Task<bool> ValidateCredentialsAsync(string username, string password);
        Task<AdminUser> CreateAdminAsync(string username, string password);
        Task<IEnumerable<AdminUser>> GetAllAsync();
        Task<AdminUser?> GetByUsernameAsync(string username);
    }
}
