using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Dataibrary.Models
{
public class TasksModel
    {
        public int Id { get; set; }
        [MaxLength(95,ErrorMessage ="task can not be more than 95 characters")]
        public required string Task { get; set; }
        public int WorkerId { get; set; }
        public bool IsCompleted { get; set; }
        public bool IsActive { get; set; }  

    }
}
