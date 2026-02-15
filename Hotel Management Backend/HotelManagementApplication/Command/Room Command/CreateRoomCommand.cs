using HotelManagementDomain.Entities;
using MediatR;

namespace HotelManagementApplication.Command
{
    public record CreateRoomCommand(Room room) : IRequest<Room>
    {

    }
}
