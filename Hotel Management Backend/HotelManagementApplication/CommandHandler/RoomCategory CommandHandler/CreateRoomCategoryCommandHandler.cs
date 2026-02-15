using HotelManagementApplication.Command;
using HotelManagementDomain.Entities;
using HotelManagementDomain.Interfaces;
using MediatR;

namespace HotelManagementApplication.CommandHandler
{
    public class CreateRoomCategoryCommandHandler(IRoomCategoryRepository roomCategoryRepository) 
        : IRequestHandler<CreateRoomCategoryCommand, RoomCategory>
    {
        public async Task<RoomCategory> Handle(CreateRoomCategoryCommand request, CancellationToken cancellationToken)
        {
            return await roomCategoryRepository.CreateRoomCategoryAsync(request.RoomCategory);
        }
    }
}
