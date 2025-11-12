using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using To_Do.Models;
using To_Do.Repositories.Interfaces;
using To_Do.Services.Interfaces;

namespace To_Do.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepo _userRepo;
        private readonly IConfiguration _config;
        private readonly PasswordHasher<User> _passwordHasher;

        public UserService(IUserRepo userRepo, IConfiguration config)
        {
            _userRepo = userRepo;
            _config = config;
            _passwordHasher = new PasswordHasher<User>();
        }

        public string GenerateJwtToken(User user)
        {
            var key = Encoding.ASCII.GetBytes(_config["Jwt:Key"]);

            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Role, user.Role.ToString())
                }),
                Expires = DateTime.UtcNow.AddMinutes(double.Parse(_config["Jwt:DurationInMinutes"])),
                Issuer = _config["Jwt:Issuer"],
                Audience = _config["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }


        public async Task<User> Signup(string name, string email, string password, UserRoles role = UserRoles.User)
        {
            var existingUser = await _userRepo.GetUserByEmail(email);
            if (existingUser != null)
                throw new Exception("Email already registered.");

            var user = new User
            {
                Name = name,
                Email = email,
                Role = role,
                CreatedAt = DateTime.UtcNow
            };

            user.Password = _passwordHasher.HashPassword(user, password);
            await _userRepo.CreateUser(user);

            return user;
        }

        public async Task<string> Login(string email, string password)
        {
            var user = await _userRepo.GetUserByEmail(email);
            if (user == null)
                throw new Exception("Invalid credentials.");

            var result = _passwordHasher.VerifyHashedPassword(user, user.Password, password);
            if (result == PasswordVerificationResult.Failed)
                throw new Exception("Invalid credentials.");

            return GenerateJwtToken(user);
        }


        public async Task<User> AddUser(User user)
        {
            var existing = await _userRepo.GetUserByEmail(user.Email);
            if (existing != null)
                throw new Exception("Email already exists.");

            user.Password = _passwordHasher.HashPassword(user, user.Password);
            user.CreatedAt = DateTime.UtcNow;

            await _userRepo.CreateUser(user);
            return user;
        }

        public async Task<ICollection<User>> GetAllUsers()
        {
            return await _userRepo.GetAllUsers();
        }

        public async Task<User?> GetUserById(int id)
        {
            return await _userRepo.GetUserById(id);
        }

        public async Task<User> UpdateUser(User user)
        {
            var existing = await _userRepo.GetUserById(user.Id);
            if (existing == null)
                throw new Exception("User not found.");

            existing.Name = user.Name;
            existing.Email = user.Email;
            existing.Role = user.Role;

            if (!string.IsNullOrWhiteSpace(user.Password))
            {
                existing.Password = _passwordHasher.HashPassword(existing, user.Password);
            }

            await _userRepo.UpdateUser(existing);
            return existing;
        }

        public async Task<bool> DeleteUser(int id)
        {
            var user = await _userRepo.GetUserById(id);
            if (user == null)
                throw new Exception("User not found.");

            await _userRepo.DeleteUser(user);
            return true;
        }
    }
}
