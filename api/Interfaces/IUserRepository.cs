using Desktop.boredom.api.Models;
using Desktop.boredom.api.ViewModels;

namespace Interfaces
{
    public interface IUserRepository
    {
        public Task<AuthResultViewModel> Register(User user);
        public Task<UserVerifyViewModel> Verify(UserVerifyViewModel userVerifyViewModel);
        public Task<AuthResultViewModel> Login(LoginViewModel loginViewModel);
    }
}