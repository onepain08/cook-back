using cook_back.Data;
using cook_back.Models;
using Microsoft.EntityFrameworkCore;

namespace cook_back.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<User>> GetAllUsers()
        {
            return await _context.Users.ToListAsync();
        }
        public async Task<User> GetUserByEmail(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User> GetUserById(int id)
        {
            return await _context.Users.Include(u => u.Recipies).FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<User> GetUserByUsername(string name)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Name == name);

        }

        public async Task<User> RemoveUser(int id)
        {
            var user = await GetUserById(id);
            if (user == null)
            {
                return null;
            }
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return user;
        }
    }
}
