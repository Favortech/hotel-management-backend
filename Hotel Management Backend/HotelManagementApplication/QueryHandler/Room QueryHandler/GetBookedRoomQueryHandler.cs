using HotelManagementAPI.Controllers;
using HotelManagementDomain.Entities;
using HotelManagementDomain.Interfaces;
using MediatR;

namespace HotelManagementApplication.QueryHandler.Room_QueryHandler
{
    public class GetBookedRoomQueryHandler(IRoomRepository roomRepository) : IRequestHandler<GetBookedRoomsQuery ,IEnumerable<Room>>
    {
      
   
        public Task<IEnumerable<Room>> Handle(GetBookedRoomsQuery request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
