using HotelManagementApplication.Query;
using HotelManagementDomain.Entities;
using HotelManagementDomain.Interfaces;
using MediatR;

namespace HotelManagementApplication.QueryHandler
{
    public class GetRoomByCategoryQueryHandler(IRoomRepository roomRepository) : IRequestHandler<GetRoomByCategoryQuery, IEnumerable<Room>>
    {
        public async Task<IEnumerable<Room>> Handle(GetRoomByCategoryQuery request, CancellationToken cancellationToken)
        {
            return await roomRepository.GetRoomByCategoryAsync(request.category);
            //return await roomRepository.GetRoomByCategoryAsync(request.category);
        }
    }
}
