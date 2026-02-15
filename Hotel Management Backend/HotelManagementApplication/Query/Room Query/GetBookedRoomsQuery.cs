using HotelManagementDomain.Entities;
using MediatR;

namespace HotelManagementAPI.Controllers
{
    public record GetBookedRoomsQuery() : IRequest<IEnumerable<Room>>
    {
    }
}