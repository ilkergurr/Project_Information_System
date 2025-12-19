using Microsoft.EntityFrameworkCore;
using PIS.Models;
using PIS.Repositories.Contracts;

namespace PIS.Repositories
{
    public class AdminRepository : IAdminRepository
    {
        private readonly RepositoryContext _context;

        public AdminRepository(RepositoryContext context)
        {
            _context = context;
        }

        public async Task<AdminUser> CreateAsync(AdminUser user)
        {
            _context.AdminUsers.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task DeleteAsync(int id)
        {
            var u = await _context.AdminUsers.FindAsync(id);
            if (u != null)
            {
                _context.AdminUsers.Remove(u);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<AdminUser>> GetAllAsync()
        {
            return await _context.AdminUsers.AsNoTracking().ToListAsync();
        }

        public async Task<AdminUser?> GetByUsernameAsync(string username)
        {
            return await _context.AdminUsers.FirstOrDefaultAsync(a => a.Username == username);
        }

        public async Task UpdateAsync(AdminUser user)
        {
            _context.AdminUsers.Update(user);
            await _context.SaveChangesAsync();
        }
    }
}
