using System;
using System.Collections.Generic;
using System.Text;

namespace EfTest.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Author { get; set; }
        public DateTime Created { get; set; }
        public int DeliveryOrder { get; set; }
        public virtual ICollection<Book> Books { get; set; }
    }
}
