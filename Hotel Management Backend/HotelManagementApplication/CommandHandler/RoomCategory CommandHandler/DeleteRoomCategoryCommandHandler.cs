
using HotelManagementApplication.Command;
using HotelManagementDomain.Entities;
using HotelManagementDomain.Interfaces;
using MediatR;


namespace HotelManagementApplication.CommandHandler
{
    public record DeleteRoomCategoryCommandHandler(IRoomCategoryRepository roomCategoryRepository) :
        IRequestHandler<DeleteRoomCategoryCommand, bool>
    {
        public async Task<bool> Handle(DeleteRoomCategoryCommand request, CancellationToken cancellationToken)
        {
            return await roomCategoryRepository.DeleteRoomCategoryAsync(request.id);
           
        }
    }
}
