using HotelManagementApplication.Command;
using HotelManagementDomain.Entities;
using HotelManagementDomain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagementApplication.CommandHandler
{
    public class UpdateRoomCategoryCommandHandler(IRoomCategoryRepository roomCategoryRepository) : IRequestHandler<UpdateRoomCategoryCommand, RoomCategory>
    {

        public async Task<RoomCategory> Handle(UpdateRoomCategoryCommand request, CancellationToken cancellationToken)
        {
            return await roomCategoryRepository.UpdateRoomCategoryAsync(request.id, request.RoomCategory);
        }
    }
}
