using capstone.Entities;
using capstone.Repository;
namespace capstone.Services
{
    public class UsersServices : IUsersServices
    {
        private readonly IUsersRepository _usersRepository;

        public UsersServices(IUsersRepository usersRepository)
        {
            _usersRepository = usersRepository;
        }


        public async Task<IEnumerable<Users>> GetUsers()
        {
            return await _usersRepository.GetUsers();
        }

        public async Task<Users?> GetUserById(int id)
        {
            return await _usersRepository.GetUserById(id);
        }

        public async Task<Users> CreateUser(Users user)
        {
            return await _usersRepository.CreateUser(user);
        }

        public async Task<bool> DeleteUser(int id)
        {
            var user = await _usersRepository.GetUserById(id);
            if (user == null)
            {
                return false;
            }
            // Assuming repository has a method to delete user
            await _usersRepository.DeleteUser(id);
            return true;
        }


        public async Task<Users?> UpdateUser(int id, Users user)
        {
            var existingUser = await _usersRepository.GetUserById(id);
            if (existingUser == null)
            {
                return null;
            }
            // Update properties
            existingUser.Name = user.Name;
            existingUser.Email = user.Email;
            // Assuming repository has a method to update user
            return await _usersRepository.UpdateUser(existingUser);
        }

    }
}