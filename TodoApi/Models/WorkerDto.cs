using System.ComponentModel.DataAnnotations;

namespace TodoApi.Models
{
    public class WorkerDto
    {
        [Required]
        [MaxLength(50, ErrorMessage = "First name cannot exceed 50 characters.")]
        public required string FirstName { get; set; }
        [Required]
        [MaxLength(50, ErrorMessage = "Last Name cannot exceed 50 characters.")]
        public  required string LastName { get; set; }
        public List<TasksModelDto> Tasks { get; set; } = new List<TasksModelDto>();
    }
}
