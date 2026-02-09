using capstone.Entities;
namespace capstone.Repository
{
    public interface IUsersRepository
    {
        Task<IEnumerable<Users>> GetUsers();
        Task<Users?> GetUserById(int id);
        Task<Users?> GetByEmailAsync(string email);
        Task<Users> CreateUser(Users user);
        Task<Users> UpdateUser(Users user);
        Task<bool> DeleteUser(int id);
    }
}