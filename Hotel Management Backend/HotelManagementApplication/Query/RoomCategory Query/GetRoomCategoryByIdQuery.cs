using HotelManagementDomain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagementApplication.Query
{
    public record GetRoomCategoryByIdQuery(
        int id):IRequest<RoomCategory>
    {
    }
}
