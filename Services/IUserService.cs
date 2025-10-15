using cook_back.Models;

namespace cook_back.Services
{
    public interface IUserService
    {
        Task<IEnumerable<User>> GetAllUsers();
        Task<User> GetUserById(int id);
        Task<User> GetUserByEmail(string email);
        Task<User> GetUserByUsername(string name);
        //Task<User> CreateUser(string name, string email, string password);
        Task<User> RemoveUser(int id);

        //Task<User> AddRecipie(User user, Recipie recipie);
    }
}
