using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using R1_Task_Mypcot.Featers.Interfaces;
using R1_Task_Mypcot.Models;
using System.Security.Claims;

namespace R1_Task_Mypcot.Controllers
{
    [Route("api/Student")]
    [Authorize]
    [ApiController]

    public class StudentController : ControllerBase
    {
        private readonly Istudent _student;
        public StudentController(Istudent istudent) { _student = istudent; }

        [HttpGet]
        public async Task<IActionResult> GetStudents()
        {
            var userName = User.FindFirst(ClaimTypes.Name)?.Value;
            
            // var userName = User.Identity.Name;

            var result = await _student.GetAll(userName);

            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> SaveStudent(Students student)
        {
            var result= await _student.SaveData(student);
            return Ok(result);
        }
        [HttpPut]
        public async Task<IActionResult> UpdateStudent(Students students)
        {
            var result= await _student.UpdateStudent(students);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var result= await _student.Delete(id);
            return Ok(result);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> GetById(int id)
        {
            var result= await _student.getById(id);
            return Ok(result);
        }
    }
}
