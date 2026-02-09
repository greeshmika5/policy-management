using capstone.Entities;
using capstone.Data;
using Microsoft.EntityFrameworkCore;

namespace capstone.Repository
{
    public class UsersRepository : IUsersRepository
    {
        private readonly CapstoneDbContext _context;

        public UsersRepository(CapstoneDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Users>> GetUsers()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<Users?> GetUserById(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<Users?> GetByEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;
            var trimmed = email.Trim();
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == trimmed);
        }

        public async Task<Users> CreateUser(Users user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<Users> UpdateUser(Users user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<bool> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return false;
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}