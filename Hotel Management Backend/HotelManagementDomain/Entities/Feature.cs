using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagementDomain.Entities
{
    public class Feature
    {
        public string Name { get; set; }
        public string Description { get; set; }

        public Feature(string name, string description)
        {
            Name = name;
            Description = description;
        }
    }
}
