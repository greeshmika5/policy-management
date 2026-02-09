
using capstone.Entities;

namespace capstone.Services
{
    public interface IUsersServices
    {
        Task<IEnumerable<Users>> GetUsers();
        Task<Users?> GetUserById(int id);
        Task<Users> CreateUser(Users user);
        Task<Users?> UpdateUser(int id, Users user);
        Task<bool> DeleteUser(int id);
    }
}