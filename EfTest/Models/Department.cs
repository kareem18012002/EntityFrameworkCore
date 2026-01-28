using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EfTest.Models
{
    public class Department
    {
        [Key]
        
        public int? DepartmentId { get; set; }
        [Required(ErrorMessage ="Please Enter DepartmentName")]
        [MaxLength(20 , ErrorMessage ="can`t be Entered more than 20 char")]
        public string? Name { get; set; }
        public virtual  ICollection<Student> students { get; set; }

    }
}
