using Microsoft.EntityFrameworkCore;
using With_Authorization.DataAccesLayer;
using With_Authorization.Models;

namespace With_Authorization.Repository
{
    public class UserRepository : IUser
    {
        AppDbContext appDbContext;
        public UserRepository(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }


        public async Task<User?> LogIn(string email, string password)
        {
            var data = await appDbContext.Users
                .Where(x => x.Email == email)
                .FirstOrDefaultAsync();

            if (data != null)
            {
                bool isPasswordValid = BCrypt.Net.BCrypt.Verify(password, data.Password);

                if (isPasswordValid)
                {
                    return new User
                    {
                        Id = data.Id,
                        Email = data.Email,
                        Role = data.Role
                    };
                }
            }

            return null;
        }


        public async  Task<string> SignIn(User user)
        {
            user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);
            var data=await appDbContext.Users.AddAsync(user);
            appDbContext.SaveChanges();
            return "Entered Successfully";
        }
    }
}
