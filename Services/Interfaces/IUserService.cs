using To_Do.Models;

namespace To_Do.Services.Interfaces
{
    public interface IUserService
    {
        Task<User> Signup(string name, string email, string password, UserRoles role = UserRoles.User);
        Task<string> Login(string email, string password);
        Task<User> AddUser(User user);
        Task<ICollection<User>> GetAllUsers();
        Task<User> GetUserById(int id);
        Task<User> UpdateUser(User user);
        Task<bool> DeleteUser(int id);
    }
}
