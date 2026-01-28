using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace EfTest.Models
{
    public class Grade
    {
        [Key]
        public int ID { get; set; }
        public decimal Physics { get; set; }
        public decimal chemistry { get; set; }
        public decimal Programming { get; set; }
        [ForeignKey("student")]
        public int studentId { get; set; }
        
        public virtual Student student { get; set; }

    }
}
