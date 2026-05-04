using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using With_Authorization.Models;
using With_Authorization.Repository;

namespace With_Authorization.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        IUser user;
        public UserController(IUser user)
        {
            this.user = user;
        }
        [HttpPost]
        public async Task<IActionResult> Signin(User user1)
        {
            var data = await user.SignIn(user1);
            return Ok (data);

        }
    }
}
