using HotelManagementApplication.Query;
using HotelManagementDomain.Entities;
using HotelManagementDomain.Interfaces;
using MediatR;

namespace HotelManagementApplication.QueryHandler
{
    public class GetAllRoomCategoryQueryHandler(IRoomCategoryRepository roomCategoryRepository) 
        : IRequestHandler<GetAllRoomCategoryQuery, IEnumerable<RoomCategory>>
    {
        public async Task<IEnumerable<RoomCategory>> Handle(GetAllRoomCategoryQuery request, CancellationToken cancellationToken)
        {
            return await roomCategoryRepository.GetAllRoomsCategoryAsync(); 
        }
    }
}
