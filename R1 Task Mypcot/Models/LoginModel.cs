using System.ComponentModel.DataAnnotations;

namespace R1_Task_Mypcot.Models
{
    public class LoginModel
    {
        [Required]
        public string UserName { get; set; }

        [Required]

        public string Password { get; set; }    
    }
}
