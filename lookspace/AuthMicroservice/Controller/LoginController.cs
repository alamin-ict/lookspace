using LookspaceMicroservice.Model;
using LookspaceMicroservice.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Org.BouncyCastle.Bcpg;
using Org.BouncyCastle.Ocsp;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
namespace LookspaceMicroservice.Controller
{
    [Authorize]
    [Route("api/")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly ILoginService _loginService;
        private readonly IUserService _userService;
        private readonly IPasswordHasher<User> _passwordHasher;

        public LoginController(IPasswordHasher<User> passwordHasher, IUserService userService, IConfiguration configuration, ILoginService loginService)
        {
            _userService = userService;
            _configuration = configuration;
            _loginService = loginService;
            _passwordHasher = passwordHasher;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            // Replace this with your user authentication logic
            var user = await _loginService.AuthenticateLoginUserAsync(model.Username, model.Password);
            if (user == null)
            {
                return Unauthorized();
            }
            //var user = new User
            //{
            //    Id = Guid.NewGuid().ToString(),
            //    Email = model.Username,
            //    UserName = model.Username,
            //    PasswordHash = _passwordHasher.HashPassword(new User(), model.Password),
            //    Status = "active",
            //    FirstName = "Al",
            //    LastName = "Amin",
            //    PhoneNumber = "01907968086",
            //    EmailConfirmed = false,
            //    AccessFailedCount = 0,
            //    ConcurrencyStamp = "BDT",
            //    TwoFactorEnabled = false,


            //};
            //If any userRole exist?
            var userRole = await _loginService.GetUserRoleAsync(user.Id.ToString());
            //var userRole = new UserRole
            //{
            //    Id = Guid.NewGuid(),
            //    UserId = user.Id,
            //    RoleName = "admin",
            //    CreatedBy = user.Id,
            //    CreatedDate = DateTime.Now,
            //};
            var tokenString = _userService.GetToken(user, userRole.RoleName);

            if (userRole != null)
            {
                var role = userRole.RoleName;
                //userName may be Email or MobileNumber or FistName&LastName
                return Ok(new
                {
                    UserId = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email,
                    Role = role,
                    MobileNumber = user.PhoneNumber,
                    Token = tokenString
                });
            }

            return Ok(new
            {
                UserId = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                MobileNumber = user.PhoneNumber,
                Token = tokenString
            });
        }

    }

    public class LoginModel
    {

        public string Username { get; set; }
        public string Password { get; set; }
    }
}
