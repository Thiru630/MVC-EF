using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Repo.EF.Models
{
    public class Students
    {
        [Key]
        public int studentId { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        [Required]
        public string Email { get; set; }

    }
}