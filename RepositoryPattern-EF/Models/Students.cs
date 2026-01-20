using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
namespace RepositoryPattern_EF.Models
{
    public class Students
    {
        [Key]
        public int studentId { get; set; }
        [Required]
        public string name { get; set; }
        
        public int age { get; set; }
       
        [Required]
        public string email { get; set; }
    }
}