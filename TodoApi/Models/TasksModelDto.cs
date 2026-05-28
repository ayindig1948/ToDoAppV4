using System.ComponentModel.DataAnnotations;

namespace TodoApi.Models
{
    public class TasksModelDto
    {
        [MaxLength(95, ErrorMessage = "task can not be more than 95 characters")]
        public required string Task { get; set; }
       
        public bool IsCompleted { get; set; }
        public bool IsActive { get; set; }
    }
}