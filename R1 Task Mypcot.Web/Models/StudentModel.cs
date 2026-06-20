using System.ComponentModel.DataAnnotations;

namespace R1_Task_Mypcot.Web.Models
{
    public class StudentModel
    {
        [Key]
        public int Id { get; set; }

        [Required]

        public string Name { get; set; }
        [Required]
        public string Email { get; set; }

        [Required]
        public string Phone { get; set; }

        [Required]
        public int Age { get; set; }
        [Required]
        public string Gender { get; set; }

        [Required]
        public string Address { get; set; }

        [Required]
        public string Image { get; set; }

        public string? CreatedByUser { get; set; }

        public string? UpdatedByUser { get; set; }

        public DateTime? created_at { get; set; }

        public DateTime? updated_at { get; set; }
    }
}
