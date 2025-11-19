using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using System.Text;
using Desktop.boredom.api.db;
using Desktop.boredom.api.Models;
using Desktop.boredom.api.Services;
using Desktop.boredom.api.ViewModels;
using Interfaces;
using Microsoft.IdentityModel.Tokens;

namespace Desktop.boredom.api.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly DataContext _db;
        private readonly EmailService _EmailService;

        public UserRepository(DataContext db, EmailService emailService)
        {
            _db = db;
            _EmailService = emailService;
        }

        public async Task<AuthResultViewModel> Login(LoginViewModel loginViewModel)
        {
            User user = _db.Users.FirstOrDefault(u => u.Email == loginViewModel.Email);

            if (user != null)
            {
                if (user.Password == loginViewModel.Password)
                {
                    return new AuthResultViewModel
                    {
                        Token = GenerateJwtToken(loginViewModel.Email)
                    };
                }
                return new AuthResultViewModel();
            }

            return new AuthResultViewModel();
        }


        public async Task<AuthResultViewModel> Register(User user)
        {
            AuthResultViewModel result = new AuthResultViewModel();

            user.VerificationToken = CreateCode();
            _db.Users.Add(user);
            try
            {
                int saved = await _db.SaveChangesAsync();
                if (saved > 0)
                {
                    result.Result.Status = 200;
                    result.Result.Message = "კოდი გამოგზავნილია მეილზე";
                    result.Result.Data = user;
                    await _EmailService.SendEmailAsync(user.Email, "Storit Verification", user.VerificationToken);
                }
                else
                {
                    result.Result.Status = 400;
                    result.Result.Message = "არასწორი მონაცემები";
                }
            }
            catch (Exception ex)
            {
                result.Result.Status = 500;
                result.Result.Message = ex.Message; // Log this
            }

            return result;

        }

        public async Task<UserVerifyViewModel> Verify(UserVerifyViewModel userVerifyViewModel)
        {
            UserVerifyViewModel result = new UserVerifyViewModel();
            User user = _db.Users.FirstOrDefault(u => u.Email == userVerifyViewModel.Email);

            if (user != null)
            {
                if (user.VerificationToken == userVerifyViewModel.Code)
                {
                    user.EmailConfirmed = true;
                    await _db.SaveChangesAsync();
                    result.Result.Status = 200;
                    result.Result.Message = "ვერიფიკაცია გავლილია!";
                    return result;
                }
                else
                {
                    result.Data = user;
                    result.Result.Message = "შეცდომა ვერიფკიაციის დროს";
                    result.Result.Status = 400;
                    return result;
                }
            }
            else
            {
                result.Result.Message = "შეცდომა ვერიფკიაციის დროს";
                result.Result.Status = 400;
                return result;
            }
        }


        private string CreateCode()
        {
            int value = RandomNumberGenerator.GetInt32(0, 10000);
            return value.ToString("D4");
        }
        private string GenerateJwtToken(string username)
        {
            var securityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("this_is_a_super_secret_key_1234567890"));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "yourapp",
                audience: "yourapp_users",
                claims: null,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}