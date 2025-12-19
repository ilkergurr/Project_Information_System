using PIS.Models;
namespace PIS.Repositories.Contracts
{
    public interface IAdminRepository
    {
        Task<AdminUser?> GetByUsernameAsync(string username);
        Task<IEnumerable<AdminUser>> GetAllAsync();
        Task<AdminUser> CreateAsync(AdminUser user);
        Task UpdateAsync(AdminUser user);
        Task DeleteAsync(int id);
    }
}
