using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using R1_Task_Mypcot.Featers.Interfaces;
using R1_Task_Mypcot.Models;

namespace R1_Task_Mypcot.Controllers
{
    [Route("api/Account")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly ILogin _login;
        public AccountController(ILogin login)
        {
            _login= login;
        }
        [HttpPost]
        
        public async Task<IActionResult> Login(LoginModel loginModel)
        {
            var token = await _login.Login(loginModel);

            if (token == "Invalid Email" || token == "Invalid Password")
            {
                return Ok(new LoginResponceModel
                {
                    Flag = false,
                    Message = token
                });
            }

            return Ok(new LoginResponceModel
            {
                Flag = true,
                Token = token,
                Message = "Login Successful"
            });
        }
    }
}
