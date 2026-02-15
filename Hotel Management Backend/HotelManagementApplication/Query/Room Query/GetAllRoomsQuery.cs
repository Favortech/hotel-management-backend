using HotelManagementDomain.Entities;
using HotelManagementDomain.Interfaces;
using MediatR;

namespace HotelManagementApplication.Query
{
    public record GetAllRoomsQuery(): IRequest<IEnumerable<Room>>
    {
    }
}
