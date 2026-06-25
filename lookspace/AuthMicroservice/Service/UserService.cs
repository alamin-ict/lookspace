using LookspaceMicroservice.Controller;
using LookspaceMicroservice.Model;
using LookspaceMicroservice.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
namespace LookspaceMicroservice.Service
{
    public interface IUserService
    {
        Task<User> RegisterUserAsync(RegisterUserRequest req);
        Task<User> ExistedUserAsync(string email, string mobile);
        Task<UserRole> RegisterUserRoleAsync(string userId, string role);
        Task<User> AuthenticateUserAsync(string email, string password);
        string GetToken(User user, string Username);
        Task<User> FindOrCreateUserForLoginWithGoogleAsync(string userRole, string firstname, string lastname, string fullname, string email);
        Task<User> UpdatedUser(User user);
        Task<bool> DeactiveUserAndRole(User user, UserRole role);
        Task<UserRole> UpdatedUserRole(UserRole role);
        Task<IEnumerable<User>> GetUsersByCategoryAsync(string category);
    }

    public class UserService : IUserService
    {
        private readonly List<User> _users = new();
        private readonly IPasswordHasher<User> _passwordHasher = new PasswordHasher<User>();
        private readonly IUserRepository _userRepository;
        private readonly IUserRoleRepository _userRoleRepository;
        private IConfiguration _config;
        public UserService(IUserRepository userRepository, IUserRoleRepository userRoleRepository, IConfiguration config)
        {
            _userRepository = userRepository;
            _userRoleRepository = userRoleRepository;
            _config = config;
        }

        public async Task<IEnumerable<User>> GetUsersByCategoryAsync(string category)
        {
            // This is a placeholder. You need to implement the logic to get users by category.
            // For example, you might have a 'Category' property in your User model.
            var allUsers = await _userRepository.GetAllAsync();
            return allUsers.Where(u => u.UserName.Contains(category)); // Just an example
        }

        public async Task<User> UpdatedUser(User user)
        {
            // Do not re-hash the password if it's not being changed.
            _userRepository.UpdateAsync(user);
            return user;
        }
        public async Task<UserRole> UpdatedUserRole(UserRole role)
        {
            _userRoleRepository.UpdateAsync(role);
            return role;
        }
        public async Task<User> ExistedUserAsync(string email, string mobile)
        {
            var user = await _userRepository.FindAsync(a => (a.Email == email && email != "" || a.PhoneNumber == mobile && mobile != ""));

            return user.FirstOrDefault();

        }
        public async Task<bool> DeactiveUserAndRole(User user, UserRole role)
        {


            try
            {
                if (role != null)
                {
                    role.IsDeleted = true;
                    role.IsActive = false;
                    await _userRoleRepository.UpdateAsync(role);
                }
                user.Status = "inactive";
                await _userRepository.UpdateAsync(user);
                return true;
            }
            catch (Exception ex)
            {
                // Log the exception (you can inject ILogger and use _logger.LogError)
                // _logger.LogError(ex, "Failed to delete user and role.");
                return false;
            }
            return false;
        }
     
        public async Task<User> RegisterUserAsync(RegisterUserRequest req)
        {


            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = req.userName.Email,
                FirstName = req.userName.FirstName,
                LastName = req.userName.LastName,
                UserName = req.userName.FirstName + "_" + req.userName.LastName,
                PhoneNumber = req.userName.MobileNumber,
                PasswordHash = _passwordHasher.HashPassword(null, req.Password),
                Status = "active",

            };


            await _userRepository.AddAsync(user);

            return user;
        }


        public async Task<UserRole> RegisterUserRoleAsync(string userId, string role)
        {
            var userRole = new UserRole
            {
                Id = Guid.NewGuid(),

                RoleName = role,

                CreatedDate = DateTime.Now,
                IsActive = true,
            };
            await _userRoleRepository.AddAsync(userRole);
            return userRole;
        }
        public async Task<User> FindOrCreateUserForLoginWithGoogleAsync(string userRole, string firstname, string lastname, string fullname, string email)
        {
            var users = await _userRepository.FindAsync(a => (a.Email == email || a.UserName == fullname));
            if (users.Any())
            {
                return users.FirstOrDefault();
            }
            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = email,
                FirstName = firstname,
                LastName = lastname,
                UserName = fullname,
                PhoneNumber = "",
                Status = "active",
                PasswordHash = _passwordHasher.HashPassword(null, Guid.NewGuid().ToString()),

            };


            await _userRepository.AddAsync(user);

            return user;
        }
        public async Task<User> AuthenticateUserAsync(string username, string password)
        {
            // Fetch the user asynchronously
            var user = (await _userRepository.FindAsync(u => (u.Email == username || u.PhoneNumber == username))).FirstOrDefault();

            if (user != null && _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password) == PasswordVerificationResult.Success)
            {
                return user;
            }

            return null;
        }
        public async Task<User> FindOrCreateUserAsync(string email, string mobile, string username, Guid appId)
        {
            var userExisted = await ExistedUserAsync(email, mobile);
            if (userExisted != null)
            {
                return userExisted;
            }
            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = email,
                UserName = username,
                PhoneNumber = mobile,
                Status = "active",
                PasswordHash = _passwordHasher.HashPassword(null, Guid.NewGuid().ToString()),
            };


            await _userRepository.AddAsync(user);

            return user;
        }

        
        public string GetToken(User user, string role)
        {
            var secretKey = _config["Jwt:Key"];

            if (string.IsNullOrEmpty(secretKey))
                throw new Exception("JWT Secret Key is missing.");

            var key = Encoding.UTF8.GetBytes(secretKey);

            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, user.UserName ?? string.Empty),
        new Claim("Id", user.Id.ToString()),
        new Claim("UserName", user.UserName ?? string.Empty),
        new Claim("FirstName", user.FirstName ?? string.Empty),
        new Claim("LastName", user.LastName ?? string.Empty),
        new Claim("Email", user.Email ?? string.Empty),
        new Claim("PhoneNumber", user.PhoneNumber ?? string.Empty),
         new Claim("Role",role??string.Empty),
    };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddDays(4),
                Issuer = _config["Jwt:Issuer"],
                Audience = _config["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
       
    }

}
