using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace EfTest.Models
{
    public class attendance
    {
        [Key]
        public int Id { get; set; }

        [Comment("The dadsdsd ")]
        public string DayName { get; set; }

        //[Column("theName", TypeName = "varchar(20)")]
        public string? name { get; set; }

        [ForeignKey("student")]
        public int studentId { get; set; }

        //[NotMapped]
        public DateTime theData { get; set; }

    }
}
