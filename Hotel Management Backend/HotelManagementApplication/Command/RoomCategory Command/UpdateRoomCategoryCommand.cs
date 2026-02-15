using HotelManagementDomain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagementApplication.Command
{
    public record UpdateRoomCategoryCommand(int id, RoomCategory RoomCategory) :IRequest<RoomCategory>
    {
    }
}
