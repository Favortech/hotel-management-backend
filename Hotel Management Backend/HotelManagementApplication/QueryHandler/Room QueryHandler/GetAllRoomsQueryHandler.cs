using HotelManagementApplication.Query;
using HotelManagementDomain.Entities;
using HotelManagementDomain.Interfaces;
using MediatR;

namespace HotelManagementApplication.QueryHandler
{
    public class GetAllRoomsQueryHandler(IRoomRepository RoomRepository) : IRequestHandler<GetAllRoomsQuery, IEnumerable<Room>>
    {
        public async Task<IEnumerable<Room>> Handle(GetAllRoomsQuery request, CancellationToken cancellationToken)
        {
            return await RoomRepository.GetAllRoomsAsync();
        }
    }
}
