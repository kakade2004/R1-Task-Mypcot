using Microsoft.AspNetCore.Identity;

namespace R1_Task_Mypcot.Models
{
    public class ApplicationUser:IdentityUser
    {
        public string? Name { get; set; }
    }
}
