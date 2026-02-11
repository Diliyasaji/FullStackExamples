using TaskList_Usecase.Request;
using TaskList_Usecase.Response;

namespace TaskList_Usecase.Interfaces
{
    public interface IAuthService
    {
        Task<UserResponse> SignUpAsync(SignUpRequest signUp);
        Task<UserResponse> SignInAsync(SignInRequest SignIn);
    }
}
