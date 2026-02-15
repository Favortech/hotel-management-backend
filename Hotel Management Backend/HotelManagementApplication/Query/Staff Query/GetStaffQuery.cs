using HotelManagementDomain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagementApplication.Query.Staff_Query
{
    public  record getStaffQuery():IRequest<IEnumerable<Staff>>
    {
    }
}
