using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using R1_Task_Mypcot.Web.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;

namespace R1_Task_Mypcot.Web.Controllers
{
    public class StudentController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly ApiHelper _apiHelper;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;
        public StudentController(HttpClient httpClient, ApiHelper apiHelper,
            IConfiguration configuration, IWebHostEnvironment environment)
        {
            _apiHelper = apiHelper;
            _httpClient = httpClient;
            _configuration = configuration;
            _environment = environment;
        }
        public async Task<IActionResult> Index()
        {
            return View();
        }


        public async Task<IActionResult> LodeData()
        {
            _apiHelper.SetToken(_httpClient);
            var UserName = HttpContext.Session.GetString("Username");
            var response = await _httpClient.GetAsync(
                _configuration["Url:BaseUrl"] + "api/Student");

            if (response.IsSuccessStatusCode)
            {
                var students = await response.Content.ReadFromJsonAsync<List<StudentModel>>();
                return Json(students);
            }

            return Json(new List<StudentModel>());
        }


        [HttpPost]
        public async Task<IActionResult> Save(StudentModel model, IFormFile ImageFile)
        {
            _apiHelper.SetToken(_httpClient);
            var UserName = HttpContext.Session.GetString("Username");

            if (ImageFile != null)
            {
                string fileName = Guid.NewGuid().ToString() +
                                  Path.GetExtension(ImageFile.FileName);

                string folderPath = Path.Combine(_environment.WebRootPath, "images");

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string filePath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }


                model.Image = "/images/" + fileName;
                model.CreatedByUser = UserName;
            }

            var response = await _httpClient.PostAsJsonAsync(
                _configuration["Url:BaseUrl"] + "api/Student",
                model);

            if (response.IsSuccessStatusCode)
            {
                return Json(new { success = true });
            }

            return Json(new { success = false });
        }



        public async Task<IActionResult> Update(StudentModel model, IFormFile ImageFile)
        {
            _apiHelper.SetToken(_httpClient);
            var UserName = HttpContext.Session.GetString("Username");

            if (ImageFile != null)
            {
                string fileName = Guid.NewGuid().ToString() +
                                  Path.GetExtension(ImageFile.FileName);

                string folderPath = Path.Combine(_environment.WebRootPath, "images");

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string filePath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }


                model.Image = "/images/" + fileName;
                model.UpdatedByUser = UserName;
            }

            var response = await _httpClient.PutAsJsonAsync(
                _configuration["Url:BaseUrl"] + "api/Student",
                model);

            if (response.IsSuccessStatusCode)
            {
                return Json(new { success = true });
            }

            return Json(new { success = false });
        }

        public async Task<IActionResult> Delete(int id)
        {
            _apiHelper.SetToken(_httpClient);
            var UserName = HttpContext.Session.GetString("Username");

            var response = await _httpClient.DeleteAsync(
            _configuration["Url:BaseUrl"] + "api/Student/" + id);

            if (response != null)
            {
                return Json(response);
            }

            return Json(0);

        }


        public async Task<IActionResult> GetById(int id)
        {
            _apiHelper.SetToken(_httpClient);

            var response = await _httpClient.GetAsync(
                _configuration["Url:BaseUrl"] + "api/Student/" + id);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<StudentModel>();

                return Json(result);
            }

            return Json(null);
        }




    }

    public class ApiHelper
    {


        private readonly IHttpContextAccessor _httpContextAccessor;

        public ApiHelper(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public void SetToken(HttpClient httpClient)
        {
            var token = _httpContextAccessor.HttpContext.Session.GetString("Token");

            if (!string.IsNullOrEmpty(token))
            {
                httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }
    }
}
