using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Dataibrary.Models
{
public class Worker
    {
        public int Id   { get; set; }
        [MinLength(2, ErrorMessage = "First name must be at least 2 characters long."),MaxLength(45, ErrorMessage = "First name cannot exceed 45 characters.")]
        public required string FirstName { get; set; }
        [MinLength(2, ErrorMessage = "Last name must be at least 2 characters long."), MaxLength(45, ErrorMessage = "Last name cannot exceed 45 characters.")]  
        public required string LastName { get; set; }
        public List<TasksModel>? Tasks { get; set; } = new List<TasksModel>();
    }
}
