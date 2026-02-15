using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagementDomain.Entities
{
    public class Staff
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public UInt64 PhoneNumber { get; set; }
        public int Age {  get; set; }
        public string? EmailAddress { get; set; }
        public string? Post { get; set; }
        public DateTime HiringDate { get; set; }


    }
}
