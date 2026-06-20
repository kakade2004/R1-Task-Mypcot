using Microsoft.AspNetCore.Mvc;
using R1_Task_Mypcot.Web.Models;
using System.Net.Http;

namespace R1_Task_Mypcot.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly HttpClient _httpclient;
        private readonly IConfiguration _configuration;
        public AccountController(HttpClient httpclient, IConfiguration configuration)
        {
            _httpclient = httpclient;
            _configuration = configuration;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Login()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Login(LoginModel login)
        {
            var response = await _httpclient.PostAsJsonAsync(
            _configuration["Url:BaseUrl"] + "api/Account",
            login);

            var result = await response.Content.ReadFromJsonAsync<LoginResponceModel>();


            if (result.Flag)
            {
              
                HttpContext.Session.SetString("Token", result.Token);

                HttpContext.Session.SetString("Username", login.UserName);

                return RedirectToAction("Index", "Student");
            }

            ViewBag.Message = result.Message;

            return View(login);
        }
    }
}
