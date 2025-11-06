using Domain.Comon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Model
{
    public class Library: BaseEntity
    {
        public string Name { get; set; }
        public int SeatCount { get; set; }
    }
}
