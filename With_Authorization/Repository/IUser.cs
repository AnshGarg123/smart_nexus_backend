using With_Authorization.Models;

namespace With_Authorization.Repository
{
    public interface IUser
    {
        Task<string> SignIn(User user);
        Task<User> LogIn(string email,string password);
    }
}
