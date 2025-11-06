using Domain.Comon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Model
{
    public class Book:BaseEntity
    {
        
        public string Title { get; set; }
        public string Author { get; set; }
        public Library Library { get; set; }

    }
}
