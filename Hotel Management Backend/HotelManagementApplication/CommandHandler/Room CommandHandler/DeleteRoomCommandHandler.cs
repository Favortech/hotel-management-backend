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
    public class DeleteRoomCommandHandler(IRoomRepository roomRepository) : IRequestHandler<DeleteRoomCommand, bool>
    {
  

        public async Task<bool> Handle(DeleteRoomCommand request, CancellationToken cancellationToken)
        {
            // Retrieve the room to be deleted
            var roomToDelete = await roomRepository.GetRoomByIdAsync(request.id);

            // Check if the room exists
            if (roomToDelete == null)
            {
                throw new KeyNotFoundException("Room not found");
            }

            // Remove all amenities associated with the room
            roomToDelete.Amenities.Clear();

            // Delete the room
            return await roomRepository.DeleteRoomAsync(request.id);
        }
    }
}
