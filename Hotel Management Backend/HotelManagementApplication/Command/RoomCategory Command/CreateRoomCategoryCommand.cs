using HotelManagementDomain.Entities;
using MediatR;

namespace HotelManagementApplication.Command
{
    public record CreateRoomCategoryCommand(RoomCategory RoomCategory):IRequest<RoomCategory>
    {
    }
}
