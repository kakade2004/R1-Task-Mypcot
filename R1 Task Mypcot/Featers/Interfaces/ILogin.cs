using R1_Task_Mypcot.Models;

namespace R1_Task_Mypcot.Featers.Interfaces
{
    public interface ILogin
    {
        Task<string> Login(LoginModel loginModel);
    }
}
