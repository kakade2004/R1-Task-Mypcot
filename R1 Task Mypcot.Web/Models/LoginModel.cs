using System.ComponentModel.DataAnnotations;

namespace R1_Task_Mypcot.Web.Models
{
    public class LoginModel
    {
        [Required(ErrorMessage = "Please enter your Username.")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Please enter your Password.")]
        public string Password { get; set; }
    }
}
