using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagementDomain.Entities
{
    public class Amenity
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int Quantity { get; set; }

        //public Amenity(string name, int quantity)
        //{
        //    Name = name;
        //    Quantity = quantity;
        //}
    }
}
