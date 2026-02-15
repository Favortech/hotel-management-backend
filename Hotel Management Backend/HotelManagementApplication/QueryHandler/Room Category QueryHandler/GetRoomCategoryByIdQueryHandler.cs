using HotelManagementApplication.Query;
using HotelManagementDomain.Entities;
using HotelManagementDomain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagementApplication.QueryHandler
{
    public class GetRoomCategoryByIdQueryHandler(IRoomCategoryRepository roomCategoryRepository)
        : IRequestHandler<GetRoomCategoryByIdQuery, RoomCategory>
    {
        public async Task<RoomCategory> Handle(GetRoomCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            return await roomCategoryRepository.GetRoomCategoryByIdAsync(request.id);
        }
    }
}
