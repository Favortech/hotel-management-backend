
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
    public class UpdateRoomCommandHandler(IRoomRepository roomRepository) : IRequestHandler<UpdateRoomCommand, Room>
    {
        public async Task<Room> Handle(UpdateRoomCommand request, CancellationToken cancellationToken)
        {
            return await roomRepository.UpdateRoomAsync(request.id, request.Room);
        }
    }
}
