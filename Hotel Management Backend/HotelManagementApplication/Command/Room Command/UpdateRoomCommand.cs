using HotelManagementDomain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagementApplication.Command
{
    public record UpdateRoomCommand(int id, Room Room):IRequest<Room>
    {
    }
}
