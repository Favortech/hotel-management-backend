using HotelManagementApplication.Query;
using HotelManagementDomain.Entities;
using HotelManagementDomain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagementApplication.Query
{
    public record GetRoomByCategoryQuery(string category) : IRequest<IEnumerable<Room>>
    {
    }
}

